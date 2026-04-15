using TradingCoins.Shared.Base;

namespace TradingCoins.Shared.Keys
{
    public class CustomerMessageKey : BaseKey<CustomerMessageKey>
    {
        public long Id { get; set; }

        public CustomerMessageKey()
        {
        }

        public CustomerMessageKey(long id)
        {
            Id = id;
        }

        public override bool Equals(CustomerMessageKey? other)
        {
            return other != null && other.Id == Id;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + Id.GetHashCode();
                return hash;
            }
        }

        public override bool IsValid()
        {
            return Id >= 0;
        }
    }
}