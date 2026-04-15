using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TradingCoins.Application.Abstraction.InfrastructureServices;
using TradingCoins.Application.Abstraction.SolnetServices;
using TradingCoins.Application.Abstraction.TradingBotServices;
using TradingCoins.Application.Configuration;
using TradingCoins.Shared;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;

namespace TradingCoins.Application.Services.TradingBotServices
{
    public class ProfitTokenBotService : ITradingBotService
    {
        private readonly object _lockObj = new object();

        private readonly ILogger<ProfitTokenBotService> _logger;

        private readonly IServiceProvider _serviceProvider;

        private readonly ICacheService _cacheService;

        private readonly IJupiterClientService _jupiterClientService;

        private readonly ISolnetTransactionsService _solnetTransactionsService;

        private decimal _pendingProfit;

        private int _profitTokenIndex;

        public ProfitTokenBotService(
           ILogger<ProfitTokenBotService> logger,
           IServiceProvider serviceProvider,
           IConfiguration configuration,
           IOptions<GeneralOptions> generalOptions,
           ICacheService cacheService,
           IJupiterClientService jupiterClientService,
           ISolnetTransactionsService solnetTransactionsService)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _cacheService = cacheService;
            _jupiterClientService = jupiterClientService;
            _solnetTransactionsService = solnetTransactionsService;

            _solnetTransactionsService.ProfitMade += solnetTransactionsService_ProfitMade;
        }

        public async Task<bool> Process()
        {
            var profitToProcess = 0M;

            lock (_lockObj)
            {
                profitToProcess = _pendingProfit;
            }

            if (profitToProcess < GeneralConstants.MINIMAL_SOL_VALUE)
                return false;

            var serverSettings = _cacheService.ServerSettings.Get();
            if (!serverSettings.Control.TradingBotEnabled)
                return false;

            var amount = GeneralConstants.ProfitTokens.Count;

            if (amount == 0)
                return false;

            var quantityStep = profitToProcess / amount;

            var profitToken = getNextProfitToken();
            if (profitToken == null)
                return false;

            var result = await _jupiterClientService.SwapTokens(GeneralConstants.SOL_TOKEN_ADDRESS, profitToken.Address, quantityStep);
            if (result != null && result.IsSuccessful)
            {
                lock (_lockObj)
                {
                    _pendingProfit -= quantityStep;

                    if (_pendingProfit < 0M)
                        _pendingProfit = 0M;
                }
            }

            return true;
        }

        private SolTokenEntity? getNextProfitToken()
        {
            if (!GeneralConstants.ProfitTokens.Any())
                return null;

            for (var i = 0; i < GeneralConstants.ProfitTokens.Count; i++)
            {
                _profitTokenIndex++;
                if (_profitTokenIndex >= GeneralConstants.ProfitTokens.Count)
                    _profitTokenIndex = 0;

                var address = GeneralConstants.ProfitTokens.ElementAt(_profitTokenIndex);

                var profitToken = _cacheService.SolToken.GetByKey(address);
                if (profitToken != null && profitToken.SolTokenSettings.TradingBotEnabled)
                    return profitToken;
            }

            return null;
        }

        private void solnetTransactionsService_ProfitMade(decimal profit)
        {
            if (profit <= 0M)
                return;

            lock (_lockObj)
            {
                _pendingProfit += 0.5M * profit;
            }
        }
    }
}