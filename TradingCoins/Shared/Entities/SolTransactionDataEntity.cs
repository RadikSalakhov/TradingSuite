using TradingCoins.Shared.Base;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Shared.Entities
{
    public class SolTransactionDataEntity : BaseEntity<SolTransactionDataKey, SolTransactionDataEntity>
    {
        public string Signature
        {
            get => Key.Signature;
            set => Key.Signature = value;
        }

        public byte[] Bytes { get; set; } = [];

        public SolTransactionDataEntity()
        {
        }

        public SolTransactionDataEntity(SolTransactionDataKey key)
            : base(key)
        {
        }

        public static SolTransactionDataEntity Create(string signature)
        {
            if (string.IsNullOrWhiteSpace(signature))
                throw new ArgumentException("Can't be null and empty", nameof(signature));

            return new SolTransactionDataEntity
            {
                Signature = signature
            };
        }
    }
}