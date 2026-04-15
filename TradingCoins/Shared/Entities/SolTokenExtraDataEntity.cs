using TradingCoins.Shared.Base;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Shared.Entities
{
    public class SolTokenExtraDataEntity : BaseEntity<SolTokenExtraDataKey, SolTokenExtraDataEntity>
    {
        public string Address
        {
            get => Key.Address;
            set => Key.Address = value;
        }

        public string PoolId { get; set; } = string.Empty;

        public decimal BurnCoeff { get; set; }

        public bool HasBurnCoeff => !string.IsNullOrWhiteSpace(PoolId);

        public SolTokenExtraDataEntity()
        {
        }

        public SolTokenExtraDataEntity(SolTokenExtraDataKey key)
            : base(key)
        {
        }

        public static SolTokenExtraDataEntity Create(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Can't be null and empty", nameof(address));

            var entity = new SolTokenExtraDataEntity
            {
                Address = address
            };

            return entity;
        }
    }
}