using TradingCoins.Shared.Settings;

namespace TradingCoins.Shared.Data
{
    public class RangesValues
    {
        public decimal M5 { get; set; }

        public decimal H1 { get; set; }

        public decimal H6 { get; set; }

        public decimal H24 { get; set; }

        public bool ValidateLimitM5(decimal limit)
        {
            return M5 >= limit;
        }

        public bool ValidateLimitM5(LimitSettings limitSettings)
        {
            return ValidateLimitM5(limitSettings.TxnsM5);
        }

        public bool ValidateLimitH24(decimal limit)
        {
            return H24 >= limit;
        }

        public bool ValidateLimitH24(LimitSettings limitSettings)
        {
            return ValidateLimitH24(limitSettings.TxnsH24);
        }

        public void CopyFrom(RangesValues source)
        {
            if (source == null)
                return;

            M5 = source.M5;
            H1 = source.H1;
            H6 = source.H6;
            H24 = source.H24;
        }

        public static RangesValues CreateDefault()
        {
            return new RangesValues();
        }
    }
}