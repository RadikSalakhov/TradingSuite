using Microsoft.EntityFrameworkCore;
using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Persistence.Base;
using TradingCoins.Persistence.Contexts;
using TradingCoins.Persistence.DBModels;
using TradingCoins.Shared;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Persistence.RepositoryServices
{
    public class SolTransactionHistoryRepositoryService : BaseRepositoryService<SolTransactionHistoryKey, SolTransactionHistoryEntity, SolTransactionHistoryDB>, ISolTransactionHistoryRepositoryService
    {
        public SolTransactionHistoryRepositoryService(DataContext dataContext)
            : base(dataContext, dataContext.SolTransactionHistory)
        {
        }

        protected override IQueryable<SolTransactionHistoryDB> ApplyFilterByKey(IQueryable<SolTransactionHistoryDB> query, SolTransactionHistoryKey key)
        {
            return query.Where(v => v.Signature == key.Signature);
        }

        public async Task<int> GetAmountWithStatus(SolTransactionHistoryStatus status)
        {
            var query = GetDefaultQuery();

            return await query
                .Where(v => v.Status == status)
                .CountAsync();
        }

        public async Task<IEnumerable<SolTransactionHistoryEntity>> GetWithStatus(SolTransactionHistoryStatus status)
        {
            var query = GetDefaultQuery();

            var records = await query
                .Where(v => v.Status == status)
                .ToListAsync();

            return records?.Select(v => v.ToEntity()) ?? [];
        }

        public async Task<SolTransactionHistoryEntity?> GetWithMinSlot()
        {
            var query = GetDefaultQuery();

            var record = await query
                .Where(v => v.Slot != 0)
                .OrderBy(v => v.Slot)
                .FirstOrDefaultAsync();

            return record?.ToEntity();
        }

        public async Task<IEnumerable<SolTransactionHistoryEntity>> GetSuccessedSwap(DateTime? fromUpdateDT)
        {
            var query = GetDefaultQuery();

            query = query.Where(v => v.Status == SolTransactionHistoryStatus.SuccessedSwap);

            if (fromUpdateDT.HasValue && fromUpdateDT.Value != DateTime.MinValue)
                query = query.Where(v => v.UpdateDT >= fromUpdateDT.Value);

            var records = await query.ToListAsync();

            return records?.Select(v => v.ToEntity()) ?? [];
        }

        public async Task<Dictionary<string, Tuple<long, long>>> GetTransactionsSolDiffRaw()
        {
            var inputAddressDict = await DbSet
                .Where(v => v.Status == SolTransactionHistoryStatus.SuccessedSwap)
                .GroupBy(v => v.InputAddress)
                .Select(v => new { InputAddress = v.Key, SolDiffRaw = v.Sum(w => w.SolDiffRaw) })
                .ToDictionaryAsync(v => v.InputAddress, v => v.SolDiffRaw);

            var outputAddressDict = await DbSet
                .Where(v => v.Status == SolTransactionHistoryStatus.SuccessedSwap)
                .GroupBy(v => v.OutputAddress)
                .Select(v => new { OutputAddress = v.Key, SolDiffRaw = v.Sum(w => w.SolDiffRaw) })
                .ToDictionaryAsync(v => v.OutputAddress, v => v.SolDiffRaw);

            var keys = inputAddressDict.Keys.Union(outputAddressDict.Keys);

            var resultDict = new Dictionary<string, Tuple<long, long>>();

            foreach (var key in keys)
            {
                var inputSolDiffRaw = inputAddressDict.ContainsKey(key) ? inputAddressDict[key] : 0;
                var outputSolDiffRaw = outputAddressDict.ContainsKey(key) ? outputAddressDict[key] : 0;

                resultDict.Add(key, new Tuple<long, long>(inputSolDiffRaw, outputSolDiffRaw));
            }

            return resultDict;
        }

        public async Task<Dictionary<string, long>> GetTransacationsAmount(int forLastHours)
        {
            var minDT = DateTime.UtcNow.AddHours(-forLastHours);

            var sellDict = await DbSet
                .Where(v => v.Status == SolTransactionHistoryStatus.SuccessedSwap)
                .Where(v => v.InputAddress != GeneralConstants.SOL_TOKEN_ADDRESS)
                .Where(v => v.CreateDT > minDT)
                .GroupBy(v => v.InputAddress)
                .Select(v => new { Address = v.Key, Amount = v.Count() })
                .ToDictionaryAsync(v => v.Address, v => v.Amount);

            var buyDict = await DbSet
                .Where(v => v.Status == SolTransactionHistoryStatus.SuccessedSwap)
                .Where(v => v.OutputAddress != GeneralConstants.SOL_TOKEN_ADDRESS)
                .Where(v => v.CreateDT > minDT)
                .GroupBy(v => v.OutputAddress)
                .Select(v => new { Address = v.Key, Amount = v.Count() })
                .ToDictionaryAsync(v => v.Address, v => v.Amount);

            var resultDict = new Dictionary<string, long>();

            foreach (var kvp in sellDict)
                resultDict.Add(kvp.Key, kvp.Value);

            foreach (var kvp in buyDict)
            {
                if (resultDict.ContainsKey(kvp.Key))
                    resultDict[kvp.Key] += kvp.Value;
                else
                    resultDict.Add(kvp.Key, kvp.Value);
            }

            return resultDict;
        }
    }
}