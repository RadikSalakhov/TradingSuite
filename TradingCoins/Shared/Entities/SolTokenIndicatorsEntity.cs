namespace TradingCoins.Shared.Entities
{
    public class SolTokenIndicatorsEntity
    {
        public decimal BuyIndicator { get; set; }

        public decimal BuyLocalIndicator { get; set; }

        public decimal SellIndicator { get; set; }

        public decimal SellLocalIndicator { get; set; }

        public decimal ReduceIndicator { get; set; }

        public decimal TrendIndicator { get; set; }

        public decimal Trend2Indicator { get; set; }

        public decimal LiquidityIndicator { get; set; }

        public void CalculateReduceIndicator(decimal raw, decimal average)
        {
            if (raw > 0M && average > 0M)
                ReduceIndicator = raw / average;
            else
                ReduceIndicator = 0;
        }

        public void CalculateTrendIndicator(decimal raw, decimal average)
        {
            if (raw > 0M && average > 0M)
                TrendIndicator = raw / average;
            else
                TrendIndicator = 0;
        }

        public void CalculateTrend2Indicator(decimal raw, decimal average)
        {
            if (raw > 0M && average > 0M)
                Trend2Indicator = raw / average;
            else
                Trend2Indicator = 0;
        }

        public void CalculateLiquidityIndicator(decimal raw, decimal average)
        {
            if (raw > 0M && average > 0M)
                LiquidityIndicator = raw / average;
            else
                LiquidityIndicator = 0;
        }

        public static SolTokenIndicatorsEntity Create()
        {
            return new SolTokenIndicatorsEntity();
        }
    }
}