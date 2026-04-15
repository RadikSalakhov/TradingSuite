using TradingCoins.Application.Abstraction.RepositoryServices.Base;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;
using TradingCoins.Shared.Settings;

namespace TradingCoins.Application.Abstraction.RepositoryServices
{
    public interface ISettingsItemRepositoryService : IBaseRepositoryService<SettingsItemKey, SettingsItemEntity>
    {
        Task<ServerSettings> LoadServerSettings();

        Task<ServerSettings> SaveServerSettings(ServerSettings entity);
    }
}