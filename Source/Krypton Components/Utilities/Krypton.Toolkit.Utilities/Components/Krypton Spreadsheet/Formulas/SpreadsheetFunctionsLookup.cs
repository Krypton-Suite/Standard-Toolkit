#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

internal static partial class SpreadsheetFunctions
{
    private static void RegisterLookup(KryptonSpreadsheetFunctionRegistry registry)
    {
        registry.Register("XLOOKUP", XLookup);
        registry.Register("XMATCH", XMatch);
        registry.Register("CHOOSE", Choose);
        registry.Register("LOOKUP", LookupValue);
        registry.Register("ADDRESS", Address);
        registry.Register("AREAS", Areas);
        registry.Register("TRANSPOSE", args => FirstOrScalar(Transpose(args)));
        registry.Register("FORMULATEXT", FormulaText);
        registry.Register("HYPERLINK", Hyperlink);
        registry.Register("INDIRECT", args => FirstOrScalar(Indirect(args)));
        registry.Register("OFFSET", args => FirstOrScalar(Offset(args)));
        registry.RegisterArray("TRANSPOSE", Transpose);
        registry.RegisterArray("INDIRECT", Indirect);
        registry.RegisterArray("OFFSET", Offset);
        registry.RegisterArray("CHOOSE", ChooseArray);
    }

    private static SpreadsheetValueList Indirect(KryptonSpreadsheetFunctionArgs args)
    {
        args.Context.Volatile = true;
        if (args.Count < 1 || args.Count > 2)
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value));
        }

        var text = Text(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(error));
        }

        if (args.Count == 2 && !FunctionNode.IsTrue(args.GetValue(1)))
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Reference));
        }

        if (!SpreadsheetFormulaEngine.TryParse(text, out var node) || node == null || !node.IsReferenceLike)
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Reference));
        }

        return node.EvaluateList(args.Context);
    }

    private static SpreadsheetValueList Offset(KryptonSpreadsheetFunctionArgs args)
    {
        args.Context.Volatile = true;
        if (args.Count < 3 || args.Count > 5)
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value));
        }

        if (!TryReferenceBounds(args, 0, out var sheet, out var top, out var left, out var bottom, out var right))
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Reference));
        }

        var rows = (int)Number(args.GetValue(1), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(error));
        }

        var columns = (int)Number(args.GetValue(2), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(error));
        }

        var height = args.Count >= 4 ? (int)Number(args.GetValue(3), out error) : bottom - top + 1;
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(error));
        }

        var width = args.Count == 5 ? (int)Number(args.GetValue(4), out error) : right - left + 1;
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(error));
        }

        if (height <= 0 || width <= 0)
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Reference));
        }

        top += rows;
        bottom = top + height - 1;
        left += columns;
        right = left + width - 1;
        if (top < 1 || left < 1 || bottom > KryptonSpreadsheetLimits.MaxRow || right > KryptonSpreadsheetLimits.MaxColumn)
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Reference));
        }

        args.Context.Precedents.Add(new SpreadsheetPrecedent(sheet!.Id, top, left, bottom, right));
        var list = new SpreadsheetValueList { Rows = height, Columns = width };
        for (var row = top; row <= bottom; row++)
        {
            for (var column = left; column <= right; column++)
            {
                list.Add(args.Context.Workbook.EvaluateCell(sheet, new KryptonSpreadsheetAddress(column, row), args.Context));
            }
        }

        return list;
    }

    private static bool TryReferenceBounds(KryptonSpreadsheetFunctionArgs args, int index, out KryptonSpreadsheetWorksheet? sheet, out int top, out int left, out int bottom, out int right)
    {
        sheet = args.Context.Sheet;
        top = left = bottom = right = 0;
        var node = args.Node(index);
        if (node is ReferenceNode reference)
        {
            if (!string.IsNullOrEmpty(reference.Sheet))
            {
                sheet = args.Context.Workbook.FindWorksheet(reference.Sheet);
            }

            if (sheet == null)
            {
                return false;
            }

            reference.GetBounds(args.Context, out top, out left, out bottom, out right);
            return bottom >= top && right >= left;
        }

        if (node is StructuredRefNode || node is NameNode)
        {
            var list = node.EvaluateList(args.Context);
            if (list.Rows < 1 || list.Columns < 1)
            {
                return false;
            }

            // OFFSET needs the source rectangle. A name or table column is resolved through the last highlight path.
            var highlights = new List<SpreadsheetHighlight>();
            node.CollectReferences(args.Context, highlights);
            if (highlights.Count == 0)
            {
                return false;
            }

            var highlight = highlights[0];
            sheet = string.IsNullOrEmpty(highlight.Sheet) ? args.Context.Sheet : args.Context.Workbook.FindWorksheet(highlight.Sheet);
            top = highlight.Row1;
            left = highlight.Column1;
            bottom = highlight.Row2;
            right = highlight.Column2;
            return sheet != null;
        }

        return false;
    }

    private static KryptonSpreadsheetValue XLookup(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 3 || args.Count > 6)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var lookup = args.GetValue(0);
        var keys = args.GetValues(1);
        var values = args.GetValues(2);
        var matchMode = args.Count >= 5 ? (int)Number(args.GetValue(4), out _) : 0;
        var searchMode = args.Count >= 6 ? (int)Number(args.GetValue(5), out _) : 1;
        var index = FindMatch(keys, lookup, matchMode, searchMode);
        if (index < 0)
        {
            return args.Count >= 4 ? args.GetValue(3) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable);
        }

        if (values.Columns <= 1)
        {
            return index < values.Count ? values[index] : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable);
        }

        var row = keys.Columns <= 1 ? index : index / Math.Max(1, keys.Columns);
        var start = row * values.Columns;
        return start < values.Count ? values[start] : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable);
    }

    private static KryptonSpreadsheetValue XMatch(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 2 || args.Count > 4)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var matchMode = args.Count >= 3 ? (int)Number(args.GetValue(2), out _) : 0;
        var searchMode = args.Count >= 4 ? (int)Number(args.GetValue(3), out _) : 1;
        var index = FindMatch(args.GetValues(1), args.GetValue(0), matchMode, searchMode);
        return index < 0
            ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable)
            : KryptonSpreadsheetValue.FromNumber(index + 1);
    }

    private static int FindMatch(SpreadsheetValueList keys, KryptonSpreadsheetValue lookup, int matchMode, int searchMode)
    {
        var reverse = searchMode < 0;
        var best = -1;
        var start = reverse ? keys.Count - 1 : 0;
        var end = reverse ? -1 : keys.Count;
        var step = reverse ? -1 : 1;
        for (var i = start; i != end; i += step)
        {
            var compare = CompareOrder(keys[i], lookup);
            if (matchMode == 0 && compare == 0)
            {
                return i;
            }

            if (matchMode == -1 && compare <= 0)
            {
                best = i;
                if (compare == 0)
                {
                    return i;
                }
            }

            if (matchMode == 1 && compare >= 0)
            {
                best = i;
                if (compare == 0)
                {
                    return i;
                }
            }
        }

        return matchMode == 0 ? -1 : best;
    }

    private static KryptonSpreadsheetValue Choose(KryptonSpreadsheetFunctionArgs args)
    {
        var list = ChooseArray(args);
        return FirstOrScalar(list);
    }

    private static SpreadsheetValueList ChooseArray(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 2)
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value));
        }

        var index = (int)Number(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(error));
        }

        if (index < 1 || index >= args.Count)
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value));
        }

        return args.GetValues(index);
    }

    private static KryptonSpreadsheetValue LookupValue(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 2 || args.Count > 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var lookup = args.GetValue(0);
        var vector = args.GetValues(1);
        var result = args.Count == 3 ? args.GetValues(2) : vector;
        var best = -1;
        for (var i = 0; i < vector.Count; i++)
        {
            if (CompareOrder(vector[i], lookup) <= 0)
            {
                best = i;
            }
        }

        return best < 0 || best >= result.Count
            ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable)
            : result[best];
    }

    private static KryptonSpreadsheetValue Address(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 2 || args.Count > 5)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var row = (int)Number(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var column = (int)Number(args.GetValue(1), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var abs = args.Count >= 3 ? (int)Number(args.GetValue(2), out error) : 1;
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (row < 1 || column < 1 || row > KryptonSpreadsheetLimits.MaxRow || column > KryptonSpreadsheetLimits.MaxColumn)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var columnAbsolute = abs == 1 || abs == 3;
        var rowAbsolute = abs == 1 || abs == 2;
        var text = new KryptonSpreadsheetAddress(column, row, columnAbsolute, rowAbsolute).ToString();
        if (args.Count == 5)
        {
            var sheet = Text(args.GetValue(4), out error);
            if (error != KryptonSpreadsheetErrorKind.None)
            {
                return KryptonSpreadsheetValue.FromError(error);
            }

            if (!string.IsNullOrEmpty(sheet))
            {
                text = sheet + "!" + text;
            }
        }

        return KryptonSpreadsheetValue.FromText(text);
    }

    private static KryptonSpreadsheetValue Areas(KryptonSpreadsheetFunctionArgs args) =>
        args.Count == 1 ? KryptonSpreadsheetValue.FromNumber(1d) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);

    private static SpreadsheetValueList Transpose(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 1)
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value));
        }

        var source = args.GetValues(0);
        var rows = Math.Max(1, source.Rows);
        var columns = Math.Max(1, source.Columns);
        var list = new SpreadsheetValueList { Rows = columns, Columns = rows };
        for (var column = 0; column < columns; column++)
        {
            for (var row = 0; row < rows; row++)
            {
                var index = (row * columns) + column;
                list.Add(index < source.Count ? source[index] : KryptonSpreadsheetValue.Empty);
            }
        }

        return list;
    }

    private static KryptonSpreadsheetValue FormulaText(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 1 || !(args.Node(0) is ReferenceNode reference) || reference.IsRange)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable);
        }

        var sheet = string.IsNullOrEmpty(reference.Sheet) ? args.Context.Sheet : args.Context.Workbook.FindWorksheet(reference.Sheet);
        if (sheet == null)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Reference);
        }

        var formula = sheet.GetFormula(reference.Start);
        return string.IsNullOrEmpty(formula)
            ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable)
            : KryptonSpreadsheetValue.FromText(formula);
    }

    private static KryptonSpreadsheetValue Hyperlink(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 1 || args.Count > 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        return args.Count == 2 ? args.GetValue(1) : args.GetValue(0);
    }
}
