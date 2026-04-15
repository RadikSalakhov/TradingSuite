using TradingCoins.Client.Services.ClientSettingsEntries.Base;
using TradingCoins.Shared.Data;

namespace TradingCoins.Client.Services.ClientSettingsEntries
{
    public class SortModeClientSettingsEntry : BaseClientSettingsEntry<SortMode>
    {
        public SortModeClientSettingsEntry()
            : base(SortMode.SELL_LOCAL_INDICATOR)
        {
        }
    }
}