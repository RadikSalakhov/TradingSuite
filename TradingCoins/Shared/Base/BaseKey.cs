using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Shared.Base
{
    public abstract class BaseKey<T> : IEquatable<T>
        where T : BaseKey<T>, new()
    {
        public abstract bool Equals(T? other);

        public abstract bool IsValid();

        public T GetCopy()
        {
            var t = new T();

            ReflectionUtilities.CopyProperties<T>((T)this, t, onlyScalar: true);

            return t;
        }
    }
}