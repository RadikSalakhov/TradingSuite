using TradingCoins.Shared.Settings;
using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Shared.Entities
{
    public partial class SolTokenEntity
    {
        public decimal GetBuyIndicatorRaw()
        {
            if (IsSpecialToken())
                return 0M;

            var valueSol = GetValueSol();
            var pnlCoeff = GetPnlCoeff();
            if (valueSol <= 0 /*|| pnlCoeff >= 0*/)
                return 0;

            return -pnlCoeff / valueSol;
        }

        public decimal GetBuyLocalIndicatorRaw()
        {
            if (IsSpecialToken())
                return 0M;

            var valueSol = GetValueSol();
            var localPnlCoeff = GetLocalPnlCoeff();
            if (valueSol <= 0 /*|| localPnlCoeff >= 0*/)
                return 0;

            return -localPnlCoeff / valueSol;
        }

        public decimal GetSellIndicatorRaw()
        {
            if (IsSpecialToken())
                return 0M;

            var valueSol = GetValueSol();
            var pnlCoeff = GetPnlCoeff();
            if (valueSol <= 0 /*|| pnlCoeff <= 0*/)
                return 0;

            return pnlCoeff * valueSol * 1000M;
        }

        public decimal GetSellLocalIndicatorRaw()
        {
            if (IsSpecialToken())
                return 0M;

            var valueSol = GetValueSol();
            var localPnlCoeff = GetLocalPnlCoeff();
            if (valueSol <= 0 /*|| localPnlCoeff <= 0*/)
                return 0;

            return localPnlCoeff * valueSol * 1000M;
        }

        public decimal GetReduceIndicatorRaw(ServerSettings serverSettings)
        {
            if (IsSpecialToken())
                return 0M;

            var minValueSol = 0.5M * serverSettings.Trading.MaxSolValue;
            var minPnlValueSol = serverSettings.Trading.ReferenceSolValue;

            return GetReduceIndicatorRaw(minValueSol, minPnlValueSol);
        }

        public decimal GetReduceIndicatorRaw(decimal minValueSol, decimal minPnlValueSol)
        {
            if (IsSpecialToken())
                return 0M;

            var solValue = GetValueSol();
            if (solValue < minValueSol)
                return 0M;

            var coeffA = MathUtilities.Pow(solValue, 2M);
            var coeffB = Math.Max(Math.Abs(GetPnlValueSol()), minPnlValueSol);

            return coeffB != 0M ? coeffA / coeffB : 0M;
        }

        public decimal GetTrendIndicatorRaw()
        {
            if (IsSpecialToken())
                return 0M;

            if (!SolTokenInfo.HasOrganicScore())
                return 0M;

            if (SolTokenInfo.PriceChange.M5 <= 0)
                return 0M;

            var valueSol = GetValueSol();
            var pnlCoeff = GetPnlCoeff();
            if (valueSol <= 0 || pnlCoeff >= 0)
                return 0;

            return -pnlCoeff * SolTokenInfo.OrganicScore / valueSol;

            //return -pnlCoeff * SolTokenInfo.PriceChange.M5 / valueSol;
        }

        public decimal GetTrend2IndicatorRaw()
        {
            if (IsSpecialToken())
                return 0M;

            if (!SolTokenInfo.HasOrganicScore())
                return 0M;

            if (SolTokenInfo.PriceChange.M5 <= 0)
                return 0M;

            var valueSol = GetValueSol();
            if (valueSol <= 0)
                return 0;

            return SolTokenInfo.PriceChange.M5 / valueSol;
        }

        public decimal GetLiquidityIndicatorRaw()
        {
            if (IsSpecialToken())
                return 0M;

            var txns = SolTokenInfo.TxnsTotal.M5;
            var liquidity = SolTokenInfo.Liquidity;
            if (txns <= 0 || liquidity < GeneralConstants.MINIMAL_LIQUIDITY_USD)
                return 0;

            return txns / liquidity;
        }
    }
}