using TradingCoins.Shared.Base;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Keys;
using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Shared.Entities
{
    public class GridPositionEntity : BaseEntity<GridPositionKey, GridPositionEntity>
    {
        public string Address
        {
            get => Key.Address;
            set => Key.Address = value;
        }

        public DateTime RefDT
        {
            get => Key.RefDT;
            set => Key.RefDT = value;
        }

        public ulong TokensAmountRaw { get; set; }

        public int TokenDecimalPlaces { get; set; }

        public long BuySolDiffRaw { get; set; }

        public long SellSolDiffRaw { get; set; }

        public GridPositionStatus Status { get; set; }

        public string? BuyTransactionSignature { get; set; }

        public string? SellTransactionSignature { get; set; }

        public GridPositionEntity()
        {
        }

        public GridPositionEntity(GridPositionKey key)
            : base(key)
        {
        }

        public decimal GetTokensAmountDecimal() => TradingUtilities.ConvertRawToDecimal(TokensAmountRaw, TokenDecimalPlaces);

        public decimal GetBuySolDiffDecimal() => TradingUtilities.ConvertRawToDecimalSol(BuySolDiffRaw);

        public decimal GetSellSolDiffDecimal() => TradingUtilities.ConvertRawToDecimalSol(SellSolDiffRaw);

        public decimal GetBuyPriceDecimal()
        {
            var tokensAmountDecimal = GetTokensAmountDecimal();
            var buySolDiffDecimal = GetBuySolDiffDecimal();

            if (tokensAmountDecimal == 0M)
                return 0M;

            return Math.Abs(buySolDiffDecimal / tokensAmountDecimal);
        }

        public decimal GetSellPriceDecimal()
        {
            var tokensAmountDecimal = GetTokensAmountDecimal();
            var sellSolDiffDecimal = GetSellSolDiffDecimal();

            if (tokensAmountDecimal == 0M)
                return 0M;

            return Math.Abs(sellSolDiffDecimal / tokensAmountDecimal);
        }

        public decimal GetCurrentPnlCoeff(decimal currentPrice)
        {
            var buyPrice = GetBuyPriceDecimal();
            if (buyPrice <= 0 || currentPrice <= 0)
                return 0;

            return (currentPrice / buyPrice) - 1M;
        }

        public static GridPositionEntity Create(string address, DateTime refDT)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Can't be null and empty", nameof(address));

            if (refDT == DateTime.MinValue)
                throw new ArgumentException("Can't be MinValue", nameof(refDT));

            return new GridPositionEntity
            {
                Address = address,
                RefDT = refDT
            };
        }
    }
}