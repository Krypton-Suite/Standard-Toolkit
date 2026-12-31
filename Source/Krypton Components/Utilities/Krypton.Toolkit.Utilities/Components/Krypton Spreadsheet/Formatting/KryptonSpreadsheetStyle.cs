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
/// Font, fill, alignment, border, and number format shared by cells.
/// Equal styles are interned by <see cref="KryptonSpreadsheetStyleTable"/> so a formatted range does not allocate one style per cell.
/// </summary>
public sealed class KryptonSpreadsheetStyle : IEquatable<KryptonSpreadsheetStyle>
{
    /// <summary>Creates a style with the factory defaults: Calibri 11, general number format, bottom alignment.</summary>
    public KryptonSpreadsheetStyle()
    {
        FontName = "Calibri";
        FontSize = 11f;
        FontColor = Color.Empty;
        FillColor = Color.Empty;
        HorizontalAlignment = KryptonSpreadsheetHorizontalAlignment.General;
        VerticalAlignment = KryptonSpreadsheetVerticalAlignment.Bottom;
        NumberFormat = KryptonSpreadsheetNumberFormat.General;
        Borders = new KryptonSpreadsheetBorders();
    }

    /// <summary>Gets or sets the font family name.</summary>
    public string FontName { get; set; }

    /// <summary>Gets or sets the font size in points.</summary>
    public float FontSize { get; set; }

    /// <summary>Gets or sets a value indicating that the font is bold.</summary>
    public bool Bold { get; set; }

    /// <summary>Gets or sets a value indicating that the font is italic.</summary>
    public bool Italic { get; set; }

    /// <summary>Gets or sets a value indicating that the font is underlined.</summary>
    public bool Underline { get; set; }

    /// <summary>Gets or sets a value indicating that the font is struck through.</summary>
    public bool Strikethrough { get; set; }

    /// <summary>Gets or sets the font colour. <see cref="Color.Empty"/> uses the palette text colour.</summary>
    public Color FontColor { get; set; }

    /// <summary>Gets or sets the fill colour. <see cref="Color.Empty"/> leaves the cell unfilled.</summary>
    public Color FillColor { get; set; }

    /// <summary>Gets or sets the horizontal alignment.</summary>
    public KryptonSpreadsheetHorizontalAlignment HorizontalAlignment { get; set; }

    /// <summary>Gets or sets the vertical alignment.</summary>
    public KryptonSpreadsheetVerticalAlignment VerticalAlignment { get; set; }

    /// <summary>Gets or sets a value indicating that text wraps inside the cell.</summary>
    public bool WrapText { get; set; }

    /// <summary>Gets or sets the text rotation in degrees, from -90 to 90. Zero is horizontal.</summary>
    public int Orientation { get; set; }

    /// <summary>Gets or sets the indent level.</summary>
    public int Indent { get; set; }

    /// <summary>Gets or sets the number format. Assigning null restores <see cref="KryptonSpreadsheetNumberFormat.General"/>.</summary>
    public KryptonSpreadsheetNumberFormat NumberFormat { get; set; }

    /// <summary>Gets or sets the borders. Assigning null restores an empty border set.</summary>
    public KryptonSpreadsheetBorders Borders { get; set; }

    /// <summary>Copies every field.</summary>
    public KryptonSpreadsheetStyle Clone() => new KryptonSpreadsheetStyle
    {
        FontName = FontName,
        FontSize = FontSize,
        Bold = Bold,
        Italic = Italic,
        Underline = Underline,
        Strikethrough = Strikethrough,
        FontColor = FontColor,
        FillColor = FillColor,
        HorizontalAlignment = HorizontalAlignment,
        VerticalAlignment = VerticalAlignment,
        WrapText = WrapText,
        Orientation = Orientation,
        Indent = Indent,
        NumberFormat = NumberFormat ?? KryptonSpreadsheetNumberFormat.General,
        Borders = Borders?.Clone() ?? new KryptonSpreadsheetBorders()
    };

    /// <inheritdoc />
    public bool Equals(KryptonSpreadsheetStyle? other)
    {
        if (other == null)
        {
            return false;
        }

        return string.Equals(FontName, other.FontName, StringComparison.OrdinalIgnoreCase)
               && FontSize.Equals(other.FontSize)
               && Bold == other.Bold
               && Italic == other.Italic
               && Underline == other.Underline
               && Strikethrough == other.Strikethrough
               && FontColor.ToArgb() == other.FontColor.ToArgb()
               && FillColor.ToArgb() == other.FillColor.ToArgb()
               && HorizontalAlignment == other.HorizontalAlignment
               && VerticalAlignment == other.VerticalAlignment
               && WrapText == other.WrapText
               && Orientation == other.Orientation
               && Indent == other.Indent
               && Equals(NumberFormat, other.NumberFormat)
               && Equals(Borders, other.Borders);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => Equals(obj as KryptonSpreadsheetStyle);

    /// <inheritdoc />
    public override int GetHashCode() =>
        HashCode.Combine(
            FontName?.ToUpperInvariant(),
            FontSize,
            Bold,
            Italic,
            Underline,
            HashCode.Combine(Strikethrough, FontColor.ToArgb(), FillColor.ToArgb(), HorizontalAlignment, VerticalAlignment, WrapText, Orientation, Indent));
}