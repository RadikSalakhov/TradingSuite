using System.Net;

namespace TradingCoins.Shared.Utilitis
{
    public static class TradingUtilities
    {
        public static string GetShortAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return string.Empty;

            if (address.Length <= 8)
                return address;

            return $"{string.Concat(address.Take(4))}...{string.Concat(address.TakeLast(4))}";
        }

        public static ulong ConvertDecimalToRawSol(decimal decimalValue)
        {
            return ConvertDecimalToRaw(decimalValue, GeneralConstants.SOL_DECIMAL_PLACES);
        }

        public static decimal ConvertRawToDecimalSol(ulong rawValue)
        {
            return ConvertRawToDecimal(rawValue, GeneralConstants.SOL_DECIMAL_PLACES);
        }

        public static decimal ConvertRawToDecimalSol(long rawValue)
        {
            return ConvertRawToDecimal(rawValue, GeneralConstants.SOL_DECIMAL_PLACES);
        }

        public static ulong ConvertDecimalToRaw(decimal decimalValue, int decimalPlaces)
        {
            if (decimalValue <= 0)
                return 0;

            if (decimalPlaces <= 0)
                return (ulong)decimalValue;

            return (ulong)(decimalValue * (decimal)Math.Pow(10, decimalPlaces));
        }

        public static decimal ConvertRawToDecimal(long rawValue, int decimalPlaces)
        {
            if (decimalPlaces <= 0)
                return rawValue;

            return rawValue / (decimal)Math.Pow(10, decimalPlaces);
        }

        public static decimal ConvertRawToDecimal(ulong rawValue, int decimalPlaces)
        {
            if (decimalPlaces <= 0)
                return rawValue;

            return rawValue / (decimal)Math.Pow(10, decimalPlaces);
        }

        public static long SubtractRawValues(ulong minuendRawValue, ulong subtrahendRawValue)
        {
            return minuendRawValue >= subtrahendRawValue
                ? (long)(minuendRawValue - subtrahendRawValue)
                : -(long)(subtrahendRawValue - minuendRawValue);
        }

        public static decimal SubtractAndConvertRawToDecimalSol(ulong minuendRawValue, ulong subtrahendRawValue)
        {
            return SubtractAndConvertRawToDecimal(minuendRawValue, subtrahendRawValue, GeneralConstants.SOL_DECIMAL_PLACES);
        }

        public static decimal SubtractAndConvertRawToDecimal(ulong minuendRawValue, ulong subtrahendRawValue, int decimalPlaces)
        {
            return ConvertRawToDecimal(minuendRawValue, decimalPlaces) - ConvertRawToDecimal(subtrahendRawValue, decimalPlaces);
        }
    }
}