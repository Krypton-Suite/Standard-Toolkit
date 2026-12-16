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
    public ReferenceNode(string sheet, KryptonSpreadsheetAddress start, KryptonSpreadsheetAddress end)
    {
        Sheet = sheet ?? string.Empty;
        Start = start;
        End = end;
    }

    public string Sheet { get; }

    public KryptonSpreadsheetAddress Start { get; }

    public KryptonSpreadsheetAddress End { get; }

    public bool IsRange => Start.Row != End.Row || Start.Column != End.Column;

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
        var top = Math.Min(Start.Row, End.Row);
        var bottom = Math.Max(Start.Row, End.Row);
        var left = Math.Min(Start.Column, End.Column);
        var right = Math.Max(Start.Column, End.Column);
        var list = new SpreadsheetValueList
        {
            Rows = bottom - top + 1,
            Columns = right - left + 1
        };
        for (var row = top; row <= bottom; row++)
        {
            for (var column = left; column <= right; column++)
            {
                list.Add(context.Workbook.EvaluateCell(sheet, new KryptonSpreadsheetAddress(column, row), context));
            }
        }

        return list;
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
        context.Precedents.Add(new SpreadsheetPrecedent(sheet.Id, Start.Row, Start.Column, End.Row, End.Column));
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