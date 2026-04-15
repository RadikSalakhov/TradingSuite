namespace TradingCoins.Infrastructure.JupiterClientServices.DTO
{
    public class JupiterSearchAuditDTO
    {
        public bool? isSus { get; set; }

        public bool? mintAuthorityDisabled { get; set; }

        public bool? freezeAuthorityDisabled { get; set; }

        public decimal? topHoldersPercentage { get; set; }

        public decimal? devBalancePercentage { get; set; }

        public decimal? devMigrations { get; set; }

        public bool? highSingleOwnership { get; set; }

        public bool? blockaidRugpull { get; set; }

        public bool? blockaidWashTrading { get; set; }

        public bool? blockaidHoneypot { get; set; }

        public bool? blockaidHiddenKeyHolder { get; set; }

        public bool HasSecurityIssues()
        {
            var result = false;

            if (!result)
                result = blockaidRugpull ?? false;

            if (!result)
                result = blockaidWashTrading ?? false;

            if (!result)
                result = blockaidHoneypot ?? false;

            if (!result)
                result = blockaidHiddenKeyHolder ?? false;

            return result;
        }
    }
}