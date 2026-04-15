namespace TradingCoins.Shared.Data
{
    public struct LimitMode
    {
        private string _value = string.Empty;

        public string Value
        {
            get => _value ?? string.Empty;
            set => _value = value ?? string.Empty;
        }

        public LimitMode(string value)
        {
            Value = value;
        }

        public override string ToString() => Value;

        public static bool operator ==(LimitMode valueA, LimitMode valueB) => valueA.Value == valueB.Value;

        public static bool operator !=(LimitMode valueA, LimitMode valueB) => valueA.Value != valueB.Value;

        public static implicit operator string(LimitMode value) => value.Value;

        public static explicit operator LimitMode(string value) => new(value);

        public static LimitMode _EMPTY { get => new(string.Empty); }

        public static LimitMode PC_M5 { get => new("PC-M5"); }

        public static LimitMode PC_H1 { get => new("PC-H1"); }

        public static LimitMode PC_H6 { get => new("PC-H6"); }

        public static LimitMode PC_H24 { get => new("PC-H24"); }

        public static LimitMode TX_M5 { get => new("TX-M5"); }

        public static LimitMode TX_H24 { get => new("TX-H24"); }

        public static LimitMode ORGANIC_SCORE { get => new("ORGANIC-SCORE"); }

        public static LimitMode PRICE_RANGE { get => new("PRICE-RANGE"); }

        public static LimitMode HAS_BURN_LP { get => new("HAS-BURN-LP"); }
        public static LimitMode SECURITY_ISSUES { get => new("SECURITY-ISSUES"); }

        public static LimitMode VALUE { get => new("VALUE"); }

        public static LimitMode TOTAL_PNL { get => new("TOTAL-PNL"); }

        public override bool Equals(object? obj)
        {
            if (obj is not LimitMode)
                return false;

            return ((LimitMode)obj).Value == Value;
        }

        public override int GetHashCode()
        {
            return Value?.GetHashCode() ?? 0;
        }
    }
}