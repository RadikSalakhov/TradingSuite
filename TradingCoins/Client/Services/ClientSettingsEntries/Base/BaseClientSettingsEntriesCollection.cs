namespace TradingCoins.Client.Services.ClientSettingsEntries.Base
{
    public abstract class BaseClientSettingsEntriesCollection<TValue>
        where TValue : new()
    {
        public event Func<TValue, Task>? Updated;

        private readonly HashSet<TValue> _values = new HashSet<TValue>();

        protected BaseClientSettingsEntriesCollection()
        {
        }

        protected async Task RaiseUpdated(TValue value)
        {
            if (Updated != null)
                await Updated.Invoke(value);
        }

        public bool IsSet(TValue value)
        {
            lock (_values)
            {
                return _values.Contains(value);
            }
        }

        public IEnumerable<TValue> GetSetValues()
        {
            return _values.ToArray();
        }

        public virtual async Task Add(TValue value)
        {
            lock (_values)
            {
                if (!_values.Contains(value))
                    _values.Add(value);
            }

            await RaiseUpdated(value);
        }

        public virtual async Task Remove(TValue value)
        {
            lock (_values)
            {
                if (_values.Contains(value))
                    _values.Remove(value);
            }

            await RaiseUpdated(value);
        }

        public virtual async Task Clear()
        {
            lock (_values)
            {
                _values.Clear();
            }

            await RaiseUpdated(default);
        }

        public virtual async Task Toggle(TValue value)
        {
            if (IsSet(value))
                await Remove(value);
            else
                await Add(value);
        }
    }
}