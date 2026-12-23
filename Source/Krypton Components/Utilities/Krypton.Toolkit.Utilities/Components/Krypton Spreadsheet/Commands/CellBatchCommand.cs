#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>One undo step for every edit recorded between <see cref="KryptonSpreadsheetWorkbook.BeginUpdate"/> and <see cref="KryptonSpreadsheetWorkbook.EndUpdate"/>.</summary>
internal sealed class CellBatchCommand : KryptonSpreadsheetCommand
{
    private readonly List<KryptonSpreadsheetCommand> _changes = new List<KryptonSpreadsheetCommand>();

    public int Count => _changes.Count;

    public void Add(KryptonSpreadsheetCommand command) => _changes.Add(command);

    public override string Name => "Edit cells";

    public override void Undo(KryptonSpreadsheetWorkbook workbook) => Replay(workbook, true);

    public override void Redo(KryptonSpreadsheetWorkbook workbook) => Replay(workbook, false);

    private void Replay(KryptonSpreadsheetWorkbook workbook, bool undo)
    {
        var suspended = workbook.SuspendCalculation;
        workbook.SuspendCalculation = true;
        try
        {
            if (undo)
            {
                for (var i = _changes.Count - 1; i >= 0; i--)
                {
                    _changes[i].Undo(workbook);
                }
            }
            else
            {
                for (var i = 0; i < _changes.Count; i++)
                {
                    _changes[i].Redo(workbook);
                }
            }
        }
        finally
        {
            workbook.SuspendCalculation = suspended;
        }

        if (!suspended)
        {
            workbook.MarkFormulasDirty();
            workbook.RecalculateIfAutomatic();
        }
    }
}
