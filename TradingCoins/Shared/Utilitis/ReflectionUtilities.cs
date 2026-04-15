using System.Reflection;
using TradingCoins.Shared.Entities;

namespace TradingCoins.Shared.Utilitis
{
    public static class ReflectionUtilities
    {
        private static readonly Dictionary<Type, PropertyInfo[]> _propertiesDict = new Dictionary<Type, PropertyInfo[]>();

        public static bool CopyProperties<T>(T source, T target, bool onlyScalar = false, IEnumerable<string>? onlyProperties = null, IEnumerable<string>? skipProperties = null)
        {
            if (source == null || target == null)
                return false;

            var hasChanges = false;

            var properties = GetProperties<T>();

            foreach (var property in properties)
            {
                if (onlyScalar && !property.PropertyType.IsValueType && property.PropertyType != typeof(string))
                    continue;

                if (onlyProperties != null && !onlyProperties.Contains(property.Name))
                    continue;

                if (skipProperties != null && skipProperties.Contains(property.Name))
                    continue;

                var valueSource = property.GetValue(source, null);
                var valueTarget = property.GetValue(target, null);

                if (!CommonUtilities.AreEqual(valueSource, valueTarget))
                {
                    property.SetValue(target, valueSource, null);
                    hasChanges = true;
                }
            }

            return hasChanges;
        }

        //public static bool HasChangedScalarProperties<T>(T a, T b, IEnumerable<string>? skipProperties = null)
        //{
        //    if (a == null || b == null)
        //        return false;

        //    var properties = getProperties<T>();

        //    foreach (var property in properties)
        //    {
        //        if (skipProperties != null && skipProperties.Contains(property.Name))
        //            continue;

        //        if (!property.PropertyType.IsValueType && property.PropertyType != typeof(string))
        //            continue;

        //        var valueA = property.GetValue(a, null);
        //        var valueB = property.GetValue(a, null);

        //        if (!CommonUtilities.AreEqual(valueA, valueB))
        //            return true;
        //    }

        //    return false;
        //}

        public static PropertyInfo[] GetProperties<T>()
        {
            lock (_propertiesDict)
            {
                if (_propertiesDict.TryGetValue(typeof(T), out PropertyInfo[]? properties))
                    return properties;

                properties = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public);

                properties = properties.Where(v => v.CanWrite && v.CanRead).ToArray();

                _propertiesDict.Add(typeof(T), properties);

                return properties;
            }
        }
    }
}