using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TradingCoins.Persistence.Base;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Persistence.DBModels
{
    [Table("SolToken")]
    public class SolTokenDB : BaseDB<SolTokenKey, SolTokenEntity, SolTokenDB>
    {
        [Key, StringLength(64)]
        public string Address { get; set; } = string.Empty;

        [Column(TypeName = "decimal(38,0)")]
        public decimal QuantityRaw { get; set; }

        public int DecimalPlaces { get; set; }

        public bool IsInitialized { get; set; }

        [Column(TypeName = "decimal(38,0)")]
        public decimal Supply { get; set; }

        [StringLength(128)]
        public string? FreezeAuthority { get; set; } = string.Empty;

        [StringLength(128)]
        public string? MintAuthority { get; set; } = string.Empty;

        [Column(TypeName = "decimal(38,19)")]
        public decimal AveragePriceDecimal { get; set; }

        [StringLength(128)]
        public string? LastSolTransactionSignature { get; set; }

        [StringLength(128)]
        public string? SuccessfulTransactionSignature { get; set; }

        public SolTokenSettingsDB? SolTokenSettings { get; set; }

        public SolTokenPriceRangeDB? SolTokenPriceRange { get; set; }

        public SolTransactionDB? LastSolTransaction { get; set; }

        protected override void FromKeyInternal(SolTokenKey key)
        {
            Address = key.Address;
        }

        protected override SolTokenKey ToKeyInternal()
        {
            return new SolTokenKey(Address);
        }

        protected override void FromEntityInternal(SolTokenEntity entity)
        {
            base.FromEntityInternal(entity);

            QuantityRaw = Convert.ToDecimal(entity.QuantityRaw);
            DecimalPlaces = entity.DecimalPlaces;
            //IsInitialized = entity.IsInitialized;
            //Supply = Convert.ToDecimal(entity.Supply);
            //FreezeAuthority = entity.FreezeAuthority;
            //MintAuthority = entity.MintAuthority;
            AveragePriceDecimal = entity.AveragePriceDecimal;
            LastSolTransactionSignature = entity.LastSolTransactionSignature;
            SuccessfulTransactionSignature = entity.SuccessfulTransactionSignature;
        }

        protected override void ToEntityInternal(SolTokenEntity entity, Dictionary<Type, object> processedDict)
        {
            base.ToEntityInternal(entity, processedDict);

            entity.QuantityRaw = Convert.ToUInt64(QuantityRaw);
            entity.DecimalPlaces = DecimalPlaces;
            //entity.IsInitialized = IsInitialized;
            //entity.Supply = Convert.ToUInt64(Supply);
            //entity.FreezeAuthority = FreezeAuthority;
            //entity.MintAuthority = MintAuthority;
            entity.AveragePriceDecimal = AveragePriceDecimal;
            entity.LastSolTransactionSignature = LastSolTransactionSignature;
            entity.SuccessfulTransactionSignature = SuccessfulTransactionSignature;

            if (SolTokenSettings != null)
                entity.SolTokenSettings = SolTokenSettings.ToEntity(processedDict);

            if (SolTokenPriceRange != null)
                entity.SolTokenPriceRange = SolTokenPriceRange.ToEntity(processedDict);

            if (LastSolTransaction != null)
                entity.LastSolTransaction = LastSolTransaction.ToEntity(processedDict);
        }
    }
}