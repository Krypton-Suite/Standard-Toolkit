#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Month and year boundaries for a <see cref="Calendar"/>.
/// </summary>
/// <remarks>
/// A null calendar, or a <see cref="GregorianCalendar"/>, uses <see cref="DateTime"/> month fields.
/// Any other calendar lays months out with that calendar's year, month, and day numbers.
/// Stored values stay <see cref="DateTime"/> instants.
/// </remarks>
public static class KryptonCalendarMath
{
    /// <summary>Gets a value indicating whether <paramref name="calendar"/> changes the Gregorian month grid.</summary>
    /// <param name="calendar">Calendar to test. Null keeps the Gregorian grid.</param>
    /// <returns><see langword="true"/> for Hijri, Um Al Qura, Hebrew, Thai Buddhist, and the other non-Gregorian calendars.</returns>
    public static bool UsesCultureCalendar(Calendar? calendar) =>
        calendar != null && calendar is not GregorianCalendar;

    /// <summary>Gets the first day of the month that contains <paramref name="date"/>.</summary>
    /// <param name="calendar">Calendar, or null for the Gregorian month.</param>
    /// <param name="date">Any instant in the month.</param>
    /// <returns>Midnight on the first day of that month.</returns>
    public static DateTime MonthStart(Calendar? calendar, DateTime date)
    {
        if (!UsesCultureCalendar(calendar))
        {
            return new DateTime(date.Year, date.Month, 1);
        }

        return ToDate(calendar!, calendar!.GetYear(date), calendar.GetMonth(date), 1);
    }

    /// <summary>Gets the last day of the month that contains <paramref name="date"/>.</summary>
    /// <param name="calendar">Calendar, or null for the Gregorian month.</param>
    /// <param name="date">Any instant in the month.</param>
    /// <returns>Midnight on the last day of that month.</returns>
    public static DateTime MonthEnd(Calendar? calendar, DateTime date)
    {
        if (!UsesCultureCalendar(calendar))
        {
            return new DateTime(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month));
        }

        int year = calendar!.GetYear(date);
        int month = calendar.GetMonth(date);
        return ToDate(calendar, year, month, calendar.GetDaysInMonth(year, month));
    }

    /// <summary>Adds calendar months.</summary>
    /// <param name="calendar">Calendar, or null for <see cref="DateTime.AddMonths"/>.</param>
    /// <param name="date">Start instant.</param>
    /// <param name="months">Number of months. Negative moves backward.</param>
    /// <returns>The shifted instant, or <paramref name="date"/> when the calendar cannot represent the result.</returns>
    public static DateTime AddMonths(Calendar? calendar, DateTime date, int months)
    {
        if (!UsesCultureCalendar(calendar))
        {
            return date.AddMonths(months);
        }

        try
        {
            return DateTime.SpecifyKind(calendar!.AddMonths(date, months), date.Kind);
        }
        catch (ArgumentOutOfRangeException)
        {
            return date;
        }
    }

    /// <summary>Gets a value indicating whether both instants fall in the same displayed month.</summary>
    /// <param name="calendar">Calendar, or null to compare Gregorian month numbers only.</param>
    /// <param name="left">First instant.</param>
    /// <param name="right">Second instant.</param>
    /// <returns><see langword="true"/> when the month grid should treat them as the same month.</returns>
    public static bool SameMonth(Calendar? calendar, DateTime left, DateTime right)
    {
        if (!IsCulture(calendar, out Calendar active))
        {
            return left.Month == right.Month;
        }

        if (!InRange(active, left) || !InRange(active, right))
        {
            return false;
        }

        return active.GetYear(left) == active.GetYear(right)
               && active.GetMonth(left) == active.GetMonth(right);
    }

    /// <summary>Gets a value indicating whether both instants fall in the same calendar year.</summary>
    /// <param name="calendar">Calendar, or null for the Gregorian year.</param>
    /// <param name="left">First instant.</param>
    /// <param name="right">Second instant.</param>
    /// <returns><see langword="true"/> when the years match.</returns>
    public static bool SameYear(Calendar? calendar, DateTime left, DateTime right)
    {
        if (!IsCulture(calendar, out Calendar active))
        {
            return left.Year == right.Year;
        }

        if (!InRange(active, left) || !InRange(active, right))
        {
            return false;
        }

        return active.GetYear(left) == active.GetYear(right);
    }

    /// <summary>Gets the day-of-month text drawn in a cell.</summary>
    /// <param name="calendar">Calendar, or null for <see cref="DateTime.Day"/>.</param>
    /// <param name="date">Cell date.</param>
    /// <returns>The day number, or an empty string when <paramref name="date"/> is outside the calendar.</returns>
    public static string DayText(Calendar? calendar, DateTime date)
    {
        if (!IsCulture(calendar, out Calendar active))
        {
            return date.Day.ToString();
        }

        if (!InRange(active, date))
        {
            return string.Empty;
        }

        return active.GetDayOfMonth(date).ToString(CultureInfo.CurrentCulture);
    }

    /// <summary>Gets the month-and-year header.</summary>
    /// <param name="calendar">Calendar, or null for the culture year-month pattern.</param>
    /// <param name="date">Any instant in the month.</param>
    /// <returns>Header text.</returns>
    public static string MonthTitle(Calendar? calendar, DateTime date)
    {
        if (!UsesCultureCalendar(calendar))
        {
            return date.ToString(CultureInfo.CurrentCulture.DateTimeFormat.YearMonthPattern);
        }

        DateTimeFormatInfo info = Format(calendar!);
        return date.ToString(info.YearMonthPattern, info);
    }

    /// <summary>Gets the year header.</summary>
    /// <param name="calendar">Calendar, or null for the Gregorian year.</param>
    /// <param name="date">Any instant in the year.</param>
    /// <returns>Year text.</returns>
    public static string YearTitle(Calendar? calendar, DateTime date)
    {
        if (!IsCulture(calendar, out Calendar active) || !InRange(active, date))
        {
            return date.ToString("yyyy", CultureInfo.CurrentCulture);
        }

        return active.GetYear(date).ToString(CultureInfo.CurrentCulture);
    }

    /// <summary>Gets the decade header.</summary>
    /// <param name="calendar">Calendar, or null for the Gregorian year.</param>
    /// <param name="date">Any instant in the decade.</param>
    /// <returns>A span such as <c>2020-2031</c>.</returns>
    public static string DecadeTitle(Calendar? calendar, DateTime date)
    {
        int year = IsCulture(calendar, out Calendar active) && InRange(active, date) ? active.GetYear(date) : date.Year;
        int start = (year / 10) * 10;
        return start + "-" + (start + 11);
    }

    /// <summary>Gets the number of months in the year that contains <paramref name="date"/>.</summary>
    /// <param name="calendar">Calendar, or null for 12.</param>
    /// <param name="date">Any instant in the year.</param>
    /// <returns>12, or the calendar's month count.</returns>
    public static int MonthCount(Calendar? calendar, DateTime date)
    {
        if (!IsCulture(calendar, out Calendar active) || !InRange(active, date))
        {
            return 12;
        }

        return active.GetMonthsInYear(active.GetYear(date));
    }

    /// <summary>Gets the first day of a month cell in the year drill view.</summary>
    /// <param name="calendar">Calendar, or null for the Gregorian month.</param>
    /// <param name="displayMonth">Month that anchors the year.</param>
    /// <param name="index">Zero-based month index.</param>
    /// <returns>The first day of that month.</returns>
    public static DateTime MonthCell(Calendar? calendar, DateTime displayMonth, int index)
    {
        if (!UsesCultureCalendar(calendar))
        {
            return new DateTime(displayMonth.Year, index + 1, 1);
        }

        int year = calendar!.GetYear(displayMonth);
        int month = index + 1;
        int months = calendar.GetMonthsInYear(year);
        if (month > months)
        {
            return DateTime.MinValue;
        }

        return ToDate(calendar, year, month, 1);
    }

    /// <summary>Gets the first day of a year cell in the decade drill view.</summary>
    /// <param name="calendar">Calendar, or null for the Gregorian year.</param>
    /// <param name="displayMonth">Month that anchors the decade.</param>
    /// <param name="index">Zero-based year offset inside the decade.</param>
    /// <returns>1 January of that year, in the calendar.</returns>
    public static DateTime YearCell(Calendar? calendar, DateTime displayMonth, int index)
    {
        if (!UsesCultureCalendar(calendar))
        {
            int decadeStart = Math.Max(1, (displayMonth.Year / 10) * 10);
            int year = Math.Min(DateTime.MaxValue.Year, decadeStart + index);
            return new DateTime(year, 1, 1);
        }

        int calendarYear = calendar!.GetYear(displayMonth);
        int start = Math.Max(1, (calendarYear / 10) * 10);
        int cellYear = start + index;
        int maxYear = calendar.GetYear(calendar.MaxSupportedDateTime);
        if (cellYear > maxYear)
        {
            return DateTime.MinValue;
        }

        return ToDate(calendar, cellYear, 1, 1);
    }

    /// <summary>Gets the abbreviated month name for a drill cell.</summary>
    /// <param name="calendar">Calendar, or null for the culture's Gregorian abbreviations.</param>
    /// <param name="cellDate">First day of the cell.</param>
    /// <returns>Month caption.</returns>
    public static string MonthCellText(Calendar? calendar, DateTime cellDate)
    {
        if (!IsCulture(calendar, out Calendar active) || !InRange(active, cellDate))
        {
            return CultureInfo.CurrentCulture.DateTimeFormat.AbbreviatedMonthNames[cellDate.Month - 1];
        }

        DateTimeFormatInfo info = Format(active);
        int month = active.GetMonth(cellDate);
        string[] names = info.AbbreviatedMonthNames;
        if (month >= 1 && month <= names.Length && names[month - 1].Length > 0)
        {
            return names[month - 1];
        }

        return month.ToString(CultureInfo.CurrentCulture);
    }

    /// <summary>Gets the last day of the calendar year that contains <paramref name="date"/>.</summary>
    /// <param name="calendar">Calendar, or null for 31 December.</param>
    /// <param name="date">Any instant in the year.</param>
    /// <returns>The last day of that year.</returns>
    public static DateTime YearEnd(Calendar? calendar, DateTime date)
    {
        if (!UsesCultureCalendar(calendar))
        {
            return new DateTime(date.Year, 12, 31);
        }

        int year = calendar!.GetYear(date);
        int month = calendar.GetMonthsInYear(year);
        return ToDate(calendar, year, month, calendar.GetDaysInMonth(year, month));
    }

    /// <summary>Builds a long date name for a day cell.</summary>
    /// <param name="calendar">Calendar, or null for the culture long date.</param>
    /// <param name="date">Cell date.</param>
    /// <returns>Accessible name.</returns>
    public static string DayName(Calendar? calendar, DateTime date)
    {
        if (!IsCulture(calendar, out Calendar active))
        {
            return date.ToString("D", CultureInfo.CurrentCulture);
        }

        DateTimeFormatInfo info = Format(active);
        return date.ToString(info.LongDatePattern, info);
    }

    private static bool IsCulture(Calendar? calendar, out Calendar active)
    {
        if (calendar != null && calendar is not GregorianCalendar)
        {
            active = calendar;
            return true;
        }

        active = null!;
        return false;
    }

    private static bool InRange(Calendar calendar, DateTime date) =>
        date >= calendar.MinSupportedDateTime && date <= calendar.MaxSupportedDateTime;

    private static DateTimeFormatInfo Format(Calendar calendar)
    {
        var info = (DateTimeFormatInfo)CultureInfo.CurrentCulture.DateTimeFormat.Clone();
        info.Calendar = calendar;
        return info;
    }

    private static DateTime ToDate(Calendar calendar, int year, int month, int day)
    {
        try
        {
            return calendar.ToDateTime(year, month, day, 0, 0, 0, 0);
        }
        catch (ArgumentOutOfRangeException)
        {
            return DateTime.MinValue;
        }
    }
}
