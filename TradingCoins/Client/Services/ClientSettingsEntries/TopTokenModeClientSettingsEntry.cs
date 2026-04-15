using TradingCoins.Client.Services.ClientSettingsEntries.Base;
using TradingCoins.Shared.Data;

namespace TradingCoins.Client.Services.ClientSettingsEntries
{
    public class TopTokenModeClientSettingsEntry : BaseClientSettingsEntry<TopTokenMode>
    {
        public TopTokenModeClientSettingsEntry()
            : base(TopTokenMode.TRENDING)
        {
        }
    }
}