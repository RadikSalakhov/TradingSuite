using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TradingCoins.Persistence.Base;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Persistence.DBModels
{
    [Table("GridPosition")]
    [PrimaryKey("Address", "RefDT")]
    public class GridPositionDB : BaseDB<GridPositionKey, GridPositionEntity, GridPositionDB>
    {
        [StringLength(64)]
        public string Address { get; set; } = string.Empty;

        public DateTime RefDT { get; set; }

        [Column(TypeName = "decimal(38,0)")]
        public decimal TokensAmountRaw { get; set; }

        public int TokenDecimalPlaces { get; set; }

        public long BuySolDiffRaw { get; set; }

        public long SellSolDiffRaw { get; set; }

        public GridPositionStatus Status { get; set; }

        [StringLength(128)]
        public string? BuyTransactionSignature { get; set; }

        [StringLength(128)]
        public string? SellTransactionSignature { get; set; }

        protected override void FromKeyInternal(GridPositionKey key)
        {
            Address = key.Address;
            RefDT = key.RefDT;
        }

        protected override GridPositionKey ToKeyInternal()
        {
            return new GridPositionKey(Address, RefDT);
        }

        protected override void FromEntityInternal(GridPositionEntity entity)
        {
            base.FromEntityInternal(entity);

            TokensAmountRaw = Convert.ToDecimal(entity.TokensAmountRaw);
            TokenDecimalPlaces = entity.TokenDecimalPlaces;
            BuySolDiffRaw = entity.BuySolDiffRaw;
            SellSolDiffRaw = entity.SellSolDiffRaw;
            Status = entity.Status;
            BuyTransactionSignature = entity.BuyTransactionSignature;
            SellTransactionSignature = entity.SellTransactionSignature;
        }

        protected override void ToEntityInternal(GridPositionEntity entity, Dictionary<Type, object> processedDict)
        {
            base.ToEntityInternal(entity, processedDict);

            entity.TokensAmountRaw = Convert.ToUInt64(TokensAmountRaw);
            entity.TokenDecimalPlaces = TokenDecimalPlaces;
            entity.BuySolDiffRaw = BuySolDiffRaw;
            entity.SellSolDiffRaw = SellSolDiffRaw;
            entity.Status = Status;
            entity.BuyTransactionSignature = BuyTransactionSignature;
            entity.SellTransactionSignature = SellTransactionSignature;
        }
    }
}