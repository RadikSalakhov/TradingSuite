using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System.Linq;
using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Persistence.Base;
using TradingCoins.Persistence.Contexts;
using TradingCoins.Persistence.DBModels;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Persistence.RepositoryServices
{
    public class SolTransactionRepositoryService : BaseRepositoryService<SolTransactionKey, SolTransactionEntity, SolTransactionDB>, ISolTransactionRepositoryService
    {
        public SolTransactionRepositoryService(DataContext dataContext)
            : base(dataContext, dataContext.SolTransaction)
        {
        }

        protected override IQueryable<SolTransactionDB> ApplyFilterByKey(IQueryable<SolTransactionDB> query, SolTransactionKey key)
        {
            return query.Where(v => v.Signature == key.Signature);
        }

        public async Task<SolTransactionEntity?> CreateOrUpdateWithData(SolTransactionEntity entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            if (entity.Key == null || !entity.Key.IsValid())
                throw new ArgumentException("Key is not valid", nameof(entity));

            var query = DbSet.Include(v => v.SolTransactionData).AsTracking();
            query = ApplyFilterByKey(query, entity.Key);

            var solTransactionRecord = await query.FirstOrDefaultAsync();
            if (solTransactionRecord == null)
            {
                solTransactionRecord = new SolTransactionDB();
                solTransactionRecord.FromKey(entity.Key);
                solTransactionRecord.FromEntity(entity);
                DbSet.Add(solTransactionRecord);
            }
            else
            {
                solTransactionRecord.FromEntity(entity, setActualUpdateDT: true);
            }

            if (entity.SolTransactionData != null)
            {
                var solTransactionDataRecord = solTransactionRecord.SolTransactionData;
                if (solTransactionDataRecord == null)
                {
                    solTransactionDataRecord = new SolTransactionDataDB();
                    solTransactionDataRecord.FromKey(entity.SolTransactionData.Key);
                    solTransactionDataRecord.FromEntity(entity.SolTransactionData);
                    Context.SolTransactionData.Add(solTransactionDataRecord);
                }
                else
                {
                    solTransactionDataRecord.FromEntity(entity.SolTransactionData, setActualUpdateDT: true);
                }
            }

            await Context.SaveChangesAsync();

            return await GetByKey(solTransactionRecord.ToKey());
        }

        public async Task<int> GetTransactionsAmountWithStatus(SolTransactionStatus solTransactionStatus)
        {
            return await DbSet.AsQueryable()
                .Where(v => v.SolTransactionStatus == solTransactionStatus)
                .CountAsync();
        }

        public async Task<IEnumerable<SolTransactionEntity>> GetActiveTransactions()
        {
            var query = GetDefaultQuery();

            var records = await query
                .Where(v => v.SolTransactionStatus == SolTransactionStatus.Created || v.SolTransactionStatus == SolTransactionStatus.Processing)
                .ToListAsync();

            return records?.Select(v => v.ToEntity()) ?? [];
        }

        public async Task<IEnumerable<SolTransactionEntity>> GetTransactionsWithStatus(SolTransactionStatus solTransactionStatus, bool includeData)
        {
            var query = GetDefaultQuery();

            if (includeData)
                query = query.Include(v => v.SolTransactionData);

            var records = await query
                .Where(v => v.SolTransactionStatus == solTransactionStatus)
                .ToListAsync();

            return records?.Select(v => v.ToEntity()) ?? [];
        }

        public async Task<SolTransactionEntity?> GetOldestSolTransactionWithStatus(SolTransactionStatus solTransactionStatus, bool includeData)
        {
            var query = GetDefaultQuery();

            if (includeData)
                query = query.Include(v => v.SolTransactionData);

            var record = await query
                .Where(v => v.SolTransactionStatus == solTransactionStatus)
                .OrderBy(v => v.UpdateDT)
                .FirstOrDefaultAsync();

            return record != null ? record.ToEntity() : null;
        }

        public async Task CleanUpTransactions()
        {
            var dtThreshold = DateTime.UtcNow.AddDays(-1);

            var signaturesToCleanUp = await GetDefaultQuery()
                    .Where(v => v.SolTransactionStatus != SolTransactionStatus.Created && v.SolTransactionStatus != SolTransactionStatus.Processing)
                    .Where(v => v.UpdateDT < dtThreshold)
                    .Select(v => v.Signature)
                    .ToListAsync();

            var signaturePairs = await Context.SolToken
                .Where(v => !string.IsNullOrEmpty(v.LastSolTransactionSignature) || !string.IsNullOrEmpty(v.SuccessfulTransactionSignature))
                .Select(v => new
                {
                    v.LastSolTransactionSignature,
                    v.SuccessfulTransactionSignature
                })
                .ToListAsync();

            var signaturesInUse = new HashSet<string>();
            foreach (var pair in signaturePairs)
            {
                if (!string.IsNullOrWhiteSpace(pair.LastSolTransactionSignature) && !signaturesInUse.Contains(pair.LastSolTransactionSignature))
                    signaturesInUse.Add(pair.LastSolTransactionSignature);

                if (!string.IsNullOrWhiteSpace(pair.SuccessfulTransactionSignature) && !signaturesInUse.Contains(pair.SuccessfulTransactionSignature))
                    signaturesInUse.Add(pair.SuccessfulTransactionSignature);
            }

            foreach (var signature in signaturesToCleanUp)
            {
                if (signaturesInUse.Contains(signature))
                    continue;

                var query = GetDefaultQuery(asTracking: true)
                    .Include(v => v.SolTransactionData)
                    .AsQueryable();

                query = ApplyFilterByKey(query, new SolTransactionKey(signature));

                var solTransaction = query.FirstOrDefault();
                if (solTransaction != null)
                {
                    if (solTransaction.SolTransactionData != null)
                        Context.SolTransactionData.Remove(solTransaction.SolTransactionData);

                    DbSet.Remove(solTransaction);

                    await Context.SaveChangesAsync();
                }
            }
        }
    }
}