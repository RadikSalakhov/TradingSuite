namespace TradingCoins.Infrastructure.JupiterClientServices.DTO
{
    public class JupiterSwapRequestDTO
    {
        public JupiterQuoteResposneDTO? quoteResponse { get; set; }

        public string userPublicKey { get; set; } = string.Empty;

        public bool wrapAndUnwrapSol { get; set; }

        public bool dynamicComputeUnitLimit { get; set; }

        public string prioritizationFeeLamports { get; set; } = "auto";
    }
}