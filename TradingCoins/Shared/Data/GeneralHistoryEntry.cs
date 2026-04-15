namespace TradingCoins.Shared.Data
{
    public class GeneralHistoryEntry
    {
        public decimal SolPrice { get; set; }

        public decimal RallyCoeff { get; set; }

        public decimal TotalPNLMinus { get; set; }

        public decimal TotalPNLPlus { get; set; }

        public decimal TotalPNL => TotalPNLMinus + TotalPNLPlus;

        public void SetAverage(IEnumerable<GeneralHistoryEntry> entries)
        {
            if (entries != null && entries.Any())
            {
                SolPrice = entries.Average(v => v.SolPrice);
                TotalPNLMinus = entries.Average(v => v.TotalPNLMinus);
                TotalPNLPlus = entries.Average(v => v.TotalPNLPlus);
                RallyCoeff = entries.Average(v => v.RallyCoeff);
            }
            else
            {
                SolPrice = 0M;
                TotalPNLMinus = 0M;
                TotalPNLPlus = 0M;
                RallyCoeff = 0M;
            }
        }

        public void SetDiff(GeneralHistoryEntry? prevMain, GeneralHistoryEntry? curMain)
        {
            if (prevMain != null && curMain != null)
            {
                SolPrice = curMain.SolPrice - prevMain.SolPrice;
                TotalPNLMinus = curMain.TotalPNLMinus - prevMain.TotalPNLMinus;
                TotalPNLPlus = curMain.TotalPNLPlus - prevMain.TotalPNLPlus;
                RallyCoeff = curMain.RallyCoeff - prevMain.RallyCoeff;
            }
            else
            {
                SolPrice = 0M;
                TotalPNLMinus = 0M;
                TotalPNLPlus = 0M;
                RallyCoeff = 0M;
            }
        }

        public void SetCumulative(GeneralHistoryEntry? prevCumulative, GeneralHistoryEntry? curDiff, decimal sustain)
        {
            if (sustain <= 0M)
                sustain = 1M;

            if (prevCumulative != null)
            {
                SolPrice = sustain * prevCumulative.SolPrice;
                TotalPNLMinus = sustain * prevCumulative.TotalPNLMinus;
                TotalPNLPlus = sustain * prevCumulative.TotalPNLPlus;
                RallyCoeff = sustain * prevCumulative.RallyCoeff;
            }
            else
            {
                SolPrice = 0M;
                TotalPNLMinus = 0M;
                TotalPNLPlus = 0M;
                RallyCoeff = 0M;
            }

            if (curDiff != null)
            {
                SolPrice += curDiff.SolPrice;
                TotalPNLMinus += curDiff.TotalPNLMinus;
                TotalPNLPlus += curDiff.TotalPNLPlus;
                RallyCoeff += curDiff.RallyCoeff;
            }
        }
    }
}