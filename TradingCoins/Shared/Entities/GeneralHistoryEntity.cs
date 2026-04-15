using TradingCoins.Shared.Base;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Shared.Entities
{
    public class GeneralHistoryEntity : BaseEntity<GeneralHistoryKey, GeneralHistoryEntity>
    {
        public DateTime RefDT
        {
            get => Key.RefDT;
            set => Key.RefDT = value;
        }

        public GeneralHistoryEntry Main { get; } = new GeneralHistoryEntry();

        public GeneralHistoryEntry Diff { get; } = new GeneralHistoryEntry();

        public GeneralHistoryEntry Cumulative { get; } = new GeneralHistoryEntry();

        public GeneralHistoryEntity()

        {
        }

        public GeneralHistoryEntity(GeneralHistoryKey key)
            : base(key)
        {
        }

        public void SetDiffs(GeneralHistoryEntity? prev)
        {
            if (prev != null)
            {
                Diff.SetDiff(prev.Main, Main);
            }
            else
            {
                Diff.SetDiff(null, null);
            }
        }

        public void SetCumulatives(GeneralHistoryEntity? prev, decimal sustain)
        {
            if (prev != null)
            {
                Cumulative.SetCumulative(prev.Cumulative, Diff, sustain);
            }
            else
            {
                Cumulative.SetCumulative(null, Diff, sustain);
            }
        }

        public static GeneralHistoryEntity Create(DateTime refDT)
        {
            if (refDT == DateTime.MinValue)
                throw new ArgumentException("Can't be DateTime.MinValue", nameof(refDT));

            return new GeneralHistoryEntity
            {
                RefDT = refDT
            };
        }

        public static GeneralHistoryEntity CreateAverage(DateTime refDT, IEnumerable<GeneralHistoryEntity> entities)
        {
            if (refDT == DateTime.MinValue)
                throw new ArgumentException("Can't be DateTime.MinValue", nameof(refDT));

            if (entities == null)
                throw new ArgumentNullException(nameof(entities));

            var result = new GeneralHistoryEntity
            {
                RefDT = refDT
            };

            result.Main.SetAverage(entities.Select(v => v.Main));

            return result;
        }
    }
}