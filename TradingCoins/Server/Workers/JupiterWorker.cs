using Microsoft.Extensions.Options;
using TradingCoins.Application.Abstraction.JupiterServices;
using TradingCoins.Application.Configuration;
using TradingCoins.Server.WorkerHandlers;

namespace TradingCoins.Server.Workers
{
    public class JupiterWorker : BackgroundService
    {
        private readonly ILogger<JupiterWorker> _logger;

        private readonly IServiceProvider _serviceProvider;

        private readonly JupiterOptions _jupiterOptions;

        private readonly RaydiumOptions _raydiumOptions;

        private readonly IWorkerHandler _workerHandler;

        private readonly IJupiterTokenInfoService _jupiterTokenInfoService;

        private readonly IJupiterFavoritesService _jupiterFavoritesService;

        private readonly IRaydiumTokensService _raydiumTokensService;

        public JupiterWorker(
            ILogger<JupiterWorker> logger,
            IServiceProvider serviceProvider,
            IOptions<JupiterOptions> jupiterOptions,
            IOptions<RaydiumOptions> raydiumOptions,
            IWorkerHandler workerHandler,
            IJupiterTokenInfoService jupiterTokenInfoService,
            IJupiterFavoritesService jupiterFavoritesService,
            IRaydiumTokensService raydiumTokensService)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _jupiterOptions = jupiterOptions.Value;
            _raydiumOptions = raydiumOptions.Value;
            _workerHandler = workerHandler;
            _jupiterTokenInfoService = jupiterTokenInfoService;
            _jupiterFavoritesService = jupiterFavoritesService;
            _raydiumTokensService = raydiumTokensService;
        }

        public override async Task StartAsync(CancellationToken cancellationToken)
        {
            _workerHandler.RegisterAction<JupiterWorker>(_jupiterOptions.PeriodMS, onEvery_JupiterUpdate);

            _workerHandler.RegisterAction<JupiterWorker>(_raydiumOptions.PeriodMS, onEvery_RaydiumUpdate);

            await base.StartAsync(cancellationToken);

            _logger.LogInformation($"{GetType()}: STARTED");
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _workerHandler.UnregisteredActions<JupiterWorker>();

            await base.StopAsync(cancellationToken);

            _logger.LogInformation($"{GetType()}: STOPPED");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await _workerHandler.ProcessStepAsync<JupiterWorker>();
            }
        }

        private async Task onEvery_JupiterUpdate()
        {
            if (await _jupiterFavoritesService.Process())
                return;

            await _jupiterTokenInfoService.Process();
        }

        private async Task onEvery_RaydiumUpdate()
        {
            await _raydiumTokensService.Process();
        }
    }
}