using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Application.Abstraction.TransactionsAggregationServices;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Application.Services.TransactionsAggregationServices
{
    public class TransactionsAggregationService : ITransactionsAggregationService
    {
        private readonly ILogger<TransactionsAggregationService> _logger;

        private readonly IServiceProvider _serviceProvider;

        private readonly ICacheService _cacheService;

        private readonly Dictionary<string, Dictionary<string, SolTransactionHistoryEntity>> _solTransactionsHistoryDict = [];

        private readonly Dictionary<string, List<TransactionsAggregateEntity>> _transactionsAggregateDict = [];

        private readonly Dictionary<string, decimal> _transactionsIndicatorsDict = [];

        private readonly HashSet<string> _addressesToProcess = new HashSet<string>();

        private DateTime _lastTransactionDT = DateTime.MinValue;

        public TransactionsAggregationService(
            ILogger<TransactionsAggregationService> logger,
            IServiceProvider serviceProvider,
            ICacheService cacheService)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _cacheService = cacheService;
        }

        public async Task<IEnumerable<TransactionsAggregateEntity>> GetSumTransactionsAggregates(int days, Func<SolTokenEntity, bool>? filter, int mode)
        {
            var sourceTransactionsAggregates = await GetAllTransactionsAggregates(days, filter, take: null, skipSpecialTokens: false, osFilter: null);

            var dict = new Dictionary<DateTime, List<TransactionsAggregateEntity>>();
            foreach (var sourceTransactionsAggregate in sourceTransactionsAggregates)
            {
                if (!dict.TryGetValue(sourceTransactionsAggregate.UpdateDT, out List<TransactionsAggregateEntity>? list))
                {
                    list = new List<TransactionsAggregateEntity>();
                    dict.Add(sourceTransactionsAggregate.UpdateDT, list);
                }

                list.Add(sourceTransactionsAggregate);
            }

            var resultList = new List<TransactionsAggregateEntity>();

            foreach (var key in dict.Keys.OrderBy(v => v))
            {
                if (mode == 0)
                {
                    resultList.Add(
                        new TransactionsAggregateEntity
                        {
                            TokenAddress = "SUM TOTAL",
                            TokenDescription = "SUM TOTAL",
                            UpdateDT = key,
                            TotalSol = dict[key].Sum(v => v.TotalSol)
                        });
                }
                else if (mode == 1)
                {
                    resultList.Add(
                        new TransactionsAggregateEntity
                        {
                            TokenAddress = "SUM MINUS",
                            TokenDescription = "SUM MINUS",
                            UpdateDT = key,
                            TotalSol = -dict[key].Where(v => v.TotalSol < 0).Sum(v => v.TotalSol)
                        });

                    resultList.Add(
                        new TransactionsAggregateEntity
                        {
                            TokenAddress = "SUM PLUS",
                            TokenDescription = "SUM PLUS",
                            UpdateDT = key,
                            TotalSol = dict[key].Where(v => v.TotalSol > 0).Sum(v => v.TotalSol)
                        });
                }
                else if (mode == 2)
                {
                    resultList.Add(
                        new TransactionsAggregateEntity
                        {
                            TokenAddress = "SUM MINUS",
                            TokenDescription = "SUM MINUS",
                            UpdateDT = key,
                            TotalSol = dict[key].Where(v => v.TotalSol < 0).Sum(v => v.TotalSol)
                        });
                }
                else if (mode == 3)
                {
                    resultList.Add(
                       new TransactionsAggregateEntity
                       {
                           TokenAddress = "SUM PLUS",
                           TokenDescription = "SUM PLUS",
                           UpdateDT = key,
                           TotalSol = dict[key].Where(v => v.TotalSol > 0).Sum(v => v.TotalSol)
                       });
                }
            }

            return resultList;
        }

        public async Task<IEnumerable<TransactionsAggregateEntity>> GetAllTransactionsAggregates(int days, Func<SolTokenEntity, bool>? filter, int? take, bool skipSpecialTokens, bool? osFilter)
        {
            var addresses = getTransactionsAggregateAddresses(
                filter,
                skipMarkedSPO: false,
                skipSpecialTokens: skipSpecialTokens,
                osFilter: osFilter);

            if (take.HasValue)
            {
                lock (_transactionsIndicatorsDict)
                {
                    addresses = addresses
                        .OrderByDescending(v => _transactionsIndicatorsDict.TryGetValue(v, out decimal indicator) ? indicator : 0)
                        .Take(take.Value)
                        .ToList();
                }
            }

            var resultList = new List<TransactionsAggregateEntity>();

            foreach (var address in addresses)
            {
                var transactionAggregates = await GetTransactionsAggregatesByAddress(address, days);
                if (transactionAggregates.Any())
                    resultList.AddRange(transactionAggregates);
            }

            return resultList;
        }

        public async Task<IEnumerable<TransactionsAggregateEntity>> GetTopLeastChangedTransactionsAggregates(int days, bool takeTop, int? takeAmount, bool? osFilter)
        {
            var addresses = getTransactionsAggregateAddresses(
                filter: null,
                skipMarkedSPO: true,
                skipSpecialTokens: true,
                osFilter: osFilter);

            var resultDict = new Dictionary<string, IEnumerable<TransactionsAggregateEntity>>();

            foreach (var address in addresses)
            {
                var transactionAggregates = await GetTransactionsAggregatesByAddress(address, days);
                if (transactionAggregates.Any())
                    resultDict.Add(address, transactionAggregates);
            }

            if (takeAmount.HasValue)
            {
                var sortDict = new Dictionary<string, decimal>();

                foreach (var kvp in resultDict)
                {
                    sortDict[kvp.Key] = TransactionsAggregateEntity.CalculateAverageDiffAbs(kvp.Value);
                }

                if (takeTop)
                    addresses = addresses.OrderByDescending(v => sortDict.TryGetValue(v, out decimal diff) ? diff : 0);
                else
                    addresses = addresses.OrderBy(v => sortDict.TryGetValue(v, out decimal diff) ? diff : 0);

                addresses = addresses.Take(takeAmount.Value).ToList();
            }

            var resultList = new List<TransactionsAggregateEntity>();

            foreach (var address in addresses)
            {
                if (resultDict.TryGetValue(address, out IEnumerable<TransactionsAggregateEntity>? target) && target.Any())
                    resultList.AddRange(target);
            }

            return resultList;
        }

        public async Task<IEnumerable<Tuple<int, decimal>>> GetAverageDiffChangesByTransactions(int days)
        {
            var addresses = getTransactionsAggregateAddresses(
                filter: null,
                skipMarkedSPO: false,
                skipSpecialTokens: true,
                osFilter: null);

            var sourceDict = new Dictionary<string, IEnumerable<TransactionsAggregateEntity>>();

            foreach (var address in addresses)
            {
                var transactionAggregates = await GetTransactionsAggregatesByAddress(address, days);
                if (transactionAggregates.Any())
                    sourceDict.Add(address, transactionAggregates);
            }

            var targetDict = new Dictionary<int, List<decimal>>();

            foreach (var kvp in sourceDict)
            {
                var solToken = _cacheService.SolToken.GetByKey(kvp.Key);
                if (solToken == null)
                    continue;

                var txns = (int)solToken.SolTokenInfo.TxnsTotal.H24;
                if (txns <= 0)
                    continue;

                if (!targetDict.TryGetValue(txns, out List<decimal>? targetList))
                {
                    targetList = new List<decimal>();
                    targetDict.Add(txns, targetList);
                }

                targetList.Add(TransactionsAggregateEntity.CalculateAverageDiffAbs(kvp.Value));
            }

            var resultList = new List<Tuple<int, decimal>>();

            foreach (var kvp in targetDict)
            {
                if (kvp.Value.Count == 0)
                    continue;

                resultList.Add(new Tuple<int, decimal>(kvp.Key, kvp.Value.Average()));
            }

            return resultList.OrderBy(v => v.Item1);
        }

        public async Task<IEnumerable<TransactionsAggregateEntity>> GetTransactionsAggregatesByAddress(string address, int days)
        {
            var solToken = _cacheService.SolToken.GetByKey(address);
            if (solToken == null)
                return [];

            var solTokenDescription = solToken.GetDescriptionEx();

            var sourceList = new List<TransactionsAggregateEntity>();

            lock (_transactionsAggregateDict)
            {
                if (_transactionsAggregateDict.TryGetValue(address, out List<TransactionsAggregateEntity>? outList))
                {
                    if (outList != null && outList.Any())
                        sourceList.AddRange(outList);
                }
            }

            if (!sourceList.Any())
                return [];

            sourceList.Add(
                new TransactionsAggregateEntity
                {
                    TokenAddress = address,
                    TokenDescription = solTokenDescription,
                    UpdateDT = DateTime.UtcNow,
                    TotalSol = solToken.GetTotalPnlSol()
                });

            var sourceDict = new Dictionary<DateTime, List<TransactionsAggregateEntity>>();
            foreach (var entity in sourceList)
            {
                var refDT = CommonUtilities.TruncateUpToHours(entity.UpdateDT);

                if (!sourceDict.TryGetValue(refDT, out List<TransactionsAggregateEntity>? locList))
                {
                    locList = new List<TransactionsAggregateEntity>();
                    sourceDict.Add(refDT, locList);
                }

                locList.Add(entity);
            }

            var targetDict = new Dictionary<DateTime, TransactionsAggregateEntity>();
            foreach (var kvp in sourceDict)
            {
                targetDict.Add(kvp.Key, new TransactionsAggregateEntity
                {
                    TokenAddress = address,
                    TokenDescription = solTokenDescription,
                    UpdateDT = kvp.Key,
                    TotalSol = kvp.Value.Average(v => v.TotalSol)
                });
            }

            var targetKeys = targetDict.Keys.OrderBy(v => v).ToList();

            var currentDT = CommonUtilities.TruncateUpToHours(DateTime.UtcNow.AddDays(-days));

            var lastDT = CommonUtilities.TruncateUpToHours(DateTime.UtcNow.AddHours(1));

            var currentIndex = 0;

            var resultList = new List<TransactionsAggregateEntity>();

            while (currentDT <= lastDT)
            {
                if (currentIndex > targetKeys.Count - 2)
                    break;

                var prevKey = targetKeys[currentIndex];
                var nextKey = targetKeys[currentIndex + 1];

                if (currentDT < prevKey)
                {
                    currentDT = currentDT.AddHours(1);
                    continue;
                }

                if (currentDT > nextKey)
                {
                    currentIndex++;
                    continue;
                }

                var prevEntity = targetDict[prevKey];
                var nextEntity = targetDict[nextKey];

                decimal totalSol;

                if (currentDT == prevKey)
                {
                    totalSol = prevEntity.TotalSol;
                }
                else if (currentDT == nextKey)
                {
                    totalSol = nextEntity.TotalSol;
                }
                else
                {
                    totalSol = prevEntity.TotalSol;

                    //var currentTimestamp = new DateTimeOffset(currentDT).ToUnixTimeSeconds();
                    //var fromTimestamp = new DateTimeOffset(prevKey).ToUnixTimeSeconds();
                    //var toTimestamp = new DateTimeOffset(nextKey).ToUnixTimeSeconds();

                    //totalSol = MathUtilities.FitClamp(currentTimestamp, fromTimestamp, toTimestamp, prevEntity.TotalSol, nextEntity.TotalSol);
                }

                resultList.Add(
                   new TransactionsAggregateEntity
                   {
                       TokenAddress = address,
                       TokenDescription = solTokenDescription,
                       UpdateDT = currentDT,
                       TotalSol = totalSol
                   });

                currentDT = currentDT.AddHours(1);
            }

            return resultList;
        }

        public async Task Process()
        {
            await processTransactionsDict();

            string[]? addresses = null;

            lock (_addressesToProcess)
            {
                if (_addressesToProcess.Any())
                    addresses = _addressesToProcess.ToArray();
            }

            if (addresses != null)
            {
                foreach (var address in addresses)
                    await processTransactionsAggregation(address);
            }
        }

        private async Task processTransactionsDict()
        {
            using var scope = _serviceProvider.CreateScope();
            var solTransactionHistoryRepository = scope.ServiceProvider.GetRequiredService<ISolTransactionHistoryRepositoryService>();

            var newDT = DateTime.UtcNow;

            var transactions = await solTransactionHistoryRepository.GetSuccessedSwap(fromUpdateDT: _lastTransactionDT);

            foreach (var transaction in transactions)
            {
                if (!transaction.IsValid())
                    continue;

                var address = transaction.GetTokenAddress();
                if (string.IsNullOrWhiteSpace(address))
                    continue;

                lock (_solTransactionsHistoryDict)
                {
                    if (!_solTransactionsHistoryDict.TryGetValue(address, out Dictionary<string, SolTransactionHistoryEntity>? dict))
                    {
                        dict = new Dictionary<string, SolTransactionHistoryEntity>();
                        _solTransactionsHistoryDict.Add(address, dict);
                    }

                    dict[transaction.Signature] = transaction;
                }

                lock (_addressesToProcess)
                {
                    if (!_addressesToProcess.Contains(address))
                        _addressesToProcess.Add(address);
                }
            }

            _lastTransactionDT = newDT;
        }

        private Task processTransactionsAggregation(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return Task.CompletedTask;

            var solToken = _cacheService.SolToken.GetByKey(address);
            if (solToken == null)
                return Task.CompletedTask;

            var sourceTransactions = new List<SolTransactionHistoryEntity>();

            lock (_solTransactionsHistoryDict)
            {
                if (_solTransactionsHistoryDict.TryGetValue(address, out Dictionary<string, SolTransactionHistoryEntity>? sourceDict))
                {
                    if (sourceDict.Values.Any())
                        sourceTransactions.AddRange(sourceDict.Values);
                }
            }

            var resultTransactionAggregates = new List<TransactionsAggregateEntity>();

            var aggregateSol = 0M;

            foreach (var sourceTransaction in sourceTransactions.OrderBy(v => v.BlockTime))
            {
                if (!sourceTransaction.IsValid())
                    continue;

                var price = !solToken.SolTokenSettings.IsMarkedSPO
                    ? sourceTransaction.GetPriceDecimal()
                    : 0M;

                aggregateSol += TradingUtilities.ConvertRawToDecimalSol(sourceTransaction.SolDiffRaw);

                resultTransactionAggregates.Add(
                    new TransactionsAggregateEntity
                    {
                        TokenAddress = address,
                        TokenDescription = address,
                        UpdateDT = sourceTransaction.BlockTime,
                        TotalSol = aggregateSol + price * sourceTransaction.GetTokenPostBalanceDecimal()
                    });
            }

            lock (_transactionsIndicatorsDict)
            {
                var indicator = resultTransactionAggregates.Select(v => Math.Pow((double)v.TotalSol, 2));
                _transactionsIndicatorsDict[address] = (decimal)indicator.Average();
            }

            lock (_transactionsAggregateDict)
            {
                if (!_transactionsAggregateDict.TryGetValue(address, out List<TransactionsAggregateEntity>? transactionAggregatesList))
                {
                    transactionAggregatesList = new List<TransactionsAggregateEntity>();
                    _transactionsAggregateDict.Add(address, transactionAggregatesList);
                }

                transactionAggregatesList.Clear();

                if (resultTransactionAggregates.Any())
                    transactionAggregatesList.AddRange(resultTransactionAggregates);
            }

            lock (_addressesToProcess)
            {
                if (_addressesToProcess.Contains(address))
                    _addressesToProcess.Remove(address);
            }

            return Task.CompletedTask;
        }

        private IEnumerable<string> getTransactionsAggregateAddresses(Func<SolTokenEntity, bool>? filter, bool skipMarkedSPO, bool skipSpecialTokens, bool? osFilter)
        {
            var addresses = new List<string>();

            lock (_transactionsAggregateDict)
            {
                foreach (var kvp in _transactionsAggregateDict)
                {
                    var solToken = _cacheService.SolToken.GetByKey(kvp.Key);
                    if (solToken == null)
                        continue;

                    if (skipMarkedSPO && solToken.SolTokenSettings.IsMarkedSPO)
                        continue;

                    if (skipSpecialTokens && solToken.IsSpecialToken())
                        continue;

                    if (osFilter.HasValue)
                    {
                        if (osFilter.Value != solToken.SolTokenInfo.HasOrganicScore())
                            continue;
                    }

                    if (filter != null && !filter(solToken))
                        continue;

                    addresses.Add(kvp.Key);
                }
            }

            return addresses;
        }
    }
}