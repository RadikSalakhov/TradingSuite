using TradingCoins.Application.Abstraction.RepositoryServices.Base;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Application.Abstraction.RepositoryServices
{
    public interface IGeneralHistoryRepositoryService : IBaseRepositoryService<GeneralHistoryKey, GeneralHistoryEntity>
    {
        Task<Dictionary<DateTime, GeneralHistoryEntity>> GetDict(DateTime from, decimal sustain, long roundTicks);
    }
}