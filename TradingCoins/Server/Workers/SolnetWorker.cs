using Microsoft.Extensions.Options;
using TradingCoins.Application.Abstraction.SolnetServices;
using TradingCoins.Application.Configuration;
using TradingCoins.Application.Services.SolnetServices;
using TradingCoins.Server.WorkerHandlers;

namespace TradingCoins.Server.Workers
{
    public class SolnetWorker : BackgroundService
    {
        private readonly ILogger<SolnetWorker> _logger;

        private readonly IWorkerHandler _workerHandler;

        private readonly ISolnetTokensService _solnetTokensService;

        //private readonly ISolnetTokensDetailsService _solnetTokensDetailsService;

        private readonly ISolnetPriceRangesService _solnetPriceRangesService;

        private readonly ISolnetTransactionsService _solnetTransactionsService;

        private readonly ISolnetTransactionsHistoryService _solnetTransactionsHistoryService;

        //private readonly ISolnetTokenTrackerService _solnetTokenTrackerService;

        private readonly SolnetOptions _solnetOptions;

        private int _refreshPropertyIndex;

        private int _updateIndex;

        public SolnetWorker(ILogger<SolnetWorker> logger,
            IWorkerHandler workerHandler,
            ISolnetTokensService solnetTokensService,
            //ISolnetTokensDetailsService solnetTokensDetailsService,
            ISolnetPriceRangesService solnetPriceRangesService,
            ISolnetTransactionsService solnetTransactionsService,
            ISolnetTransactionsHistoryService solnetTransactionsHistoryService,
            //ISolnetTokenTrackerService solnetTokenTrackerService,
            IOptions<SolnetOptions> solnetOptions)
        {
            _logger = logger;
            _workerHandler = workerHandler;
            _solnetTokensService = solnetTokensService;
            //_solnetTokensDetailsService = solnetTokensDetailsService;
            _solnetPriceRangesService = solnetPriceRangesService;
            _solnetTransactionsService = solnetTransactionsService;
            _solnetTransactionsHistoryService = solnetTransactionsHistoryService;
            //_solnetTokenTrackerService = solnetTokenTrackerService;
            _solnetOptions = solnetOptions.Value;
        }

        public override async Task StartAsync(CancellationToken cancellationToken)
        {
            _workerHandler.RegisterAction<SolnetWorker>(1000, onEvery_1000);

            _workerHandler.RegisterAction<SolnetWorker>(2000, onEvery_RefreshPropertiesAsync);

            _workerHandler.RegisterAction<SolnetWorker>(5000, onEvery_RefreshBalance);

            _workerHandler.RegisterAction<SolnetWorker>(3000, onEvery_ProcessTokens);

            _workerHandler.RegisterAction<SolnetWorker>(5000, onEvery_ProcessPriceRanges);

            _workerHandler.RegisterAction<SolnetWorker>(1 * 60 * 60 * 1000, onEvery_CLeanUpTransactions);

            _workerHandler.RegisterAction<SolnetWorker>(_solnetOptions.ApiCallPeriodMS, onEvery_Update);

            _workerHandler.RegisterAction<SolnetWorker>(_solnetOptions.ApiHistoryCallPeriodMS, onEvery_UpdateSolnetHistory);

            //_workerHandler.RegisterAction<SolnetWorker>(10, onEvery_UpdateSolnetTokenTracker);

            await base.StartAsync(cancellationToken);

            _logger.LogInformation($"{GetType()}: STARTED");
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _workerHandler.UnregisteredActions<SolnetWorker>();

            await base.StopAsync(cancellationToken);

            _logger.LogInformation($"{GetType()}: STOPPED");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await _workerHandler.ProcessStepAsync<SolnetWorker>();
            }
        }

        private async Task onEvery_1000()
        {
            await _solnetTokensService.RefreshTransactionsAmount();
        }

        private async Task onEvery_RefreshPropertiesAsync()
        {
            try
            {
                if (_refreshPropertyIndex == 0)
                    await _solnetTokensService.RefreshLastValidBlockHeightAsync();
                else if (_refreshPropertyIndex == 1)
                    await _solnetTokensService.RefreshLastSlotAsync();
            }
            finally
            {
                _refreshPropertyIndex++;
                if (_refreshPropertyIndex > 1)
                    _refreshPropertyIndex = 0;
            }
        }

        private async Task onEvery_RefreshBalance()
        {
            await _solnetTokensService.RefreshSolBalanceAsync();
        }

        private async Task onEvery_ProcessTokens()
        {
            await _solnetTokensService.ProcessTokens();
        }

        private async Task onEvery_ProcessPriceRanges()
        {
            await _solnetPriceRangesService.ProcessPriceRanges();
        }

        private async Task onEvery_CLeanUpTransactions()
        {
            await _solnetTransactionsService.CleanUpTransactions();
        }

        private async Task onEvery_Update()
        {
            try
            {
                //if (_updateIndex == 0)
                //{
                //    if (!await _solnetTokensDetailsService.ProcessTokensDetails())
                //        _updateIndex++;
                //}

                if (_updateIndex == 0)
                {
                    if (!await _solnetTransactionsService.ProcessTransactions_Created())
                        _updateIndex++;
                }

                if (_updateIndex == 1)
                {
                    if (!await _solnetTransactionsService.ProcessTransactions_Processing())
                        _updateIndex++;
                }
            }
            finally
            {
                _updateIndex++;
                if (_updateIndex > 1)
                    _updateIndex = 0;
            }
        }

        private async Task onEvery_UpdateSolnetHistory()
        {
            await _solnetTransactionsHistoryService.Process();
        }

        //private async Task onEvery_UpdateSolnetTokenTracker()
        //{
        //    await _solnetTokenTrackerService.Process();
        //}
    }
}