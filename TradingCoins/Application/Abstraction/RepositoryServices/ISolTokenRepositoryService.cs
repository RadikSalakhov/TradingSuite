using TradingCoins.Application.Abstraction.RepositoryServices.Base;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Application.Abstraction.RepositoryServices
{
    public interface ISolTokenRepositoryService : IBaseRepositoryService<SolTokenKey, SolTokenEntity>
    {
        //Task<bool> DeleteWithAllDependencies(string address);
    }
}