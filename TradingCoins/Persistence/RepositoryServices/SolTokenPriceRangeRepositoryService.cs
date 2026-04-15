using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Persistence.Base;
using TradingCoins.Persistence.Contexts;
using TradingCoins.Persistence.DBModels;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Persistence.RepositoryServices
{
    public class SolTokenPriceRangeRepositoryService : BaseRepositoryService<SolTokenPriceRangeKey, SolTokenPriceRangeEntity, SolTokenPriceRangeDB>, ISolTokenPriceRangeRepositoryService
    {
        public SolTokenPriceRangeRepositoryService(DataContext dataContext)
            : base(dataContext, dataContext.SolTokenPriceRange)
        {
        }

        protected override IQueryable<SolTokenPriceRangeDB> ApplyFilterByKey(IQueryable<SolTokenPriceRangeDB> query, SolTokenPriceRangeKey key)
        {
            return query.Where(v => v.Address == key.Address);
        }
    }
}