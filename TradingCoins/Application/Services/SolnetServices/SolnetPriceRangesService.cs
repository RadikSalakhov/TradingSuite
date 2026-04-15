using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Application.Abstraction.SolnetServices;
using TradingCoins.Shared.Abstraction;

namespace TradingCoins.Application.Services.SolnetServices
{
    public class SolnetPriceRangesService : ISolnetPriceRangesService
    {
        private readonly ILogger<SolnetPriceRangesService> _logger;

        private readonly IServiceProvider _serviceProvider;

        private readonly ICacheService _serverCache;

        public SolnetPriceRangesService(
            ILogger<SolnetPriceRangesService> logger,
            IServiceProvider serviceProvider,
            ICacheService serverCache)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _serverCache = serverCache;
        }

        public async Task ProcessPriceRanges()
        {
            var serverSettings = _serverCache.ServerSettings.Get();

            using var scope = _serviceProvider.CreateScope();
            var solTokenPriceRangeRepository = scope.ServiceProvider.GetRequiredService<ISolTokenPriceRangeRepositoryService>();

            var solTokens = _serverCache.SolToken.GetNotMarkedSPOTokens();

            foreach (var solToken in solTokens)
            {
                if (!solToken.IsValid())
                    continue;

                var currentPrice = solToken.SolTokenInfo.PriceSolDecimal;
                if (currentPrice <= 0M)
                    continue;

                if (solToken.SolTokenPriceRange.TryUpdateCurrentPrice(currentPrice))
                {
                    await solTokenPriceRangeRepository.CreateOrUpdate(solToken.SolTokenPriceRange);
                }
            }
        }
    }
}