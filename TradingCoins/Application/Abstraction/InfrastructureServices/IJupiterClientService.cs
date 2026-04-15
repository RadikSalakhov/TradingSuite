using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;

namespace TradingCoins.Application.Abstraction.InfrastructureServices
{
    public interface IJupiterClientService
    {
        string LastSwapTransactionStatus { get; set; }

        Task<IEnumerable<SolTokenInfoEntity>> GetTokensInfo(IEnumerable<string> addresses);

        Task<IEnumerable<SolTokenInfoEntity>> GetTopTokensInfos(string category, string interval);

        Task<SwapTokensResult> SwapTokens(
            string fromAddress, string toAddress, decimal quantityDecimal,
            decimal? minOutQuantityDecimal = null, decimal? maxOutQuantityDecimal = null,
            SwapMode swapMode = SwapMode.Default, bool quoteOnly = false, object? useQuote = null);

        Task<bool> TryResendSolTransaction(SolTransactionEntity solTransaction);
    }
}