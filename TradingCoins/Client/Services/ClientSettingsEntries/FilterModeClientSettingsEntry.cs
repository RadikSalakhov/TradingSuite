using TradingCoins.Client.Services.ClientSettingsEntries.Base;
using TradingCoins.Shared.Data;

namespace TradingCoins.Client.Services.ClientSettingsEntries
{
    public class FilterModeClientSettingsEntry : BaseClientSettingsEntry<FilterMode>
    {
        public bool ExcludeMode { get; private set; }

        public FilterModeClientSettingsEntry()
            : base(FilterMode.TRADING_BOT_ENABLED)
        {
        }

        public async Task SetWithExcludeMode(FilterMode value, bool excludeMode)
        {
            ExcludeMode = excludeMode;

            await Set(value);
        }

        public async Task SetWithExcludeModeToggle(FilterMode value)
        {
            if (value == Value)
                ExcludeMode = !ExcludeMode;
            else
                ExcludeMode = false;

            await Set(value);
        }
    }
}