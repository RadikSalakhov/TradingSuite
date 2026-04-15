using TradingCoins.Application.Abstraction.GeneralHistoryServices;
using TradingCoins.Application.Abstraction.TelegramServices;
using TradingCoins.Application.Abstraction.TradingCoinsServices;
using TradingCoins.Application.Abstraction.TransactionsAggregationServices;
using TradingCoins.Server.WorkerHandlers;

namespace TradingCoins.Server.Workers
{
    public class CommonWorker : BackgroundService
    {
        private readonly ILogger<CommonWorker> _logger;
        private readonly IWorkerHandler _workerHandler;

        private readonly ITelegramService _telegramService;
        private readonly ITransactionsAggregationService _transactionsAggregationService;
        private readonly ITransactionsPnlAggregationService _transactionsPnlAggregationService;
        private readonly ITradingCoinsFavoritesService _tradingCoinsFavoritesService;
        private readonly IGeneralHistoryService _generalHistoryService;

        public CommonWorker(
            ILogger<CommonWorker> logger,
            IWorkerHandler workerHandler,
            ITelegramService telegramService,
            ITransactionsAggregationService transactionsAggregationService,
            ITransactionsPnlAggregationService transactionsPnlAggregationService,
            ITradingCoinsFavoritesService tradingCoinsFavoritesService,
            IGeneralHistoryService generalHistoryService)
        {
            _logger = logger;
            _workerHandler = workerHandler;
            _telegramService = telegramService;
            _transactionsAggregationService = transactionsAggregationService;
            _transactionsPnlAggregationService = transactionsPnlAggregationService;
            _tradingCoinsFavoritesService = tradingCoinsFavoritesService;
            _generalHistoryService = generalHistoryService;
        }

        public override async Task StartAsync(CancellationToken cancellationToken)
        {
            _workerHandler.RegisterAction<CommonWorker>(500, onEvery500);

            _workerHandler.RegisterAction<CommonWorker>(1000, onEvery1000);

            //_workerHandler.RegisterAction<CommonWorker>(2000, onEvery2000);

            _workerHandler.RegisterAction<CommonWorker>(5000, onEvery5000);

            _workerHandler.RegisterAction<CommonWorker>(60000, onEvery60000);

            await base.StartAsync(cancellationToken);

            _logger.LogInformation($"{GetType()}: STARTED");
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _workerHandler.UnregisteredActions<CommonWorker>();

            await base.StopAsync(cancellationToken);

            _logger.LogInformation($"{GetType()}: STOPPED");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await _workerHandler.ProcessStepAsync<CommonWorker>();
            }
        }

        private async Task onEvery500()
        {
            await _telegramService.Process();
        }

        private async Task onEvery1000()
        {
            await _generalHistoryService.Process();
        }

        //private async Task onEvery2000()
        //{
        //    await _transactionsPnlAggregationService.Process();
        //}

        private async Task onEvery5000()
        {
            await _transactionsAggregationService.Process();
        }

        private async Task onEvery60000()
        {
            await _tradingCoinsFavoritesService.Process();
        }
    }
}