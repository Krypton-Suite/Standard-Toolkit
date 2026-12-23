#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

internal abstract class FormulaNode
{
    public abstract KryptonSpreadsheetValue EvaluateScalar(SpreadsheetEvalContext context);

    public virtual SpreadsheetValueList EvaluateList(SpreadsheetEvalContext context) =>
        SpreadsheetArray.Single(EvaluateScalar(context));

    /// <summary>Returns a lambda when this node produces one. Most nodes return null.</summary>
    internal virtual SpreadsheetLambda? EvaluateLambda(SpreadsheetEvalContext context) => null;

    /// <summary>Collects rectangular references used by this node, for formula highlighting.</summary>
    internal virtual void CollectReferences(SpreadsheetEvalContext context, List<SpreadsheetHighlight> into)
    {
    }

    /// <summary>True when this node is a reference, a name, a union, or an intersection.</summary>
    internal virtual bool IsReferenceLike => false;
}