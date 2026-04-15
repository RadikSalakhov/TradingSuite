using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TradingCoins.Application.Abstraction;
using TradingCoins.Application.Abstraction.InfrastructureServices;
using TradingCoins.Infrastructure.CoinGeckoClientServices;
using TradingCoins.Infrastructure.JupiterClientServices;
using TradingCoins.Infrastructure.RaydiumClientServices;
using TradingCoins.Infrastructure.SolnetClientServices;
using TradingCoins.Infrastructure.TelegramClientServices;

namespace TradingCoins.Infrastructure
{
    public static class InfrastructureServicesRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<ICoinGeckoClientService, CoinGeckoClientService>();

            services.AddSingleton<IJupiterClientService, JupiterClientService>();

            services.AddSingleton<IRaydiumClientService, RaydiumClientService>();

            services.AddSingleton<ISolnetClientService, SolnetClientService>();

            services.AddSingleton<ITelegramClientService, TelegramClientService>();

            return services;
        }
    }
}