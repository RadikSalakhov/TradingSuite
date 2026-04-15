using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TradingCoins.Application.Abstraction.InfrastructureServices;
using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Application.Abstraction.TelegramServices;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Settings;
using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Application.Services.TelegramServices
{
    public class TelegramService : ITelegramService
    {
        private const double PROCESS_PERIOD_MS = 2000;

        private readonly ILogger<TelegramService> _logger;

        private readonly IServiceProvider _serviceProvider;

        private readonly ICacheService _cacheService;

        private readonly ITelegramClientService _telegramClientService;

        private readonly HashSet<string> _processedPnl = new HashSet<string>();

        private readonly HashSet<string> _processedPnlLocalA = new HashSet<string>();

        private readonly HashSet<string> _processedPnlLocalB = new HashSet<string>();

        private readonly HashSet<string> _processedChangeA = new HashSet<string>();

        private readonly HashSet<string> _processedChangeB = new HashSet<string>();

        private readonly HashSet<string> _processedSuspendedTransactions = new HashSet<string>();

        private DateTime _lastProcessDT = DateTime.MinValue;

        public TelegramService(
            ILogger<TelegramService> logger,
            IServiceProvider serviceProvider,
            ICacheService cacheService,
            ITelegramClientService telegramClientService)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _cacheService = cacheService;
            _telegramClientService = telegramClientService;
        }

        public async Task Process()
        {
            await _telegramClientService.ProcessMessages();

            if ((DateTime.UtcNow - _lastProcessDT).TotalMilliseconds < PROCESS_PERIOD_MS)
                return;

            try
            {
                var serverSettings = _cacheService.ServerSettings.Get();

                await tryProcessPnl(serverSettings);

                await tryProcessLocalA(serverSettings);

                await tryProcessLocalB(serverSettings);

                await tryProcessChangeA(serverSettings);

                await tryProcessChangeB(serverSettings);

                await tryProcessSuspendedTransactions(serverSettings);

                await tryProcessCustomerWallets();
            }
            finally
            {
                _lastProcessDT = DateTime.UtcNow;
            }
        }

        private async Task tryProcessPnl(ServerSettings serverSettings)
        {
            await tryProcessGeneral(
                serverSettings.Telegram.PnlEnabled,
                v => serverSettings.Threshold.ValidatePnlThreshold(v, serverSettings),
                _processedPnl,
                "PNL",
                solToken => solToken.GetPnlCoeff(),
                convertToPercent: true);
        }

        private async Task tryProcessLocalA(ServerSettings serverSettings)
        {
            await tryProcessGeneral(
                serverSettings.Telegram.LocalAEnabled,
                v => serverSettings.Threshold.ValidateLocalAThreshold(v, serverSettings),
                _processedPnlLocalA,
                "LOCAL-A",
                solToken => solToken.GetLocalPnlCoeff(),
                convertToPercent: true);
        }

        private async Task tryProcessLocalB(ServerSettings serverSettings)
        {
            await tryProcessGeneral(
                serverSettings.Telegram.LocalBEnabled,
                v => serverSettings.Threshold.ValidateLocalBThreshold(v, serverSettings),
                _processedPnlLocalB,
                "LOCAL-B",
                solToken => solToken.GetLocalPnlCoeff(),
                convertToPercent: true);
        }

        private async Task tryProcessChangeA(ServerSettings serverSettings)
        {
            await tryProcessGeneral(
                serverSettings.Telegram.ChangeAEnabled,
                v => serverSettings.Threshold.ValidateChangeAThreshold(v, serverSettings),
                _processedChangeA,
                "CHANGE-A",
                solToken => solToken.GetChangeCoeff(),
                convertToPercent: true);
        }

        private async Task tryProcessChangeB(ServerSettings serverSettings)
        {
            await tryProcessGeneral(
                serverSettings.Telegram.ChangeBEnabled,
                v => serverSettings.Threshold.ValidateChangeBThreshold(v, serverSettings),
                _processedChangeB,
                "CHANGE-B",
                solToken => solToken.GetChangeCoeff(),
                convertToPercent: true);
        }

        private async Task tryProcessSuspendedTransactions(ServerSettings serverSettings)
        {
            await tryProcessGeneral(
                serverSettings.Telegram.SuspendedTransactionsEnabled,
                v => serverSettings.Threshold.ValidateSuspendedTransactionsThreshold(v, serverSettings),
                _processedSuspendedTransactions,
                "SUSPENDED",
                solToken => solToken.SolTokenInfo.TxnsTotal.H24,
                convertToPercent: false);
        }

        private async Task tryProcessCustomerWallets()
        {
            using var scope = _serviceProvider.CreateScope();

            var customerWalletRepository = scope.ServiceProvider.GetRequiredService<ICustomerWalletRepositoryService>();

            var customerWallets = await customerWalletRepository.GetBySource(CustomerWalletSource.CustomerRequest, notificationSent: false);
            foreach (var customerWallet in customerWallets)
            {
                await _telegramClientService.EnqueueMessage($"New Customer Wallet Request: {customerWallet.Address}");

                customerWallet.NotificationSent = true;

                await customerWalletRepository.CreateOrUpdate(customerWallet);
            }
        }

        private async Task tryProcessGeneral(bool enabled, Func<SolTokenEntity, bool> solTokenFilter, HashSet<string> processed, string caption, Func<SolTokenEntity, decimal> solTokenGetValue, bool convertToPercent)
        {
            if (!enabled)
                return;

            var solTokensDict = _cacheService.SolToken.GetDictByPredicate(solTokenFilter);

            //Add New
            foreach (var kvp in solTokensDict)
            {
                if (processed.Contains(kvp.Key))
                    continue;

                var solToken = kvp.Value;

                var coeff = solTokenGetValue(solToken);

                var str = convertToPercent
                    ? CommonUtilities.ToPercentageString(coeff, decimals: 1, includeSign: true)
                    : CommonUtilities.ToDefaultString(coeff, decimals: 0);

                var message = $"{caption}: {solToken.GetDescription()}: {str}";

                await _telegramClientService.EnqueueMessage(message);

                processed.Add(kvp.Key);
            }

            //Remove Old
            foreach (var address in processed.ToArray())
            {
                if (!solTokensDict.ContainsKey(address))
                    processed.Remove(address);
            }
        }
    }
}