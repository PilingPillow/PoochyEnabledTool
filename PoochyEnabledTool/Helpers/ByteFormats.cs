namespace PoochyEnabledTool.Helpers
{
    public readonly struct ByteFormats
    {
        public ByteLength Length { get; }
        public ByteOrder Order { get; }

        public ByteFormats(
            ByteLength length,
            ByteOrder order)
        {
            Length = length;
            Order = order;
        }

        public static ByteFormats PointerFormat => 
            new ByteFormats(ByteLength.UInt32, ByteOrder.LittleEndian);
    }
}
