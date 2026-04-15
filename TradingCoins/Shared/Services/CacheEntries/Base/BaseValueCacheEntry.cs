namespace TradingCoins.Shared.Services.CacheEntries.Base
{
    public abstract class BaseValueCacheEntry<TValue> : BaseCacheEntry<TValue>
        where TValue : class, new()
    {
        //private readonly object _lockObj = new object();

        private TValue _value = new();

        public TValue Get()
        {
            return _value;
        }

        public async Task UpdateAsync(TValue value)
        {
            //lock (_lockObj)
            {
                _value = value ?? new();
            }

            await RaiseUpdated(new TValue[] { _value });
        }

        //public async Task UpdatePropertiesAsync(Action<TValue> updatePropertiesAction)
        //{
        //    if (updatePropertiesAction == null)
        //        return;

        //    lock (_lockObj)
        //    {
        //        updatePropertiesAction(_value);
        //    }

        //    await RaiseUpdated(new TValue[] { _value });
        //}
    }
}