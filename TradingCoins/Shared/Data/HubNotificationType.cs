namespace TradingCoins.Shared.Data
{
    public struct HubNotificationType
    {
        private string _value = string.Empty;

        public string Value
        {
            get => _value ?? string.Empty;
            set => _value = value ?? string.Empty;
        }

        public HubNotificationType(string value)
        {
            Value = value;
        }

        public override string ToString() => Value;

        public static bool operator ==(HubNotificationType valueA, HubNotificationType valueB) => valueA.Value == valueB.Value;

        public static bool operator !=(HubNotificationType valueA, HubNotificationType valueB) => valueA.Value != valueB.Value;

        public static implicit operator string(HubNotificationType value) => value.Value;

        public static explicit operator HubNotificationType(string value) => new(value);

        public static HubNotificationType _EMPTY { get => new(string.Empty); }

        public static HubNotificationType SERVER_SETTINGS { get => new("SERVER_SETTINGS"); }

        public static HubNotificationType SERVER_STATUS { get => new("SERVER_STATUS"); }

        public static HubNotificationType SOL_TOKENS_COLLECTION { get => new("SOL_TOKENS_COLLECTION"); }

        public static HubNotificationType SOL_TOKEN_INFO_FAVORITES { get => new("SOL_TOKEN_INFO_FAVORITES"); }

        public override bool Equals(object? obj)
        {
            if (obj is not HubNotificationType)
                return false;

            return ((HubNotificationType)obj).Value == Value;
        }

        public override int GetHashCode()
        {
            return Value?.GetHashCode() ?? 0;
        }
    }
}