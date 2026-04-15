using TradingCoins.Shared.Base;

namespace TradingCoins.Shared.Keys
{
    public class GridPositionKey : BaseKey<GridPositionKey>
    {
        public string Address { get; set; } = string.Empty;

        public DateTime RefDT { get; set; }

        public GridPositionKey()
        {
        }

        public GridPositionKey(string address, DateTime refDT)
        {
            Address = address;
            RefDT = refDT;
        }

        public override bool Equals(GridPositionKey? other)
        {
            return other != null &&
                other.Address == Address &&
                other.RefDT == RefDT;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + Address?.GetHashCode() ?? 0;
                hash = hash * 23 + RefDT.GetHashCode();
                return hash;
            }
        }

        public override bool IsValid()
        {
            return
                !string.IsNullOrWhiteSpace(Address) &&
                RefDT != DateTime.MinValue;
        }
    }
}