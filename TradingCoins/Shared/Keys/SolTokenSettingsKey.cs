using TradingCoins.Shared.Base;

namespace TradingCoins.Shared.Keys
{
    public class SolTokenSettingsKey : BaseKey<SolTokenSettingsKey>
    {
        public string Address { get; set; } = string.Empty;

        public SolTokenSettingsKey()
        {
        }

        public SolTokenSettingsKey(string address)
        {
            Address = address;
        }

        public override bool Equals(SolTokenSettingsKey? other)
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