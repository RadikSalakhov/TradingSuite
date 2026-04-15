namespace TradingCoins.Shared.Data
{
    public struct TopTokenMode
    {
        private string _value = string.Empty;

        public string Value
        {
            get => _value ?? string.Empty;
            set => _value = value ?? string.Empty;
        }

        public TopTokenMode(string value)
        {
            Value = value;
        }

        public override string ToString() => Value;

        public static bool operator ==(TopTokenMode valueA, TopTokenMode valueB) => valueA.Value == valueB.Value;

        public static bool operator !=(TopTokenMode valueA, TopTokenMode valueB) => valueA.Value != valueB.Value;

        public static implicit operator string(TopTokenMode value) => value.Value;

        public static explicit operator TopTokenMode(string value) => new(value);

        public static TopTokenMode _EMPTY { get => new(string.Empty); }

        public static TopTokenMode TRENDING { get => new("TRENDING"); }

        public static TopTokenMode TOP { get => new("TOP"); }

        public static TopTokenMode NEW { get => new("NEW"); }

        public override bool Equals(object? obj)
        {
            if (obj is not TopTokenMode)
                return false;

            return ((TopTokenMode)obj).Value == Value;
        }

        public override int GetHashCode()
        {
            return Value?.GetHashCode() ?? 0;
        }
    }
}