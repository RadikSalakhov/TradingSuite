using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Json.Nodes;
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
    public class TradingBotAService : ITradingBotService
    {
        private const decimal REF_SOL_BALANCE = 0.25M;

        private const int WAIT_SECONDS = 30;

        private const int SLEEP_MS = 100;

        private readonly ILogger<TradingBotAService> _logger;

        private readonly IServiceProvider _serviceProvider;

        private readonly ICacheService _cacheService;

        private readonly GeneralOptions _generalOptions;

        private readonly IJupiterClientService _jupiterClientService;

        private readonly ISolnetTokensService _solnetTokensService;

        private readonly Dictionary<string, DateTime> _lastAttemptsDict = new Dictionary<string, DateTime>();

        private DateTime _lastReduceAttempt;

        public TradingBotAService(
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
            var specialTokens = new List<SolTokenEntity>();

            foreach (var solToken in sourceSolTokens)
            {
                if (!solToken.IsValid())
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

                if (solToken.IsSpecialToken())
                    specialTokens.Add(solToken);
                else
                    filteredSolTokens.Add(solToken);
            }

            if (serverSettings.Control.ReduceEnabled)
                await tryProcessReduce(filteredSolTokens);

            foreach (var solToken in filteredSolTokens)
            {
                if (serverSettings.Trading.SellTokensWithSecurityIssues && solToken.SolTokenInfo.HasSecurityIssues)
                {
                    if (await trySellAllWithProfit(solToken, serverSettings))
                        await Task.Delay(SLEEP_MS);

                    continue;
                }

                if (solToken.IsElegibleForRestore(serverSettings))
                {
                    if (await processRestore(solToken, serverSettings))
                        await Task.Delay(SLEEP_MS);

                    continue;
                }

                if (await processSell(solToken, serverSettings, forceSell: false, sellAll: false))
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

            await processSpecialTokens(specialTokens, serverSettings);

            return true;
        }

        #region SELL

        private async Task<bool> processSell(SolTokenEntity solToken, ServerSettings serverSettings, bool forceSell, bool sellAll)
        {
            var totalPnl = solToken.GetTotalPnlSol();
            if (totalPnl <= 0M)
                return false;

            var pnlCeoff = solToken.GetPnlCoeff();

            var sellValidated = forceSell;

            if (!sellValidated)
            {
                if (serverSettings.AutoSell.UseIndicator)
                {
                    var sellIndicator = solToken.SolTokenIndicators.SellIndicator;
                    if (sellIndicator >= serverSettings.AutoSell.IndicatorThreshold)
                        sellValidated = true;
                }
                else
                {
                    if (pnlCeoff >= serverSettings.AutoSell.AutoSellThreshold)
                        sellValidated = true;
                }
            }

            if (!sellValidated)
            {
                if (validateThresholdSell(solToken, serverSettings))
                    sellValidated = true;
            }

            if (!sellValidated)
                return false;

            _lastAttemptsDict[solToken.Address] = DateTime.UtcNow;

            var quantityDecimal = (sellAll ? 1M : 0.5M) * solToken.GetQuantityDecimal();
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

            var log = $"BOT: SELL '{solToken.SolTokenInfo.Symbol}'; PNL: {CommonUtilities.ToPercentageString(pnlCeoff, decimals: 1)}; Q: {CommonUtilities.ToDefaultString(quantityDecimal)}; R: {message}";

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

        private static bool validateThresholdSell(SolTokenEntity solToken, ServerSettings serverSettings)
        {
            if (solToken == null || !solToken.IsValid())
                return false;

            if (solToken.SolTokenSettings.IsFrozen)
                return false;

            var pnlCeoff = solToken.GetPnlCoeff();
            if (pnlCeoff <= 0M)
                return false;

            if (serverSettings.Trading.LocalAThresholdEnabled)
            {
                if (serverSettings.Threshold.CompareLocalAThreshold(solToken, serverSettings) > 0)
                    return true;
            }

            if (serverSettings.Trading.LocalBThresholdEnabled)
            {
                if (serverSettings.Threshold.CompareLocalBThreshold(solToken, serverSettings) > 0)
                    return true;
            }

            return false;
        }

        private async Task<bool> tryProcessReduce(IEnumerable<SolTokenEntity> filteredSolTokens)
        {
            if (!filteredSolTokens.Any())
                return false;

            var solBalance = _solnetTokensService.Status.SolBalance;
            if (solBalance <= 0M || solBalance >= 2 * REF_SOL_BALANCE)
                return false;

            var elapsedSeconds = (DateTime.UtcNow - _lastReduceAttempt).TotalSeconds;
            if (elapsedSeconds < WAIT_SECONDS)
                return false;

            _lastReduceAttempt = DateTime.UtcNow;

            var solToken = filteredSolTokens
                .OrderByDescending(v => v.GetValueSol())
                .First();

            var quantityDecimal = 0.5M * solToken.GetQuantityDecimal();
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
                message = $"ERROR by REDUCE-Request ({exp.Message})";
            }

            var log = $"BOT: REDUCE '{solToken.SolTokenInfo.Symbol}'; VAL: {CommonUtilities.ToDefaultString(solToken.GetValueSol(), decimals: 4)}; Q: {CommonUtilities.ToDefaultString(quantityDecimal)}; R: {message}";

            _jupiterClientService.LastSwapTransactionStatus = log;

            _logger.LogInformation(log);

            return true;
        }

        private async Task<bool> pauseSolToken(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return false;

            using var scope = _serviceProvider.CreateScope();

            var solTokenSettingsRepository = scope.ServiceProvider.GetRequiredService<ISolTokenSettingsRepositoryService>();

            var solTokenSettings = await solTokenSettingsRepository.GetByKey(new SolTokenSettingsKey(address));
            if (solTokenSettings == null)
                return false;

            solTokenSettings.TradingBotEnabled = false;
            solTokenSettings.IsSuspended = true;

            await solTokenSettingsRepository.CreateOrUpdate(solTokenSettings);

            return true;
        }

        #endregion

        #region BUY

        private async Task<bool> processRestore(SolTokenEntity solToken, ServerSettings serverSettings)
        {
            if (_solnetTokensService.Status.SolBalance < REF_SOL_BALANCE)
                return false;

            var solValue = solToken.GetValueSol();
            if (solValue < GeneralConstants.MINIMAL_SOL_VALUE)
                solValue = GeneralConstants.MINIMAL_SOL_VALUE;

            _lastAttemptsDict[solToken.Address] = DateTime.UtcNow;

            var message = string.Empty;
            try
            {
                var result = await _jupiterClientService.SwapTokens(GeneralConstants.SOL_TOKEN_ADDRESS, solToken.Address, solValue);

                message = result.IsSuccessful ? "<S>" : "<F>";
            }
            catch (Exception exp)
            {
                message = $"ERROR by RESTORE-Request ({exp.Message})";
            }

            var log = $"BOT: RESTORE '{solToken.SolTokenInfo.Symbol}'; Q: {CommonUtilities.ToDefaultString(solValue)}; R: {message}";

            _jupiterClientService.LastSwapTransactionStatus = log;

            _logger.LogInformation(log);

            return true;
        }

        private async Task<bool> processBuy(SolTokenEntity solToken, ServerSettings serverSettings)
        {
            if (_solnetTokensService.Status.SolBalance < REF_SOL_BALANCE)
                return false;

            var buyValidated = validateBuy(solToken, serverSettings, _solnetTokensService.Status.SolBalance);
            if (!buyValidated)
            {
                if (validateThresholdBuy(solToken, serverSettings))
                    buyValidated = true;
            }

            if (!buyValidated)
                return false;

            var solValue = solToken.GetValueSol();
            if (solValue < GeneralConstants.MINIMAL_SOL_VALUE)
                solValue = GeneralConstants.MINIMAL_SOL_VALUE;

            _lastAttemptsDict[solToken.Address] = DateTime.UtcNow;

            var message = string.Empty;
            try
            {
                var result = await _jupiterClientService.SwapTokens(GeneralConstants.SOL_TOKEN_ADDRESS, solToken.Address, solValue);

                message = result.IsSuccessful ? "<S>" : "<F>";
            }
            catch (Exception exp)
            {
                message = $"ERROR by BUY-Request ({exp.Message})";
            }

            var log = $"BOT: BUY '{solToken.SolTokenInfo.Symbol}'; B-IND: {CommonUtilities.ToDefaultString(solToken.SolTokenIndicators.BuyIndicator, decimals: 2)}; Q: {CommonUtilities.ToDefaultString(solValue)}; R: {message}";

            _jupiterClientService.LastSwapTransactionStatus = log;

            _logger.LogInformation(log);

            return true;
        }

        private static bool validateThresholdBuy(SolTokenEntity solToken, ServerSettings serverSettings)
        {
            if (solToken == null || !solToken.IsValid())
                return false;

            if (!solToken.SolTokenInfo.HasOrganicScore())
                return false;

            var solValue = solToken.GetValueSol();
            if (solValue > serverSettings.Trading.MaxSolValue)
                return false;

            if (serverSettings.Trading.LocalAThresholdEnabled)
            {
                if (serverSettings.Threshold.CompareLocalAThreshold(solToken, serverSettings) < 0)
                    return true;
            }

            if (serverSettings.Trading.LocalBThresholdEnabled)
            {
                if (serverSettings.Threshold.CompareLocalBThreshold(solToken, serverSettings) < 0)
                    return true;
            }

            return false;
        }

        private static bool validateBuy(SolTokenEntity solToken, ServerSettings serverSettings, decimal solBalance)
        {
            if (solToken == null || !solToken.IsValid())
                return false;

            var solValue = solToken.GetValueSol();
            if (solValue > serverSettings.Trading.MaxSolValue)
                return false;

            if (serverSettings.AutoBuy.UseIndicator)
            {
                var buyIndicator = solToken.SolTokenIndicators.BuyIndicator;

                var buyIndicatorThreshold = solToken.SolTokenInfo.HasOrganicScore()
                    ? serverSettings.AutoBuy.IndicatorAThreshold
                    : serverSettings.AutoBuy.IndicatorBThreshold;

                if (buyIndicator < buyIndicatorThreshold)
                    return false;
            }
            else
            {
                var pnlCeoff = solToken.GetPnlCoeff();
                if (pnlCeoff > serverSettings.AutoBuy.AutoBuyThreshold)
                    return false;
            }

            return true;
        }

        #endregion

        #region SPECIAL

        private async Task processSpecialTokens(IEnumerable<SolTokenEntity> solTokens, ServerSettings serverSettings)
        {
            if (solTokens == null)
                return;

            foreach (var solToken in solTokens)
                await processSpecialToken(solToken, serverSettings);
        }

        private async Task<bool> processSpecialToken(SolTokenEntity solToken, ServerSettings serverSettings)
        {
            if (solToken == null || !solToken.IsValid())
                return false;

            if (!solToken.IsManualTradingOnly())
                return false;

            if (_solnetTokensService.Status.SolBalance < REF_SOL_BALANCE)
                return false;

            var localPnlCoeff = solToken.GetLocalPnlCoeff();
            if (localPnlCoeff <= serverSettings.GridTrading.BuyPnlThreshold)
            {
                _lastAttemptsDict[solToken.Address] = DateTime.UtcNow;

                var message = string.Empty;
                try
                {
                    var result = await _jupiterClientService.SwapTokens(GeneralConstants.SOL_TOKEN_ADDRESS, solToken.Address, serverSettings.GridTrading.StepSolValue);

                    message = result.IsSuccessful ? "<S>" : "<F>";
                }
                catch (Exception exp)
                {
                    message = $"ERROR by SPECIAL-BUY-Request ({exp.Message})";
                }

                var log = $"SPECIAL: BUY '{solToken.SolTokenInfo.Symbol}'; LocalPNL: {CommonUtilities.ToPercentageString(localPnlCoeff, decimals: 2)}; R: {message}";

                _jupiterClientService.LastSwapTransactionStatus = log;

                _logger.LogInformation(log);
            }
            else if (localPnlCoeff >= serverSettings.GridTrading.SellPnlThreshold)
            {
                _lastAttemptsDict[solToken.Address] = DateTime.UtcNow;

                var quantityDecimal = 0.5M * solToken.GetQuantityDecimal();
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
                    message = $"ERROR by SPECIAL-SELL-Request ({exp.Message})";
                }

                var log = $"SPECIAL: SELL '{solToken.SolTokenInfo.Symbol}'; LocalPNL: {CommonUtilities.ToPercentageString(localPnlCoeff, decimals: 2)}; Q: {CommonUtilities.ToDefaultString(quantityDecimal)}; R: {message}";

                _jupiterClientService.LastSwapTransactionStatus = log;

                _logger.LogInformation(log);
            }

            return true;
        }

        #endregion
    }
}