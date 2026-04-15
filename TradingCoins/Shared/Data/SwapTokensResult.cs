using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Services.CacheEntries;

namespace TradingCoins.Shared.Data
{
    public class SwapTokensResult
    {
        private readonly SolTokenCacheEntry? _solTokenCacheEntry;

        public string FromAddress { get; set; } = string.Empty;

        public string ToAddress { get; set; } = string.Empty;

        public SolTransactionEntity? Transaction { get; set; }

        public string Message { get; set; } = string.Empty;

        public ulong? InAmountRaw { get; set; }

        public ulong? OutAmountRaw { get; set; }

        public decimal? InAmountDecimal { get; set; }

        public decimal? OutAmountDecimal { get; set; }

        public object? JupiterQuoteResposneDTO { get; set; }

        public bool IsSuccessful => Transaction != null && !string.IsNullOrWhiteSpace(Transaction.Signature);

        public SwapTokensResult(string fromAddress, string toAddress, SolTokenCacheEntry solTokenCacheEntry)
        {
            FromAddress = fromAddress;
            ToAddress = toAddress;

            _solTokenCacheEntry = solTokenCacheEntry;
        }

        public decimal? GetSellPrice()
        {
            if (!InAmountDecimal.HasValue || !OutAmountDecimal.HasValue)
                return null;

            if (InAmountDecimal.Value <= 0M)
                return null;

            return OutAmountDecimal.Value / InAmountDecimal.Value;
        }

        public decimal? GetBuyPrice()
        {
            if (!InAmountDecimal.HasValue || !OutAmountDecimal.HasValue)
                return null;

            if (OutAmountDecimal.Value <= 0M)
                return null;

            return InAmountDecimal.Value / OutAmountDecimal.Value;
        }

        public void SetSwapTokensMessage(string message)
        {
            var fromAddress = !string.IsNullOrWhiteSpace(FromAddress) ? FromAddress : "<MISSING>";
            var toAddress = !string.IsNullOrWhiteSpace(ToAddress) ? ToAddress : "<MISSING>";

            var fromSymbol = fromAddress == GeneralConstants.SOL_TOKEN_ADDRESS
                ? "SOL"
                : _solTokenCacheEntry?.GetByKey(fromAddress)?.SolTokenInfo.Symbol;

            if (string.IsNullOrWhiteSpace(fromSymbol))
                fromSymbol = fromAddress;

            var toSymbol = toAddress == GeneralConstants.SOL_TOKEN_ADDRESS
                ? "SOL"
                : _solTokenCacheEntry?.GetByKey(toAddress)?.SolTokenInfo.Symbol;

            if (string.IsNullOrWhiteSpace(toSymbol))
                toSymbol = toAddress;

            Message = $"SWAP '{fromSymbol}'->'{toSymbol}': {message}";
        }
    }
}