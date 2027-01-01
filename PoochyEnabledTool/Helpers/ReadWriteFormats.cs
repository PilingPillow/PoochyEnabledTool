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

        public static IntegerFormat PointerFormat { get; } 
            = new IntegerFormat(
                ByteLength.Bytes4,
                ByteSignedness.Unsigned,
                ByteOrder.LittleEndian);
    }
}
