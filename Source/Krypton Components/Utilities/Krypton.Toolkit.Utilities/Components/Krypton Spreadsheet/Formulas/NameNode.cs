#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

internal sealed class NameNode : FormulaNode
{
    public NameNode(string name)
    {
        Name = name;
    }

    public string Name { get; }

    internal override bool IsReferenceLike => true;

    internal override SpreadsheetLambda? EvaluateLambda(SpreadsheetEvalContext context) =>
        context.TryGetBinding(Name, out var binding) ? binding.Lambda : null;

    public override KryptonSpreadsheetValue EvaluateScalar(SpreadsheetEvalContext context)
    {
        if (context.TryGetBinding(Name, out var binding))
        {
            return binding.Scalar;
        }

        if (!context.Workbook.TryGetNamedRange(Name, out var named))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Name);
        }

        var reference = new ReferenceNode(named!.SheetName, named.Range.Start, named.Range.End);
        return reference.EvaluateScalar(context);
    }

    public override SpreadsheetValueList EvaluateList(SpreadsheetEvalContext context)
    {
        if (context.TryGetBinding(Name, out var binding))
        {
            return binding.Array ?? SpreadsheetArray.Single(binding.Scalar);
        }

        if (!context.Workbook.TryGetNamedRange(Name, out var named))
        {
            var failed = new SpreadsheetValueList();
            failed.Add(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Name));
            return failed;
        }

        var reference = new ReferenceNode(named!.SheetName, named.Range.Start, named.Range.End);
        return reference.EvaluateList(context);
    }

    internal override void CollectReferences(SpreadsheetEvalContext context, List<SpreadsheetHighlight> into)
    {
        if (context.Workbook.TryGetNamedRange(Name, out var named) && named != null)
        {
            into.Add(new SpreadsheetHighlight(named.SheetName, named.Range.Top, named.Range.Left, named.Range.Bottom, named.Range.Right));
        }
    }
}