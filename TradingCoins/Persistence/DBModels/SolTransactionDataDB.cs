using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TradingCoins.Persistence.Base;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Persistence.DBModels
{
    [Table("SolTransactionData")]
    public class SolTransactionDataDB : BaseDB<SolTransactionDataKey, SolTransactionDataEntity, SolTransactionDataDB>
    {
        [Key, StringLength(128)]
        public string Signature { get; set; } = string.Empty;

        public byte[] Bytes { get; set; } = [];

        public SolTransactionDB? SolTransaction { get; set; }

        protected override void FromKeyInternal(SolTransactionDataKey key)
        {
            Signature = key.Signature;
        }

        protected override SolTransactionDataKey ToKeyInternal()
        {
            return new SolTransactionDataKey(Signature);
        }

        protected override void FromEntityInternal(SolTransactionDataEntity entity)
        {
            base.FromEntityInternal(entity);
            Bytes = entity.Bytes;
        }

        protected override void ToEntityInternal(SolTransactionDataEntity entity, Dictionary<Type, object> processedDict)
        {
            base.ToEntityInternal(entity, processedDict);

            entity.Bytes = Bytes;
        }
    }
}