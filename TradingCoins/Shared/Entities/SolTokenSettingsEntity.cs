using TradingCoins.Shared.Base;
using TradingCoins.Shared.Keys;

namespace TradingCoins.Shared.Entities
{
    public class SolTokenSettingsEntity : BaseEntity<SolTokenSettingsKey, SolTokenSettingsEntity>
    {
        public string Address
        {
            get => Key.Address;
            set => Key.Address = value;
        }

        public bool TradingBotEnabled { get; set; }

        public bool IsFavorite { get; set; }

        public DateTime IsFavoriteLastDT { get; set; }

        public bool IsLiquidityCompliant { get; set; }

        public bool IsTrending { get; set; }

        public bool IsBookmarked { get; set; }

        public bool IsFrozen { get; set; }

        public bool IsSuspended { get; set; }

        public bool IsParked { get; set; }

        public bool IsObsolete { get; set; }

        public bool IsMarkedSPO => IsSuspended || IsParked || IsObsolete;

        public SolTokenSettingsEntity()
        {
        }

        public SolTokenSettingsEntity(SolTokenSettingsKey key)
            : base(key)
        {
        }

        public bool IsAnyFlagSet()
        {
            return
                IsFavorite ||
                IsTrending ||
                IsBookmarked ||
                IsFrozen;
        }

        public int GetPriority()
        {
            if (IsObsolete)
                return 2;

            if (IsSuspended)
                return 1;

            return 0;
        }

        public void SetIsFavorite(bool isFavorite)
        {
            IsFavorite = isFavorite;

            if (isFavorite)
                IsFavoriteLastDT = DateTime.UtcNow;
        }

        public void ToggleIsFavorite()
        {
            SetIsFavorite(!IsFavorite);
        }

        public static SolTokenSettingsEntity Create(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Can't be null and empty", nameof(address));

            return new SolTokenSettingsEntity
            {
                Address = address
            };
        }
    }
}