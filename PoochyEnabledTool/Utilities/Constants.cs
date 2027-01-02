namespace PoochyEnabledTool.Utilities
{
    public static class BinaryConstant
    {
        public const int HexBase = 16;
        public const int BitsPerByte = 8;
        public const int NibbleShift = 4;

        // Digits
        public const int HexCharsPerByte = BitsPerByte / NibbleShift;
        public const int OffsetDigits = HexCharsPerByte * sizeof(uint);

        // Address
        public const long BaseAddr = 0x08000000;
    }

    public static class CharConstant
    {
        public const byte Padding = 0x0;
        public const byte FreeSpace = 0xFF;
        public const byte Newline = 0xFE;
        public const byte Terminator = 0xFF;
    }

    public static class SymbolConstant
    {
        public const char Equal = '=';
        public const char OpenParenthesis = '(';
        public const char CloseParenthesis = ')';
        public const char Period = '.';
        public const char Comma = ',';
    }

    public static class PrefixConstant
    {
        public const string Hex = "0x";
        public const string Button = "btn";
        public const string MenuItem = "tsmi";
    }

    public static class InvalidConstant
    {
        public const int Val = -1;
        public const string Str = "Invalid";
    }

    public static class KvpConstant
    {
        public const int Key = 0;
        public const int Val = 1;
        public const int PartsCount = 2;
    }

    public static class FilterConstant
    {
        public const string RomFile = "ROM Files|*.gba";
        public const string BinImportExport = "BIN Files (*.bin)|*.bin";
        public const string ImageImport = "Image Files (*.png;*.bmp)|*.png;*.bmp";
        public const string ImageExport = "PNG Image (*.png)|*.png|BMP Image (*.bmp)|*.bmp";
    }
}
