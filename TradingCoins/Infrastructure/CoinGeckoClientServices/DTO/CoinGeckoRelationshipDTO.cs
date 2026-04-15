namespace TradingCoins.Infrastructure.CoinGeckoClientServices.DTO
{
    public class CoinGeckoRelationshipDTO
    {
        public CoinGeckoRelationshipDataDTO? data { get; set; }

        public bool TryConvertToTokenAddress(out string tokenAddress)
        {
            tokenAddress = string.Empty;

            if (data == null)
                return false;

            if (data.type != "token")
                return false;

            if (data.id == null || !data.id.StartsWith("solana_"))
                return false;

            tokenAddress = data.id.Replace("solana_", string.Empty);

            return !string.IsNullOrWhiteSpace(tokenAddress);
        }

        public bool TryConvertToDexId(out string dexId)
        {
            dexId = string.Empty;

            if (data == null)
                return false;

            if (data.type != "dex")
                return false;

            if (data.id == null || string.IsNullOrWhiteSpace(data.id))
                return false;

            dexId = data.id;

            return true;
        }
    }
}