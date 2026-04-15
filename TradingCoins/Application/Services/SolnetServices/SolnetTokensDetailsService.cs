//using Microsoft.Extensions.Logging;
//using TradingCoins.Application.Abstraction;
//using TradingCoins.Application.Abstraction.SolnetServices;
//using TradingCoins.Shared.Abstraction;
//using TradingCoins.Shared.Entities;

//namespace TradingCoins.Application.Services.SolnetServices
//{
//    public class SolnetTokensDetailsService : ISolnetTokensDetailsService
//    {
//        private const int MAX_AGE_SECONDS = 1 * 60 * 60;

//        private readonly object _lockObj = new object();

//        private readonly ILogger<SolnetTokensDetailsService> _logger;

//        private readonly IServiceProvider _serviceProvider;

//        private readonly ICacheService _serverCache;

//        private readonly ISolnetClientService _solnetClient;

//        private readonly Dictionary<string, SolTokenEntity?> _solTokensDetailsDict = new Dictionary<string, SolTokenEntity?>();

//        private readonly Dictionary<string, DateTime> _solTokensRefreshDict = new Dictionary<string, DateTime>();

//        private readonly List<string> _processBuffer = new List<string>();

//        public SolnetTokensDetailsService(
//            ILogger<SolnetTokensDetailsService> logger,
//            IServiceProvider serviceProvider,
//            ICacheService serverCache,
//            ISolnetClientService solnetClient)
//        {
//            _logger = logger;
//            _serviceProvider = serviceProvider;
//            _serverCache = serverCache;
//            _solnetClient = solnetClient;
//        }

//        /// <summary>
//        /// Return 'true' if 'SolNet' request was made
//        /// </summary>
//        public async Task<bool> ProcessTokensDetails()
//        {
//            var addressToProcess = string.Empty;

//            lock (_lockObj)
//            {
//                if (!_processBuffer.Any())
//                {
//                    foreach (var kvp in _solTokensDetailsDict)
//                    {
//                        if (kvp.Value == null)
//                        {
//                            _processBuffer.Add(kvp.Key);
//                        }
//                        else
//                        {
//                            if (!_solTokensRefreshDict.TryGetValue(kvp.Key, out DateTime lastRefreshDT))
//                                lastRefreshDT = DateTime.MinValue;

//                            var ageSeconds = (DateTime.UtcNow - lastRefreshDT).TotalSeconds;
//                            if (ageSeconds > MAX_AGE_SECONDS)
//                                _processBuffer.Add(kvp.Key);
//                        }
//                    }
//                }

//                if (_processBuffer.Any())
//                {
//                    addressToProcess = _processBuffer.First();
//                    _processBuffer.RemoveAt(0);
//                }
//            }

//            if (string.IsNullOrWhiteSpace(addressToProcess))
//                return false;

//            var solTokenDetails = await _solnetClient.GetTokenDetailsAsync(addressToProcess);
//            if (solTokenDetails != null)
//            {
//                lock (_lockObj)
//                {
//                    _solTokensDetailsDict[addressToProcess] = solTokenDetails;
//                    _solTokensRefreshDict[addressToProcess] = DateTime.UtcNow;
//                }
//            }

//            return true;
//        }

//        public Task<SolTokenEntity?> GetSolTokenDetails(string address, int expectedDecimalPlaces)
//        {
//            if (string.IsNullOrWhiteSpace(address))
//                return Task.FromResult<SolTokenEntity?>(null);

//            lock (_lockObj)
//            {
//                if (!_solTokensDetailsDict.TryGetValue(address, out SolTokenEntity? solTokenDetails))
//                {
//                    _solTokensDetailsDict.Add(address, null);
//                    return Task.FromResult<SolTokenEntity?>(null);
//                }

//                if (solTokenDetails == null)
//                    return Task.FromResult<SolTokenEntity?>(null);

//                if (solTokenDetails.DecimalPlaces != expectedDecimalPlaces)
//                {
//                    _logger.LogWarning($"Decimal Places Mismatch: Token {address}; Current: {solTokenDetails.DecimalPlaces}; Expected: {expectedDecimalPlaces}");
//                    return Task.FromResult<SolTokenEntity?>(null);
//                }

//                return Task.FromResult<SolTokenEntity?>(solTokenDetails);
//            }
//        }
//    }
//}