using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TradingCoins.Application.Abstraction;
using TradingCoins.Application.Abstraction.RepositoryServices;
using TradingCoins.Application.Abstraction.SolnetServices;
using TradingCoins.Application.Abstraction.TransactionsAggregationServices;
using TradingCoins.Shared.Abstraction;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Application.Services.SolnetServices
{
    public class SolnetTokensService : ISolnetTokensService
    {
        private readonly ILogger<SolnetTokensService> _logger;

        private readonly IServiceProvider _serviceProvider;

        private readonly ICacheService _serverCache;

        private readonly ISolnetClientService _solnetClient;

        //private readonly ISolnetTokensDetailsService _solnetTokensDetailsService;

        private readonly ITransactionsAggregationService _transactionsAggregationService;

        public SolnetStatus Status { get; } = new SolnetStatus();

        public SolnetTokensService(
            ILogger<SolnetTokensService> logger,
            IServiceProvider serviceProvider,
            ICacheService serverCache,
            ISolnetClientService solnetClient,
            //ISolnetTokensDetailsService solnetTokensDetailsService,
            ITransactionsAggregationService transactionsAggregationService)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _serverCache = serverCache;
            _solnetClient = solnetClient;
            //_solnetTokensDetailsService = solnetTokensDetailsService;
            _transactionsAggregationService = transactionsAggregationService;
        }

        public async Task RefreshSolBalanceAsync()
        {
            Status.SolBalance = await _solnetClient.GetSolBalanceAsync();
        }

        public async Task RefreshLastValidBlockHeightAsync()
        {
            await _solnetClient.RefreshLastValidBlockHeightAsync();

            Status.LastValidBlockHeight = _solnetClient.LastValidBlockHeight;
        }

        public async Task RefreshLastSlotAsync()
        {
            await _solnetClient.RefreshLastSlotAsync();

            Status.LastSlot = _solnetClient.LastSlot;
        }

        public async Task RefreshTransactionsAmount()
        {
            using var scope = _serviceProvider.CreateScope();
            var solTransactionRepository = scope.ServiceProvider.GetRequiredService<ISolTransactionRepositoryService>();

            Status.TransactionsAmount_Created = await solTransactionRepository.GetTransactionsAmountWithStatus(SolTransactionStatus.Created);

            Status.TransactionsAmount_Processing = await solTransactionRepository.GetTransactionsAmountWithStatus(SolTransactionStatus.Processing);
        }

        public async Task ProcessTokens()
        {
            var serverSettings = _serverCache.ServerSettings.Get();

            using var scope = _serviceProvider.CreateScope();

            var solnetTokens = await _solnetClient.GetTokensAsync();
            if (!solnetTokens.Any())
                return;

            var solTokenRepository = scope.ServiceProvider.GetRequiredService<ISolTokenRepositoryService>();
            var solTokenExtraDataRepository = scope.ServiceProvider.GetRequiredService<ISolTokenExtraDataRepositoryService>();
            var solTokenSettingsRepository = scope.ServiceProvider.GetRequiredService<ISolTokenSettingsRepositoryService>();
            var solTransactionHistoryRepository = scope.ServiceProvider.GetRequiredService<ISolTransactionHistoryRepositoryService>();
            var gridPositionRepositoryService = scope.ServiceProvider.GetRequiredService<IGridPositionRepositoryService>();

            //Update DB
            var existTokensDict = new Dictionary<string, SolTokenEntity>();

            var dict = await solTokenRepository.GetAllAsDict();
            foreach (var kvp in dict)
                existTokensDict.Add(kvp.Value.Address, kvp.Value);

            foreach (var solnetToken in solnetTokens)
            {
                if (!existTokensDict.TryGetValue(solnetToken.Address, out SolTokenEntity? existToken))
                {
                    existToken = SolTokenEntity.Create(solnetToken.Address);
                    existTokensDict.Add(solnetToken.Address, existToken);
                }

                var hasChanges = existToken.CopyPropertiesFrom(solnetToken,
                    nameof(SolTokenEntity.QuantityRaw), nameof(SolTokenEntity.DecimalPlaces));

                //var solnetDetailsToken = await _solnetTokensDetailsService.GetSolTokenDetails(solnetToken.Address, expectedDecimalPlaces: solnetToken.DecimalPlaces);
                //if (solnetDetailsToken != null)
                //{
                //    if (existToken.CopyPropertiesFrom(solnetDetailsToken,
                //        nameof(SolTokenEntity.IsInitialized), nameof(SolTokenEntity.Supply), nameof(SolTokenEntity.FreezeAuthority), nameof(SolTokenEntity.MintAuthority)))
                //    {
                //        hasChanges = true;
                //    }
                //}

                if (hasChanges && existToken.DecimalPlaces > 0)
                    await solTokenRepository.CreateOrUpdate(existToken);
            }

            //Read Extra Data
            var solTokenExtraDataDict = (await solTokenExtraDataRepository.GetAll()).ToDictionary(v => v.Address, v => v);
            foreach (var solToken in existTokensDict.Values)
            {
                if (!solTokenExtraDataDict.TryGetValue(solToken.Address, out SolTokenExtraDataEntity? solTokenExtraData))
                    continue;

                solToken.SolTokenExtraData.CopyScalarPropertiesFrom(solTokenExtraData);
            }

            //Check Last Transaction
            foreach (var existToken in existTokensDict.Values)
            {
                if (string.IsNullOrWhiteSpace(existToken.LastSolTransactionSignature) || existToken.LastSolTransaction == null)
                    continue;

                if (existToken.LastSolTransaction.SolTransactionStatus == SolTransactionStatus.Successed)
                {
                    if (existToken.SuccessfulTransactionSignature == existToken.LastSolTransactionSignature)
                        continue;

                    existToken.SuccessfulTransactionSignature = existToken.LastSolTransactionSignature;

                    await solTokenRepository.CreateOrUpdate(existToken);
                }
                else if (existToken.LastSolTransaction.SolTransactionStatus == SolTransactionStatus.Failed)
                {
                    if (string.IsNullOrWhiteSpace(existToken.SuccessfulTransactionSignature))
                        continue;

                    existToken.LastSolTransactionSignature = existToken.SuccessfulTransactionSignature;
                    existToken.LastSolTransaction = null;

                    var updatedSolToken = await solTokenRepository.CreateOrUpdate(existToken);
                    if (updatedSolToken != null)
                    {
                        existToken.LastSolTransactionSignature = updatedSolToken.LastSolTransactionSignature;
                        existToken.LastSolTransaction = updatedSolToken.LastSolTransaction;
                    }
                }
            }

            //Read Grid Trading
            foreach (var solToken in existTokensDict.Values)
            {
                if (!solToken.IsGridTradingActivated())
                    continue;

                solToken.GridPositions = await gridPositionRepositoryService.GetPositionsByStatus(solToken.Address, GridPositionStatus.BuySucceeded);
            }

            //Read SollDiffRaw
            var solDiffRawDict = await solTransactionHistoryRepository.GetTransactionsSolDiffRaw();
            foreach (var solToken in existTokensDict.Values)
            {
                if (!solDiffRawDict.TryGetValue(solToken.Address, out Tuple<long, long>? tuple))
                    continue;

                solToken.SolTokenState.SpentSol = TradingUtilities.ConvertRawToDecimalSol(tuple.Item2);
                solToken.SolTokenState.EarnedSol = TradingUtilities.ConvertRawToDecimalSol(tuple.Item1);
            }

            //Read Own Transactions Amount
            var transactionsAmount1H = await solTransactionHistoryRepository.GetTransacationsAmount(forLastHours: 1);
            var transactionsAmount8H = await solTransactionHistoryRepository.GetTransacationsAmount(forLastHours: 8);

            foreach (var solToken in existTokensDict.Values)
            {
                solToken.SolTokenState.OwnTX_1H = transactionsAmount1H.TryGetValue(solToken.Address, out long ownTx_1H) ? ownTx_1H : 0;
                solToken.SolTokenState.OwnTX_8H = transactionsAmount8H.TryGetValue(solToken.Address, out long ownTx_8H) ? ownTx_8H : 0;
            }

            //Check Average Price
            foreach (var existToken in existTokensDict.Values)
            {
                if (existToken.AveragePriceDecimal != 0M)
                    continue;

                var cacheToken = _serverCache.SolToken.GetByKey(existToken.Address);
                if (cacheToken != null && cacheToken.SolTokenInfo != null)
                {
                    var priceSolDecimal = cacheToken.SolTokenInfo.GetValidatedPriceSolDecimal();
                    if (priceSolDecimal > 0)
                    {
                        existToken.AveragePriceDecimal = priceSolDecimal;

                        if (existToken.IsValid())
                            await solTokenRepository.CreateOrUpdate(existToken);
                    }
                }
            }

            //Check Favorites
            var favoritesHS = _serverCache.SolTokenInfoFavorites.GetList().Select(v => v.Address).Distinct().ToHashSet();
            if (favoritesHS.Any())
            {
                //SET
                foreach (var tokenAddress in favoritesHS)
                {
                    if (!existTokensDict.TryGetValue(tokenAddress, out SolTokenEntity? existToken))
                        continue;

                    if (existToken.SolTokenSettings.IsMarkedSPO || existToken.SolTokenSettings.IsFavorite)
                        continue;

                    var result = await solTokenSettingsRepository.UpdateProperties(existToken.SolTokenSettings.Key, v => v.SetIsFavorite(true), createMissing: true);
                    if (result != null)
                    {
                        existToken.SolTokenSettings.IsFavorite = result.IsFavorite;
                        existToken.SolTokenSettings.IsFavoriteLastDT = result.IsFavoriteLastDT;
                    }
                }

                //RESET
                foreach (var existToken in existTokensDict.Values)
                {
                    if (!existToken.SolTokenSettings.IsFavorite)
                        continue;

                    if (favoritesHS.Contains(existToken.Address))
                        continue;

                    var result = await solTokenSettingsRepository.UpdateProperties(existToken.SolTokenSettings.Key, v => v.SetIsFavorite(false));
                    if (result != null)
                        existToken.SolTokenSettings.IsFavorite = result.IsFavorite;
                }
            }

            //Update Cache
            var cacheTokensDict = _serverCache.SolToken.GetDict();

            CommonUtilities.MergeDicts(existTokensDict, cacheTokensDict,
                (source, target) =>
                {
                    target.CopyScalarPropertiesFrom(source);
                    target.CopySolTokenSettingsFrom(source);
                    target.CopySolTokenExtraDataFrom(source);
                    target.CopySolTokenPriceRangeFrom(source);
                    target.CopySolTokenStateFrom(source);
                    target.CopyLastSolTransactionFrom(source);
                    target.CopyGridPositionsFrom(source);
                });

            //Check Liquidity Compliance
            foreach (var targetToken in cacheTokensDict.Values)
            {
                if (!targetToken.IsValid())
                    continue;

                var expectedIsLiquidityCompliant = targetToken.SolTokenInfo.Liquidity <= serverSettings.Limit.LiquidityLimit;
                if (targetToken.SolTokenSettings.IsLiquidityCompliant == expectedIsLiquidityCompliant)
                    continue;

                var result = await solTokenSettingsRepository.UpdateProperties(targetToken.SolTokenSettings.Key, v => v.IsLiquidityCompliant = expectedIsLiquidityCompliant);
                if (result != null)
                    targetToken.SolTokenSettings.IsLiquidityCompliant = result.IsLiquidityCompliant;
            }

            //Calculate Indicators (important to calculate after merge; important to calculate only valid and 'TradingBotEnabled')
            var indicatorsSource = cacheTokensDict.Values.Where(v => v.IsValid() && v.SolTokenSettings.TradingBotEnabled);

            //Source
            var reduceIndicatorsSource = indicatorsSource.Select(v => v.GetReduceIndicatorRaw(serverSettings)).Where(v => v > 0M);
            var trendIndicatorsSource = indicatorsSource.Select(v => v.GetTrendIndicatorRaw()).Where(v => v > 0M);
            var trend2IndicatorsSource = indicatorsSource.Select(v => v.GetTrend2IndicatorRaw()).Where(v => v > 0M);
            var liquidityIndicatorsSource = indicatorsSource.Select(v => v.GetLiquidityIndicatorRaw()).Where(v => v > 0M);

            //Average
            var averageReduceIndicator = reduceIndicatorsSource.Count() > 1 ? reduceIndicatorsSource.Average() : 0M;
            var averageTrendIndicator = trendIndicatorsSource.Count() > 1 ? trendIndicatorsSource.Average() : 0M;
            var averageTrend2Indicator = trend2IndicatorsSource.Count() > 1 ? trend2IndicatorsSource.Average() : 0M;
            var averageLiquidityIndicator = liquidityIndicatorsSource.Count() > 1 ? liquidityIndicatorsSource.Average() : 0M;

            foreach (var token in cacheTokensDict.Values)
            {
                token.SolTokenIndicators.BuyIndicator = token.GetBuyIndicatorRaw();
                token.SolTokenIndicators.BuyLocalIndicator = token.GetBuyLocalIndicatorRaw();

                token.SolTokenIndicators.SellIndicator = token.GetSellIndicatorRaw();
                token.SolTokenIndicators.SellLocalIndicator = token.GetSellLocalIndicatorRaw();

                token.SolTokenIndicators.CalculateReduceIndicator(token.GetReduceIndicatorRaw(serverSettings), averageReduceIndicator);
                token.SolTokenIndicators.CalculateTrendIndicator(token.GetTrendIndicatorRaw(), averageTrendIndicator);
                token.SolTokenIndicators.CalculateTrend2Indicator(token.GetTrend2IndicatorRaw(), averageTrend2Indicator);
                token.SolTokenIndicators.CalculateLiquidityIndicator(token.GetLiquidityIndicatorRaw(), averageLiquidityIndicator);
            }

            //Update Cache and Raise Event
            await _serverCache.SolToken.UpdateAsync(cacheTokensDict.Values, clear: true);

            Status.TokensBalance = _serverCache.SolToken.GetTokensBalanceInSol();
        }
    }
}