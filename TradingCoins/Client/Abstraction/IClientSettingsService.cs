using TradingCoins.Client.Services.ClientSettingsEntries;
using TradingCoins.Client.Services.Data;

namespace TradingCoins.Client.Abstraction
{
    public interface IClientSettingsService
    {
        public event Func<Task>? Updated;

        CurrentPageClientSettingsEntry CurrentPage { get; }

        FilterModeClientSettingsEntry FilterMode { get; }

        FreezeSortClientSettingsEntry FreezeSort { get; }

        LimitModeClientSettingsEntry LimitMode { get; }

        ShowAllFavoritesClientSettingsEntry ShowAllFavorites { get; }

        ShowBlackListClientSettingsEntry ShowBlackList { get; }

        SortDirectionClientSettingsEntry SortDirection { get; }

        SortModeClientSettingsEntry SortMode { get; }

        TopTokenModeClientSettingsEntry TopTokenMode { get; }

        WindowSizeClientSettingsEntry WindowSize { get; }

        Task RaiseUpdated();

        bool IsPresetSet(ClientSettingsPreset preset);

        Task SetPreset(ClientSettingsPreset preset);

        Task SetDefaultPreset();

        Task ToggleWronglyParkedPreset();

        Task ToggleWronglyNotParkedPreset();
    }
}