using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TradingCoins.Persistence.Base;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Persistence.DBModels
{
    [Table("CustomerWallet")]
    public class CustomerWalletDB : BaseDB<CustomerWalletKey, CustomerWalletEntity, CustomerWalletDB>
    {
        [Key, StringLength(64)]
        public string Address { get; set; } = string.Empty;

        [StringLength(128)]
        public string Token { get; set; } = string.Empty;

        public CustomerWalletSource Source { get; set; }

        public CustomerWalletStatus Status { get; set; }

        public bool NotificationSent { get; set; }

        protected override void FromKeyInternal(CustomerWalletKey key)
        {
            Address = key.Address;
        }

        protected override CustomerWalletKey ToKeyInternal()
        {
            return new CustomerWalletKey(Address);
        }

        protected override void FromEntityInternal(CustomerWalletEntity entity)
        {
            base.FromEntityInternal(entity);

            Source = entity.Source;
            Status = entity.Status;
            Token = entity.Token;
            NotificationSent = entity.NotificationSent;
        }

        protected override void ToEntityInternal(CustomerWalletEntity entity, Dictionary<Type, object> processedDict)
        {
            base.ToEntityInternal(entity, processedDict);

            entity.Source = Source;
            entity.Status = Status;
            entity.Token = Token;
            entity.NotificationSent = NotificationSent;
        }
    }
}