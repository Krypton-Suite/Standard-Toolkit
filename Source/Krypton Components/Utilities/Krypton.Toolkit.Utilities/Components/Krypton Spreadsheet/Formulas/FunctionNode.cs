#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

internal sealed class FunctionNode : FormulaNode
{
    public FunctionNode(string name, FormulaNode[] arguments)
    {
        Name = name;
        Arguments = arguments ?? Array.Empty<FormulaNode>();
    }

    public string Name { get; }

    public FormulaNode[] Arguments { get; }

    public override KryptonSpreadsheetValue EvaluateScalar(SpreadsheetEvalContext context)
    {
        if (context.Depth >= KryptonSpreadsheetLimits.MaxFormulaDepth)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        context.Depth++;
        try
        {
            if (string.Equals(Name, "IF", StringComparison.OrdinalIgnoreCase))
            {
                return EvaluateIf(context);
            }

            if (string.Equals(Name, "IFERROR", StringComparison.OrdinalIgnoreCase))
            {
                return EvaluateIfError(context);
            }

            if (!context.Workbook.Functions.TryGet(Name, out var function))
            {
                return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Name);
            }

            return function(new KryptonSpreadsheetFunctionArgs(Arguments, context));
        }
        finally
        {
            context.Depth--;
        }
    }

    private KryptonSpreadsheetValue EvaluateIf(SpreadsheetEvalContext context)
    {
        if (Arguments.Length < 2 || Arguments.Length > 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var condition = Arguments[0].EvaluateScalar(context);
        if (condition.IsError)
        {
            return condition;
        }

        if (!IsTrue(condition))
        {
            return Arguments.Length == 3
                ? Arguments[2].EvaluateScalar(context)
                : KryptonSpreadsheetValue.FromBoolean(false);
        }

        return Arguments[1].EvaluateScalar(context);
    }

    private KryptonSpreadsheetValue EvaluateIfError(SpreadsheetEvalContext context)
    {
        if (Arguments.Length != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var value = Arguments[0].EvaluateScalar(context);
        return value.IsError ? Arguments[1].EvaluateScalar(context) : value;
    }

    internal static bool IsTrue(KryptonSpreadsheetValue value)
    {
        if (value.Kind == KryptonSpreadsheetValueKind.Boolean)
        {
            return value.Boolean;
        }

        if (value.TryGetNumber(out var number, out _) && value.Kind != KryptonSpreadsheetValueKind.Text)
        {
            return number != 0d;
        }

        return false;
    }
}