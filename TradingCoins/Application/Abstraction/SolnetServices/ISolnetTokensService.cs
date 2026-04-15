using TradingCoins.Shared.Data;

namespace TradingCoins.Application.Abstraction.SolnetServices
{
    public interface ISolnetTokensService
    {
        SolnetStatus Status { get; }

        Task RefreshSolBalanceAsync();

        Task RefreshLastValidBlockHeightAsync();

        Task RefreshLastSlotAsync();

        Task RefreshTransactionsAmount();

        Task ProcessTokens();
    }
}