#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

internal sealed class UnaryNode : FormulaNode
{
    public UnaryNode(SpreadsheetTokenKind op, FormulaNode operand)
    {
        Op = op;
        Operand = operand;
    }

    public SpreadsheetTokenKind Op { get; }

    public FormulaNode Operand { get; }

    internal override void CollectReferences(SpreadsheetEvalContext context, List<SpreadsheetHighlight> into) =>
        Operand.CollectReferences(context, into);

    public override SpreadsheetValueList EvaluateList(SpreadsheetEvalContext context) =>
        SpreadsheetArray.Map(Operand.EvaluateList(context), Apply);

    public override KryptonSpreadsheetValue EvaluateScalar(SpreadsheetEvalContext context) =>
        Apply(Operand.EvaluateScalar(context));

    private KryptonSpreadsheetValue Apply(KryptonSpreadsheetValue value)
    {
        if (value.IsError)
        {
            return value;
        }

        if (Op == SpreadsheetTokenKind.Percent)
        {
            if (!value.TryGetNumber(out var number, out var error))
            {
                return KryptonSpreadsheetValue.FromError(error);
            }

            return KryptonSpreadsheetValue.FromNumber(number / 100d);
        }

        if (!value.TryGetNumber(out var signed, out var signedError))
        {
            return KryptonSpreadsheetValue.FromError(signedError);
        }

        return KryptonSpreadsheetValue.FromNumber(Op == SpreadsheetTokenKind.Minus ? -signed : signed);
    }
}