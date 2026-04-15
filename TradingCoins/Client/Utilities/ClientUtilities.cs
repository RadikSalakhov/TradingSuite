using TradingCoins.Shared.Entities;

namespace TradingCoins.Client.Utilities
{
    public static class ClientUtilities
    {
        public static string GetVersionText()
        {
            var version = typeof(Program).Assembly.GetName().Version ?? new Version(0, 0, 0, 0);
            return $"{version.Major}.{version.Minor}.{version.Build}";
        }

        public static string GetItemClass(string name, bool isButton = false, bool isInactive = false, bool highlightA = false, bool highlightB = false, bool highlightC = false)
        {
            var btnClass = isButton ? "ts-item-btn" : string.Empty;

            var highlightClass = string.Empty;
            if (isInactive) highlightClass = "ts-text-inactive";
            else if (highlightA) highlightClass = "ts-text-highlighted-a";
            else if (highlightB) highlightClass = "ts-text-highlighted-b";
            else if (highlightC) highlightClass = "ts-text-highlighted-c";

            return $"ts-item ts-item-{name} {btnClass} {highlightClass}";
        }

        public static string GetItemClassByToken(SolTokenEntity solToken, string name, bool isButton = false, bool isInactive = false, bool spaceEvenly = false, bool isHighlightedA = false, bool isHighlightedB = false, bool isHighlightedC = false)
        {
            var extraClass = getExtraClass(solToken);

            var btnClass = isButton ? "ts-item-btn" : string.Empty;
            var inactiveClass = isInactive ? "ts-text-inactive" : string.Empty;

            var tsItemClass = spaceEvenly ? "ts-item-space-evenly" : "ts-item";

            var highlightClass = string.Empty;

            if (isHighlightedC)
                highlightClass = "ts-text-highlighted-c";
            else if (isHighlightedB)
                highlightClass = "ts-text-highlighted-b";
            else if (isHighlightedA)
                highlightClass = "ts-text-highlighted-a";

            return $"{tsItemClass} ts-item-{name} {btnClass} {extraClass} {inactiveClass} {highlightClass}";
        }

        public static string GetItemClassByValue(string name, decimal value, bool isButton = false)
        {
            var btnClass = isButton ? "ts-item-btn" : string.Empty;

            var extraClass = value >= 0 ? "ts-background-color-plus" : "ts-background-color-minus";

            return $"ts-item ts-item-{name} {btnClass} {extraClass}";
        }

        private static string getExtraClass(SolTokenEntity solToken)
        {
            if (!solToken.HasTokens())
                return "ts-background-color-zero";

            return solToken.GetPnlCoeff() > 0
                ? "ts-background-color-plus"
                : "ts-background-color-minus";
        }
    }
}