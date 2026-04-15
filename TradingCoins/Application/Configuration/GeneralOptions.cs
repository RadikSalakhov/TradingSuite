namespace TradingCoins.Application.Configuration
{
    public class GeneralOptions
    {
        public bool IsProduction { get; set; }

        public string ApiPassword { get; set; } = string.Empty;

        public string TradingBotService { get; set; } = string.Empty;

        public string ReferenceTradingCoins { get; set; } = string.Empty;

        public string Version { get; } = "1.7.29";
    }
}