#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>Helpers for array results, broadcasting, and spill rectangles.</summary>
internal static class SpreadsheetArray
{
    public static SpreadsheetValueList Single(KryptonSpreadsheetValue value) => SpreadsheetLambda.Single(value);

    public static SpreadsheetValueList FromScalarNode(FormulaNode node, SpreadsheetEvalContext context) =>
        Single(node.EvaluateScalar(context));

    public static KryptonSpreadsheetValue First(SpreadsheetValueList list) =>
        list.Count == 0 ? KryptonSpreadsheetValue.Empty : list[0];

    public static SpreadsheetValueList Broadcast(SpreadsheetValueList left, SpreadsheetValueList right, Func<KryptonSpreadsheetValue, KryptonSpreadsheetValue, KryptonSpreadsheetValue> op)
    {
        var rows = Math.Max(Math.Max(1, left.Rows), Math.Max(1, right.Rows));
        var columns = Math.Max(Math.Max(1, left.Columns), Math.Max(1, right.Columns));
        if (!CanBroadcast(left, rows, columns) || !CanBroadcast(right, rows, columns))
        {
            return Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value));
        }

        var result = new SpreadsheetValueList { Rows = rows, Columns = columns };
        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                result.Add(op(At(left, row, column), At(right, row, column)));
            }
        }

        return result;
    }

    public static SpreadsheetValueList Map(SpreadsheetValueList source, Func<KryptonSpreadsheetValue, KryptonSpreadsheetValue> op)
    {
        var result = new SpreadsheetValueList { Rows = Math.Max(1, source.Rows), Columns = Math.Max(1, source.Columns) };
        for (var i = 0; i < source.Count; i++)
        {
            result.Add(op(source[i]));
        }

        if (result.Count == 0)
        {
            result.Add(KryptonSpreadsheetValue.Empty);
        }

        return result;
    }

    private static bool CanBroadcast(SpreadsheetValueList list, int rows, int columns)
    {
        var listRows = Math.Max(1, list.Rows);
        var listColumns = Math.Max(1, list.Columns);
        return (listRows == 1 || listRows == rows) && (listColumns == 1 || listColumns == columns);
    }

    private static KryptonSpreadsheetValue At(SpreadsheetValueList list, int row, int column)
    {
        var listRows = Math.Max(1, list.Rows);
        var listColumns = Math.Max(1, list.Columns);
        var useRow = listRows == 1 ? 0 : row;
        var useColumn = listColumns == 1 ? 0 : column;
        var index = (useRow * listColumns) + useColumn;
        return index >= 0 && index < list.Count ? list[index] : KryptonSpreadsheetValue.Empty;
    }
}
