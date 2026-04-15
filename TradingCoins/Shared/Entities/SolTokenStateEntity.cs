namespace TradingCoins.Shared.Entities
{
    public class SolTokenStateEntity
    {
        public DateTime LastCacheUpdateDT { get; set; } = DateTime.MinValue;

        public decimal SpentSol { get; set; }

        public decimal EarnedSol { get; set; }

        public long OwnTX_1H { get; set; }

        public long OwnTX_8H { get; set; }

        public decimal GetCommitedPnlSol() => SpentSol + EarnedSol;

        public bool HasSpentEarnedSol() => SpentSol != 0M || EarnedSol != 0M;

        public void CopyFrom(SolTokenStateEntity source)
        {
            LastCacheUpdateDT = source.LastCacheUpdateDT;
            SpentSol = source.SpentSol;
            EarnedSol = source.EarnedSol;
            OwnTX_1H = source.OwnTX_1H;
            OwnTX_8H = source.OwnTX_8H;
        }

        public static SolTokenStateEntity Create()
        {
            return new SolTokenStateEntity();
        }
    }
}