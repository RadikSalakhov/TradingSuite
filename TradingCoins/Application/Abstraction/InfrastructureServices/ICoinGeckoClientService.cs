using TradingCoins.Shared.Entities;

namespace TradingCoins.Application.Abstraction.InfrastructureServices
{
    public interface ICoinGeckoClientService
    {
        Task<decimal?> GetTokenPriceUSD(string tokenAddress);

        Task<IEnumerable<SolTokenInfoEntity>> GetTrendingTokensInfos();

        Task<IEnumerable<SolTokenInfoEntity>> GetTopTokensInfos();

        Task<IEnumerable<SolTokenInfoEntity>> GetNewTokensInfos();
    }
}