using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Persistence.Base;
using TradingCoins.Persistence.Contexts;
using TradingCoins.Persistence.DBModels;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Persistence.RepositoryServices
{
    public class SolTokenExtraDataRepositoryService : BaseRepositoryService<SolTokenExtraDataKey, SolTokenExtraDataEntity, SolTokenExtraDataDB>, ISolTokenExtraDataRepositoryService
    {
        public SolTokenExtraDataRepositoryService(DataContext dataContext)
            : base(dataContext, dataContext.SolTokenExtraData)
        {
        }

        protected override IQueryable<SolTokenExtraDataDB> ApplyFilterByKey(IQueryable<SolTokenExtraDataDB> query, SolTokenExtraDataKey key)
        {
            return query.Where(v => v.Address == key.Address);
        }
    }
}