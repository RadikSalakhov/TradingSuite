using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Persistence.Base;
using TradingCoins.Persistence.Contexts;
using TradingCoins.Persistence.DBModels;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Persistence.RepositoryServices
{
    public class CustomerMessageRepositoryService : BaseRepositoryService<CustomerMessageKey, CustomerMessageEntity, CustomerMessageDB>, ICustomerMessageRepositoryService
    {
        public CustomerMessageRepositoryService(DataContext dataContext)
            : base(dataContext, dataContext.CustomerMessage)
        {
        }

        protected override IQueryable<CustomerMessageDB> ApplyFilterByKey(IQueryable<CustomerMessageDB> query, CustomerMessageKey key)
        {
            return query.Where(v => v.Id == key.Id);
        }
    }
}