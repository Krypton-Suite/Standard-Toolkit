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

    public override KryptonSpreadsheetValue EvaluateScalar(SpreadsheetEvalContext context)
    {
        if (!context.Workbook.TryGetNamedRange(Name, out var named))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Name);
        }

        var reference = new ReferenceNode(named!.SheetName, named.Range.Start, named.Range.End);
        return reference.EvaluateScalar(context);
    }

    public override SpreadsheetValueList EvaluateList(SpreadsheetEvalContext context)
    {
        if (!context.Workbook.TryGetNamedRange(Name, out var named))
        {
            var failed = new SpreadsheetValueList();
            failed.Add(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Name));
            return failed;
        }

        var reference = new ReferenceNode(named!.SheetName, named.Range.Start, named.Range.End);
        return reference.EvaluateList(context);
    }
}