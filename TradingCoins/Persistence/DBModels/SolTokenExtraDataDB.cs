using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TradingCoins.Persistence.Base;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Persistence.DBModels
{
    [Table("SolTokenExtraData")]
    public class SolTokenExtraDataDB : BaseDB<SolTokenExtraDataKey, SolTokenExtraDataEntity, SolTokenExtraDataDB>
    {
        [Key, StringLength(64)]
        public string Address { get; set; } = string.Empty;

        [StringLength(64)]
        public string PoolId { get; set; } = string.Empty;

        [Column(TypeName = "decimal(38,19)")]
        public decimal BurnCoeff { get; set; }

        protected override void FromKeyInternal(SolTokenExtraDataKey key)
        {
            Address = key.Address;
        }

        protected override SolTokenExtraDataKey ToKeyInternal()
        {
            return new SolTokenExtraDataKey(Address);
        }

        protected override void FromEntityInternal(SolTokenExtraDataEntity entity)
        {
            base.FromEntityInternal(entity);

            PoolId = entity.PoolId;
            BurnCoeff = entity.BurnCoeff;
        }

        protected override void ToEntityInternal(SolTokenExtraDataEntity entity, Dictionary<Type, object> processedDict)
        {
            base.ToEntityInternal(entity, processedDict);

            entity.PoolId = PoolId;
            entity.BurnCoeff = BurnCoeff;
        }
    }
}