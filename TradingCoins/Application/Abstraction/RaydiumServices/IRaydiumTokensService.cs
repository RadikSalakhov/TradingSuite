namespace TradingCoins.Application.Abstraction.JupiterServices
{
    public interface IRaydiumTokensService
    {
        Task<bool> Process();
    }
}