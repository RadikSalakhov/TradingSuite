namespace TradingCoins.Infrastructure.JupiterClientServices.DTO
{
    public class JupiterSwapResponseDTO
    {
        public long? lastValidBlockHeight { get; set; }

        public long? prioritizationFeeLamports { get; set; }

        public string? swapTransaction { get; set; }
    }
}