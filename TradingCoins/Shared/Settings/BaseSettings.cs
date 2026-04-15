using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Shared.Settings
{
    public abstract class BaseSettings<T>
        where T : BaseSettings<T>, new()
    {
        public virtual T GetCopy()
        {
            var inst = new T();

            ReflectionUtilities.CopyProperties<T>((T)this, inst);

            return inst;
        }

        protected decimal IncrementWithDynamicStepCoeff(decimal value, bool incrementUp, decimal? minValue = null, decimal? maxValue = null)
        {
            return 0.01M * IncrementWithDynamicStep(100M * value, incrementUp, minValue, maxValue);
        }

        protected decimal IncrementWithDynamicStep(decimal value, bool incrementUp, decimal? minValue = null, decimal? maxValue = null)
        {
            int step;
            if (incrementUp)
            {
                if (value < 10)
                    step = 1;
                else if (value < 100)
                    step = 10;
                else if (value < 1000)
                    step = 100;
                else if (value < 10000)
                    step = 1000;
                else
                    step = 10000;
            }
            else
            {
                if (value > 10000)
                    step = 10000;
                else if (value > 1000)
                    step = 1000;
                else if (value > 100)
                    step = 100;
                else if (value > 10)
                    step = 10;
                else
                    step = 1;
            }

            if (minValue.HasValue)
                return Math.Max(value + (incrementUp ? step : -step), minValue.Value);

            if (maxValue.HasValue)
                return Math.Min(value + (incrementUp ? step : -step), maxValue.Value);

            return Math.Max(value + (incrementUp ? step : -step), 1);
        }
    }
}