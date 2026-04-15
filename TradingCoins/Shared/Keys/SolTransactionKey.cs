using TradingCoins.Shared.Base;

namespace TradingCoins.Shared.Keys
{
    public class SolTransactionKey : BaseKey<SolTransactionKey>
    {
        public string Signature { get; set; } = string.Empty;

        public SolTransactionKey()
        {
        }

        public SolTransactionKey(string signature)
        {
            Signature = signature;
        }

        public override bool Equals(SolTransactionKey? other)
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