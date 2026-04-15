using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TradingCoins.Persistence.Base;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Persistence.DBModels
{
    [Table("SolTokenPriceRange")]
    public class SolTokenPriceRangeDB : BaseDB<SolTokenPriceRangeKey, SolTokenPriceRangeEntity, SolTokenPriceRangeDB>
    {
        [Key, StringLength(64)]
        public string Address { get; set; } = string.Empty;

        [Column(TypeName = "decimal(38,19)")]
        public decimal CurrentPrice { get; set; }

        [Column(TypeName = "decimal(38,19)")]
        public decimal PriceRange_15M_Min { get; set; }

        [Column(TypeName = "decimal(38,19)")]
        public decimal PriceRange_15M_Max { get; set; }

        [Column(TypeName = "decimal(38,19)")]
        public decimal PriceRange_1H_Min { get; set; }

        [Column(TypeName = "decimal(38,19)")]
        public decimal PriceRange_1H_Max { get; set; }

        [Column(TypeName = "decimal(38,19)")]
        public decimal PriceRange_4H_Min { get; set; }

        [Column(TypeName = "decimal(38,19)")]
        public decimal PriceRange_4H_Max { get; set; }

        [Column(TypeName = "decimal(38,19)")]
        public decimal PriceRange_1D_Min { get; set; }

        [Column(TypeName = "decimal(38,19)")]
        public decimal PriceRange_1D_Max { get; set; }

        [Column(TypeName = "decimal(38,19)")]
        public decimal PriceRange_7D_Min { get; set; }

        [Column(TypeName = "decimal(38,19)")]
        public decimal PriceRange_7D_Max { get; set; }

        public SolTokenDB? SolToken { get; set; }

        protected override void FromKeyInternal(SolTokenPriceRangeKey key)
        {
            Address = key.Address;
        }

        protected override SolTokenPriceRangeKey ToKeyInternal()
        {
            return new SolTokenPriceRangeKey(Address);
        }

        protected override void FromEntityInternal(SolTokenPriceRangeEntity entity)
        {
            base.FromEntityInternal(entity);

            CurrentPrice = entity.CurrentPrice;

            PriceRange_15M_Min = entity.PriceRange_15M_Min;
            PriceRange_15M_Max = entity.PriceRange_15M_Max;

            PriceRange_1H_Min = entity.PriceRange_1H_Min;
            PriceRange_1H_Max = entity.PriceRange_1H_Max;

            PriceRange_4H_Min = entity.PriceRange_4H_Min;
            PriceRange_4H_Max = entity.PriceRange_4H_Max;

            PriceRange_1D_Min = entity.PriceRange_1D_Min;
            PriceRange_1D_Max = entity.PriceRange_1D_Max;

            PriceRange_7D_Min = entity.PriceRange_7D_Min;
            PriceRange_7D_Max = entity.PriceRange_7D_Max;
        }

        protected override void ToEntityInternal(SolTokenPriceRangeEntity entity, Dictionary<Type, object> processedDict)
        {
            base.ToEntityInternal(entity, processedDict);

            entity.CurrentPrice = CurrentPrice;

            entity.PriceRange_15M_Min = PriceRange_15M_Min;
            entity.PriceRange_15M_Max = PriceRange_15M_Max;

            entity.PriceRange_1H_Min = PriceRange_1H_Min;
            entity.PriceRange_1H_Max = PriceRange_1H_Max;

            entity.PriceRange_4H_Min = PriceRange_4H_Min;
            entity.PriceRange_4H_Max = PriceRange_4H_Max;

            entity.PriceRange_1D_Min = PriceRange_1D_Min;
            entity.PriceRange_1D_Max = PriceRange_1D_Max;

            entity.PriceRange_7D_Min = PriceRange_7D_Min;
            entity.PriceRange_7D_Max = PriceRange_7D_Max;
        }
    }
}