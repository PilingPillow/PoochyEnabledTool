using System.Collections.Generic;

namespace PoochyEnabledTool.Utilities
{
    public static class CSharpCodeSplitter
    {
        /// <summary>
        /// This does not support " => ".
        /// </summary>
        public static (string Name, string RightSide) GetNameAndRightSide(string line)
        {
            if (!TryValidateString(line, out var indices, SymbolConstant.Equal))
            {
                return (string.Empty, string.Empty);
            }

            // Equal Index
            int eqIndex = indices[SymbolConstant.Equal];

            // Name
            var name = line.Substring(0, eqIndex).Trim().GetLastPart(' ');
            // Right side
            var rightSide = line.Substring(eqIndex + 1).Trim();

            return (name, rightSide);
        }

        /// <summary>
        /// This does not support 2 more augments.
        /// </summary>
        public static (string method, string rawArgs /* contains ', ' */) DivideMethod(string line) 
        {
            string method = string.Empty;
            string rawArgs = string.Empty;

            if (!TryValidateString(
                line, 
                out var indices, 
                SymbolConstant.OpenParenthesis, 
                SymbolConstant.CloseParenthesis))
            {
                return (method, rawArgs);
            }

            // Indices
            int openParenIndex = indices[SymbolConstant.OpenParenthesis];
            int closeParenIndex = indices[SymbolConstant.CloseParenthesis];

            method = line.Substring(0, openParenIndex).GetLastPart('.');

            // Get the args
            int argsLength = closeParenIndex - openParenIndex - 1;
            if (argsLength > 0)
            {
                rawArgs = line.Substring(openParenIndex + 1, argsLength);
            }

            return (method, rawArgs);
        }

        public static bool TryValidateString(
            string value,
            out Dictionary<char, int> charIndices,
            params char[] requiredChars)
        {
            charIndices = new Dictionary<char, int>(requiredChars.Length);

            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            bool allFound = true;

            foreach (char c in requiredChars)
            {
                int index = value.IndexOf(c);
                charIndices[c] = index;

                if (index < 0)
                {
                    allFound = false;
                }
            }

            return allFound;
        }

        private static string GetLastPart(this string str, char sep)
        {
            int index = str.LastIndexOf(sep);
            return index >= 0
                ? str.Substring(index + 1)
                : str;
        }
    }
}
