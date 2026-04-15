namespace TradingCoins.Shared
{
    public static class GeneralConstants
    {
        public const string PROFIT_TOKEN_ADDRESS_A = "44TD9DFaJMQAnQSorQF6KxzbKbLHZureSwe4J3oawray";//$TLOOP

        public const string PROFIT_TOKEN_ADDRESS_B = "BEXfL9szjTFLFKZYwwUoJEGXm5L9SPcfJXg9TwoLpray";//$BUBBLES

        public static IReadOnlyCollection<string> ProfitTokens = new[]
        {
            PROFIT_TOKEN_ADDRESS_A,
            PROFIT_TOKEN_ADDRESS_B
        };

        //public const string PROFIT_TOKEN_ADDRESS = "DkaYnFymnKn2a84AXndnvwamqQ3w9tgu2dx2ZPYnWray";//$SOLBOT
        //public const string PROFIT_TOKEN_ADDRESS = "DktCZpBZyVJyi2qwdjbL3uDwfoJjYjUKmw4SHf5Toray";//$CRZYBUB

        public const string SOL_TOKEN_ADDRESS = "So11111111111111111111111111111111111111112";

        public const string TRX_TOKEN_ADDRESS = "GbbesPbaYh5uiAZSYNXTc7w9jty1rpg3P9L4JeN4LkKc";

        public const string USDT_TOKEN_ADDRESS = "Es9vMFrzaCERmJfrF4H2FYD4KCoNkY11McCe8BenwNYB";

        public const string WBTC_TOKEN_ADDRESS = "3NZ9JMVBmGAqocybic2c7LQCJScmgsAZ6vQqTDzcqmJh";

        public const string WETH_TOKEN_ADDRESS = "7vfCXTUXx5WJV5JADk17DUJ4ksgau7utNKj4b963voxs";

        //public const string USDC_TOKEN_ADDRESS = "EPjFWdd5AufqSSqeM2qN1xzybapC8G4wEGGkZwyTDt1v";

        //public const string WETH2_TOKEN_ADDRESS = "HktfL7iwGKT5QHjywQkcDnZXScoh811k7akrMZJkCcEF";

        public const int SOL_DECIMAL_PLACES = 9;

        public const int DEFAULT_SLIPPAGE_BPS = 1 * 100;

        public const decimal MINIMAL_SOL_VALUE = 0.0005M;

        public const decimal MINIMAL_LIQUIDITY_USD = 3000;

        public const int JUPITER_MAX_ADDRESSES = 100;

        public const int RETRIES_AMOUNT_MIN = 4;
        public const int RETRIES_AMOUNT_MAX = 20;
        public const decimal RETRIES_DELAY_MIN = 15 * 60;
        public const decimal RETRIES_DELAY_MAX = 24 * 60 * 60;

        public const int ZERO_ORGANIC_SCORE_AGE_SECONDS = 1 * 60;
        public const int SUSPENDED_OBSOLETE_AGE_SECONDS = 3 * 60;
        public const int EXPIRATION_AGE_SECONDS = 5 * 60;

        public static string GetSymbol(string address)
        {
            switch (address)
            {
                case SOL_TOKEN_ADDRESS: return "SOL";
                case TRX_TOKEN_ADDRESS: return "TRX";
                case USDT_TOKEN_ADDRESS: return "USDT";
                case WBTC_TOKEN_ADDRESS: return "BTC";
                case WETH_TOKEN_ADDRESS: return "ETH";
                default:
                    return address;
            }
        }

        public static HashSet<string> GetSpecialTokenAddresses()
        {
            return new HashSet<string>
            {
                SOL_TOKEN_ADDRESS,
                USDT_TOKEN_ADDRESS,
                TRX_TOKEN_ADDRESS,
                "7dHbWXmci3dT8UFYWYZweBLXgycu7Y3iL6trKn1Y7ARj",//stSOL
                "J1toso1uCk3RLmjorhTtrVwY9HJ7X8V9yYac6Y7kGCPn",//JitoSOL
                "EPjFWdd5AufqSSqeM2qN1xzybapC8G4wEGGkZwyTDt1v",//USDC
                "CeaZcxBNLpJWtxzt58qQmfMBtJY8pQLvursXTJYGQpbN",//CBBTC
                "cbbtcf3aa214zXHbiAZQwf4122FBYbraNdFqgw4iMij",//CBBTC
                "4k3Dyjzvzp8eMZWUXbBCjEvwSkkk59S5iCNLY3QrkX6R",//RAY
                "27G8MtK7VtTcCHkpASjSDdkWWYfoqT6ggEuKidVJidD4",//JLP
            };
        }

        public static HashSet<string> GetTokensIgnoredInTransaction()
        {
            return new HashSet<string>
            {
                "7dHbWXmci3dT8UFYWYZweBLXgycu7Y3iL6trKn1Y7ARj",//stSOL
                "J1toso1uCk3RLmjorhTtrVwY9HJ7X8V9yYac6Y7kGCPn",//JitoSOL
                "EPjFWdd5AufqSSqeM2qN1xzybapC8G4wEGGkZwyTDt1v",//USDC
                "4k3Dyjzvzp8eMZWUXbBCjEvwSkkk59S5iCNLY3QrkX6R",//RAY
            };
        }
    }
}