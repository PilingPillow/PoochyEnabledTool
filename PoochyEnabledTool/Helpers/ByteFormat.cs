namespace PoochyEnabledTool.Helpers
{
    public readonly struct ByteFormat
    {
        public ByteLength Length { get; }
        public ByteOrder Order { get; }

        public ByteFormat(
            ByteLength length,
            ByteOrder order)
        {
            Length = length;
            Order = order;
        }

        public static ByteFormat Pointer() => 
            new ByteFormat(ByteLength.UInt32, ByteOrder.LittleEndian);

        public static ByteFormat String() =>
            new ByteFormat(ByteLength.Variable, ByteOrder.BigEndian);

        public static ByteFormat Bit(ByteLength length) =>
            new ByteFormat(length, ByteOrder.BigEndian);
    }
}
