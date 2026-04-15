using Microsoft.Extensions.Logging;
using TradingCoins.Application.Abstraction.InfrastructureServices;
using TradingCoins.Application.Abstraction.JupiterServices;
using TradingCoins.Shared;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Settings;

namespace TradingCoins.Application.Services.JupiterServices
{
    public class JupiterTokenInfoService : IJupiterTokenInfoService
    {
        private readonly ILogger<JupiterTokenInfoService> _logger;

        private readonly IServiceProvider _serviceProvider;

        private readonly ICacheService _serverCache;

        private readonly IJupiterClientService _jupiterClientService;

        private readonly Dictionary<string, decimal> _pricesCache = new Dictionary<string, decimal>();

        public decimal SolPriceUSD { get; private set; }

        public JupiterTokenInfoService(
            ILogger<JupiterTokenInfoService> logger,
            IServiceProvider serviceProvider,
            ICacheService serverCache,
            IJupiterClientService jupiterClientService)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _serverCache = serverCache;
            _jupiterClientService = jupiterClientService;
        }

        public async Task<bool> Process()
        {
            var serverSettings = _serverCache.ServerSettings.Get();

            var targetAddresses = new List<string>();
            var maxAddresses = GeneralConstants.JUPITER_MAX_ADDRESSES;

            {//Always Add Sol
                targetAddresses.Add(GeneralConstants.SOL_TOKEN_ADDRESS);
                maxAddresses--;
            }

            var trendingToken = _serverCache.SolToken
                .GetListByPredicate(v => !v.SolTokenSettings.IsMarkedSPO && v.SolTokenSettings.TradingBotEnabled && v.SolTokenSettings.IsTrending)
                .OrderByDescending(v => v.SolTokenInfo.LastRefreshAgeSeconds)
                .FirstOrDefault();
            if (trendingToken != null)
            {
                targetAddresses.Add(trendingToken.Address);
                maxAddresses--;
            }

            var tokensToProcess = _serverCache.SolToken.GetOldestTokensForRefresh(
                    maxAddresses,
                    serverSettings: serverSettings,
                    mainTokensFunc: shouldProcessToken,
                    secondaryTokensFunc: null,
                    fallbackTokensFunc: null);

            if (tokensToProcess.Any())
                targetAddresses.AddRange(tokensToProcess.Select(v => v.Address));

            if (!targetAddresses.Any())
                return false;

            //_logger.LogDebug($"Process Tokens by DexScreene Service: {targetAddresses.Count}");

            IEnumerable<SolTokenInfoEntity>? sourceTokensInfo = null;

            sourceTokensInfo = await _jupiterClientService.GetTokensInfo(targetAddresses);

            if (sourceTokensInfo == null || !sourceTokensInfo.Any())
                return true;

            var solanaTokenInfo = sourceTokensInfo.Where(v => v.Address == GeneralConstants.SOL_TOKEN_ADDRESS).FirstOrDefault();
            if (solanaTokenInfo == null)
                return true;

            SolPriceUSD = solanaTokenInfo.PriceUSD;

            {//Process target tokens
                var sourceTokensDict = _serverCache.SolToken.GetDict();

                var targetTokens = new List<SolTokenEntity>();

                foreach (var sourceTokenInfo in sourceTokensInfo)
                {
                    if (sourceTokenInfo.Address == GeneralConstants.SOL_TOKEN_ADDRESS)
                        continue;

                    if (sourceTokensDict.TryGetValue(sourceTokenInfo.Address, out SolTokenEntity? targetToken))
                    {
                        targetToken.SolTokenInfo.CopyFrom(sourceTokenInfo, _pricesCache);
                        targetToken.SolTokenInfo.SetPriceSolBySolanaUsdPrice(SolPriceUSD);

                        targetTokens.Add(targetToken);
                    }
                }

                if (targetTokens.Any())
                    await _serverCache.SolToken.UpdateAsync(targetTokens);
            }

            return true;
        }

        private bool shouldProcessToken(SolTokenEntity solToken, ServerSettings serverSettings)
        {
            if (solToken.SolTokenSettings.IsMarkedSPO && solToken.SolTokenInfo.LastRefreshAgeSeconds < GeneralConstants.SUSPENDED_OBSOLETE_AGE_SECONDS)
                return false;

            if (solToken.IsProfitToken())
                return true;

            if (!solToken.SolTokenInfo.HasOrganicScore() &&
                !solToken.SolTokenSettings.IsTrending &&
                !solToken.SolTokenSettings.IsBookmarked &&
                solToken.SolTokenInfo.LastRefreshAgeSeconds < GeneralConstants.ZERO_ORGANIC_SCORE_AGE_SECONDS)
                return false;

            return true;
        }
    }
}