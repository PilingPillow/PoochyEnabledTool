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
            public InterpType Kind { get; }
            public string Arg { get; }

            public ConfigContext(
                string key,
                InterpType kind,
                string arg)
            {
                Key = key;
                Kind = kind;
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

                switch (context.Kind)
                {
                    case InterpType.Value:
                        int value = ParseToNumber(context.Arg);
                        _intCache[context.Key] = value;
                        break;
                    case InterpType.Pointer:
                        int pointer = ParseToNumber(context.Arg);
                        if (TryReadPointer(source, pointer, out int offset))
                        {
                            _intCache[context.Key] = offset;
                        }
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

            if (!line.TryGetNameAndRightSide(out string name, out string rightSide))
            {
                return false;
            }

            // Get the kind
            if (!rightSide.TryDivideMethod(out string method, out string arg))
            {
                return false;
            }

            InterpType kind = (InterpType)Enum.Parse(typeof(InterpType), method);

            context = new ConfigContext(name, kind, arg);
            return true;
        }
    }
}
