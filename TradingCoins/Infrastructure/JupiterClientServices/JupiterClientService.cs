using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Json;
using TradingCoins.Application.Abstraction;
using TradingCoins.Application.Abstraction.InfrastructureServices;
using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Application.Configuration;
using TradingCoins.Infrastructure.JupiterClientServices.DTO;
using TradingCoins.Shared;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Keys;
using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Infrastructure.JupiterClientServices
{
    public class JupiterClientService : IJupiterClientService
    {
        private readonly ILogger<JupiterClientService> _logger;

        private readonly IServiceProvider _serviceProvider;

        private readonly ISolnetClientService _solnetClientService;

        private readonly ICacheService _serverCache;

        private readonly GeneralOptions _generalOptions;

        private readonly JupiterOptions _jupiterOptions;

        private string _lastSwapTransactionStatus;

        public string LastSwapTransactionStatus
        {
            get => _lastSwapTransactionStatus;
            set => _lastSwapTransactionStatus = $"{DateTime.UtcNow.ToString("HH:mm:ss")} | {value}";
        }

        public JupiterClientService(
            ILogger<JupiterClientService> logger,
            IServiceProvider serviceProvider,
            ISolnetClientService solnetClientService,
            ICacheService serverCache,
            IOptions<GeneralOptions> generalOptions,
            IOptions<JupiterOptions> jupiterOptions)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _solnetClientService = solnetClientService;
            _serverCache = serverCache;
            _generalOptions = generalOptions.Value;
            _jupiterOptions = jupiterOptions.Value;
        }

        public async Task<IEnumerable<SolTokenInfoEntity>> GetTokensInfo(IEnumerable<string> addresses)
        {
            if (addresses == null || !addresses.Any())
                return [];

            using HttpClient httpClient = new HttpClient { BaseAddress = new Uri(_jupiterOptions.GetSearchUrl()) };

            var searchUri = $"?query={string.Join(",", addresses)}";

            var searchResponsesDTO = await httpClient.GetFromJsonAsync<IEnumerable<JupiterSearchResposneDTO>>(searchUri);
            if (searchResponsesDTO == null)
                return [];

            var result = new List<SolTokenInfoEntity>();

            foreach (var searchResponseDTO in searchResponsesDTO)
            {
                var entity = searchResponseDTO.ToSolTokenInfoEntity();
                if (entity != null)
                    result.Add(entity);
            }

            return result;
        }

        public async Task<IEnumerable<SolTokenInfoEntity>> GetTopTokensInfos(string category, string interval)
        {
            using HttpClient httpClient = new HttpClient { BaseAddress = new Uri(_jupiterOptions.GetCategoryUrl()) };

            var categoryUri = $"{category}/{interval}";

            var searchResponsesDTO = await httpClient.GetFromJsonAsync<IEnumerable<JupiterSearchResposneDTO>>(categoryUri);
            if (searchResponsesDTO == null)
                return [];

            var result = new List<SolTokenInfoEntity>();

            foreach (var searchResponseDTO in searchResponsesDTO)
            {
                var entity = searchResponseDTO.ToSolTokenInfoEntity();
                if (entity == null)
                    continue;

                if (!entity.IsElegibleForBuying())
                    continue;

                result.Add(entity);
            }

            return result;
        }

        public async Task<SwapTokensResult> SwapTokens(
            string fromAddress, string toAddress, decimal quantityDecimal,
            decimal? minOutQuantityDecimal, decimal? maxOutQuantityDecimal, SwapMode swapMode, bool quoteOnly, object? useQuote)
        {
            if (!_generalOptions.IsProduction)
                return new SwapTokensResult(fromAddress, toAddress, _serverCache.SolToken);

            try
            {
                LastSwapTransactionStatus = string.Empty;

                if (string.IsNullOrWhiteSpace(fromAddress) || string.IsNullOrWhiteSpace(toAddress))
                    return new SwapTokensResult(fromAddress, toAddress, _serverCache.SolToken);

                var fromDecimalPlaces = getDecimalPlaces(fromAddress);
                if (!fromDecimalPlaces.HasValue)
                    return new SwapTokensResult(fromAddress, toAddress, _serverCache.SolToken);

                var quantityRaw = TradingUtilities.ConvertDecimalToRaw(quantityDecimal, fromDecimalPlaces.Value);
                if (quantityRaw <= 0)
                    return new SwapTokensResult(fromAddress, toAddress, _serverCache.SolToken);

                var toDecimalPlaces = getDecimalPlaces(toAddress);

                ulong? minOutQuantityRaw = null;
                if (minOutQuantityDecimal.HasValue)
                {
                    //var toDecimalPlaces = getDecimalPlaces(toAddress);
                    if (!toDecimalPlaces.HasValue)
                        return new SwapTokensResult(fromAddress, toAddress, _serverCache.SolToken);

                    minOutQuantityRaw = TradingUtilities.ConvertDecimalToRaw(minOutQuantityDecimal.Value, toDecimalPlaces.Value);
                    if (minOutQuantityRaw <= 0)
                        return new SwapTokensResult(fromAddress, toAddress, _serverCache.SolToken);
                }

                ulong? maxOutQuantityRaw = null;
                if (maxOutQuantityDecimal.HasValue)
                {
                    //var toDecimalPlaces = getDecimalPlaces(toAddress);
                    if (!toDecimalPlaces.HasValue)
                        return new SwapTokensResult(fromAddress, toAddress, _serverCache.SolToken);

                    maxOutQuantityRaw = TradingUtilities.ConvertDecimalToRaw(maxOutQuantityDecimal.Value, toDecimalPlaces.Value);
                    if (maxOutQuantityRaw <= 0)
                        return new SwapTokensResult(fromAddress, toAddress, _serverCache.SolToken);
                }

                var result = await swapTokens(fromAddress, toAddress, quantityRaw, minOutQuantityRaw, maxOutQuantityRaw, swapMode, quoteOnly, useQuote);

                if (result != null && result.InAmountRaw.HasValue && result.OutAmountRaw.HasValue && toDecimalPlaces.HasValue)
                {
                    result.InAmountDecimal = TradingUtilities.ConvertRawToDecimal(result.InAmountRaw.Value, fromDecimalPlaces.Value);
                    result.OutAmountDecimal = TradingUtilities.ConvertRawToDecimal(result.OutAmountRaw.Value, toDecimalPlaces.Value);
                }

                return result;
            }
            catch (Exception exp)
            {
                var message = $"ERROR by Request ({exp.Message})";

                LastSwapTransactionStatus = message;

                _logger.LogWarning(exp, message);

                return new SwapTokensResult(fromAddress, toAddress, _serverCache.SolToken);
            }
        }

        public async Task<bool> TryResendSolTransaction(SolTransactionEntity solTransaction)
        {
            if (!_generalOptions.IsProduction)
                return false;

            if (solTransaction == null || solTransaction.SolTransactionData == null)
                return false;

            var bytes = solTransaction.SolTransactionData.Bytes;

            if (bytes == null || bytes.Length == 0)
                return false;

            if (solTransaction.SolTransactionStatus != SolTransactionStatus.Created)
                return false;

            var sendTransactionResult = await _solnetClientService.SendTransactionAsync(bytes);
            if (sendTransactionResult.IsFailed())
            {
                solTransaction.SolTransactionStatus = SolTransactionStatus.Processing;
                solTransaction.SolTransactionError = sendTransactionResult.ErrorCode.ToString();
            }
            else
            {
                solTransaction.SolTransactionStatus = SolTransactionStatus.Processing;
                solTransaction.SolTransactionError = string.Empty;
            }

            solTransaction.LastSendTransactionDT = DateTime.UtcNow;

            _logger.LogDebug($"TryResendSolTransaction: {sendTransactionResult.Signature} - {sendTransactionResult.ErrorCode}");

            return true;
        }

        private async Task<SwapTokensResult> swapTokens(
            string fromAddress, string toAddress, ulong quantityRaw, ulong? minOutAmount, ulong? maxOutAmount, SwapMode swapMode, bool quoteOnly, object? useQuote)
        {
            var result = await swapTokensImpl(fromAddress, toAddress, quantityRaw, minOutAmount, maxOutAmount, swapMode, quoteOnly, useQuote);

            LastSwapTransactionStatus = result.IsSuccessful ? result.Message : $"ERROR: {result.Message}";

            _logger.LogInformation(LastSwapTransactionStatus);

            return result;
        }

        private async Task<SwapTokensResult> swapTokensImpl(
            string fromAddress, string toAddress, ulong quantityRaw, ulong? minOutAmount, ulong? maxOutAmount, SwapMode swapMode, bool quoteOnly, object? useQuote)
        {
            var result = new SwapTokensResult(fromAddress, toAddress, _serverCache.SolToken);

            if (string.IsNullOrWhiteSpace(fromAddress) || string.IsNullOrWhiteSpace(toAddress) || quantityRaw <= 0)
            {
                result.SetSwapTokensMessage("Invalid Parameters");
                return result;
            }

            var serverSettings = _serverCache.ServerSettings.Get();

            var slippageBps = serverSettings.General.GetSlippageBps(swapMode);

            using HttpClient httpClient = new HttpClient { BaseAddress = new Uri(_jupiterOptions.GetSwapUrl()) };

            JupiterQuoteResposneDTO? quoteResponseDTO = null;
            if (useQuote != null)
            {
                quoteResponseDTO = useQuote as JupiterQuoteResposneDTO;

                if (quoteResponseDTO == null)
                {
                    result.SetSwapTokensMessage("Passed parameter is NOT valid 'JupiterQuoteResposneDTO'");
                    return result;
                }
            }

            if (quoteResponseDTO == null)
            {
                var quoteUri = $"quote?inputMint={fromAddress}&outputMint={toAddress}&amount={quantityRaw}&slippageBps={slippageBps}";//&asLegacyTransaction=true

                _logger.LogInformation($"Jupiter Swap Quote: {quoteUri}");

                quoteResponseDTO = await httpClient.GetFromJsonAsync<JupiterQuoteResposneDTO>(quoteUri);
                if (quoteResponseDTO == null)
                {
                    result.SetSwapTokensMessage("Get Quote Failed");
                    return result;
                }
            }

            result.JupiterQuoteResposneDTO = quoteResponseDTO;

            result.InAmountRaw = quoteResponseDTO.GetInAmountRaw();
            result.OutAmountRaw = quoteResponseDTO.GetOutAmountRaw();

            if (quoteOnly)
                return result;

            if (minOutAmount.HasValue)
            {
                var outAmount = quoteResponseDTO.GetOutAmountRaw();
                if (!outAmount.HasValue)
                {
                    result.SetSwapTokensMessage("Quote Validation Failed: No 'outAmount'");
                    return result;
                }

                if (outAmount.Value < minOutAmount)
                {
                    result.SetSwapTokensMessage($"Quote Validation Failed: Offered Amount: {outAmount}. Expected Minimum: {minOutAmount}");
                    return result;
                }
            }

            if (maxOutAmount.HasValue)
            {
                var outAmount = quoteResponseDTO.GetOutAmountRaw();
                if (!outAmount.HasValue)
                {
                    result.SetSwapTokensMessage("Quote Validation Failed: No 'outAmount'");
                    return result;
                }

                if (outAmount.Value > maxOutAmount)
                {
                    result.SetSwapTokensMessage($"Quote Validation Failed: Offered Amount: {outAmount}. Expected Maximum: {maxOutAmount}");
                    return result;
                }
            }

            var swapRequestDTO = new JupiterSwapRequestDTO
            {
                userPublicKey = _solnetClientService.GetPublicKey(),
                quoteResponse = quoteResponseDTO,
                wrapAndUnwrapSol = true,
                dynamicComputeUnitLimit = true,
                //swapRequestDTO.prioritizationFeeLamports = SolHelper.ConvertToLamports(0.01M)
            };

            var swapResponse = await httpClient.PostAsJsonAsync($"swap", swapRequestDTO);
            if (swapResponse.StatusCode != HttpStatusCode.OK)
            {
                result.SetSwapTokensMessage("Get Request Failed");
                return result;
            }

            var swapResponseJson = await swapResponse.Content.ReadAsStringAsync();

            var swapResponseDTO = JsonConvert.DeserializeObject<JupiterSwapResponseDTO>(swapResponseJson);
            if (swapResponseDTO == null || string.IsNullOrWhiteSpace(swapResponseDTO.swapTransaction))
            {
                result.SetSwapTokensMessage("Read Response Failed");
                return result;
            }

            var swapTransactionSigned = Convert.FromBase64String(swapResponseDTO.swapTransaction);

            var swapTransaction = new byte[swapTransactionSigned.Length - 65];

            Array.Copy(swapTransactionSigned, 65, swapTransaction, 0, swapTransaction.Length);

            var bufferBytes = _solnetClientService.SignTransaction(swapTransaction);

            var lastValidBlockHeight = _solnetClientService.LastValidBlockHeight;
            if (lastValidBlockHeight <= 0)
            {
                result.SetSwapTokensMessage("Invalid LastValidBlockHeight");
                return result;
            }

            var transactionSignature = await _solnetClientService.SendTransactionAsync(bufferBytes, skipPreflight: false);
            if (!transactionSignature.IsSucceeded())
            {
                result.SetSwapTokensMessage(transactionSignature.ErrorCode);
                return result;
            }

            var solTransaction = SolTransactionEntity.Create(transactionSignature.Signature);
            solTransaction.InputAddress = fromAddress;
            solTransaction.OutputAddress = toAddress;
            solTransaction.LastValidBlockHeight = lastValidBlockHeight + 150;
            solTransaction.LastSendTransactionDT = DateTime.UtcNow;
            solTransaction.SolTransactionStatus = SolTransactionStatus.Created;
            solTransaction.SolTransactionData = SolTransactionDataEntity.Create(transactionSignature.Signature);
            solTransaction.SolTransactionData.Bytes = bufferBytes;

            return await saveSolTransaction(solTransaction, result);
        }

        private async Task<SwapTokensResult> saveSolTransaction(SolTransactionEntity? solTransaction, SwapTokensResult result)
        {
            if (solTransaction == null)
            {
                result.SetSwapTokensMessage("Save: Invalid Parameters");
                return result;
            }

            var tokenAddress = solTransaction.GetTokenAddress();
            if (string.IsNullOrWhiteSpace(tokenAddress))
            {
                result.SetSwapTokensMessage("Save: Get Token Address Failed");
                return result;
            }

            using var scope = _serviceProvider.CreateScope();

            var solTransactionRepository = scope.ServiceProvider.GetRequiredService<ISolTransactionRepositoryService>();

            solTransaction = await solTransactionRepository.CreateOrUpdateWithData(solTransaction);
            if (solTransaction == null)
            {
                result.SetSwapTokensMessage("Save: Failed");
                return result;
            }

            var solTokenRepository = scope.ServiceProvider.GetRequiredService<ISolTokenRepositoryService>();
            var solToken = await solTokenRepository.GetByKey(new SolTokenKey(tokenAddress));
            if (solToken == null)
            {
                result.SetSwapTokensMessage("Save: Load Token from DB Failed");
                return result;
            }

            solToken.LastSolTransactionSignature = solTransaction.Signature;

            await solTokenRepository.CreateOrUpdate(solToken);

            result.Transaction = solTransaction;

            result.SetSwapTokensMessage("SUCCESS");

            return result;
        }

        private int? getDecimalPlaces(string address)
        {
            if (address == GeneralConstants.SOL_TOKEN_ADDRESS)
                return GeneralConstants.SOL_DECIMAL_PLACES;

            var token = _serverCache.SolToken.GetByKey(address);
            if (token == null)
                return null;

            return token.DecimalPlaces > 0
                ? token.DecimalPlaces
                : null;
        }
    }
}