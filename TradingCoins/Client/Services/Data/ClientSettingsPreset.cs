using TradingCoins.Shared.Data;

namespace TradingCoins.Client.Services.Data
{
    public class ClientSettingsPreset
    {
        public int CurrentPage { get; set; }

        public SortDirection SortDirection { get; set; }

        public SortMode SortMode { get; set; }

        public FilterMode FilterMode { get; set; }

        public Dictionary<LimitMode, bool> LimitModes { get; set; }

        public ClientSettingsPreset(
            int currentPage,
            SortDirection sortDirection,
            SortMode sortMode,
            FilterMode filterMode,
            Dictionary<LimitMode, bool> limitModes)
        {
            CurrentPage = currentPage;
            SortDirection = sortDirection;
            SortMode = sortMode;
            FilterMode = filterMode;
            LimitModes = limitModes ?? [];
        }
    }
}