using TradingCoins.Shared.Entities;

namespace TradingCoins.Application.Abstraction.SolnetServices
{
    public interface ISolnetTransactionsService
    {
        DashTokenEntity? LastDashToken { get; set; }

        event Action<decimal> ProfitMade;

        Task<bool> ProcessTransactions_Created();

        Task<bool> ProcessTransactions_Processing();

        Task CleanUpTransactions();
    }
}