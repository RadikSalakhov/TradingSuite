using System.Linq.Expressions;
using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Shared.Base
{
    public abstract class BaseEntity<TKey, TEntity>
        where TKey : BaseKey<TKey>, new()
        where TEntity : BaseEntity<TKey, TEntity>
    {
        public TKey Key { get; }

        public DateTime CreateDT { get; set; }

        public DateTime UpdateDT { get; set; }

        public decimal CreateAgeSeconds => (decimal)(DateTime.UtcNow - CreateDT).TotalSeconds;

        public decimal UpdateAgeSeconds => (decimal)(DateTime.UtcNow - UpdateDT).TotalSeconds;

        protected BaseEntity()
            : this(new TKey())
        {
        }

        protected BaseEntity(TKey key)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            Key = key;

            var utcNow = DateTime.UtcNow;
            CreateDT = utcNow;
            UpdateDT = utcNow;
        }

        public virtual bool IsValid()
        {
            return Key.IsValid();
        }

        public void RefreshUpdateDT()
        {
            UpdateDT = DateTime.UtcNow;
        }

        public bool CopyPropertiesFrom(TEntity entity, params string[] properties)
        {
            if (!Key.Equals(entity.Key))
                return false;

            return ReflectionUtilities.CopyProperties<TEntity>(entity, (TEntity)this, onlyProperties: properties);
        }

        public bool CopyScalarPropertiesFrom(TEntity entity, bool skipBaseProperties = false)
        {
            if (!Key.Equals(entity.Key))
                return false;

            var skipProperties = skipBaseProperties ? [nameof(CreateDT), nameof(UpdateDT)] : (IEnumerable<string>?)null;

            return ReflectionUtilities.CopyProperties<TEntity>(entity, (TEntity)this, onlyScalar: true, skipProperties: skipProperties);
        }

        public TEntity GetCopy()
        {
            var key = Key.GetCopy();

            var entity = CreateNewInstance(key);

            entity.CopyScalarPropertiesFrom((TEntity)this);

            return entity;
        }

        public static TEntity CreateNewInstance(TKey key)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            var entity = Activator.CreateInstance(typeof(TEntity), new[] { key }) as TEntity;
            if (entity == null)
                throw new InvalidOperationException($"Can't create an instance of type '{typeof(TEntity)}'");

            return entity;
        }
    }
}