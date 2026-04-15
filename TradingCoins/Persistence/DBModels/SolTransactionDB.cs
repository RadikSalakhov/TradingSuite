using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TradingCoins.Persistence.Base;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Persistence.DBModels
{
    [Table("SolTransaction")]
    public class SolTransactionDB : BaseDB<SolTransactionKey, SolTransactionEntity, SolTransactionDB>
    {
        [Key, StringLength(128)]
        public string Signature { get; set; } = string.Empty;

        [StringLength(64)]
        public string InputAddress { get; set; } = string.Empty;

        [StringLength(64)]
        public string OutputAddress { get; set; } = string.Empty;

        public SolTransactionStatus SolTransactionStatus { get; set; }

        [StringLength(1024)]
        public string SolTransactionError { get; set; } = string.Empty;

        public ulong LastValidBlockHeight { get; set; }

        public DateTime LastSendTransactionDT { get; set; }

        public int InputDecimalPlaces { get; set; }

        [Column(TypeName = "decimal(38,0)")]
        public decimal InputPreBalanceRaw { get; set; }

        [Column(TypeName = "decimal(38,0)")]
        public decimal InputPostBalanceRaw { get; set; }

        public int OutputDecimalPlaces { get; set; }

        [Column(TypeName = "decimal(38,0)")]
        public decimal OutputPreBalanceRaw { get; set; }

        [Column(TypeName = "decimal(38,0)")]
        public decimal OutputPostBalanceRaw { get; set; }

        [Column(TypeName = "decimal(38,0)")]
        public decimal SolFeeRaw { get; set; }

        public long SolDiffRaw { get; set; }

        public SolTransactionDataDB? SolTransactionData { get; set; }

        protected override void FromKeyInternal(SolTransactionKey key)
        {
            Signature = key.Signature;
        }

        protected override SolTransactionKey ToKeyInternal()
        {
            return new SolTransactionKey(Signature);
        }

        protected override void FromEntityInternal(SolTransactionEntity entity)
        {
            base.FromEntityInternal(entity);

            InputAddress = entity.InputAddress;
            OutputAddress = entity.OutputAddress;
            LastValidBlockHeight = entity.LastValidBlockHeight;
            LastSendTransactionDT = entity.LastSendTransactionDT;
            SolTransactionStatus = entity.SolTransactionStatus;
            SolTransactionError = entity.SolTransactionError;
            InputDecimalPlaces = entity.InputDecimalPlaces;
            InputPreBalanceRaw = Convert.ToDecimal(entity.InputPreBalanceRaw);
            InputPostBalanceRaw = Convert.ToDecimal(entity.InputPostBalanceRaw);
            OutputDecimalPlaces = entity.OutputDecimalPlaces;
            OutputPreBalanceRaw = Convert.ToDecimal(entity.OutputPreBalanceRaw);
            OutputPostBalanceRaw = Convert.ToDecimal(entity.OutputPostBalanceRaw);
            SolFeeRaw = Convert.ToDecimal(entity.SolFeeRaw);
            SolDiffRaw = entity.SolDiffRaw;
        }

        protected override void ToEntityInternal(SolTransactionEntity entity, Dictionary<Type, object> processedDict)
        {
            base.ToEntityInternal(entity, processedDict);

            entity.InputAddress = InputAddress;
            entity.OutputAddress = OutputAddress;
            entity.LastValidBlockHeight = LastValidBlockHeight;
            entity.LastSendTransactionDT = LastSendTransactionDT;
            entity.SolTransactionStatus = SolTransactionStatus;
            entity.SolTransactionError = SolTransactionError;
            entity.InputDecimalPlaces = InputDecimalPlaces;
            entity.InputPreBalanceRaw = Convert.ToUInt64(InputPreBalanceRaw);
            entity.InputPostBalanceRaw = Convert.ToUInt64(InputPostBalanceRaw);
            entity.OutputDecimalPlaces = OutputDecimalPlaces;
            entity.OutputPreBalanceRaw = Convert.ToUInt64(OutputPreBalanceRaw);
            entity.OutputPostBalanceRaw = Convert.ToUInt64(OutputPostBalanceRaw);
            entity.SolFeeRaw = Convert.ToUInt64(SolFeeRaw);
            entity.SolDiffRaw = SolDiffRaw;

            if (SolTransactionData != null)
                entity.SolTransactionData = SolTransactionData.ToEntity(processedDict);
        }
    }
}