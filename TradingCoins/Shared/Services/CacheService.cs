using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Services.CacheEntries;

namespace TradingCoins.Shared.Services
{
    public class CacheService : ICacheService
    {
        public ServerSettingsCacheEntry ServerSettings { get; } = new ServerSettingsCacheEntry();

        public ServerStatusCacheEntry ServerStatus { get; } = new ServerStatusCacheEntry();

        public SolTokenCacheEntry SolToken { get; } = new SolTokenCacheEntry();

        public SolTokenInfoCacheEntry SolTokenInfoFavorites { get; } = new SolTokenInfoCacheEntry();
    }
}