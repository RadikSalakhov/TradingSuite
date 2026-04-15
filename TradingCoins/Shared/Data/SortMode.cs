namespace TradingCoins.Shared.Data
{
    public struct SortMode
    {
        private string _value = string.Empty;

        public string Value
        {
            get => _value ?? string.Empty;
            set => _value = value ?? string.Empty;
        }

        public SortMode(string value)
        {
            Value = value;
        }

        public override string ToString() => Value;

        public static bool operator ==(SortMode valueA, SortMode valueB) => valueA.Value == valueB.Value;

        public static bool operator !=(SortMode valueA, SortMode valueB) => valueA.Value != valueB.Value;

        public static implicit operator string(SortMode value) => value.Value;

        public static explicit operator SortMode(string value) => new(value);

        public static SortMode _EMPTY { get => new(string.Empty); }

        public static SortMode SELL_INDICATOR { get => new("SELL-INDICATOR"); }

        public static SortMode SELL_LOCAL_INDICATOR { get => new("SELL-LOCAL-INDICATOR"); }

        public static SortMode BUY_INDICATOR { get => new("BUY-INDICATOR"); }

        public static SortMode BUY_LOCAL_INDICATOR { get => new("BUY-LOCAL-INDICATOR"); }

        public static SortMode LOCAL_PNL_PERCENT { get => new("LOCAL-PNL-PERCENT"); }

        public static SortMode LOCAL_PNL_MEDIAN { get => new("LOCAL-PNL-MEDIAN"); }

        public static SortMode PNL_PERCENT { get => new("PNL-PERCENT"); }

        public static SortMode PNL_VALUE { get => new("PNL-VALUE"); }

        public static SortMode TOTAL_PNL { get => new("TOTAL-PNL"); }

        public static SortMode COMMITED_PNL { get => new("COMMITED-PNL"); }

        public static SortMode VALUE_SOL { get => new("VALUE-SOL"); }

        public static SortMode FDV { get => new("FDV"); }

        public static SortMode VOLUME_OVER_FDV { get => new("VOLUME-OVER-FDV"); }

        public static SortMode LIQUIDITY { get => new("LIQUIDITY"); }

        public static SortMode ORGANIC_SCORE { get => new("ORGANIC-SCORE"); }

        public static SortMode BURN_LP { get => new("BURN-LP"); }

        public static SortMode HOLDERS_AMOUNT { get => new("HOLDERS-AMOUNT"); }

        public static SortMode TOP_HOLDERS { get => new("TOP_HOLDERS"); }

        public static SortMode GRADUATION_DAYS { get => new("GRADUATION_DAYS"); }

        public static SortMode ALPHABET { get => new("ALPHABET"); }

        public static SortMode ZERO_PNL { get => new("ZERO-PNL"); }

        public static SortMode CHANGE_COEFF { get => new("CHANGE-COEFF"); }

        public static SortMode COMPENSATION_COEFF { get => new("COMPENSATION-COEFF"); }

        public static SortMode PRICE_AGE { get => new("PRICE-AGE"); }

        public static SortMode LAST_TRANSACTION_DT { get => new("LAST-TRANSACTION-DT"); }

        public static SortMode CREATE_DT { get => new("CREATE-DT"); }

        public static SortMode PRICE_CHANGE_M5 { get => new("PRICE-CHANGE-M5"); }
        public static SortMode PRICE_CHANGE_H1 { get => new("PRICE-CHANGE-H1"); }
        public static SortMode PRICE_CHANGE_H6 { get => new("PRICE-CHANGE-H6"); }
        public static SortMode PRICE_CHANGE_H24 { get => new("PRICE-CHANGE-H24"); }

        public static SortMode TXNS_M5 { get => new("TXNS-M5"); }
        public static SortMode TXNS_H1 { get => new("TXNS-H1"); }
        public static SortMode TXNS_H6 { get => new("TXNS-H6"); }
        public static SortMode TXNS_H24 { get => new("TXNS-H24"); }

        public static SortMode VOLUME_M5 { get => new("VOLUME-M5"); }
        public static SortMode VOLUME_H1 { get => new("VOLUME-H1"); }
        public static SortMode VOLUME_H6 { get => new("VOLUME-H6"); }
        public static SortMode VOLUME_H24 { get => new("VOLUME-H24"); }

        public static SortMode OWN_TX_1H { get => new("OWN-TX-1H"); }
        public static SortMode OWN_TX_8H { get => new("OWN-TX-8H"); }

        public static SortMode PRICE_RANGE_MEDIAN { get => new("PRICE-RANGE-MEDIAN"); }

        public static SortMode REDUCE_INDICATOR { get => new("REDUCE-INDICATOR"); }
        public static SortMode TREND_INDICATOR { get => new("TREND-INDICATOR"); }

        public static SortMode TREND2_INDICATOR { get => new("TREND2-INDICATOR"); }
        public static SortMode LIQUIDITY_INDICATOR { get => new("LIQUIDITY-INDICATOR"); }

        public override bool Equals(object? obj)
        {
            if (obj is not SortMode)
                return false;

            return ((SortMode)obj).Value == Value;
        }

        public override int GetHashCode()
        {
            return Value?.GetHashCode() ?? 0;
        }

        public bool IsPriceChange()
        {
            return this == PRICE_CHANGE_M5
                || this == PRICE_CHANGE_H1
                || this == PRICE_CHANGE_H6
                || this == PRICE_CHANGE_H24;
        }

        public bool IsIndicator()
        {
            return this == REDUCE_INDICATOR
                || this == TREND_INDICATOR
                || this == LIQUIDITY_INDICATOR;
        }

        public string GetDescription()
        {
            if (this == SELL_INDICATOR) return "SELL";
            if (this == SELL_LOCAL_INDICATOR) return "SELL LOCAL";
            if (this == BUY_INDICATOR) return "BUY";
            if (this == BUY_LOCAL_INDICATOR) return "BUY LOCAL";
            if (this == PNL_PERCENT) return "PNL %";
            if (this == LOCAL_PNL_PERCENT) return "LOCAL PNL %";
            if (this == LOCAL_PNL_MEDIAN) return "LOCAL PNL % MEDIAN";
            if (this == PNL_VALUE) return "PNL VALUE";
            if (this == TOTAL_PNL) return "TOTAL PNL";
            if (this == COMMITED_PNL) return "COMMITED PNL";
            if (this == VALUE_SOL) return "VALUE";
            if (this == FDV) return "FDV";
            if (this == VOLUME_OVER_FDV) return "VOL / FDV";
            if (this == LIQUIDITY) return "LIQUIDITY";
            if (this == ORGANIC_SCORE) return "ORGANIC SCORE";
            if (this == BURN_LP) return "BURN LP";
            if (this == HOLDERS_AMOUNT) return "HOLDERS AMOUNT";
            if (this == TOP_HOLDERS) return "TOP HOLDERS";
            if (this == GRADUATION_DAYS) return "GRADUATION DAYS";
            if (this == ALPHABET) return "ALPHABET";
            if (this == ZERO_PNL) return "ZERO PNL";
            if (this == CHANGE_COEFF) return "CHANGE";
            if (this == COMPENSATION_COEFF) return "COMPENSATION";
            if (this == PRICE_AGE) return "PRICE AGE";
            if (this == LAST_TRANSACTION_DT) return "LAST TRANSACTION";
            if (this == CREATE_DT) return "CREATE";

            if (this == PRICE_CHANGE_M5) return "PRICE CHANGE M5";
            if (this == PRICE_CHANGE_H1) return "PRICE CHANGE H1";
            if (this == PRICE_CHANGE_H6) return "PRICE CHANGE H6";
            if (this == PRICE_CHANGE_H24) return "PRICE CHANGE H24";

            if (this == TXNS_M5) return "TX 5M";
            if (this == TXNS_H1) return "TX 1H";
            if (this == TXNS_H6) return "TX 6H";
            if (this == TXNS_H24) return "TX 24H";

            if (this == VOLUME_M5) return "VOL M5";
            if (this == VOLUME_H1) return "VOL H1";
            if (this == VOLUME_H6) return "VOL H6";
            if (this == VOLUME_H24) return "VOL H24";

            if (this == OWN_TX_1H) return "OWN TX H1";
            if (this == OWN_TX_8H) return "OWN TX H8";

            if (this == PRICE_RANGE_MEDIAN) return "PRICE RANGE MEDIAN";

            if (this == REDUCE_INDICATOR) return "REDUCE INDICATOR";
            if (this == TREND_INDICATOR) return "TREND INDICATOR";
            if (this == LIQUIDITY_INDICATOR) return "LIQUIDITY INDICATOR";

            return ToString();
        }
    }
}