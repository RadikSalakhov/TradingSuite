namespace TradingCoins.Shared.Settings
{
    public class ControlSettings : BaseSettings<ControlSettings>
    {
        public bool TradingBotEnabled { get; set; }

        public bool ProcessSuspended { get; set; }

        public bool ProcessParked { get; set; }

        public bool ProcessObsolete { get; set; }

        public bool ReduceEnabled { get; set; }

        public void ToggleTradingBotEnabled()
        {
            TradingBotEnabled = !TradingBotEnabled;
        }

        public void ToggleProcessSuspended()
        {
            ProcessSuspended = !ProcessSuspended;
        }

        public void ToggleProcessParked()
        {
            ProcessParked = !ProcessParked;
        }

        public void ToggleProcessObsolete()
        {
            ProcessObsolete = !ProcessObsolete;
        }

        public void ToggleReduceEnabled()
        {
            ReduceEnabled = !ReduceEnabled;
        }
    }
}