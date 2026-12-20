#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>A worksheet table used by structured references such as <c>Table1[Qty]</c>.</summary>
public sealed class KryptonSpreadsheetTable
{
    private readonly List<string> _columns = new List<string>();

    internal KryptonSpreadsheetTable(KryptonSpreadsheetWorksheet sheet, string name, KryptonSpreadsheetRange range, bool hasHeaders, bool hasTotals)
    {
        Sheet = sheet;
        Name = name;
        Range = range;
        HasHeaders = hasHeaders;
        HasTotals = hasTotals;
    }

    /// <summary>Gets the sheet that owns the table.</summary>
    public KryptonSpreadsheetWorksheet Sheet { get; }

    /// <summary>Gets or sets the table name.</summary>
    public string Name { get; set; }

    /// <summary>Gets or sets the table rectangle, including the header and totals rows when those flags are set.</summary>
    public KryptonSpreadsheetRange Range { get; set; }

    /// <summary>Gets or sets a value indicating that the first row holds column names.</summary>
    public bool HasHeaders { get; set; }

    /// <summary>Gets or sets a value indicating that the last row is a totals row.</summary>
    public bool HasTotals { get; set; }

    /// <summary>Gets the column names, left to right.</summary>
    public IReadOnlyList<string> ColumnNames => _columns;

    internal void RefreshColumnNames()
    {
        _columns.Clear();
        var width = Range.Right - Range.Left + 1;
        for (var i = 0; i < width; i++)
        {
            var name = "Column" + (i + 1).ToString(CultureInfo.InvariantCulture);
            if (HasHeaders)
            {
                var value = Sheet.GetValue(new KryptonSpreadsheetAddress(Range.Left + i, Range.Top));
                var text = value.ToGeneralString(CultureInfo.CurrentCulture);
                if (!string.IsNullOrWhiteSpace(text))
                {
                    name = text;
                }
            }

            _columns.Add(name);
        }
    }

    internal int IndexOfColumn(string name)
    {
        for (var i = 0; i < _columns.Count; i++)
        {
            if (string.Equals(_columns[i], name, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return -1;
    }

    internal KryptonSpreadsheetTable Clone(KryptonSpreadsheetWorksheet sheet)
    {
        var copy = new KryptonSpreadsheetTable(sheet, Name, Range, HasHeaders, HasTotals);
        copy._columns.AddRange(_columns);
        return copy;
    }

    internal void GetDataBounds(out int top, out int bottom)
    {
        top = HasHeaders ? Range.Top + 1 : Range.Top;
        bottom = HasTotals ? Range.Bottom - 1 : Range.Bottom;
        if (bottom < top)
        {
            bottom = top - 1;
        }
    }
}
