using TradingCoins.Shared.Base;

namespace TradingCoins.Shared.Keys
{
    public class SolTransactionDataKey : BaseKey<SolTransactionDataKey>
    {
        public string Signature { get; set; } = string.Empty;

        public SolTransactionDataKey()
        {
        }

        public SolTransactionDataKey(string signature)
        {
            Signature = signature;
        }

        public override bool Equals(SolTransactionDataKey? other)
        {
            return other != null && other.Signature == Signature;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + Signature?.GetHashCode() ?? 0;
                return hash;
            }
        }

        public override bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(Signature);
        }
    }
}