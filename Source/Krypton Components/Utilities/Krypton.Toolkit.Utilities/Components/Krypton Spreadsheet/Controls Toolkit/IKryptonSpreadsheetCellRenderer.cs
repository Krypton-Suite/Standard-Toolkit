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
/// Optional paint hook for one cell. Return <c>false</c> to let the grid paint the cell.
/// </summary>
public interface IKryptonSpreadsheetCellRenderer
{
    /// <summary>Paints one cell. Return <c>true</c> when the hook painted the background and text.</summary>
    bool TryPaint(Graphics graphics, Rectangle bounds, KryptonSpreadsheetWorksheet worksheet, KryptonSpreadsheetAddress address, KryptonSpreadsheetValue value, KryptonSpreadsheetStyle style);
}