using Microsoft.EntityFrameworkCore;
using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Persistence.Base;
using TradingCoins.Persistence.Contexts;
using TradingCoins.Persistence.DBModels;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Persistence.RepositoryServices
{
    public class SolTokenRepositoryService : BaseRepositoryService<SolTokenKey, SolTokenEntity, SolTokenDB>, ISolTokenRepositoryService
    {
        public SolTokenRepositoryService(DataContext dataContext)
            : base(dataContext, dataContext.SolToken)
        {
        }

        protected override IQueryable<SolTokenDB> ApplyFilterByKey(IQueryable<SolTokenDB> query, SolTokenKey key)
        {
            return query.Where(v => v.Address == key.Address);
        }

        protected override IQueryable<SolTokenDB> GetDefaultQuery(bool asTracking)
        {
            var result = DbSet
                .Include(v => v.SolTokenSettings)
                .Include(v => v.SolTokenPriceRange)
                .Include(v => v.LastSolTransaction);

            return asTracking
                ? result.AsTracking()
                : result;
        }

        //public async Task<bool> DeleteWithAllDependencies(string address)
        //{
        //    if (string.IsNullOrWhiteSpace(address))
        //        return false;

        //    var solToken = await Context.SolToken.Where(v => v.Address == address).FirstOrDefaultAsync();
        //    if (solToken == null)
        //        return false;

        //    Context.Remove(solToken);

        //    var solTokenSettings = await Context.SolTokenSetting.Where(v => v.Address == address).FirstOrDefaultAsync();
        //    if (solTokenSettings != null)
        //        Context.Remove(solTokenSettings);

        //    var solTransactions = await Context.SolTransaction.Where(v => v.InputAddress == address || v.OutputAddress == address).ToListAsync();
        //    if (solTransactions.Any())
        //        solTransactions.ForEach(v => Context.Remove(v));

        //    var signatures = solTransactions.Select(v => v.Signature).ToArray();
        //    if (signatures.Any())
        //    {
        //        var solTransactionData = await Context.SolTransactionData.Where(v => signatures.Contains(v.Signature)).ToListAsync();
        //        if (solTransactionData.Any())
        //            solTransactionData.ForEach(v => Context.Remove(v));
        //    }

        //    await Context.SaveChangesAsync();

        //    return true;
        //}
    }
}