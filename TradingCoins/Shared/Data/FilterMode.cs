namespace TradingCoins.Shared.Data
{
    public struct FilterMode
    {
        private string _value = string.Empty;

        public string Value
        {
            get => _value ?? string.Empty;
            set => _value = value ?? string.Empty;
        }

        public FilterMode(string value)
        {
            Value = value;
        }

        public override string ToString() => Value;

        public static bool operator ==(FilterMode valueA, FilterMode valueB) => valueA.Value == valueB.Value;

        public static bool operator !=(FilterMode valueA, FilterMode valueB) => valueA.Value != valueB.Value;

        public static implicit operator string(FilterMode value) => value.Value;

        public static explicit operator FilterMode(string value) => new(value);

        public static FilterMode _EMPTY { get => new(string.Empty); }

        public static FilterMode DASHBOARD { get => new("DASHBOARD"); }

        public static FilterMode TRADING_BOT_ENABLED { get => new("TRADING-BOT-ENABLED"); }

        public static FilterMode LAST_TRANSACTION_SELL { get => new("LAST-TRANSACTION-SELL"); }

        public static FilterMode LAST_TRANSACTION_BUY { get => new("LAST-TRANSACTION-BUY"); }

        public static FilterMode FAVORITES { get => new("FAVORITES"); }

        public static FilterMode LIQUIDITY_COMPLIANT { get => new("LIQUIDITY-COMPLIANT"); }

        public static FilterMode TRENDING { get => new("TRENDING"); }

        public static FilterMode BOOKMARKED { get => new("BOOKMARKED"); }

        public static FilterMode HAS_TRANSACTIONS { get => new("HAS-TRANSACTIONS"); }

        public static FilterMode FROZEN { get => new("FROZEN"); }

        public static FilterMode PRICE_CHANGE_MINUS { get => new("PRICE-CHANGE-MINUS"); }

        public static FilterMode PRICE_CHANGE_PLUS { get => new("PRICE-CHANGE-PLUS"); }

        public static FilterMode PRICE_CHANGE_NOT_ZERO { get => new("PRICE-CHANGE-NOT-ZERO"); }

        public static FilterMode SUSPENDED { get => new("SUSPENDED"); }

        public static FilterMode PARKED { get => new("PARKED"); }

        public static FilterMode OBSOLETE { get => new("OBSOLETE"); }

        public static FilterMode EXPIRED { get => new("EXPIRED"); }

        public override bool Equals(object? obj)
        {
            if (obj is not FilterMode)
                return false;

            return ((FilterMode)obj).Value == Value;
        }

        public override int GetHashCode()
        {
            return Value?.GetHashCode() ?? 0;
        }
    }
}