namespace TradingCoins.Shared.Entities
{
    public class DashTokenEntity
    {
        public string Address { get; set; } = string.Empty;

        public string Symbol { get; set; } = string.Empty;

        public decimal PnlCoeff { get; set; }

        public static DashTokenEntity FromSolToken(SolTokenEntity solToken)
        {
            return new DashTokenEntity
            {
                Address = solToken.Address,
                Symbol = solToken.SolTokenInfo?.Symbol ?? "---",
                PnlCoeff = solToken.GetPnlCoeff()
            };
        }
    }
}