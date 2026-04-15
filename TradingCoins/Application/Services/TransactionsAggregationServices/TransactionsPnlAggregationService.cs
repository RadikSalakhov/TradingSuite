using Microsoft.Extensions.Logging;
using TradingCoins.Application.Abstraction.TransactionsAggregationServices;
using TradingCoins.Shared.Abstraction;

namespace TradingCoins.Application.Services.TransactionsAggregationServices
{
    public class TransactionsPnlAggregationService : ITransactionsPnlAggregationService
    {
        private readonly ILogger<TransactionsPnlAggregationService> _logger;

        private readonly IServiceProvider _serviceProvider;

        private readonly ICacheService _cacheService;

        public TransactionsPnlAggregationService(
            ILogger<TransactionsPnlAggregationService> logger,
            IServiceProvider serviceProvider,
            ICacheService cacheService)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _cacheService = cacheService;
        }

        public async Task Process()
        {
        }
    }
}