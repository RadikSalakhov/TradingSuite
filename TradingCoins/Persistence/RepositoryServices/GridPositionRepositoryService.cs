using Microsoft.EntityFrameworkCore;
using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Persistence.Base;
using TradingCoins.Persistence.Contexts;
using TradingCoins.Persistence.DBModels;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Persistence.RepositoryServices
{
    public class GridPositionRepositoryService : BaseRepositoryService<GridPositionKey, GridPositionEntity, GridPositionDB>, IGridPositionRepositoryService
    {
        public GridPositionRepositoryService(DataContext dataContext)
            : base(dataContext, dataContext.GridPosition)
        {
        }

        protected override IQueryable<GridPositionDB> ApplyFilterByKey(IQueryable<GridPositionDB> query, GridPositionKey key)
        {
            return query.Where(v => v.Address == key.Address && v.RefDT == key.RefDT);
        }

        public async Task<IEnumerable<GridPositionEntity>> GetPositionsByStatus(string address, GridPositionStatus status)
        {
            var query = GetDefaultQuery();

            var records = await query
                .Where(v => v.Address == address && v.Status == status)
                .ToListAsync();

            return records?.Select(v => v.ToEntity()) ?? [];
        }

        public async Task<IEnumerable<GridPositionEntity>> GetActivePositions(string address)
        {
            var query = GetDefaultQuery();

            var records = await query
                .Where(v => v.Address == address)
                .Where(v => v.Status == GridPositionStatus.BuyCreated || v.Status == GridPositionStatus.BuySucceeded || v.Status == GridPositionStatus.SellCreated)
                .ToListAsync();

            return records?.Select(v => v.ToEntity()) ?? [];
        }
    }
}