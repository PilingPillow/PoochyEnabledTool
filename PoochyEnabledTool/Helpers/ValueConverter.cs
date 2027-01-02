using System;
using System.Text;
using PoochyEnabledTool.Utilities;

namespace PoochyEnabledTool.Helpers
{
    public static class ValueConverter
    {
        public static long GetBitValue(
            long packed,
            BitThreshold threshold)
        {
            long mask = (1L << threshold.Length) - 1L;
            return (packed >> threshold.Offset) & mask;
        }

        public static void SetBitValue(
            ref long packed,
            BitThreshold threshold,
            long value)
        {
            long originalMask = (1L << threshold.Length) - 1L;
            long shiftedMask = originalMask << threshold.Offset;

            // Clear target bits and apply the new value
            packed = (packed & ~shiftedMask)
                    | ((value & originalMask) << threshold.Offset);
        }

        /// <summary>
        /// Removes all whitespace from the string.
        /// If the result is empty, can return a single space.
        /// </summary>
        public static string RemoveSpace(this string str, bool spaceIfEmpty = false)
        {
            string validStr = str ?? "";
            var sb = new StringBuilder();

            foreach (char c in validStr)
            {
                if (!char.IsWhiteSpace(c))
                {
                    sb.Append(c);
                }
            }

            return sb.Length == 0 && spaceIfEmpty
                ? " "
                : sb.ToString();
        }

        /// <summary>
        /// Parses the string as a hex. 
        /// Returns <see cref="InvalidConstant.Val"/> if the string is null or whitespace.
        /// </summary>
        public static int ParseHexToInt(this string str) =>
            string.IsNullOrWhiteSpace(str)
                ? InvalidConstant.Val
                : Convert.ToInt32(str.RemoveSpace(), BinaryConstant.HexBase);

        /// <summary>
        /// Converts the integer to a hex string padded to the number of digits.
        /// Returns an empty string if the value equals <see cref="InvalidConstant.Val"/>.
        /// </summary>
        public static string ToHexString(this int val, int digits = BinaryConstant.OffsetDigits) =>
            val == InvalidConstant.Val
                ? string.Empty
                : val.ToString($"X{digits}");

        /// <summary>
        /// Returns a new byte array aligned to a multiple of 4 bytes.
        /// </summary>
        public static byte[] Align(this byte[] source, byte pad = CharConstant.Padding)
        {
            byte[] vaildArray = source ?? Array.Empty<byte>();

            int padCount = -vaildArray.Length & (sizeof(int) - 1);
            if (padCount == 0)
            {
                return vaildArray;
            }

            int newLength = vaildArray.Length + padCount;
            byte[] result = new byte[newLength];
            Buffer.BlockCopy(vaildArray, 0, result, 0, vaildArray.Length);

            // If padding char is not default
            if (pad != CharConstant.Padding)
            {
                for (int i = vaildArray.Length; i < newLength; i++)
                {
                    result[i] = pad;
                }
            }

            return result;
        }
    }
}
