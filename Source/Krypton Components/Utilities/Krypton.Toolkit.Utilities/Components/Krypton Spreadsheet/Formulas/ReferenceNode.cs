#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

internal sealed class ReferenceNode : FormulaNode
{
    public ReferenceNode(string sheet, KryptonSpreadsheetAddress start, KryptonSpreadsheetAddress end, bool wholeColumn = false, bool wholeRow = false)
    {
        Sheet = sheet ?? string.Empty;
        Start = start;
        End = end;
        WholeColumn = wholeColumn;
        WholeRow = wholeRow;
    }

    public string Sheet { get; }

    public KryptonSpreadsheetAddress Start { get; }

    public KryptonSpreadsheetAddress End { get; }

    public bool WholeColumn { get; }

    public bool WholeRow { get; }

    public bool IsRange => WholeColumn || WholeRow || Start.Row != End.Row || Start.Column != End.Column;

    internal override bool IsReferenceLike => true;

    public override KryptonSpreadsheetValue EvaluateScalar(SpreadsheetEvalContext context)
    {
        if (IsRange)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        return EvaluateAddress(context, Start);
    }

    public override SpreadsheetValueList EvaluateList(SpreadsheetEvalContext context)
    {
        var sheet = Resolve(context, out var error);
        if (sheet == null)
        {
            var failed = new SpreadsheetValueList();
            failed.Add(KryptonSpreadsheetValue.FromError(error));
            return failed;
        }

        Remember(context, sheet);
        GetBounds(context, sheet, out var top, out var left, out var bottom, out var right);
        var list = new SpreadsheetValueList
        {
            Rows = Math.Max(0, bottom - top + 1),
            Columns = Math.Max(0, right - left + 1)
        };
        if (list.Rows == 0 || list.Columns == 0)
        {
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
        GetBounds(context, out var top, out var left, out var bottom, out var right);
        into.Add(new SpreadsheetHighlight(Sheet, top, left, bottom, right));
    }

    /// <summary>Bounds used for evaluation and highlighting. Whole columns and rows clip to the used range.</summary>
    internal void GetBounds(SpreadsheetEvalContext context, out int top, out int left, out int bottom, out int right)
    {
        var sheet = Resolve(context, out _);
        GetBounds(context, sheet, out top, out left, out bottom, out right);
    }

    private void GetBounds(SpreadsheetEvalContext context, KryptonSpreadsheetWorksheet? sheet, out int top, out int left, out int bottom, out int right)
    {
        top = Math.Min(Start.Row, End.Row);
        bottom = Math.Max(Start.Row, End.Row);
        left = Math.Min(Start.Column, End.Column);
        right = Math.Max(Start.Column, End.Column);
        if ((!WholeColumn && !WholeRow) || sheet == null || !sheet.TryGetUsedRange(out var used))
        {
            if (WholeColumn || WholeRow)
            {
                // An empty sheet has no used rows or columns to return.
                top = 1;
                left = WholeRow ? 1 : left;
                bottom = 0;
                right = WholeColumn ? right : 0;
                if (WholeColumn)
                {
                    left = Math.Min(Start.Column, End.Column);
                    right = Math.Max(Start.Column, End.Column);
                }

                if (WholeRow)
                {
                    top = Math.Min(Start.Row, End.Row);
                    bottom = Math.Max(Start.Row, End.Row);
                    left = 1;
                    right = 0;
                }
            }

            return;
        }

        if (WholeColumn)
        {
            top = used.Top;
            bottom = used.Bottom;
        }

        if (WholeRow)
        {
            left = used.Left;
            right = used.Right;
        }
    }

    private KryptonSpreadsheetValue EvaluateAddress(SpreadsheetEvalContext context, KryptonSpreadsheetAddress address)
    {
        var sheet = Resolve(context, out var error);
        if (sheet == null)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        Remember(context, sheet);
        return context.Workbook.EvaluateCell(sheet, address, context);
    }

    private void Remember(SpreadsheetEvalContext context, KryptonSpreadsheetWorksheet sheet)
    {
        var top = WholeColumn ? 1 : Math.Min(Start.Row, End.Row);
        var bottom = WholeColumn ? KryptonSpreadsheetLimits.MaxRow : Math.Max(Start.Row, End.Row);
        var left = WholeRow ? 1 : Math.Min(Start.Column, End.Column);
        var right = WholeRow ? KryptonSpreadsheetLimits.MaxColumn : Math.Max(Start.Column, End.Column);
        context.Precedents.Add(new SpreadsheetPrecedent(sheet.Id, top, left, bottom, right));
    }

    private KryptonSpreadsheetWorksheet? Resolve(SpreadsheetEvalContext context, out KryptonSpreadsheetErrorKind error)
    {
        error = KryptonSpreadsheetErrorKind.None;
        if (string.IsNullOrEmpty(Sheet))
        {
            return context.Sheet;
        }

        var sheet = context.Workbook.FindWorksheet(Sheet);
        if (sheet == null)
        {
            error = KryptonSpreadsheetErrorKind.Reference;
        }

        return sheet;
    }
}
