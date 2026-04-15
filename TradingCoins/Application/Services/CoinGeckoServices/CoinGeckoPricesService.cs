using Microsoft.Extensions.Logging;
using TradingCoins.Application.Abstraction.CoinGeckoServices;
using TradingCoins.Application.Abstraction.InfrastructureServices;
using TradingCoins.Application.Abstraction.JupiterServices;
using TradingCoins.Shared;
using TradingCoins.Shared.Abstraction;

namespace TradingCoins.Application.Services.CoinGeckoServices
{
    public class CoinGeckoPricesService : ICoinGeckoPricesService
    {
        private readonly ILogger<CoinGeckoPricesService> _logger;

        private readonly IServiceProvider _serviceProvider;

        private readonly ICoinGeckoClientService _coinGeckoClientService;

        public decimal TrxPriceUSD { get; private set; }

        public CoinGeckoPricesService(
            ILogger<CoinGeckoPricesService> logger,
            IServiceProvider serviceProvider,
            ICacheService serverCache,
            IJupiterFavoritesService jupiterFavoritesService,
            ICoinGeckoClientService coinGeckoClientService)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _coinGeckoClientService = coinGeckoClientService;
        }

        public async Task Process()
        {
            var trxPrice = await _coinGeckoClientService.GetTokenPriceUSD(GeneralConstants.TRX_TOKEN_ADDRESS);

            TrxPriceUSD = trxPrice ?? 0M;
        }
    }
}