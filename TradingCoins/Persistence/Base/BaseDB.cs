using System.Diagnostics;
using TradingCoins.Shared.Base;

namespace TradingCoins.Persistence.Base
{
    public abstract class BaseDB<TKey, TEntity, TDB>
        where TKey : BaseKey<TKey>, new()
        where TEntity : BaseEntity<TKey, TEntity>
        where TDB : BaseDB<TKey, TEntity, TDB>//, new()
    {
        public DateTime CreateDT { get; set; }

        public DateTime UpdateDT { get; set; }

        protected abstract void FromKeyInternal(TKey key);

        protected abstract TKey ToKeyInternal();

        protected virtual void FromEntityInternal(TEntity entity)
        {
        }

        protected virtual void ToEntityInternal(TEntity entity, Dictionary<Type, object> processedDict)
        {
            entity.CreateDT = CreateDT;
            entity.UpdateDT = UpdateDT;
        }

        public void FromKey(TKey key)
        {
            if (key == null || !key.IsValid())
                throw new ArgumentException("Key is not valid", nameof(key));

            FromKeyInternal(key);
        }

        public TKey ToKey()
        {
            return ToKeyInternal();
        }

        public void FromEntity(TEntity entity, bool setActualUpdateDT = false)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            if (entity.Key == null || !entity.Key.IsValid())
                throw new ArgumentException("Key is not valid", nameof(entity.Key));

            if (!entity.Key.Equals(ToKey()))
                throw new ArgumentException("Attempt to override Key", nameof(entity.Key));

            FromEntityInternal(entity);

            CreateDT = entity.CreateDT;
            UpdateDT = setActualUpdateDT ? DateTime.UtcNow : entity.UpdateDT;
        }

        public TEntity ToEntity(Dictionary<Type, object>? processedDict = null)
        {
            if (processedDict == null)
                processedDict = new Dictionary<Type, object>();

            if (!processedDict.TryGetValue(typeof(TEntity), out object? processedTypeDict))
            {
                processedTypeDict = new Dictionary<TKey, TEntity>();
                processedDict.Add(typeof(TEntity), processedTypeDict);
            }

            var key = ToKey();
            if (((Dictionary<TKey, TEntity>)processedTypeDict).TryGetValue(key, out TEntity? processedEntity))
                return processedEntity;

            var entity = BaseEntity<TKey, TEntity>.CreateNewInstance(key);

            ((Dictionary<TKey, TEntity>)processedTypeDict).Add(key, entity);

            ToEntityInternal(entity, processedDict);

            return entity;
        }

        //public static TDB CreateFromEntity(TEntity entity)
        //{
        //    var record = new TDB();
        //    record.FromKey(entity.Key);
        //    record.FromEntity(entity);

        //    return record;
        //}
    }
}