namespace TradingCoins.Shared.Settings
{
    public class AutoSellSettings : BaseSettings<AutoSellSettings>
    {
        public bool UseIndicator { get; set; }

        public decimal IndicatorThreshold { get; set; } = 2M;

        public decimal AutoSellThreshold { get; set; } = 0.25M;

        public void ToggleUseIndicator()
        {
            UseIndicator = !UseIndicator;
        }

        public void IncrementIndicatorThreshold(bool incrementUp)
        {
            const decimal STEP = 0.1M;
            IndicatorThreshold = Math.Max(IndicatorThreshold + (incrementUp ? STEP : -STEP), STEP);
        }

        public void IncrementAutoSellThreshold(bool incrementUp)
        {
            const decimal STEP = 0.05M;
            AutoSellThreshold = Math.Max(AutoSellThreshold + (incrementUp ? STEP : -STEP), STEP);
        }
    }
}