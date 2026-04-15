namespace TradingCoins.Shared.Data
{
    public class SolTransactionSummary
    {
        public string Signature { get; set; } = string.Empty;

        public ulong Slot { get; set; }

        public string Owner { get; set; } = string.Empty;

        public string Mint { get; set; } = string.Empty;

        public decimal PreBalance { get; set; }

        public decimal PostBalance { get; set; }

        public decimal BalanceDiff => PostBalance - PreBalance;

        public static SolTransactionSummary Create(string signature, ulong slot)
        {
            if (string.IsNullOrWhiteSpace(signature))
                throw new ArgumentException("Can't be null and empty", nameof(signature));

            return new SolTransactionSummary
            {
                Signature = signature,
                Slot = slot
            };
        }
    }
}