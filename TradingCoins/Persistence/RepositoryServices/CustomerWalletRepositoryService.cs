using Microsoft.EntityFrameworkCore;
using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Persistence.Base;
using TradingCoins.Persistence.Contexts;
using TradingCoins.Persistence.DBModels;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Persistence.RepositoryServices
{
    public class CustomerWalletRepositoryService : BaseRepositoryService<CustomerWalletKey, CustomerWalletEntity, CustomerWalletDB>, ICustomerWalletRepositoryService
    {
        public CustomerWalletRepositoryService(DataContext dataContext)
            : base(dataContext, dataContext.CustomerWallet)
        {
        }

        protected override IQueryable<CustomerWalletDB> ApplyFilterByKey(IQueryable<CustomerWalletDB> query, CustomerWalletKey key)
        {
            return query.Where(v => v.Address == key.Address);
        }

        public async Task<IEnumerable<CustomerWalletEntity>> GetBySource(CustomerWalletSource source, bool? notificationSent = null)
        {
            var query = GetDefaultQuery()
                .Where(v => v.Source == source);

            if (notificationSent.HasValue)
                query = query.Where(v => v.NotificationSent == notificationSent.Value);

            var records = await query.ToListAsync();

            return records?.Select(v => v.ToEntity()) ?? [];
        }

        public async Task<IEnumerable<CustomerWalletEntity>> GetByStatus(CustomerWalletStatus status)
        {
            var query = GetDefaultQuery();

            var records = await query
                .Where(v => v.Status == status)
                .ToListAsync();

            return records?.Select(v => v.ToEntity()) ?? [];
        }
    }
}