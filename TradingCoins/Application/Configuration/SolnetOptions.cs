using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Application.Configuration
{
    public class SolnetOptions
    {
        private const string INTERNAL_PASSWORD = "{REPLACE_WITH_REAL_ONE}";

        private string _mnemonic = string.Empty;

        public string MnemonicEncrypted { get; set; } = string.Empty;

        public string QuickNodeHttpProvider { get; set; } = string.Empty;

        public string QuickNodeWssProvider { get; set; } = string.Empty;

        public int ApiCallPeriodMS { get; set; }

        public int ApiHistoryCallPeriodMS { get; set; }

        public int ResendTransactionPeriodMS { get; set; }

        public string GetMnemonic()
        {
            if (string.IsNullOrEmpty(_mnemonic))
            {
                _mnemonic = EncryptionUtility.DecryptString(MnemonicEncrypted, INTERNAL_PASSWORD);
            }

            return _mnemonic;
        }
    }
}