namespace TradingCoins.Application.Configuration
{
    public class CoinGeckoOptions
    {
        public string BaseUrl { get; set; } = string.Empty;

        public string ApiKey { get; set; } = string.Empty;

        public int ApiCallPeriodMS { get; set; }
    }
}