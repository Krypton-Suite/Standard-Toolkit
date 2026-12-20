#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

internal struct SpreadsheetToken
{
    public SpreadsheetTokenKind Kind;
    public string Text;
    public double Number;
    public string Sheet;
    public KryptonSpreadsheetAddress Start;
    public KryptonSpreadsheetAddress End;
    public bool IsRange;
    public bool WholeColumn;
    public bool WholeRow;
    public bool LeadingSpace;
    public KryptonSpreadsheetErrorKind Error;
}