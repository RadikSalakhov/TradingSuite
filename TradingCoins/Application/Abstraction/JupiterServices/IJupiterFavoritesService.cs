namespace TradingCoins.Application.Abstraction.JupiterServices
{
    public interface IJupiterFavoritesService
    {
        Task<bool> Process();

        Task SetCoinGeckoTokens(IEnumerable<string> tokensAddresses);

        Task SetTradingCoinsTokens(IEnumerable<string> tokensAddresses);
    }
}