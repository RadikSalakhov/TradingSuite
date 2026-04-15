using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TradingCoins.Persistence.Base;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Persistence.DBModels
{
    [Table("CustomerMessage")]
    public class CustomerMessageDB : BaseDB<CustomerMessageKey, CustomerMessageEntity, CustomerMessageDB>
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        public string Text { get; set; } = string.Empty;

        protected override void FromKeyInternal(CustomerMessageKey key)
        {
            Id = key.Id;
        }

        protected override CustomerMessageKey ToKeyInternal()
        {
            return new CustomerMessageKey(Id);
        }

        protected override void FromEntityInternal(CustomerMessageEntity entity)
        {
            base.FromEntityInternal(entity);

            Text = entity.Text;
        }

        protected override void ToEntityInternal(CustomerMessageEntity entity, Dictionary<Type, object> processedDict)
        {
            base.ToEntityInternal(entity, processedDict);

            entity.Text = Text;
        }
    }
}