using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Globalization;
using System.Net.Http.Json;
using TradingCoins.Application.Abstraction.InfrastructureServices;
using TradingCoins.Application.Configuration;
using TradingCoins.Infrastructure.CoinGeckoClientServices.DTO;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Entities;

namespace TradingCoins.Infrastructure.CoinGeckoClientServices
{
    public class CoinGeckoClientService : ICoinGeckoClientService
    {
        private readonly ILogger<CoinGeckoClientService> _logger;

        private readonly IServiceProvider _serviceProvider;

        private readonly ICacheService _serverCache;

        private readonly CoinGeckoOptions _coinGeckoOptions;

        public CoinGeckoClientService(
            ILogger<CoinGeckoClientService> logger,
            IServiceProvider serviceProvider,
            ICacheService serverCache,
            IOptions<CoinGeckoOptions> coinGeckoOptions)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _serverCache = serverCache;
            _coinGeckoOptions = coinGeckoOptions.Value;
        }

        public async Task<decimal?> GetTokenPriceUSD(string tokenAddress)
        {
            if (string.IsNullOrWhiteSpace(tokenAddress))
                return null;

            using HttpClient httpClient = new HttpClient { BaseAddress = new Uri(_coinGeckoOptions.BaseUrl) };

            httpClient.DefaultRequestHeaders.Add("x-cg-pro-api-key", _coinGeckoOptions.ApiKey);

            try
            {
                var resultDict = new Dictionary<string, decimal>();

                var resultStr = await httpClient.GetStringAsync($"onchain/networks/solana/tokens/{tokenAddress}");
                if (string.IsNullOrWhiteSpace(resultStr))
                    return null;

                var jObj = JsonConvert.DeserializeObject(resultStr) as JObject;

                var priceUsd = (jObj?["data"])?["attributes"]?["price_usd"] as JValue;

                var priceUsdStr = priceUsd?.Value?.ToString();
                if (!string.IsNullOrWhiteSpace(priceUsdStr) && decimal.TryParse(priceUsdStr, CultureInfo.InvariantCulture, out decimal priceUsdDecimal))
                    return priceUsdDecimal;

                return null;
            }
            catch (HttpRequestException exp)
            {
                throw;
            }
        }

        public async Task<IEnumerable<SolTokenInfoEntity>> GetTrendingTokensInfos()
        {
            using HttpClient httpClient = new HttpClient { BaseAddress = new Uri(_coinGeckoOptions.BaseUrl) };

            httpClient.DefaultRequestHeaders.Add("x-cg-pro-api-key", _coinGeckoOptions.ApiKey);

            CoinGeckoPoolsDTO? resultDTO;

            try
            {
                resultDTO = await httpClient.GetFromJsonAsync<CoinGeckoPoolsDTO>($"onchain/networks/solana/trending_pools");
            }
            catch (HttpRequestException exp)
            {
                throw;
            }

            if (resultDTO == null)
                return [];

            return resultDTO.ToSolTokenInfoEntities();
        }

        public async Task<IEnumerable<SolTokenInfoEntity>> GetTopTokensInfos()
        {
            using HttpClient httpClient = new HttpClient { BaseAddress = new Uri(_coinGeckoOptions.BaseUrl) };

            httpClient.DefaultRequestHeaders.Add("x-cg-pro-api-key", _coinGeckoOptions.ApiKey);

            CoinGeckoPoolsDTO? resultDTO;

            try
            {
                resultDTO = await httpClient.GetFromJsonAsync<CoinGeckoPoolsDTO>($"onchain/networks/solana/pools");
            }
            catch (HttpRequestException exp)
            {
                throw;
            }

            if (resultDTO == null)
                return [];

            return resultDTO.ToSolTokenInfoEntities();
        }

        public async Task<IEnumerable<SolTokenInfoEntity>> GetNewTokensInfos()
        {
            using HttpClient httpClient = new HttpClient { BaseAddress = new Uri(_coinGeckoOptions.BaseUrl) };

            httpClient.DefaultRequestHeaders.Add("x-cg-pro-api-key", _coinGeckoOptions.ApiKey);

            CoinGeckoPoolsDTO? resultDTO;

            try
            {
                resultDTO = await httpClient.GetFromJsonAsync<CoinGeckoPoolsDTO>($"onchain/networks/solana/new_pools");
            }
            catch (HttpRequestException exp)
            {
                throw;
            }

            if (resultDTO == null)
                return [];

            return resultDTO.ToSolTokenInfoEntities();
        }
    }
}