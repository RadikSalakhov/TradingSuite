namespace TradingCoins.Shared.Data
{
    public class HistoryResponsesCollection
    {
        public List<HistoryResponseEntry> TotalPNLMinus { get; set; } = new List<HistoryResponseEntry>();

        public List<HistoryResponseEntry> TotalPNLPlus { get; set; } = new List<HistoryResponseEntry>();

        public List<HistoryResponseEntry> SolPrice { get; set; } = new List<HistoryResponseEntry>();

        public List<HistoryResponseEntry> TotalPNL { get; set; } = new List<HistoryResponseEntry>();

        public List<HistoryResponseEntry> RallyCoeff { get; set; } = new List<HistoryResponseEntry>();

        public void Normalize()
        {
            HistoryResponseEntry.Normialize(TotalPNLMinus);
            HistoryResponseEntry.Normialize(TotalPNLPlus);
            HistoryResponseEntry.Normialize(SolPrice);
            HistoryResponseEntry.Normialize(TotalPNL);
            HistoryResponseEntry.Normialize(RallyCoeff);
        }

        public void PopulateResult(List<HistoryResponseEntry> result, HistoryRequestItemEntry requestItem)
        {
            if (result == null)
                throw new ArgumentNullException(nameof(result));

            if (requestItem == null)
                throw new ArgumentNullException(nameof(requestItem));

            if (requestItem.TotalPNLMinus && TotalPNLMinus.Any())
                result.AddRange(TotalPNLMinus);

            if (requestItem.TotalPNLPlus && TotalPNLPlus.Any())
                result.AddRange(TotalPNLPlus);

            if (requestItem.SolPrice && SolPrice.Any())
                result.AddRange(SolPrice);

            if (requestItem.TotalPNL && TotalPNL.Any())
                result.AddRange(TotalPNL);

            if (requestItem.RallyCoeff && RallyCoeff.Any())
                result.AddRange(RallyCoeff);
        }
    }
}