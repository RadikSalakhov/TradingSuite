using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TradingCoins.Persistence.Base;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Persistence.DBModels
{
    [Table("SolTokenSettings")]
    public class SolTokenSettingsDB : BaseDB<SolTokenSettingsKey, SolTokenSettingsEntity, SolTokenSettingsDB>
    {
        [Key, StringLength(64)]
        public string Address { get; set; } = string.Empty;

        public bool TradingBotEnabled { get; set; }

        public bool IsFavorite { get; set; }

        public DateTime IsFavoriteLastDT { get; set; }

        public bool IsLiquidityCompliant { get; set; }

        public bool IsTrending { get; set; }

        public bool IsBookmarked { get; set; }

        public bool IsFrozen { get; set; }

        public bool IsSuspended { get; set; }

        public bool IsParked { get; set; }

        public bool IsObsolete { get; set; }

        public SolTokenDB? SolToken { get; set; }

        protected override void FromKeyInternal(SolTokenSettingsKey key)
        {
            Address = key.Address;
        }

        protected override SolTokenSettingsKey ToKeyInternal()
        {
            return new SolTokenSettingsKey(Address);
        }

        protected override void FromEntityInternal(SolTokenSettingsEntity entity)
        {
            base.FromEntityInternal(entity);

            TradingBotEnabled = entity.TradingBotEnabled;
            IsFavorite = entity.IsFavorite;
            IsFavoriteLastDT = entity.IsFavoriteLastDT;
            IsLiquidityCompliant = entity.IsLiquidityCompliant;
            IsTrending = entity.IsTrending;
            IsBookmarked = entity.IsBookmarked;
            IsFrozen = entity.IsFrozen;
            IsSuspended = entity.IsSuspended;
            IsParked = entity.IsParked;
            IsObsolete = entity.IsObsolete;
        }

        protected override void ToEntityInternal(SolTokenSettingsEntity entity, Dictionary<Type, object> processedDict)
        {
            base.ToEntityInternal(entity, processedDict);

            entity.TradingBotEnabled = TradingBotEnabled;
            entity.IsFavorite = IsFavorite;
            entity.IsFavoriteLastDT = IsFavoriteLastDT;
            entity.IsLiquidityCompliant = IsLiquidityCompliant;
            entity.IsTrending = IsTrending;
            entity.IsBookmarked = IsBookmarked;
            entity.IsFrozen = IsFrozen;
            entity.IsSuspended = IsSuspended;
            entity.IsParked = IsParked;
            entity.IsObsolete = IsObsolete;
        }
    }
}