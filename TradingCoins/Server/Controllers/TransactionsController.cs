using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TradingCoins.Application.Abstraction.TransactionsAggregationServices;
using TradingCoins.Application.Configuration;
using TradingCoins.Server.Controllers.Base;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Entities;

namespace TradingCoins.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionsController : BaseWebApiController
    {
        private readonly ICacheService _serverCache;

        private readonly ITransactionsAggregationService _transactionsAggregationService;

        public TransactionsController(
            ICacheService serverCache,
            ITransactionsAggregationService transactionsAggregationService,
            IOptions<GeneralOptions> generalOptions)
            : base(generalOptions)
        {
            _serverCache = serverCache;
            _transactionsAggregationService = transactionsAggregationService;
        }

        [HttpGet("get-sum")]
        public async Task<ActionResult<IEnumerable<TransactionsAggregateEntity>>> GetSum(int days, int mode = 0, string? address = null)
        {
            Func<SolTokenEntity, bool>? filter = !string.IsNullOrWhiteSpace(address)
                ? solToken => solToken.Address == address
                : null;

            var result = await _transactionsAggregationService.GetSumTransactionsAggregates(days, filter: filter, mode: mode);

            return Ok(result);
        }

        [HttpGet("get-all")]
        public async Task<ActionResult<IEnumerable<TransactionsAggregateEntity>>> GetAll(int days, int? take = null, int? minTxns = null, int? maxTxns = null, bool? osFilter = null)
        {
            Func<SolTokenEntity, bool> filter = (solToken) =>
            {
                if (minTxns.HasValue && solToken.SolTokenInfo.TxnsTotal.H24 < minTxns.Value)
                    return false;

                if (maxTxns.HasValue && solToken.SolTokenInfo.TxnsTotal.H24 > maxTxns.Value)
                    return false;

                return true;
            };

            var result = await _transactionsAggregationService.GetAllTransactionsAggregates(
                days, filter: filter, take: take, skipSpecialTokens: true, osFilter: osFilter);

            return Ok(result);
        }

        [HttpGet("get-top-changed")]
        public async Task<ActionResult<IEnumerable<TransactionsAggregateEntity>>> GetTopChanged(int days, int? take = null, bool? osFilter = null)
        {
            var result = await _transactionsAggregationService.GetTopLeastChangedTransactionsAggregates(
                days, takeTop: true, takeAmount: take, osFilter: osFilter);

            return Ok(result);
        }

        [HttpGet("get-least-changed")]
        public async Task<ActionResult<IEnumerable<TransactionsAggregateEntity>>> GetLeastChanged(int days, int? take = null, bool? osFilter = null)
        {
            var result = await _transactionsAggregationService.GetTopLeastChangedTransactionsAggregates(
                days, takeTop: false, takeAmount: take, osFilter: osFilter);

            return Ok(result);
        }

        [HttpGet("get-average-diff-changes")]
        public async Task<ActionResult<IEnumerable<Tuple<int, decimal>>>> GetAverageDiffChangesByTransactions(int days)
        {
            var result = await _transactionsAggregationService.GetAverageDiffChangesByTransactions(days);

            return Ok(result);
        }

        [HttpGet("get-favorites")]
        public async Task<ActionResult<IEnumerable<TransactionsAggregateEntity>>> GetFavorites(int days)
        {
            var result = await _transactionsAggregationService.GetAllTransactionsAggregates(days, solToken => solToken.SolTokenSettings.IsFavorite, skipSpecialTokens: true);

            return Ok(result);
        }

        [HttpGet("get-obsolete")]
        public async Task<ActionResult<IEnumerable<TransactionsAggregateEntity>>> GetObsolete(int days)
        {
            var result = await _transactionsAggregationService.GetAllTransactionsAggregates(days, solToken => solToken.SolTokenSettings.IsObsolete, skipSpecialTokens: true);

            return Ok(result);
        }

        [HttpGet("get-by-address")]
        public async Task<ActionResult<IEnumerable<TransactionsAggregateEntity>>> GetByAddress(string address, int days)
        {
            var result = await _transactionsAggregationService.GetTransactionsAggregatesByAddress(address, days);

            return Ok(result);
        }

        [HttpGet("get-pnl-distribution")]
        public async Task<ActionResult<IEnumerable<Tuple<decimal>>>> GetPnlDistribution()
        {
            var result = new List<Tuple<decimal>>();

            var solTokens = _serverCache.SolToken.GetNotMarkedSPOTokens();

            foreach (var solToken in solTokens)
            {
                var key = decimal.Round(100 * solToken.GetPnlCoeff(), 2);
                result.Add(new Tuple<decimal>(key));
            }

            return Ok(result);
        }

        [HttpGet("get-local-pnl-distribution")]
        public async Task<ActionResult<IEnumerable<Tuple<decimal>>>> GetLocalPnlDistribution()
        {
            var result = new List<Tuple<decimal>>();

            var solTokens = _serverCache.SolToken.GetNotMarkedSPOTokens();

            foreach (var solToken in solTokens)
            {
                var key = decimal.Round(100 * solToken.GetLocalPnlCoeff(), 2);
                result.Add(new Tuple<decimal>(key));
            }

            return Ok(result);
        }
    }
}