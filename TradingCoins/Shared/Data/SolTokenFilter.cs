using TradingCoins.Shared.Entities;

namespace TradingCoins.Shared.Data
{
    public class SolTokenFilter
    {
        public SolTokenFilterRange? PC_M5 { get; set; }
        public SolTokenFilterRange? PC_H1 { get; set; }
        public SolTokenFilterRange? PC_H6 { get; set; }
        public SolTokenFilterRange? PC_H24 { get; set; }

        public SolTokenFilterRange? TX_M5 { get; set; }
        public SolTokenFilterRange? TX_H1 { get; set; }
        public SolTokenFilterRange? TX_H6 { get; set; }
        public SolTokenFilterRange? TX_H24 { get; set; }

        public SolTokenFilterRange? PNL { get; set; }

        public SolTokenFilterRange? LocalPNL { get; set; }

        public bool? HasOrganicScore { get; set; }

        public bool IsSuspended { get; set; }

        public bool IsParked { get; set; }

        public bool IsObsolete { get; set; }

        public bool Validate(SolTokenEntity solToken)
        {
            if (solToken == null)
                return false;

            if (solToken.SolTokenInfo.HasSecurityIssues)
                return false;

            //PC
            if (PC_M5 != null && !PC_M5.Validate(solToken.SolTokenInfo.PriceChange.M5))
                return false;

            if (PC_H1 != null && !PC_H1.Validate(solToken.SolTokenInfo.PriceChange.H1))
                return false;

            if (PC_H6 != null && !PC_H6.Validate(solToken.SolTokenInfo.PriceChange.H6))
                return false;

            if (PC_H24 != null && !PC_H24.Validate(solToken.SolTokenInfo.PriceChange.H24))
                return false;

            //TX
            if (TX_M5 != null && !TX_M5.Validate(solToken.SolTokenInfo.TxnsTotal.M5))
                return false;

            if (TX_H1 != null && !TX_H1.Validate(solToken.SolTokenInfo.TxnsTotal.H1))
                return false;

            if (TX_H6 != null && !TX_H6.Validate(solToken.SolTokenInfo.TxnsTotal.H6))
                return false;

            if (TX_H24 != null && !TX_H24.Validate(solToken.SolTokenInfo.TxnsTotal.H24))
                return false;

            //PNL
            if (PNL != null && !PNL.Validate(solToken.GetPnlCoeff()))
                return false;

            if (LocalPNL != null && !LocalPNL.Validate(solToken.GetLocalPnlCoeff()))
                return false;

            //Flags
            if (HasOrganicScore.HasValue && HasOrganicScore.Value != solToken.SolTokenInfo.HasOrganicScore())
                return false;

            if (IsSuspended != solToken.SolTokenSettings.IsSuspended)
                return false;

            if (IsParked != solToken.SolTokenSettings.IsParked)
                return false;

            if (IsObsolete != solToken.SolTokenSettings.IsObsolete)
                return false;

            return true;
        }
    }
}