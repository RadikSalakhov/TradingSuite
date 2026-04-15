namespace TradingCoins.Shared.Utilitis
{
    public static class CommonUtilities
    {
        public static bool AreEqual(object? a, object? b)
        {
            if (a == null && b == null)
                return true;

            if (a == null || b == null)
                return false;

            return a.Equals(b);
        }

        public static void MergeDicts<K, T>(Dictionary<K, T> sourceDict, Dictionary<K, T> targetDict, Action<T, T> updateAction)
            where K : notnull
        {
            //Add/Update
            foreach (var sourceKVP in sourceDict)
            {
                var key = sourceKVP.Key;
                var source = sourceKVP.Value;

                if (!targetDict.TryGetValue(key, out T? target))
                {
                    target = source;
                    targetDict.Add(key, target);
                }

                if (updateAction != null)
                    updateAction(source, target);
            }

            //Remove
            foreach (var key in targetDict.Keys.ToArray())
            {
                if (!sourceDict.ContainsKey(key))
                    targetDict.Remove(key);
            }
        }

        public static DateTime TrimUtcNowDT(long roundTicks)
        {
            return TrimDT(DateTime.UtcNow, roundTicks);
        }

        public static DateTime TrimDT(DateTime dt, long roundTicks)
        {
            return new DateTime(dt.Ticks - dt.Ticks % roundTicks, dt.Kind);
        }

        public static string GetDecimalsDisplayFormat(int decimals)
        {
            return decimals > 0
                ? $"0.{string.Concat(Enumerable.Repeat("0", decimals))}"
                : "0";
        }

        public static int GetAdaptiveDecimalsAmount(decimal value)
        {
            value = Math.Abs(value);
            if (value >= 1000m) return 0;
            else if (value >= 100m) return 1;
            else if (value >= 10m) return 2;
            else if (value >= 1m) return 3;
            else if (value >= 0.1m) return 4;
            else if (value >= 0.01m) return 5;
            else if (value >= 0.001m) return 6;
            else
                return 7;
        }

        public static string GetDefaultDisplayFormat(int decimals, bool includeSign)
        {
            var format = GetDecimalsDisplayFormat(decimals);

            return includeSign
                ? $"+{format};-{format}"
                : format;
        }

        public static string GetPercentageDisplayFormat(int decimals, bool includeSign)
        {
            var format = GetDecimalsDisplayFormat(decimals);

            return includeSign
                ? $"+{format}%;-{format}%"
                : $"{format}%";
        }

        public static string GetCurrencyDisplayFormat(int decimals, bool includeSign)
        {
            var format = GetDecimalsDisplayFormat(decimals);

            return includeSign
                ? $"+{format} $;-{format} $"
                : $"{format} $";
        }

        public static string ToDefaultString(decimal value, int decimals = -1, bool includeSign = false, bool compressValue = false, bool replaceZero = false, string append = "")
        {
            if (replaceZero && value == 0M)
                return "---";

            if (compressValue)
            {
                if (value > 1000000000000)
                    return (value / 1000000000000).ToString(includeSign ? "+0.0T;-0.0T;" : "0.0T");

                if (value > 1000000000)
                    return (value / 1000000000).ToString(includeSign ? "+0.0B;-0.0B;" : "0.0B");

                if (value > 1000000)
                    return (value / 1000000).ToString(includeSign ? "+0.0M;-0.0M;" : "0.0M");

                if (value > 1000)
                    return (value / 1000).ToString(includeSign ? "+0.0K;-0.0K;" : "0.0K");
            }

            if (decimals < 0)
                decimals = GetAdaptiveDecimalsAmount(value);

            var format = GetDefaultDisplayFormat(decimals, includeSign);
            return value.ToString(format) + append;
        }

        //public static string ToBigNumberString(decimal value, bool replaceZero = false)
        //{
        //    if (replaceZero && value == 0M)
        //        return "---";

        //    if (value > 1000000)
        //        return (value / 1000000).ToString("0.0M");

        //    if (value > 1000)
        //        return (value / 1000).ToString("0.0K");

        //    return value.ToString("0.0");
        //}

        public static string ToPercentageString(decimal value, int decimals = -1, decimal? maxValue = null, bool includeSign = false, bool replaceZero = false)
        {
            if (replaceZero && value == 0M)
                return "---";

            if (maxValue.HasValue && value > maxValue)
                value = maxValue.Value;

            if (decimals < 0)
                decimals = GetAdaptiveDecimalsAmount(value);

            var format = GetPercentageDisplayFormat(decimals, includeSign);

            return MathUtilities.FloorByDecimals(value, decimals + 2).ToString(format);
        }

        public static string ToCurrencyString(decimal value, int decimals = -1, bool includeSign = false, bool replaceZero = false)
        {
            if (replaceZero && value == 0M)
                return "---";

            if (decimals < 0)
                decimals = GetAdaptiveDecimalsAmount(value);

            var format = GetCurrencyDisplayFormat(decimals, includeSign);

            return MathUtilities.FloorByDecimals(value, decimals).ToString(format);
        }

        public static string ToAllDecimalsString(decimal value)
        {
            return value.ToString("0.###########");//decimal(38,11)
        }

        public static DateTime TruncateUpToSeconds(DateTime dateTime)
        {
            return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second, dateTime.Kind);
        }

        public static DateTime TruncateUpToMinutes(DateTime dateTime)
        {
            return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, 0, dateTime.Kind);
        }

        public static DateTime TruncateUpToHours(DateTime dateTime)
        {
            return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, 0, 0, dateTime.Kind);
        }

        public static DateTime TruncateUpToDays(DateTime dateTime)
        {
            return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 0, 0, 0, dateTime.Kind);
        }

        public static string SwitchString(short value, string plus, string minus, string zero)
        {
            if (value > 0) return plus;
            if (value < 0) return minus;
            return zero;
        }

        public static IEnumerable<T[]> GetCombinations<T>(IEnumerable<T> source)
        {
            if (null == source)
                throw new ArgumentNullException(nameof(source));

            T[] data = source.ToArray();

            return Enumerable
              .Range(0, 1 << (data.Length))
              .Select(
                index => data.Where((v, i) => (index & (1 << i)) != 0).ToArray()
                );
        }

        public static List<List<T>> GetAllPermutations<T>(IEnumerable<T> items)
        {
            var result = new List<List<T>>();

            // Generate permutations for all lengths
            for (int length = 1; length <= items.Count(); length++)
            {
                GeneratePermutations(items, new List<T>(), new bool[items.Count()], length, result);
            }

            return result;
        }

        public static void GeneratePermutations<T>(IEnumerable<T> items, List<T> current, bool[] used, int targetLength, List<List<T>> result)
        {
            if (current.Count == targetLength)
            {
                result.Add(new List<T>(current));
                return;
            }

            for (int i = 0; i < items.Count(); i++)
            {
                if (!used[i])
                {
                    used[i] = true;
                    current.Add(items.ElementAt(i));

                    GeneratePermutations(items, current, used, targetLength, result);

                    // backtrack
                    current.RemoveAt(current.Count - 1);
                    used[i] = false;
                }
            }
        }
    }
}