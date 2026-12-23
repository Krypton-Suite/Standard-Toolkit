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

    internal override void CollectReferences(SpreadsheetEvalContext context, List<SpreadsheetHighlight> into)
    {
        foreach (var argument in Arguments)
        {
            argument.CollectReferences(context, into);
        }
    }

    internal override SpreadsheetLambda? EvaluateLambda(SpreadsheetEvalContext context)
    {
        if (string.Equals(Name, "LAMBDA", StringComparison.OrdinalIgnoreCase))
        {
            return BuildLambda(context);
        }

        if (string.Equals(Name, "LET", StringComparison.OrdinalIgnoreCase))
        {
            return EvaluateLet(context, true).lambda;
        }

        return null;
    }

    public override SpreadsheetValueList EvaluateList(SpreadsheetEvalContext context)
    {
        if (context.Depth >= KryptonSpreadsheetLimits.MaxFormulaDepth)
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value));
        }

        context.Depth++;
        try
        {
            if (string.Equals(Name, "LET", StringComparison.OrdinalIgnoreCase))
            {
                return EvaluateLet(context, false).list;
            }

            if (string.Equals(Name, "LAMBDA", StringComparison.OrdinalIgnoreCase))
            {
                context.Lambda = BuildLambda(context);
                return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Calc));
            }

            if (string.Equals(Name, "IF", StringComparison.OrdinalIgnoreCase))
            {
                return EvaluateIfList(context);
            }

            if (string.Equals(Name, "IFERROR", StringComparison.OrdinalIgnoreCase))
            {
                return EvaluateIfErrorList(context);
            }

            if (string.Equals(Name, "IFNA", StringComparison.OrdinalIgnoreCase))
            {
                return EvaluateIfNaList(context);
            }

            if (string.Equals(Name, "IFS", StringComparison.OrdinalIgnoreCase))
            {
                return EvaluateIfsList(context);
            }

            if (string.Equals(Name, "SWITCH", StringComparison.OrdinalIgnoreCase))
            {
                return EvaluateSwitchList(context);
            }

            if (context.Workbook.Functions.TryGetArray(Name, out var array))
            {
                return array(new KryptonSpreadsheetFunctionArgs(Arguments, context));
            }

            return SpreadsheetArray.Single(EvaluateScalarBody(context));
        }
        finally
        {
            context.Depth--;
        }
    }

    public override KryptonSpreadsheetValue EvaluateScalar(SpreadsheetEvalContext context)
    {
        if (context.Depth >= KryptonSpreadsheetLimits.MaxFormulaDepth)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        context.Depth++;
        try
        {
            return EvaluateScalarBody(context);
        }
        finally
        {
            context.Depth--;
        }
    }

    private KryptonSpreadsheetValue EvaluateScalarBody(SpreadsheetEvalContext context)
    {
            if (string.Equals(Name, "LET", StringComparison.OrdinalIgnoreCase))
            {
                var list = EvaluateLet(context, false).list;
                return list.Count == 1 ? list[0] : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
            }

            if (string.Equals(Name, "LAMBDA", StringComparison.OrdinalIgnoreCase))
            {
                context.Lambda = BuildLambda(context);
                return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Calc);
            }

            if (string.Equals(Name, "IF", StringComparison.OrdinalIgnoreCase))
            {
                return EvaluateIf(context);
            }

            if (string.Equals(Name, "IFERROR", StringComparison.OrdinalIgnoreCase))
            {
                return EvaluateIfError(context);
            }

            if (string.Equals(Name, "IFNA", StringComparison.OrdinalIgnoreCase))
            {
                return EvaluateIfNa(context);
            }

            if (string.Equals(Name, "IFS", StringComparison.OrdinalIgnoreCase))
            {
                return EvaluateIfs(context);
            }

            if (string.Equals(Name, "SWITCH", StringComparison.OrdinalIgnoreCase))
            {
                return EvaluateSwitch(context);
            }

            if (!context.Workbook.Functions.TryGet(Name, out var function))
            {
                return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Name);
            }

            return function(new KryptonSpreadsheetFunctionArgs(Arguments, context));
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

    private KryptonSpreadsheetValue EvaluateIfNa(SpreadsheetEvalContext context)
    {
        if (Arguments.Length != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var value = Arguments[0].EvaluateScalar(context);
        return value.IsError && value.Error == KryptonSpreadsheetErrorKind.NotAvailable
            ? Arguments[1].EvaluateScalar(context)
            : value;
    }

    private KryptonSpreadsheetValue EvaluateIfs(SpreadsheetEvalContext context)
    {
        if (Arguments.Length < 2 || (Arguments.Length % 2) != 0)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        for (var i = 0; i < Arguments.Length; i += 2)
        {
            var condition = Arguments[i].EvaluateScalar(context);
            if (condition.IsError)
            {
                return condition;
            }

            if (IsTrue(condition))
            {
                return Arguments[i + 1].EvaluateScalar(context);
            }
        }

        return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable);
    }

    private KryptonSpreadsheetValue EvaluateSwitch(SpreadsheetEvalContext context)
    {
        if (Arguments.Length < 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var expression = Arguments[0].EvaluateScalar(context);
        if (expression.IsError)
        {
            return expression;
        }

        var lastPair = (Arguments.Length % 2) == 0 ? Arguments.Length - 1 : Arguments.Length;
        for (var i = 1; i + 1 < lastPair; i += 2)
        {
            var match = Arguments[i].EvaluateScalar(context);
            if (match.IsError)
            {
                return match;
            }

            if (SpreadsheetCompare.Compare(expression, match, SpreadsheetTokenKind.Equal))
            {
                return Arguments[i + 1].EvaluateScalar(context);
            }
        }

        return (Arguments.Length % 2) == 0
            ? Arguments[Arguments.Length - 1].EvaluateScalar(context)
            : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable);
    }

    private SpreadsheetLambda? BuildLambda(SpreadsheetEvalContext context)
    {
        if (Arguments.Length < 1)
        {
            return null;
        }

        var parameters = new string[Arguments.Length - 1];
        for (var i = 0; i < parameters.Length; i++)
        {
            if (Arguments[i] is NameNode name)
            {
                parameters[i] = name.Name;
            }
            else
            {
                return null;
            }
        }

        Dictionary<string, SpreadsheetBinding>? captured = null;
        if (context.Bindings != null)
        {
            captured = new Dictionary<string, SpreadsheetBinding>(context.Bindings, StringComparer.OrdinalIgnoreCase);
        }

        return new SpreadsheetLambda(parameters, Arguments[Arguments.Length - 1], captured);
    }

    private (SpreadsheetValueList list, SpreadsheetLambda? lambda) EvaluateLet(SpreadsheetEvalContext context, bool lambdaOnly)
    {
        if (Arguments.Length < 3 || (Arguments.Length % 2) == 0)
        {
            return (SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value)), null);
        }

        var next = context.PushBindings();
        for (var i = 0; i < Arguments.Length - 1; i += 2)
        {
            if (!(Arguments[i] is NameNode name))
            {
                return (SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value)), null);
            }

            var lambda = Arguments[i + 1].EvaluateLambda(next);
            if (lambda != null)
            {
                next.Bindings![name.Name] = SpreadsheetBinding.FromLambda(lambda);
            }
            else
            {
                var values = Arguments[i + 1].EvaluateList(next);
                next.Bindings![name.Name] = values.Count == 1 && values.Rows <= 1 && values.Columns <= 1
                    ? SpreadsheetBinding.FromScalar(values[0])
                    : SpreadsheetBinding.FromArray(values);
            }
        }

        if (lambdaOnly)
        {
            return (SpreadsheetArray.Single(KryptonSpreadsheetValue.Empty), Arguments[Arguments.Length - 1].EvaluateLambda(next));
        }

        var bodyLambda = Arguments[Arguments.Length - 1].EvaluateLambda(next);
        if (bodyLambda != null)
        {
            context.Lambda = bodyLambda;
            return (SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Calc)), bodyLambda);
        }

        context.Volatile |= next.Volatile;
        return (Arguments[Arguments.Length - 1].EvaluateList(next), null);
    }

    private SpreadsheetValueList EvaluateIfList(SpreadsheetEvalContext context)
    {
        if (Arguments.Length < 2 || Arguments.Length > 3)
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value));
        }

        var condition = Arguments[0].EvaluateScalar(context);
        if (condition.IsError)
        {
            return SpreadsheetArray.Single(condition);
        }

        if (!IsTrue(condition))
        {
            return Arguments.Length == 3
                ? Arguments[2].EvaluateList(context)
                : SpreadsheetArray.Single(KryptonSpreadsheetValue.FromBoolean(false));
        }

        return Arguments[1].EvaluateList(context);
    }

    private SpreadsheetValueList EvaluateIfErrorList(SpreadsheetEvalContext context)
    {
        if (Arguments.Length != 2)
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value));
        }

        var value = Arguments[0].EvaluateList(context);
        return value.Count == 1 && value[0].IsError ? Arguments[1].EvaluateList(context) : value;
    }

    private SpreadsheetValueList EvaluateIfNaList(SpreadsheetEvalContext context)
    {
        if (Arguments.Length != 2)
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value));
        }

        var value = Arguments[0].EvaluateList(context);
        return value.Count == 1 && value[0].IsError && value[0].Error == KryptonSpreadsheetErrorKind.NotAvailable
            ? Arguments[1].EvaluateList(context)
            : value;
    }

    private SpreadsheetValueList EvaluateIfsList(SpreadsheetEvalContext context)
    {
        if (Arguments.Length < 2 || (Arguments.Length % 2) != 0)
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value));
        }

        for (var i = 0; i < Arguments.Length; i += 2)
        {
            var condition = Arguments[i].EvaluateScalar(context);
            if (condition.IsError)
            {
                return SpreadsheetArray.Single(condition);
            }

            if (IsTrue(condition))
            {
                return Arguments[i + 1].EvaluateList(context);
            }
        }

        return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable));
    }

    private SpreadsheetValueList EvaluateSwitchList(SpreadsheetEvalContext context)
    {
        if (Arguments.Length < 3)
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value));
        }

        var expression = Arguments[0].EvaluateScalar(context);
        if (expression.IsError)
        {
            return SpreadsheetArray.Single(expression);
        }

        var lastPair = (Arguments.Length % 2) == 0 ? Arguments.Length - 1 : Arguments.Length;
        for (var i = 1; i + 1 < lastPair; i += 2)
        {
            var match = Arguments[i].EvaluateScalar(context);
            if (match.IsError)
            {
                return SpreadsheetArray.Single(match);
            }

            if (SpreadsheetCompare.Compare(expression, match, SpreadsheetTokenKind.Equal))
            {
                return Arguments[i + 1].EvaluateList(context);
            }
        }

        return (Arguments.Length % 2) == 0
            ? Arguments[Arguments.Length - 1].EvaluateList(context)
            : SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable));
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