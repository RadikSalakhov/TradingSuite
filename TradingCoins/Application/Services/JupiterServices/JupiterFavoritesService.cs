using Microsoft.Extensions.Logging;
using TradingCoins.Application.Abstraction;
using TradingCoins.Application.Abstraction.InfrastructureServices;
using TradingCoins.Application.Abstraction.JupiterServices;
using TradingCoins.Shared;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Entities;

namespace TradingCoins.Application.Services.JupiterServices
{
    public class JupiterFavoritesService : IJupiterFavoritesService
    {
        private readonly ILogger<JupiterFavoritesService> _logger;

        private readonly IServiceProvider _serviceProvider;

        private readonly ICacheService _serverCache;

        private readonly ISolnetClientService _solnetClientService;

        private readonly IJupiterClientService _jupiterClientService;

        private readonly Dictionary<string, SolTokenInfoEntity?> _coinGeckoTokensDict = new Dictionary<string, SolTokenInfoEntity?>();

        private readonly Dictionary<string, SolTokenInfoEntity?> _tradingCoinsTokensDict = new Dictionary<string, SolTokenInfoEntity?>();

        private readonly HashSet<string> _processBuffer = new HashSet<string>();

        private DateTime _lastRequestDT = DateTime.MinValue;

        public JupiterFavoritesService(
            ILogger<JupiterFavoritesService> logger,
            IServiceProvider serviceProvider,
            ICacheService serverCache,
            ISolnetClientService solnetClientService,
            IJupiterClientService jupiterClientService)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _serverCache = serverCache;
            _solnetClientService = solnetClientService;
            _jupiterClientService = jupiterClientService;
        }

        /// <summary>
        /// Return 'true' if CoinGecko Request was made
        /// </summary>
        public async Task<bool> Process()
        {
            var elapsedSeconds = (DateTime.UtcNow - _lastRequestDT).TotalSeconds;
            if (elapsedSeconds < 30)
                return false;

            await processTokens();

            await updateServerCache();

            _lastRequestDT = DateTime.UtcNow;

            return true;
        }

        public Task SetCoinGeckoTokens(IEnumerable<string> tokensAddresses)
        {
            var sourceHashSet = tokensAddresses?.Where(v => !string.IsNullOrWhiteSpace(v))?.ToHashSet() ?? new HashSet<string>();

            lock (_coinGeckoTokensDict)
            {
                //Add
                foreach (var source in sourceHashSet)
                {
                    if (!_coinGeckoTokensDict.ContainsKey(source))
                        _coinGeckoTokensDict.Add(source, null);
                }

                //Remove
                foreach (var targetKey in _coinGeckoTokensDict.Keys.ToArray())
                {
                    if (!sourceHashSet.Contains(targetKey))
                        _coinGeckoTokensDict.Remove(targetKey);
                }
            }

            return Task.CompletedTask;
        }

        public Task SetTradingCoinsTokens(IEnumerable<string> tokensAddresses)
        {
            var sourceHashSet = tokensAddresses?.Where(v => !string.IsNullOrWhiteSpace(v))?.ToHashSet() ?? new HashSet<string>();

            lock (_tradingCoinsTokensDict)
            {
                //Add
                foreach (var source in sourceHashSet)
                {
                    if (!_tradingCoinsTokensDict.ContainsKey(source))
                        _tradingCoinsTokensDict.Add(source, null);
                }

                //Remove
                foreach (var targetKey in _tradingCoinsTokensDict.Keys.ToArray())
                {
                    if (!sourceHashSet.Contains(targetKey))
                        _tradingCoinsTokensDict.Remove(targetKey);
                }
            }

            return Task.CompletedTask;
        }

        private async Task<bool> processTokens()
        {
            lock (_processBuffer)
            {
                if (!_processBuffer.Any())
                {
                    fillTargetWithActiveTokens(_processBuffer);
                }
                else
                {
                    var expectedTokens = new HashSet<string>();

                    fillTargetWithActiveTokens(expectedTokens);

                    foreach (var token in _processBuffer.ToArray())
                    {
                        if (!expectedTokens.Contains(token))
                            _processBuffer.Remove(token);
                    }
                }
            }

            var tokenToProcess = new List<string>();

            lock (_processBuffer)
            {
                if (_processBuffer.Any())
                    tokenToProcess.AddRange(_processBuffer.Take(GeneralConstants.JUPITER_MAX_ADDRESSES));

                foreach (var token in tokenToProcess)
                {
                    if (_processBuffer.Contains(token))
                        _processBuffer.Remove(token);
                }
            }

            if (!tokenToProcess.Any())
                return false;

            var tokens = await _jupiterClientService.GetTokensInfo(tokenToProcess);

            lock (_coinGeckoTokensDict)
            {
                foreach (var token in tokens)
                {
                    if (_coinGeckoTokensDict.ContainsKey(token.Address))
                    {
                        token.FavoritesCoinGecko = true;
                        _coinGeckoTokensDict[token.Address] = token;
                    }
                }
            }

            lock (_tradingCoinsTokensDict)
            {
                foreach (var token in tokens)
                {
                    if (_tradingCoinsTokensDict.ContainsKey(token.Address))
                    {
                        token.FavoritesTradingCoins = true;
                        _tradingCoinsTokensDict[token.Address] = token;
                    }
                }
            }

            return true;
        }

        private void fillTargetWithActiveTokens(HashSet<string> target)
        {
            lock (_coinGeckoTokensDict)
            {
                foreach (var kvp in _coinGeckoTokensDict)
                {
                    if (!target.Contains(kvp.Key))
                        target.Add(kvp.Key);
                }
            }

            lock (_tradingCoinsTokensDict)
            {
                foreach (var kvp in _tradingCoinsTokensDict)
                {
                    if (!target.Contains(kvp.Key))
                        target.Add(kvp.Key);
                }
            }
        }

        private async Task updateServerCache()
        {
            var resultDict = new Dictionary<string, SolTokenInfoEntity>();

            lock (_coinGeckoTokensDict)
            {
                foreach (var kvp in _coinGeckoTokensDict)
                {
                    if (kvp.Value != null && !resultDict.ContainsKey(kvp.Key))
                        resultDict.Add(kvp.Key, kvp.Value);
                }
            }

            lock (_tradingCoinsTokensDict)
            {
                foreach (var kvp in _tradingCoinsTokensDict)
                {
                    if (kvp.Value != null && !resultDict.ContainsKey(kvp.Key))
                        resultDict.Add(kvp.Key, kvp.Value);
                }
            }

            var serverSettings = _serverCache.ServerSettings.Get();

            var solTokens = resultDict.Values
                .Where(v => !v.HasSecurityIssues)
                .Where(v => !serverSettings.Favorites.OrganicScore || v.HasOrganicScore())
                .Where(v => v.Liquidity >= serverSettings.Favorites.MinLiquidity)
                .Where(v => v.HoldersAmount >= serverSettings.Favorites.MinHoldersAmount)
                .Where(v => v.GraduationDays >= serverSettings.Favorites.MinGraduationDays)
                .ToList();

            await _serverCache.SolTokenInfoFavorites.UpdateAsync(solTokens, clear: true);
        }
    }
}