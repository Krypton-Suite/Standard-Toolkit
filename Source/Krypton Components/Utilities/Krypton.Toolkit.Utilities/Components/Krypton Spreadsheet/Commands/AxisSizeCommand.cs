#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>Restores one row height or column width.</summary>
internal sealed class AxisSizeCommand : KryptonSpreadsheetCommand
{
    #region Instance Fields

    private readonly int _sheetId;
    private readonly bool _row;
    private readonly int _index;
    private readonly int _before;
    private readonly int _after;

    #endregion

    #region Implementation
     
    public AxisSizeCommand(int sheetId, bool row, int index, int before, int after)
    {
        _sheetId = sheetId;
        _row = row;
        _index = index;
        _before = before;
        _after = after;
    }

    public override string Name => _row ? "Resize row" : "Resize column";

    public override void Undo(KryptonSpreadsheetWorkbook workbook) => Apply(workbook, _before);

    public override void Redo(KryptonSpreadsheetWorkbook workbook) => Apply(workbook, _after);

    private void Apply(KryptonSpreadsheetWorkbook workbook, int size)
    {
        var sheet = workbook.FindWorksheet(_sheetId);
        if (sheet == null)
        {
            return;
        }

        if (_row)
        {
            sheet.SetRowHeightDirect(_index, size);
        }
        else
        {
            sheet.SetColumnWidthDirect(_index, size);
        }
    }

    #endregion
}
