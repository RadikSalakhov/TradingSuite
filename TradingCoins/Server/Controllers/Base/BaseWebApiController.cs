using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TradingCoins.Application.Configuration;

namespace TradingCoins.Server.Controllers.Base
{
    public abstract class BaseWebApiController : ControllerBase
    {
        private readonly string _apiPassword;

        protected BaseWebApiController(IOptions<GeneralOptions> generalOptions)
        {
            _apiPassword = generalOptions.Value.ApiPassword;
        }

        protected bool ValidatePassword()
        {
            var authHeader = Request.Headers["Authorization"].ToString();
            var provided = authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
                ? authHeader["Bearer ".Length..].Trim()
                : string.Empty;

            return provided == _apiPassword;
        }
    }
}