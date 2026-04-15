namespace TradingCoins.Application.Abstraction.InfrastructureServices
{
    public interface ITelegramClientService
    {
        Task SendMessage(string message);

        Task EnqueueMessage(string message);

        Task ProcessMessages();
    }
}