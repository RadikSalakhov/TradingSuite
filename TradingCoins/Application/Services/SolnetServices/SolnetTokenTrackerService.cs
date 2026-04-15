//using Microsoft.Extensions.Logging;
//using Microsoft.Extensions.Options;
//using System.Text.Json.Nodes;
//using TradingCoins.Application.Abstraction;
//using TradingCoins.Application.Abstraction.InfrastructureServices;
//using TradingCoins.Application.Abstraction.SolnetServices;
//using TradingCoins.Application.Configuration;
//using TradingCoins.Shared;
//using TradingCoins.Shared.Abstraction;
//using TradingCoins.Shared.Data;
//using TradingCoins.Shared.Entities;

//namespace TradingCoins.Application.Services.SolnetServices
//{
//    public class SolnetTokenTrackerService : ISolnetTokenTrackerService
//    {
//        private readonly ILogger<SolnetTokenTrackerService> _logger;

//        private readonly IServiceProvider _serviceProvider;

//        private readonly ICacheService _serverCache;

//        private readonly IJupiterClientService _jupiterClientService;

//        private readonly ISolnetClientService _solnetClient;

//        private readonly List<string> _signaturesToProcess = new List<string>();

//        private SolTokenEntity? _currentSolToken;

//        private DateTime _lastSwapDT = DateTime.MinValue;

//        private string _lastTopSignature = string.Empty;

//        private decimal _totalMintSold;

//        private decimal _totalMintBought;

//        public SolnetTokenTrackerService(
//            ILogger<SolnetTokenTrackerService> logger,
//            IServiceProvider serviceProvider,
//            ICacheService serverCache,
//            IJupiterClientService jupiterClientService,
//            ISolnetClientService solnetClient)
//        {
//            _logger = logger;
//            _serviceProvider = serviceProvider;
//            _serverCache = serverCache;
//            _jupiterClientService = jupiterClientService;
//            _solnetClient = solnetClient;
//        }

//        public async Task Process()
//        {
//            var candidateTokens = _serverCache.SolToken.GetListByPredicate(solToken => solToken.SolTokenSettings.IsElegibleForTracking());

//            SolTokenEntity? tokenToProcess = null;
//            if (candidateTokens.Count() == 1)
//                tokenToProcess = candidateTokens.First();

//            if (tokenToProcess != null && _currentSolToken != null && tokenToProcess.Address != _currentSolToken.Address)
//                tokenToProcess = null;

//            _currentSolToken = tokenToProcess;

//            if (_currentSolToken == null)
//            {
//                _signaturesToProcess.Clear();
//                _lastTopSignature = string.Empty;
//                _totalMintSold = 0;
//                _totalMintBought = 0;
//                return;
//            }

//            await prepareSignatures();

//            await processSignatures();

//            await processCurrentToken();
//        }

//        private async Task prepareSignatures()
//        {
//            if (_currentSolToken == null)
//                return;

//            if (_signaturesToProcess.Any())
//                return;

//            var signatures = await _solnetClient.GetSignatures(_currentSolToken.Address, limit: 100);

//            if (string.IsNullOrWhiteSpace(_lastTopSignature) && signatures.Any())
//            {
//                _lastTopSignature = signatures.First();
//                _signaturesToProcess.Add(_lastTopSignature);
//                return;
//            }

//            foreach (var signature in signatures)
//            {
//                if (signature == _lastTopSignature)
//                    return;

//                _signaturesToProcess.Add(signature);
//            }
//        }

//        private async Task processSignatures()
//        {
//            if (!_signaturesToProcess.Any())
//                return;

//            var signatureToProcess = _signaturesToProcess.First();
//            _signaturesToProcess.RemoveAt(0);

//            if (string.IsNullOrWhiteSpace(signatureToProcess))
//                return;

//            var transaction = await _solnetClient.GetTransactionSummary(signatureToProcess);
//            if (transaction == null)
//                return;

//            if (transaction.Owner == _solnetClient.GetPublicKey())
//            {
//                _totalMintSold = 0M;
//                _totalMintBought = 0M;
//                return;
//            }

//            if (transaction.BalanceDiff < 0)
//                _totalMintBought += (-transaction.BalanceDiff);
//            else if (transaction.BalanceDiff > 0)
//                _totalMintSold += (-transaction.BalanceDiff);
//        }

//        private async Task processCurrentToken()
//        {
//            if (_currentSolToken == null)
//                return;

//            if ((DateTime.UtcNow - _lastSwapDT).TotalSeconds < 30)
//                return;

//            _currentSolToken.SolTokenInfo.TrackedChangeSOL = _totalMintSold + _totalMintBought;

//            var solValue = _currentSolToken.GetValueSol();

//            var thresholdSOL = solValue * 10M;

//            if (_currentSolToken.SolTokenInfo.TrackedChangeSOL > thresholdSOL)
//            {
//                _lastSwapDT = DateTime.UtcNow;

//                var quantityDecimal = 0.5M * _currentSolToken.GetQuantityDecimal();

//                if (solValue > 0.01M)
//                    await _jupiterClientService.SwapTokens(_currentSolToken.Address, GeneralConstants.SOL_TOKEN_ADDRESS, quantityDecimal);
//            }
//            else if (_currentSolToken.SolTokenInfo.TrackedChangeSOL < -thresholdSOL)
//            {
//                _lastSwapDT = DateTime.UtcNow;

//                if (solValue < 1)
//                    await _jupiterClientService.SwapTokens(GeneralConstants.SOL_TOKEN_ADDRESS, _currentSolToken.Address, solValue);
//            }
//        }
//    }
//}