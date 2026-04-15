using TradingCoins.Shared.Entities;

namespace TradingCoins.Shared.Settings
{
    public class ThresholdSettings : BaseSettings<ThresholdSettings>
    {
        public decimal PnlMinusThreshold { get; set; } = -0.9M;
        public decimal PnlPlusThreshold { get; set; } = 1M;

        public decimal LocalAMinusThreshold { get; set; } = -0.5M;
        public decimal LocalAPlusThreshold { get; set; } = 1.0M;

        public decimal LocalBMinusThreshold { get; set; } = -0.95M;
        public decimal LocalBPlusThreshold { get; set; } = 1.5M;

        public decimal LocalMMinusThreshold { get; set; } = -0.75M;
        public decimal LocalMPlusThreshold { get; set; } = 0.75M;

        public decimal ChangeAMinusThreshold { get; set; } = -0.9M;
        public decimal ChangeAPlusThreshold { get; set; } = 1M;

        public decimal ChangeBMinusThreshold { get; set; } = -0.95M;
        public decimal ChangeBPlusThreshold { get; set; } = 2M;

        public bool ValidatePnlThreshold(SolTokenEntity? solToken, ServerSettings serverSettings) => ComparePnlThreshold(solToken, serverSettings) != 0;

        public bool ValidateLocalAThreshold(SolTokenEntity? solToken, ServerSettings serverSettings) => CompareLocalAThreshold(solToken, serverSettings) != 0;

        public bool ValidateLocalBThreshold(SolTokenEntity? solToken, ServerSettings serverSettings) => CompareLocalBThreshold(solToken, serverSettings) != 0;

        public bool ValidateLocalMThreshold(SolTokenEntity? solToken, ServerSettings serverSettings) => CompareLocalMThreshold(solToken, serverSettings) != 0;

        public bool ValidateChangeAThreshold(SolTokenEntity? solToken, ServerSettings serverSettings) => CompareChangeAThreshold(solToken, serverSettings) != 0;

        public bool ValidateChangeBThreshold(SolTokenEntity? solToken, ServerSettings serverSettings) => CompareChangeBThreshold(solToken, serverSettings) != 0;

        public bool ValidateSuspendedTransactionsThreshold(SolTokenEntity? solToken, ServerSettings serverSettings)
        {
            if (solToken == null)
                return false;

            if (!solToken.SolTokenSettings.IsSuspended)
                return false;

            return solToken.SolTokenInfo.TxnsTotal.H24 >= serverSettings.Limit.TxnsH24;
        }

        public bool ValidateAnyThreshold(SolTokenEntity? solToken, ServerSettings serverSettings)
        {
            return ValidatePnlThreshold(solToken, serverSettings) ||
                ValidateLocalAThreshold(solToken, serverSettings) ||
                ValidateLocalBThreshold(solToken, serverSettings) ||
                ValidateLocalMThreshold(solToken, serverSettings) ||
                ValidateChangeAThreshold(solToken, serverSettings) ||
                ValidateChangeBThreshold(solToken, serverSettings);
        }

        public int ComparePnlThreshold(SolTokenEntity? solToken, ServerSettings serverSettings)
        {
            if (solToken == null || !solToken.IsValid())
                return 0;

            var pnlCoeff = solToken.GetPnlCoeff();
            if (PnlMinusThreshold > -1M && pnlCoeff <= PnlMinusThreshold)
                return -1;

            if (pnlCoeff >= PnlPlusThreshold)
                return 1;

            return 0;
        }

        public int CompareLocalAThreshold(SolTokenEntity? solToken, ServerSettings serverSettings)
        {
            if (solToken == null || !solToken.IsValid() || solToken.LastSolTransaction == null)
                return 0;

            var localPnlCoeff = solToken.GetLocalPnlCoeff();
            if (LocalAMinusThreshold > -1M && localPnlCoeff <= LocalAMinusThreshold && solToken.LastSolTransaction.IsSellTokenTransaction())
                return -1;

            if (localPnlCoeff >= LocalAPlusThreshold && solToken.LastSolTransaction.IsBuyTokenTransaction())
                return 1;

            return 0;
        }

        public int CompareLocalBThreshold(SolTokenEntity? solToken, ServerSettings serverSettings)
        {
            if (solToken == null || !solToken.IsValid() || solToken.LastSolTransaction == null)
                return 0;

            var localPnlCoeff = solToken.GetLocalPnlCoeff();
            if (LocalBMinusThreshold > -1M && localPnlCoeff <= LocalBMinusThreshold && solToken.LastSolTransaction.IsBuyTokenTransaction())
                return -1;

            if (localPnlCoeff >= LocalBPlusThreshold && solToken.LastSolTransaction.IsSellTokenTransaction())
                return 1;

            return 0;
        }

        public int CompareLocalMThreshold(SolTokenEntity? solToken, ServerSettings serverSettings)
        {
            if (solToken == null || !solToken.IsValid() || solToken.LastSolTransaction == null)
                return 0;

            var localPnlMedianCoeff = solToken.GetLocalPnlMedianCoeff();
            if (LocalMMinusThreshold > -1M && localPnlMedianCoeff <= LocalMMinusThreshold)
                return -1;

            if (localPnlMedianCoeff >= LocalMPlusThreshold)
                return 1;

            return 0;
        }

        public int CompareChangeAThreshold(SolTokenEntity? solToken, ServerSettings serverSettings)
        {
            if (solToken == null || !solToken.IsValid() || solToken.LastSolTransaction == null)
                return 0;

            var changeCoeff = solToken.GetChangeCoeff();

            if (ChangeAMinusThreshold > -1M && changeCoeff <= ChangeAMinusThreshold && solToken.LastSolTransaction.IsSellTokenTransaction())
                return -1;

            if (changeCoeff >= ChangeAPlusThreshold && solToken.LastSolTransaction.IsBuyTokenTransaction())
                return 1;

            return 0;
        }

        public int CompareChangeBThreshold(SolTokenEntity? solToken, ServerSettings serverSettings)
        {
            if (solToken == null || !solToken.IsValid() || solToken.LastSolTransaction == null)
                return 0;

            var changeCoeff = solToken.GetChangeCoeff();

            if (ChangeBMinusThreshold > -1M && changeCoeff <= ChangeBMinusThreshold && solToken.LastSolTransaction.IsBuyTokenTransaction())
                return -1;

            if (changeCoeff >= ChangeBPlusThreshold && solToken.LastSolTransaction.IsSellTokenTransaction())
                return 1;

            return 0;
        }

        public void IncrementPnlMinusThreshold(bool incrementUp)
        {
            const decimal STEP = 0.05M;
            PnlMinusThreshold = Math.Min(PnlMinusThreshold + (incrementUp ? STEP : -STEP), -STEP);
        }

        public void IncrementPnlPlusThreshold(bool incrementUp)
        {
            const decimal STEP = 0.05M;
            PnlPlusThreshold = Math.Max(PnlPlusThreshold + (incrementUp ? STEP : -STEP), STEP);
        }

        public void IncrementLocalAMinusThreshold(bool incrementUp)
        {
            const decimal STEP = 0.05M;
            LocalAMinusThreshold = Math.Min(LocalAMinusThreshold + (incrementUp ? STEP : -STEP), -STEP);
        }

        public void IncrementLocalAPlusThreshold(bool incrementUp)
        {
            const decimal STEP = 0.05M;
            LocalAPlusThreshold = Math.Max(LocalAPlusThreshold + (incrementUp ? STEP : -STEP), STEP);
        }

        public void IncrementLocalBMinusThreshold(bool incrementUp)
        {
            const decimal STEP = 0.05M;
            LocalBMinusThreshold = Math.Min(LocalBMinusThreshold + (incrementUp ? STEP : -STEP), -STEP);
        }

        public void IncrementLocalBPlusThreshold(bool incrementUp)
        {
            const decimal STEP = 0.05M;
            LocalBPlusThreshold = Math.Max(LocalBPlusThreshold + (incrementUp ? STEP : -STEP), STEP);
        }

        public void IncrementLocalMMinusThreshold(bool incrementUp)
        {
            const decimal STEP = 0.05M;
            LocalMMinusThreshold = Math.Min(LocalMMinusThreshold + (incrementUp ? STEP : -STEP), -STEP);
        }

        public void IncrementLocalMPlusThreshold(bool incrementUp)
        {
            const decimal STEP = 0.05M;
            LocalMPlusThreshold = Math.Max(LocalMPlusThreshold + (incrementUp ? STEP : -STEP), STEP);
        }

        public void IncrementChangeAMinusThreshold(bool incrementUp)
        {
            const decimal STEP = 0.05M;
            ChangeAMinusThreshold = Math.Min(ChangeAMinusThreshold + (incrementUp ? STEP : -STEP), -STEP);
        }

        public void IncrementChangeAPlusThreshold(bool incrementUp)
        {
            const decimal STEP = 0.05M;
            ChangeAPlusThreshold = Math.Max(ChangeAPlusThreshold + (incrementUp ? STEP : -STEP), STEP);
        }

        public void IncrementChangeBMinusThreshold(bool incrementUp)
        {
            const decimal STEP = 0.05M;
            ChangeBMinusThreshold = Math.Min(ChangeBMinusThreshold + (incrementUp ? STEP : -STEP), -STEP);
        }

        public void IncrementChangeBPlusThreshold(bool incrementUp)
        {
            const decimal STEP = 0.05M;
            ChangeBPlusThreshold = Math.Max(ChangeBPlusThreshold + (incrementUp ? STEP : -STEP), STEP);
        }
    }
}