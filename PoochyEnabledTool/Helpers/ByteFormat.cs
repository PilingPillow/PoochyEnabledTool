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

        public static ByteFormat ForPointer => 
            new ByteFormat(ByteLength.UInt32, ByteOrder.LittleEndian);

        public static ByteFormat ForString =>
            new ByteFormat(ByteLength.Variable, ByteOrder.BigEndian);
    }
}
