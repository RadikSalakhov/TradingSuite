using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Services;

namespace TradingCoins.Shared
{
    public static class SharedServicesRegistration
    {
        public static IServiceCollection AddSharedServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<ICacheService, CacheService>();

            return services;
        }
    }
}