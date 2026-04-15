using TradingCoins.Shared;

namespace TradingCoins.Infrastructure.CoinGeckoClientServices.DTO
{
    public class CoinGeckoRelationshipsDTO
    {
        public CoinGeckoRelationshipDTO? base_token { get; set; }

        public CoinGeckoRelationshipDTO? quote_token { get; set; }

        public CoinGeckoRelationshipDTO? dex { get; set; }

        public bool TryConvert(out string baseAddress, out string quoteAddress, out string dexId)
        {
            baseAddress = string.Empty;
            quoteAddress = string.Empty;
            dexId = string.Empty;

            if (base_token == null || !base_token.TryConvertToTokenAddress(out baseAddress))
                return false;

            if (quote_token == null || !quote_token.TryConvertToTokenAddress(out quoteAddress))
                return false;

            //if (requireQuoteAddressEqualsSOL && quoteAddress != GeneralConstants.SOL_TOKEN_ADDRESS)
            //    return false;

            if (dex == null || !dex.TryConvertToDexId(out dexId))
                return false;

            return true;
        }
    }
}