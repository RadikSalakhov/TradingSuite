using TradingCoins.Application.Abstraction.RepositoryServices.Base;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Application.Abstraction.RepositoryServices
{
    public interface ISolTokenSettingsRepositoryService : IBaseRepositoryService<SolTokenSettingsKey, SolTokenSettingsEntity>
    {
    }
}