#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

internal static class SpreadsheetText
{
    public static bool Wildcard(string text, string pattern)
    {
        return Wildcard(text ?? string.Empty, pattern ?? string.Empty, 0, 0);
    }

    private static bool Wildcard(string text, string pattern, int textIndex, int patternIndex)
    {
        while (patternIndex < pattern.Length)
        {
            var token = pattern[patternIndex];
            if (token == '*')
            {
                patternIndex++;
                if (patternIndex >= pattern.Length)
                {
                    return true;
                }

                for (var i = textIndex; i <= text.Length; i++)
                {
                    if (Wildcard(text, pattern, i, patternIndex))
                    {
                        return true;
                    }
                }

                return false;
            }

            if (textIndex >= text.Length)
            {
                return false;
            }

            if (token != '?' && char.ToUpperInvariant(token) != char.ToUpperInvariant(text[textIndex]))
            {
                return false;
            }

            textIndex++;
            patternIndex++;
        }

        return textIndex == text.Length;
    }
}