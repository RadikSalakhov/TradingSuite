using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TradingCoins.Persistence.Base;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Persistence.DBModels
{
    [Table("SolTransactionHistory")]
    public class SolTransactionHistoryDB : BaseDB<SolTransactionHistoryKey, SolTransactionHistoryEntity, SolTransactionHistoryDB>
    {
        [Key, StringLength(128)]
        public string Signature { get; set; } = string.Empty;

        public ulong Slot { get; set; }

        public DateTime BlockTime { get; set; }

        [StringLength(64)]
        public string InputAddress { get; set; } = string.Empty;

        [StringLength(64)]
        public string OutputAddress { get; set; } = string.Empty;

        public SolTransactionHistoryStatus Status { get; set; }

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

        protected override void FromKeyInternal(SolTransactionHistoryKey key)
        {
            Signature = key.Signature;
        }

        protected override SolTransactionHistoryKey ToKeyInternal()
        {
            return new SolTransactionHistoryKey(Signature);
        }

        protected override void FromEntityInternal(SolTransactionHistoryEntity entity)
        {
            base.FromEntityInternal(entity);

            Slot = entity.Slot;
            BlockTime = entity.BlockTime;
            InputAddress = entity.InputAddress;
            OutputAddress = entity.OutputAddress;
            Status = entity.Status;
            InputDecimalPlaces = entity.InputDecimalPlaces;
            InputPreBalanceRaw = Convert.ToDecimal(entity.InputPreBalanceRaw);
            InputPostBalanceRaw = Convert.ToDecimal(entity.InputPostBalanceRaw);
            OutputDecimalPlaces = entity.OutputDecimalPlaces;
            OutputPreBalanceRaw = Convert.ToDecimal(entity.OutputPreBalanceRaw);
            OutputPostBalanceRaw = Convert.ToDecimal(entity.OutputPostBalanceRaw);
            SolFeeRaw = Convert.ToDecimal(entity.SolFeeRaw);
            SolDiffRaw = entity.SolDiffRaw;
        }

        protected override void ToEntityInternal(SolTransactionHistoryEntity entity, Dictionary<Type, object> processedDict)
        {
            base.ToEntityInternal(entity, processedDict);

            entity.Slot = Slot;
            entity.BlockTime = BlockTime;
            entity.InputAddress = InputAddress;
            entity.OutputAddress = OutputAddress;
            entity.Status = Status;
            entity.InputDecimalPlaces = InputDecimalPlaces;
            entity.InputPreBalanceRaw = Convert.ToUInt64(InputPreBalanceRaw);
            entity.InputPostBalanceRaw = Convert.ToUInt64(InputPostBalanceRaw);
            entity.OutputDecimalPlaces = OutputDecimalPlaces;
            entity.OutputPreBalanceRaw = Convert.ToUInt64(OutputPreBalanceRaw);
            entity.OutputPostBalanceRaw = Convert.ToUInt64(OutputPostBalanceRaw);
            entity.SolFeeRaw = Convert.ToUInt64(SolFeeRaw);
            entity.SolDiffRaw = SolDiffRaw;
        }
    }
}