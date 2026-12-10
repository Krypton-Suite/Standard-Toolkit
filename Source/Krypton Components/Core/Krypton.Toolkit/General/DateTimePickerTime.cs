#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Combines a date and a time into the single <see cref="DateTime"/> stored by <see cref="KryptonDateTimePicker"/>.
/// </summary>
internal static class DateTimePickerTime
{
    /// <summary>
    /// Pattern painted by the closed control. <paramref name="showTime"/> appends the culture short time when the pattern has no time tokens.
    /// </summary>
    internal static string EffectivePattern(DateTimePickerFormat format, string? customFormat, bool showTime, CultureInfo culture)
    {
        string pattern = BasePattern(format, customFormat, culture);
        if (!showTime || format == DateTimePickerFormat.Time || ContainsTimeSpecifier(pattern))
        {
            return pattern;
        }

        return pattern + @" " + culture.DateTimeFormat.ShortTimePattern;
    }

    /// <summary>
    /// Pattern used by the drop-down time editor. Time-only custom formats are kept so 12-hour and 24-hour text match the closed control.
    /// </summary>
    internal static string PopupTimePattern(DateTimePickerFormat format, string? customFormat, CultureInfo culture)
    {
        if (format == DateTimePickerFormat.Time)
        {
            return culture.DateTimeFormat.LongTimePattern;
        }

        string custom = CommonHelper.MakeCustomDateFormat(customFormat ?? string.Empty);
        if (format == DateTimePickerFormat.Custom && ContainsTimeSpecifier(custom) && !ContainsDateSpecifier(custom))
        {
            return custom;
        }

        string effective = EffectivePattern(format, customFormat, true, culture);
        if (ContainsUnquotedSpecifier(effective, 's'))
        {
            return culture.DateTimeFormat.LongTimePattern;
        }

        return culture.DateTimeFormat.ShortTimePattern;
    }

    /// <summary>
    /// Replaces the date and keeps the clock. <paramref name="preserveKind"/> keeps <paramref name="existing"/> kind; otherwise the result is <see cref="DateTimeKind.Unspecified"/>, matching the historical calendar path.
    /// </summary>
    internal static DateTime CombineDate(DateTime existing, DateTime selectedDate, DateTime min, DateTime max, bool preserveKind)
    {
        DateTime combined = preserveKind
            ? new DateTime(selectedDate.Year, selectedDate.Month, selectedDate.Day, existing.Hour, existing.Minute, existing.Second, existing.Millisecond, existing.Kind)
            : new DateTime(selectedDate.Year, selectedDate.Month, selectedDate.Day, existing.Hour, existing.Minute, existing.Second, existing.Millisecond);
        return Clamp(combined, min, max);
    }

    /// <summary>
    /// Replaces the clock and keeps the date, milliseconds, and kind. Seconds change only when the time pattern shows them.
    /// </summary>
    internal static DateTime CombineTime(DateTime existing, DateTime editedTime, bool includeSeconds, DateTime min, DateTime max)
    {
        int second = includeSeconds ? editedTime.Second : existing.Second;
        var combined = new DateTime(existing.Year, existing.Month, existing.Day, editedTime.Hour, editedTime.Minute, second, existing.Millisecond, existing.Kind);
        return Clamp(combined, min, max);
    }

    internal static bool ContainsTimeSpecifier(string? format) => IndexOfUnquoted(format, "hHmstfF") >= 0;

    internal static bool ContainsUnquotedSpecifier(string? format, char specifier) => IndexOfUnquoted(format, specifier.ToString()) >= 0;

    private static string BasePattern(DateTimePickerFormat format, string? customFormat, CultureInfo culture)
    {
        switch (format)
        {
            case DateTimePickerFormat.Long:
                return culture.DateTimeFormat.LongDatePattern;
            case DateTimePickerFormat.Short:
                return culture.DateTimeFormat.ShortDatePattern;
            case DateTimePickerFormat.Time:
                return culture.DateTimeFormat.LongTimePattern;
            case DateTimePickerFormat.Custom:
                return CommonHelper.MakeCustomDateFormat(customFormat ?? string.Empty);
            default:
                return string.Empty;
        }
    }

    private static bool ContainsDateSpecifier(string? format) => IndexOfUnquoted(format, "dyM") >= 0;

    private static int IndexOfUnquoted(string? format, string specifiers)
    {
        string text = format ?? string.Empty;
        if (text.Length == 0)
        {
            return -1;
        }

        bool quoted = false;
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c == '\'')
            {
                if (quoted && i + 1 < text.Length && text[i + 1] == '\'')
                {
                    i++;
                    continue;
                }

                quoted = !quoted;
                continue;
            }

            if (quoted)
            {
                continue;
            }

            if (c == '\\')
            {
                i++;
                continue;
            }

            if (specifiers.IndexOf(c) >= 0)
            {
                return i;
            }
        }

        return -1;
    }

    private static DateTime Clamp(DateTime value, DateTime min, DateTime max)
    {
        if (value > max)
        {
            return max;
        }

        if (value < min)
        {
            return min;
        }

        return value;
    }
}
