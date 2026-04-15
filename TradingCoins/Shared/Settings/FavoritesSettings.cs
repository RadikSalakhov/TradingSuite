namespace TradingCoins.Shared.Settings
{
    public class FavoritesSettings : BaseSettings<FavoritesSettings>
    {
        public bool CoinGeckoTrending { get; set; }

        public bool CoinGeckoNew { get; set; }

        public bool TradingCoins { get; set; }

        public bool OrganicScore { get; set; }

        public decimal MinLiquidity { get; set; }

        public decimal MinHoldersAmount { get; set; }

        public decimal MinGraduationDays { get; set; }

        public void ToggleCoinGeckoTrending()
        {
            CoinGeckoTrending = !CoinGeckoTrending;
        }

        public void ToggleCoinGeckoNew()
        {
            CoinGeckoNew = !CoinGeckoNew;
        }

        public void ToggleTradingCoins()
        {
            TradingCoins = !TradingCoins;
        }

        public void ToggleOrganicScore()
        {
            OrganicScore = !OrganicScore;
        }

        public void IncrementMinLiquidity(bool incrementUp)
        {
            MinLiquidity = IncrementWithDynamicStep(MinLiquidity, incrementUp, minValue: 1M);
        }

        public void IncrementMinHoldersAmount(bool incrementUp)
        {
            MinHoldersAmount = IncrementWithDynamicStep(MinHoldersAmount, incrementUp, minValue: 1M);
        }

        public void IncrementMinGraduationDays(bool incrementUp)
        {
            const decimal STEP = 0.1M;
            MinGraduationDays = Math.Max(MinGraduationDays + (incrementUp ? STEP : -STEP), 0);
        }
    }
}