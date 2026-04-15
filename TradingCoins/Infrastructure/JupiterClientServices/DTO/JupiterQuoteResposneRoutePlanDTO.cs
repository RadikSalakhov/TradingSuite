namespace TradingCoins.Infrastructure.JupiterClientServices.DTO
{
    public class JupiterQuoteResposneRoutePlanDTO
    {
        public long percent { get; set; }

        public JupiterQuoteResposneRoutePlanSwapInfoDTO? swapInfo { get; set; }
    }
}