using Microsoft.Extensions.Options;
using TradingCoins.Application.Abstraction.CoinGeckoServices;
using TradingCoins.Application.Configuration;
using TradingCoins.Server.WorkerHandlers;

namespace TradingCoins.Server.Workers
{
    public class CoinGeckoWorker : BackgroundService
    {
        private readonly ILogger<CoinGeckoWorker> _logger;

        private readonly IServiceProvider _serviceProvider;

        private readonly IWorkerHandler _workerHandler;

        private readonly ICoinGeckoFavoritesService _coinGeckoFavoritesService;

        private readonly ICoinGeckoPricesService _coinGeckoPricesService;

        private readonly CoinGeckoOptions _coinGeckoOptions;

        private int _updateIndex;

        public CoinGeckoWorker(
            ILogger<CoinGeckoWorker> logger,
            IServiceProvider serviceProvider,
            IWorkerHandler workerHandler,
            ICoinGeckoFavoritesService coinGeckoFavoritesService,
            ICoinGeckoPricesService coinGeckoPricesService,
            IOptions<CoinGeckoOptions> coinGeckoOptions)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _workerHandler = workerHandler;
            _coinGeckoFavoritesService = coinGeckoFavoritesService;
            _coinGeckoPricesService = coinGeckoPricesService;

            _coinGeckoOptions = coinGeckoOptions.Value;
        }

        public override async Task StartAsync(CancellationToken cancellationToken)
        {
            _workerHandler.RegisterAction<CoinGeckoWorker>(_coinGeckoOptions.ApiCallPeriodMS, onEvery_Update);

            await base.StartAsync(cancellationToken);

            _logger.LogInformation($"{GetType()}: STARTED");
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _workerHandler.UnregisteredActions<CoinGeckoWorker>();

            await base.StopAsync(cancellationToken);

            _logger.LogInformation($"{GetType()}: STOPPED");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await _workerHandler.ProcessStepAsync<CoinGeckoWorker>();
            }
        }

        private async Task onEvery_Update()
        {
            try
            {
                if (_updateIndex == 0)
                    await _coinGeckoFavoritesService.Process();

                if (_updateIndex == 1)
                    await _coinGeckoPricesService.Process();
            }
            finally
            {
                _updateIndex++;
                if (_updateIndex > 1)
                    _updateIndex = 0;
            }
        }
    }
}