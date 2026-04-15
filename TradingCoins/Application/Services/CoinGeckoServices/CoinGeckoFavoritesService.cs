using Microsoft.Extensions.Logging;
using TradingCoins.Application.Abstraction.CoinGeckoServices;
using TradingCoins.Application.Abstraction.InfrastructureServices;
using TradingCoins.Application.Abstraction.JupiterServices;
using TradingCoins.Shared;
using TradingCoins.Shared.Abstraction;

namespace TradingCoins.Application.Services.CoinGeckoServices
{
    public class CoinGeckoFavoritesService : ICoinGeckoFavoritesService
    {
        private readonly ILogger<CoinGeckoFavoritesService> _logger;

        private readonly IServiceProvider _serviceProvider;

        private readonly IJupiterFavoritesService _jupiterFavoritesService;

        private readonly ICoinGeckoClientService _coinGeckoClientService;

        private readonly ICacheService _serverCache;

        private readonly Dictionary<string, DateTime> _addressesDict = new Dictionary<string, DateTime>();

        public CoinGeckoFavoritesService(
            ILogger<CoinGeckoFavoritesService> logger,
            IServiceProvider serviceProvider,
            IJupiterFavoritesService jupiterFavoritesService,
            ICoinGeckoClientService coinGeckoClientService,
            ICacheService serverCache)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _jupiterFavoritesService = jupiterFavoritesService;
            _coinGeckoClientService = coinGeckoClientService;
            _serverCache = serverCache;
        }

        public async Task Process()
        {
            var specialTokens = GeneralConstants.GetSpecialTokenAddresses();

            var serverSettings = _serverCache.ServerSettings.Get();
            if (serverSettings.Favorites.CoinGeckoTrending)
            {
                var result = await _coinGeckoClientService.GetTrendingTokensInfos();

                var filteredResult = result?
                    .Where(v => !specialTokens.Contains(v.Address));

                await _jupiterFavoritesService.SetCoinGeckoTokens(filteredResult?.Select(v => v.Address) ?? []);
            }
            else if (serverSettings.Favorites.CoinGeckoNew)
            {
                var result = await _coinGeckoClientService.GetNewTokensInfos();

                //Add
                foreach (var token in result)
                {
                    if (specialTokens.Contains(token.Address))
                        continue;

                    if (!_addressesDict.ContainsKey(token.Address))
                        _addressesDict.Add(token.Address, DateTime.UtcNow);
                }

                //Remove
                foreach (var kvp in _addressesDict.ToArray())
                {
                    var elapsedMinutes = (DateTime.UtcNow - kvp.Value).TotalMinutes;
                    if (elapsedMinutes < 60)
                        continue;

                    if (_addressesDict.ContainsKey(kvp.Key))
                        _addressesDict.Remove(kvp.Key);
                }

                await _jupiterFavoritesService.SetCoinGeckoTokens(_addressesDict.Keys);
            }
            else
            {
                await _jupiterFavoritesService.SetCoinGeckoTokens([]);
            }
        }
    }
}