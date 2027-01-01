using PoochyEnabledTool.Utilities;

namespace PoochyEnabledTool.Helpers
{
    public enum ByteLength
    {
        Byte,
        SByte,
        UInt16,
        Int16,
        UInt32,
        Int32,
        Variable,
    }

    public static class ByteLengthExtensions
    {
        public static int GetLength(this ByteLength length)
        {
            switch (length)
            {
                case ByteLength.Byte:
                case ByteLength.SByte:
                    return sizeof(byte);

                case ByteLength.UInt16:
                case ByteLength.Int16:
                    return sizeof(ushort);

                case ByteLength.UInt32:
                case ByteLength.Int32:
                    return sizeof(uint);

                default:
                    return InvalidConstant.Val;
            }
        }

        public static bool IsSigned(this ByteLength length) =>
            length is ByteLength.SByte 
            || length is ByteLength.Int16 
            || length is ByteLength.Int32;
    }

    public enum ByteOrder
    {
        LittleEndian,
        BigEndian,
    }

    public enum StringLength
    {
        Max,
        Allowed,
    }

    public readonly struct BitThreshold
    {
        public int Offset { get; }
        public int Length { get; }

        public BitThreshold(
            int offset,
            int length)
        {
            Offset = offset;
            Length = length;
        }
    }
}
