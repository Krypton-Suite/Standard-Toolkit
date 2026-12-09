#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

internal sealed class SpreadsheetEvalContext
{
    public SpreadsheetEvalContext(KryptonSpreadsheetWorkbook workbook, KryptonSpreadsheetWorksheet sheet, KryptonSpreadsheetAddress cell, HashSet<long> stack)
    {
        Workbook = workbook;
        Sheet = sheet;
        Cell = cell;
        Stack = stack ?? new HashSet<long>();
        Precedents = new List<SpreadsheetPrecedent>();
    }

    public KryptonSpreadsheetWorkbook Workbook { get; }

    public KryptonSpreadsheetWorksheet Sheet { get; }

    public KryptonSpreadsheetAddress Cell { get; }

    public HashSet<long> Stack { get; }

    public List<SpreadsheetPrecedent> Precedents { get; }

    public int Depth { get; set; }
}