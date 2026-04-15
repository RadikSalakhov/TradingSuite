using TradingCoins.Shared.Base;
using TradingCoins.Shared.Keys;
using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Shared.Entities
{
    public class SolTokenPriceRangeEntity : BaseEntity<SolTokenPriceRangeKey, SolTokenPriceRangeEntity>
    {
        public string Address
        {
            get => Key.Address;
            set => Key.Address = value;
        }

        public decimal CurrentPrice { get; set; }

        public decimal PriceRange_15M_Min { get; set; }

        public decimal PriceRange_15M_Max { get; set; }

        public decimal PriceRange_1H_Min { get; set; }

        public decimal PriceRange_1H_Max { get; set; }

        public decimal PriceRange_4H_Min { get; set; }

        public decimal PriceRange_4H_Max { get; set; }

        public decimal PriceRange_1D_Min { get; set; }

        public decimal PriceRange_1D_Max { get; set; }

        public decimal PriceRange_7D_Min { get; set; }

        public decimal PriceRange_7D_Max { get; set; }

        public decimal PriceRangeCoeff_15M => getPriceRangeCoeff(PriceRange_15M_Min, PriceRange_15M_Max);

        public decimal PriceRangeCoeff_1H => getPriceRangeCoeff(PriceRange_1H_Min, PriceRange_1H_Max);

        public decimal PriceRangeCoeff_4H => getPriceRangeCoeff(PriceRange_4H_Min, PriceRange_4H_Max);

        public decimal PriceRangeCoeff_1D => getPriceRangeCoeff(PriceRange_1D_Min, PriceRange_1D_Max);

        public decimal PriceRangeCoeff_7D => getPriceRangeCoeff(PriceRange_7D_Min, PriceRange_7D_Max);

        public decimal PriceRangeCoeff_Median => getMedianPriceRange();

        public SolTokenPriceRangeEntity()
        {
        }

        public SolTokenPriceRangeEntity(SolTokenPriceRangeKey key)
            : base(key)
        {
        }

        public bool TryUpdateCurrentPrice(decimal currentPrice)
        {
            if (currentPrice <= 0M)
                return false;

            if (CurrentPrice == currentPrice)
                return false;

            const decimal CONVERGENCE_15M = 15;
            const decimal CONVERGENCE_1H = 1 * 60;
            const decimal CONVERGENCE_4H = 4 * 60;
            const decimal CONVERGENCE_1d = 24 * 60;
            const decimal CONVERGENCE_7d = 7 * 24 * 60;

            CurrentPrice = currentPrice;

            PriceRange_15M_Min = processMinPrice(PriceRange_15M_Min, CONVERGENCE_15M);
            PriceRange_15M_Max = processMaxPrice(PriceRange_15M_Max, CONVERGENCE_15M);

            PriceRange_1H_Min = processMinPrice(PriceRange_1H_Min, CONVERGENCE_1H);
            PriceRange_1H_Max = processMaxPrice(PriceRange_1H_Max, CONVERGENCE_1H);

            PriceRange_4H_Min = processMinPrice(PriceRange_4H_Min, CONVERGENCE_4H);
            PriceRange_4H_Max = processMaxPrice(PriceRange_4H_Max, CONVERGENCE_4H);

            PriceRange_1D_Min = processMinPrice(PriceRange_1D_Min, CONVERGENCE_1d);
            PriceRange_1D_Max = processMaxPrice(PriceRange_1D_Max, CONVERGENCE_1d);

            PriceRange_7D_Min = processMinPrice(PriceRange_7D_Min, CONVERGENCE_7d);
            PriceRange_7D_Max = processMaxPrice(PriceRange_7D_Max, CONVERGENCE_7d);

            return true;
        }

        private decimal getPriceRangeCoeff(decimal min, decimal max)
        {
            if (min >= max)
                return 0.5M;

            return MathUtilities.FitClamp(CurrentPrice, min, max, 0M, 1M);
        }

        private decimal getMedianPriceRange()
        {
            const decimal PART_15M = 8M;
            const decimal PART_1H = 4M;
            const decimal PART_4H = 2M;
            const decimal PART_1D = 1M;

            const decimal PART_TOTAL = PART_15M + PART_1H + PART_4H + PART_1D;

            const decimal MULT_15M = PART_15M / PART_TOTAL;
            const decimal MULT_1H = PART_1H / PART_TOTAL;
            const decimal MULT_4H = PART_4H / PART_TOTAL;
            const decimal MULT_1D = PART_1D / PART_TOTAL;

            return
                PriceRangeCoeff_15M * MULT_15M +
                PriceRangeCoeff_1H * MULT_1H +
                PriceRangeCoeff_4H * MULT_4H +
                PriceRangeCoeff_1D * MULT_1D;
        }

        private decimal processMinPrice(decimal minPrice, decimal convergenceMinutes)
        {
            if (minPrice > 0 && CurrentPrice > minPrice)
            {
                var elapsedMinutes = (decimal)(DateTime.UtcNow - UpdateDT).TotalMinutes;
                minPrice = MathUtilities.FitClamp(elapsedMinutes, 0, convergenceMinutes, minPrice, CurrentPrice);
            }
            else
                minPrice = CurrentPrice;

            return minPrice;
        }

        private decimal processMaxPrice(decimal maxPrice, decimal convergenceMinutes)
        {
            if (maxPrice > 0 && CurrentPrice < maxPrice)
            {
                var elapsedMinutes = (decimal)(DateTime.UtcNow - UpdateDT).TotalMinutes;
                maxPrice = MathUtilities.FitClamp(elapsedMinutes, 0, convergenceMinutes, maxPrice, CurrentPrice);
            }
            else
                maxPrice = CurrentPrice;

            return maxPrice;
        }

        public static SolTokenPriceRangeEntity Create(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Can't be null and empty", nameof(address));

            var solTokenPriceRange = new SolTokenPriceRangeEntity
            {
                Address = address
            };

            return solTokenPriceRange;
        }
    }
}