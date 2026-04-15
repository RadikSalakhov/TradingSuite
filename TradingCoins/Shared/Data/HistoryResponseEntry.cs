using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Shared.Data
{
    public class HistoryResponseEntry
    {
        public string Name { get; set; } = string.Empty;

        public DateTime RefDT { get; set; }

        public decimal Value { get; set; }

        public decimal NormalValue { get; set; }

        public static void Normialize(IEnumerable<HistoryResponseEntry> entries)
        {
            if (entries == null || !entries.Any())
                return;

            var minValue = entries.Min(v => v.Value);
            var maxValue = entries.Max(v => v.Value);

            foreach (var entry in entries)
                entry.NormalValue = MathUtilities.FitClamp(entry.Value, minValue, maxValue, 0M, 1M);
        }
    }
}