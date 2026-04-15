namespace TradingCoins.Shared.Entities
{
    public class DashStatusEntity
    {
        public decimal Budget { get; set; }

        public decimal TokensAmount { get; set; }

        public decimal TokensValue { get; set; }

        public decimal PNL { get; set; }

        public DashTokenEntity? LastSoldToken { get; set; }

        public DashTokenEntity[]? TopTokens { get; set; }
    }
}