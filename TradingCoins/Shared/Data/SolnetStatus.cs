namespace TradingCoins.Shared.Data
{
    public class SolnetStatus
    {
        public ulong LastValidBlockHeight { get; set; }

        public ulong LastSlot { get; set; }

        public decimal SolBalance { get; set; }

        public decimal TokensBalance { get; set; }

        public int TransactionsAmount_Created { get; set; }

        public int TransactionsAmount_Processing { get; set; }

        public decimal GetTotalBalance() => SolBalance + TokensBalance;
    }
}