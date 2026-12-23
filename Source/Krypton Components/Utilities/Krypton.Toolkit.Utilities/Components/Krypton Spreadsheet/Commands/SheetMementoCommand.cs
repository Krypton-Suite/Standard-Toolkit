#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

internal sealed class SheetMementoCommand : KryptonSpreadsheetCommand
{
    private readonly int _sheetId;
    private readonly SpreadsheetSheetMemento _before;
    private readonly SpreadsheetSheetMemento _after;

    public SheetMementoCommand(int sheetId, SpreadsheetSheetMemento before, SpreadsheetSheetMemento after)
    {
        _sheetId = sheetId;
        _before = before;
        _after = after;
    }

    public override string Name => "Change sheet";

    public override void Undo(KryptonSpreadsheetWorkbook workbook) => workbook.FindWorksheet(_sheetId)?.RestoreMemento(_before);

    public override void Redo(KryptonSpreadsheetWorkbook workbook) => workbook.FindWorksheet(_sheetId)?.RestoreMemento(_after);
}