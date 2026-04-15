using TradingCoins.Shared.Base;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Shared.Entities
{
    public class CustomerMessageEntity : BaseEntity<CustomerMessageKey, CustomerMessageEntity>
    {
        public long Id
        {
            get => Key.Id;
            set => Key.Id = value;
        }

        public string Text { get; set; } = string.Empty;

        public CustomerMessageEntity()
        {
        }

        public CustomerMessageEntity(CustomerMessageKey key)
            : base(key)
        {
        }

        public static CustomerMessageEntity Create()
        {
            return new CustomerMessageEntity();
        }
    }
}