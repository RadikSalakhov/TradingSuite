using TradingCoins.Shared.Entities;

namespace TradingCoins.Application.Abstraction.TransactionsAggregationServices
{
    public interface ITransactionsAggregationService
    {
        Task<IEnumerable<TransactionsAggregateEntity>> GetSumTransactionsAggregates(
            int days, Func<SolTokenEntity, bool>? filter = null, int mode = 0);

        Task<IEnumerable<TransactionsAggregateEntity>> GetAllTransactionsAggregates(
            int days, Func<SolTokenEntity, bool>? filter = null, int? take = null, bool skipSpecialTokens = false, bool? osFilter = null);

        Task<IEnumerable<TransactionsAggregateEntity>> GetTopLeastChangedTransactionsAggregates(
            int days, bool takeTop = true, int? takeAmount = null, bool? osFilter = null);

        Task<IEnumerable<Tuple<int, decimal>>> GetAverageDiffChangesByTransactions(int days);

        Task<IEnumerable<TransactionsAggregateEntity>> GetTransactionsAggregatesByAddress(string address, int days);

        Task Process();
    }
}