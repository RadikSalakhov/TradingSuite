using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TradingCoins.Persistence.Base;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Persistence.DBModels
{
    [Table("GeneralHistory")]
    public class GeneralHistoryDB : BaseDB<GeneralHistoryKey, GeneralHistoryEntity, GeneralHistoryDB>
    {
        [Key]
        public DateTime RefDT { get; set; }

        public decimal SolPrice { get; set; }

        public decimal RallyCoeff { get; set; }

        public decimal TotalPNLMinus { get; set; }

        public decimal TotalPNLPlus { get; set; }

        protected override void FromKeyInternal(GeneralHistoryKey key)
        {
            RefDT = key.RefDT;
        }

        protected override GeneralHistoryKey ToKeyInternal()
        {
            return new GeneralHistoryKey(RefDT);
        }

        protected override void FromEntityInternal(GeneralHistoryEntity entity)
        {
            base.FromEntityInternal(entity);

            SolPrice = entity.Main.SolPrice;
            RallyCoeff = entity.Main.RallyCoeff;
            TotalPNLMinus = entity.Main.TotalPNLMinus;
            TotalPNLPlus = entity.Main.TotalPNLPlus;
        }

        protected override void ToEntityInternal(GeneralHistoryEntity entity, Dictionary<Type, object> processedDict)
        {
            base.ToEntityInternal(entity, processedDict);

            entity.Main.SolPrice = SolPrice;
            entity.Main.RallyCoeff = RallyCoeff;
            entity.Main.TotalPNLMinus = TotalPNLMinus;
            entity.Main.TotalPNLPlus = TotalPNLPlus;
        }
    }
}