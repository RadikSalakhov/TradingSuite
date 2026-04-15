namespace TradingCoins.Shared.Settings
{
    public class AutoBuySettings : BaseSettings<AutoBuySettings>
    {
        public bool UseIndicator { get; set; }

        public decimal IndicatorAThreshold { get; set; } = 6M;

        public decimal IndicatorBThreshold { get; set; } = 24M;

        public decimal AutoBuyThreshold { get; set; } = -1M;

        public void ToggleUseIndicator()
        {
            UseIndicator = !UseIndicator;
        }

        public void IncrementIndicatorAThreshold(bool incrementUp)
        {
            const decimal STEP = 1M;
            IndicatorAThreshold = Math.Max(IndicatorAThreshold + (incrementUp ? STEP : -STEP), STEP);
        }

        public void IncrementIndicatorBThreshold(bool incrementUp)
        {
            const decimal STEP = 1M;
            IndicatorBThreshold = Math.Max(IndicatorBThreshold + (incrementUp ? STEP : -STEP), STEP);
        }

        public void IncrementAutoBuyThreshold(bool incrementUp)
        {
            const decimal STEP = 0.05M;
            AutoBuyThreshold = Math.Min(AutoBuyThreshold + (incrementUp ? STEP : -STEP), -STEP);
        }
    }
}