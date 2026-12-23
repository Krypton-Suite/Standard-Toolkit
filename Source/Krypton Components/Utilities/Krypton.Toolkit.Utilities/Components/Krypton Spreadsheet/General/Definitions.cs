#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

#region Enum KryptonSpreadsheetHorizontalAlignment

/// <summary>Horizontal placement of cell text.</summary>
public enum KryptonSpreadsheetHorizontalAlignment
{
    /// <summary>Numbers to the right, text to the left, Booleans centred, errors centred.</summary>
    General = 0,

    /// <summary>Align left.</summary>
    Left,

    /// <summary>Align centre.</summary>
    Center,

    /// <summary>Align right.</summary>
    Right
}

#endregion

#region Enum KryptonSpreadsheetVerticalAlignment

/// <summary>Vertical placement of cell text.</summary>
public enum KryptonSpreadsheetVerticalAlignment
{
    /// <summary>Align to the bottom of the cell.</summary>
    Bottom = 0,

    /// <summary>Align to the centre of the cell.</summary>
    Center,

    /// <summary>Align to the top of the cell.</summary>
    Top
}

#endregion

#region Enum KryptonSpreadsheetNumberFormatKind

/// <summary>Built-in number format categories. <see cref="KryptonSpreadsheetNumberFormatKind.Custom"/> uses a format string.</summary>
public enum KryptonSpreadsheetNumberFormatKind
{
    /// <summary>General display. The stored value is unchanged.</summary>
    General = 0,

    /// <summary>Fixed number of decimal places.</summary>
    Number,

    /// <summary>Currency with the culture symbol.</summary>
    Currency,

    /// <summary>Currency with a trailing symbol and parentheses for negatives.</summary>
    Accounting,

    /// <summary>The stored fraction multiplied by 100.</summary>
    Percentage,

    /// <summary>A date.</summary>
    Date,

    /// <summary>A time.</summary>
    Time,

    /// <summary>Scientific notation.</summary>
    Scientific,

    /// <summary>The text of the value, even when it is numeric.</summary>
    Text,

    /// <summary>A custom format string. See <see cref="KryptonSpreadsheetNumberFormat"/>.</summary>
    Custom
}

#endregion

#region Enum KryptonSpreadsheetBorderLineStyle

/// <summary>Line style for one edge of a cell.</summary>
public enum KryptonSpreadsheetBorderLineStyle
{
    /// <summary>No line.</summary>
    None = 0,

    /// <summary>A thin solid line.</summary>
    Thin,

    /// <summary>A medium solid line.</summary>
    Medium,

    /// <summary>A thick solid line.</summary>
    Thick,

    /// <summary>A dashed line.</summary>
    Dashed,

    /// <summary>A dotted line.</summary>
    Dotted,

    /// <summary>A double line.</summary>
    Double
}

#endregion

#region Enum SpreadsheetTokenKind

internal enum SpreadsheetTokenKind
{
    End,
    Number,
    String,
    Identifier,
    Reference,
    Plus,
    Minus,
    Star,
    Slash,
    Caret,
    Ampersand,
    Equal,
    NotEqual,
    Less,
    Greater,
    LessOrEqual,
    GreaterOrEqual,
    Percent,
    Comma,
    LParen,
    RParen,
    Colon,
    Semicolon,
    LBrace,
    RBrace,
    LBracket,
    RBracket,
    Error
}

#endregion

#region Enum KryptonSpreadsheetErrorKind

/// <summary>
/// Spreadsheet error values. These are data, not display strings.
/// </summary>
public enum KryptonSpreadsheetErrorKind
{
    /// <summary>No error.</summary>
    None = 0,

    /// <summary>Division by zero. Displayed as <c>#DIV/0!</c>.</summary>
    DivisionByZero,

    /// <summary>A value has the wrong type. Displayed as <c>#VALUE!</c>.</summary>
    Value,

    /// <summary>A reference is not valid. Displayed as <c>#REF!</c>.</summary>
    Reference,

    /// <summary>A name or function is not recognised. Displayed as <c>#NAME?</c>.</summary>
    Name,

    /// <summary>A number is outside the domain of a function. Displayed as <c>#NUM!</c>.</summary>
    Number,

    /// <summary>A lookup found nothing. Displayed as <c>#N/A</c>.</summary>
    NotAvailable,

    /// <summary>A range intersection is empty. Displayed as <c>#NULL!</c>.</summary>
    Null,

    /// <summary>The formula refers to itself, directly or through other cells.</summary>
    Circular,

    /// <summary>A spilled result cannot be written. Displayed as <c>#SPILL!</c>.</summary>
    Spill,

    /// <summary>The formula produced a result that cannot be stored in a cell. Displayed as <c>#CALC!</c>.</summary>
    Calc
}

#endregion

#region Class KryptonSpreadsheetLimits

/// <summary>
/// Grid limits and safety caps for <see cref="KryptonSpreadsheet"/>.
/// The limits describe the address space. They are not allocations.
/// </summary>
public static class KryptonSpreadsheetLimits
{
    /// <summary>Highest column index. Column 16384 is <c>XFD</c>.</summary>
    public const int MaxColumn = 16384;

    /// <summary>Highest row index.</summary>
    public const int MaxRow = 1048576;

    /// <summary>Maximum worksheet name length.</summary>
    public const int MaxSheetNameLength = 31;

    /// <summary>Maximum nested formula depth, including cell-to-cell evaluation.</summary>
    public const int MaxFormulaDepth = 64;

    /// <summary>Maximum characters accepted in one formula.</summary>
    public const int MaxFormulaLength = 8192;

    /// <summary>Default undo stack length.</summary>
    public const int DefaultHistoryLimit = 100;

    /// <summary>Uncompressed size cap for one package part.</summary>
    public const long MaxPackageEntryBytes = 32L * 1024L * 1024L;

    /// <summary>Maximum package parts read from one workbook file.</summary>
    public const int MaxPackageEntries = 4096;

    /// <summary>A range larger than this is registered as a span instead of one watch per cell.</summary>
    public const int MaxIndexedPrecedentCells = 4096;
}

#endregion

#region Enum KryptonSpreadsheetCalculationMode

/// <summary>When formulas run.</summary>
public enum KryptonSpreadsheetCalculationMode
{
    /// <summary>Recalculate after each edit.</summary>
    Automatic = 0,

    /// <summary>Recalculate only when <see cref="KryptonSpreadsheetWorkbook.Calculate"/> runs.</summary>
    Manual
}

#endregion

#region Enum KryptonSpreadsheetPasteMode

/// <summary>Which parts of a cell a copy or paste includes.</summary>
public enum KryptonSpreadsheetPasteMode
{
    /// <summary>Values, formulas, and formatting.</summary>
    All = 0,

    /// <summary>Calculated values only.</summary>
    Values,

    /// <summary>Formulas when present, otherwise values.</summary>
    Formulas,

    /// <summary>Formatting only.</summary>
    Formats
}

#endregion

#region Enum KryptonSpreadsheetFilterOperator

/// <summary>Comparison used by a column filter.</summary>
public enum KryptonSpreadsheetFilterOperator
{
    /// <summary>The display text or number equals the criteria.</summary>
    Equals = 0,

    /// <summary>The value does not equal the criteria.</summary>
    NotEquals,

    /// <summary>The display text contains the criteria.</summary>
    Contains,

    /// <summary>The number is greater than the criteria.</summary>
    GreaterThan,

    /// <summary>The number is less than the criteria.</summary>
    LessThan,

    /// <summary>The number is greater than or equal to the criteria.</summary>
    GreaterOrEqual,

    /// <summary>The number is less than or equal to the criteria.</summary>
    LessOrEqual
}

#endregion

#region Enum KryptonSpreadsheetSortDirection

/// <summary>Sort direction for a range.</summary>
public enum KryptonSpreadsheetSortDirection
{
    /// <summary>Smallest or A first.</summary>
    Ascending = 0,

    /// <summary>Largest or Z first.</summary>
    Descending
}

#endregion

#region Enum KryptonSpreadsheetFileFormat   

/// <summary>File formats the built-in providers read and write.</summary>
public enum KryptonSpreadsheetFileFormat
{
    /// <summary>Office Open XML spreadsheet.</summary>
    Xlsx = 0,

    /// <summary>Comma-separated values.</summary>
    Csv,

    /// <summary>Tab-separated values.</summary>
    Tsv
}

#endregion

#region Enum KryptonSpreadsheetValueKind

/// <summary>
/// Kind of payload stored in <see cref="KryptonSpreadsheetValue"/>.
/// A formula is not a value kind. It is text on the cell plus a cached value.
/// </summary>
public enum KryptonSpreadsheetValueKind
{
    /// <summary>The cell has no value.</summary>
    Empty = 0,

    /// <summary>An IEEE number. Integers and decimals are stored in this form.</summary>
    Number,

    /// <summary>Text.</summary>
    Text,

    /// <summary>A Boolean.</summary>
    Boolean,

    /// <summary>A date and time. Arithmetic uses the OLE Automation serial.</summary>
    DateTime,

    /// <summary>A spreadsheet error.</summary>
    Error
}

#endregion
