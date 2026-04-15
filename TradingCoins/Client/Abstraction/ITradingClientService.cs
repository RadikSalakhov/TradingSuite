using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Settings;

namespace TradingCoins.Client.Abstraction
{
    public interface ITradingClientService
    {
        Task<bool> CheckAuthentication();

        Task<bool> UpdateServerSettings(ServerSettings serverSettings);

        Task<bool> SetCustomTokensQuery(string address, string? pwd = null);

        Task<bool> UpdateSolTokenSettings(SolTokenSettingsEntity solTokenSettings);

        Task<bool> SwapTokens(string fromAddress, string toAddress, decimal amount);
    }
}