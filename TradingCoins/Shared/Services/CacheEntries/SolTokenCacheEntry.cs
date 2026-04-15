using TradingCoins.Shared.Data;
using TradingCoins.Shared.Entities;
using TradingCoins.Shared.Services.CacheEntries.Base;
using TradingCoins.Shared.Settings;
using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Shared.Services.CacheEntries
{
    public class SolTokenCacheEntry : BaseDictCacheEntry<string, SolTokenEntity>
    {
        private readonly List<SolTokenEntity> _currentTokens = new List<SolTokenEntity>();

        protected override string GetKey(SolTokenEntity value)
        {
            return value.Address;
        }

        protected override async Task OnUpdated(IEnumerable<SolTokenEntity> values)
        {
            await base.OnUpdated(values);

            var utcNow = DateTime.UtcNow;
            foreach (var value in values)
                value.SolTokenState.LastCacheUpdateDT = utcNow;
        }

        public bool HasTokenNotMarkedSPO(string address)
        {
            var solToken = GetByKey(address);
            if (solToken == null)
                return false;

            if (solToken.SolTokenSettings.IsMarkedSPO)
                return false;

            return true;
        }

        public async Task UpdateSolTokenSettingsAsync(SolTokenSettingsEntity solTokenSettings)
        {
            if (solTokenSettings == null)
                return;

            var solToken = GetByKey(solTokenSettings.Address);
            if (solToken == null)
                return;

            solToken.SolTokenSettings = solTokenSettings;

            await RaiseUpdated([solToken]);
        }

        public SolTokenEntity GetSolTokenOrDefault(string asset, SolTokenInfoEntity? defaultSolTokenInfo = null)
        {
            return GetByKey(asset) ?? SolTokenEntity.Create(asset, solTokenInfo: defaultSolTokenInfo);
        }

        public IEnumerable<SolTokenEntity> GetFilteredSolTokens(SolTokenFilter filter)
        {
            var solTokens = GetList();
            if (filter == null)
                return solTokens;

            var result = new List<SolTokenEntity>();

            foreach (var solToken in solTokens)
            {
                if (filter.Validate(solToken))
                    result.Add(solToken);
            }

            return result;
        }

        public IEnumerable<SolTokenEntity> GetFilteredTokens(bool getSuspended = false, bool getParked = false, bool getObsolele = false)
        {
            return GetListByPredicate(v =>
                (!v.SolTokenSettings.IsSuspended || getSuspended) &&
                (!v.SolTokenSettings.IsParked || getParked) &&
                (!v.SolTokenSettings.IsObsolete || getObsolele));
        }

        public IEnumerable<SolTokenEntity> GetNotMarkedSPOTokens()
        {
            return GetFilteredTokens();
            //return GetListByPredicate(v => !v.SolTokenSettings.IsMarkedSPO);
        }

        public decimal GetTokensBalanceInSol(bool useCurrentTokens = false)
        {
            var tokens = useCurrentTokens
                ? GetCurrentTokens()
                : GetNotMarkedSPOTokens();

            return tokens.Sum(v => v.GetValueSol());
        }

        public int GetTokensAmount(bool useCurrentTokens = false, Func<SolTokenEntity, bool>? tokensFunc = null)
        {
            var tokens = useCurrentTokens
                ? GetCurrentTokens()
                : GetNotMarkedSPOTokens();

            if (tokensFunc != null)
                tokens = tokens.Where(v => tokensFunc(v));

            return tokens.Count();
        }

        public int GetExpiredTokensAmount()
        {
            var tokens = GetNotMarkedSPOTokens()
                .Where(v => v.SolTokenInfo.IsExpired());

            return tokens.Count();
        }

        public decimal GetRallyCoeff(bool useCurrentTokens = false)
        {
            var tokensAmount = GetTokensAmount(useCurrentTokens: useCurrentTokens);
            var positiveTokensAmount = GetTokensAmount(
                useCurrentTokens: useCurrentTokens,
                tokensFunc: v => v.GetLocalPnlCoeff() > 0);

            return tokensAmount > 0 ? positiveTokensAmount / (decimal)tokensAmount : 0;
        }

        public decimal GetCurrentPNL(bool? mode, bool useCurrentTokens = false)
        {
            var tokens = useCurrentTokens
                ? GetCurrentTokens()
                : GetNotMarkedSPOTokens();

            var pnlValues = tokens.Select(v => v.GetPnlValueSol());

            if (mode.HasValue && mode.Value)
                return pnlValues.Where(v => v > 0).Sum();

            if (mode.HasValue && !mode.Value)
                return pnlValues.Where(v => v < 0).Sum();

            return pnlValues.Sum();
        }

        public decimal GetCommitedPNL(bool? mode, bool useCurrentTokens = false)
        {
            var tokens = useCurrentTokens
                ? GetCurrentTokens()
                : GetList();

            var commitedPnls = tokens.Select(v => v.SolTokenState.GetCommitedPnlSol());

            if (mode.HasValue && mode.Value)
                return commitedPnls.Where(v => v > 0).Sum();

            if (mode.HasValue && !mode.Value)
                return commitedPnls.Where(v => v < 0).Sum();

            return commitedPnls.Sum();
        }

        public decimal GetTotalPNL(bool? mode, bool useCurrentTokens = false)
        {
            var tokens = useCurrentTokens
                ? GetCurrentTokens()
                : GetList();

            var totalPnls = tokens.Select(v => v.GetTotalPnlSol());

            if (mode.HasValue && mode.Value)
                return totalPnls.Where(v => v > 0).Sum();

            if (mode.HasValue && !mode.Value)
                return totalPnls.Where(v => v < 0).Sum();

            return totalPnls.Sum();
        }

        public decimal GetRisingCoeff(Func<SolTokenEntity, decimal> tokensFunc, bool useCurrentTokens = false)
        {
            var falling = GetTokensAmount(useCurrentTokens, tokensFunc: v => tokensFunc(v) < 0M);
            var rising = GetTokensAmount(useCurrentTokens, tokensFunc: v => tokensFunc(v) > 0M);

            var total = (decimal)(falling + rising);
            if (total == 0M)
                return 0M;

            var rawCoeff = rising / total;

            return MathUtilities.Fit(rawCoeff, 0, 1, -1, 1);
        }

        public IEnumerable<SolTokenEntity> GetOldestTokensForRefresh(
            int maxAddresses,
            ServerSettings serverSettings,
            Func<SolTokenEntity, ServerSettings, bool> mainTokensFunc,
            Func<SolTokenEntity, ServerSettings, bool>? secondaryTokensFunc,
            Func<SolTokenEntity, ServerSettings, bool>? fallbackTokensFunc)
        {
            if (mainTokensFunc == null)
                return [];

            var sourceTokens = GetFilteredTokens(
                getSuspended: serverSettings.Control.ProcessSuspended,
                getParked: serverSettings.Control.ProcessParked,
                getObsolele: serverSettings.Control.ProcessObsolete);

            var mainTokens = sourceTokens
                .Where(v => mainTokensFunc(v, serverSettings))
                .OrderByDescending(v => v.SolTokenInfo.LastRefreshAgeSeconds);

            IEnumerable<SolTokenEntity> secondaryTokens;
            if (secondaryTokensFunc != null)
            {
                secondaryTokens = sourceTokens
                    .Where(v => !mainTokensFunc(v, serverSettings) && secondaryTokensFunc(v, serverSettings))
                    .OrderBy(v => v.SolTokenSettings.GetPriority())
                    .ThenByDescending(v => v.SolTokenInfo.LastRefreshAgeSeconds);
            }
            else
                secondaryTokens = [];

            using var mainTokensEnumerator = mainTokens.GetEnumerator();

            using var secondaryTokensEnumerator = secondaryTokens.GetEnumerator();

            var resultTokensDict = new Dictionary<string, SolTokenEntity>();

            for (var i = 0; i < maxAddresses; i++)
            {
                if (mainTokensEnumerator.MoveNext())
                {
                    var solToken = mainTokensEnumerator.Current;
                    if (!resultTokensDict.ContainsKey(solToken.Address))
                        resultTokensDict.Add(solToken.Address, solToken);
                }

                if (resultTokensDict.Count >= maxAddresses)
                    return resultTokensDict.Values;

                if (secondaryTokensEnumerator.MoveNext())
                {
                    var solToken = secondaryTokensEnumerator.Current;
                    if (!resultTokensDict.ContainsKey(solToken.Address))
                        resultTokensDict.Add(solToken.Address, solToken);
                }

                if (resultTokensDict.Count >= maxAddresses)
                    return resultTokensDict.Values;
            }

            if (fallbackTokensFunc != null)
            {
                var solTokens = sourceTokens
                    .Where(v => fallbackTokensFunc(v, serverSettings))
                    .OrderBy(v => v.SolTokenSettings.GetPriority())
                    .ThenByDescending(v => v.SolTokenInfo.LastRefreshAgeSeconds);

                foreach (var solToken in solTokens)
                {
                    if (resultTokensDict.ContainsKey(solToken.Address))
                        continue;

                    resultTokensDict.Add(solToken.Address, solToken);
                    if (resultTokensDict.Count >= maxAddresses)
                        return resultTokensDict.Values;
                }
            }

            return resultTokensDict.Values;
        }

        public bool HasCurrentTokens()
        {
            lock (_currentTokens)
            {
                return _currentTokens.Any();
            }
        }

        public IEnumerable<SolTokenEntity> GetCurrentTokens(int? limit = null)
        {
            var result = new List<SolTokenEntity>();

            lock (_currentTokens)
            {
                if (_currentTokens.Any())
                {
                    if (limit.HasValue)
                        result.AddRange(_currentTokens.Take(limit.Value));
                    else
                        result.AddRange(_currentTokens);
                }
            }

            return result;
        }

        public void RefreshCurrentTokens(ServerSettings serverSettings,
            SortDirection sortDirection, SortMode sortMode,
            FilterMode filterMode, bool filterModeExclude,
            Func<LimitMode, bool> isLimitModeSet, Func<LimitMode, bool> isLimitModeExcludeSet)
        {
            var tokens = GetList();

            /*Filter*/
            if (filterMode.Value == FilterMode.OBSOLETE)
            {
                tokens = whereEx(tokens, v => v.SolTokenSettings.IsObsolete, filterModeExclude);
            }
            else if (filterMode.Value == FilterMode.PARKED)
            {
                tokens = tokens.Where(v => !v.SolTokenSettings.IsObsolete);

                tokens = whereEx(tokens, v => v.SolTokenSettings.IsParked, filterModeExclude);
            }
            else if (filterMode.Value == FilterMode.SUSPENDED)
            {
                tokens = tokens.Where(v => !v.SolTokenSettings.IsObsolete && !v.SolTokenSettings.IsParked);

                tokens = whereEx(tokens, v => v.SolTokenSettings.IsSuspended, filterModeExclude);
            }
            else
            {
                tokens = tokens.Where(v => !v.SolTokenSettings.IsMarkedSPO);

                if (filterMode.Value == FilterMode.EXPIRED)
                {
                    tokens = whereEx(tokens, v => v.SolTokenInfo.IsExpired(), filterModeExclude);
                }
                else
                {
                    tokens = tokens.Where(v => !v.SolTokenInfo.IsExpired());

                    if (filterMode.Value == FilterMode.DASHBOARD)
                    {
                        tokens = whereEx(tokens, v => v.IsSpecialToken(), filterModeExclude);
                        //tokens = whereEx(tokens, v => v.IsSpecialToken() || serverSettings.Threshold.ValidateAnyThreshold(v, serverSettings), filterModeExclude);
                    }
                    else
                    {
                        tokens = tokens.Where(v => !v.IsSpecialToken());

                        if (filterMode.Value == FilterMode.TRADING_BOT_ENABLED)
                        {
                            tokens = whereEx(tokens, v => v.SolTokenSettings.TradingBotEnabled, filterModeExclude);
                        }
                        else if (filterMode.Value == FilterMode.LAST_TRANSACTION_SELL)
                        {
                            tokens = whereEx(tokens, v => v.LastSolTransaction?.IsSellTokenTransaction() == true, filterModeExclude);
                        }
                        else if (filterMode.Value == FilterMode.LAST_TRANSACTION_BUY)
                        {
                            tokens = whereEx(tokens, v => v.LastSolTransaction?.IsBuyTokenTransaction() == true, filterModeExclude);
                        }
                        else if (filterMode.Value == FilterMode.FAVORITES)
                        {
                            tokens = whereEx(tokens, v => v.SolTokenSettings.IsFavorite, filterModeExclude);
                        }
                        else if (filterMode.Value == FilterMode.LIQUIDITY_COMPLIANT)
                        {
                            tokens = whereEx(tokens, v => v.SolTokenSettings.IsLiquidityCompliant, filterModeExclude);
                        }
                        else if (filterMode.Value == FilterMode.TRENDING)
                        {
                            tokens = whereEx(tokens, v => v.SolTokenSettings.IsTrending, filterModeExclude);
                        }
                        else if (filterMode.Value == FilterMode.BOOKMARKED)
                        {
                            tokens = whereEx(tokens, v => v.SolTokenSettings.IsBookmarked, filterModeExclude);
                        }
                        else if (filterMode.Value == FilterMode.HAS_TRANSACTIONS)
                        {
                            tokens = whereEx(tokens, v => v.SolTokenInfo.TxnsTotal.H24 > 0, filterModeExclude);
                        }
                        else if (filterMode.Value == FilterMode.FROZEN)
                        {
                            tokens = whereEx(tokens, v => v.SolTokenSettings.IsFrozen, filterModeExclude);
                        }
                        else if (filterMode.Value == FilterMode.PRICE_CHANGE_MINUS)
                        {
                            tokens = whereEx(tokens, v => v.SolTokenInfo.PriceChange.M5 < 0M, filterModeExclude);
                        }
                        else if (filterMode.Value == FilterMode.PRICE_CHANGE_PLUS)
                        {
                            tokens = whereEx(tokens, v => v.SolTokenInfo.PriceChange.M5 > 0M, filterModeExclude);
                        }
                        else if (filterMode.Value == FilterMode.PRICE_CHANGE_NOT_ZERO)
                        {
                            tokens = whereEx(tokens, v => v.SolTokenInfo.PriceChange.M5 != 0M, filterModeExclude);
                        }
                    }
                }
            }

            /*Limit*/
            if (isLimitModeSet(LimitMode.PC_M5))
            {
                tokens = whereEx(tokens,
                    v =>
                    {
                        return
                            isLimitModeExcludeSet(LimitMode.PC_M5) && v.SolTokenInfo.PriceChange.M5 < 0M ||
                            !isLimitModeExcludeSet(LimitMode.PC_M5) && v.SolTokenInfo.PriceChange.M5 > 0M;
                    },
                    false);
            }

            if (isLimitModeSet(LimitMode.PC_H1))
            {
                tokens = whereEx(tokens,
                    v =>
                    {
                        return
                            isLimitModeExcludeSet(LimitMode.PC_H1) && v.SolTokenInfo.PriceChange.H1 < 0M ||
                            !isLimitModeExcludeSet(LimitMode.PC_H1) && v.SolTokenInfo.PriceChange.H1 > 0M;
                    },
                    false);
            }

            if (isLimitModeSet(LimitMode.PC_H6))
            {
                tokens = whereEx(tokens,
                    v =>
                    {
                        return
                            isLimitModeExcludeSet(LimitMode.PC_H6) && v.SolTokenInfo.PriceChange.H6 < 0M ||
                            !isLimitModeExcludeSet(LimitMode.PC_H6) && v.SolTokenInfo.PriceChange.H6 > 0M;
                    },
                    false);
            }

            if (isLimitModeSet(LimitMode.PC_H24))
            {
                tokens = whereEx(tokens,
                    v =>
                    {
                        return
                            isLimitModeExcludeSet(LimitMode.PC_H24) && v.SolTokenInfo.PriceChange.H24 < 0M ||
                            !isLimitModeExcludeSet(LimitMode.PC_H24) && v.SolTokenInfo.PriceChange.H24 > 0M;
                    },
                    false);
            }

            if (isLimitModeSet(LimitMode.TX_M5))
                tokens = whereEx(tokens, v => v.SolTokenInfo.TxnsTotal.ValidateLimitM5(serverSettings.Limit), isLimitModeExcludeSet(LimitMode.TX_M5));

            if (isLimitModeSet(LimitMode.TX_H24))
                tokens = whereEx(tokens, v => v.SolTokenInfo.TxnsTotal.ValidateLimitH24(serverSettings.Limit), isLimitModeExcludeSet(LimitMode.TX_H24));

            if (isLimitModeSet(LimitMode.ORGANIC_SCORE))
                tokens = whereEx(tokens, v => v.SolTokenInfo.OrganicScore > 0, isLimitModeExcludeSet(LimitMode.ORGANIC_SCORE));

            if (isLimitModeSet(LimitMode.PRICE_RANGE))
                tokens = whereEx(tokens, v => v.SolTokenPriceRange.PriceRangeCoeff_Median >= serverSettings.Limit.PriceRangeLimit, isLimitModeExcludeSet(LimitMode.PRICE_RANGE));

            if (isLimitModeSet(LimitMode.HAS_BURN_LP))
                tokens = whereEx(tokens, v => v.SolTokenExtraData.HasBurnCoeff, isLimitModeExcludeSet(LimitMode.HAS_BURN_LP));

            if (isLimitModeSet(LimitMode.SECURITY_ISSUES))
                tokens = whereEx(tokens, v => v.SolTokenInfo.HasSecurityIssues, isLimitModeExcludeSet(LimitMode.SECURITY_ISSUES));

            if (isLimitModeSet(LimitMode.VALUE))
                tokens = whereEx(tokens, v => v.GetValueSol() >= serverSettings.Limit.ValueLimit, isLimitModeExcludeSet(LimitMode.VALUE));

            if (isLimitModeSet(LimitMode.TOTAL_PNL))
                tokens = whereEx(tokens, v => v.GetTotalPnlSol() >= 0, isLimitModeExcludeSet(LimitMode.TOTAL_PNL));

            var sortBy = getSortByFunction(sortMode);

            Func<SolTokenEntity, decimal>? thenSortBy = null;
            if (sortMode == SortMode.SELL_INDICATOR || sortMode == SortMode.BUY_INDICATOR)
            {
                thenSortBy = (token) => token.GetPnlCoeff();
            }
            else if (sortMode == SortMode.SELL_LOCAL_INDICATOR || sortMode == SortMode.BUY_LOCAL_INDICATOR)
            {
                thenSortBy = (token) => token.GetLocalPnlCoeff();
            }

            if (sortBy != null)
            {
                if (thenSortBy != null)
                {
                    if (sortDirection == SortDirection.ASC)
                        tokens = tokens.OrderBy(sortBy).ThenBy(thenSortBy);
                    else if (sortDirection == SortDirection.DESC)
                        tokens = tokens.OrderByDescending(sortBy).ThenByDescending(thenSortBy);
                }
                else
                {
                    if (sortDirection == SortDirection.ASC)
                        tokens = tokens.OrderBy(sortBy);
                    else if (sortDirection == SortDirection.DESC)
                        tokens = tokens.OrderByDescending(sortBy);
                }
            }
            else
            {
                if (sortDirection == SortDirection.ASC)
                    tokens = tokens.OrderBy(v => v.SolTokenInfo.Symbol);
                else if (sortDirection == SortDirection.DESC)
                    tokens = tokens.OrderByDescending(v => v.SolTokenInfo.Symbol);
            }

            lock (_currentTokens)
            {
                _currentTokens.Clear();

                if (tokens.Any())
                    _currentTokens.AddRange(tokens);
            }
        }

        public IEnumerable<TSource> whereEx<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate, bool excludeMode)
        {
            return excludeMode
                ? source.Where(v => !predicate(v))
                : source.Where(v => predicate(v));
        }

        private Func<SolTokenEntity, decimal>? getSortByFunction(SortMode sortMode)
        {
            if (sortMode == SortMode.SELL_INDICATOR)
                return (token) => token.SolTokenIndicators.SellIndicator;

            if (sortMode == SortMode.SELL_LOCAL_INDICATOR)
                return (token) => token.SolTokenIndicators.SellLocalIndicator;

            if (sortMode == SortMode.BUY_INDICATOR)
                return (token) => token.SolTokenIndicators.BuyIndicator;

            if (sortMode == SortMode.BUY_LOCAL_INDICATOR)
                return (token) => token.SolTokenIndicators.BuyLocalIndicator;

            if (sortMode == SortMode.PNL_PERCENT)
                return (token) => token.GetPnlCoeff();

            if (sortMode == SortMode.LOCAL_PNL_PERCENT)
                return (token) => token.GetLocalPnlCoeff();

            if (sortMode == SortMode.LOCAL_PNL_MEDIAN)
                return (token) => token.GetLocalPnlMedianCoeff();

            if (sortMode == SortMode.PNL_VALUE)
                return (token) => token.GetPnlValueSol();

            if (sortMode == SortMode.TOTAL_PNL)
                return (token) => token.GetTotalPnlSol();

            if (sortMode == SortMode.COMMITED_PNL)
                return (token) => token.SolTokenState.GetCommitedPnlSol();

            if (sortMode == SortMode.VALUE_SOL)
                return (token) => token.GetValueSol();

            if (sortMode == SortMode.LAST_TRANSACTION_DT)
                return (token) => token.LastSolTransaction != null ? new DateTimeOffset(token.LastSolTransaction.CreateDT).ToUnixTimeSeconds() : 0;

            if (sortMode == SortMode.CREATE_DT)
                return (token) => new DateTimeOffset(token.CreateDT).ToUnixTimeSeconds();

            if (sortMode == SortMode.FDV)
                return (token) => token.SolTokenInfo.FDV;

            if (sortMode == SortMode.VOLUME_OVER_FDV)
                return (token) => token.SolTokenInfo.VolumeOverFDV;

            //PriceChange
            if (sortMode == SortMode.PRICE_CHANGE_M5)
                return (token) => token.SolTokenInfo.PriceChange.M5;
            if (sortMode == SortMode.PRICE_CHANGE_H1)
                return (token) => token.SolTokenInfo.PriceChange.H1;
            if (sortMode == SortMode.PRICE_CHANGE_H6)
                return (token) => token.SolTokenInfo.PriceChange.H6;
            if (sortMode == SortMode.PRICE_CHANGE_H24)
                return (token) => token.SolTokenInfo.PriceChange.H24;

            //Txns
            if (sortMode == SortMode.TXNS_M5)
                return (token) => token.SolTokenInfo.TxnsTotal.M5;
            if (sortMode == SortMode.TXNS_H1)
                return (token) => token.SolTokenInfo.TxnsTotal.H1;
            if (sortMode == SortMode.TXNS_H6)
                return (token) => token.SolTokenInfo.TxnsTotal.H6;
            if (sortMode == SortMode.TXNS_H24)
                return (token) => token.SolTokenInfo.TxnsTotal.H24;

            //Volume
            if (sortMode == SortMode.VOLUME_M5)
                return (token) => token.SolTokenInfo.Volume.M5;
            if (sortMode == SortMode.VOLUME_H1)
                return (token) => token.SolTokenInfo.Volume.H1;
            if (sortMode == SortMode.VOLUME_H6)
                return (token) => token.SolTokenInfo.Volume.H6;
            if (sortMode == SortMode.VOLUME_H24)
                return (token) => token.SolTokenInfo.Volume.H24;

            //Own TX
            if (sortMode == SortMode.OWN_TX_1H)
                return (token) => token.SolTokenState.OwnTX_1H;

            if (sortMode == SortMode.OWN_TX_8H)
                return (token) => token.SolTokenState.OwnTX_8H;

            //Price Range
            if (sortMode == SortMode.PRICE_RANGE_MEDIAN)
                return (token) => token.SolTokenPriceRange.PriceRangeCoeff_Median;

            //Other
            if (sortMode == SortMode.LIQUIDITY)
                return (token) => token.SolTokenInfo.Liquidity;

            if (sortMode == SortMode.ORGANIC_SCORE)
                return (token) => token.SolTokenInfo.OrganicScore;

            if (sortMode == SortMode.BURN_LP)
                return (token) => token.SolTokenExtraData.BurnCoeff;

            if (sortMode == SortMode.HOLDERS_AMOUNT)
                return (token) => token.SolTokenInfo.HoldersAmount;

            if (sortMode == SortMode.TOP_HOLDERS)
                return (token) => token.SolTokenInfo.TopHoldersCoeff;

            if (sortMode == SortMode.GRADUATION_DAYS)
                return (token) => token.SolTokenInfo.GraduationDays;

            if (sortMode == SortMode.REDUCE_INDICATOR)
                return (token) => token.SolTokenIndicators.ReduceIndicator;

            if (sortMode == SortMode.TREND_INDICATOR)
                return (token) => token.SolTokenIndicators.TrendIndicator;

            if (sortMode == SortMode.TREND2_INDICATOR)
                return (token) => token.SolTokenIndicators.Trend2Indicator;

            if (sortMode == SortMode.LIQUIDITY_INDICATOR)
                return (token) => token.SolTokenIndicators.LiquidityIndicator;

            if (sortMode == SortMode.ZERO_PNL)
                return (token) => token.GetZeroPnlSol();

            if (sortMode == SortMode.CHANGE_COEFF)
                return (token) => token.GetChangeCoeff();

            if (sortMode == SortMode.COMPENSATION_COEFF)
                return (token) => token.GetCompensationCoeff();

            if (sortMode == SortMode.PRICE_AGE)
                return (token) => token.SolTokenInfo.LastRefreshAgeSeconds;

            return null;
        }
    }
}