namespace TradingCoins.Shared.Data
{
    public class HistoryRequestEntry
    {
        public int Days { get; set; }

        public int Step { get; set; }

        public decimal Sustain { get; set; }

        public HistoryRequestItemEntry Main { get; set; } = new HistoryRequestItemEntry();

        public HistoryRequestItemEntry Diff { get; set; } = new HistoryRequestItemEntry();

        public HistoryRequestItemEntry Cumulative { get; set; } = new HistoryRequestItemEntry();

        public bool IndicatorA { get; set; }

        public bool IndicatorB { get; set; }
    }
}