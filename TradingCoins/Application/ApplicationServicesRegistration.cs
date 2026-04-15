using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TradingCoins.Application.Abstraction.CoinGeckoServices;
using TradingCoins.Application.Abstraction.GeneralHistoryServices;
using TradingCoins.Application.Abstraction.JupiterServices;
using TradingCoins.Application.Abstraction.SolnetServices;
using TradingCoins.Application.Abstraction.TelegramServices;
using TradingCoins.Application.Abstraction.TradingCoinsServices;
using TradingCoins.Application.Abstraction.TransactionsAggregationServices;
using TradingCoins.Application.Configuration;
using TradingCoins.Application.Services.CoinGeckoServices;
using TradingCoins.Application.Services.GeneralHistoryServices;
using TradingCoins.Application.Services.JupiterServices;
using TradingCoins.Application.Services.SolnetServices;
using TradingCoins.Application.Services.TelegramServices;
using TradingCoins.Application.Services.TradingCoinsServices;
using TradingCoins.Application.Services.TransactionsAggregationServices;

namespace TradingCoins.Application
{
    public static class ApplicationServicesRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            //Options
            services.Configure<CoinGeckoOptions>(configuration.GetSection(nameof(CoinGeckoOptions)));
            services.Configure<GeneralOptions>(configuration.GetSection(nameof(GeneralOptions)));
            services.Configure<RaydiumOptions>(configuration.GetSection(nameof(RaydiumOptions)));
            services.Configure<JupiterOptions>(configuration.GetSection(nameof(JupiterOptions)));
            services.Configure<SolnetOptions>(configuration.GetSection(nameof(SolnetOptions)));
            services.Configure<TelegramOptions>(configuration.GetSection(nameof(TelegramOptions)));

            //Services
            services.AddSingleton<ICoinGeckoFavoritesService, CoinGeckoFavoritesService>();
            services.AddSingleton<ICoinGeckoPricesService, CoinGeckoPricesService>();

            services.AddSingleton<IGeneralHistoryService, GeneralHistoryService>();

            services.AddSingleton<IJupiterTokenInfoService, JupiterTokenInfoService>();
            services.AddSingleton<IJupiterFavoritesService, JupiterFavoritesService>();

            services.AddSingleton<IRaydiumTokensService, RaydiumTokensService>();

            services.AddSingleton<ISolnetTokensService, SolnetTokensService>();
            //services.AddSingleton<ISolnetTokenTrackerService, SolnetTokenTrackerService>();
            //services.AddSingleton<ISolnetTokensDetailsService, SolnetTokensDetailsService>();
            services.AddSingleton<ISolnetPriceRangesService, SolnetPriceRangesService>();
            services.AddSingleton<ISolnetTransactionsService, SolnetTransactionsService>();
            services.AddSingleton<ISolnetTransactionsHistoryService, SolnetTransactionsHistoryService>();

            services.AddSingleton<ITelegramService, TelegramService>();

            services.AddSingleton<ITradingCoinsFavoritesService, TradingCoinsFavoritesService>();

            services.AddSingleton<ITransactionsAggregationService, TransactionsAggregationService>();
            services.AddSingleton<ITransactionsPnlAggregationService, TransactionsPnlAggregationService>();

            return services;
        }
    }
}