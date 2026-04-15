using TradingCoins.Shared.Data;
using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Infrastructure.CoinGeckoClientServices.DTO
{
    public class CoinGeckoTransactionsRangesDTO
    {
        public CoinGeckoTransactionsRangeDTO? m5 { get; set; }

        public CoinGeckoTransactionsRangeDTO? m15 { get; set; }

        public CoinGeckoTransactionsRangeDTO? m30 { get; set; }

        public CoinGeckoTransactionsRangeDTO? h1 { get; set; }

        public CoinGeckoTransactionsRangeDTO? h24 { get; set; }

        public RangesValues ToSellEntity()
        {
            return new RangesValues
            {
                M5 = m5?.sells ?? 0,
                H1 = h1?.sells ?? 0,
                H6 = MathUtilities.Fit(6, 1, 24, h1?.sells ?? 0, h24?.sells ?? 0),
                H24 = h24?.sells ?? 0,
            };
        }

        public RangesValues ToBuyEntity()
        {
            return new RangesValues
            {
                M5 = m5?.buys ?? 0,
                H1 = h1?.buys ?? 0,
                H6 = MathUtilities.Fit(6, 1, 24, h1?.buys ?? 0, h24?.buys ?? 0),
                H24 = h24?.buys ?? 0,
            };
        }

        public RangesValues ToTotalEntity()
        {
            return new RangesValues
            {
                M5 = (m5?.sells ?? 0) + (m5?.buys ?? 0),
                H1 = (h1?.sells ?? 0) + (h1?.buys ?? 0),
                H6 = MathUtilities.Fit(6, 1, 24, (h1?.sells ?? 0) + (h1?.buys ?? 0), (h24?.sells ?? 0) + (h24?.buys ?? 0)),
                H24 = (h24?.sells ?? 0) + (h24?.buys ?? 0)
            };
        }
    }
}