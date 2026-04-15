using TradingCoins.Shared.Base;

namespace TradingCoins.Shared.Keys
{
    public class SolTokenPriceRangeKey : BaseKey<SolTokenPriceRangeKey>
    {
        public string Address { get; set; } = string.Empty;

        public SolTokenPriceRangeKey()
        {
        }

        public SolTokenPriceRangeKey(string address)
        {
            Address = address;
        }

        public override bool Equals(SolTokenPriceRangeKey? other)
        {
            return other != null && other.Address == Address;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + Address?.GetHashCode() ?? 0;
                return hash;
            }
        }

        public override bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(Address);
        }
    }
}