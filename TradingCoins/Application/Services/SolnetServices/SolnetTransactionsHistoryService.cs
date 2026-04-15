using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TradingCoins.Application.Abstraction;
using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Application.Abstraction.SolnetServices;
using TradingCoins.Application.Configuration;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Application.Services.SolnetServices
{
    public class SolnetTransactionsHistoryService : ISolnetTransactionsHistoryService
    {
        private const int GET_SIGNATURES_LIMIT = 100;

        private readonly ILogger<SolnetTransactionsHistoryService> _logger;

        private readonly IServiceProvider _serviceProvider;

        private readonly ICacheService _serverCache;

        private readonly ISolnetClientService _solnetClient;

        private readonly SolnetOptions _solnetOptions;

        private readonly HashSet<SolTransactionHistoryEntity> _transactionHistoriesToProcess = new HashSet<SolTransactionHistoryEntity>();

        private readonly List<string> _newSignaturesBuffer = new List<string>();

        private int _updateIndex;

        private bool _allSignaturesProcessed;

        private string _allSignatureLast = string.Empty;

        private DateTime _processNewSignaturesLastDT = DateTime.MinValue;

        public SolnetTransactionsHistoryService(
            ILogger<SolnetTransactionsHistoryService> logger,
            IServiceProvider serviceProvider,
            ICacheService serverCache,
            ISolnetClientService solnetClient,
            IOptions<SolnetOptions> solnetOptions)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _serverCache = serverCache;
            _solnetClient = solnetClient;
            _solnetOptions = solnetOptions.Value;
        }

        public async Task Process()
        {
            try
            {
                if (_updateIndex == 0)
                {
                    if (!await tryProcessAllSignatures())
                        _updateIndex++;
                }

                if (_updateIndex == 1)
                {
                    if (!await tryProcessNewSignatures())
                        _updateIndex++;
                }

                if (_updateIndex == 2)
                {
                    if (!await tryProcessTransactions())
                        _updateIndex++;
                }
            }
            finally
            {
                _updateIndex++;
                if (_updateIndex > 2)
                    _updateIndex = 0;
            }
        }

        private async Task<bool> tryProcessAllSignatures()
        {
            if (_allSignaturesProcessed)
                return false;

            using var scope = _serviceProvider.CreateScope();
            var solTransactionHistoryRepository = scope.ServiceProvider.GetRequiredService<ISolTransactionHistoryRepositoryService>();

            var signatures = await _solnetClient.GetSignatures(_solnetClient.GetPublicKey(), GET_SIGNATURES_LIMIT, before: _allSignatureLast);
            if (signatures == null || !signatures.Any())
            {
                _allSignaturesProcessed = true;
                _allSignatureLast = string.Empty;
                _logger.LogInformation("-----ALL TRANSACTION SIGNATURES PROCESSED AFTER START-----");
                return true;
            }

            foreach (var signature in signatures)
            {
                if (string.IsNullOrWhiteSpace(signature))
                    continue;

                var solTransactionHistory = await solTransactionHistoryRepository.GetByKey(new SolTransactionHistoryKey(signature));
                if (solTransactionHistory != null)
                    continue;

                solTransactionHistory = SolTransactionHistoryEntity.Create(signature);
                solTransactionHistory.Status = SolTransactionHistoryStatus.Created;

                await solTransactionHistoryRepository.CreateOrUpdate(solTransactionHistory);
            }

            _allSignatureLast = signatures.Last();

            return true;
        }

        private async Task<bool> tryProcessNewSignatures()
        {
            using var scope = _serviceProvider.CreateScope();
            var solTransactionHistoryRepository = scope.ServiceProvider.GetRequiredService<ISolTransactionHistoryRepositoryService>();

            var beforeSignature = _newSignaturesBuffer.Any() ? _newSignaturesBuffer.Last() : string.Empty;
            if (string.IsNullOrEmpty(beforeSignature))
            {
                var elapsedMS = (DateTime.UtcNow - _processNewSignaturesLastDT).TotalMilliseconds;
                if (elapsedMS < _solnetOptions.ApiHistoryCallPeriodMS * 10)
                    return false;
            }

            var signatureWasFound = false;

            var signatures = await _solnetClient.GetSignatures(_solnetClient.GetPublicKey(), GET_SIGNATURES_LIMIT, before: beforeSignature);
            if (signatures != null && signatures.Any())
            {
                foreach (var signature in signatures)
                {
                    if (string.IsNullOrWhiteSpace(signature))
                        continue;

                    var solTransactionHistory = await solTransactionHistoryRepository.GetByKey(new SolTransactionHistoryKey(signature));
                    if (solTransactionHistory != null)
                    {
                        signatureWasFound = true;
                        break;
                    }

                    _newSignaturesBuffer.Add(signature);
                }
            }

            if (signatureWasFound && _newSignaturesBuffer.Any())
            {
                var signaturesToSave = new List<string>(_newSignaturesBuffer);
                signaturesToSave.Reverse();

                _newSignaturesBuffer.Clear();

                foreach (var signature in signaturesToSave)
                {
                    var solTransactionHistory = SolTransactionHistoryEntity.Create(signature);
                    solTransactionHistory.Status = SolTransactionHistoryStatus.Created;

                    await solTransactionHistoryRepository.CreateOrUpdate(solTransactionHistory);
                }
            }

            _processNewSignaturesLastDT = DateTime.UtcNow;

            return true;
        }

        private async Task<bool> tryProcessTransactions()
        {
            using var scope = _serviceProvider.CreateScope();
            var solTransactionHistoryRepository = scope.ServiceProvider.GetRequiredService<ISolTransactionHistoryRepositoryService>();

            SolTransactionHistoryEntity? solTransactionHistoryToProcess;
            lock (_transactionHistoriesToProcess)
            {
                solTransactionHistoryToProcess = _transactionHistoriesToProcess.FirstOrDefault();
            }

            if (solTransactionHistoryToProcess == null)
            {
                var failedTransactions = await solTransactionHistoryRepository.GetWithStatus(SolTransactionHistoryStatus.Failed);
                if (failedTransactions.Any())
                {
                    foreach (var transaction in failedTransactions)
                    {
                        transaction.Status = SolTransactionHistoryStatus.Created;
                        await solTransactionHistoryRepository.CreateOrUpdate(transaction);
                    }
                }

                var solTransactionHistories = await solTransactionHistoryRepository.GetWithStatus(SolTransactionHistoryStatus.Created);
                if (solTransactionHistories != null && solTransactionHistories.Any())
                {
                    lock (_transactionHistoriesToProcess)
                    {
                        foreach (var solTransactionHistory in solTransactionHistories)
                            _transactionHistoriesToProcess.Add(solTransactionHistory);
                    }
                }

                solTransactionHistoryToProcess = _transactionHistoriesToProcess.FirstOrDefault();
            }

            if (solTransactionHistoryToProcess == null)
                return false;

            lock (_transactionHistoriesToProcess)
            {
                if (_transactionHistoriesToProcess.Contains(solTransactionHistoryToProcess))
                    _transactionHistoriesToProcess.Remove(solTransactionHistoryToProcess);
            }

            var transactionHistory = await _solnetClient.GetTransactionHistory(solTransactionHistoryToProcess.Signature);
            if (transactionHistory != null)
                solTransactionHistoryToProcess.CopyScalarPropertiesFrom(transactionHistory, skipBaseProperties: true);
            else
                solTransactionHistoryToProcess.Status = SolTransactionHistoryStatus.Failed;

            solTransactionHistoryToProcess.RefreshUpdateDT();

            await solTransactionHistoryRepository.CreateOrUpdate(solTransactionHistoryToProcess);

            return true;
        }
    }
}