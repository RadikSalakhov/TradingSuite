using System.Drawing;
using TradingCoins.Client.Services.ClientSettingsEntries.Base;

namespace TradingCoins.Client.Services.ClientSettingsEntries
{
    public class WindowSizeClientSettingsEntry : BaseClientSettingsEntry<Size>
    {
        private const decimal REF_ASSET_ITEM_WIDTH = 325m;//325m
        private const decimal REF_ASSET_ITEM_HEIGHT = 225m;//175m

        private const int EXPECTED_ASSETS_AMOUNT = 25;

        public bool IsDesktop => Value.Width >= 1200;

        public int RefColumnsAmount => (int)Math.Floor(Value.Width / REF_ASSET_ITEM_WIDTH);
        public int RefRowsAmount => (int)Math.Floor(ClientAreaHeight / REF_ASSET_ITEM_HEIGHT);

        public int ClientAreaHeight
        {
            get
            {
                if (IsDesktop)
                    return Value.Height - 40 - 3 * 60 + 2;
                else
                    return Value.Height - 40 - 5 * 50 + 2;
            }
        }

        public int GetVisibleColumnsAmount(int desktopColumnsAmount)
        {
            if (IsDesktop)
                return desktopColumnsAmount;

            var resultCol = RefColumnsAmount;
            for (var col = RefColumnsAmount; col > 1; col--)
            {
                if (col * RefRowsAmount < EXPECTED_ASSETS_AMOUNT)
                    return resultCol;
                else
                    resultCol = col;
            }

            return resultCol > 0 ? resultCol : 1;
        }

        public int GetVisibleRowsAmount(int desktopRowsAmount)
        {
            if (IsDesktop)
                return desktopRowsAmount;

            var resultCol = GetVisibleColumnsAmount(0);

            var resultRow = RefRowsAmount;
            for (var row = RefRowsAmount; row > 1; row--)
            {
                if (resultCol * row < EXPECTED_ASSETS_AMOUNT)
                    return resultRow;
                else
                    resultRow = row;
            }

            return resultRow > 0 ? resultRow : 1;
        }

        public int GetRowHeight(int rowsAmount)
        {
            const int ROW_GAP = 10;
            const int PADDING = 10;

            if (rowsAmount < 1)
                rowsAmount = 1;

            return (ClientAreaHeight - (rowsAmount - 1) * ROW_GAP - 2 * PADDING) / rowsAmount;
        }
    }
}