namespace TradingCoins.Shared.Data
{
    public class SolTokenFilterRange
    {
        public decimal? Min { get; set; }

        public decimal? Max { get; set; }

        public bool Included { get; set; }

        public bool Validate(decimal value)
        {
            if (Included)
            {
                if (Min.HasValue && value < Min.Value)
                    return false;

                if (Max.HasValue && value > Max.Value)
                    return false;
            }
            else
            {
                if (Min.HasValue && value <= Min.Value)
                    return false;

                if (Max.HasValue && value >= Max.Value)
                    return false;
            }

            return true;
        }
    }
}