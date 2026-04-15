namespace TradingCoins.Application.Abstraction.CoinGeckoServices
{
    public interface ICoinGeckoPricesService
    {
        decimal TrxPriceUSD { get; }

        Task Process();
    }
}