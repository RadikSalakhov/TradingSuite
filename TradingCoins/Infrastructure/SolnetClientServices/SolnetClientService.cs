using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Solnet.Extensions;
using Solnet.Programs;
using Solnet.Programs.Utilities;
using Solnet.Rpc;
using Solnet.Rpc.Models;
using Solnet.Rpc.Types;
using Solnet.Rpc.Utilities;
using Solnet.Wallet;
using System.Security.Principal;
using TradingCoins.Application.Abstraction;
using TradingCoins.Application.Configuration;
using TradingCoins.Shared;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Infrastructure.SolnetClientServices
{
    public class SolnetClientService : ISolnetClientService
    {
        private class SolTokenDTO
        {
            public string Mint { get; }

            public int DecimalPlaces { get; }

            public ulong PreBalance { get; }

            public ulong PostBalance { get; }

            public SolTokenDTO(string mint, int decimalPlaces, ulong preBalance, ulong postBalance)
            {
                Mint = mint;
                DecimalPlaces = decimalPlaces;
                PreBalance = preBalance;
                PostBalance = postBalance;
            }
        }

        private readonly ILogger<SolnetClientService> _logger;

        private readonly IServiceProvider _serviceProvider;

        private readonly ICacheService _serverCache;

        private readonly SolnetOptions _solnetOptions;

        private readonly IRpcClient _rpcClient;

        public ulong LastValidBlockHeight { get; private set; }

        public ulong LastSlot { get; private set; }

        public SolnetClientService(
            ILogger<SolnetClientService> logger,
            IServiceProvider serviceProvider,
            ICacheService serverCache,
            IConfiguration configuration,
            IOptions<SolnetOptions> solnetOptions)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _serverCache = serverCache;
            _solnetOptions = solnetOptions.Value;

            if (!string.IsNullOrWhiteSpace(_solnetOptions.QuickNodeHttpProvider))
            {
                _rpcClient = ClientFactory.GetClient(_solnetOptions.QuickNodeHttpProvider);

                _logger.LogInformation("RPC Client: QUICK NODE");
            }
            else
            {
                _rpcClient = ClientFactory.GetClient(Cluster.MainNet);

                _logger.LogInformation("RPC Client: MAIN NET");
            }
        }

        public string GetPublicKey()
        {
            var wallet = new Wallet(_solnetOptions.GetMnemonic());
            return wallet.Account.PublicKey.Key;
        }

        public async Task<decimal> GetSolBalanceAsync(string? publicKey)
        {
            if (string.IsNullOrWhiteSpace(publicKey))
            {
                var wallet = new Wallet(_solnetOptions.GetMnemonic());
                publicKey = wallet.Account.PublicKey;
            }

            var getBalanceResponse = await _rpcClient.GetBalanceAsync(publicKey);

            return getBalanceResponse != null && getBalanceResponse.WasSuccessful
                ? SolHelper.ConvertToSol(getBalanceResponse.Result.Value)
                : 0M;
        }

        public async Task<bool> IsWalletValid(string publicKey)
        {
            try
            {
                var getBalanceResponse = await _rpcClient.GetBalanceAsync(publicKey);

                return getBalanceResponse != null && getBalanceResponse.WasSuccessful;
            }
            catch
            {
                return false;
            }
        }

        public async Task RefreshLastValidBlockHeightAsync()
        {
            var latestBlockHashResponse = await _rpcClient.GetLatestBlockHashAsync();
            if (latestBlockHashResponse == null || !latestBlockHashResponse.WasSuccessful)
                return;

            var lastValidBlockHeight = latestBlockHashResponse.Result?.Value?.LastValidBlockHeight ?? 0;
            if (lastValidBlockHeight > 0)
                LastValidBlockHeight = lastValidBlockHeight;
        }

        public async Task RefreshLastSlotAsync()
        {
            var slotResposne = await _rpcClient.GetSlotAsync();
            if (slotResposne == null || !slotResposne.WasSuccessful)
                return;

            if (slotResposne.Result > 0)
                LastSlot = slotResposne.Result;
        }

        public async Task<string> GetAccountInfoAsync(string publicKey)
        {
            var result = await _rpcClient.GetAccountInfoAsync(publicKey);

            return result?.Result?.Value?.Owner ?? string.Empty;
        }

        public async Task<Dictionary<string, SolTokenEntity>> GetTokensDictAsync(string? publicKey, IEnumerable<string>? ignoreTokensAddresses)
        {
            var targetDict = new Dictionary<string, SolTokenEntity>();

            var sourceTokens = await GetTokensAsync(publicKey, ignoreTokensAddresses);
            if (!sourceTokens.Any())
                return targetDict;

            foreach (var sourceToken in sourceTokens)
            {
                if (string.IsNullOrWhiteSpace(sourceToken.Address))
                    continue;

                if (targetDict.ContainsKey(sourceToken.Address))
                    continue;

                targetDict.Add(sourceToken.Address, sourceToken);
            }

            return targetDict;
        }

        public async Task<IEnumerable<SolTokenEntity>> GetTokensAsync(string? publicKey, IEnumerable<string>? ignoreTokensAddresses)
        {
            var resultTokens = new List<SolTokenEntity>();

            if (string.IsNullOrWhiteSpace(publicKey))
            {
                var wallet = new Wallet(_solnetOptions.GetMnemonic());
                publicKey = wallet.Account.PublicKey;
            }

            var tokenMintResolver = new TokenMintResolver();
            var account = new PublicKey(publicKey);

            var balancesDict = new Dictionary<string, TokenWalletBalance>();

            //Load SPL-Tokens
            await loadBalances(publicKey, false, balancesDict);

            //Load Tokens-2022
            await loadBalances(publicKey, true, balancesDict);

            foreach (var balance in balancesDict.Values)
            {
                if (balance.TokenMint == GeneralConstants.SOL_TOKEN_ADDRESS)
                    continue;

                if (ignoreTokensAddresses != null && ignoreTokensAddresses.Contains(balance.TokenMint))
                    continue;

                var token = new SolTokenEntity
                {
                    Address = balance.TokenMint,
                    QuantityRaw = balance.QuantityRaw,
                    DecimalPlaces = balance.DecimalPlaces
                };

                resultTokens.Add(token);
            }

            return resultTokens;
        }

        //public async Task<SolTokenEntity?> GetTokenDetailsAsync(string address)
        //{
        //    if (string.IsNullOrWhiteSpace(address))
        //        return null;

        //    var response = await _rpcClient.GetTokenMintInfoAsync(address);
        //    if (response == null || !response.WasSuccessful)
        //        return null;

        //    var tokenDetails = response.Result?.Value?.Data?.Parsed?.Info;
        //    if (tokenDetails == null)
        //        return null;

        //    return new SolTokenEntity
        //    {
        //        Address = address,
        //        DecimalPlaces = tokenDetails.Decimals,
        //        IsInitialized = tokenDetails.IsInitialized,
        //        Supply = tokenDetails.SupplyUlong,
        //        FreezeAuthority = tokenDetails.FreezeAuthority,
        //        MintAuthority = tokenDetails.MintAuthority
        //    };
        //}

        public byte[] SignTransaction(byte[] sourceBytes)
        {
            if (sourceBytes == null || sourceBytes.Length == 0)
                return [];

            var wallet = new Wallet(_solnetOptions.GetMnemonic());

            var signatureBytes = wallet.Account.Sign(sourceBytes);

            var signaturesLength = ShortVectorEncoding.EncodeLength(1);

            using var buffer = new MemoryStream(signaturesLength.Length + signatureBytes.Length + sourceBytes.Length);

            buffer.Write(signaturesLength);
            buffer.Write(signatureBytes);
            buffer.Write(sourceBytes);
            buffer.Flush();

            return buffer.ToArray();
        }

        public async Task<SendTransactionResult> SendTransactionAsync(byte[] bytes, bool skipPreflight)
        {
            if (bytes == null || bytes.Length == 0)
                return SendTransactionResult.ERROR;

            var response = await _rpcClient.SendTransactionAsync(bytes, skipPreflight: skipPreflight, commitment: Commitment.Confirmed);
            if (response == null)
                return SendTransactionResult.ERROR;
            if (!response.WasSuccessful)
            {
                var error = response.ErrorData?.Error;
                if (error != null)
                {
                    if (error.Type == TransactionErrorType.AlreadyProcessed)
                        return SendTransactionResult.ALREADY_PROCESSED;
                    else
                        return new SendTransactionResult(string.Empty, getErrorDescription(error));
                }

                if (!string.IsNullOrWhiteSpace(response.Reason))
                    return new SendTransactionResult(string.Empty, response.Reason);

                return SendTransactionResult.ERROR;
            }

            return new SendTransactionResult(response.Result);
        }

        public async Task TryProcessSolTransactionAsync(SolTransactionEntity solTransaction)
        {
            if (solTransaction == null || string.IsNullOrWhiteSpace(solTransaction.Signature))
                return;

            if (solTransaction.WasProcessed())
                return;

            var isTransactionExpired = solTransaction.IsExpired(LastValidBlockHeight, useExtraBlocks: true);

            var response = await _rpcClient.GetTransactionAsync(solTransaction.Signature);
            if (response == null || !response.WasSuccessful)
            {
                solTransaction.SolTransactionError = isTransactionExpired
                    ? SendTransactionResult.EXPIRED.ErrorCode
                    : SendTransactionResult.EMPTY_TRANSACTION.ErrorCode;

                if (isTransactionExpired)
                    solTransaction.SolTransactionStatus = SolTransactionStatus.Failed;

                return;
            }

            var meta = response.Result?.Meta;
            if (meta == null)
            {
                solTransaction.SolTransactionError = "Response 'Meta' is empty";

                if (isTransactionExpired)
                    solTransaction.SolTransactionStatus = SolTransactionStatus.Failed;

                return;
            }

            if (meta.Error != null)
            {
                solTransaction.SolTransactionError = getErrorDescription(meta.Error);

                if (isTransactionExpired)
                    solTransaction.SolTransactionStatus = SolTransactionStatus.Failed;

                return;
            }

            fillBalances(solTransaction, meta);

            solTransaction.SolTransactionError = string.Empty;
            solTransaction.SolTransactionStatus = SolTransactionStatus.Successed;
        }

        public async Task<string> GetLastSignature(string address)
        {
            var result = await _rpcClient.GetSignaturesForAddressAsync(address, limit: 1);
            if (result == null || !result.WasSuccessful || result.Result == null)
                return string.Empty;

            return result.Result
                .Where(v => v.Error == null)
                .Select(v => v.Signature)
                .FirstOrDefault() ?? string.Empty;
        }

        public async Task<IEnumerable<string>> GetSignatures(string address, ulong limit, string? before)
        {
            if (string.IsNullOrWhiteSpace(before))
                before = null;

            var result = await _rpcClient.GetSignaturesForAddressAsync(address, limit: limit, before: before);
            if (result == null || !result.WasSuccessful || result.Result == null)
                return [];

            return result.Result
                .Where(v => v.Error == null)
                .Select(v => v.Signature) ?? [];
        }

        public async Task<int> GetTokenAccountsAmountByOwner(string owner)
        {
            if (string.IsNullOrWhiteSpace(owner))
                return 0;

            var result = await _rpcClient.GetTokenAccountsByOwnerAsync(owner, tokenProgramId: TokenProgram.ProgramIdKey);
            if (result == null || !result.WasSuccessful)
                return 0;

            var tokenAcounts = result.Result?.Value ?? new List<TokenAccount>();

            var counter = 0;
            foreach (var tokenAccount in tokenAcounts)
            {
                var amount = tokenAccount.Account?.Data?.Parsed?.Info?.TokenAmount?.AmountUlong ?? 0;
                if (amount > 0)
                    counter++;
            }

            return counter;
        }

        public async Task<SolTransactionHistoryEntity?> GetTransactionHistory(string signature)
        {
            var transactionHistory = await getTransactionHistoryInternal(signature);
            if (transactionHistory != null)
                transactionHistory.CalculateSolDiffRaw();

            return transactionHistory;
        }

        public async Task<SolTransactionSummary?> GetTransactionSummary(string signature)
        {
            var requestResult = await _rpcClient.GetTransactionAsync(signature);
            if (requestResult == null || requestResult.Result == null || !requestResult.WasSuccessful)
                return null;

            var meta = requestResult.Result.Meta;
            if (meta == null || meta.Error != null)
                return null;

            if (meta.PreBalances == null || meta.PreBalances.Length == 0)
                return null;

            if (meta.PostBalances == null || meta.PostBalances.Length == 0)
                return null;

            var transactionMessage = requestResult.Result.Transaction?.Message;
            if (transactionMessage == null || transactionMessage.AccountKeys == null || transactionMessage.AccountKeys.Length == 0)
                return null;

            var accountKey = transactionMessage.AccountKeys[0];
            if (string.IsNullOrWhiteSpace(accountKey))
                return null;

            //var transactionSummaries = getTransactionSummaryByTokenAddress(meta, signature, GeneralConstants.SOL_TOKEN_ADDRESS);
            //if (transactionSummaries == null || !transactionSummaries.Any())
            //    return null;

            var preBalanceSolRaw = meta.PreBalances[0];
            var postBalanceSolRaw = meta.PostBalances[0];

            var result = SolTransactionSummary.Create(signature, requestResult.Result.Slot);
            result.PreBalance = TradingUtilities.ConvertRawToDecimalSol(preBalanceSolRaw);
            result.PostBalance = TradingUtilities.ConvertRawToDecimalSol(postBalanceSolRaw);
            result.Owner = accountKey;
            result.Mint = GeneralConstants.SOL_TOKEN_ADDRESS;

            return result;
        }

        public async Task<SolTransactionDetails?> GetTransactionDetails(string signature)
        {
            var requestResult = await _rpcClient.GetTransactionAsync(signature);
            if (requestResult == null || requestResult.Result == null || !requestResult.WasSuccessful)
                return null;

            var meta = requestResult.Result.Meta;
            if (meta == null || meta.Error != null)
                return null;

            if (meta.PreBalances == null || meta.PreBalances.Length == 0)
                return null;

            if (meta.PostBalances == null || meta.PostBalances.Length == 0)
                return null;

            if (meta.PreTokenBalances == null || meta.PreTokenBalances.Length == 0)
                return null;

            if (meta.PostTokenBalances == null || meta.PostTokenBalances.Length == 0)
                return null;

            var transactionMessage = requestResult.Result.Transaction?.Message;
            if (transactionMessage == null || transactionMessage.AccountKeys == null || transactionMessage.AccountKeys.Length == 0)
                return null;

            var tokenBalanceInfo = meta.PostTokenBalances[0];
            if (tokenBalanceInfo == null)
                return null;

            var owner = tokenBalanceInfo.Owner;
            if (string.IsNullOrWhiteSpace(owner))
                return null;

            var accountKeys = requestResult.Result.Transaction?.Message?.AccountKeys?.ToList();
            if (accountKeys == null)
                return null;

            var accountIndex = accountKeys.IndexOf(owner);
            if (accountIndex < 0 || accountIndex >= meta.PreBalances.Length || accountIndex >= meta.PostBalances.Length)
                return null;

            //var accountKey = transactionMessage.AccountKeys[0];
            //if (string.IsNullOrWhiteSpace(accountKey))
            //    return null;

            var preBalanceSolRaw = meta.PreBalances[accountIndex];
            var postBalanceSolRaw = meta.PostBalances[accountIndex];

            var result = SolTransactionDetails.Create(signature, requestResult.Result.Slot);
            result.PreBalance = TradingUtilities.ConvertRawToDecimalSol(preBalanceSolRaw);
            result.PostBalance = TradingUtilities.ConvertRawToDecimalSol(postBalanceSolRaw);
            result.Owner = owner;
            result.Mint = GeneralConstants.SOL_TOKEN_ADDRESS;

            return result;
        }

        private async Task loadBalances(string publicKey, bool loadToken2022, Dictionary<string, TokenWalletBalance> balancesDict)
        {
            var tokenMintResolver = new TokenMintResolver();
            var account = new PublicKey(publicKey);

            var tokenWallet = await TokenWallet.LoadAsync(_rpcClient, tokenMintResolver, account, loadToken2022: loadToken2022);
            var balances = tokenWallet.Balances();
            if (balances == null)
                return;

            foreach (var balance in balances)
            {
                if (!balancesDict.ContainsKey(balance.TokenMint))
                    balancesDict.Add(balance.TokenMint, balance);
            }
        }

        private string getErrorDescription(TransactionError error)
        {
            if (error == null)
                return string.Empty;

            return error.InstructionError != null
                ? $"{error.Type}:{error.InstructionError.Type}"
            : $"{error.Type}";
        }

        private async Task<SolTransactionHistoryEntity?> getTransactionHistoryInternal(string signature)
        {
            var requestResult = await _rpcClient.GetTransactionAsync(signature);
            if (requestResult == null || requestResult.Result == null || !requestResult.WasSuccessful)
                return null;

            if (!requestResult.Result.BlockTime.HasValue)
                return null;

            var transactionHistory = SolTransactionHistoryEntity.Create(signature);
            transactionHistory.Status = SolTransactionHistoryStatus.Failed;
            transactionHistory.Slot = requestResult.Result.Slot;
            transactionHistory.BlockTime = DateTimeOffset.FromUnixTimeSeconds(requestResult.Result.BlockTime.Value).UtcDateTime;

            var meta = requestResult.Result.Meta;
            if (meta == null || meta.Error != null)
                return transactionHistory;

            var publicKey = new Wallet(_solnetOptions.GetMnemonic()).Account?.PublicKey?.Key;
            if (string.IsNullOrWhiteSpace(publicKey))
                return transactionHistory;

            if (meta.PreBalances == null || meta.PostBalances == null)
                return transactionHistory;

            var accountKeys = requestResult.Result.Transaction?.Message?.AccountKeys?.ToList();
            if (accountKeys == null)
                return transactionHistory;

            var accountIndex = accountKeys.IndexOf(publicKey);
            if (accountIndex < 0 || accountIndex >= meta.PreBalances.Length || accountIndex >= meta.PostBalances.Length)
                return transactionHistory;

            //Set 'Successed' even in case of no 'SOL' changes
            transactionHistory.Status = SolTransactionHistoryStatus.Successed;

            var solPreBalance = meta.PreBalances[accountIndex];
            var solPostBalance = meta.PostBalances[accountIndex];

            if (solPostBalance < solPreBalance)
            {
                transactionHistory.InputAddress = GeneralConstants.SOL_TOKEN_ADDRESS;
                transactionHistory.InputDecimalPlaces = GeneralConstants.SOL_DECIMAL_PLACES;
                transactionHistory.InputPreBalanceRaw = solPreBalance;
                transactionHistory.InputPostBalanceRaw = solPostBalance;
            }
            else if (solPostBalance > solPreBalance)
            {
                transactionHistory.OutputAddress = GeneralConstants.SOL_TOKEN_ADDRESS;
                transactionHistory.OutputDecimalPlaces = GeneralConstants.SOL_DECIMAL_PLACES;
                transactionHistory.OutputPreBalanceRaw = solPreBalance;
                transactionHistory.OutputPostBalanceRaw = solPostBalance;
            }

            if (meta.PreTokenBalances == null || meta.PreTokenBalances.Length == 0)
                return transactionHistory;

            if (meta.PostTokenBalances == null || meta.PostTokenBalances.Length == 0)
                return transactionHistory;

            var solTokenDTOs = getSolTokenDTO(meta, publicKey);
            if (solTokenDTOs == null)
                return transactionHistory;

            if (solTokenDTOs.Count() == 1)
            {
                var solTokenDTO = solTokenDTOs.First();
                if (solPostBalance < solPreBalance)
                {
                    transactionHistory.OutputAddress = solTokenDTO.Mint;
                    transactionHistory.OutputDecimalPlaces = solTokenDTO.DecimalPlaces;
                    transactionHistory.OutputPreBalanceRaw = solTokenDTO.PreBalance;
                    transactionHistory.OutputPostBalanceRaw = solTokenDTO.PostBalance;
                }
                else if (solPostBalance > solPreBalance)
                {
                    transactionHistory.InputAddress = solTokenDTO.Mint;
                    transactionHistory.InputDecimalPlaces = solTokenDTO.DecimalPlaces;
                    transactionHistory.InputPreBalanceRaw = solTokenDTO.PreBalance;
                    transactionHistory.InputPostBalanceRaw = solTokenDTO.PostBalance;
                }
                else
                {
                    if (solTokenDTO.PostBalance < solTokenDTO.PreBalance)
                    {
                        transactionHistory.InputAddress = solTokenDTO.Mint;
                        transactionHistory.InputDecimalPlaces = solTokenDTO.DecimalPlaces;
                        transactionHistory.InputPreBalanceRaw = solTokenDTO.PreBalance;
                        transactionHistory.InputPostBalanceRaw = solTokenDTO.PostBalance;
                    }
                    else if (solTokenDTO.PostBalance > solTokenDTO.PreBalance)
                    {
                        transactionHistory.OutputAddress = solTokenDTO.Mint;
                        transactionHistory.OutputDecimalPlaces = solTokenDTO.DecimalPlaces;
                        transactionHistory.OutputPreBalanceRaw = solTokenDTO.PreBalance;
                        transactionHistory.OutputPostBalanceRaw = solTokenDTO.PostBalance;
                    }

                    return transactionHistory;
                }
            }
            else
                return transactionHistory;

            //else if (solTokenDTOs.Count() == 2)
            //{
            //    SolTokenDTO? solTokenInput = null;
            //    SolTokenDTO? solTokenOutput = null;

            //    {
            //        var solTokenA = solTokenDTOs.ElementAt(0);
            //        var solTokenB = solTokenDTOs.ElementAt(1);

            //        if (solTokenA.PostBalance < solTokenA.PreBalance)
            //            solTokenInput = solTokenA;
            //        else if (solTokenA.PostBalance > solTokenA.PreBalance)
            //            solTokenOutput = solTokenA;

            //        if (solTokenB.PostBalance < solTokenB.PreBalance)
            //            solTokenInput = solTokenB;
            //        else if (solTokenB.PostBalance > solTokenB.PreBalance)
            //            solTokenOutput = solTokenB;
            //    }

            //    if (solTokenInput != null && solTokenOutput != null)
            //    {
            //        transactionHistory.InputAddress = solTokenInput.Mint;
            //        transactionHistory.InputDecimalPlaces = solTokenInput.DecimalPlaces;
            //        transactionHistory.InputPreBalanceRaw = solTokenInput.PreBalance;
            //        transactionHistory.InputPostBalanceRaw = solTokenInput.PostBalance;

            //        transactionHistory.OutputAddress = solTokenOutput.Mint;
            //        transactionHistory.OutputDecimalPlaces = solTokenOutput.DecimalPlaces;
            //        transactionHistory.OutputPreBalanceRaw = solTokenOutput.PreBalance;
            //        transactionHistory.OutputPostBalanceRaw = solTokenOutput.PostBalance;
            //    }
            //}

            //Set 'Fee' only if there is actual swap
            transactionHistory.SolFeeRaw = meta.Fee;

            transactionHistory.Status = SolTransactionHistoryStatus.SuccessedSwap;

            return transactionHistory;
        }

        private IEnumerable<SolTokenDTO> getSolTokenDTO(TransactionMeta meta, string owner)
        {
            if (meta == null || string.IsNullOrWhiteSpace(owner))
                return [];

            var preTokenBalanceInfos = meta.PreTokenBalances.Where(v => v.Owner == owner).ToList();
            var postTokenBalanceInfos = meta.PostTokenBalances.Where(v => v.Owner == owner).ToList();

            var mints = preTokenBalanceInfos.Select(v => v.Mint).Union(postTokenBalanceInfos.Select(v => v.Mint)).Distinct();

            var pairsDict = new Dictionary<string, TokenBalanceInfo[]>();

            foreach (var preBalance in preTokenBalanceInfos)
            {
                if (!pairsDict.TryGetValue(preBalance.Mint, out TokenBalanceInfo[]? array))
                {
                    array = new TokenBalanceInfo[2];
                    pairsDict.Add(preBalance.Mint, array);
                }

                array[0] = preBalance;
            }

            foreach (var postBalance in postTokenBalanceInfos)
            {
                if (!pairsDict.TryGetValue(postBalance.Mint, out TokenBalanceInfo[]? array))
                {
                    array = new TokenBalanceInfo[2];
                    pairsDict.Add(postBalance.Mint, array);
                }

                array[1] = postBalance;
            }

            var ignoreTokens = GeneralConstants.GetTokensIgnoredInTransaction();

            var solTokenDTOs = new List<SolTokenDTO>();

            foreach (var pair in pairsDict)
            {
                if (ignoreTokens.Contains(pair.Key))
                    continue;

                var solTokenDTO = getSolTokenDTO(pair.Value[0], pair.Value[1]);
                if (solTokenDTO != null && solTokenDTO.PreBalance != solTokenDTO.PostBalance)
                    solTokenDTOs.Add(solTokenDTO);
            }

            return solTokenDTOs;
        }

        private SolTokenDTO? getSolTokenDTO(TokenBalanceInfo? preTokenBalanceInfo, TokenBalanceInfo? postTokenBalanceInfo)
        {
            string mint;
            int decimalPlaces;
            if (preTokenBalanceInfo != null && postTokenBalanceInfo != null)
            {
                if (preTokenBalanceInfo.Mint != postTokenBalanceInfo.Mint)
                    return null;

                var preTokenDecimalPlaces = preTokenBalanceInfo.UiTokenAmount?.Decimals;
                var postTokenDecimalPlaces = postTokenBalanceInfo.UiTokenAmount?.Decimals;

                if (!preTokenDecimalPlaces.HasValue || !postTokenDecimalPlaces.HasValue || preTokenDecimalPlaces.Value != postTokenDecimalPlaces.Value)
                    return null;

                mint = preTokenBalanceInfo.Mint;
                decimalPlaces = preTokenDecimalPlaces.Value;
            }
            else if (preTokenBalanceInfo != null)
            {
                var preTokenDecimalPlaces = preTokenBalanceInfo.UiTokenAmount?.Decimals;
                if (!preTokenDecimalPlaces.HasValue)
                    return null;

                mint = preTokenBalanceInfo.Mint;
                decimalPlaces = preTokenDecimalPlaces.Value;
            }
            else if (postTokenBalanceInfo != null)
            {
                var postTokenDecimalPlaces = postTokenBalanceInfo.UiTokenAmount?.Decimals;
                if (!postTokenDecimalPlaces.HasValue)
                    return null;

                mint = postTokenBalanceInfo.Mint;
                decimalPlaces = postTokenDecimalPlaces.Value;
            }
            else
                return null;

            if (string.IsNullOrWhiteSpace(mint) || mint == GeneralConstants.SOL_TOKEN_ADDRESS)
                return null;

            var preBalance = preTokenBalanceInfo?.UiTokenAmount?.AmountUlong ?? 0;
            var postBalance = postTokenBalanceInfo?.UiTokenAmount?.AmountUlong ?? 0;

            return new SolTokenDTO(mint, decimalPlaces, preBalance, postBalance);
        }

        private void fillBalances(SolTransactionEntity solTransaction, TransactionMeta meta)
        {
            if (solTransaction == null || meta == null)
                return;

            if (meta.PreBalances == null || meta.PreBalances.Length == 0)
                return;

            if (meta.PostBalances == null || meta.PostBalances.Length == 0)
                return;

            if (meta.PreTokenBalances == null || meta.PreTokenBalances.Length == 0)
                return;

            if (meta.PostTokenBalances == null || meta.PostTokenBalances.Length == 0)
                return;

            var solPreBalance = meta.PreBalances[0];
            var solPostBalance = meta.PostBalances[0];

            var publicKey = new Wallet(_solnetOptions.GetMnemonic()).Account?.PublicKey?.Key;
            if (string.IsNullOrWhiteSpace(publicKey))
                return;

            var preTokenBalanceInfo = meta.PreTokenBalances.Where(v => v.Owner == publicKey).FirstOrDefault();
            var postTokenBalanceInfo = meta.PostTokenBalances.Where(v => v.Owner == publicKey).FirstOrDefault();

            var preTokenDecimalPlaces = preTokenBalanceInfo?.UiTokenAmount?.Decimals;
            var postTokenDecimalPlaces = postTokenBalanceInfo?.UiTokenAmount?.Decimals;

            int decimalPlaces;
            if (preTokenDecimalPlaces.HasValue && postTokenDecimalPlaces.HasValue)
            {
                if (preTokenDecimalPlaces.Value != postTokenDecimalPlaces.Value)
                    return;

                decimalPlaces = preTokenDecimalPlaces.Value;
            }
            else if (preTokenDecimalPlaces.HasValue)
                decimalPlaces = preTokenDecimalPlaces.Value;
            else if (postTokenDecimalPlaces.HasValue)
                decimalPlaces = postTokenDecimalPlaces.Value;
            else
                return;

            var preTokenBalance = preTokenBalanceInfo?.UiTokenAmount?.AmountUlong ?? 0;
            var postTokenBalance = postTokenBalanceInfo?.UiTokenAmount?.AmountUlong ?? 0;

            var tokenAddress = solTransaction.GetTokenAddress();
            if (solTransaction.InputAddress == GeneralConstants.SOL_TOKEN_ADDRESS && solTransaction.OutputAddress == tokenAddress)
            {
                solTransaction.InputDecimalPlaces = GeneralConstants.SOL_DECIMAL_PLACES;
                solTransaction.InputPreBalanceRaw = solPreBalance;
                solTransaction.InputPostBalanceRaw = solPostBalance;

                solTransaction.OutputDecimalPlaces = decimalPlaces;
                solTransaction.OutputPreBalanceRaw = preTokenBalance;
                solTransaction.OutputPostBalanceRaw = postTokenBalance;
            }
            else if (solTransaction.InputAddress == tokenAddress && solTransaction.OutputAddress == GeneralConstants.SOL_TOKEN_ADDRESS)
            {
                solTransaction.InputDecimalPlaces = decimalPlaces;
                solTransaction.InputPreBalanceRaw = preTokenBalance;
                solTransaction.InputPostBalanceRaw = postTokenBalance;

                solTransaction.OutputDecimalPlaces = GeneralConstants.SOL_DECIMAL_PLACES;
                solTransaction.OutputPreBalanceRaw = solPreBalance;
                solTransaction.OutputPostBalanceRaw = solPostBalance;
            }

            solTransaction.SolFeeRaw = meta.Fee;

            solTransaction.CalculateSolDiffRaw();
        }

        //private IEnumerable<SolTransactionSummary> getTransactionSummaryByTokenAddress(TransactionMeta meta, string signature, string mint)
        //{
        //    if (meta == null || meta.PreTokenBalances == null || meta.PostTokenBalances == null)
        //        return [];

        //    if (string.IsNullOrWhiteSpace(signature) || string.IsNullOrWhiteSpace(mint))
        //        return [];

        //    var result = new List<SolTransactionSummary>();

        //    foreach (var preTokenBalance in meta.PreTokenBalances)
        //    {
        //        if (preTokenBalance.Mint != mint || preTokenBalance.UiTokenAmount == null)
        //            continue;

        //        var accountIndex = preTokenBalance.AccountIndex;
        //        var owner = preTokenBalance.Owner;

        //        if (string.IsNullOrWhiteSpace(owner))
        //            continue;

        //        var postTokenBalances = meta.PostTokenBalances
        //            .Where(v => v.AccountIndex == accountIndex && v.Owner == owner && v.Mint == mint).ToArray();
        //        if (postTokenBalances.Length != 1)
        //            continue;

        //        var postTokenBalance = postTokenBalances[0];
        //        if (postTokenBalance == null || postTokenBalance.UiTokenAmount == null)
        //            continue;

        //        var transactionSummary = SolTransactionSummary.Create(signature);
        //        transactionSummary.Owner = owner;
        //        transactionSummary.Mint = mint;
        //        transactionSummary.PreBalance = preTokenBalance.UiTokenAmount.AmountDecimal;
        //        transactionSummary.PostBalance = postTokenBalance.UiTokenAmount.AmountDecimal;

        //        result.Add(transactionSummary);
        //    }

        //    return result;
        //}
    }
}