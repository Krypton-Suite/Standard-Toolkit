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

    public virtual SpreadsheetValueList EvaluateList(SpreadsheetEvalContext context)
    {
        var list = new SpreadsheetValueList { Rows = 1, Columns = 1 };
        list.Add(EvaluateScalar(context));
        return list;
    }
}