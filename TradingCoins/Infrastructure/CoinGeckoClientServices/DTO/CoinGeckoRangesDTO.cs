using System.Globalization;
using TradingCoins.Shared.Data;

namespace TradingCoins.Infrastructure.CoinGeckoClientServices.DTO
{
    public class CoinGeckoRangesDTO
    {
        public string? m5 { get; set; }

        public string? h1 { get; set; }

        public string? h6 { get; set; }

        public string? h24 { get; set; }

        public RangesValues ToEntity(bool isPercentage = false)
        {
            if (!decimal.TryParse(m5, CultureInfo.InvariantCulture, out decimal m5Dec))
                m5Dec = 0;

            if (!decimal.TryParse(h1, CultureInfo.InvariantCulture, out decimal h1Dec))
                h1Dec = 0;

            if (!decimal.TryParse(h6, CultureInfo.InvariantCulture, out decimal h6Dec))
                h6Dec = 0;

            if (!decimal.TryParse(h24, CultureInfo.InvariantCulture, out decimal h24Dec))
                h24Dec = 0;

            var mutiplier = isPercentage ? 0.01M : 1M;

            return new RangesValues
            {
                M5 = m5Dec * mutiplier,
                H1 = h1Dec * mutiplier,
                H6 = h6Dec * mutiplier,
                H24 = h24Dec * mutiplier
            };
        }
    }
}