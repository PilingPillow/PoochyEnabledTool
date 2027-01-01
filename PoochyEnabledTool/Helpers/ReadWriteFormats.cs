namespace PoochyEnabledTool.Helpers
{
    public readonly struct IntegerFormat
    {
        public ByteLength Length { get; }
        public ByteSignedness Signedness { get; }
        public ByteOrder Order { get; }

        public IntegerFormat(
            ByteLength length,
            ByteSignedness signedness,
            ByteOrder order)
        {
            Length = length;
            Signedness = signedness;
            Order = order;
        }
    }

    public enum ByteLength : byte
    {
        Bytes1 = 1,
        Bytes2,
        Bytes3,
        Bytes4,
    }

    public enum ByteSignedness : byte
    {
        Signed,
        Unsigned,
    }

    public enum ByteOrder : byte
    {
        LittleEndian,
        BigEndian,
    }
}
