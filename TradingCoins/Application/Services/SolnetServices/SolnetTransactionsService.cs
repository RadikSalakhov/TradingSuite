using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TradingCoins.Application.Abstraction;
using TradingCoins.Application.Abstraction.InfrastructureServices;
using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Application.Abstraction.SolnetServices;
using TradingCoins.Application.Configuration;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;
using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Application.Services.SolnetServices
{
    public class SolnetTransactionsService : ISolnetTransactionsService
    {
        private readonly ILogger<SolnetTransactionsService> _logger;

        private readonly IServiceProvider _serviceProvider;

        private readonly ICacheService _serverCache;

        private readonly IJupiterClientService _jupiterClientService;

        private readonly ISolnetClientService _solnetClient;

        private readonly SolnetOptions _solnetOptions;

        private DateTime _lastProcessTransactions_CreatedDT = DateTime.MinValue;

        public DashTokenEntity? LastDashToken { get; set; }

        public event Action<decimal> ProfitMade;

        public SolnetTransactionsService(
            ILogger<SolnetTransactionsService> logger,
            IServiceProvider serviceProvider,
            ICacheService serverCache,
            IJupiterClientService jupiterClientService,
            ISolnetClientService solnetClient,
            IOptions<SolnetOptions> solnetOptions)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _serverCache = serverCache;
            _jupiterClientService = jupiterClientService;
            _solnetClient = solnetClient;
            _solnetOptions = solnetOptions.Value;
        }

        public async Task<bool> ProcessTransactions_Created()
        {
            var elapsedMS = (DateTime.UtcNow - _lastProcessTransactions_CreatedDT).TotalMilliseconds;
            if (elapsedMS < _solnetOptions.ResendTransactionPeriodMS)
                return false;

            _lastProcessTransactions_CreatedDT = DateTime.UtcNow;

            using var scope = _serviceProvider.CreateScope();
            var solTransactionRepository = scope.ServiceProvider.GetRequiredService<ISolTransactionRepositoryService>();

            var expectedColTransactionStatus = SolTransactionStatus.Created;

            var activeTransactions = await solTransactionRepository.GetTransactionsWithStatus(expectedColTransactionStatus, includeData: true);

            var activeTransaction = activeTransactions
                .Where(v => v.SolTransactionStatus == expectedColTransactionStatus)
                .OrderBy(v => v.CreateDT)
                .FirstOrDefault();

            if (activeTransaction == null)
                return false;

            await _jupiterClientService.TryResendSolTransaction(activeTransaction);

            await solTransactionRepository.CreateOrUpdate(activeTransaction);

            return true;
        }

        public async Task<bool> ProcessTransactions_Processing()
        {
            using var scope = _serviceProvider.CreateScope();
            var solTransactionRepository = scope.ServiceProvider.GetRequiredService<ISolTransactionRepositoryService>();

            var expectedColTransactionStatus = SolTransactionStatus.Processing;

            var activeTransaction = await solTransactionRepository.GetOldestSolTransactionWithStatus(expectedColTransactionStatus, includeData: false);
            if (activeTransaction == null || activeTransaction.SolTransactionStatus != expectedColTransactionStatus)
                return false;

            await _solnetClient.TryProcessSolTransactionAsync(activeTransaction);

            activeTransaction = await solTransactionRepository.CreateOrUpdate(activeTransaction);

            if (activeTransaction != null && activeTransaction.SolTransactionStatus == SolTransactionStatus.Successed)
            {
                await processProfitToken(activeTransaction);

                await tryUpdateSolTokenAveragePrice(activeTransaction);
            }

            //_jupiterClientService.LastSwapTransactionStatus = $"{activeTransaction?.SolTransactionStatus.ToString().ToUpper()} - {activeTransaction?.SolTransactionError}";
            //_logger.LogDebug($"Processing remaining blocks: {activeTransaction?.GetRemainingBlocks(_solnetClient.Status.LastValidBlockHeight)}");

            return true;
        }

        public async Task CleanUpTransactions()
        {
            using var scope = _serviceProvider.CreateScope();
            var solTransactionRepository = scope.ServiceProvider.GetRequiredService<ISolTransactionRepositoryService>();

            await solTransactionRepository.CleanUpTransactions();
        }

        private SolTransactionEntity? getSolTransactionPrioritized(IEnumerable<SolTransactionEntity> solTransactions)
        {
            if (solTransactions == null || !solTransactions.Any())
                return null;

            //Important to Order here By CreateDT (not to change handling sequence)
            solTransactions = solTransactions.OrderBy(v => v.CreateDT);

            {//First: Sell-Transaction from Favorites
                var sellTransactions = solTransactions.Where(v => v.IsSellTokenTransaction());
                if (sellTransactions.Any())
                {
                    foreach (var sellTransaction in sellTransactions)
                    {
                        var solToken = _serverCache.SolToken.GetByKey(sellTransaction.GetTokenAddress());
                        if (solToken != null && solToken.IsValid() && solToken.SolTokenSettings.IsFavorite)
                            return sellTransaction;
                    }

                    //Second: Sell-Transaction
                    return sellTransactions.First();
                }
            }

            {//Third: Buy-Transactions from Favorites
                var buyTransactions = solTransactions.Where(v => v.IsBuyTokenTransaction());
                if (buyTransactions.Any())
                {
                    foreach (var buyTransaction in buyTransactions)
                    {
                        var solToken = _serverCache.SolToken.GetByKey(buyTransaction.GetTokenAddress());
                        if (solToken != null && solToken.IsValid() && solToken.SolTokenSettings.IsFavorite)
                            return buyTransaction;
                    }

                    //Fourth: Buy-Transactions
                    return buyTransactions.First();
                }
            }

            return solTransactions.FirstOrDefault();
        }

        private async Task processProfitToken(SolTransactionEntity solTransaction)
        {
            if (solTransaction == null)
                return;

            if (solTransaction.SolTransactionStatus != SolTransactionStatus.Successed)
                return;

            if (!solTransaction.IsSellTokenTransaction())
                return;

            var solTokenAddress = solTransaction.GetTokenAddress();
            if (string.IsNullOrWhiteSpace(solTokenAddress))
                return;

            var solToken = _serverCache.SolToken.GetByKey(solTokenAddress);
            if (solToken == null)
                return;

            if (solToken.IsSpecialToken())
                return;

            var averagePrice = solToken.AveragePriceDecimal;
            var transactionPrice = solTransaction.GetPriceDecimal();

            if (averagePrice <= 0M || transactionPrice <= 0M)
                return;

            var pnl = (transactionPrice / averagePrice) - 1M;
            if (pnl <= 0M)
                return;

            var symbol = solToken.SolTokenInfo?.Symbol ?? "<MISSING>";

            var receivedSOL = solTransaction.GetOutputDiffDecimal();

            var profitSOL = pnl * receivedSOL / (1M + pnl);
            if (profitSOL <= 0M)
                return;

            LastDashToken = new DashTokenEntity
            {
                Address = solToken.Address,
                Symbol = solToken.SolTokenInfo?.Symbol ?? "---",
                PnlCoeff = solToken.GetPnlCoeff()
            };

            _logger.LogInformation($"Proces 'Profit Token' after selling '{symbol}': Received: {receivedSOL:0.0000} SOL; PNL: {100M * pnl:0.00} %; Profit: {profitSOL:0.0000} SOL");

            ProfitMade?.Invoke(profitSOL);
        }

        private async Task tryUpdateSolTokenAveragePrice(SolTransactionEntity solTransaction)
        {
            if (solTransaction.SolTransactionStatus != SolTransactionStatus.Successed)
                return;

            var solTokenAddress = solTransaction.GetTokenAddress();
            if (string.IsNullOrWhiteSpace(solTokenAddress))
                return;

            using var scope = _serviceProvider.CreateScope();
            var solTokenRepository = scope.ServiceProvider.GetRequiredService<ISolTokenRepositoryService>();

            var solToken = await solTokenRepository.GetByKey(new SolTokenKey(solTokenAddress));
            if (solToken == null)
                return;

            var solTokenSymbol = _serverCache.SolToken.GetByKey(solTokenAddress)?.SolTokenInfo?.Symbol ?? string.Empty;

            if (solTransaction.IsSellTokenTransaction())
            {
                var preAveragePrice = solToken.AveragePriceDecimal;
                var transactionPrice = solTransaction.GetPriceDecimal();
                var diffCoeff = solTransaction.GetInputDiffCoeff();

                var averagePrice = MathUtilities.Fit(diffCoeff, 0, -1, preAveragePrice, transactionPrice);
                if (averagePrice > 0)
                {
                    if (averagePrice > preAveragePrice)
                        solToken.AveragePriceDecimal = averagePrice;
                    //else
                    //{
                    //    var diff = preAveragePrice - averagePrice;
                    //    solToken.AveragePriceDecimal = preAveragePrice + diff;
                    //}
                }

                _logger.LogInformation($"Update Average Price SELL '{solTokenSymbol}': Fit( {diffCoeff}, 0, -1, {preAveragePrice}, {transactionPrice}) = {solToken.AveragePriceDecimal} ({averagePrice})");
            }
            else if (solTransaction.IsBuyTokenTransaction())
            {
                var preAveragePrice = solToken.AveragePriceDecimal;
                var preBalance = solTransaction.GetOutputPreBalanceDecimal();

                var preSolValue = preAveragePrice * preBalance;

                var postSolValue = preSolValue - solTransaction.GetInputDiffDecimal();

                var postBalance = solTransaction.GetOutputPostBalanceDecimal();
                var postAveragePrice = postBalance > 0 ? postSolValue / postBalance : 0;

                if (postAveragePrice > 0)
                    solToken.AveragePriceDecimal = postAveragePrice;

                _logger.LogInformation($"Update Average Price BUY '{solTokenSymbol}': {preAveragePrice} * {preBalance} = {preSolValue} | {postSolValue} / {postBalance} = {postAveragePrice}");
            }

            await solTokenRepository.CreateOrUpdate(solToken);
        }
    }
}