using TradingCoins.Shared.Base;

namespace TradingCoins.Shared.Keys
{
    public class CustomerWalletKey : BaseKey<CustomerWalletKey>
    {
        public string Address { get; set; } = string.Empty;

        public CustomerWalletKey()
        {
        }

        public CustomerWalletKey(string address)
        {
            Address = address;
        }

        public override bool Equals(CustomerWalletKey? other)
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