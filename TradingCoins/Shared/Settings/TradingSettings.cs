namespace TradingCoins.Shared.Settings
{
    public class TradingSettings : BaseSettings<TradingSettings>
    {
        public decimal ReferenceSolValue { get; set; } = 0.001M;

        public decimal MaxSolValue { get; set; } = 0.01M;

        public bool LocalAThresholdEnabled { get; set; }

        public bool LocalBThresholdEnabled { get; set; }

        public bool SellTokensWithSecurityIssues { get; set; } = true;

        public void IncrementReferenceSolValue(bool incrementUp)
        {
            const decimal STEP = 0.001M;
            ReferenceSolValue = Math.Max(ReferenceSolValue + (incrementUp ? STEP : -STEP), STEP);
        }

        public void IncrementMaxSolValue(bool incrementUp)
        {
            const decimal STEP = 0.01M;
            MaxSolValue = Math.Max(MaxSolValue + (incrementUp ? STEP : -STEP), STEP);
        }

        public void ToggleLocalAThresholdEnabled()
        {
            LocalAThresholdEnabled = !LocalAThresholdEnabled;
        }

        public void ToggleLocalBThresholdEnabled()
        {
            LocalBThresholdEnabled = !LocalBThresholdEnabled;
        }

        public void ToggleSellTokensWithSecurityIssues()
        {
            SellTokensWithSecurityIssues = !SellTokensWithSecurityIssues;
        }
    }
}