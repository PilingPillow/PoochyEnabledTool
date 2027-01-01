namespace PoochyEnabledTool.Helpers
{
    public readonly struct StringAttribute
    {
        public StringLength MaxLength { get; }
        public StringLength AllowedLength { get; }

        public StringAttribute(
            StringLength maxLength,
            StringLength allowedLength)
        {
            MaxLength = maxLength;
            AllowedLength = allowedLength;
        }
    }

    public readonly struct BitAttribute
    {
        public string Name { get; }
        public int Offset { get; }
        public int Length { get; }

        public BitAttribute(
            string name,
            int offset, 
            int length)
        {
            Name = name;
            Offset = offset;
            Length = length;
        }
    }
}
