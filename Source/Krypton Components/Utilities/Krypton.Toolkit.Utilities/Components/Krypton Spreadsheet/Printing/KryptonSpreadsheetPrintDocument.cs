#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>One printed block of rows and columns.</summary>
internal struct SpreadsheetPrintSlice
{
    public int RowStart;
    public int RowEnd;
    public int ColumnStart;
    public int ColumnEnd;
}

/// <summary>
/// Prints one worksheet. Page setup uses <see cref="PrintDocument.DefaultPageSettings"/>.
/// Charts, images, and headers other than repeating rows are not printed.
/// </summary>
[ToolboxItem(true)]
[DefaultProperty(nameof(Worksheet))]
[DesignerCategory(@"code")]
[Description("Prints a Krypton spreadsheet worksheet.")]
public class KryptonSpreadsheetPrintDocument : KryptonPrintDocument
{
    private readonly List<SpreadsheetPrintSlice> _pages = new List<SpreadsheetPrintSlice>();
    private int _pageIndex;
    private float _scale = 1f;
    private int _areaTop;
    private int _areaLeft;

    /// <summary>Gets or sets the worksheet to print.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public KryptonSpreadsheetWorksheet? Worksheet { get; set; }

    /// <summary>Gets or sets the print area. Null prints the used range.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public KryptonSpreadsheetRange? PrintArea { get; set; }

    /// <summary>Gets or sets a value indicating that grid lines are printed.</summary>
    [DefaultValue(true)]
    public bool PrintGridLines { get; set; } = true;

    /// <summary>Gets or sets a value indicating that row and column headings are printed.</summary>
    [DefaultValue(true)]
    public bool PrintHeadings { get; set; } = true;

    /// <summary>Gets or sets a value indicating that the page number is printed in the margin.</summary>
    [DefaultValue(true)]
    public bool ShowPageNumbers { get; set; } = true;

    /// <summary>Gets or sets how many pages wide the sheet should fit. Zero keeps <see cref="Scaling"/>.</summary>
    [DefaultValue(0)]
    public int FitToPagesWide { get; set; }

    /// <summary>Gets or sets how many pages tall the sheet should fit. Zero keeps <see cref="Scaling"/>.</summary>
    [DefaultValue(0)]
    public int FitToPagesTall { get; set; }

    /// <summary>Gets or sets a manual scale. 1 is 100 percent. Fit-to-page replaces it when either fit count is greater than zero.</summary>
    [DefaultValue(1f)]
    public float Scaling { get; set; } = 1f;

    /// <summary>Gets or sets how many leading rows of the print area repeat on every page.</summary>
    [DefaultValue(0)]
    public int RepeatingHeaderRows { get; set; }

    /// <summary>Gets the number of pages from the last pagination.</summary>
    [Browsable(false)]
    public int PageCount => _pages.Count;

    /// <inheritdoc />
    protected override void OnBeginPrint(PrintEventArgs e)
    {
        base.OnBeginPrint(e);
        _pages.Clear();
        _pageIndex = 0;
        _scale = 1f;
        if (Worksheet == null)
        {
            return;
        }

        var area = ResolveArea();
        _areaTop = area.Top;
        _areaLeft = area.Left;
        var page = PageSize();
        _scale = ResolveScale(area, page.Width, page.Height);
        Paginate(area, page.Width, page.Height);
        if (_pages.Count == 0)
        {
            _pages.Add(new SpreadsheetPrintSlice { RowStart = area.Top, RowEnd = area.Top, ColumnStart = area.Left, ColumnEnd = area.Left });
        }
    }

    /// <inheritdoc />
    protected override void OnPrintPage(PrintPageEventArgs e)
    {
        if (Worksheet == null || _pageIndex >= _pages.Count)
        {
            e.HasMorePages = false;
            return;
        }

        var slice = _pages[_pageIndex];
        var g = e.Graphics;
        if (g == null)
        {
            e.HasMorePages = false;
            return;
        }

        var bounds = e.MarginBounds;
        var x = bounds.Left;
        var y = bounds.Top;
        var heading = PrintHeadings ? (int)Math.Round(16 * _scale) : 0;
        using (var font = new Font(FontFamily.GenericSansSerif, Math.Max(6f, 8f * _scale)))
        using (var pen = new Pen(Color.Silver))
        using (var brush = new SolidBrush(Color.Black))
        {
            if (PrintHeadings)
            {
                var hx = x + heading;
                for (var column = slice.ColumnStart; column <= slice.ColumnEnd; column++)
                {
                    if (Worksheet.IsColumnHidden(column))
                    {
                        continue;
                    }

                    var width = ColumnWidth(column);
                    g.DrawString(KryptonSpreadsheetAddress.ColumnName(column), font, brush, new RectangleF(hx, y, width, heading));
                    hx += width;
                }

                y += heading;
            }

            var headerRows = Math.Max(0, Math.Min(RepeatingHeaderRows, slice.RowStart - _areaTop));
            for (var i = 0; i < headerRows; i++)
            {
                y = DrawRow(g, font, pen, brush, _areaTop + i, slice, x, y, heading);
            }

            for (var row = slice.RowStart; row <= slice.RowEnd; row++)
            {
                y = DrawRow(g, font, pen, brush, row, slice, x, y, heading);
            }

            if (ShowPageNumbers)
            {
                g.DrawString((_pageIndex + 1).ToString(CultureInfo.InvariantCulture), font, brush, bounds.Left, bounds.Bottom + 4);
            }
        }

        _pageIndex++;
        e.HasMorePages = _pageIndex < _pages.Count;
    }

    private int DrawRow(Graphics g, Font font, Pen pen, Brush brush, int row, SpreadsheetPrintSlice slice, int x, int y, int heading)
    {
        if (Worksheet != null && Worksheet.IsRowHidden(row))
        {
            return y;
        }

        var height = RowHeight(row);
        if (PrintHeadings)
        {
            g.DrawString(row.ToString(CultureInfo.InvariantCulture), font, brush, new RectangleF(x, y, heading, height));
        }

        var cellX = x + heading;
        for (var column = slice.ColumnStart; column <= slice.ColumnEnd; column++)
        {
            if (Worksheet != null && Worksheet.IsColumnHidden(column))
            {
                continue;
            }

            var width = ColumnWidth(column);
            var rect = new RectangleF(cellX, y, width, height);
            if (PrintGridLines)
            {
                g.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);
            }

            var text = Worksheet != null ? Worksheet.GetDisplayText(new KryptonSpreadsheetAddress(column, row)) : string.Empty;
            if (text.Length > 0)
            {
                g.DrawString(text, font, brush, rect);
            }

            cellX += width;
        }

        return y + height;
    }

    private void Paginate(KryptonSpreadsheetRange area, int pageWidth, int pageHeight)
    {
        var heading = PrintHeadings ? (int)Math.Round(16 * _scale) : 0;
        var columns = new List<int>();
        var columnStart = area.Left;
        var used = heading;
        for (var column = area.Left; column <= area.Right; column++)
        {
            if (Worksheet != null && Worksheet.IsColumnHidden(column))
            {
                continue;
            }

            var width = ColumnWidth(column);
            if (used + width > pageWidth && column > columnStart)
            {
                columns.Add(columnStart);
                columns.Add(column - 1);
                columnStart = column;
                used = heading;
            }

            used += width;
        }

        columns.Add(columnStart);
        columns.Add(area.Right);

        var repeating = Math.Max(0, RepeatingHeaderRows);
        var repeatingHeight = 0;
        for (var i = 0; i < repeating && area.Top + i <= area.Bottom; i++)
        {
            repeatingHeight += RowHeight(area.Top + i);
        }

        for (var c = 0; c < columns.Count; c += 2)
        {
            var rowStart = area.Top + repeating;
            if (rowStart > area.Bottom)
            {
                _pages.Add(new SpreadsheetPrintSlice { RowStart = area.Top, RowEnd = area.Bottom, ColumnStart = columns[c], ColumnEnd = columns[c + 1] });
                continue;
            }

            var usedHeight = heading + repeatingHeight;
            var pageRow = rowStart;
            for (var row = rowStart; row <= area.Bottom; row++)
            {
                if (Worksheet != null && Worksheet.IsRowHidden(row))
                {
                    continue;
                }

                var height = RowHeight(row);
                if (usedHeight + height > pageHeight && row > pageRow)
                {
                    _pages.Add(new SpreadsheetPrintSlice { RowStart = pageRow, RowEnd = row - 1, ColumnStart = columns[c], ColumnEnd = columns[c + 1] });
                    pageRow = row;
                    usedHeight = heading + repeatingHeight;
                }

                usedHeight += height;
            }

            _pages.Add(new SpreadsheetPrintSlice { RowStart = pageRow, RowEnd = area.Bottom, ColumnStart = columns[c], ColumnEnd = columns[c + 1] });
        }
    }

    private float ResolveScale(KryptonSpreadsheetRange area, int pageWidth, int pageHeight)
    {
        var scale = Scaling <= 0f ? 1f : Scaling;
        if (FitToPagesWide <= 0 && FitToPagesTall <= 0)
        {
            return scale;
        }

        var width = PrintHeadings ? 16 : 0;
        var height = PrintHeadings ? 16 : 0;
        for (var column = area.Left; column <= area.Right; column++)
        {
            if (Worksheet != null && !Worksheet.IsColumnHidden(column))
            {
                width += Math.Max(1, Worksheet.GetColumnWidth(column));
            }
        }

        for (var row = area.Top; row <= area.Bottom; row++)
        {
            if (Worksheet != null && !Worksheet.IsRowHidden(row))
            {
                height += Math.Max(1, Worksheet.GetRowHeight(row));
            }
        }

        var fit = 1f;
        if (FitToPagesWide > 0 && width > 0)
        {
            fit = Math.Min(fit, (FitToPagesWide * pageWidth) / ToHundredths(width));
        }

        if (FitToPagesTall > 0 && height > 0)
        {
            fit = Math.Min(fit, (FitToPagesTall * pageHeight) / ToHundredths(height));
        }

        return fit <= 0f ? scale : fit;
    }

    private KryptonSpreadsheetRange ResolveArea()
    {
        if (PrintArea is { Start.IsValid: true })
        {
            return PrintArea.Value;
        }

        if (Worksheet != null && Worksheet.TryGetUsedRange(out var used))
        {
            return used;
        }

        var origin = new KryptonSpreadsheetAddress(1, 1);
        return new KryptonSpreadsheetRange(origin, origin);
    }

    private Size PageSize()
    {
        var margins = DefaultPageSettings.Margins;
        var bounds = DefaultPageSettings.Bounds;
        return new Size(Math.Max(40, bounds.Width - margins.Left - margins.Right), Math.Max(40, bounds.Height - margins.Top - margins.Bottom));
    }

    private int ColumnWidth(int column) => Worksheet != null ? Math.Max(1, (int)Math.Round(ToHundredths(Worksheet.GetColumnWidth(column)) * _scale)) : 1;

    private int RowHeight(int row) => Worksheet != null ? Math.Max(1, (int)Math.Round(ToHundredths(Worksheet.GetRowHeight(row)) * _scale)) : 1;

    private static float ToHundredths(int pixels) => pixels * 100f / 96f;
}
