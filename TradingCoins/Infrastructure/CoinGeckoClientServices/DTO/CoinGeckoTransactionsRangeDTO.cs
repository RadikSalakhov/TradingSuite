namespace TradingCoins.Infrastructure.CoinGeckoClientServices.DTO
{
    public class CoinGeckoTransactionsRangeDTO
    {
        public decimal? buys { get; set; }

        public decimal? sells { get; set; }

        public decimal? buyers { get; set; }

        public decimal? sellers { get; set; }
    }
}