using TradingCoins.Shared.Entities;

namespace TradingCoins.Application.Abstraction.InfrastructureServices
{
    public interface IRaydiumClientService
    {
        Task<SolTokenExtraDataEntity?> GetTokenExtraData(string address);
    }
}