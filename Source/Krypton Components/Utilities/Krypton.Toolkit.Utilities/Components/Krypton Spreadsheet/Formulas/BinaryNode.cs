#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

internal sealed class BinaryNode : FormulaNode
{
    public BinaryNode(SpreadsheetTokenKind op, FormulaNode left, FormulaNode right)
    {
        Op = op;
        Left = left;
        Right = right;
    }

    public SpreadsheetTokenKind Op { get; }

    public FormulaNode Left { get; }

    public FormulaNode Right { get; }

    internal override void CollectReferences(SpreadsheetEvalContext context, List<SpreadsheetHighlight> into)
    {
        Left.CollectReferences(context, into);
        Right.CollectReferences(context, into);
    }

    public override SpreadsheetValueList EvaluateList(SpreadsheetEvalContext context)
    {
        var left = Left.EvaluateList(context);
        var right = Right.EvaluateList(context);
        if (left.Rows <= 1 && left.Columns <= 1 && right.Rows <= 1 && right.Columns <= 1)
        {
            return SpreadsheetArray.Single(EvaluateScalar(context));
        }

        return SpreadsheetArray.Broadcast(left, right, (a, b) => Apply(a, b));
    }

    public override KryptonSpreadsheetValue EvaluateScalar(SpreadsheetEvalContext context)
    {
        var left = Left.EvaluateScalar(context);
        var right = Right.EvaluateScalar(context);
        if (left.IsError)
        {
            return left;
        }

        if (right.IsError)
        {
            return right;
        }

        return Apply(left, right);
    }

    private KryptonSpreadsheetValue Apply(KryptonSpreadsheetValue left, KryptonSpreadsheetValue right)
    {
        if (left.IsError)
        {
            return left;
        }

        if (right.IsError)
        {
            return right;
        }

        if (Op == SpreadsheetTokenKind.Ampersand)
        {
            return KryptonSpreadsheetValue.FromText(left.ToGeneralString(CultureInfo.CurrentCulture) + right.ToGeneralString(CultureInfo.CurrentCulture));
        }

        if (IsComparison(Op))
        {
            return KryptonSpreadsheetValue.FromBoolean(SpreadsheetCompare.Compare(left, right, Op));
        }

        var leftDate = left.Kind == KryptonSpreadsheetValueKind.DateTime;
        var rightDate = right.Kind == KryptonSpreadsheetValueKind.DateTime;
        if (!left.TryGetNumber(out var a, out var leftError))
        {
            return KryptonSpreadsheetValue.FromError(leftError);
        }

        if (!right.TryGetNumber(out var b, out var rightError))
        {
            return KryptonSpreadsheetValue.FromError(rightError);
        }

        switch (Op)
        {
            case SpreadsheetTokenKind.Plus:
                if (leftDate && !rightDate)
                {
                    return FromSerial(a + b);
                }

                if (rightDate && !leftDate)
                {
                    return FromSerial(a + b);
                }

                return KryptonSpreadsheetValue.FromNumber(a + b);
            case SpreadsheetTokenKind.Minus:
                if (leftDate)
                {
                    return FromSerial(a - b);
                }

                return KryptonSpreadsheetValue.FromNumber(a - b);
            case SpreadsheetTokenKind.Star:
                return KryptonSpreadsheetValue.FromNumber(a * b);
            case SpreadsheetTokenKind.Slash:
                if (b == 0d)
                {
                    return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.DivisionByZero);
                }

                return KryptonSpreadsheetValue.FromNumber(a / b);
            case SpreadsheetTokenKind.Caret:
                return KryptonSpreadsheetValue.FromNumber(Math.Pow(a, b));
            default:
                return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }
    }

    private static KryptonSpreadsheetValue FromSerial(double serial)
    {
        try
        {
            return KryptonSpreadsheetValue.FromDateTime(DateTime.FromOADate(serial));
        }
        catch (ArgumentException)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }
    }

    private static bool IsComparison(SpreadsheetTokenKind op)
    {
        return op == SpreadsheetTokenKind.Equal
               || op == SpreadsheetTokenKind.NotEqual
               || op == SpreadsheetTokenKind.Less
               || op == SpreadsheetTokenKind.Greater
               || op == SpreadsheetTokenKind.LessOrEqual
               || op == SpreadsheetTokenKind.GreaterOrEqual;
    }
}