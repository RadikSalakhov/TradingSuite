using System.Net;
using System.Net.Http.Json;
using TradingCoins.Client.Abstraction;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Settings;

namespace TradingCoins.Client.Services
{
    public class TradingClientService : ITradingClientService
    {
        private const string TRADING = "trading";

        private readonly HttpClient _httpClient;

        private readonly ICacheService _clientCache;

        public static Func<string>? PasswordFunc { get; set; }

        public string Password
        {
            get
            {
                return PasswordFunc != null ? PasswordFunc() : string.Empty;
            }
        }

        public TradingClientService(
            HttpClient httpClient,
            ICacheService clientCache)
        {
            _httpClient = httpClient;
            _clientCache = clientCache;
        }

        private HttpRequestMessage CreateGet(string url)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Password);
            return request;
        }

        private HttpRequestMessage CreatePost<T>(string url, T body)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Password);
            request.Content = System.Net.Http.Json.JsonContent.Create(body);
            return request;
        }

        #region General

        public async Task<bool> CheckAuthentication()
        {
            var response = await _httpClient.SendAsync(CreateGet($"api/{TRADING}/check-authentication"));

            return response?.StatusCode == HttpStatusCode.OK;
        }

        public async Task<bool> UpdateServerSettings(ServerSettings serverSettings)
        {
            if (serverSettings == null)
                return false;

            var response = await _httpClient.SendAsync(CreatePost($"api/{TRADING}/update-server-settings", serverSettings));

            return response?.StatusCode == HttpStatusCode.OK;
        }

        public async Task<bool> SetCustomTokensQuery(string query, string? pwd = null)
        {
            var response = await _httpClient.SendAsync(CreateGet($"api/{TRADING}/set-custom-tokens-query?query={query}"));

            return response?.StatusCode == HttpStatusCode.OK;
        }

        #endregion

        #region Sol Tokens

        public async Task<bool> UpdateSolTokenSettings(SolTokenSettingsEntity solTokenSettings)
        {
            if (solTokenSettings == null)
                return false;

            var response = await _httpClient.SendAsync(CreatePost($"api/{TRADING}/update-sol-token-settings", solTokenSettings));

            return response?.StatusCode == HttpStatusCode.OK;
        }

        public async Task<bool> SwapTokens(string fromAddress, string toAddress, decimal quantityDecimal)
        {
            var response = await _httpClient.SendAsync(
                CreateGet($"api/{TRADING}/swap-tokens?fromAddress={fromAddress}&toAddress={toAddress}&quantityDecimal={quantityDecimal}"));

            return response?.StatusCode == HttpStatusCode.OK;
        }

        #endregion
    }
}