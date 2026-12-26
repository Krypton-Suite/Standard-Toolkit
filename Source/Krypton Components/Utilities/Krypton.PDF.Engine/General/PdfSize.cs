#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.PDF.Engine;

/// <summary>
/// Represents a two-dimensional size measured in PDF user-space units (points).
/// One point is 1/72 of an inch.
/// </summary>
public struct PdfSize : IEquatable<PdfSize>
{
    /// <summary>
    /// Initializes a size.
    /// </summary>
    /// <param name="width">The width in points. Must be finite and greater than zero.</param>
    /// <param name="height">The height in points. Must be finite and greater than zero.</param>
    public PdfSize(double width, double height)
    {
        ValidateDimension(width, nameof(width));
        ValidateDimension(height, nameof(height));
        Width = width;
        Height = height;
    }

    /// <summary>Gets the width in points.</summary>
    public double Width { get; }

    /// <summary>Gets whether this value contains valid positive finite dimensions.</summary>
    public bool IsValid => IsFinitePositive(Width) && IsFinitePositive(Height);

    /// <summary>Gets the height in points.</summary>
    public double Height { get; }

    /// <summary>Gets the conventional US Letter page size.</summary>
    public static PdfSize Letter => new PdfSize(612d, 792d);

    /// <summary>Gets the ISO A4 page size.</summary>
    public static PdfSize A4 => new PdfSize(595.275590551d, 841.88976378d);

    /// <inheritdoc />
    public bool Equals(PdfSize other) => Width.Equals(other.Width) && Height.Equals(other.Height);

    /// <inheritdoc />
    public override bool Equals(object obj) => obj is PdfSize && Equals((PdfSize)obj);

    /// <inheritdoc />
    public override int GetHashCode() => (Width.GetHashCode() * 397) ^ Height.GetHashCode();

    /// <summary>Determines whether two sizes are equal.</summary>
    public static bool operator ==(PdfSize left, PdfSize right) => left.Equals(right);

    /// <summary>Determines whether two sizes are different.</summary>
    public static bool operator !=(PdfSize left, PdfSize right) => !left.Equals(right);

    private static bool IsFinitePositive(double value) =>
        !double.IsNaN(value) && !double.IsInfinity(value) && value > 0d;

    private static void ValidateDimension(double value, string parameterName)
    {
        if (!IsFinitePositive(value))
        {
            throw new ArgumentOutOfRangeException(parameterName, value,
                "A PDF page dimension must be finite and greater than zero.");
        }
    }
}
