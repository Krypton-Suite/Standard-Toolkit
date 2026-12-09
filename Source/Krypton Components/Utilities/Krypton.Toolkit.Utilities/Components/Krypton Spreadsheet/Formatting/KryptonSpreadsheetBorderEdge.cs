#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>One edge of a cell border.</summary>
public struct KryptonSpreadsheetBorderEdge : IEquatable<KryptonSpreadsheetBorderEdge>
{
    /// <summary>Gets or sets the line style.</summary>
    public KryptonSpreadsheetBorderLineStyle Style { get; set; }

    /// <summary>Gets or sets the line colour. <see cref="Color.Empty"/> uses the grid line colour when the style is not <see cref="KryptonSpreadsheetBorderLineStyle.None"/>.</summary>
    public Color Color { get; set; }

    /// <summary>Gets a value indicating that the edge draws nothing.</summary>
    public bool IsEmpty => Style == KryptonSpreadsheetBorderLineStyle.None;

    /// <inheritdoc />
    public bool Equals(KryptonSpreadsheetBorderEdge other) => Style == other.Style && Color.ToArgb() == other.Color.ToArgb();

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is KryptonSpreadsheetBorderEdge other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(Style, Color.ToArgb());
}