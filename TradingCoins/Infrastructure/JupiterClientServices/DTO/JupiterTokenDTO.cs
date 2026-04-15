using TradingCoins.Shared.Entities;

namespace TradingCoins.Infrastructure.JupiterClientServices.DTO
{
    public class JupiterTokenDTO
    {
        public string? address { get; set; }

        public int? chainId { get; set; }

        public int? decimals { get; set; }

        public string? name { get; set; }

        public string? symbol { get; set; }

        public string? logoURI { get; set; }

        //public SolTokenEntity? ToSolTokenEntity()
        //{
        //    if (string.IsNullOrWhiteSpace(address))
        //        return null;

        //    if (!decimals.HasValue || decimals.Value <= 0)
        //        return null;

        //    if (string.IsNullOrWhiteSpace(symbol))
        //        return null;

        //    return new SolTokenEntity
        //    {
        //        Address = address ?? string.Empty,
        //        DecimalPlaces = decimals.Value,

        //    };
        //}
    }
}