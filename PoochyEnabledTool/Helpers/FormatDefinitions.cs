namespace PoochyEnabledTool.Helpers
{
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
