using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Persistence.Contexts;
using TradingCoins.Persistence.RepositoryServices;

namespace TradingCoins.Persistence
{
    public static class PersistenceServicesRegistration
    {
        public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<DataContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("SqlServer"));
            });

            services.AddTransient<ICustomerMessageRepositoryService, CustomerMessageRepositoryService>();

            services.AddTransient<ICustomerWalletRepositoryService, CustomerWalletRepositoryService>();

            services.AddTransient<IGridPositionRepositoryService, GridPositionRepositoryService>();

            services.AddTransient<IGeneralHistoryRepositoryService, GeneralHistoryRepositoryService>();

            services.AddTransient<ISettingsItemRepositoryService, SettingsItemRepositoryService>();

            services.AddTransient<ISolTokenRepositoryService, SolTokenRepositoryService>();

            services.AddTransient<ISolTokenExtraDataRepositoryService, SolTokenExtraDataRepositoryService>();

            services.AddTransient<ISolTokenPriceRangeRepositoryService, SolTokenPriceRangeRepositoryService>();

            services.AddTransient<ISolTokenSettingsRepositoryService, SolTokenSettingsRepositoryService>();

            services.AddTransient<ISolTransactionRepositoryService, SolTransactionRepositoryService>();

            services.AddTransient<ISolTransactionHistoryRepositoryService, SolTransactionHistoryRepositoryService>();

            return services;
        }
    }
}