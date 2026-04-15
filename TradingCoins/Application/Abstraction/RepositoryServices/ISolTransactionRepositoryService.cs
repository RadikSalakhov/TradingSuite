using TradingCoins.Application.Abstraction.RepositoryServices.Base;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Application.Abstraction.RepositoryServices
{
    public interface ISolTransactionRepositoryService : IBaseRepositoryService<SolTransactionKey, SolTransactionEntity>
    {
        Task<SolTransactionEntity?> CreateOrUpdateWithData(SolTransactionEntity entity);

        Task<int> GetTransactionsAmountWithStatus(SolTransactionStatus solTransactionStatus);

        Task<IEnumerable<SolTransactionEntity>> GetActiveTransactions();

        Task<IEnumerable<SolTransactionEntity>> GetTransactionsWithStatus(SolTransactionStatus solTransactionStatus, bool includeData);

        Task<SolTransactionEntity?> GetOldestSolTransactionWithStatus(SolTransactionStatus solTransactionStatus, bool includeData);

        Task CleanUpTransactions();
    }
}