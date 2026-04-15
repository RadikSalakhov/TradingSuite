using Microsoft.Extensions.Options;
using TradingCoins.Application.Abstraction.CoinGeckoServices;
using TradingCoins.Application.Abstraction.InfrastructureServices;
using TradingCoins.Application.Abstraction.JupiterServices;
using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Application.Abstraction.SolnetServices;
using TradingCoins.Application.Abstraction.TradingBotServices;
using TradingCoins.Application.Configuration;
using TradingCoins.Application.Services.TradingBotServices;
using TradingCoins.Server.WorkerHandlers;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;

namespace TradingCoins.Server.Workers
{
    public class TradingWorker : BackgroundService
    {
        private readonly ILogger<TradingWorker> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly GeneralOptions _generalOptions;
        private readonly IWorkerHandler _workerHandler;
        private readonly ICacheService _serverCache;
        private readonly IJupiterTokenInfoService _jupiterTokenInfoService;
        private readonly IJupiterClientService _jupiterClientService;
        private readonly ICoinGeckoPricesService _coinGeckoPricesService;
        private readonly ISolnetTokensService _solnetTokensService;
        private readonly ISolnetTransactionsService _solnetTransactionsService;

        private readonly ITradingBotService? _tradingBotService;

        private readonly GridTradingBotService _gridTradingBotService;

        private readonly ProfitTokenBotService _profitTokenBotService;

        private DateTime _lastCommitePnlDT;
        private decimal? _lastCommitedDayPnl;
        private decimal? _lastCommitedMonthPnl;
        private decimal? _lastCommitedYearPnl;

        public TradingWorker(ILogger<TradingWorker> logger,
            IServiceProvider serviceProvider,
            IOptions<GeneralOptions> generalOptions,
            IWorkerHandler workerHandler,
            ICacheService serverCache,
            IJupiterTokenInfoService jupiterTokenInfoService,
            IJupiterClientService jupiterClientService,
            ICoinGeckoPricesService coinGeckoPricesService,
            ISolnetTokensService solnetTokensService,
            ISolnetTransactionsService solnetTransactionsService)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _generalOptions = generalOptions.Value;
            _workerHandler = workerHandler;
            _serverCache = serverCache;
            _jupiterTokenInfoService = jupiterTokenInfoService;
            _jupiterClientService = jupiterClientService;
            _coinGeckoPricesService = coinGeckoPricesService;
            _solnetTokensService = solnetTokensService;
            _solnetTransactionsService = solnetTransactionsService;

            if (_generalOptions.TradingBotService == nameof(TradingBotAService))
                _tradingBotService = (TradingBotAService)ActivatorUtilities.CreateInstance(serviceProvider, typeof(TradingBotAService));
            else if (_generalOptions.TradingBotService == nameof(TradingBotBService))
                _tradingBotService = (TradingBotBService)ActivatorUtilities.CreateInstance(serviceProvider, typeof(TradingBotBService));

            _gridTradingBotService = (GridTradingBotService)ActivatorUtilities.CreateInstance(serviceProvider, typeof(GridTradingBotService));

            _profitTokenBotService = (ProfitTokenBotService)ActivatorUtilities.CreateInstance(serviceProvider, typeof(ProfitTokenBotService));
        }

        public override async Task StartAsync(CancellationToken cancellationToken)
        {
            _workerHandler.RegisterAction<TradingWorker>(500, onEvery500);

            _workerHandler.RegisterAction<TradingWorker>(1000, onEvery1000);

            _workerHandler.RegisterAction<TradingWorker>(1000, onEveryTradingStep);

            _workerHandler.RegisterAction<TradingWorker>(60000, onEveryProfitTokenBotStep);

            await base.StartAsync(cancellationToken);

            _logger.LogInformation($"{GetType()}: STARTED");
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _workerHandler.UnregisteredActions<TradingWorker>();

            await base.StopAsync(cancellationToken);

            _logger.LogInformation($"{GetType()}: STOPPED");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await _workerHandler.ProcessStepAsync<TradingWorker>();
            }
        }

        private async Task onEvery500()
        {
            if (_workerHandler.WorkerDT.Date != _lastCommitePnlDT.Date)
            {
                invalidateCachedPNLs();
                _lastCommitePnlDT = _workerHandler.WorkerDT;
            }

            var serverStatus = await getServerStatus();
            if (serverStatus != null)
                await _serverCache.ServerStatus.UpdateAsync(serverStatus);
        }

        private async Task onEvery1000()
        {
            using var scope = _serviceProvider.CreateScope();

            var settingsItemRepository = scope.ServiceProvider.GetRequiredService<ISettingsItemRepositoryService>();

            var serverSettings = await settingsItemRepository.LoadServerSettings();

            if (serverSettings != null)
                await _serverCache.ServerSettings.UpdateAsync(serverSettings);
        }

        private async Task onEveryTradingStep()
        {
            if (_tradingBotService != null)
                await _tradingBotService.Process();

            await _gridTradingBotService.Process();
        }

        private async Task onEveryProfitTokenBotStep()
        {
            await _profitTokenBotService.Process();
        }

        private void invalidateCachedPNLs()
        {
            _lastCommitedDayPnl = null;
            _lastCommitedMonthPnl = null;
            _lastCommitedYearPnl = null;
        }

        private async Task<ServerStatusEntity> getServerStatus()
        {
            var serverSettings = _serverCache.ServerSettings.Get();

            var activeTokensAmount = _serverCache.SolToken.GetCountByPredicate(
                solToken =>
                    !solToken.IsSpecialToken() &&
                    !solToken.SolTokenSettings.IsMarkedSPO &&
                    solToken.SolTokenSettings.TradingBotEnabled);

            var currentPNL = new PNLEntry
            {
                Negative = _serverCache.SolToken.GetCurrentPNL(mode: false),
                Positive = _serverCache.SolToken.GetCurrentPNL(mode: true),
                Total = _serverCache.SolToken.GetCurrentPNL(mode: null)
            };

            var commitedPNL = new PNLEntry
            {
                Negative = _serverCache.SolToken.GetCommitedPNL(mode: false),
                Positive = _serverCache.SolToken.GetCommitedPNL(mode: true),
                Total = _serverCache.SolToken.GetCommitedPNL(mode: null)
            };

            var solPriceUSD = _jupiterTokenInfoService.SolPriceUSD;
            var trxPriceUSD = _coinGeckoPricesService.TrxPriceUSD;

            var solPriceTRX = trxPriceUSD > 0M ? solPriceUSD / trxPriceUSD : 0M;

            var result = new ServerStatusEntity
            {
                IsProduction = _generalOptions.IsProduction,
                Version = _generalOptions.Version,
                ServerTime = DateTime.UtcNow,
                ActiveTokensAmount = activeTokensAmount,
                LastSwapTransactionStatus = _jupiterClientService.LastSwapTransactionStatus,
                LastDashToken = _solnetTransactionsService.LastDashToken,
                SolPriceUSD = solPriceUSD,
                SolPriceTRX = solPriceTRX,
                SolnetClientStatus = _solnetTokensService.Status,
                CurrentPNL = currentPNL,
                CommitedPNL = commitedPNL
            };

            return result;
        }
    }
}