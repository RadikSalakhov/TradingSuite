using TradingCoins.Shared.Base;
using TradingCoins.Shared.Keys;
using TradingCoins.Shared.Settings;
using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Shared.Entities
{
    public partial class SolTokenEntity : BaseEntity<SolTokenKey, SolTokenEntity>
    {
        private SolTokenSettingsEntity? _solTokenSettings;

        private SolTokenPriceRangeEntity? _solTokenPriceRange;

        private SolTokenInfoEntity? _solTokenInfo;

        private SolTokenStateEntity? _solTokenState;

        private SolTokenIndicatorsEntity? _solTokenIndicators;

        private SolTokenExtraDataEntity? _solTokenExtraData;

        public string Address
        {
            get => Key.Address;
            set => Key.Address = value;
        }

        public ulong QuantityRaw { get; set; }

        public int DecimalPlaces { get; set; }

        //public bool IsInitialized { get; set; }

        //public ulong Supply { get; set; }

        //public string? FreezeAuthority { get; set; }

        //public string? MintAuthority { get; set; }

        public decimal AveragePriceDecimal { get; set; }

        public string? LastSolTransactionSignature { get; set; }

        public string? SuccessfulTransactionSignature { get; set; }

        public SolTokenSettingsEntity SolTokenSettings
        {
            get
            {
                if (_solTokenSettings == null)
                    _solTokenSettings = SolTokenSettingsEntity.Create(Address);
                return _solTokenSettings;
            }
            set { _solTokenSettings = value ?? SolTokenSettingsEntity.Create(Address); }
        }

        public SolTokenPriceRangeEntity SolTokenPriceRange
        {
            get
            {
                if (_solTokenPriceRange == null)
                    _solTokenPriceRange = SolTokenPriceRangeEntity.Create(Address);
                return _solTokenPriceRange;
            }
            set { _solTokenPriceRange = value ?? SolTokenPriceRangeEntity.Create(Address); }
        }

        public SolTransactionEntity? LastSolTransaction { get; set; }

        public SolTokenInfoEntity SolTokenInfo
        {
            get
            {
                if (_solTokenInfo == null)
                    _solTokenInfo = SolTokenInfoEntity.Create(Address);
                return _solTokenInfo;
            }
            set { _solTokenInfo = value ?? SolTokenInfoEntity.Create(Address); }
        }

        public SolTokenStateEntity SolTokenState
        {
            get
            {
                if (_solTokenState == null)
                    _solTokenState = SolTokenStateEntity.Create();
                return _solTokenState;
            }
            set { _solTokenState = value ?? SolTokenStateEntity.Create(); }
        }

        public SolTokenIndicatorsEntity SolTokenIndicators
        {
            get
            {
                if (_solTokenIndicators == null)
                    _solTokenIndicators = SolTokenIndicatorsEntity.Create();
                return _solTokenIndicators;
            }
            set { _solTokenIndicators = value ?? SolTokenIndicatorsEntity.Create(); }
        }

        public SolTokenExtraDataEntity SolTokenExtraData
        {
            get
            {
                if (_solTokenExtraData == null)
                    _solTokenExtraData = SolTokenExtraDataEntity.Create(Address);
                return _solTokenExtraData;
            }
            set { _solTokenExtraData = value ?? SolTokenExtraDataEntity.Create(Address); }
        }

        public IEnumerable<GridPositionEntity>? GridPositions { get; set; }

        public SolTokenEntity()
        {
        }

        public SolTokenEntity(SolTokenKey key)
            : base(key)
        {
        }

        public override bool IsValid()
        {
            if (!base.IsValid())
                return false;

            if (!SolTokenInfo.IsValid())
                return false;

            if (SolTokenSettings.IsMarkedSPO)
                return false;

            return IsValidSelf();
        }

        public bool IsValidSelf()
        {
            return
                !string.IsNullOrWhiteSpace(Address)
                && DecimalPlaces > 0;
        }

        public bool IsSpecialToken()
        {
            return
                IsManualTradingOnly() ||
                IsGridTradingActivated() ||
                IsProfitToken();
        }

        public bool IsManualTradingOnly()
        {
            if (SolTokenSettings.IsMarkedSPO)
                return false;

            return Address == GeneralConstants.USDT_TOKEN_ADDRESS;
        }

        public bool IsGridTradingActivated()
        {
            if (SolTokenSettings.IsMarkedSPO)
                return false;

            return
                //Address == GeneralConstants.USDT_TOKEN_ADDRESS ||
                Address == GeneralConstants.WBTC_TOKEN_ADDRESS ||
                Address == GeneralConstants.WETH_TOKEN_ADDRESS ||
                Address == GeneralConstants.TRX_TOKEN_ADDRESS;
        }

        public bool IsProfitToken()
        {
            if (SolTokenSettings.IsMarkedSPO)
                return false;

            return
                Address == GeneralConstants.PROFIT_TOKEN_ADDRESS_A ||
                Address == GeneralConstants.PROFIT_TOKEN_ADDRESS_B;
        }

        public string GetDescription(int maxLength = 0)
        {
            var result = !string.IsNullOrWhiteSpace(SolTokenInfo.Symbol)
                ? SolTokenInfo.Symbol
                : TradingUtilities.GetShortAddress(Address);

            if (maxLength > 0 && result.Length > maxLength)
                result = result.Substring(0, maxLength);

            if (IsGridTradingActivated())
                result += $" ({GridPositions?.Count() ?? 0})";

            return result;
        }

        public string GetDescriptionEx()
        {
            return $"{SolTokenInfo.Symbol} ({TradingUtilities.GetShortAddress(Address)})";
        }

        public string GetThresholdStatus(ServerSettings serverSettings)
        {
            var pnl = serverSettings.Threshold.ComparePnlThreshold(this, serverSettings);
            if (pnl != 0)
                return $"PNL {getSignStr(pnl)}";

            var localA = serverSettings.Threshold.CompareLocalAThreshold(this, serverSettings);
            if (localA != 0)
                return $"LOCAL A {getSignStr(localA)}";

            var localB = serverSettings.Threshold.CompareLocalBThreshold(this, serverSettings);
            if (localB != 0)
                return $"LOCAL B {getSignStr(localB)}";

            var localM = serverSettings.Threshold.CompareLocalMThreshold(this, serverSettings);
            if (localM != 0)
                return $"LOCAL M {getSignStr(localM)}";

            var changeA = serverSettings.Threshold.CompareChangeAThreshold(this, serverSettings);
            if (changeA != 0)
                return $"CHANGE A {getSignStr(changeA)}";

            var changeB = serverSettings.Threshold.CompareChangeBThreshold(this, serverSettings);
            if (changeB != 0)
                return $"CHANGE B {getSignStr(changeB)}";

            return "---";
        }

        public decimal GetQuantityDecimal()
        {
            return TradingUtilities.ConvertRawToDecimal(QuantityRaw, DecimalPlaces);
        }

        public decimal GetValueSol()
        {
            return GetQuantityDecimal() * SolTokenInfo.GetValidatedPriceSolDecimal();
        }

        public decimal GetValueUSD()
        {
            return GetQuantityDecimal() * SolTokenInfo.GetValidatedPriceUSD();
        }

        public decimal GetPnlCoeff()
        {
            var priceSolDecimal = SolTokenInfo.GetValidatedPriceSolDecimal();
            if (AveragePriceDecimal <= 0 || priceSolDecimal <= 0)
                return 0;

            return (priceSolDecimal / AveragePriceDecimal) - 1M;
        }

        public decimal GetLocalPnlCoeff()
        {
            var priceSolDecimal = SolTokenInfo.GetValidatedPriceSolDecimal();
            var lastPriceSolDecimal = LastSolTransaction?.GetPriceDecimal() ?? 0M;

            if (lastPriceSolDecimal <= 0 || priceSolDecimal <= 0)
                return 0;

            return (priceSolDecimal / lastPriceSolDecimal) - 1M;
        }

        public decimal GetLocalPnlMedianCoeff()
        {
            return CalculateNormalizedByMedianCoeff(GetLocalPnlCoeff());
        }

        public decimal GetPnlValueSol()
        {
            var pnlCoeff = GetPnlCoeff();
            var actualCoeff = pnlCoeff + 1M;

            if (actualCoeff <= 0M)
                return 0M;

            return pnlCoeff * GetValueSol() / actualCoeff;
        }

        public decimal GetTotalPnlSol()
        {
            var result = SolTokenState.GetCommitedPnlSol();

            if (!SolTokenSettings.IsMarkedSPO)
                result += GetValueSol();

            return result;
        }

        public decimal GetZeroPnlSol()
        {
            var pnlValueSol = GetPnlValueSol();
            var totalPnlSol = GetTotalPnlSol();

            if (pnlValueSol >= 0)
                return totalPnlSol;

            return totalPnlSol - pnlValueSol;
        }

        public decimal GetChangeCoeff()
        {
            return CalculateNormalizedByMedianCoeff(SolTokenInfo.PriceChange.M5);
        }

        public decimal GetCompensationCoeff()
        {
            var totalPnlSol = GetTotalPnlSol();
            if (totalPnlSol >= 0)
                return 0;

            var valueSol = GetValueSol();
            if (valueSol <= 0)
                return 0;

            return -totalPnlSol / valueSol;
        }

        public decimal CalculateNormalizedByMedianCoeff(decimal coeff)
        {
            if (coeff == 0M)
                return 0M;

            var priceRangeCoeff = SolTokenPriceRange.PriceRangeCoeff_Median;

            var mult = coeff > 0
                ? MathUtilities.FitClamp(priceRangeCoeff, 0.5M, 1M, 0M, 1M)
                : MathUtilities.FitClamp(priceRangeCoeff, 0.5M, 0M, 0M, 1M);

            return coeff * mult;
        }

        public bool HasTokens()
        {
            return QuantityRaw > 0;
        }

        public bool IsElegibleForRestore(ServerSettings serverSettings)
        {
            if (serverSettings == null)
                return false;

            //if (!SolTokenInfo.ValidateOrganicScore())
            //    return false;

            var tradingSettings = serverSettings.Trading;

            var valueSol = GetValueSol();

            return valueSol < tradingSettings.ReferenceSolValue;
        }

        public void CopySolTokenSettingsFrom(SolTokenEntity source)
        {
            if (source == null)
                return;

            SolTokenSettings.CopyScalarPropertiesFrom(source.SolTokenSettings);
        }

        public void CopySolTokenExtraDataFrom(SolTokenEntity source)
        {
            if (source == null)
                return;

            SolTokenExtraData.CopyScalarPropertiesFrom(source.SolTokenExtraData);
        }

        public void CopySolTokenPriceRangeFrom(SolTokenEntity source)
        {
            if (source == null)
                return;

            SolTokenPriceRange.CopyScalarPropertiesFrom(source.SolTokenPriceRange);
        }

        public void CopySolTokenStateFrom(SolTokenEntity source)
        {
            if (source == null)
                return;

            SolTokenState.CopyFrom(source.SolTokenState);
        }

        public void CopyLastSolTransactionFrom(SolTokenEntity source)
        {
            if (source == null)
                return;

            if (source.LastSolTransaction != null)
            {
                if (LastSolTransaction == null || LastSolTransaction.Signature != source.LastSolTransaction.Signature)
                    LastSolTransaction = SolTransactionEntity.Create(source.LastSolTransaction.Signature);

                LastSolTransaction.CopyScalarPropertiesFrom(source.LastSolTransaction);
            }
            else
                LastSolTransaction = null;
        }

        public void CopyGridPositionsFrom(SolTokenEntity source)
        {
            if (source == null)
                return;

            GridPositions = source.GridPositions;
        }

        private string getSignStr(int value)
        {
            return value < 0 ? "-" : "+";
        }

        public static SolTokenEntity Create(string address, SolTokenInfoEntity? solTokenInfo = null)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Can't be null and empty", nameof(address));

            var solToken = new SolTokenEntity
            {
                Address = address
            };

            if (solTokenInfo != null && solTokenInfo.Address == address)
                solToken.SolTokenInfo = solTokenInfo;

            return solToken;
        }
    }
}