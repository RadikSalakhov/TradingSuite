using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using TradingCoins.Application.Abstraction.InfrastructureServices;
using TradingCoins.Application.Abstraction.JupiterServices;
using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Application.Configuration;
using TradingCoins.Server.Controllers.Base;
using TradingCoins.Shared;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Settings;
using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableRateLimiting("api")]
    public class TradingController : BaseWebApiController
    {
        private readonly ICacheService _serverCache;

        private readonly IJupiterClientService _jupiterClientService;

        private readonly IJupiterFavoritesService _jupiterFavoritesService;

        private readonly ISettingsItemRepositoryService _settingsItemRepository;

        private readonly ISolTokenRepositoryService _solTokenRepository;

        private readonly ISolTokenSettingsRepositoryService _solTokenSettingsRepository;

        public TradingController(
            ICacheService serverCache,
            IJupiterClientService jupiterClientService,
            IJupiterFavoritesService jupiterFavoritesService,
            ISettingsItemRepositoryService settingsItemRepository,
            ISolTokenRepositoryService solTokenRepository,
            ISolTokenSettingsRepositoryService solTokenSettingsRepository,
            IOptions<GeneralOptions> generalOptions)
            : base(generalOptions)
        {
            _serverCache = serverCache;
            _jupiterClientService = jupiterClientService;
            _jupiterFavoritesService = jupiterFavoritesService;
            _settingsItemRepository = settingsItemRepository;
            _solTokenRepository = solTokenRepository;
            _solTokenSettingsRepository = solTokenSettingsRepository;
        }

        #region General

        [HttpGet("check-authentication")]
        [EnableRateLimiting("auth")]
        public async Task<ActionResult> CheckAuthentication()
        {
            if (!ValidatePassword())
                return Unauthorized();

            return Ok();
        }

        [HttpPost("update-server-settings")]
        public async Task<ActionResult<ServerSettings>> UpdateServerSettings(ServerSettings serverSettings)
        {
            if (!ValidatePassword())
                return Unauthorized();

            if (serverSettings == null)
                return BadRequest();

            var result = await _settingsItemRepository.SaveServerSettings(serverSettings);
            if (result == null)
                return BadRequest();

            await _serverCache.ServerSettings.UpdateAsync(result);

            return Ok(result);
        }

        [HttpGet("set-custom-tokens-query")]
        public async Task<ActionResult> SetCustomTokensQuery(string? query)
        {
            if (!ValidatePassword())
                return Unauthorized();

            //await _jupiterFavoritesService.SetCustomTokensQuery(query ?? string.Empty);

            return Ok();
        }

        #endregion

        #region Sol Tokens

        [HttpGet("get-sol-tokens")]
        public async Task<ActionResult<IEnumerable<SolTokenEntity>>> GetSolTokens(bool isFrozen = false)
        {
            var result = _serverCache.SolToken.GetListByPredicate(
                solToken =>
                {
                    return
                         !solToken.SolTokenSettings.IsMarkedSPO &&
                         (!isFrozen || solToken.SolTokenSettings.IsFrozen);
                });

            return Ok(result);
        }

        [HttpPost("get-sol-tokens")]
        public async Task<ActionResult<IEnumerable<SolTokenEntity>>> GetSolTokens(SolTokenFilter filter)
        {
            var result = _serverCache.SolToken.GetFilteredSolTokens(filter);

            return Ok(result);
        }

        [HttpPost("update-sol-token-settings")]
        public async Task<ActionResult<SolTokenSettingsEntity>> UpdateSolTokenSettings(SolTokenSettingsEntity solTokenSettings)
        {
            if (!ValidatePassword())
                return Unauthorized();

            if (!(solTokenSettings?.Key?.IsValid() ?? false))
                return BadRequest();

            var result = await _solTokenSettingsRepository.CreateOrUpdate(solTokenSettings);
            if (result == null)
                return BadRequest();

            await _serverCache.SolToken.UpdateSolTokenSettingsAsync(result);

            return Ok(result);
        }

        //[HttpDelete("delete-sol-token")]
        //public async Task<ActionResult> DeleteSolToken(string address, string? pwd = null)
        //{
        //    if (!ValidatePassword(pwd))
        //        return Unauthorized();

        //    if (string.IsNullOrWhiteSpace(address))
        //        return BadRequest();

        //    var result = await _solTokenRepository.DeleteWithAllDependencies(address);
        //    if (result)
        //        await _serverCache.SolToken.DeleteAsync(address);

        //    return result ? Ok() : BadRequest();
        //}

        [HttpGet("swap-tokens")]
        public async Task<ActionResult> SwapTokens(string fromAddress, string toAddress, decimal quantityDecimal)
        {
            if (!ValidatePassword())
                return Unauthorized();

            var result = await _jupiterClientService.SwapTokens(
                fromAddress,
                toAddress,
                quantityDecimal,
                swapMode: SwapMode.Manual);

            return result != null ? Ok(result) : BadRequest();
        }

        #endregion
    }
}