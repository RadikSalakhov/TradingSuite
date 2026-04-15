using TradingCoins.Shared.Data;
using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Shared.Entities
{
    public class SolTokenInfoEntity
    {
        private const string TOKEN_2022_PROGRAM = "TokenzQdBNbLqP5VEhdkAS6EPFLC1PHnBqCXEpPxuEb";

        private RangesValues? _txnsSell;

        private RangesValues? _txnsBuy;

        private RangesValues? _txnsTotal;

        private RangesValues? _volume;

        private RangesValues? _priceChange;

        public string Address { get; set; } = string.Empty;

        public string Symbol { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public decimal PriceUSD { get; set; }

        public decimal PriceSolDecimal { get; set; }

        public bool PriceFromCache { get; set; }

        public decimal CircSupply { get; set; }

        public decimal TotalSupply { get; set; }

        public decimal HoldersAmount { get; set; }

        public decimal OrganicScore { get; set; }

        public DateTime OrganicScoreChangeDT { get; set; } = DateTime.UtcNow;

        public DateTime TxChangeDT { get; set; } = DateTime.UtcNow;

        public decimal Liquidity { get; set; }

        public decimal FDV { get; set; }

        public decimal TopHoldersCoeff { get; set; }

        public bool IsVerified { get; set; }

        public bool HighSingleOwnership { get; set; }

        public DateTime GraduationDT { get; set; } = DateTime.MinValue;

        public decimal GraduationDays { get; set; }

        public decimal VolumeOverFDV => Volume.H1 > 0 && FDV > 0 ? Volume.H1 / FDV : 0;

        public DateTime LastRefreshDT { get; set; } = DateTime.MinValue;

        public decimal LastRefreshAgeSeconds => (decimal)(DateTime.UtcNow - LastRefreshDT).TotalSeconds;

        public decimal TrackedChangeSOL { get; set; }

        public bool FavoritesCoinGecko { get; set; }

        public bool FavoritesTradingCoins { get; set; }

        public bool HasSecurityIssues { get; set; }

        public string TokenProgram { get; set; } = string.Empty;

        public bool IsToken2022 => TokenProgram == TOKEN_2022_PROGRAM;

        public RangesValues TxnsTotal
        {
            get
            {
                if (_txnsTotal == null)
                    _txnsTotal = RangesValues.CreateDefault();
                return _txnsTotal;
            }
            set { _txnsTotal = value ?? RangesValues.CreateDefault(); }
        }

        public RangesValues Volume
        {
            get
            {
                if (_volume == null)
                    _volume = RangesValues.CreateDefault();
                return _volume;
            }
            set { _volume = value ?? RangesValues.CreateDefault(); }
        }

        public RangesValues PriceChange
        {
            get
            {
                if (_priceChange == null)
                    _priceChange = RangesValues.CreateDefault();
                return _priceChange;
            }
            set { _priceChange = value ?? RangesValues.CreateDefault(); }
        }

        public bool IsValid(bool simplifiedValidation = false)
        {
            if (string.IsNullOrWhiteSpace(Address))
                return false;

            if (string.IsNullOrWhiteSpace(Symbol))
                return false;

            if (Liquidity < GeneralConstants.MINIMAL_LIQUIDITY_USD)
                return false;

            if (simplifiedValidation)
            {
                if (PriceUSD <= 0M)
                    return false;
            }
            else
            {
                if (PriceSolDecimal <= 0M)
                    return false;

                if (IsExpired())
                    return false;
            }

            return true;
        }

        public bool IsElegibleForBuying()
        {
            var specialTokens = GeneralConstants.GetSpecialTokenAddresses();
            if (specialTokens.Contains(Address))
                return false;

            if (HighSingleOwnership)
                return false;

            if (HasSecurityIssues)
                return false;

            if (GraduationDT == DateTime.MinValue)
                return false;

            return true;
        }

        public bool IsExpired()
        {
            return LastRefreshAgeSeconds > GeneralConstants.EXPIRATION_AGE_SECONDS;
        }

        public bool HasOrganicScore()
        {
            return OrganicScore > 0M;
        }

        public decimal GetChangeMinutes()
        {
            //return (decimal)(DateTime.UtcNow - OrganicScoreChangeDT).TotalMinutes;
            return (decimal)(DateTime.UtcNow - TxChangeDT).TotalMinutes;
        }

        public string GetDescription()
        {
            if (!string.IsNullOrWhiteSpace(Symbol))
                return Symbol;

            return TradingUtilities.GetShortAddress(Address);
        }

        public decimal GetValidatedPriceUSD()
        {
            if (IsExpired())
                return 0M;

            return PriceUSD;
        }

        public decimal GetValidatedPriceSolDecimal()
        {
            if (IsExpired())
                return 0M;

            return PriceSolDecimal;
        }

        public void SetPriceSolBySolanaUsdPrice(decimal solUsdPrice)
        {
            if (solUsdPrice <= 0M)
                return;

            PriceSolDecimal = PriceUSD / solUsdPrice;
        }

        public void CopyFrom(SolTokenInfoEntity source, Dictionary<string, decimal> pricesCache)
        {
            if (source == null)
                return;

            var isOrganicScoreEmpty = OrganicScore == 0M;
            var isTxEmpty = TxnsTotal.H24 == 0M;

            ReflectionUtilities.CopyProperties(source, this, onlyScalar: true, skipProperties: [nameof(OrganicScoreChangeDT), nameof(TxChangeDT)]);

            TxnsTotal.CopyFrom(source.TxnsTotal);
            Volume.CopyFrom(source.Volume);
            PriceChange.CopyFrom(source.PriceChange);

            if (isOrganicScoreEmpty && OrganicScore > 0M)
                OrganicScoreChangeDT = DateTime.UtcNow;

            if (isTxEmpty && TxnsTotal.H24 > 0M)
                TxChangeDT = DateTime.UtcNow;

            PriceFromCache = false;
            if (PriceUSD == 0M)
            {
                if (pricesCache.TryGetValue(Address, out decimal priceUSD))
                {
                    PriceUSD = priceUSD;
                    PriceFromCache = true;
                }
            }
            else
                pricesCache[Address] = PriceUSD;

            LastRefreshDT = DateTime.UtcNow;
        }

        public static SolTokenInfoEntity Create(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Can't be null and empty", nameof(address));

            return new SolTokenInfoEntity
            {
                Address = address
            };
        }
    }
}