namespace TradingCoins.Shared.Settings
{
    public class GridTradingSettings : BaseSettings<GridTradingSettings>
    {
        public decimal StepSolValue { get; set; } = 0.25M;

        public decimal BuyPnlThreshold { get; set; } = -0.004M;

        public decimal SellPnlThreshold { get; set; } = 0.01M;

        public void IncrementStepSolValue(bool incrementUp)
        {
            const decimal STEP = 0.1M;
            StepSolValue = Math.Max(StepSolValue + (incrementUp ? STEP : -STEP), STEP);
        }

        public void IncrementBuyPnlThreshold(bool incrementUp)
        {
            const decimal STEP = 0.001M;
            BuyPnlThreshold = Math.Min(BuyPnlThreshold + (incrementUp ? STEP : -STEP), -STEP);
        }

        public void IncrementSellPnlThreshold(bool incrementUp)
        {
            const decimal STEP = 0.001M;
            SellPnlThreshold = Math.Max(SellPnlThreshold + (incrementUp ? STEP : -STEP), STEP);
        }
    }
}