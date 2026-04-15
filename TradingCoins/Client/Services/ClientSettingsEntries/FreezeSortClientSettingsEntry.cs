using TradingCoins.Client.Services.ClientSettingsEntries.Base;

namespace TradingCoins.Client.Services.ClientSettingsEntries
{
    public class FreezeSortClientSettingsEntry : BaseClientSettingsEntry<bool>
    {
        public async Task Toggle()
        {
            await Set(!Value);
        }
    }
}