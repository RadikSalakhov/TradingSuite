using TradingCoins.Shared.Data;

namespace TradingCoins.Application.Abstraction.GeneralHistoryServices
{
    public interface IGeneralHistoryService
    {
        Task Process();

        Task<IEnumerable<HistoryResponseEntry>> GetHistoryEntries(HistoryRequestEntry request);
    }
}