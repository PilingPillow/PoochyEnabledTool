using PoochyEnabledTool.Utilities;

namespace PoochyEnabledTool.Helpers
{
    public static class ReadWriteCodec
    {
        /*
         * Methods related to string are found in CharMapping.
         * */

        public static long ReadLong(
            byte[] source,
            int offset,
            ByteFormat format)
        {
            int length = format.Length.GetLength();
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
            if (!format.Length.IsSigned())
            {
                return value;
            }

            int shift = (sizeof(long) * BinaryConstant.BitsPerByte) - (length * BinaryConstant.BitsPerByte);
            return (value << shift) >> shift;
        }

        public static void WriteLong(
            byte[] buffer,
            int offset,
            ByteFormat format,
            long value)
        {
            int length = format.Length.GetLength();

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
            byte[] source,
            int pointerOffset)
        {
            long address = ReadLong(
                source,
                pointerOffset,
                ByteFormat.Pointer());

            return address == 0L // null pointer
                    ? InvalidConstant.Val
                    : (int)(address - BinaryConstant.BaseAddr);
        }

        public static void WritePointer(
            byte[] buffer,
            int pointerOffset,
            int value)
        {
            long address = value == InvalidConstant.Val
                ? 0L
                : value + BinaryConstant.BaseAddr;

            WriteLong(
                buffer,
                pointerOffset,
                ByteFormat.Pointer(),
                address);
        }

        public static long ReadBit(
            byte[] source,
            int offset,
            ByteLength length,
            BitThreshold threshold)
        {
            long packed = ReadLong(
                source,
                offset,
                ByteFormat.Bit(length));

            return ValueConverter.GetBitValue(packed, threshold);
        }

        public static void WriteBit(
            byte[] buffer,
            int offset,
            ByteLength length,
            BitThreshold threshold,
            long value)
        {
            long packed = ReadLong(
                buffer,
                offset,
                ByteFormat.Bit(length));

            ValueConverter.SetBitValue(ref packed, threshold, value);

            WriteLong(
                buffer,
                offset,
                ByteFormat.Bit(length),
                packed);
        }
    }
}
