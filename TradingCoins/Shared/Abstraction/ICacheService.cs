using TradingCoins.Shared.Services.CacheEntries;

namespace TradingCoins.Shared.Abstraction
{
    public interface ICacheService
    {
        ServerSettingsCacheEntry ServerSettings { get; }

        ServerStatusCacheEntry ServerStatus { get; }

        SolTokenCacheEntry SolToken { get; }

        SolTokenInfoCacheEntry SolTokenInfoFavorites { get; }
    }
}