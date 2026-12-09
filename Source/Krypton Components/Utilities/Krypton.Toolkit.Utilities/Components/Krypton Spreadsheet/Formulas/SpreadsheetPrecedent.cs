#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

internal readonly struct SpreadsheetPrecedent
{
    public int SheetId { get; }
    public int Row1 { get; }
    public int Column1 { get; }
    public int Row2 { get; }
    public int Column2 { get; }

    public SpreadsheetPrecedent(int sheetId, int row1, int column1, int row2, int column2)
    {
        SheetId = sheetId;
        Row1 = Math.Min(row1, row2);
        Column1 = Math.Min(column1, column2);
        Row2 = Math.Max(row1, row2);
        Column2 = Math.Max(column1, column2);
    }

    public long CellCount => ((long)Row2 - Row1 + 1L) * ((long)Column2 - Column1 + 1L);

    public bool Contains(int sheetId, int row, int column) =>
        SheetId == sheetId && row >= Row1 && row <= Row2 && column >= Column1 && column <= Column2;
}