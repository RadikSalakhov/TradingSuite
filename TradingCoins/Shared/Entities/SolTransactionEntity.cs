using TradingCoins.Shared.Base;
using TradingCoins.Shared.Data;
using TradingCoins.Shared.Keys;
using TradingCoins.Shared.Utilitis;

namespace TradingCoins.Shared.Entities
{
    public class SolTransactionEntity : BaseEntity<SolTransactionKey, SolTransactionEntity>
    {
        public string Signature
        {
            get => Key.Signature;
            set => Key.Signature = value;
        }

        public string InputAddress { get; set; } = string.Empty;

        public string OutputAddress { get; set; } = string.Empty;

        public SolTransactionStatus SolTransactionStatus { get; set; }

        public string SolTransactionError { get; set; } = string.Empty;

        public ulong LastValidBlockHeight { get; set; }

        public DateTime LastSendTransactionDT { get; set; }

        public int InputDecimalPlaces { get; set; }

        public ulong InputPreBalanceRaw { get; set; }

        public ulong InputPostBalanceRaw { get; set; }

        public int OutputDecimalPlaces { get; set; }

        public ulong OutputPreBalanceRaw { get; set; }

        public ulong OutputPostBalanceRaw { get; set; }

        public ulong SolFeeRaw { get; set; }

        public long SolDiffRaw { get; set; }

        public SolTransactionDataEntity? SolTransactionData { get; set; }

        public SolTransactionEntity()
        {
        }

        public SolTransactionEntity(SolTransactionKey key)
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

        public bool IsExpired(ulong lastValidBlockHeight, bool useExtraBlocks = false)
        {
            var extraBlocks = (ulong)(useExtraBlocks ? 25 : 0);//50
            return lastValidBlockHeight >= (LastValidBlockHeight + extraBlocks);
        }

        public bool IsSellTokenTransaction()
        {
            return IsValid() && InputAddress != GeneralConstants.SOL_TOKEN_ADDRESS && OutputAddress == GeneralConstants.SOL_TOKEN_ADDRESS;
        }

        public bool IsBuyTokenTransaction()
        {
            return IsValid() && InputAddress == GeneralConstants.SOL_TOKEN_ADDRESS && OutputAddress != GeneralConstants.SOL_TOKEN_ADDRESS;
        }

        public bool WasProcessed()
        {
            return SolTransactionStatus != SolTransactionStatus.Created && SolTransactionStatus != SolTransactionStatus.Processing;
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

        //public decimal GetPriceWithoutFeeDecimal()
        //{
        //    var inputDiffDecimal = GetInputDiffDecimal();
        //    var outputDiffDecimal = GetOutputDiffDecimal();

        //    if (IsSellTokenTransaction())
        //        outputDiffDecimal += GetFeeDecimal();

        //    if (IsBuyTokenTransaction())
        //        inputDiffDecimal += GetFeeDecimal();

        //    if (inputDiffDecimal == 0M || outputDiffDecimal == 0M)
        //        return 0M;

        //    if (IsSellTokenTransaction())
        //        return Math.Abs(outputDiffDecimal / inputDiffDecimal);

        //    if (IsBuyTokenTransaction())
        //        return Math.Abs(inputDiffDecimal / outputDiffDecimal);

        //    return 0;
        //}

        public long GetRemainingBlocks(ulong lastValidBlockHeight)
        {
            return (long)(LastValidBlockHeight - lastValidBlockHeight);
        }

        public string GetTokenAddress()
        {
            if (InputAddress != GeneralConstants.SOL_TOKEN_ADDRESS)
                return InputAddress;

            if (OutputAddress != GeneralConstants.SOL_TOKEN_ADDRESS)
                return OutputAddress;

            return string.Empty;
        }

        public string GetDiffDescription(string tokenSymbol)
        {
            var inputSymbol = InputAddress == GeneralConstants.SOL_TOKEN_ADDRESS ? "SOL" : tokenSymbol;
            var outputSymbol = OutputAddress == GeneralConstants.SOL_TOKEN_ADDRESS ? "SOL" : tokenSymbol;

            var dtStr = UpdateDT.ToString("yyyy-MM-dd HH:mm:ss");
            var inputStr = CommonUtilities.ToDefaultString(GetInputDiffDecimal(), includeSign: true, compressValue: true);
            var outputStr = CommonUtilities.ToDefaultString(GetOutputDiffDecimal(), includeSign: true, compressValue: true);
            //var feeStr = CommonUtilities.ToDefaultString(-GetFeeDecimal(), includeSign: true, compressValue: true, append: ":SOL");

            return $"{dtStr}\n{inputSymbol}: {inputStr}\n{outputSymbol}: {outputStr}";
        }

        public void CalculateSolDiffRaw()
        {
            if (InputAddress == GeneralConstants.SOL_TOKEN_ADDRESS)
                SolDiffRaw = TradingUtilities.SubtractRawValues(InputPostBalanceRaw, InputPreBalanceRaw) - Convert.ToInt64(SolFeeRaw);
            else if (OutputAddress == GeneralConstants.SOL_TOKEN_ADDRESS)
                SolDiffRaw = TradingUtilities.SubtractRawValues(OutputPostBalanceRaw, OutputPreBalanceRaw) - Convert.ToInt64(SolFeeRaw);
        }

        public static SolTransactionEntity Create(string signature)
        {
            if (string.IsNullOrWhiteSpace(signature))
                throw new ArgumentException("Can't be null and empty", nameof(signature));

            return new SolTransactionEntity
            {
                Signature = signature
            };
        }
    }
}