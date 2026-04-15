namespace TradingCoins.Shared.Settings
{
    public class LimitSettings : BaseSettings<LimitSettings>
    {
        public decimal LiquidityLimit { get; set; } = 100000M;

        public decimal ValueLimit { get; set; } = 0.1M;

        public decimal PriceRangeLimit { get; set; } = 0.1M;

        public decimal TxnsM5 { get; set; } = 1M;

        public decimal TxnsH24 { get; set; } = 10M;

        public void IncrementLiquidityLimit(bool incrementUp)
        {
            LiquidityLimit = IncrementWithDynamicStep(LiquidityLimit, incrementUp, minValue: 1M);
        }

        public void IncrementValueLimit(bool incrementUp)
        {
            const decimal STEP = 0.01M;
            ValueLimit = Math.Max(ValueLimit + (incrementUp ? STEP : -STEP), STEP);
        }

        public void IncrementPriceRangeLimit(bool incrementUp)
        {
            const decimal STEP = 0.01M;
            PriceRangeLimit = Math.Max(PriceRangeLimit + (incrementUp ? STEP : -STEP), STEP);
        }

        public void IncrementTxnsM5(bool incrementUp)
        {
            TxnsM5 = IncrementWithDynamicStep(TxnsM5, incrementUp, minValue: 1M);
        }

        public void IncrementTxnsH24(bool incrementUp)
        {
            const decimal STEP = 10;
            TxnsH24 = Math.Max(TxnsH24 + (incrementUp ? STEP : -STEP), 0);
            //TxnsH24 = IncrementWithDynamicStep(TxnsH24, incrementUp, minValue: 1M);
        }
    }
}