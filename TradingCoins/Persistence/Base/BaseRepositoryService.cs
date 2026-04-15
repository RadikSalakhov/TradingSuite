using Microsoft.EntityFrameworkCore;
using TradingCoins.Application.Abstraction.RepositoryServices.Base;
using TradingCoins.Persistence.Contexts;
using TradingCoins.Shared.Base;

namespace TradingCoins.Persistence.Base
{
    public abstract class BaseRepositoryService<TKey, TEntity, TDB> : IBaseRepositoryService<TKey, TEntity>
        where TKey : BaseKey<TKey>, new()
        where TEntity : BaseEntity<TKey, TEntity>
        where TDB : BaseDB<TKey, TEntity, TDB>, new()
    {
        protected DataContext Context { get; }

        protected DbSet<TDB> DbSet { get; }

        public BaseRepositoryService(DataContext context, DbSet<TDB> dbSet)
        {
            Context = context ?? throw new ArgumentNullException(nameof(context));
            DbSet = dbSet ?? throw new ArgumentNullException(nameof(dbSet));
        }

        protected abstract IQueryable<TDB> ApplyFilterByKey(IQueryable<TDB> query, TKey key);

        protected virtual IQueryable<TDB> GetDefaultQuery(bool asTracking = false)
        {
            return asTracking
                ? DbSet.AsTracking()
                : DbSet.AsQueryable();
        }

        public async Task<bool> HasAny()
        {
            return await GetDefaultQuery().AnyAsync();
        }

        public async Task<IEnumerable<TEntity>> GetAll()
        {
            var query = GetDefaultQuery();
            var records = await query.ToListAsync();

            return records.Select(v => v.ToEntity()).ToList();
        }

        public async Task<Dictionary<TKey, TEntity>> GetAllAsDict()
        {
            var result = new Dictionary<TKey, TEntity>();

            var list = await GetAll();
            foreach (var element in list)
                result.Add(element.Key, element);

            return result;
        }

        public async Task<TEntity?> GetByKey(TKey key)
        {
            if (key == null || !key.IsValid())
                throw new ArgumentException("Key is not valid", nameof(key));

            var query = GetDefaultQuery();
            query = ApplyFilterByKey(query, key);

            var record = await query.FirstOrDefaultAsync();

            return record?.ToEntity();
        }

        public async Task<TEntity?> GetFirst()
        {
            var query = GetDefaultQuery();

            var record = await query
                .OrderBy(v => v.CreateDT)
                .FirstOrDefaultAsync();

            return record?.ToEntity();
        }

        public async Task<TEntity?> GetLast()
        {
            var query = GetDefaultQuery();

            var record = await query
                .OrderByDescending(v => v.CreateDT)
                .FirstOrDefaultAsync();

            return record?.ToEntity();
        }

        public async Task<IEnumerable<TEntity>> CreateOrUpdate(IEnumerable<TEntity> entities)
        {
            var resultEntities = new List<TEntity>();

            foreach (var entity in entities)
            {
                var resultEntity = await CreateOrUpdate(entity);
                if (resultEntity != null)
                    resultEntities.Add(resultEntity);
            }

            return resultEntities;
        }

        public async Task<TEntity?> CreateOrUpdate(TEntity entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            if (entity.Key == null || !entity.Key.IsValid())
                throw new ArgumentException("Key is not valid", nameof(entity));

            var query = DbSet.AsTracking();
            query = ApplyFilterByKey(query, entity.Key);

            var record = await query.FirstOrDefaultAsync();
            if (record == null)
            {
                record = new TDB();

                record.CreateDT = DateTime.UtcNow;
                record.UpdateDT = DateTime.UtcNow;

                record.FromKey(entity.Key);
                record.FromEntity(entity);

                DbSet.Add(record);
            }
            else
            {
                record.FromEntity(entity, setActualUpdateDT: true);
            }

            await Context.SaveChangesAsync();

            return await GetByKey(record.ToKey());
        }

        public async Task<bool> DeleteByKey(TKey key)
        {
            if (key == null || !key.IsValid())
                throw new ArgumentException("Key is not valid", nameof(key));

            var query = DbSet.AsTracking();
            query = ApplyFilterByKey(query, key);

            var record = await query.FirstOrDefaultAsync();
            if (record == null)
                return false;

            DbSet.Remove(record);

            var result = await Context.SaveChangesAsync();

            return result > 0;
        }

        public async Task<TEntity?> UpdateProperties(TKey key, Action<TEntity> func, bool createMissing)
        {
            return await UpdatePropertiesIfChanged(key,
                v =>
                {
                    func(v);
                    return true;
                },
                createMissing: createMissing);
        }

        public async Task<TEntity?> UpdatePropertiesIfChanged(TKey key, Func<TEntity, bool> func, bool createMissing)
        {
            if (key == null || !key.IsValid())
                throw new ArgumentException("Key is not valid", nameof(key));

            if (func == null)
                throw new ArgumentNullException(nameof(func));

            var query = GetDefaultQuery(asTracking: true);
            query = ApplyFilterByKey(query, key);

            var record = await query.FirstOrDefaultAsync();
            if (record == null)
            {
                if (!createMissing)
                    return null;

                record = new TDB();

                record.CreateDT = DateTime.UtcNow;
                record.UpdateDT = DateTime.UtcNow;

                record.FromKey(key);

                DbSet.Add(record);

                await Context.SaveChangesAsync();
            }

            var entity = record.ToEntity();

            if (!func(entity))
                return null;

            if (entity.Key == null || !entity.Key.IsValid())
                return null;

            if (!entity.Key.Equals(key))
                return null;

            record.FromEntity(entity, setActualUpdateDT: true);

            await Context.SaveChangesAsync();

            return await GetByKey(key);
        }
    }
}