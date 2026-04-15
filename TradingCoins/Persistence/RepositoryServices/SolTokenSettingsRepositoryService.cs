using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Persistence.Base;
using TradingCoins.Persistence.Contexts;
using TradingCoins.Persistence.DBModels;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Persistence.RepositoryServices
{
    public class SolTokenSettingsRepositoryService : BaseRepositoryService<SolTokenSettingsKey, SolTokenSettingsEntity, SolTokenSettingsDB>, ISolTokenSettingsRepositoryService
    {
        public SolTokenSettingsRepositoryService(DataContext dataContext)
            : base(dataContext, dataContext.SolTokenSetting)
        {
        }

        protected override IQueryable<SolTokenSettingsDB> ApplyFilterByKey(IQueryable<SolTokenSettingsDB> query, SolTokenSettingsKey key)
        {
            return query.Where(v => v.Address == key.Address);
        }
    }
}