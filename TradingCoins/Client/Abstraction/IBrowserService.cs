using System.Drawing;

namespace TradingCoins.Client.Abstraction
{
    public interface IBrowserService
    {
        Task InitializeResizeListener(object refObj);

        Task<Size> GetWindowSize();
    }
}