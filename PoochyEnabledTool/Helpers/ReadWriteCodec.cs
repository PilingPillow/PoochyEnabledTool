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

        public static int ReadPointer(
            this byte[] source,
            int pointerOffset)
        {
            long addr = ReadLong(
                source,
                pointerOffset,
                new IntegerFormat(
                    ByteLength.Bytes4,
                    ByteSignedness.Unsigned,
                    ByteOrder.LittleEndian));

            return addr == 0L // null pointer
                    ? InvalidConstant.Val
                    : (int)(addr - BinaryConstant.BaseAddr);
        }

        public static void WritePointer(
            this byte[] source,
            int pointerOffset,
            int value)
        {
            long addr = value == InvalidConstant.Val
                ? 0L
                : value + BinaryConstant.BaseAddr;

            source.WriteLong(
                pointerOffset,
                new IntegerFormat(
                    ByteLength.Bytes4,
                    ByteSignedness.Unsigned,
                    ByteOrder.LittleEndian),
                addr);
        }
    }
}
