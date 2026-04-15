namespace TradingCoins.Shared.Data
{
    public struct SendTransactionResult
    {
        public string Signature { get; }

        public string ErrorCode { get; }

        public static SendTransactionResult ERROR { get => new(string.Empty, "ERROR"); }

        public static SendTransactionResult ALREADY_PROCESSED { get => new(string.Empty, "ALREADY PROCESSED"); }

        public static SendTransactionResult EMPTY_TRANSACTION { get => new(string.Empty, "EMPTY TRANSACTION"); }

        public static SendTransactionResult EXPIRED { get => new(string.Empty, "EXPIRED"); }

        public SendTransactionResult()
            : this(string.Empty, string.Empty)
        {
        }

        public SendTransactionResult(string signature)
            : this(signature, string.Empty)
        {
        }

        public SendTransactionResult(string signature, string errorCode)
        {
            Signature = signature;
            ErrorCode = errorCode;
        }

        public override bool Equals(object? obj)
        {
            var other = obj as SendTransactionResult?;
            if (!other.HasValue)
                return false;

            return other.Value.Signature == Signature && other.Value.ErrorCode == ErrorCode;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + Signature?.GetHashCode() ?? 0;
                hash = hash * 23 + ErrorCode?.GetHashCode() ?? 0;
                return hash;
            }
        }

        public bool IsSucceeded()
        {
            return !string.IsNullOrWhiteSpace(Signature);
        }

        public bool IsFailed()
        {
            return !string.IsNullOrWhiteSpace(ErrorCode);
        }

        public static bool operator ==(SendTransactionResult valueA, SendTransactionResult valueB) => valueA.Equals(valueB);

        public static bool operator !=(SendTransactionResult valueA, SendTransactionResult valueB) => !valueA.Equals(valueB);
    }
}