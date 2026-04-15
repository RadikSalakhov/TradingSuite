using TradingCoins.Shared.Data;

namespace TradingCoins.Shared.Entities
{
    public class ServerStatusEntity
    {
        public bool IsProduction { get; set; }

        public string Version { get; set; } = string.Empty;

        public DateTime ServerTime { get; set; } = DateTime.MinValue;

        public int ActiveTokensAmount { get; set; }

        public string LastSwapTransactionStatus { get; set; } = string.Empty;

        public DashTokenEntity? LastDashToken { get; set; }

        public decimal SolPriceUSD { get; set; }

        public decimal SolPriceTRX { get; set; }

        public SolnetStatus SolnetClientStatus { get; set; } = new SolnetStatus();

        public PNLEntry CurrentPNL { get; set; } = new PNLEntry();

        public PNLEntry CommitedPNL { get; set; } = new PNLEntry();

        public decimal GetTotalPNL() => CommitedPNL.Total + SolnetClientStatus.TokensBalance;

        public decimal GetTotalPNL_USD() => GetTotalPNL() * SolPriceUSD;

        public decimal GetTotalBalance_USD() => SolnetClientStatus.GetTotalBalance() * SolPriceUSD;
    }
}