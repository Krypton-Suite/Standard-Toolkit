#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

internal sealed class CellChangeCommand : KryptonSpreadsheetCommand
{
    private readonly int _sheetId;
    private readonly SpreadsheetCellMemento _before;
    private readonly SpreadsheetCellMemento _after;

    public CellChangeCommand(int sheetId, SpreadsheetCellMemento before, SpreadsheetCellMemento after)
    {
        _sheetId = sheetId;
        _before = before;
        _after = after;
    }

    public override string Name => "Edit cell";

    public override void Undo(KryptonSpreadsheetWorkbook workbook) => Restore(workbook, _before);

    public override void Redo(KryptonSpreadsheetWorkbook workbook) => Restore(workbook, _after);

    private void Restore(KryptonSpreadsheetWorkbook workbook, SpreadsheetCellMemento memento)
    {
        var sheet = workbook.FindWorksheet(_sheetId);
        sheet?.RestoreCell(memento);
    }
}