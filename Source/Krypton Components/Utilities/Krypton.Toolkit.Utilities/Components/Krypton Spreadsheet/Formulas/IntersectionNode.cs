#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>The overlap of two references, written with a space, such as <c>A1:B2 B2:C3</c>.</summary>
internal sealed class IntersectionNode : FormulaNode
{
    public IntersectionNode(FormulaNode left, FormulaNode right)
    {
        Left = left;
        Right = right;
    }

    public FormulaNode Left { get; }

    public FormulaNode Right { get; }

    internal override bool IsReferenceLike => true;

    public override KryptonSpreadsheetValue EvaluateScalar(SpreadsheetEvalContext context)
    {
        var list = EvaluateList(context);
        return list.Count == 1 ? list[0] : list.Count == 0
            ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Null)
            : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
    }

    public override SpreadsheetValueList EvaluateList(SpreadsheetEvalContext context)
    {
        if (!TryOverlap(context, out var sheet, out var top, out var left, out var bottom, out var right))
        {
            var failed = new SpreadsheetValueList();
            failed.Add(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Null));
            return failed;
        }

        var reference = new ReferenceNode(sheet, new KryptonSpreadsheetAddress(left, top), new KryptonSpreadsheetAddress(right, bottom));
        return reference.EvaluateList(context);
    }

    internal override void CollectReferences(SpreadsheetEvalContext context, List<SpreadsheetHighlight> into)
    {
        if (TryOverlap(context, out var sheet, out var top, out var left, out var bottom, out var right))
        {
            into.Add(new SpreadsheetHighlight(sheet, top, left, bottom, right));
        }
    }

    private bool TryOverlap(SpreadsheetEvalContext context, out string sheet, out int top, out int left, out int bottom, out int right)
    {
        sheet = string.Empty;
        top = left = bottom = right = 0;
        if (!TryRectangle(Left, context, out var sheet1, out var top1, out var left1, out var bottom1, out var right1)
            || !TryRectangle(Right, context, out var sheet2, out var top2, out var left2, out var bottom2, out var right2))
        {
            return false;
        }

        if (!string.Equals(sheet1, sheet2, StringComparison.OrdinalIgnoreCase)
            && !string.IsNullOrEmpty(sheet1)
            && !string.IsNullOrEmpty(sheet2))
        {
            return false;
        }

        sheet = string.IsNullOrEmpty(sheet1) ? sheet2 : sheet1;
        top = Math.Max(top1, top2);
        left = Math.Max(left1, left2);
        bottom = Math.Min(bottom1, bottom2);
        right = Math.Min(right1, right2);
        return top <= bottom && left <= right;
    }

    internal static bool TryRectangle(FormulaNode node, SpreadsheetEvalContext context, out string sheet, out int top, out int left, out int bottom, out int right)
    {
        sheet = string.Empty;
        top = left = bottom = right = 0;
        if (node is ReferenceNode reference)
        {
            sheet = reference.Sheet;
            reference.GetBounds(context, out top, out left, out bottom, out right);
            return true;
        }

        if (node is NameNode name && context.Workbook.TryGetNamedRange(name.Name, out var named) && named != null)
        {
            sheet = named.SheetName;
            top = named.Range.Top;
            left = named.Range.Left;
            bottom = named.Range.Bottom;
            right = named.Range.Right;
            return true;
        }

        if (node is IntersectionNode intersection)
        {
            return intersection.TryOverlap(context, out sheet, out top, out left, out bottom, out right);
        }

        return false;
    }
}
