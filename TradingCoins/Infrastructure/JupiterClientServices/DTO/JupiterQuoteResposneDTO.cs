namespace TradingCoins.Infrastructure.JupiterClientServices.DTO
{
    public class JupiterQuoteResposneDTO
    {
        public long? contextSlot { get; set; }

        public string? inAmount { get; set; }

        public string? inputMint { get; set; }

        public string? otherAmountThreshold { get; set; }

        public string? outAmount { get; set; }

        public string? outputMint { get; set; }

        //public string? platformFee { get; set; }

        public string? priceImpactPct { get; set; }

        public JupiterQuoteResposneRoutePlanDTO[]? routePlan { get; set; }

        public long? slippageBps { get; set; }

        public string? swapMode { get; set; }

        public decimal? timeTaken { get; set; }

        public ulong? GetInAmountRaw()
        {
            if (string.IsNullOrWhiteSpace(inAmount))
                return null;

            return ulong.TryParse(inAmount, out ulong result)
                ? result
                : null;
        }

        public ulong? GetOutAmountRaw()
        {
            if (string.IsNullOrWhiteSpace(outAmount))
                return null;

            return ulong.TryParse(outAmount, out ulong result)
                ? result
                : null;
        }
    }
}