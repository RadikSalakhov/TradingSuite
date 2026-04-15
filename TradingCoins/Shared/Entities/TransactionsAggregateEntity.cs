namespace TradingCoins.Shared.Entities
{
    public class TransactionsAggregateEntity
    {
        public string TokenAddress { get; set; } = string.Empty;

        public string TokenDescription { get; set; } = string.Empty;

        public DateTime UpdateDT { get; set; }

        public decimal TotalSol { get; set; }

        public static decimal CalculateAverageDiffAbs(IEnumerable<TransactionsAggregateEntity> source)
        {
            if (source == null || !source.Any())
                return 0M;

            return CalculateTotalDiffAbs(source) / source.Count();
        }

        public static decimal CalculateTotalDiffAbs(IEnumerable<TransactionsAggregateEntity> source)
        {
            if (source == null || !source.Any())
                return 0M;

            var result = 0M;

            for (var i = 1; i < source.Count(); i++)
            {
                var prev = source.ElementAt(i - 1);
                var cur = source.ElementAt(i);

                result += Math.Abs(cur.TotalSol - prev.TotalSol);
            }

            return result;
        }

        public static decimal CalculateTotalDiff(IEnumerable<TransactionsAggregateEntity> source)
        {
            if (source == null || !source.Any())
                return 0M;

            var result = 0M;

            for (var i = 1; i < source.Count(); i++)
            {
                var prev = source.ElementAt(i - 1);
                var cur = source.ElementAt(i);

                result += cur.TotalSol - prev.TotalSol;
            }

            return result;
        }
    }
}