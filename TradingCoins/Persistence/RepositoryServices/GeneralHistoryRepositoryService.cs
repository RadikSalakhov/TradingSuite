using Microsoft.EntityFrameworkCore;
using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Persistence.Base;
using TradingCoins.Persistence.Contexts;
using TradingCoins.Persistence.DBModels;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;
using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Persistence.RepositoryServices
{
    public class GeneralHistoryRepositoryService : BaseRepositoryService<GeneralHistoryKey, GeneralHistoryEntity, GeneralHistoryDB>, IGeneralHistoryRepositoryService
    {
        public GeneralHistoryRepositoryService(DataContext dataContext)
            : base(dataContext, dataContext.GeneralHistory)
        {
        }

        protected override IQueryable<GeneralHistoryDB> ApplyFilterByKey(IQueryable<GeneralHistoryDB> query, GeneralHistoryKey key)
        {
            return query.Where(v => v.RefDT == key.RefDT);
        }

        public async Task<Dictionary<DateTime, GeneralHistoryEntity>> GetDict(DateTime from, decimal sustain, long roundTicks)
        {
            var query = GetDefaultQuery();

            var records = await query
                .Where(v => v.RefDT >= from)
                .ToListAsync();

            var entities = records.Select(v => v.ToEntity()).ToList();
            if (!entities.Any())
                return [];

            var sourceDict = new Dictionary<DateTime, List<GeneralHistoryEntity>>();

            foreach (var entity in entities)
            {
                var refDT = CommonUtilities.TrimDT(entity.RefDT, roundTicks);

                if (!sourceDict.TryGetValue(refDT, out List<GeneralHistoryEntity>? list))
                {
                    list = new List<GeneralHistoryEntity>();
                    sourceDict.Add(refDT, list);
                }

                list.Add(entity);
            }

            var targetDict = sourceDict.ToDictionary(
                v => v.Key,
                v => GeneralHistoryEntity.CreateAverage(v.Key, v.Value));

            var lastEntity = entities.OrderByDescending(v => v.RefDT).First();
            if (!targetDict.ContainsKey(lastEntity.RefDT))
                targetDict.Add(lastEntity.RefDT, lastEntity);

            var refDTs = targetDict.Keys
                .OrderBy(v => v)
                .ToArray();

            //Set Diffs
            for (var i = 0; i < refDTs.Length; i++)
            {
                var curEntity = targetDict[refDTs[i]];

                if (i == 0)
                {
                    curEntity.SetDiffs(null);
                }
                else
                {
                    var prevEntity = targetDict[refDTs[i - 1]];
                    curEntity.SetDiffs(prevEntity);
                }
            }

            //Set Cumulatives
            for (var i = 0; i < refDTs.Length; i++)
            {
                var curEntity = targetDict[refDTs[i]];

                if (i == 0)
                {
                    curEntity.SetCumulatives(null, sustain);
                }
                else
                {
                    var prevEntity = targetDict[refDTs[i - 1]];
                    curEntity.SetCumulatives(prevEntity, sustain);
                }
            }

            return targetDict;
        }
    }
}