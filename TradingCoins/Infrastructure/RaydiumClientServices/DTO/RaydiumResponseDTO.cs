using TradingCoins.Shared;
using TradingCoins.Shared.Entities;

namespace TradingCoins.Infrastructure.RaydiumClientServices.DTO
{
    public class RaydiumResponseDTO
    {
        public string? id { get; set; }

        public bool success { get; set; }

        public RaydiumResponseDataContainerDTO? data { get; set; }

        public SolTokenExtraDataEntity? ToSolTokenExtraDataEntity()
        {
            if (string.IsNullOrWhiteSpace(id))
                return null;

            if (!success)
                return null;

            if (data == null || data.data == null || data.data.Length == 0)
                return null;

            var poolData = data.data[0];
            if (poolData == null)
                return null;

            var poolId = poolData.id;
            if (string.IsNullOrWhiteSpace(poolId))
                return null;

            var mintA = poolData.mintA?.address;
            var mintB = poolData.mintB?.address;

            string? address;
            if (mintA == GeneralConstants.SOL_TOKEN_ADDRESS && mintB != GeneralConstants.SOL_TOKEN_ADDRESS)
                address = mintB;
            else if (mintA != GeneralConstants.SOL_TOKEN_ADDRESS && mintB == GeneralConstants.SOL_TOKEN_ADDRESS)
                address = mintA;
            else
                return null;

            if (string.IsNullOrWhiteSpace(address))
                return null;

            var result = SolTokenExtraDataEntity.Create(address);

            result.PoolId = poolId;
            result.BurnCoeff = poolData.burnPercent / 100M;

            return result;
        }
    }
}