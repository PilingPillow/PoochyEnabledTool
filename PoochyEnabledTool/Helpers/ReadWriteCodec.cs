using PoochyEnabledTool.Utilities;

namespace PoochyEnabledTool.Helpers
{
    public static class ReadWriteCodec
    {
        public static long ReadLong(
            this byte[] source,
            int offset,
            IntegerFormat format)
        {
            int length = (int)format.Length;
            long value = 0;

            // Order
            if (format.Order == ByteOrder.LittleEndian)
            {
                for (int i = 0; i < length; i++)
                {
                    value |= (long)source[offset + i] << (i * BinaryConstant.BitsPerByte);
                }
            }
            else
            {
                for (int i = 0; i < length; i++)
                {
                    value = (value << BinaryConstant.BitsPerByte) | source[offset + i];
                }
            }

            // Signedness
            if (format.Signedness == ByteSignedness.Unsigned)
            {
                return value;
            }

            int shift = (sizeof(long) * BinaryConstant.BitsPerByte) - (length * BinaryConstant.BitsPerByte);
            return (value << shift) >> shift;
        }

        public static void WriteLong(
            this byte[] buffer,
            int offset,
            IntegerFormat format,
            long value)
        {
            int length = (int)format.Length;

            for (int i = 0; i < length; i++)
            {
                int index = format.Order == ByteOrder.LittleEndian
                    ? i
                    : length - 1 - i;
                int shift = index * BinaryConstant.BitsPerByte;
                buffer[offset + i] = (byte)(value >> shift);
            }
        }
    }
}
