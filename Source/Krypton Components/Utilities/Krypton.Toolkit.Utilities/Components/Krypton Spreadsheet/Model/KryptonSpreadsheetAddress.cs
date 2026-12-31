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
/// A one-based cell address in A1 notation, including absolute markers.
/// Column 1 is <c>A</c>. Row 1 is the first row. The key ignores absolute markers.
/// </summary>
public readonly struct KryptonSpreadsheetAddress : IEquatable<KryptonSpreadsheetAddress>
{
    /// <summary>Creates an address. Column and row are one-based.</summary>
    public KryptonSpreadsheetAddress(int column, int row, bool columnAbsolute = false, bool rowAbsolute = false)
    {
        if (column < 1 || column > KryptonSpreadsheetLimits.MaxColumn)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(column));
        }

        if (row < 1 || row > KryptonSpreadsheetLimits.MaxRow)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(row));
        }

        Column = column;
        Row = row;
        ColumnAbsolute = columnAbsolute;
        RowAbsolute = rowAbsolute;
    }

    /// <summary>Gets the one-based column.</summary>
    public int Column { get; }

    /// <summary>Gets the one-based row.</summary>
    public int Row { get; }

    /// <summary>Gets a value indicating that the column is absolute (<c>$A</c>).</summary>
    public bool ColumnAbsolute { get; }

    /// <summary>Gets a value indicating that the row is absolute (<c>$1</c>).</summary>
    public bool RowAbsolute { get; }

    /// <summary>Gets a value indicating that the address was constructed.</summary>
    public bool IsValid => Column >= 1 && Row >= 1;

    /// <summary>Packs the row and column into a key. Absolute markers are not part of the key.</summary>
    public long Key => ((long)Row << 14) | (uint)Column;

    /// <summary>Rebuilds an address from <see cref="Key"/>.</summary>
    public static KryptonSpreadsheetAddress FromKey(long key)
    {
        var column = (int)(key & 0x3FFF);
        var row = (int)(key >> 14);
        return new KryptonSpreadsheetAddress(column, row);
    }

    /// <summary>Parses a single A1 reference. Sheet names and ranges are rejected.</summary>
    public static KryptonSpreadsheetAddress Parse(string text)
    {
        if (!TryParse(text, out var address))
        {
            ThrowHelper.ThrowArgumentException("The text is not a cell reference.", nameof(text));
        }

        return address;
    }

    /// <summary>Parses a single A1 reference, including <c>$</c> markers.</summary>
    public static bool TryParse(string? text, out KryptonSpreadsheetAddress address)
    {
        address = default;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        var source = text!.Trim();
        var index = 0;
        var columnAbsolute = ConsumeDollar(source, ref index);
        if (!TryReadColumn(source, ref index, out var column))
        {
            return false;
        }

        var rowAbsolute = ConsumeDollar(source, ref index);
        if (!TryReadRow(source, ref index, out var row) || index != source.Length)
        {
            return false;
        }

        if (column < 1 || column > KryptonSpreadsheetLimits.MaxColumn || row < 1 || row > KryptonSpreadsheetLimits.MaxRow)
        {
            return false;
        }

        address = new KryptonSpreadsheetAddress(column, row, columnAbsolute, rowAbsolute);
        return true;
    }

    /// <summary>Column letters for a one-based column, such as <c>XFD</c>.</summary>
    public static string ColumnName(int column)
    {
        if (column < 1 || column > KryptonSpreadsheetLimits.MaxColumn)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(column));
        }

        var chars = new char[4];
        var length = 0;
        var value = column;
        while (value > 0)
        {
            value--;
            chars[length++] = (char)('A' + (value % 26));
            value /= 26;
        }

        var name = new char[length];
        for (var i = 0; i < length; i++)
        {
            name[i] = chars[length - 1 - i];
        }

        return new string(name);
    }

    /// <summary>Moves a relative address by a delta. Absolute axes stay put. Returns false when the result leaves the grid.</summary>
    public bool TryOffset(int columnDelta, int rowDelta, out KryptonSpreadsheetAddress address)
    {
        var column = ColumnAbsolute ? Column : Column + columnDelta;
        var row = RowAbsolute ? Row : Row + rowDelta;
        if (column < 1 || column > KryptonSpreadsheetLimits.MaxColumn || row < 1 || row > KryptonSpreadsheetLimits.MaxRow)
        {
            address = default;
            return false;
        }

        address = new KryptonSpreadsheetAddress(column, row, ColumnAbsolute, RowAbsolute);
        return true;
    }

    /// <summary>Formats the address in A1 notation.</summary>
    public override string ToString()
    {
        if (!IsValid)
        {
            return string.Empty;
        }

        var column = ColumnName(Column);
        var row = Row.ToString(CultureInfo.InvariantCulture);
        if (ColumnAbsolute && RowAbsolute)
        {
            return "$" + column + "$" + row;
        }

        if (ColumnAbsolute)
        {
            return "$" + column + row;
        }

        if (RowAbsolute)
        {
            return column + "$" + row;
        }

        return column + row;
    }

    /// <inheritdoc />
    public bool Equals(KryptonSpreadsheetAddress other) =>
        Column == other.Column && Row == other.Row && ColumnAbsolute == other.ColumnAbsolute && RowAbsolute == other.RowAbsolute;

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is KryptonSpreadsheetAddress other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(Column, Row, ColumnAbsolute, RowAbsolute);

    /// <summary>Compares two addresses, including absolute markers.</summary>
    public static bool operator ==(KryptonSpreadsheetAddress left, KryptonSpreadsheetAddress right) => left.Equals(right);

    /// <summary>Compares two addresses, including absolute markers.</summary>
    public static bool operator !=(KryptonSpreadsheetAddress left, KryptonSpreadsheetAddress right) => !left.Equals(right);

    internal static bool ConsumeDollar(string source, ref int index)
    {
        if (index < source.Length && source[index] == '$')
        {
            index++;
            return true;
        }

        return false;
    }

    internal static bool TryReadColumn(string source, ref int index, out int column)
    {
        column = 0;
        var start = index;
        while (index < source.Length && source[index] >= 'A' && source[index] <= 'Z' || index < source.Length && source[index] >= 'a' && source[index] <= 'z')
        {
            var letter = char.ToUpperInvariant(source[index]);
            column = (column * 26) + (letter - 'A' + 1);
            index++;
            if (column > KryptonSpreadsheetLimits.MaxColumn)
            {
                return false;
            }
        }

        return index > start && column >= 1;
    }

    internal static bool TryReadRow(string source, ref int index, out int row)
    {
        row = 0;
        var start = index;
        while (index < source.Length && source[index] >= '0' && source[index] <= '9')
        {
            row = (row * 10) + (source[index] - '0');
            index++;
            if (row > KryptonSpreadsheetLimits.MaxRow)
            {
                return false;
            }
        }

        return index > start && row >= 1;
    }
}

/// <summary>
/// A rectangular range. <see cref="Start"/> and <see cref="End"/> keep the order they were written in, including absolute markers.
/// Iteration uses the normalised corners.
/// </summary>
public readonly struct KryptonSpreadsheetRange : IEquatable<KryptonSpreadsheetRange>
{
    /// <summary>Creates a range from two corners.</summary>
    public KryptonSpreadsheetRange(KryptonSpreadsheetAddress start, KryptonSpreadsheetAddress end)
    {
        if (!start.IsValid || !end.IsValid)
        {
            ThrowHelper.ThrowArgumentException("Both corners must be valid addresses.");
        }

        Start = start;
        End = end;
    }

    /// <summary>Gets the first written corner.</summary>
    public KryptonSpreadsheetAddress Start { get; }

    /// <summary>Gets the second written corner.</summary>
    public KryptonSpreadsheetAddress End { get; }

    /// <summary>Gets the top row.</summary>
    public int Top => Math.Min(Start.Row, End.Row);

    /// <summary>Gets the bottom row.</summary>
    public int Bottom => Math.Max(Start.Row, End.Row);

    /// <summary>Gets the left column.</summary>
    public int Left => Math.Min(Start.Column, End.Column);

    /// <summary>Gets the right column.</summary>
    public int Right => Math.Max(Start.Column, End.Column);

    /// <summary>Gets the number of rows.</summary>
    public int RowCount => Bottom - Top + 1;

    /// <summary>Gets the number of columns.</summary>
    public int ColumnCount => Right - Left + 1;

    /// <summary>Gets the number of cells in the rectangle.</summary>
    public long CellCount => (long)RowCount * ColumnCount;

    /// <summary>Gets the top-left corner without absolute markers.</summary>
    public KryptonSpreadsheetAddress TopLeft => new KryptonSpreadsheetAddress(Left, Top);

    /// <summary>Gets a value indicating that the range is a single cell.</summary>
    public bool IsSingleCell => RowCount == 1 && ColumnCount == 1;

    /// <summary>Parses <c>A1</c> or <c>A1:B10</c>.</summary>
    public static KryptonSpreadsheetRange Parse(string text)
    {
        if (!TryParse(text, out var range))
        {
            ThrowHelper.ThrowArgumentException("The text is not a cell range.", nameof(text));
        }

        return range;
    }

    /// <summary>Parses <c>A1</c> or <c>A1:B10</c>.</summary>
    public static bool TryParse(string? text, out KryptonSpreadsheetRange range)
    {
        range = default;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        var source = text!.Trim();
        var split = source.IndexOf(':');
        if (split < 0)
        {
            if (!KryptonSpreadsheetAddress.TryParse(source, out var only))
            {
                return false;
            }

            range = new KryptonSpreadsheetRange(only, only);
            return true;
        }

        if (!KryptonSpreadsheetAddress.TryParse(source.Substring(0, split), out var start)
            || !KryptonSpreadsheetAddress.TryParse(source.Substring(split + 1), out var end))
        {
            return false;
        }

        range = new KryptonSpreadsheetRange(start, end);
        return true;
    }

    /// <summary>Reports whether the address lies inside the normalised rectangle.</summary>
    public bool Contains(KryptonSpreadsheetAddress address) =>
        address.IsValid && address.Row >= Top && address.Row <= Bottom && address.Column >= Left && address.Column <= Right;

    /// <summary>Enumerates every address. Callers should reject huge rectangles before enumerating.</summary>
    public IEnumerable<KryptonSpreadsheetAddress> Enumerate()
    {
        for (var row = Top; row <= Bottom; row++)
        {
            for (var column = Left; column <= Right; column++)
            {
                yield return new KryptonSpreadsheetAddress(column, row);
            }
        }
    }

    /// <summary>Formats the range in A1 notation.</summary>
    public override string ToString()
    {
        if (!Start.IsValid)
        {
            return string.Empty;
        }

        if (Start.Row == End.Row && Start.Column == End.Column && Start.ColumnAbsolute == End.ColumnAbsolute && Start.RowAbsolute == End.RowAbsolute)
        {
            return Start.ToString();
        }

        return Start + ":" + End;
    }

    /// <inheritdoc />
    public bool Equals(KryptonSpreadsheetRange other) => Start.Equals(other.Start) && End.Equals(other.End);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is KryptonSpreadsheetRange other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(Start, End);

    /// <summary>Compares two ranges.</summary>
    public static bool operator ==(KryptonSpreadsheetRange left, KryptonSpreadsheetRange right) => left.Equals(right);

    /// <summary>Compares two ranges.</summary>
    public static bool operator !=(KryptonSpreadsheetRange left, KryptonSpreadsheetRange right) => !left.Equals(right);
}
