using System.Reflection;
using System.Text.Json;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;
using TradingCoins.Shared.Settings;

namespace TradingCoins.Persistence.Factories
{
    public static class SettingsFactory
    {
        #region Private Fields

        private static Dictionary<Type, Dictionary<string, PropertyInfo>> _propertiesCache = new();

        #endregion

        #region Public Methods

        public static TSettings CreateFromItemsWithFilter<TSettings>(IEnumerable<SettingsItemEntity> items)
            where TSettings : BaseSettings<TSettings>, new()
        {
            items = items.Where(v => v.TypeName == typeof(TSettings).Name);

            return CreateFromItems<TSettings>(items);
        }

        public static TSettings CreateFromItems<TSettings>(IEnumerable<SettingsItemEntity> items)
            where TSettings : BaseSettings<TSettings>, new()
        {
            var settings = new TSettings();

            if (!items.Any())
                return settings;

            var itemsDict = items
                .ToDictionary(v => v.PropertyName);

            var propertiesDict = getPropertiesDict<TSettings>();

            foreach (var kvp in propertiesDict)
            {
                var propertyValue = getPropertyValueFromItems<TSettings>(kvp.Value, itemsDict);
                if (propertyValue != null)
                    kvp.Value.SetValue(settings, propertyValue);
            }

            return settings;
        }

        public static IEnumerable<SettingsItemEntity> MergeItems<TSettings>(TSettings settings, IEnumerable<SettingsItemEntity> items)
            where TSettings : BaseSettings<TSettings>, new()
        {
            var itemsDict = items.ToDictionary(v => v.PropertyName);

            var propertiesDict = getPropertiesDict<TSettings>();

            var resultItems = new List<SettingsItemEntity>();

            foreach (var kvp in propertiesDict)
            {
                var newPropertyValue = kvp.Value.GetValue(settings);
                if (newPropertyValue == null)
                    continue;

                var oldPropertyValue = getPropertyValueFromItems<TSettings>(kvp.Value, itemsDict);
                if (oldPropertyValue != null && oldPropertyValue.Equals(newPropertyValue))
                    continue;

                var processedItem = setPropertyValueToItem<TSettings>(kvp.Value, itemsDict, newPropertyValue);
                if (processedItem != null)
                    resultItems.Add(processedItem);
            }

            return resultItems;
        }

        #endregion

        #region Private Methods

        private static Dictionary<string, PropertyInfo> getPropertiesDict<TSettings>()
            where TSettings : BaseSettings<TSettings>, new()
        {
            lock (_propertiesCache)
            {
                if (_propertiesCache.TryGetValue(typeof(TSettings), out Dictionary<string, PropertyInfo>? propertiesDict))
                    return propertiesDict;

                propertiesDict = new Dictionary<string, PropertyInfo>();
                _propertiesCache.Add(typeof(TSettings), propertiesDict);

                var properties = typeof(TSettings).GetProperties(BindingFlags.Instance | BindingFlags.Public);
                foreach (var property in properties)
                {
                    if (property.Name == "Key" || property.Name == "CreateDT" || property.Name == "UpdateDT")
                        continue;

                    if (!property.CanRead || !property.CanWrite)
                        continue;

                    propertiesDict.Add(property.Name, property);
                }

                return propertiesDict;
            }
        }

        private static object? getPropertyValueFromItems<TSettings>(PropertyInfo propertyInfo, Dictionary<string, SettingsItemEntity> itemsDict)
            where TSettings : BaseSettings<TSettings>, new()
        {
            try
            {
                if (propertyInfo.PropertyType == typeof(bool))
                    return getSettingsItemOrDefault<TSettings>(itemsDict, propertyInfo.Name).BoolValue;
                else if (propertyInfo.PropertyType == typeof(int))
                    return getSettingsItemOrDefault<TSettings>(itemsDict, propertyInfo.Name).IntValue;
                else if (propertyInfo.PropertyType == typeof(decimal))
                    return getSettingsItemOrDefault<TSettings>(itemsDict, propertyInfo.Name).DecimalValue;
                else if (propertyInfo.PropertyType == typeof(DateTime))
                    return getSettingsItemOrDefault<TSettings>(itemsDict, propertyInfo.Name).DateTimeValue;
                else if (propertyInfo.PropertyType == typeof(string))
                    return getSettingsItemOrDefault<TSettings>(itemsDict, propertyInfo.Name).StringValue;
                else
                {
                    var item = getSettingsItemOrDefault<TSettings>(itemsDict, propertyInfo.Name);
                    return !string.IsNullOrEmpty(item.StringValue)
                        ? JsonSerializer.Deserialize(item.StringValue, propertyInfo.PropertyType)
                        : null;
                }
            }
            catch
            {
                return null;
            }
        }

        private static SettingsItemEntity? setPropertyValueToItem<TSettings>(PropertyInfo propertyInfo, Dictionary<string, SettingsItemEntity> itemsDict, object? propertyValue)
            where TSettings : BaseSettings<TSettings>, new()
        {
            try
            {
                var item = getSettingsItemOrDefault<TSettings>(itemsDict, propertyInfo.Name);

                if (propertyInfo.PropertyType == typeof(bool))
                    item.BoolValue = propertyValue as bool? ?? false;
                else if (propertyInfo.PropertyType == typeof(int))
                    item.IntValue = propertyValue as int? ?? 0;
                else if (propertyInfo.PropertyType == typeof(decimal))
                    item.DecimalValue = propertyValue as decimal? ?? 0m;
                else if (propertyInfo.PropertyType == typeof(DateTime))
                    item.DateTimeValue = propertyValue as DateTime? ?? DateTime.MinValue;
                else if (propertyInfo.PropertyType == typeof(string))
                    item.StringValue = propertyValue as string ?? string.Empty;
                else
                    item.StringValue = JsonSerializer.Serialize(propertyValue);

                return item;
            }
            catch
            {
                return null;
            }
        }

        private static SettingsItemEntity getSettingsItemOrDefault<TSettings>(Dictionary<string, SettingsItemEntity> itemsDict, string name)
            where TSettings : BaseSettings<TSettings>, new()
        {
            if (!itemsDict.TryGetValue(name, out SettingsItemEntity? item))
            {
                var key = new SettingsItemKey(typeof(TSettings).Name, name);
                item = new SettingsItemEntity(key);
            }

            return item;
        }

        #endregion
    }
}