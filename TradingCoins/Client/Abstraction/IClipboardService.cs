namespace TradingCoins.Client.Abstraction
{
    public interface IClipboardService
    {
        Task<string> Read();

        Task Write(string value);
    }
}