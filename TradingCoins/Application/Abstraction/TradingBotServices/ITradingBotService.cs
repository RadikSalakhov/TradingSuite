namespace TradingCoins.Application.Abstraction.TradingBotServices
{
    public interface ITradingBotService
    {
        Task<bool> Process();
    }
}