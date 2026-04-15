using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TradingCoins.Application.Abstraction.GeneralHistoryServices;
using TradingCoins.Application.Configuration;
using TradingCoins.Server.Controllers.Base;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Data;

namespace TradingCoins.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HistoryController : BaseWebApiController
    {
        private readonly ICacheService _serverCache;

        private readonly IGeneralHistoryService _generalHistoryService;

        public HistoryController(
            ICacheService serverCache,
            IOptions<GeneralOptions> generalOptions,
            IGeneralHistoryService generalHistoryService)
            : base(generalOptions)
        {
            _serverCache = serverCache;
            _generalHistoryService = generalHistoryService;
        }

        [HttpPost("get-entries")]
        public async Task<ActionResult<IEnumerable<HistoryResponseEntry>>> GetByMinutes([FromBody] HistoryRequestEntry request)
        {
            var result = await _generalHistoryService.GetHistoryEntries(request);

            return Ok(result);
        }
    }
}