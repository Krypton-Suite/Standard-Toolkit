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
/// Formats a value for display. Formatting never changes the stored value.
/// Custom strings accept .NET numeric and date formats, plus Excel-style <c>0</c>, <c>#</c>, <c>%</c>, and <c>yyyy-mm-dd</c> tokens.
/// Sections may be separated with <c>;</c> as positive, negative, zero, and text.
/// </summary>
public sealed class KryptonSpreadsheetNumberFormat : IEquatable<KryptonSpreadsheetNumberFormat>
{
    /// <summary>Creates a format.</summary>
    public KryptonSpreadsheetNumberFormat(KryptonSpreadsheetNumberFormatKind kind, string? format, int decimalPlaces)
    {
        Kind = kind;
        Format = format ?? string.Empty;
        DecimalPlaces = decimalPlaces < 0 ? 0 : decimalPlaces;
    }

    /// <summary>Gets the general format.</summary>
    public static KryptonSpreadsheetNumberFormat General { get; } = new KryptonSpreadsheetNumberFormat(KryptonSpreadsheetNumberFormatKind.General, string.Empty, 0);

    /// <summary>Gets the category.</summary>
    public KryptonSpreadsheetNumberFormatKind Kind { get; }

    /// <summary>Gets the custom format string. Empty for built-in categories other than <see cref="KryptonSpreadsheetNumberFormatKind.Custom"/>.</summary>
    public string Format { get; }

    /// <summary>Gets the decimal places used by number, currency, accounting, percentage, and scientific formats.</summary>
    public int DecimalPlaces { get; }

    /// <summary>Creates a fixed number format.</summary>
    public static KryptonSpreadsheetNumberFormat Number(int decimalPlaces) =>
        new KryptonSpreadsheetNumberFormat(KryptonSpreadsheetNumberFormatKind.Number, string.Empty, decimalPlaces);

    /// <summary>Creates a currency format.</summary>
    public static KryptonSpreadsheetNumberFormat Currency(int decimalPlaces) =>
        new KryptonSpreadsheetNumberFormat(KryptonSpreadsheetNumberFormatKind.Currency, string.Empty, decimalPlaces);

    /// <summary>Creates an accounting-style format.</summary>
    public static KryptonSpreadsheetNumberFormat Accounting(int decimalPlaces) =>
        new KryptonSpreadsheetNumberFormat(KryptonSpreadsheetNumberFormatKind.Accounting, string.Empty, decimalPlaces);

    /// <summary>Creates a percentage format. The stored number is a fraction.</summary>
    public static KryptonSpreadsheetNumberFormat Percentage(int decimalPlaces) =>
        new KryptonSpreadsheetNumberFormat(KryptonSpreadsheetNumberFormatKind.Percentage, string.Empty, decimalPlaces);

    /// <summary>Creates a date format.</summary>
    public static KryptonSpreadsheetNumberFormat Date() =>
        new KryptonSpreadsheetNumberFormat(KryptonSpreadsheetNumberFormatKind.Date, string.Empty, 0);

    /// <summary>Creates a time format.</summary>
    public static KryptonSpreadsheetNumberFormat Time() =>
        new KryptonSpreadsheetNumberFormat(KryptonSpreadsheetNumberFormatKind.Time, string.Empty, 0);

    /// <summary>Creates a scientific format.</summary>
    public static KryptonSpreadsheetNumberFormat Scientific(int decimalPlaces) =>
        new KryptonSpreadsheetNumberFormat(KryptonSpreadsheetNumberFormatKind.Scientific, string.Empty, decimalPlaces);

    /// <summary>Creates a text format.</summary>
    public static KryptonSpreadsheetNumberFormat Text() =>
        new KryptonSpreadsheetNumberFormat(KryptonSpreadsheetNumberFormatKind.Text, string.Empty, 0);

    /// <summary>Creates a custom format.</summary>
    public static KryptonSpreadsheetNumberFormat Custom(string format) =>
        new KryptonSpreadsheetNumberFormat(KryptonSpreadsheetNumberFormatKind.Custom, format, 0);

    /// <summary>Formats <paramref name="value"/> for display.</summary>
    public string FormatValue(KryptonSpreadsheetValue value, CultureInfo? culture)
    {
        culture ??= CultureInfo.CurrentCulture;
        if (value.IsError)
        {
            return KryptonSpreadsheetValue.ErrorDisplay(value.Error);
        }

        if (Kind == KryptonSpreadsheetNumberFormatKind.General || Kind == KryptonSpreadsheetNumberFormatKind.Text && value.Kind != KryptonSpreadsheetValueKind.Number)
        {
            if (Kind == KryptonSpreadsheetNumberFormatKind.Text)
            {
                return value.ToGeneralString(culture);
            }

            return value.ToGeneralString(culture);
        }

        if (value.IsEmpty)
        {
            return string.Empty;
        }

        switch (Kind)
        {
            case KryptonSpreadsheetNumberFormatKind.Text:
                return value.ToGeneralString(culture);
            case KryptonSpreadsheetNumberFormatKind.Number:
                return FormatNumeric(value, "N" + DecimalPlaces.ToString(CultureInfo.InvariantCulture), culture, 1d);
            case KryptonSpreadsheetNumberFormatKind.Currency:
                return FormatNumeric(value, "C" + DecimalPlaces.ToString(CultureInfo.InvariantCulture), culture, 1d);
            case KryptonSpreadsheetNumberFormatKind.Accounting:
                return FormatAccounting(value, culture);
            case KryptonSpreadsheetNumberFormatKind.Percentage:
                return FormatNumeric(value, "0." + new string('0', DecimalPlaces) + "%", culture, 1d);
            case KryptonSpreadsheetNumberFormatKind.Scientific:
                return FormatNumeric(value, "E" + DecimalPlaces.ToString(CultureInfo.InvariantCulture), culture, 1d);
            case KryptonSpreadsheetNumberFormatKind.Date:
                return FormatDate(value, "d", culture);
            case KryptonSpreadsheetNumberFormatKind.Time:
                return FormatDate(value, "T", culture);
            case KryptonSpreadsheetNumberFormatKind.Custom:
                return FormatCustom(value, culture);
            default:
                return value.ToGeneralString(culture);
        }
    }

    /// <inheritdoc />
    public bool Equals(KryptonSpreadsheetNumberFormat? other) =>
        other != null && Kind == other.Kind && DecimalPlaces == other.DecimalPlaces && string.Equals(Format, other.Format, StringComparison.Ordinal);

    /// <inheritdoc />
    public override bool Equals(object? obj) => Equals(obj as KryptonSpreadsheetNumberFormat);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(Kind, DecimalPlaces, Format);

    private string FormatAccounting(KryptonSpreadsheetValue value, CultureInfo culture)
    {
        if (!value.TryGetNumber(out var number, out _))
        {
            return value.ToGeneralString(culture);
        }

        var pattern = "#,##0." + new string('0', DecimalPlaces);
        var symbol = culture.NumberFormat.CurrencySymbol;
        if (number < 0d)
        {
            return "(" + symbol + (-number).ToString(pattern, culture) + ")";
        }

        return symbol + number.ToString(pattern, culture) + " ";
    }

    private static string FormatNumeric(KryptonSpreadsheetValue value, string pattern, CultureInfo culture, double scale)
    {
        if (value.Kind == KryptonSpreadsheetValueKind.Text)
        {
            return value.Text;
        }

        if (!value.TryGetNumber(out var number, out _))
        {
            return value.ToGeneralString(culture);
        }

        return (number * scale).ToString(pattern, culture);
    }

    private static string FormatDate(KryptonSpreadsheetValue value, string pattern, CultureInfo culture)
    {
        if (value.Kind == KryptonSpreadsheetValueKind.DateTime)
        {
            return value.DateTime.ToString(pattern, culture);
        }

        if (value.TryGetNumber(out var number, out _) && number > 0d && number < 2958466d)
        {
            try
            {
                return DateTime.FromOADate(number).ToString(pattern, culture);
            }
            catch (ArgumentException)
            {
                return value.ToGeneralString(culture);
            }
        }

        return value.ToGeneralString(culture);
    }

    private string FormatCustom(KryptonSpreadsheetValue value, CultureInfo culture)
    {
        var sections = Format.Split(';');
        string section;
        if (value.Kind == KryptonSpreadsheetValueKind.Text && sections.Length >= 4)
        {
            section = sections[3];
        }
        else if (value.TryGetNumber(out var number, out _))
        {
            if (number < 0d && sections.Length >= 2)
            {
                section = sections[1];
                number = Math.Abs(number);
            }
            else if (number == 0d && sections.Length >= 3)
            {
                section = sections[2];
            }
            else
            {
                section = sections[0];
            }

            return ApplyCustomSection(number, value, section, culture);
        }
        else
        {
            section = sections[0];
        }

        return ApplyCustomSection(0d, value, section, culture);
    }

    private static string ApplyCustomSection(double number, KryptonSpreadsheetValue value, string section, CultureInfo culture)
    {
        if (section.IndexOf('%') >= 0 && value.Kind != KryptonSpreadsheetValueKind.Text)
        {
            var pattern = section.Replace("%", "\\%");
            return (number * 100d).ToString(TranslateExcelTokens(pattern), culture);
        }

        if (value.Kind == KryptonSpreadsheetValueKind.DateTime || section.IndexOf("yy", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            DateTime date;
            if (value.Kind == KryptonSpreadsheetValueKind.DateTime)
            {
                date = value.DateTime;
            }
            else if (number > 0d)
            {
                try
                {
                    date = DateTime.FromOADate(number);
                }
                catch (ArgumentException)
                {
                    return value.ToGeneralString(culture);
                }
            }
            else
            {
                return value.ToGeneralString(culture);
            }

            return date.ToString(TranslateExcelDateTokens(section), culture);
        }

        if (value.Kind == KryptonSpreadsheetValueKind.Text)
        {
            return value.Text;
        }

        try
        {
            return number.ToString(TranslateExcelTokens(section), culture);
        }
        catch (FormatException)
        {
            return value.ToGeneralString(culture);
        }
    }

    private static string TranslateExcelTokens(string section) => section;

    private static string TranslateExcelDateTokens(string section)
    {
        // Excel uses mm for months in a date section. .NET uses MM for months and mm for minutes.
        var builder = new StringBuilder(section.Length);
        for (var i = 0; i < section.Length; i++)
        {
            if (section[i] == 'm' || section[i] == 'M')
            {
                var run = 1;
                while (i + run < section.Length && (section[i + run] == 'm' || section[i + run] == 'M'))
                {
                    run++;
                }

                var previous = PreviousLetter(section, i);
                var next = NextLetter(section, i + run);
                var minutes = previous == 'h' || previous == 'H' || next == 's' || next == 'S';
                builder.Append(minutes ? 'm' : 'M', run);
                i += run - 1;
            }
            else
            {
                builder.Append(section[i]);
            }
        }

        return builder.ToString();
    }

    private static char PreviousLetter(string text, int index)
    {
        for (var i = index - 1; i >= 0; i--)
        {
            if (char.IsLetter(text[i]))
            {
                return text[i];
            }
        }

        return '\0';
    }

    private static char NextLetter(string text, int index)
    {
        for (var i = index; i < text.Length; i++)
        {
            if (char.IsLetter(text[i]))
            {
                return text[i];
            }
        }

        return '\0';
    }
}
