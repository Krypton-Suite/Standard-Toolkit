#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

using System;

namespace Krypton.PDF.Engine
{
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

    /// <summary>
    /// Represents an axis-aligned rectangle in PDF user space, measured in points.
    /// The coordinate origin is the bottom-left of the unrotated page.
    /// </summary>
    public struct PdfRectangle : IEquatable<PdfRectangle>
    {
        /// <summary>Initializes a rectangle.</summary>
        public PdfRectangle(double x, double y, double width, double height)
        {
            ValidateCoordinate(x, nameof(x));
            ValidateCoordinate(y, nameof(y));
            ValidateDimension(width, nameof(width));
            ValidateDimension(height, nameof(height));

            if (double.IsInfinity(x + width) || double.IsInfinity(y + height))
            {
                throw new ArgumentOutOfRangeException(nameof(width), "The rectangle edges must be finite.");
            }

            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        /// <summary>Gets the left coordinate.</summary>
        public double X { get; }

        /// <summary>Gets the bottom coordinate.</summary>
        public double Y { get; }

        /// <summary>Gets the width.</summary>
        public double Width { get; }

        /// <summary>Gets the height.</summary>
        public double Height { get; }

        /// <summary>Gets the right coordinate.</summary>
        public double Right => X + Width;

        /// <summary>Gets the top coordinate.</summary>
        public double Top => Y + Height;

        /// <summary>Gets whether this value is a valid finite rectangle with positive dimensions.</summary>
        public bool IsValid =>
            IsFinite(X) && IsFinite(Y) &&
            IsFinitePositive(Width) && IsFinitePositive(Height) &&
            IsFinite(Right) && IsFinite(Top);

        /// <summary>Determines whether this rectangle fully contains another rectangle.</summary>
        public bool Contains(PdfRectangle rectangle) =>
            IsValid && rectangle.IsValid &&
            rectangle.X >= X &&
            rectangle.Y >= Y &&
            rectangle.Right <= Right &&
            rectangle.Top <= Top;

        /// <inheritdoc />
        public bool Equals(PdfRectangle other) =>
            X.Equals(other.X) &&
            Y.Equals(other.Y) &&
            Width.Equals(other.Width) &&
            Height.Equals(other.Height);

        /// <inheritdoc />
        public override bool Equals(object obj) => obj is PdfRectangle && Equals((PdfRectangle)obj);

        /// <inheritdoc />
        public override int GetHashCode()
        {
            unchecked
            {
                var hash = X.GetHashCode();
                hash = (hash * 397) ^ Y.GetHashCode();
                hash = (hash * 397) ^ Width.GetHashCode();
                return (hash * 397) ^ Height.GetHashCode();
            }
        }

        /// <summary>Determines whether two rectangles are equal.</summary>
        public static bool operator ==(PdfRectangle left, PdfRectangle right) => left.Equals(right);

        /// <summary>Determines whether two rectangles are different.</summary>
        public static bool operator !=(PdfRectangle left, PdfRectangle right) => !left.Equals(right);

        private static bool IsFinite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);

        private static bool IsFinitePositive(double value) => IsFinite(value) && value > 0d;

        private static void ValidateCoordinate(double value, string parameterName)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                throw new ArgumentOutOfRangeException(parameterName, value, "A PDF coordinate must be finite.");
            }
        }

        private static void ValidateDimension(double value, string parameterName)
        {
            if (!IsFinitePositive(value))
            {
                throw new ArgumentOutOfRangeException(parameterName, value,
                    "A rectangle dimension must be finite and greater than zero.");
            }
        }
    }
}
