#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>The four edges of a cell. Formatting does not change the stored value.</summary>
public sealed class KryptonSpreadsheetBorders : IEquatable<KryptonSpreadsheetBorders>
{
    /// <summary>Gets or sets the left edge.</summary>
    public KryptonSpreadsheetBorderEdge Left { get; set; }

    /// <summary>Gets or sets the right edge.</summary>
    public KryptonSpreadsheetBorderEdge Right { get; set; }

    /// <summary>Gets or sets the top edge.</summary>
    public KryptonSpreadsheetBorderEdge Top { get; set; }

    /// <summary>Gets or sets the bottom edge.</summary>
    public KryptonSpreadsheetBorderEdge Bottom { get; set; }

    /// <summary>Gets a value indicating that every edge is empty.</summary>
    public bool IsEmpty => Left.IsEmpty && Right.IsEmpty && Top.IsEmpty && Bottom.IsEmpty;

    /// <summary>Copies the edges.</summary>
    public KryptonSpreadsheetBorders Clone() => new KryptonSpreadsheetBorders
    {
        Left = Left,
        Right = Right,
        Top = Top,
        Bottom = Bottom
    };

    /// <inheritdoc />
    public bool Equals(KryptonSpreadsheetBorders? other) =>
        other != null && Left.Equals(other.Left) && Right.Equals(other.Right) && Top.Equals(other.Top) && Bottom.Equals(other.Bottom);

    /// <inheritdoc />
    public override bool Equals(object? obj) => Equals(obj as KryptonSpreadsheetBorders);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(Left, Right, Top, Bottom);
}