using TradingCoins.Shared.Base;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Keys;
using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Shared.Entities
{
    public class SolTransactionHistoryEntity : BaseEntity<SolTransactionHistoryKey, SolTransactionHistoryEntity>
    {
        public string Signature
        {
            get => Key.Signature;
            set => Key.Signature = value;
        }

        public ulong Slot { get; set; }

        public DateTime BlockTime { get; set; }

        public string InputAddress { get; set; } = string.Empty;

        public string OutputAddress { get; set; } = string.Empty;

        public SolTransactionHistoryStatus Status { get; set; }

        public int InputDecimalPlaces { get; set; }

        public ulong InputPreBalanceRaw { get; set; }

        public ulong InputPostBalanceRaw { get; set; }

        public int OutputDecimalPlaces { get; set; }

        public ulong OutputPreBalanceRaw { get; set; }

        public ulong OutputPostBalanceRaw { get; set; }

        public ulong SolFeeRaw { get; set; }

        public long SolDiffRaw { get; set; }

        public SolTransactionHistoryEntity()
        {
        }

        public SolTransactionHistoryEntity(SolTransactionHistoryKey key)
            : base(key)
        {
        }

        public override bool IsValid()
        {
            if (!base.IsValid())
                return false;

            return !string.IsNullOrWhiteSpace(InputAddress) && !string.IsNullOrWhiteSpace(OutputAddress);
        }

        public decimal GetInputPreBalanceDecimal() => TradingUtilities.ConvertRawToDecimal(InputPreBalanceRaw, InputDecimalPlaces);

        public decimal GetInputPostBalanceDecimal() => TradingUtilities.ConvertRawToDecimal(InputPostBalanceRaw, InputDecimalPlaces);

        public decimal GetOutputPreBalanceDecimal() => TradingUtilities.ConvertRawToDecimal(OutputPreBalanceRaw, OutputDecimalPlaces);

        public decimal GetOutputPostBalanceDecimal() => TradingUtilities.ConvertRawToDecimal(OutputPostBalanceRaw, OutputDecimalPlaces);

        public decimal GetInputDiffDecimal() => TradingUtilities.SubtractAndConvertRawToDecimal(InputPostBalanceRaw, InputPreBalanceRaw, InputDecimalPlaces);

        public decimal GetOutputDiffDecimal() => TradingUtilities.SubtractAndConvertRawToDecimal(OutputPostBalanceRaw, OutputPreBalanceRaw, OutputDecimalPlaces);

        public decimal GetFeeDecimal() => TradingUtilities.ConvertRawToDecimalSol(SolFeeRaw);

        public decimal GetTokenPostBalanceDecimal()
        {
            if (IsSellTokenTransaction())
                return GetInputPostBalanceDecimal();

            if (IsBuyTokenTransaction())
                return GetOutputPostBalanceDecimal();

            return 0M;
        }

        public decimal GetInputDiffCoeff()
        {
            var preBalance = GetInputPreBalanceDecimal();
            if (preBalance <= 0M)
                return 0;

            return GetInputDiffDecimal() / preBalance;
        }

        public decimal GetOutputDiffCoeff()
        {
            var preBalance = GetOutputPreBalanceDecimal();
            if (preBalance <= 0M)
                return 0;

            return GetOutputDiffDecimal() / preBalance;
        }

        public bool IsSellTokenTransaction()
        {
            return IsValid() && InputAddress != GeneralConstants.SOL_TOKEN_ADDRESS && OutputAddress == GeneralConstants.SOL_TOKEN_ADDRESS;
        }

        public bool IsBuyTokenTransaction()
        {
            return IsValid() && InputAddress == GeneralConstants.SOL_TOKEN_ADDRESS && OutputAddress != GeneralConstants.SOL_TOKEN_ADDRESS;
        }

        public decimal GetPriceDecimal()
        {
            var inputDiffDecimal = GetInputDiffDecimal();
            var outputDiffDecimal = GetOutputDiffDecimal();

            if (inputDiffDecimal == 0M || outputDiffDecimal == 0M)
                return 0M;

            if (IsSellTokenTransaction())
                return Math.Abs(outputDiffDecimal / inputDiffDecimal);

            if (IsBuyTokenTransaction())
                return Math.Abs(inputDiffDecimal / outputDiffDecimal);

            return 0;
        }

        public string GetTokenAddress()
        {
            if (InputAddress != GeneralConstants.SOL_TOKEN_ADDRESS)
                return InputAddress;

            if (OutputAddress != GeneralConstants.SOL_TOKEN_ADDRESS)
                return OutputAddress;

            return string.Empty;
        }

        public void CalculateSolDiffRaw()
        {
            if (InputAddress == GeneralConstants.SOL_TOKEN_ADDRESS)
                SolDiffRaw = TradingUtilities.SubtractRawValues(InputPostBalanceRaw, InputPreBalanceRaw);// - Convert.ToInt64(SolFeeRaw);
            else if (OutputAddress == GeneralConstants.SOL_TOKEN_ADDRESS)
                SolDiffRaw = TradingUtilities.SubtractRawValues(OutputPostBalanceRaw, OutputPreBalanceRaw);// - Convert.ToInt64(SolFeeRaw);
        }

        public static SolTransactionHistoryEntity Create(string signature)
        {
            if (string.IsNullOrWhiteSpace(signature))
                throw new ArgumentException("Can't be null and empty", nameof(signature));

            return new SolTransactionHistoryEntity
            {
                Signature = signature
            };
        }
    }
}