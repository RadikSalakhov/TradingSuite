using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using TradingCoins.Application.Abstraction.InfrastructureServices;
using TradingCoins.Application.Configuration;
using TradingCoins.Infrastructure.RaydiumClientServices.DTO;
using TradingCoins.Shared;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Entities;

namespace TradingCoins.Infrastructure.RaydiumClientServices
{
    public class RaydiumClientService : IRaydiumClientService
    {
        private readonly ILogger<RaydiumClientService> _logger;

        private readonly IServiceProvider _serviceProvider;

        private readonly ICacheService _serverCache;

        private readonly RaydiumOptions _raydiumOptions;

        public RaydiumClientService(
           ILogger<RaydiumClientService> logger,
           IServiceProvider serviceProvider,
           ICacheService serverCache,
           IOptions<RaydiumOptions> raydiumOptions)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _serverCache = serverCache;
            _raydiumOptions = raydiumOptions.Value;
        }

        public async Task<SolTokenExtraDataEntity?> GetTokenExtraData(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return null;

            using HttpClient httpClient = new HttpClient { BaseAddress = new Uri(_raydiumOptions.BaseUrl) };

            var requestUri = $"/pools/info/mint?mint1={address}&mint2={GeneralConstants.SOL_TOKEN_ADDRESS}&poolType=standard&poolSortField=default&sortType=desc&pageSize=1&page=1";

            var raydiumResponsesDTO = await httpClient.GetFromJsonAsync<RaydiumResponseDTO>(requestUri);

            return raydiumResponsesDTO?.ToSolTokenExtraDataEntity();
        }
    }
}