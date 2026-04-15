using static System.Net.WebRequestMethods;

namespace TradingCoins.Application.Configuration
{
    public class JupiterOptions
    {
        public string BaseJupiterUrl { get; set; } = string.Empty;

        public string BaseQuickNodeUrl { get; set; } = string.Empty;

        public int PeriodMS { get; set; }

        public string GetSearchUrl()
        {
            return $"{BaseJupiterUrl}/tokens/v2/search";
        }

        public string GetCategoryUrl()
        {
            return $"{BaseJupiterUrl}/tokens/v2/";
        }

        public string GetSwapUrl()
        {
            if (!string.IsNullOrWhiteSpace(BaseQuickNodeUrl))
                return $"{BaseQuickNodeUrl}/";

            return $"{BaseJupiterUrl}/swap/v1/";
        }
    }
}