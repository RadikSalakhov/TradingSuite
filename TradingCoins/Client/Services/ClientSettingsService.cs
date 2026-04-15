using System.Drawing;
using TradingCoins.Client.Abstraction;
using TradingCoins.Client.Services.ClientSettingsEntries;
using TradingCoins.Client.Services.Data;
using TradingCoins.Shared.Data;

namespace TradingCoins.Client.Services
{
    public class ClientSettingsService : IClientSettingsService
    {
        public event Func<Task>? Updated;

        public CurrentPageClientSettingsEntry CurrentPage { get; } = new CurrentPageClientSettingsEntry();

        public FilterModeClientSettingsEntry FilterMode { get; } = new FilterModeClientSettingsEntry();

        public FreezeSortClientSettingsEntry FreezeSort { get; } = new FreezeSortClientSettingsEntry();

        public LimitModeClientSettingsEntry LimitMode { get; } = new LimitModeClientSettingsEntry();

        public ShowAllFavoritesClientSettingsEntry ShowAllFavorites { get; } = new ShowAllFavoritesClientSettingsEntry();

        public ShowBlackListClientSettingsEntry ShowBlackList { get; } = new ShowBlackListClientSettingsEntry();

        public SortDirectionClientSettingsEntry SortDirection { get; } = new SortDirectionClientSettingsEntry();

        public SortModeClientSettingsEntry SortMode { get; } = new SortModeClientSettingsEntry();

        public TopTokenModeClientSettingsEntry TopTokenMode { get; } = new TopTokenModeClientSettingsEntry();

        public WindowSizeClientSettingsEntry WindowSize { get; } = new WindowSizeClientSettingsEntry();

        public ClientSettingsService()
        {
            CurrentPage.Updated += currentPage_Updated;
            FilterMode.Updated += filterMode_Updated;
            FreezeSort.Updated += freezeSort_Updated;
            LimitMode.Updated += limitMode_Updated;
            ShowAllFavorites.Updated += showAllFavorites_Updated;
            ShowBlackList.Updated += showBlackList_Updated;
            SortDirection.Updated += sortDirection_Updated;
            SortMode.Updated += sortMode_Updated;
            TopTokenMode.Updated += topTokenMode_Updated;
            WindowSize.Updated += windowSize_Updated;
        }

        public async Task RaiseUpdated()
        {
            if (Updated != null)
                await Updated.Invoke();
        }

        public bool IsPresetSet(ClientSettingsPreset preset)
        {
            if (preset == null)
                return false;

            if (FreezeSort.Value)
                return false;

            if (CurrentPage.Value != preset.CurrentPage)
                return false;

            if (SortDirection.Value != preset.SortDirection)
                return false;

            if (SortMode.Value != preset.SortMode)
                return false;

            if (FilterMode.Value != preset.FilterMode || FilterMode.ExcludeMode)
                return false;

            var actualLimitModes = LimitMode.GetSetValues();
            if (actualLimitModes.Count() != preset.LimitModes.Count())
                return false;

            foreach (var presetLimitMode in preset.LimitModes)
            {
                if (!LimitMode.IsSet(presetLimitMode.Key))
                    return false;

                if (presetLimitMode.Value && !LimitMode.IsExcludeModeSet(presetLimitMode.Key))
                    return false;

                if (!presetLimitMode.Value && LimitMode.IsExcludeModeSet(presetLimitMode.Key))
                    return false;
            }

            foreach (var actualLimitMode in actualLimitModes)
            {
                if (!preset.LimitModes.ContainsKey(actualLimitMode))
                    return false;

                var presetExcludeModeSet = preset.LimitModes[actualLimitMode];

                if (presetExcludeModeSet && !LimitMode.IsExcludeModeSet(actualLimitMode))
                    return false;

                if (!presetExcludeModeSet && LimitMode.IsExcludeModeSet(actualLimitMode))
                    return false;
            }

            return true;
        }

        public async Task SetPreset(ClientSettingsPreset preset)
        {
            if (CurrentPage.Value != preset.CurrentPage)
                await CurrentPage.Set(preset.CurrentPage);

            if (SortDirection.Value != preset.SortDirection)
                await SortDirection.Set(preset.SortDirection);

            if (SortMode.Value != preset.SortMode)
                await SortMode.Set(preset.SortMode);

            await FreezeSort.Set(false);

            if (FilterMode.Value != preset.FilterMode || FilterMode.ExcludeMode)
            {
                await FilterMode.SetWithExcludeMode(preset.FilterMode, excludeMode: false);
            }

            await LimitMode.Clear();

            foreach (var presetLimitMode in preset.LimitModes)
            {
                if (!LimitMode.IsSet(presetLimitMode.Key))
                    await LimitMode.Add(presetLimitMode.Key);

                await LimitMode.SetExcludeMode(presetLimitMode.Key, presetLimitMode.Value);
            }
        }

        public async Task SetDefaultPreset()
        {
            var preset = new ClientSettingsPreset(
                0,
                Shared.Data.SortDirection.DESC,
                Shared.Data.SortMode.SELL_LOCAL_INDICATOR,
                Shared.Data.FilterMode.TRADING_BOT_ENABLED,
                []);

            if (!IsPresetSet(preset))
                await SetPreset(preset);
        }

        public async Task ToggleWronglyParkedPreset()
        {
            var preset = new ClientSettingsPreset(
                0,
                Shared.Data.SortDirection.DESC,
                Shared.Data.SortMode.HOLDERS_AMOUNT,
                Shared.Data.FilterMode.PARKED,
                new Dictionary<LimitMode, bool>()
                {
                    {Shared.Data.LimitMode.SECURITY_ISSUES, true}
                });

            if (IsPresetSet(preset))
                await SetDefaultPreset();
            else
                await SetPreset(preset);
        }

        public async Task ToggleWronglyNotParkedPreset()
        {
            var preset = new ClientSettingsPreset(
                0,
                Shared.Data.SortDirection.ASC,
                Shared.Data.SortMode.VALUE_SOL,
                Shared.Data.FilterMode.TRADING_BOT_ENABLED,
                new Dictionary<LimitMode, bool>()
                {
                    {Shared.Data.LimitMode.SECURITY_ISSUES, false}
                });

            if (IsPresetSet(preset))
                await SetDefaultPreset();
            else
                await SetPreset(preset);
        }

        private async Task currentPage_Updated(int value)
        {
            await RaiseUpdated();
        }

        private async Task filterMode_Updated(FilterMode value)
        {
            await RaiseUpdated();
        }

        private async Task disabledTradingBot_Updated(bool value)
        {
            await RaiseUpdated();
        }

        private async Task freezeSort_Updated(bool value)
        {
            await RaiseUpdated();
        }

        private async Task limitMode_Updated(LimitMode value)
        {
            await RaiseUpdated();
        }

        private async Task medianMode_Updated(bool value)
        {
            await RaiseUpdated();
        }

        private async Task showAllFavorites_Updated(bool value)
        {
            await RaiseUpdated();
        }

        private async Task showBlackList_Updated(bool value)
        {
            await RaiseUpdated();
        }

        private async Task sortDirection_Updated(SortDirection value)
        {
            await RaiseUpdated();
        }

        private async Task sortMode_Updated(SortMode value)
        {
            await RaiseUpdated();
        }

        private async Task statisticsMode_Updated(bool value)
        {
            await RaiseUpdated();
        }

        private async Task topTokenMode_Updated(TopTokenMode value)
        {
            await RaiseUpdated();
        }

        private async Task windowSize_Updated(Size value)
        {
            await RaiseUpdated();
        }
    }
}