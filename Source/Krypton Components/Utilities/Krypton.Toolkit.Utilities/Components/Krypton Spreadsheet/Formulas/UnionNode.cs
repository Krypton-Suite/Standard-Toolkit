#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>A parenthesized union of references, such as <c>(A1:A2,C1:C2)</c>.</summary>
internal sealed class UnionNode : FormulaNode
{
    public UnionNode(FormulaNode[] parts)
    {
        Parts = parts ?? Array.Empty<FormulaNode>();
    }

    public FormulaNode[] Parts { get; }

    internal override bool IsReferenceLike => true;

    public override KryptonSpreadsheetValue EvaluateScalar(SpreadsheetEvalContext context)
    {
        var list = EvaluateList(context);
        return list.Count == 1 ? list[0] : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
    }

    public override SpreadsheetValueList EvaluateList(SpreadsheetEvalContext context)
    {
        var list = new SpreadsheetValueList { Rows = 0, Columns = 1 };
        foreach (var part in Parts)
        {
            var values = part.EvaluateList(context);
            foreach (var value in values)
            {
                list.Add(value);
            }
        }

        list.Rows = list.Count;
        return list;
    }

    internal override void CollectReferences(SpreadsheetEvalContext context, List<SpreadsheetHighlight> into)
    {
        foreach (var part in Parts)
        {
            part.CollectReferences(context, into);
        }
    }
}
