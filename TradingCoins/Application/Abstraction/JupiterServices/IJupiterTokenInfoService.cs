namespace TradingCoins.Application.Abstraction.JupiterServices
{
    public interface IJupiterTokenInfoService
    {
        decimal SolPriceUSD { get; }

        Task<bool> Process();
    }
}