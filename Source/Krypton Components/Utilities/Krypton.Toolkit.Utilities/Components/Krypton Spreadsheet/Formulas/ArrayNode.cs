#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>A literal array constant such as <c>{1,2;3,4}</c>. A multi-cell constant is not a scalar.</summary>
internal sealed class ArrayNode : FormulaNode
{
    public ArrayNode(KryptonSpreadsheetValue[] values, int rows, int columns)
    {
        Values = values ?? Array.Empty<KryptonSpreadsheetValue>();
        Rows = rows;
        Columns = columns;
    }

    public KryptonSpreadsheetValue[] Values { get; }

    public int Rows { get; }

    public int Columns { get; }

    public override KryptonSpreadsheetValue EvaluateScalar(SpreadsheetEvalContext context) =>
        Values.Length == 1 ? Values[0] : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);

    // Spill uses EvaluateList. A scalar caller still sees #VALUE! for a multi-cell constant.

    public override SpreadsheetValueList EvaluateList(SpreadsheetEvalContext context)
    {
        var list = new SpreadsheetValueList { Rows = Rows, Columns = Columns };
        for (var i = 0; i < Values.Length; i++)
        {
            list.Add(Values[i]);
        }

        return list;
    }
}
