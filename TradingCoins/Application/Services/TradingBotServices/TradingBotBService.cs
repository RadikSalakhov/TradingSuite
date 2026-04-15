using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net;
using TradingCoins.Application.Abstraction.InfrastructureServices;
using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Application.Abstraction.SolnetServices;
using TradingCoins.Application.Abstraction.TradingBotServices;
using TradingCoins.Application.Configuration;
using TradingCoins.Shared;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Settings;
using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Application.Services.TradingBotServices
{
    public class TradingBotBService : ITradingBotService
    {
        private const decimal REF_SOL_BALANCE = 0.25M;

        private const int WAIT_SECONDS = 60;

        private const int SLEEP_MS = 100;

        private readonly ILogger<TradingBotAService> _logger;

        private readonly IServiceProvider _serviceProvider;

        private readonly ICacheService _cacheService;

        private readonly GeneralOptions _generalOptions;

        private readonly IJupiterClientService _jupiterClientService;

        private readonly ISolnetTokensService _solnetTokensService;

        private readonly Dictionary<string, DateTime> _lastAttemptsDict = new Dictionary<string, DateTime>();

        private DateTime _lastForceSellAttempt;

        public TradingBotBService(
            ILogger<TradingBotAService> logger,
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
            _generalOptions = generalOptions.Value;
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
            var activeTransactions = await solTransactionRepository.GetActiveTransactions();

            var sourceSolTokens = _cacheService.SolToken.GetNotMarkedSPOTokens();

            var filteredSolTokens = new List<SolTokenEntity>();
            foreach (var solToken in sourceSolTokens)
            {
                if (!solToken.IsValid())
                    continue;

                if (solToken.IsSpecialToken())
                    continue;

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

                filteredSolTokens.Add(solToken);
            }

            foreach (var solToken in filteredSolTokens)
            {
                if (serverSettings.Trading.SellTokensWithSecurityIssues && solToken.SolTokenInfo.HasSecurityIssues)
                {
                    if (await trySellAllWithProfit(solToken, serverSettings))
                        await Task.Delay(SLEEP_MS);

                    continue;
                }

                if (await processSell(solToken, serverSettings))
                {
                    await Task.Delay(SLEEP_MS);
                    continue;
                }

                if (await processBuy(solToken, serverSettings))
                {
                    await Task.Delay(SLEEP_MS);
                    continue;
                }
            }

            return true;
        }

        private async Task<bool> processSell(SolTokenEntity solToken, ServerSettings serverSettings)
        {
            var refPNL = serverSettings.AutoSell.AutoSellThreshold;

            var refSolMax = serverSettings.Trading.ReferenceSolValue * (1M + refPNL);

            var valueSol = solToken.GetValueSol();
            if (valueSol < refSolMax)
                return false;

            _lastAttemptsDict[solToken.Address] = DateTime.UtcNow;

            var quantityDecimal = refPNL * solToken.GetQuantityDecimal();
            if (quantityDecimal <= 0M)
                return false;

            var message = string.Empty;
            try
            {
                var result = await _jupiterClientService.SwapTokens(solToken.Address, GeneralConstants.SOL_TOKEN_ADDRESS, quantityDecimal);

                message = result.IsSuccessful ? "<S>" : "<F>";
            }
            catch (Exception exp)
            {
                message = $"ERROR by SELL-Request ({exp.Message})";
            }

            var log = $"BOT: SELL '{solToken.SolTokenInfo.Symbol}'; Q: {CommonUtilities.ToDefaultString(quantityDecimal)}; R: {message}";

            _jupiterClientService.LastSwapTransactionStatus = log;

            _logger.LogInformation(log);

            return true;
        }

        private async Task<bool> trySellAllWithProfit(SolTokenEntity solToken, ServerSettings serverSettings)
        {
            //Sell only with profit
            var totalPnl = solToken.GetTotalPnlSol();
            if (totalPnl <= 0M)
                return false;

            var quantityDecimal = solToken.GetQuantityDecimal();
            if (quantityDecimal <= 0M)
                return false;

            var message = string.Empty;

            try
            {
                var result = await _jupiterClientService.SwapTokens(solToken.Address, GeneralConstants.SOL_TOKEN_ADDRESS, quantityDecimal);

                message = result.IsSuccessful ? "<S>" : "<F>";
            }
            catch (Exception exp)
            {
                message = $"ERROR by SELL-Request ({exp.Message})";
            }

            var log = $"BOT: SELL ALL PROFIT '{solToken.SolTokenInfo.Symbol}'; Total PNL: {CommonUtilities.ToDefaultString(totalPnl, decimals: 4)} SOL; Q: {CommonUtilities.ToDefaultString(quantityDecimal)}; R: {message}";

            _jupiterClientService.LastSwapTransactionStatus = log;

            _logger.LogInformation(log);

            return true;
        }

        private async Task<bool> processBuy(SolTokenEntity solToken, ServerSettings serverSettings)
        {
            if (_solnetTokensService.Status.SolBalance < REF_SOL_BALANCE)
                return false;

            if (!solToken.SolTokenInfo.HasOrganicScore())
                return false;

            decimal? solToSwap = null;

            if (solToken.HasTokens())
            {
                var refPNL = serverSettings.AutoBuy.AutoBuyThreshold;

                var refSolMin = serverSettings.Trading.ReferenceSolValue * (1M + refPNL);

                var solValue = solToken.GetValueSol();
                if (solValue < refSolMin)
                    solToSwap = serverSettings.Trading.ReferenceSolValue - solValue;
            }
            else
            {
                solToSwap = serverSettings.Trading.ReferenceSolValue;
            }

            if (!solToSwap.HasValue || solToSwap.Value <= 0M)
                return false;

            if (solToSwap.Value < GeneralConstants.MINIMAL_SOL_VALUE)
                solToSwap = GeneralConstants.MINIMAL_SOL_VALUE;

            _lastAttemptsDict[solToken.Address] = DateTime.UtcNow;

            var message = string.Empty;
            try
            {
                var result = await _jupiterClientService.SwapTokens(GeneralConstants.SOL_TOKEN_ADDRESS, solToken.Address, solToSwap.Value);

                message = result.IsSuccessful ? "<S>" : "<F>";
            }
            catch (Exception exp)
            {
                message = $"ERROR by BUY-Request ({exp.Message})";
            }

            var log = $"BOT: BUY '{solToken.SolTokenInfo.Symbol}'; B-IND: {CommonUtilities.ToDefaultString(solToken.SolTokenIndicators.BuyIndicator, decimals: 2)}; Q: {CommonUtilities.ToDefaultString(solToSwap.Value)}; R: {message}";

            _jupiterClientService.LastSwapTransactionStatus = log;

            _logger.LogInformation(log);

            return true;
        }
    }
}