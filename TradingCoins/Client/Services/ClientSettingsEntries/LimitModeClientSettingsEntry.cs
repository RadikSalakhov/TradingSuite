using TradingCoins.Client.Services.ClientSettingsEntries.Base;
using TradingCoins.Shared.Data;

namespace TradingCoins.Client.Services.ClientSettingsEntries
{
    public class LimitModeClientSettingsEntry : BaseClientSettingsEntriesCollection<LimitMode>
    {
        private readonly HashSet<LimitMode> _excludeModes = new HashSet<LimitMode>();

        //public LimitModeClientSettingsEntry()
        //{
        //    Add(LimitMode.VALUE).Wait();
        //}

        public bool IsExcludeModeSet(LimitMode value)
        {
            lock (_excludeModes)
            {
                return _excludeModes.Contains(value);
            }
        }

        public async Task SetExcludeMode(LimitMode value, bool set)
        {
            lock (_excludeModes)
            {
                if (set && !_excludeModes.Contains(value))
                    _excludeModes.Add(value);

                if (!set && _excludeModes.Contains(value))
                    _excludeModes.Remove(value);
            }

            await RaiseUpdated(value);
        }

        public override async Task Clear()
        {
            lock (_excludeModes)
            {
                _excludeModes.Clear();
            }

            await base.Clear();
        }

        public override async Task Toggle(LimitMode value)
        {
            bool? set = null;

            if (IsSet(value))
            {
                lock (_excludeModes)
                {
                    if (_excludeModes.Contains(value))
                    {
                        _excludeModes.Remove(value);
                        set = false;
                    }
                    else
                        _excludeModes.Add(value);
                }
            }
            else
                set = true;

            if (set.HasValue)
            {
                if (set.Value)
                    await base.Add(value);
                else
                    await base.Remove(value);
            }
            else
                await RaiseUpdated(value);
        }
    }
}