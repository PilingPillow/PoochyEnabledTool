using System.Collections.Generic;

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

    public sealed class BitAttribute
    {
        private readonly Dictionary<string, BitThreshold> _thresholds = 
            new Dictionary<string, BitThreshold>();

        public BitAttribute(
            string name,
            BitThreshold threshold)
        {
            _thresholds[name] = threshold;
        }

        public BitThreshold this[string name] => _thresholds[name];
    }
}
