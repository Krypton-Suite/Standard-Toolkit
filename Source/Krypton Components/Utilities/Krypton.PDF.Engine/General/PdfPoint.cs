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
/// Represents a point in PDF user space, measured in points from the page's bottom-left origin.
/// </summary>
public struct PdfPoint : IEquatable<PdfPoint>
{
    /// <summary>Initializes a point.</summary>
    public PdfPoint(double x, double y)
    {
        ValidateCoordinate(x, nameof(x));
        ValidateCoordinate(y, nameof(y));
        X = x;
        Y = y;
    }

    /// <summary>Gets the horizontal coordinate in points.</summary>
    public double X { get; }

    /// <summary>Gets the vertical coordinate in points.</summary>
    public double Y { get; }

    /// <inheritdoc />
    public bool Equals(PdfPoint other) => X.Equals(other.X) && Y.Equals(other.Y);

    /// <inheritdoc />
    public override bool Equals(object obj) => obj is PdfPoint && Equals((PdfPoint)obj);

    /// <inheritdoc />
    public override int GetHashCode() => (X.GetHashCode() * 397) ^ Y.GetHashCode();

    /// <summary>Determines whether two points are equal.</summary>
    public static bool operator ==(PdfPoint left, PdfPoint right) => left.Equals(right);

    /// <summary>Determines whether two points are different.</summary>
    public static bool operator !=(PdfPoint left, PdfPoint right) => !left.Equals(right);

    private static bool IsFinite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);

    private static void ValidateCoordinate(double value, string parameterName)
    {
        if (!IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(parameterName, value, "A PDF coordinate must be finite.");
        }
    }
}
