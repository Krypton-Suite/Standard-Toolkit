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
/// A cell value. Numbers are <see cref="double"/> so formula results match common spreadsheet arithmetic.
/// Assigning an integer or <see cref="decimal"/> converts to <see cref="double"/> and can lose precision beyond the 15 significant digits of IEEE 754.
/// </summary>
public readonly struct KryptonSpreadsheetValue : IEquatable<KryptonSpreadsheetValue>
{
    private KryptonSpreadsheetValue(
        KryptonSpreadsheetValueKind kind,
        double number,
        string text,
        bool boolean,
        DateTime dateTime,
        KryptonSpreadsheetErrorKind error)
    {
        Kind = kind;
        Number = number;
        Text = text ?? string.Empty;
        Boolean = boolean;
        DateTime = dateTime;
        Error = error;
    }

    /// <summary>Gets an empty value.</summary>
    public static KryptonSpreadsheetValue Empty => default;

    /// <summary>Gets the payload kind.</summary>
    public KryptonSpreadsheetValueKind Kind { get; }

    /// <summary>Gets the number when <see cref="Kind"/> is <see cref="KryptonSpreadsheetValueKind.Number"/>.</summary>
    public double Number { get; }

    /// <summary>Gets the text when <see cref="Kind"/> is <see cref="KryptonSpreadsheetValueKind.Text"/>.</summary>
    public string Text { get; }

    /// <summary>Gets the Boolean when <see cref="Kind"/> is <see cref="KryptonSpreadsheetValueKind.Boolean"/>.</summary>
    public bool Boolean { get; }

    /// <summary>Gets the date when <see cref="Kind"/> is <see cref="KryptonSpreadsheetValueKind.DateTime"/>.</summary>
    public DateTime DateTime { get; }

    /// <summary>Gets the error when <see cref="Kind"/> is <see cref="KryptonSpreadsheetValueKind.Error"/>.</summary>
    public KryptonSpreadsheetErrorKind Error { get; }

    /// <summary>Gets a value indicating that the cell is empty.</summary>
    public bool IsEmpty => Kind == KryptonSpreadsheetValueKind.Empty;

    /// <summary>Gets a value indicating that the cell is an error.</summary>
    public bool IsError => Kind == KryptonSpreadsheetValueKind.Error;

    /// <summary>Creates a number value. Non-finite numbers become <see cref="KryptonSpreadsheetErrorKind.Number"/>.</summary>
    public static KryptonSpreadsheetValue FromNumber(double value)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
        {
            return FromError(KryptonSpreadsheetErrorKind.Number);
        }

        return new KryptonSpreadsheetValue(KryptonSpreadsheetValueKind.Number, value, string.Empty, false, default, KryptonSpreadsheetErrorKind.None);
    }

    /// <summary>Creates a text value. Null is stored as an empty string, which is still text.</summary>
    public static KryptonSpreadsheetValue FromText(string? text) =>
        new KryptonSpreadsheetValue(KryptonSpreadsheetValueKind.Text, 0d, text ?? string.Empty, false, default, KryptonSpreadsheetErrorKind.None);

    /// <summary>Creates a Boolean value.</summary>
    public static KryptonSpreadsheetValue FromBoolean(bool value) =>
        new KryptonSpreadsheetValue(KryptonSpreadsheetValueKind.Boolean, value ? 1d : 0d, string.Empty, value, default, KryptonSpreadsheetErrorKind.None);

    /// <summary>Creates a date value.</summary>
    public static KryptonSpreadsheetValue FromDateTime(DateTime value) =>
        new KryptonSpreadsheetValue(KryptonSpreadsheetValueKind.DateTime, value.ToOADate(), string.Empty, false, value, KryptonSpreadsheetErrorKind.None);

    /// <summary>Creates an error value.</summary>
    public static KryptonSpreadsheetValue FromError(KryptonSpreadsheetErrorKind error)
    {
        if (error == KryptonSpreadsheetErrorKind.None)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(error));
        }

        return new KryptonSpreadsheetValue(KryptonSpreadsheetValueKind.Error, 0d, string.Empty, false, default, error);
    }

    /// <summary>
    /// Converts a CLR value into a spreadsheet value.
    /// Supported inputs are null, <see cref="KryptonSpreadsheetValue"/>, Boolean, date, and numeric primitives including <see cref="decimal"/>.
    /// Other objects are stored with <see cref="Convert.ToString(object)"/>.
    /// </summary>
    public static KryptonSpreadsheetValue FromObject(object? value)
    {
        if (value == null || value is DBNull)
        {
            return Empty;
        }

        if (value is KryptonSpreadsheetValue spreadsheetValue)
        {
            return spreadsheetValue;
        }

        if (value is bool boolean)
        {
            return FromBoolean(boolean);
        }

        if (value is DateTime dateTime)
        {
            return FromDateTime(dateTime);
        }

        if (value is byte || value is sbyte || value is short || value is ushort || value is int || value is uint
            || value is long || value is ulong || value is float || value is double || value is decimal)
        {
            return FromNumber(Convert.ToDouble(value, CultureInfo.InvariantCulture));
        }

        if (value is string text)
        {
            return FromText(text);
        }

        return FromText(Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty);
    }

    /// <summary>
    /// Parses typed text the way a cell edit does.
    /// A leading <c>=</c> is not a value. Callers treat that as a formula.
    /// Numbers and dates use <paramref name="culture"/>. <c>TRUE</c> and <c>FALSE</c> are recognised in English.
    /// </summary>
    public static KryptonSpreadsheetValue ParseInput(string? text, CultureInfo? culture)
    {
        if (string.IsNullOrEmpty(text))
        {
            return Empty;
        }

        var source = text!;
        culture ??= CultureInfo.CurrentCulture;
        if (string.Equals(source, "TRUE", StringComparison.OrdinalIgnoreCase))
        {
            return FromBoolean(true);
        }

        if (string.Equals(source, "FALSE", StringComparison.OrdinalIgnoreCase))
        {
            return FromBoolean(false);
        }

        var error = ErrorFromDisplay(source);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return FromError(error);
        }

        if (double.TryParse(source, NumberStyles.Float | NumberStyles.AllowThousands, culture, out var number)
            || double.TryParse(source, NumberStyles.Float, CultureInfo.InvariantCulture, out number))
        {
            return FromNumber(number);
        }

        if (LooksLikeDate(source)
            && DateTime.TryParse(source, culture, DateTimeStyles.AllowWhiteSpaces, out var dateTime))
        {
            return FromDateTime(dateTime);
        }

        return FromText(source);
    }

    /// <summary>Maps a display token such as <c>#DIV/0!</c> to an error kind.</summary>
    public static KryptonSpreadsheetErrorKind ErrorFromDisplay(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return KryptonSpreadsheetErrorKind.None;
        }

        switch (text!.Trim().ToUpperInvariant())
        {
            case "#DIV/0!":
                return KryptonSpreadsheetErrorKind.DivisionByZero;
            case "#VALUE!":
                return KryptonSpreadsheetErrorKind.Value;
            case "#REF!":
                return KryptonSpreadsheetErrorKind.Reference;
            case "#NAME?":
                return KryptonSpreadsheetErrorKind.Name;
            case "#NUM!":
                return KryptonSpreadsheetErrorKind.Number;
            case "#N/A":
                return KryptonSpreadsheetErrorKind.NotAvailable;
            case "#NULL!":
                return KryptonSpreadsheetErrorKind.Null;
            case "#CIRCULAR!":
                return KryptonSpreadsheetErrorKind.Circular;
            case "#SPILL!":
                return KryptonSpreadsheetErrorKind.Spill;
            case "#CALC!":
                return KryptonSpreadsheetErrorKind.Calc;
            default:
                return KryptonSpreadsheetErrorKind.None;
        }
    }

    /// <summary>Gets the conventional display token for an error.</summary>
    public static string ErrorDisplay(KryptonSpreadsheetErrorKind error)
    {
        switch (error)
        {
            case KryptonSpreadsheetErrorKind.DivisionByZero:
                return "#DIV/0!";
            case KryptonSpreadsheetErrorKind.Value:
                return "#VALUE!";
            case KryptonSpreadsheetErrorKind.Reference:
                return "#REF!";
            case KryptonSpreadsheetErrorKind.Name:
                return "#NAME?";
            case KryptonSpreadsheetErrorKind.Number:
                return "#NUM!";
            case KryptonSpreadsheetErrorKind.NotAvailable:
                return "#N/A";
            case KryptonSpreadsheetErrorKind.Null:
                return "#NULL!";
            case KryptonSpreadsheetErrorKind.Circular:
                return "#CIRCULAR!";
            case KryptonSpreadsheetErrorKind.Spill:
                return "#SPILL!";
            case KryptonSpreadsheetErrorKind.Calc:
                return "#CALC!";
            default:
                return string.Empty;
        }
    }

    /// <summary>Coerces this value to a number. Empty is zero. Booleans are 0 and 1. Dates use <see cref="DateTime.ToOADate"/>.</summary>
    public bool TryGetNumber(out double number, out KryptonSpreadsheetErrorKind error)
    {
        switch (Kind)
        {
            case KryptonSpreadsheetValueKind.Empty:
                number = 0d;
                error = KryptonSpreadsheetErrorKind.None;
                return true;
            case KryptonSpreadsheetValueKind.Number:
                number = Number;
                error = KryptonSpreadsheetErrorKind.None;
                return true;
            case KryptonSpreadsheetValueKind.Boolean:
                number = Boolean ? 1d : 0d;
                error = KryptonSpreadsheetErrorKind.None;
                return true;
            case KryptonSpreadsheetValueKind.DateTime:
                number = DateTime.ToOADate();
                error = KryptonSpreadsheetErrorKind.None;
                return true;
            case KryptonSpreadsheetValueKind.Text:
                if (double.TryParse(Text, NumberStyles.Float, CultureInfo.InvariantCulture, out number)
                    || double.TryParse(Text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out number))
                {
                    error = KryptonSpreadsheetErrorKind.None;
                    return true;
                }

                number = 0d;
                error = KryptonSpreadsheetErrorKind.Value;
                return false;
            default:
                number = 0d;
                error = Error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : Error;
                return false;
        }
    }

    /// <summary>General-format display text. This does not apply a number format.</summary>
    public string ToGeneralString(CultureInfo? culture)
    {
        culture ??= CultureInfo.CurrentCulture;
        switch (Kind)
        {
            case KryptonSpreadsheetValueKind.Empty:
                return string.Empty;
            case KryptonSpreadsheetValueKind.Number:
                if (Number == Math.Truncate(Number) && Math.Abs(Number) < 1e15)
                {
                    return Number.ToString("0", culture);
                }

                return Number.ToString("G15", culture);
            case KryptonSpreadsheetValueKind.Text:
                return Text;
            case KryptonSpreadsheetValueKind.Boolean:
                return Boolean ? "TRUE" : "FALSE";
            case KryptonSpreadsheetValueKind.DateTime:
                return DateTime.TimeOfDay == TimeSpan.Zero
                    ? DateTime.ToString("d", culture)
                    : DateTime.ToString("g", culture);
            case KryptonSpreadsheetValueKind.Error:
                return ErrorDisplay(Error);
            default:
                return string.Empty;
        }
    }

    /// <inheritdoc />
    public override string ToString() => ToGeneralString(CultureInfo.CurrentCulture);

    /// <inheritdoc />
    public bool Equals(KryptonSpreadsheetValue other)
    {
        if (Kind != other.Kind)
        {
            return false;
        }

        switch (Kind)
        {
            case KryptonSpreadsheetValueKind.Number:
                return Number.Equals(other.Number);
            case KryptonSpreadsheetValueKind.Text:
                return string.Equals(Text, other.Text, StringComparison.Ordinal);
            case KryptonSpreadsheetValueKind.Boolean:
                return Boolean == other.Boolean;
            case KryptonSpreadsheetValueKind.DateTime:
                return DateTime.Equals(other.DateTime);
            case KryptonSpreadsheetValueKind.Error:
                return Error == other.Error;
            default:
                return true;
        }
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is KryptonSpreadsheetValue other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode()
    {
        switch (Kind)
        {
            case KryptonSpreadsheetValueKind.Number:
                return HashCode.Combine(Kind, Number);
            case KryptonSpreadsheetValueKind.Text:
                return HashCode.Combine(Kind, Text);
            case KryptonSpreadsheetValueKind.Boolean:
                return HashCode.Combine(Kind, Boolean);
            case KryptonSpreadsheetValueKind.DateTime:
                return HashCode.Combine(Kind, DateTime);
            case KryptonSpreadsheetValueKind.Error:
                return HashCode.Combine(Kind, Error);
            default:
                return (int)Kind;
        }
    }

    /// <summary>Compares two values by payload.</summary>
    public static bool operator ==(KryptonSpreadsheetValue left, KryptonSpreadsheetValue right) => left.Equals(right);

    /// <summary>Compares two values by payload.</summary>
    public static bool operator !=(KryptonSpreadsheetValue left, KryptonSpreadsheetValue right) => !left.Equals(right);

    private static bool LooksLikeDate(string text)
    {
        for (var i = 0; i < text.Length; i++)
        {
            var ch = text[i];
            if (ch == '/' || ch == '-' || ch == '.' || ch == ':' || ch == ' ')
            {
                return true;
            }
        }

        return false;
    }
}
