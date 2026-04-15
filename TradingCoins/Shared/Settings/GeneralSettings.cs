using TradingCoins.Shared.Data;

namespace TradingCoins.Shared.Settings
{
    public class GeneralSettings : BaseSettings<GeneralSettings>
    {
        public int SlippageBps { get; set; } = 50;

        public int SlippageBpsManual { get; set; } = 200;

        public int SlippageBpsGridTrading { get; set; } = 10;

        public int VisibleColumnsAmount { get; set; } = 4;

        public int VisibleRowsAmount { get; set; } = 3;

        public int VisiblePagesAmount { get; set; } = 5;

        public int GetSlippageBps(SwapMode swapMode)
        {
            int result;

            switch (swapMode)
            {
                case SwapMode.Manual:
                    result = SlippageBpsManual;
                    break;

                case SwapMode.GridTrading:
                    result = SlippageBpsGridTrading;
                    break;

                default:
                    result = SlippageBps;
                    break;
            }

            return result > 0
                ? result
                : GeneralConstants.DEFAULT_SLIPPAGE_BPS;
        }

        public int GetVisibleItemsAmount()
        {
            return VisibleColumnsAmount * VisibleRowsAmount * VisiblePagesAmount;
        }

        public void IncrementSlippageBps(bool incrementUp)
        {
            const int STEP = 50;
            SlippageBps = Math.Max(SlippageBps + (incrementUp ? STEP : -STEP), STEP);
        }

        public void IncrementSlippageBpsManual(bool incrementUp)
        {
            const int STEP = 50;
            SlippageBpsManual = Math.Max(SlippageBpsManual + (incrementUp ? STEP : -STEP), STEP);
        }

        public void IncrementSlippageBpsGridTrading(bool incrementUp)
        {
            const int STEP = 10;
            SlippageBpsGridTrading = Math.Max(SlippageBpsGridTrading + (incrementUp ? STEP : -STEP), STEP);
        }

        public void IncrementVisibleColumnsAmount(bool incrementUp)
        {
            const int STEP = 1;
            VisibleColumnsAmount = Math.Max(VisibleColumnsAmount + (incrementUp ? STEP : -STEP), STEP);
        }

        public void IncrementVisibleRowsAmount(bool incrementUp)
        {
            const int STEP = 1;
            VisibleRowsAmount = Math.Max(VisibleRowsAmount + (incrementUp ? STEP : -STEP), STEP);
        }

        public void IncrementVisiblePagesAmount(bool incrementUp)
        {
            const int STEP = 1;
            VisiblePagesAmount = Math.Max(VisiblePagesAmount + (incrementUp ? STEP : -STEP), STEP);
        }
    }
}