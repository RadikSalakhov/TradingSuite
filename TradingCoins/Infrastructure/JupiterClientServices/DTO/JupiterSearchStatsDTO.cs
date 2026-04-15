namespace TradingCoins.Infrastructure.JupiterClientServices.DTO
{
    public class JupiterSearchStatsDTO
    {
        public decimal? priceChange { get; set; }

        public decimal? holderChange { get; set; }

        public decimal? decimals { get; set; }

        public decimal? liquidityChange { get; set; }
        public decimal? volumeChange { get; set; }
        public decimal? buyVolume { get; set; }
        public decimal? sellVolume { get; set; }
        public decimal? buyOrganicVolume { get; set; }
        public decimal? sellOrganicVolume { get; set; }
        public decimal? numBuys { get; set; }
        public decimal? numSells { get; set; }
        public decimal? numTraders { get; set; }
        public decimal? numOrganicBuyers { get; set; }
        public decimal? numNetBuyers { get; set; }
    }
}