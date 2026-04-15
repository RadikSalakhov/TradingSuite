using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TradingCoins.Persistence.Base;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Persistence.DBModels
{
    [Table("SettingsItem")]
    [PrimaryKey("TypeName", "PropertyName")]
    public class SettingsItemDB : BaseDB<SettingsItemKey, SettingsItemEntity, SettingsItemDB>
    {
        [StringLength(100)]
        public string TypeName { get; set; } = string.Empty;

        [StringLength(50)]
        public string PropertyName { get; set; } = string.Empty;

        public bool BoolValue { get; set; }

        public int IntValue { get; set; }

        [Column(TypeName = "decimal(38,19)")]
        public decimal DecimalValue { get; set; }

        public DateTime DateTimeValue { get; set; }

        public string? StringValue { get; set; }

        protected override void FromKeyInternal(SettingsItemKey key)
        {
            TypeName = key.TypeName;
            PropertyName = key.PropertyName;
        }

        protected override SettingsItemKey ToKeyInternal()
        {
            return new SettingsItemKey(TypeName, PropertyName);
        }

        protected override void FromEntityInternal(SettingsItemEntity entity)
        {
            base.FromEntityInternal(entity);

            BoolValue = entity.BoolValue;
            IntValue = entity.IntValue;
            DecimalValue = entity.DecimalValue;
            DateTimeValue = entity.DateTimeValue;
            StringValue = entity.StringValue;
        }

        protected override void ToEntityInternal(SettingsItemEntity entity, Dictionary<Type, object> processedDict)
        {
            base.ToEntityInternal(entity, processedDict);

            entity.BoolValue = BoolValue;
            entity.IntValue = IntValue;
            entity.DecimalValue = DecimalValue;
            entity.DateTimeValue = DateTimeValue;
            entity.StringValue = StringValue ?? string.Empty;
        }
    }
}