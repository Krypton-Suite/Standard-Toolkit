#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

internal sealed class WorkbookSheetsCommand : KryptonSpreadsheetCommand
{
    private readonly List<int> _beforeOrder;
    private readonly List<int> _afterOrder;
    private readonly Dictionary<int, SpreadsheetSheetMemento> _before;
    private readonly Dictionary<int, SpreadsheetSheetMemento> _after;

    public WorkbookSheetsCommand(
        List<int> beforeOrder,
        List<int> afterOrder,
        Dictionary<int, SpreadsheetSheetMemento> before,
        Dictionary<int, SpreadsheetSheetMemento> after)
    {
        _beforeOrder = beforeOrder;
        _afterOrder = afterOrder;
        _before = before;
        _after = after;
    }

    public override string Name => "Worksheets";

    public override void Undo(KryptonSpreadsheetWorkbook workbook) => workbook.RestoreSheets(_beforeOrder, _before);

    public override void Redo(KryptonSpreadsheetWorkbook workbook) => workbook.RestoreSheets(_afterOrder, _after);
}