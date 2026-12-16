#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

internal static class SpreadsheetCompare
{
    public static bool Compare(KryptonSpreadsheetValue left, KryptonSpreadsheetValue right, SpreadsheetTokenKind op)
    {
        int order;
        if (left.TryGetNumber(out var a, out _) && right.TryGetNumber(out var b, out _)
                                                && left.Kind != KryptonSpreadsheetValueKind.Text && right.Kind != KryptonSpreadsheetValueKind.Text)
        {
            order = a.CompareTo(b);
        }
        else
        {
            order = string.Compare(left.ToGeneralString(CultureInfo.CurrentCulture), right.ToGeneralString(CultureInfo.CurrentCulture), StringComparison.OrdinalIgnoreCase);
        }

        return op switch
        {
            SpreadsheetTokenKind.Equal => order == 0,
            SpreadsheetTokenKind.NotEqual => order != 0,
            SpreadsheetTokenKind.Less => order < 0,
            SpreadsheetTokenKind.Greater => order > 0,
            SpreadsheetTokenKind.LessOrEqual => order <= 0,
            SpreadsheetTokenKind.GreaterOrEqual => order >= 0,
            _ => false
        };
    }

    public static bool MatchesCriteria(KryptonSpreadsheetValue value, string? criteria)
    {
        var op = SpreadsheetTokenKind.Equal;
        var text = criteria ?? string.Empty;
        if (text.StartsWith(">=", StringComparison.Ordinal))
        {
            op = SpreadsheetTokenKind.GreaterOrEqual;
            text = text.Substring(2);
        }
        else if (text.StartsWith("<=", StringComparison.Ordinal))
        {
            op = SpreadsheetTokenKind.LessOrEqual;
            text = text.Substring(2);
        }
        else if (text.StartsWith("<>", StringComparison.Ordinal))
        {
            op = SpreadsheetTokenKind.NotEqual;
            text = text.Substring(2);
        }
        else if (text.StartsWith(">", StringComparison.Ordinal))
        {
            op = SpreadsheetTokenKind.Greater;
            text = text.Substring(1);
        }
        else if (text.StartsWith("<", StringComparison.Ordinal))
        {
            op = SpreadsheetTokenKind.Less;
            text = text.Substring(1);
        }
        else if (text.StartsWith("=", StringComparison.Ordinal))
        {
            text = text.Substring(1);
        }

        if (op == SpreadsheetTokenKind.Equal && (text.IndexOf('*') >= 0 || text.IndexOf('?') >= 0))
        {
            return SpreadsheetText.Wildcard(value.ToGeneralString(CultureInfo.CurrentCulture), text);
        }

        var expected = KryptonSpreadsheetValue.ParseInput(text, CultureInfo.CurrentCulture);
        return Compare(value, expected, op);
    }
}