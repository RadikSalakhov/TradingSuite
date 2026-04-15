using TradingCoins.Shared.Entities;

namespace TradingCoins.Infrastructure.CoinGeckoClientServices.DTO
{
    public class CoinGeckoPoolDTO
    {
        public string? id { get; set; }

        public string? type { get; set; }

        public CoinGeckoPoolAttributesDTO? attributes { get; set; }

        public CoinGeckoRelationshipsDTO? relationships { get; set; }

        public bool TryConvertToSolTokenInfoEntity(out SolTokenInfoEntity outSolTokenInfoEntity)
        {
            outSolTokenInfoEntity = new SolTokenInfoEntity();

            if (string.IsNullOrWhiteSpace(id))
                return false;

            if (type != "pool")
                return false;

            if (relationships == null || !relationships.TryConvert(out string baseAddress, out string quoteAddress, out string dexId))
                return false;

            outSolTokenInfoEntity.Address = baseAddress;

            if (attributes == null || !attributes.TryConvertToSolTokenInfoEntity(outSolTokenInfoEntity))
                return false;

            return true;
        }
    }
}