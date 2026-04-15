using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TradingCoins.Application.Abstraction.InfrastructureServices;
using TradingCoins.Application.Abstraction.JupiterServices;
using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Application.Services.JupiterServices
{
    public class RaydiumTokensService : IRaydiumTokensService
    {
        private readonly ILogger<RaydiumTokensService> _logger;

        private readonly IServiceProvider _serviceProvider;

        private readonly ICacheService _serverCache;

        private readonly IRaydiumClientService _raydiumClientService;

        private readonly HashSet<string> _tokensBuffer = new HashSet<string>();

        public RaydiumTokensService(
            ILogger<RaydiumTokensService> logger,
            IServiceProvider serviceProvider,
            ICacheService serverCache,
            IRaydiumClientService raydiumClientService)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _serverCache = serverCache;
            _raydiumClientService = raydiumClientService;
        }

        public async Task<bool> Process()
        {
            var serverSettings = _serverCache.ServerSettings.Get();

            if (!_tokensBuffer.Any())
            {
                var solTokens = _serverCache.SolToken.GetList();

                foreach (var solToken in solTokens)
                {
                    if (!_tokensBuffer.Contains(solToken.Address))
                        _tokensBuffer.Add(solToken.Address);
                }
            }

            if (!_tokensBuffer.Any())
                return false;

            var address = _tokensBuffer.First();
            _tokensBuffer.Remove(address);

            if (string.IsNullOrWhiteSpace(address))
                return false;

            using var scope = _serviceProvider.CreateScope();
            var solTokenExtraDataRepository = scope.ServiceProvider.GetRequiredService<ISolTokenExtraDataRepositoryService>();

            var extraData = await _raydiumClientService.GetTokenExtraData(address);
            if (extraData == null)
                extraData = SolTokenExtraDataEntity.Create(address);

            await solTokenExtraDataRepository.UpdatePropertiesIfChanged(
                new SolTokenExtraDataKey(address),
                v => v.CopyScalarPropertiesFrom(extraData, skipBaseProperties: true),
                createMissing: true);

            return true;
        }
    }
}