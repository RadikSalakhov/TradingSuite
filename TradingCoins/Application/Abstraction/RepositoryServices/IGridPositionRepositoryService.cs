using TradingCoins.Application.Abstraction.RepositoryServices.Base;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Application.Abstraction.RepositoryServices
{
    public interface IGridPositionRepositoryService : IBaseRepositoryService<GridPositionKey, GridPositionEntity>
    {
        Task<IEnumerable<GridPositionEntity>> GetPositionsByStatus(string address, GridPositionStatus status);

        Task<IEnumerable<GridPositionEntity>> GetActivePositions(string address);
    }
}