using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Services.CacheEntries.Base;
using TradingCoins.Shared.Settings;

namespace TradingCoins.Shared.Services.CacheEntries
{
    public class SolTokenInfoCacheEntry : BaseDictCacheEntry<string, SolTokenInfoEntity>
    {
        protected override string GetKey(SolTokenInfoEntity value)
        {
            return value.Address;
        }

        public int GetFavoritesCountToDisplay(SolTokenCacheEntry solTokenCache, ServerSettings serverSettings, bool includeMarkedSPO, bool showAll)
        {
            if (includeMarkedSPO)
                return GetCountByPredicate(v => showAll || !solTokenCache.HasTokenNotMarkedSPO(v.Address));
            else
                return GetCountByPredicate(v => showAll || !solTokenCache.HasKey(v.Address));
        }

        public IEnumerable<SolTokenInfoEntity> GetFavoritesToDisplay(SolTokenCacheEntry solTokenCache, ServerSettings serverSettings, bool includeMarkedSPO, bool showAll)
        {
            var resultList = new List<SolTokenInfoEntity>();

            IEnumerable<SolTokenInfoEntity> favorites;
            if (includeMarkedSPO)
                favorites = GetListByPredicate(v => showAll || !solTokenCache.HasTokenNotMarkedSPO(v.Address));
            else
                favorites = GetListByPredicate(v => showAll || !solTokenCache.HasKey(v.Address));

            if (favorites.Any())
                resultList.AddRange(favorites.OrderBy(v => v.GraduationDays));

            return resultList;
        }
    }
}