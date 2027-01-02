using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using PoochyEnabledTool.Helpers;
using PoochyEnabledTool.Utilities;

namespace PoochyEnabledTool.Managers
{
    public sealed class Configuration
    {
        private readonly Dictionary<string, int> _intCache = new Dictionary<string, int>();
        private readonly Dictionary<string, bool> _boolCache = new Dictionary<string, bool>();

        public int GetInt(string key) => _intCache[key];
        public bool GetBool(string key) => _boolCache[key];

        private sealed class ConfigContext
        {
            public string Key { get; }
            public InterpType Type { get; }
            public string Arg { get; }

            public ConfigContext(
                string key,
                InterpType type,
                string arg)
            {
                Key = key;
                Type = type;
                Arg = arg;
            }
        }

        private enum InterpType
        {
            Value,
            Pointer,
            Bool,
            ToDo,
        }

        public Configuration(string filePath, byte[] source)
        {
            foreach (string line in File.ReadLines(filePath, Encoding.UTF8))
            {
                if (!TrySplitLine(line, out ConfigContext context))
                {
                    continue;
                }

                switch (context.Type)
                {
                    case InterpType.Value:
                        int value = ParseToNumberWith0x(context.Arg);
                        _intCache[context.Key] = value;
                        break;
                    case InterpType.Pointer:
                        int pointer = ParseToNumberWith0x(context.Arg);
                        int offset = ReadWriteCodec.ReadPointer(source, pointer);
                        _intCache[context.Key] = offset;
                        break;
                    case InterpType.Bool:
                        bool result = Convert.ToBoolean(context.Arg);
                        _boolCache[context.Key] = result;
                        break;
                    case InterpType.ToDo:
                        break;
                }
            }
        }

        private static bool TrySplitLine(string line, out ConfigContext context)
        {
            context = null;

            var (name, rightSide) = CSharpCodeSplitter.GetNameAndRightSide(line);
            if (name == string.Empty || rightSide == string.Empty)
            {
                return false;
            }

            var (method, rawArgs) = CSharpCodeSplitter.DivideMethod(rightSide);
            if (method == string.Empty || rawArgs == string.Empty)
            {
                return false;
            }

            InterpType type = (InterpType)Enum.Parse(typeof(InterpType), method);
            context = new ConfigContext(name, type, rawArgs); // one arg
            return true;
        }

        private static int ParseToNumberWith0x(string str)
        {
            if (str.StartsWith(PrefixConstant.Hex)) // 0x
            {
                string hexPart = str.Substring(PrefixConstant.Hex.Length);
                return ValueConverter.ParseHexToInt(hexPart);
            }

            // Decimal
            return Convert.ToInt32(str.RemoveSpace());
        }
    }
}
