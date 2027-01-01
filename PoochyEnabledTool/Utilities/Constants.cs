namespace PoochyEnabledTool.Utilities
{
    public static class BinaryConstant
    {
        public const int BitsPerByte = 8;

        // Address range
        public const long BaseAddr = 0x08000000;
        public const long EndAddr = 0x0FFFFFFF;
    }

    public static class InvalidConstant
    {
        public const int Val = -1;
        public const string Str = "Invalid";
    }
}
