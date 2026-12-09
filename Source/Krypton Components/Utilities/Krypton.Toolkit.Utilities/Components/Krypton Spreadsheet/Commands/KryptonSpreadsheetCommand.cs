#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>A command that can undo and redo one workbook change. The command does not snapshot the whole workbook unless the operation needs it.</summary>
public abstract class KryptonSpreadsheetCommand
{
    /// <summary>Gets a short name used by the status bar.</summary>
    public abstract string Name { get; }

    /// <summary>Reverses the command.</summary>
    public abstract void Undo(KryptonSpreadsheetWorkbook workbook);

    /// <summary>Applies the command again.</summary>
    public abstract void Redo(KryptonSpreadsheetWorkbook workbook);
}