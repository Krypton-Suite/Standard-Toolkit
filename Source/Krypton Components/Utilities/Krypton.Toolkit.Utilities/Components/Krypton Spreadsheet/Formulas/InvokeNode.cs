#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>Invokes a lambda, including <c>LAMBDA(x,x+1)(3)</c>.</summary>
internal sealed class InvokeNode : FormulaNode
{
    public InvokeNode(FormulaNode target, FormulaNode[] arguments)
    {
        Target = target;
        Arguments = arguments ?? Array.Empty<FormulaNode>();
    }

    public FormulaNode Target { get; }

    public FormulaNode[] Arguments { get; }

    internal override void CollectReferences(SpreadsheetEvalContext context, List<SpreadsheetHighlight> into)
    {
        Target.CollectReferences(context, into);
        foreach (var argument in Arguments)
        {
            argument.CollectReferences(context, into);
        }
    }

    public override KryptonSpreadsheetValue EvaluateScalar(SpreadsheetEvalContext context)
    {
        var list = EvaluateList(context);
        return list.Count == 1 ? list[0] : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
    }

    public override SpreadsheetValueList EvaluateList(SpreadsheetEvalContext context)
    {
        var lambda = Target.EvaluateLambda(context);
        if (lambda == null)
        {
            return SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value));
        }

        return lambda.Invoke(context, Arguments);
    }

    internal override SpreadsheetLambda? EvaluateLambda(SpreadsheetEvalContext context)
    {
        var list = EvaluateList(context);
        return context.Lambda;
    }
}
