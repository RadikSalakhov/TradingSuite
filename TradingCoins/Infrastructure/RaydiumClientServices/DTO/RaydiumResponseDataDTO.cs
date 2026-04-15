namespace TradingCoins.Infrastructure.RaydiumClientServices.DTO
{
    public class RaydiumResponseDataDTO
    {
        public string? type { get; set; }

        public string? programId { get; set; }

        public string? id { get; set; }

        public RaydiumResponseDataMintDTO? mintA { get; set; }

        public RaydiumResponseDataMintDTO? mintB { get; set; }

        public decimal burnPercent { get; set; }
    }
}