#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>Raised for a worksheet.</summary>
public class KryptonSpreadsheetWorksheetEventArgs : EventArgs
{
    /// <summary>Creates event data.</summary>
    public KryptonSpreadsheetWorksheetEventArgs(KryptonSpreadsheetWorksheet worksheet)
    {
        ThrowHelper.ThrowIfNull(worksheet, nameof(worksheet));
        Worksheet = worksheet;
    }

    /// <summary>Gets the worksheet.</summary>
    public KryptonSpreadsheetWorksheet Worksheet { get; }
}

/// <summary>Raised for a cell.</summary>
public class KryptonSpreadsheetCellEventArgs : EventArgs
{
    /// <summary>Creates event data.</summary>
    public KryptonSpreadsheetCellEventArgs(KryptonSpreadsheetWorksheet worksheet, KryptonSpreadsheetAddress address)
    {
        ThrowHelper.ThrowIfNull(worksheet, nameof(worksheet));
        Worksheet = worksheet;
        Address = address;
    }

    /// <summary>Gets the worksheet.</summary>
    public KryptonSpreadsheetWorksheet Worksheet { get; }

    /// <summary>Gets the cell address.</summary>
    public KryptonSpreadsheetAddress Address { get; }
}

/// <summary>Raised before an edit or a file operation that the listener may cancel.</summary>
public class KryptonSpreadsheetCancelEventArgs : CancelEventArgs
{
    /// <summary>Creates event data.</summary>
    public KryptonSpreadsheetCancelEventArgs(KryptonSpreadsheetWorksheet? worksheet, KryptonSpreadsheetAddress address)
    {
        Worksheet = worksheet;
        Address = address;
    }

    /// <summary>Gets the worksheet, when the operation is about a cell.</summary>
    public KryptonSpreadsheetWorksheet? Worksheet { get; }

    /// <summary>Gets the address, when the operation is about a cell.</summary>
    public KryptonSpreadsheetAddress Address { get; }
}

/// <summary>Raised when a formula produces an error result.</summary>
public sealed class KryptonSpreadsheetCalculationErrorEventArgs : EventArgs
{
    /// <summary>Creates event data.</summary>
    public KryptonSpreadsheetCalculationErrorEventArgs(KryptonSpreadsheetWorksheet worksheet, KryptonSpreadsheetAddress address, KryptonSpreadsheetErrorKind error)
    {
        ThrowHelper.ThrowIfNull(worksheet, nameof(worksheet));
        Worksheet = worksheet;
        Address = address;
        Error = error;
    }

    /// <summary>Gets the worksheet.</summary>
    public KryptonSpreadsheetWorksheet Worksheet { get; }

    /// <summary>Gets the cell.</summary>
    public KryptonSpreadsheetAddress Address { get; }

    /// <summary>Gets the error.</summary>
    public KryptonSpreadsheetErrorKind Error { get; }
}

/// <summary>
/// Raised while a cell is painted. Listeners may replace the display text.
/// This does not change the stored value.
/// </summary>
public sealed class KryptonSpreadsheetCellFormattingEventArgs : EventArgs
{
    /// <summary>Creates event data.</summary>
    public KryptonSpreadsheetCellFormattingEventArgs(KryptonSpreadsheetWorksheet worksheet, KryptonSpreadsheetAddress address, string text)
    {
        ThrowHelper.ThrowIfNull(worksheet, nameof(worksheet));
        Worksheet = worksheet;
        Address = address;
        Text = text ?? string.Empty;
    }

    /// <summary>Gets the worksheet.</summary>
    public KryptonSpreadsheetWorksheet Worksheet { get; }

    /// <summary>Gets the cell.</summary>
    public KryptonSpreadsheetAddress Address { get; }

    /// <summary>Gets or sets the text that will be painted.</summary>
    public string Text { get; set; }
}

/// <summary>A named range. Names are workbook-global in this release.</summary>
public sealed class KryptonSpreadsheetNamedRange
{
    internal KryptonSpreadsheetNamedRange(string name, string sheetName, KryptonSpreadsheetRange range)
    {
        Name = name;
        SheetName = sheetName ?? string.Empty;
        Range = range;
    }

    /// <summary>Gets the name.</summary>
    public string Name { get; }

    /// <summary>Gets the sheet the name belongs to. Empty means the name is global and <see cref="Range"/> is on that sheet's name stored here.</summary>
    public string SheetName { get; }

    /// <summary>Gets or sets the range.</summary>
    public KryptonSpreadsheetRange Range { get; set; }
}

/// <summary>
/// Placeholder for a future chart. The spreadsheet does not draw charts.
/// The collection exists so a later chart model can attach without replacing the worksheet.
/// </summary>
public sealed class KryptonSpreadsheetChartDefinition
{
    /// <summary>Gets or sets the chart name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the data range the chart should read.</summary>
    public KryptonSpreadsheetRange Source { get; set; }

    /// <summary>Gets or sets a caller-defined chart type token, such as <c>Column</c> or <c>Line</c>.</summary>
    public string ChartType { get; set; } = string.Empty;
}

/// <summary>Thrown when a workbook file cannot be read or written. The message names the reason. It does not include file bytes.</summary>
public class KryptonSpreadsheetFileException : Exception
{
    /// <summary>Creates an exception.</summary>
    public KryptonSpreadsheetFileException(string message)
        : base(message)
    {
    }

    /// <summary>Creates an exception with an inner cause.</summary>
    public KryptonSpreadsheetFileException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
