using TradingCoins.Application.Abstraction.RepositoryServices.Base;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Application.Abstraction.RepositoryServices
{
    public interface ISolTransactionHistoryRepositoryService : IBaseRepositoryService<SolTransactionHistoryKey, SolTransactionHistoryEntity>
    {
        Task<int> GetAmountWithStatus(SolTransactionHistoryStatus status);

        Task<IEnumerable<SolTransactionHistoryEntity>> GetWithStatus(SolTransactionHistoryStatus status);

        Task<SolTransactionHistoryEntity?> GetWithMinSlot();

        Task<IEnumerable<SolTransactionHistoryEntity>> GetSuccessedSwap(DateTime? fromUpdateDT);

        Task<Dictionary<string, Tuple<long, long>>> GetTransactionsSolDiffRaw();

        Task<Dictionary<string, long>> GetTransacationsAmount(int forLastHours);
    }
}