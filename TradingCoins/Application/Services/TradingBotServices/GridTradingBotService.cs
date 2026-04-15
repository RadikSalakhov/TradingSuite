using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TradingCoins.Application.Abstraction.InfrastructureServices;
using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Application.Abstraction.SolnetServices;
using TradingCoins.Application.Abstraction.TradingBotServices;
using TradingCoins.Application.Configuration;
using TradingCoins.Shared;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;
using TradingCoins.Shared.Settings;
using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Application.Services.TradingBotServices
{
    public class GridTradingBotService : ITradingBotService
    {
        private const decimal REF_SOL_BALANCE = 0.2M;
        private const int WAIT_SECONDS = 30;

        private readonly ILogger<GridTradingBotService> _logger;

        private readonly IServiceProvider _serviceProvider;

        private readonly ICacheService _cacheService;

        private readonly IJupiterClientService _jupiterClientService;

        private readonly ISolnetTokensService _solnetTokensService;

        private readonly Dictionary<string, DateTime> _lastAttemptsDict = new Dictionary<string, DateTime>();

        public GridTradingBotService(
            ILogger<GridTradingBotService> logger,
            IServiceProvider serviceProvider,
            IConfiguration configuration,
            IOptions<GeneralOptions> generalOptions,
            ICacheService cacheService,
            IJupiterClientService jupiterClientService,
            ISolnetTokensService solnetTokensService)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _cacheService = cacheService;
            _jupiterClientService = jupiterClientService;
            _solnetTokensService = solnetTokensService;
        }

        public async Task<bool> Process()
        {
            var serverSettings = _cacheService.ServerSettings.Get();
            if (!serverSettings.Control.TradingBotEnabled)
                return false;

            using var scope = _serviceProvider.CreateScope();
            var solTransactionRepository = scope.ServiceProvider.GetRequiredService<ISolTransactionRepositoryService>();
            var gridPositionRepository = scope.ServiceProvider.GetRequiredService<IGridPositionRepositoryService>();

            var activeTransactions = await solTransactionRepository.GetActiveTransactions();

            var sourceSolTokens = _cacheService.SolToken
                .GetListByPredicate(v => v.IsGridTradingActivated())
                .ToList();

            foreach (var solToken in sourceSolTokens)
            {
                if (!solToken.IsValid())
                    continue;

                var activeGridPositions = await gridPositionRepository.GetActivePositions(solToken.Address);

                await processBuyCreated(activeGridPositions, solTransactionRepository, gridPositionRepository);

                await processSellCreated(activeGridPositions, solTransactionRepository, gridPositionRepository);

                //important first
                if (activeTransactions.Any(v => v.InputAddress == solToken.Address || v.OutputAddress == solToken.Address))
                {
                    _lastAttemptsDict[solToken.Address] = DateTime.UtcNow;
                    continue;
                }

                if (!solToken.SolTokenSettings.TradingBotEnabled)
                    continue;

                if (_lastAttemptsDict.TryGetValue(solToken.Address, out DateTime lastAttemptDT))
                {
                    var elapsedSeconds = (DateTime.UtcNow - lastAttemptDT).TotalSeconds;
                    if (elapsedSeconds < WAIT_SECONDS)
                        continue;
                }

                if (await processBuySucceeded(activeGridPositions, solToken, serverSettings, solTransactionRepository, gridPositionRepository))
                {
                    _lastAttemptsDict[solToken.Address] = DateTime.UtcNow;
                    continue;
                }

                if (await processBuy(activeGridPositions, solToken, serverSettings, solTransactionRepository, gridPositionRepository))
                {
                    _lastAttemptsDict[solToken.Address] = DateTime.UtcNow;
                    continue;
                }
            }

            return true;
        }

        private async Task processBuyCreated(IEnumerable<GridPositionEntity> activeGridPositions, ISolTransactionRepositoryService solTransactionRepository, IGridPositionRepositoryService gridPositionRepository)
        {
            var gridPositions = activeGridPositions.Where(v => v.Status == GridPositionStatus.BuyCreated);

            foreach (var gridPosition in gridPositions)
            {
                SolTransactionEntity? solTransaction = null;
                if (!string.IsNullOrWhiteSpace(gridPosition.BuyTransactionSignature))
                    solTransaction = await solTransactionRepository.GetByKey(new SolTransactionKey(gridPosition.BuyTransactionSignature));

                if (solTransaction == null || solTransaction.SolTransactionStatus == SolTransactionStatus.Failed)
                {
                    gridPosition.Status = GridPositionStatus.Failed;
                    await gridPositionRepository.CreateOrUpdate(gridPosition);
                    continue;
                }

                if (solTransaction.SolTransactionStatus == SolTransactionStatus.Successed)
                {
                    if (solTransaction.OutputPostBalanceRaw > solTransaction.OutputPreBalanceRaw)
                    {
                        gridPosition.Status = GridPositionStatus.BuySucceeded;
                        gridPosition.TokensAmountRaw = solTransaction.OutputPostBalanceRaw - solTransaction.OutputPreBalanceRaw;
                        gridPosition.TokenDecimalPlaces = solTransaction.OutputDecimalPlaces;
                        gridPosition.BuySolDiffRaw = solTransaction.SolDiffRaw;
                    }
                    else
                        gridPosition.Status = GridPositionStatus.Failed;

                    await gridPositionRepository.CreateOrUpdate(gridPosition);
                }
            }
        }

        private async Task<bool> processBuySucceeded(IEnumerable<GridPositionEntity> activeGridPositions, SolTokenEntity solToken, ServerSettings serverSettings, ISolTransactionRepositoryService solTransactionRepository, IGridPositionRepositoryService gridPositionRepository)
        {
            var gridPositions = activeGridPositions
                .Where(v => v.Status == GridPositionStatus.BuySucceeded)
                .OrderBy(v => v.GetBuyPriceDecimal());

            foreach (var gridPosition in gridPositions)
            {
                var currentPrice = solToken.SolTokenInfo.GetValidatedPriceSolDecimal();
                if (currentPrice <= 0M)
                    continue;

                var currentPNL = gridPosition.GetCurrentPnlCoeff(currentPrice);
                if (currentPNL <= serverSettings.GridTrading.SellPnlThreshold)
                    continue;

                var inputQuantity = gridPosition.GetTokensAmountDecimal();

                decimal? minOutQuantity = null;
                var minSellPrice = gridPosition.GetBuyPriceDecimal() * (1M + serverSettings.GridTrading.SellPnlThreshold);
                if (minSellPrice > 0)
                    minOutQuantity = inputQuantity * minSellPrice;

                var result = await _jupiterClientService.SwapTokens(solToken.Address, GeneralConstants.SOL_TOKEN_ADDRESS, inputQuantity, minOutQuantityDecimal: minOutQuantity, swapMode: SwapMode.GridTrading);
                if (!result.IsSuccessful)
                    return true;

                gridPosition.Status = GridPositionStatus.SellCreated;
                gridPosition.SellTransactionSignature = result.Transaction?.Signature;

                await gridPositionRepository.CreateOrUpdate(gridPosition);

                return true;
            }

            return false;
        }

        private async Task processSellCreated(IEnumerable<GridPositionEntity> activeGridPositions, ISolTransactionRepositoryService solTransactionRepository, IGridPositionRepositoryService gridPositionRepository)
        {
            var gridPositions = activeGridPositions.Where(v => v.Status == GridPositionStatus.SellCreated);

            foreach (var gridPosition in gridPositions)
            {
                SolTransactionEntity? solTransaction = null;
                if (!string.IsNullOrWhiteSpace(gridPosition.SellTransactionSignature))
                    solTransaction = await solTransactionRepository.GetByKey(new SolTransactionKey(gridPosition.SellTransactionSignature));

                if (solTransaction == null || solTransaction.SolTransactionStatus == SolTransactionStatus.Failed)
                {
                    gridPosition.Status = GridPositionStatus.BuySucceeded;
                    gridPosition.SellTransactionSignature = null;
                    await gridPositionRepository.CreateOrUpdate(gridPosition);
                    continue;
                }

                if (solTransaction.SolTransactionStatus == SolTransactionStatus.Successed)
                {
                    gridPosition.Status = GridPositionStatus.Closed;
                    gridPosition.SellSolDiffRaw = solTransaction.SolDiffRaw;

                    await gridPositionRepository.CreateOrUpdate(gridPosition);
                }
            }
        }

        private async Task<bool> processBuy(IEnumerable<GridPositionEntity> activeGridPositions, SolTokenEntity solToken, ServerSettings serverSettings, ISolTransactionRepositoryService solTransactionRepository, IGridPositionRepositoryService gridPositionRepository)
        {
            decimal? refBuyPrice = null;
            var shouldBuy = false;
            if (activeGridPositions.Any())
            {
                var currentPrice = solToken.SolTokenInfo.GetValidatedPriceSolDecimal();
                if (currentPrice >= 0M && activeGridPositions.All(v => v.Status == GridPositionStatus.BuySucceeded))
                {
                    var minPricePosition = activeGridPositions.OrderBy(v => v.GetBuyPriceDecimal()).First();

                    var maxPNL = minPricePosition.GetCurrentPnlCoeff(currentPrice);
                    if (maxPNL <= serverSettings.GridTrading.BuyPnlThreshold)
                    {
                        shouldBuy = true;
                        refBuyPrice = minPricePosition.GetBuyPriceDecimal();
                    }
                }
            }
            else
                shouldBuy = true;

            if (!shouldBuy)
                return false;

            var inputQuantity = serverSettings.GridTrading.StepSolValue;

            decimal? minOutQuantity = null;
            if (refBuyPrice.HasValue)
            {
                var minBuyPrice = refBuyPrice.Value * (1M + serverSettings.GridTrading.BuyPnlThreshold);
                if (minBuyPrice > 0)
                    minOutQuantity = inputQuantity / minBuyPrice;
            }

            var result = await _jupiterClientService.SwapTokens(GeneralConstants.SOL_TOKEN_ADDRESS, solToken.Address, inputQuantity, minOutQuantityDecimal: minOutQuantity, swapMode: SwapMode.GridTrading);
            if (!result.IsSuccessful)
                return true;

            var gridPosition = GridPositionEntity.Create(solToken.Address, DateTime.UtcNow);
            gridPosition.Status = GridPositionStatus.BuyCreated;
            gridPosition.BuyTransactionSignature = result.Transaction?.Signature;

            await gridPositionRepository.CreateOrUpdate(gridPosition);

            return true;
        }
    }
}