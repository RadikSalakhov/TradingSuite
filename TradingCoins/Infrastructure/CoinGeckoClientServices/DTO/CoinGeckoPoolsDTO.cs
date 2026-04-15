using TradingCoins.Shared.Entities;

namespace TradingCoins.Infrastructure.CoinGeckoClientServices.DTO
{
    public class CoinGeckoPoolsDTO
    {
        public CoinGeckoPoolDTO[]? data { get; set; }

        public IEnumerable<SolTokenInfoEntity> ToSolTokenInfoEntities()
        {
            var result = new List<SolTokenInfoEntity>();

            if (data == null || !data.Any())
                return result;

            foreach (var source in data)
            {
                if (source.TryConvertToSolTokenInfoEntity(out SolTokenInfoEntity target))
                    result.Add(target);
            }

            return result;
        }
    }
}