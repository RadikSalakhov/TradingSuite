using TradingCoins.Application.Abstraction.RepositoryServices.Base;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Application.Abstraction.RepositoryServices
{
    public interface ICustomerWalletRepositoryService : IBaseRepositoryService<CustomerWalletKey, CustomerWalletEntity>
    {
        Task<IEnumerable<CustomerWalletEntity>> GetBySource(CustomerWalletSource source, bool? notificationSent = null);

        Task<IEnumerable<CustomerWalletEntity>> GetByStatus(CustomerWalletStatus status);
    }
}