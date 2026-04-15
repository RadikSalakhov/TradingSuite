using System.Globalization;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;

namespace TradingCoins.Infrastructure.CoinGeckoClientServices.DTO
{
    public class CoinGeckoPoolAttributesDTO
    {
        public string? base_token_price_usd { get; set; }

        public string? base_token_price_native_currency { get; set; }

        public string? quote_token_price_usd { get; set; }

        public string? quote_token_price_native_currency { get; set; }

        public string? base_token_price_quote_token { get; set; }

        public string? quote_token_price_base_token { get; set; }

        public string? address { get; set; }

        public string? name { get; set; }

        public string? pool_created_at { get; set; }

        public string? token_price_usd { get; set; }

        public string? fdv_usd { get; set; }

        public string? market_cap_usd { get; set; }

        public CoinGeckoRangesDTO? price_change_percentage { get; set; }

        public CoinGeckoTransactionsRangesDTO? transactions { get; set; }

        public CoinGeckoRangesDTO? volume_usd { get; set; }

        public string? reserve_in_usd { get; set; }

        public bool TryConvertToSolTokenInfoEntity(SolTokenInfoEntity solTokenInfoEntity)
        {
            if (solTokenInfoEntity == null)
                return false;

            solTokenInfoEntity.Name = name ?? string.Empty;
            solTokenInfoEntity.Symbol = name?.Replace(" / SOL", string.Empty) ?? string.Empty;

            if (decimal.TryParse(base_token_price_native_currency, CultureInfo.InvariantCulture, out decimal priceNativeDecimal))
                solTokenInfoEntity.PriceSolDecimal = priceNativeDecimal;
            else
                return false;

            if (decimal.TryParse(base_token_price_usd, CultureInfo.InvariantCulture, out decimal priceUsdDecimal))
                solTokenInfoEntity.PriceUSD = priceUsdDecimal;

            if (decimal.TryParse(fdv_usd, CultureInfo.InvariantCulture, out decimal fdvDecimal))
                solTokenInfoEntity.FDV = fdvDecimal;

            solTokenInfoEntity.TxnsTotal.CopyFrom(transactions?.ToTotalEntity() ?? RangesValues.CreateDefault());
            solTokenInfoEntity.Volume.CopyFrom(volume_usd?.ToEntity() ?? RangesValues.CreateDefault());
            solTokenInfoEntity.PriceChange.CopyFrom(price_change_percentage?.ToEntity(isPercentage: true) ?? RangesValues.CreateDefault());

            if (decimal.TryParse(reserve_in_usd, CultureInfo.InvariantCulture, out decimal liqudity))
                solTokenInfoEntity.Liquidity = liqudity;

            return true;
        }
    }
}