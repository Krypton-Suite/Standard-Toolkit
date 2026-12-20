#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>A rectangular reference collected from a formula for grid highlighting.</summary>
internal readonly struct SpreadsheetHighlight
{
    public SpreadsheetHighlight(string sheet, int row1, int column1, int row2, int column2)
    {
        Sheet = sheet ?? string.Empty;
        Row1 = Math.Min(row1, row2);
        Column1 = Math.Min(column1, column2);
        Row2 = Math.Max(row1, row2);
        Column2 = Math.Max(column1, column2);
    }

    public string Sheet { get; }

    public int Row1 { get; }

    public int Column1 { get; }

    public int Row2 { get; }

    public int Column2 { get; }
}
