using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;

namespace TradingCoins.Application.Abstraction
{
    public interface ISolnetClientService
    {
        ulong LastValidBlockHeight { get; }

        ulong LastSlot { get; }

        string GetPublicKey();

        Task<decimal> GetSolBalanceAsync(string? publicKey = null);

        Task<bool> IsWalletValid(string publicKey);

        Task RefreshLastValidBlockHeightAsync();

        Task RefreshLastSlotAsync();

        Task<string> GetAccountInfoAsync(string publicKey);

        Task<Dictionary<string, SolTokenEntity>> GetTokensDictAsync(string? publicKey = null, IEnumerable<string>? ignoreTokensAddresses = null);

        Task<IEnumerable<SolTokenEntity>> GetTokensAsync(string? publicKey = null, IEnumerable<string>? ignoreTokensAddresses = null);

        //Task<SolTokenEntity?> GetTokenDetailsAsync(string address);

        byte[] SignTransaction(byte[] bytes);

        Task<SendTransactionResult> SendTransactionAsync(byte[] bytes, bool skipPreflight = false);

        Task TryProcessSolTransactionAsync(SolTransactionEntity solTransaction);

        Task<string> GetLastSignature(string address);

        Task<IEnumerable<string>> GetSignatures(string address, ulong limit, string? before = null);

        Task<int> GetTokenAccountsAmountByOwner(string owner);

        Task<SolTransactionHistoryEntity?> GetTransactionHistory(string signature);

        Task<SolTransactionSummary?> GetTransactionSummary(string signature);

        Task<SolTransactionDetails?> GetTransactionDetails(string signature);
    }
}