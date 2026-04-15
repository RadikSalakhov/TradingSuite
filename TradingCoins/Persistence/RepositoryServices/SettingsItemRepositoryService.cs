using Microsoft.EntityFrameworkCore;
using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Persistence.Base;
using TradingCoins.Persistence.Contexts;
using TradingCoins.Persistence.DBModels;
using TradingCoins.Persistence.Factories;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;
using TradingCoins.Shared.Settings;

namespace TradingCoins.Persistence.RepositoryServices
{
    public class SettingsItemRepositoryService : BaseRepositoryService<SettingsItemKey, SettingsItemEntity, SettingsItemDB>, ISettingsItemRepositoryService
    {
        public SettingsItemRepositoryService(DataContext dataContext)
            : base(dataContext, dataContext.SettingsItem)
        {
        }

        protected override IQueryable<SettingsItemDB> ApplyFilterByKey(IQueryable<SettingsItemDB> query, SettingsItemKey key)
        {
            return query.Where(v => v.TypeName == key.TypeName && v.PropertyName == key.PropertyName);
        }

        public async Task<IEnumerable<SettingsItemEntity>> GetByTypeName(string typeName)
        {
            var query = GetDefaultQuery();

            var records = await query.Where(v => v.TypeName == typeName).ToListAsync();

            return records.Select(v => v.ToEntity());
        }

        public async Task<ServerSettings> LoadServerSettings()
        {
            var allItems = await GetAll();

            var serverSettings = new ServerSettings();

            serverSettings.Control = SettingsFactory.CreateFromItemsWithFilter<ControlSettings>(allItems);
            serverSettings.General = SettingsFactory.CreateFromItemsWithFilter<GeneralSettings>(allItems);
            serverSettings.Trading = SettingsFactory.CreateFromItemsWithFilter<TradingSettings>(allItems);
            serverSettings.GridTrading = SettingsFactory.CreateFromItemsWithFilter<GridTradingSettings>(allItems);
            serverSettings.AutoSell = SettingsFactory.CreateFromItemsWithFilter<AutoSellSettings>(allItems);
            serverSettings.AutoBuy = SettingsFactory.CreateFromItemsWithFilter<AutoBuySettings>(allItems);
            serverSettings.Telegram = SettingsFactory.CreateFromItemsWithFilter<TelegramSettings>(allItems);
            serverSettings.Limit = SettingsFactory.CreateFromItemsWithFilter<LimitSettings>(allItems);
            serverSettings.Threshold = SettingsFactory.CreateFromItemsWithFilter<ThresholdSettings>(allItems);
            serverSettings.Tools = SettingsFactory.CreateFromItemsWithFilter<ToolsSettings>(allItems);
            serverSettings.Favorites = SettingsFactory.CreateFromItemsWithFilter<FavoritesSettings>(allItems);

            return serverSettings;
        }

        public async Task<ServerSettings> SaveServerSettings(ServerSettings entity)
        {
            var mergedItems = new List<SettingsItemEntity>();

            {//ControlSettings
                var sourceItems = await GetByTypeName(nameof(ControlSettings));
                var targetItems = SettingsFactory.MergeItems(entity.Control, sourceItems);
                if (targetItems.Any())
                    mergedItems.AddRange(targetItems);
            }

            {//GeneralSettings
                var sourceItems = await GetByTypeName(nameof(GeneralSettings));
                var targetItems = SettingsFactory.MergeItems(entity.General, sourceItems);
                if (targetItems.Any())
                    mergedItems.AddRange(targetItems);
            }

            {//TradingSettings
                var sourceItems = await GetByTypeName(nameof(TradingSettings));
                var targetItems = SettingsFactory.MergeItems(entity.Trading, sourceItems);
                if (targetItems.Any())
                    mergedItems.AddRange(targetItems);
            }

            {//GridTradingSettings
                var sourceItems = await GetByTypeName(nameof(GridTradingSettings));
                var targetItems = SettingsFactory.MergeItems(entity.GridTrading, sourceItems);
                if (targetItems.Any())
                    mergedItems.AddRange(targetItems);
            }

            {//AutoSellSettings
                var sourceItems = await GetByTypeName(nameof(AutoSellSettings));
                var targetItems = SettingsFactory.MergeItems(entity.AutoSell, sourceItems);
                if (targetItems.Any())
                    mergedItems.AddRange(targetItems);
            }

            {//AutoBuySettings
                var sourceItems = await GetByTypeName(nameof(AutoBuySettings));
                var targetItems = SettingsFactory.MergeItems(entity.AutoBuy, sourceItems);
                if (targetItems.Any())
                    mergedItems.AddRange(targetItems);
            }

            {//TelegramSettings
                var sourceItems = await GetByTypeName(nameof(TelegramSettings));
                var targetItems = SettingsFactory.MergeItems(entity.Telegram, sourceItems);
                if (targetItems.Any())
                    mergedItems.AddRange(targetItems);
            }

            {//LimitSettings
                var sourceItems = await GetByTypeName(nameof(LimitSettings));
                var targetItems = SettingsFactory.MergeItems(entity.Limit, sourceItems);
                if (targetItems.Any())
                    mergedItems.AddRange(targetItems);
            }

            {//ThresholdSettings
                var sourceItems = await GetByTypeName(nameof(ThresholdSettings));
                var targetItems = SettingsFactory.MergeItems(entity.Threshold, sourceItems);
                if (targetItems.Any())
                    mergedItems.AddRange(targetItems);
            }

            {//ToolsSettings
                var sourceItems = await GetByTypeName(nameof(ToolsSettings));
                var targetItems = SettingsFactory.MergeItems(entity.Tools, sourceItems);
                if (targetItems.Any())
                    mergedItems.AddRange(targetItems);
            }

            {//ToolsSettings
                var sourceItems = await GetByTypeName(nameof(FavoritesSettings));
                var targetItems = SettingsFactory.MergeItems(entity.Favorites, sourceItems);
                if (targetItems.Any())
                    mergedItems.AddRange(targetItems);
            }

            if (mergedItems.Any())
                await CreateOrUpdate(mergedItems);

            return await LoadServerSettings();
        }
    }
}