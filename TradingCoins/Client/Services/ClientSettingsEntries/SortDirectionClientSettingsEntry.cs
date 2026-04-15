using TradingCoins.Client.Services.ClientSettingsEntries.Base;
using TradingCoins.Shared.Data;

namespace TradingCoins.Client.Services.ClientSettingsEntries
{
    public class SortDirectionClientSettingsEntry : BaseClientSettingsEntry<SortDirection>
    {
        public SortDirectionClientSettingsEntry()
            : base(SortDirection.DESC)
        {
        }

        public async Task ToggleSortDirection()
        {
            if (Value == SortDirection._EMPTY)
                await Set(SortDirection.ASC);
            else if (Value == SortDirection.ASC)
                await Set(SortDirection.DESC);
            else
                await Set(SortDirection.ASC);
        }
    }
}