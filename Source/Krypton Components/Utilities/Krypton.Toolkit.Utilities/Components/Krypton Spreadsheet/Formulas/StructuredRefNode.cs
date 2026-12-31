#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>A structured table reference such as <c>Table1[Qty]</c> or <c>Table1[[#This Row],[Qty]]</c>.</summary>
internal sealed class StructuredRefNode : FormulaNode
{
    public StructuredRefNode(string table, string specifier)
    {
        Table = table ?? string.Empty;
        Specifier = specifier ?? string.Empty;
    }

    public string Table { get; }

    public string Specifier { get; }

    internal override bool IsReferenceLike => true;

    public override KryptonSpreadsheetValue EvaluateScalar(SpreadsheetEvalContext context)
    {
        var list = EvaluateList(context);
        return list.Count == 1 ? list[0] : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
    }

    public override SpreadsheetValueList EvaluateList(SpreadsheetEvalContext context)
    {
        if (!TryResolve(context, out var sheet, out var top, out var left, out var bottom, out var right, out var error))
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(error));
        }

        context.Precedents.Add(new SpreadsheetPrecedent(sheet!.Id, top, left, bottom, right));
        var list = new SpreadsheetValueList
        {
            Rows = Math.Max(0, bottom - top + 1),
            Columns = Math.Max(0, right - left + 1)
        };
        if (list.Rows == 0 || list.Columns == 0)
        {
            list.Add(KryptonSpreadsheetValue.Empty);
            list.Rows = 1;
            list.Columns = 1;
            return list;
        }

        for (var row = top; row <= bottom; row++)
        {
            for (var column = left; column <= right; column++)
            {
                list.Add(context.Workbook.EvaluateCell(sheet, new KryptonSpreadsheetAddress(column, row), context));
            }
        }

        return list;
    }

    internal override void CollectReferences(SpreadsheetEvalContext context, List<SpreadsheetHighlight> into)
    {
        if (TryResolve(context, out var sheet, out var top, out var left, out var bottom, out var right, out _))
        {
            into.Add(new SpreadsheetHighlight(sheet!.Name, top, left, bottom, right));
        }
    }

    private bool TryResolve(
        SpreadsheetEvalContext context,
        out KryptonSpreadsheetWorksheet? sheet,
        out int top,
        out int left,
        out int bottom,
        out int right,
        out KryptonSpreadsheetErrorKind error)
    {
        sheet = null;
        top = left = bottom = right = 0;
        error = KryptonSpreadsheetErrorKind.Name;
        var table = context.Workbook.FindTable(Table);
        if (table == null)
        {
            return false;
        }

        sheet = table.Sheet;
        var spec = Specifier.Trim();
        var section = string.Empty;
        string? column = null;
        string? columnEnd = null;
        ParseSpecifier(spec, ref section, ref column, ref columnEnd);

        table.GetDataBounds(out var dataTop, out var dataBottom);
        top = dataTop;
        bottom = dataBottom;
        left = table.Range.Left;
        right = table.Range.Right;

        if (string.Equals(section, "#All", StringComparison.OrdinalIgnoreCase) || string.Equals(spec, "#All", StringComparison.OrdinalIgnoreCase))
        {
            top = table.Range.Top;
            bottom = table.Range.Bottom;
        }
        else if (string.Equals(section, "#Headers", StringComparison.OrdinalIgnoreCase) || string.Equals(spec, "#Headers", StringComparison.OrdinalIgnoreCase))
        {
            if (!table.HasHeaders)
            {
                error = KryptonSpreadsheetErrorKind.Reference;
                return false;
            }

            top = bottom = table.Range.Top;
        }
        else if (string.Equals(section, "#Totals", StringComparison.OrdinalIgnoreCase) || string.Equals(spec, "#Totals", StringComparison.OrdinalIgnoreCase))
        {
            if (!table.HasTotals)
            {
                error = KryptonSpreadsheetErrorKind.Reference;
                return false;
            }

            top = bottom = table.Range.Bottom;
        }
        else if (string.Equals(section, "#Data", StringComparison.OrdinalIgnoreCase) || string.Equals(spec, "#Data", StringComparison.OrdinalIgnoreCase) || spec.Length == 0)
        {
            top = dataTop;
            bottom = dataBottom;
        }
        else if (string.Equals(section, "#This Row", StringComparison.OrdinalIgnoreCase))
        {
            if (context.Cell.Row < dataTop || context.Cell.Row > dataBottom)
            {
                error = KryptonSpreadsheetErrorKind.Value;
                return false;
            }

            top = bottom = context.Cell.Row;
        }
        else if (spec.StartsWith("#", StringComparison.Ordinal) && column == null)
        {
            error = KryptonSpreadsheetErrorKind.Value;
            return false;
        }

        if (!string.IsNullOrEmpty(column))
        {
            var start = table.IndexOfColumn(column!);
            var end = string.IsNullOrEmpty(columnEnd) ? start : table.IndexOfColumn(columnEnd!);
            if (start < 0 || end < 0)
            {
                error = KryptonSpreadsheetErrorKind.Reference;
                return false;
            }

            left = table.Range.Left + Math.Min(start, end);
            right = table.Range.Left + Math.Max(start, end);
        }

        error = KryptonSpreadsheetErrorKind.None;
        return true;
    }

    private static void ParseSpecifier(string spec, ref string section, ref string? column, ref string? columnEnd)
    {
        if (string.IsNullOrEmpty(spec))
        {
            return;
        }

        if (spec[0] != '[')
        {
            if (spec.StartsWith("#", StringComparison.Ordinal))
            {
                section = spec;
            }
            else
            {
                column = spec;
            }

            return;
        }

        var parts = SplitParts(spec);
        foreach (var part in parts)
        {
            var item = part.Trim();
            if (item.StartsWith("#", StringComparison.Ordinal))
            {
                section = item;
            }
            else if (column == null)
            {
                column = item;
            }
            else
            {
                columnEnd = item;
            }
        }
    }

    private static List<string> SplitParts(string spec)
    {
        var parts = new List<string>();
        var depth = 0;
        var start = 0;
        for (var i = 0; i < spec.Length; i++)
        {
            if (spec[i] == '[')
            {
                if (depth == 0)
                {
                    start = i + 1;
                }

                depth++;
            }
            else if (spec[i] == ']')
            {
                depth--;
                if (depth == 0)
                {
                    parts.Add(spec.Substring(start, i - start));
                }
            }
        }

        return parts;
    }
}
