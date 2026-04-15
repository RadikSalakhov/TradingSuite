namespace TradingCoins.Client.Abstraction
{
    public interface IClientWatchDogService
    {
        Task StartAsync();

        Task StopAsync();
    }
}