namespace TradingCoins.Shared.Settings
{
    public class TelegramSettings : BaseSettings<TelegramSettings>
    {
        public bool PnlEnabled { get; set; }

        public bool LocalAEnabled { get; set; }

        public bool LocalBEnabled { get; set; }

        public bool ChangeAEnabled { get; set; }

        public bool ChangeBEnabled { get; set; }

        public bool SuspendedTransactionsEnabled { get; set; }

        public void TogglePnlEnabled()
        {
            PnlEnabled = !PnlEnabled;
        }

        public void ToggleLocalAEnabled()
        {
            LocalAEnabled = !LocalAEnabled;
        }

        public void ToggleLocalBEnabled()
        {
            LocalBEnabled = !LocalBEnabled;
        }

        public void ToggleChangeAEnabled()
        {
            ChangeAEnabled = !ChangeAEnabled;
        }

        public void ToggleChangeBEnabled()
        {
            ChangeBEnabled = !ChangeBEnabled;
        }

        public void ToggleSuspendedTransactionsEnabled()
        {
            SuspendedTransactionsEnabled = !SuspendedTransactionsEnabled;
        }
    }
}