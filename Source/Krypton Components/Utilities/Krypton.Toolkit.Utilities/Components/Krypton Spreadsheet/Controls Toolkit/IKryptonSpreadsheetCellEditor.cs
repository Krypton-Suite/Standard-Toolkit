#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>
/// Replaces the built-in text editor for one editing session.
/// The control still owns commit, cancel, and the workbook write.
/// </summary>
public interface IKryptonSpreadsheetCellEditor
{
    /// <summary>Gets the control placed over the cell. It is parented by the grid while editing.</summary>
    Control Editor { get; }

    /// <summary>Shows the editor for one cell.</summary>
    void BeginEdit(KryptonSpreadsheetWorksheet? worksheet, KryptonSpreadsheetAddress address, string text, Rectangle bounds);

    /// <summary>Reads the text the user left in the editor.</summary>
    string EndEdit();

    /// <summary>Hides the editor without applying a value.</summary>
    void CancelEdit();
}