using TradingCoins.Shared.Base;

namespace TradingCoins.Shared.Keys
{
    public class GeneralHistoryKey : BaseKey<GeneralHistoryKey>
    {
        public DateTime RefDT { get; set; } = DateTime.MinValue;

        public GeneralHistoryKey()
        {
        }

        public GeneralHistoryKey(DateTime refDT)
        {
            RefDT = refDT;
        }

        public override bool Equals(GeneralHistoryKey? other)
        {
            return other != null && other.RefDT == RefDT;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + RefDT.GetHashCode();
                return hash;
            }
        }

        public override bool IsValid()
        {
            return RefDT != DateTime.MinValue;
        }
    }
}