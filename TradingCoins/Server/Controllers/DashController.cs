using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TradingCoins.Application.Abstraction;
using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Application.Configuration;
using TradingCoins.Server.Controllers.Base;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashController : BaseWebApiController
    {
        public class WalletRequest
        {
            public string Wallet { get; set; } = string.Empty;

            public string Token { get; set; } = string.Empty;
        }

        public class MessageRequest
        {
            public string Text { get; set; } = string.Empty;
        }

        private readonly IServiceProvider _serviceProvider;

        private readonly ICacheService _serverCache;

        private readonly ISolnetClientService _solnetClientService;

        public DashController(
            IServiceProvider serviceProvider,
            ICacheService serverCache,
            ISolnetClientService solnetClientService,
            IOptions<GeneralOptions> generalOptions)
            : base(generalOptions)
        {
            _serviceProvider = serviceProvider;
            _serverCache = serverCache;
            _solnetClientService = solnetClientService;
        }

        [HttpGet("status")]
        public async Task<ActionResult<DashStatusEntity>> GetDashStatus()
        {
            var serverSettings = _serverCache.ServerSettings.Get();

            var serverStatus = _serverCache.ServerStatus.Get();

            var solnetStatus = serverStatus.SolnetClientStatus;

            var result = new DashStatusEntity();

            result.Budget = solnetStatus.SolBalance;
            result.TokensValue = solnetStatus.TokensBalance;
            result.TokensAmount = _serverCache.SolToken.GetTokensAmount();
            result.PNL = serverStatus.GetTotalPNL();

            result.LastSoldToken = serverStatus.LastDashToken;

            var solTokens = _serverCache.SolToken.GetListByPredicate(
                solToken =>
                    !solToken.IsSpecialToken() &&
                    !solToken.SolTokenSettings.IsMarkedSPO &&
                    solToken.SolTokenSettings.TradingBotEnabled &&
                    solToken.SolTokenInfo.TxnsTotal.ValidateLimitM5(serverSettings.Limit) &&
                    solToken.SolTokenInfo.TxnsTotal.ValidateLimitH24(serverSettings.Limit) &&
                    solToken.SolTokenInfo.HasOrganicScore()
                );

            result.TopTokens = solTokens
                .OrderByDescending(v => v.GetPnlCoeff())
                .Take(12)
                .Select(DashTokenEntity.FromSolToken)
                .ToArray();

            return Ok(result);
        }

        [HttpPost("add-customer-wallet")]
        public async Task<ActionResult> AddCustomerWallet([FromBody] WalletRequest walletRequest)
        {
            var wallet = walletRequest?.Wallet ?? string.Empty;
            var token = walletRequest?.Token ?? string.Empty;

            if (string.IsNullOrWhiteSpace(wallet))
                return BadRequest();

            var walletBalance = await _solnetClientService.GetSolBalanceAsync(wallet);
            if (walletBalance <= 0M)
                return BadRequest();

            using var scope = _serviceProvider.CreateScope();
            var customerWalletRepository = scope.ServiceProvider.GetRequiredService<ICustomerWalletRepositoryService>();

            var existCustomerWallet = await customerWalletRepository.GetByKey(new CustomerWalletKey(wallet));
            if (existCustomerWallet != null)
                return Ok();

            existCustomerWallet = new CustomerWalletEntity
            {
                Address = wallet,
                Token = token,
                Source = CustomerWalletSource.CustomerRequest
            };

            var result = await customerWalletRepository.CreateOrUpdate(existCustomerWallet);
            if (result == null)
                return BadRequest();

            return Ok();
        }

        [HttpPost("add-customer-message")]
        public async Task<ActionResult> AddCustomerMessage([FromBody] MessageRequest messageRequest)
        {
            var text = messageRequest?.Text ?? string.Empty;

            if (string.IsNullOrWhiteSpace(text))
                return BadRequest();

            using var scope = _serviceProvider.CreateScope();
            var customerMessageRepository = scope.ServiceProvider.GetRequiredService<ICustomerMessageRepositoryService>();

            var customerMessage = new CustomerMessageEntity
            {
                Text = text
            };

            var result = await customerMessageRepository.CreateOrUpdate(customerMessage);
            if (result == null)
                return BadRequest();

            return Ok();
        }
    }
}