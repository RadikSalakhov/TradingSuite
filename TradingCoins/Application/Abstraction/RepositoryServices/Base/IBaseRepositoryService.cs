using TradingCoins.Shared.Base;

namespace TradingCoins.Application.Abstraction.RepositoryServices.Base
{
    public interface IBaseRepositoryService<TKey, TEntity>
        where TKey : BaseKey<TKey>, new()
        where TEntity : BaseEntity<TKey, TEntity>
    {
        Task<bool> HasAny();

        Task<IEnumerable<TEntity>> GetAll();

        Task<Dictionary<TKey, TEntity>> GetAllAsDict();

        Task<TEntity?> GetByKey(TKey key);

        Task<TEntity?> GetFirst();

        Task<TEntity?> GetLast();

        Task<IEnumerable<TEntity>> CreateOrUpdate(IEnumerable<TEntity> entities);

        Task<TEntity?> CreateOrUpdate(TEntity entity);

        Task<bool> DeleteByKey(TKey key);

        Task<TEntity?> UpdateProperties(TKey key, Action<TEntity> func, bool createMissing = false);

        Task<TEntity?> UpdatePropertiesIfChanged(TKey key, Func<TEntity, bool> func, bool createMissing = false);
    }
}