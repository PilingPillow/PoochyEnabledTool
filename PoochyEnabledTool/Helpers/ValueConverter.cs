namespace PoochyEnabledTool.Helpers
{
    public static class ValueConverter
    {
        public static long GetBitValue(
            long packed,
            BitThreshold threshold)
        {
            long mask = (1L << threshold.Length) - 1L;
            return (packed >> threshold.Offset) & mask;
        }

        public static void SetBitValue(
            ref long packed,
            BitThreshold threshold,
            long value)
        {
            long originalMask = (1L << threshold.Length) - 1L;
            long shiftedMask = originalMask << threshold.Offset;

            // Clear target bits and apply the new value
            packed = (packed & ~shiftedMask)
                    | ((value & originalMask) << threshold.Offset);
        }
    }
}
