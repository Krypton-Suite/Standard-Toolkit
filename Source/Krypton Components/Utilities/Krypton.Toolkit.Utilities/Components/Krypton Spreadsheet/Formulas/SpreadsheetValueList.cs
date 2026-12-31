#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>A row-major list of values with the range dimensions that produced it.</summary>
public sealed class SpreadsheetValueList : List<KryptonSpreadsheetValue>
{
    /// <summary>Gets or sets the row count. A scalar is one row.</summary>
    public int Rows { get; set; } = 1;

    /// <summary>Gets or sets the column count. A scalar is one column.</summary>
    public int Columns { get; set; } = 1;
}