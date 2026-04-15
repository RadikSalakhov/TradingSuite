using TradingCoins.Shared.Base;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Shared.Entities
{
    public class CustomerWalletEntity : BaseEntity<CustomerWalletKey, CustomerWalletEntity>
    {
        public string Address
        {
            get => Key.Address;
            set => Key.Address = value;
        }

        public string Token { get; set; } = string.Empty;

        public CustomerWalletSource Source { get; set; }

        public CustomerWalletStatus Status { get; set; }

        public bool NotificationSent { get; set; }

        public CustomerWalletEntity()
        {
        }

        public CustomerWalletEntity(CustomerWalletKey key)
            : base(key)
        {
        }

        public static CustomerWalletEntity Create(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Can't be null and empty", nameof(address));

            return new CustomerWalletEntity
            {
                Address = address
            };
        }
    }
}