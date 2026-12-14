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
/// Gregorian date-range calculations used by <see cref="KryptonDateRange"/> and the built-in presets.
/// </summary>
/// <remarks>
/// This type does not create controls. Week boundaries use the supplied <see cref="DayOfWeek"/>.
/// Month and year boundaries use <see cref="KryptonDateRangePresetContext.Calendar"/>.
/// The five-argument context constructor supplies a Gregorian calendar.
/// </remarks>
internal static class KryptonDateRangeEngine
{
    /// <summary>Built-in preset order.</summary>
    internal static readonly KryptonDateRangePresetKind[] DefaultPresetKinds =
    {
        KryptonDateRangePresetKind.Today,
        KryptonDateRangePresetKind.Yesterday,
        KryptonDateRangePresetKind.ThisWeek,
        KryptonDateRangePresetKind.LastWeek,
        KryptonDateRangePresetKind.ThisMonth,
        KryptonDateRangePresetKind.LastMonth,
        KryptonDateRangePresetKind.Last7Days,
        KryptonDateRangePresetKind.Last30Days,
        KryptonDateRangePresetKind.Last90Days,
        KryptonDateRangePresetKind.ThisYear,
        KryptonDateRangePresetKind.LastYear,
        KryptonDateRangePresetKind.Custom
    };

    /// <summary>
    /// Calculates a built-in preset. <see cref="KryptonDateRangePresetKind.Custom"/> returns <see langword="null"/>.
    /// </summary>
    internal static KryptonDateRange? CalculatePreset(KryptonDateRangePresetKind kind, KryptonDateRangePresetContext context)
    {
        if (context == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(context));
        }

        DateTime today = context.Today.Date;
        switch (kind)
        {
            case KryptonDateRangePresetKind.Today:
                return Finish(today, today, context);
            case KryptonDateRangePresetKind.Yesterday:
                return TryAddDays(today, -1, out DateTime yesterday) ? Finish(yesterday, yesterday, context) : null;
            case KryptonDateRangePresetKind.ThisWeek:
                return Week(today, context, 0);
            case KryptonDateRangePresetKind.LastWeek:
                return Week(today, context, -1);
            case KryptonDateRangePresetKind.ThisMonth:
                return Month(today, context, 0);
            case KryptonDateRangePresetKind.LastMonth:
                return Month(today, context, -1);
            case KryptonDateRangePresetKind.Last7Days:
                return Rolling(today, 7, context);
            case KryptonDateRangePresetKind.Last30Days:
                return Rolling(today, 30, context);
            case KryptonDateRangePresetKind.Last90Days:
                return Rolling(today, 90, context);
            case KryptonDateRangePresetKind.ThisYear:
                return Year(today, context, 0);
            case KryptonDateRangePresetKind.LastYear:
                return Year(today, context, -1);
            case KryptonDateRangePresetKind.Custom:
                return null;
            default:
                return ThrowHelper.ThrowArgumentOutOfRangeException<KryptonDateRange?>(nameof(kind), kind, @"Unknown date-range preset.");
        }
    }

    /// <summary>Last representable tick of the calendar day, with the requested kind.</summary>
    internal static DateTime EndOfDay(DateTime date, DateTimeKind kind)
    {
        if (date.Date >= DateTime.MaxValue.Date)
        {
            return DateTime.SpecifyKind(DateTime.MaxValue, kind);
        }

        return DateTime.SpecifyKind(date.Date.AddDays(1).AddTicks(-1), kind);
    }

    internal static bool IsInsideBounds(KryptonDateRange range, DateTime minimum, DateTime maximum)
    {
        if (minimum > maximum)
        {
            return false;
        }

        if (range.IncludesTime)
        {
            return range.Start >= minimum && range.End <= maximum;
        }

        return range.Start.Date >= minimum.Date && range.End.Date <= maximum.Date;
    }

    internal static bool IsEntirelyOutside(KryptonDateRange range, DateTime minimum, DateTime maximum)
    {
        if (minimum > maximum)
        {
            return true;
        }

        if (range.IncludesTime)
        {
            return range.End < minimum || range.Start > maximum;
        }

        return range.End.Date < minimum.Date || range.Start.Date > maximum.Date;
    }

    internal static bool TryClamp(KryptonDateRange range, DateTime minimum, DateTime maximum, out KryptonDateRange? clamped)
    {
        clamped = null;
        if (minimum > maximum || IsEntirelyOutside(range, minimum, maximum))
        {
            return false;
        }

        if (range.IncludesTime)
        {
            DateTime start = range.Start < minimum ? minimum : range.Start;
            DateTime end = range.End > maximum ? maximum : range.End;
            return KryptonDateRange.TryCreate(start, end, true, out clamped);
        }

        DateTime startDate = range.Start.Date < minimum.Date ? minimum.Date : range.Start.Date;
        DateTime endDate = range.End.Date > maximum.Date ? maximum.Date : range.End.Date;
        return KryptonDateRange.TryCreate(startDate, endDate, false, out clamped);
    }

    private static KryptonDateRange? Week(DateTime today, KryptonDateRangePresetContext context, int weekOffset)
    {
        if (!TryStartOfWeek(today, context.FirstDayOfWeek, out DateTime start))
        {
            return null;
        }

        if (weekOffset != 0 && !TryAddDays(start, weekOffset * 7, out start))
        {
            return null;
        }

        return TryAddDays(start, 6, out DateTime end) ? Finish(start, end, context) : null;
    }

    private static KryptonDateRange? Rolling(DateTime today, int inclusiveDays, KryptonDateRangePresetContext context)
    {
        if (inclusiveDays < 1 || !TryAddDays(today, 1 - inclusiveDays, out DateTime start))
        {
            return null;
        }

        return Finish(start, today, context);
    }

    private static KryptonDateRange? Month(DateTime today, KryptonDateRangePresetContext context, int monthOffset)
    {
        if (!TryMonthRange(today, monthOffset, context.Calendar, out DateTime first, out DateTime last))
        {
            return null;
        }

        return Finish(first, last, context);
    }

    private static KryptonDateRange? Year(DateTime today, KryptonDateRangePresetContext context, int yearOffset)
    {
        if (!TryYearRange(today, yearOffset, context.Calendar, out DateTime first, out DateTime last))
        {
            return null;
        }

        return Finish(first, last, context);
    }

    private static KryptonDateRange? Finish(DateTime startDate, DateTime endDate, KryptonDateRangePresetContext context)
    {
        if (!context.IncludesTime)
        {
            return KryptonDateRange.Create(startDate, endDate, false);
        }

        DateTime start = DateTime.SpecifyKind(startDate.Date, context.Today.Kind);
        DateTime end = EndOfDay(endDate, context.Today.Kind);
        return KryptonDateRange.Create(start, end, true);
    }

    private static bool TryStartOfWeek(DateTime day, DayOfWeek firstDayOfWeek, out DateTime start)
    {
        int diff = ((int)day.DayOfWeek - (int)firstDayOfWeek + 7) % 7;
        return TryAddDays(day.Date, -diff, out start);
    }

    private static bool TryMonthRange(DateTime day, int monthOffset, Calendar calendar, out DateTime first, out DateTime last)
    {
        try
        {
            DateTime shifted = calendar.AddMonths(day, monthOffset);
            int year = calendar.GetYear(shifted);
            int month = calendar.GetMonth(shifted);
            first = calendar.ToDateTime(year, month, 1, 0, 0, 0, 0);
            last = calendar.ToDateTime(year, month, calendar.GetDaysInMonth(year, month), 0, 0, 0, 0);
            return true;
        }
        catch (ArgumentOutOfRangeException)
        {
            first = default;
            last = default;
            return false;
        }
    }

    private static bool TryYearRange(DateTime day, int yearOffset, Calendar calendar, out DateTime first, out DateTime last)
    {
        try
        {
            DateTime shifted = calendar.AddYears(day, yearOffset);
            int year = calendar.GetYear(shifted);
            int month = calendar.GetMonthsInYear(year);
            first = calendar.ToDateTime(year, 1, 1, 0, 0, 0, 0);
            last = calendar.ToDateTime(year, month, calendar.GetDaysInMonth(year, month), 0, 0, 0, 0);
            return true;
        }
        catch (ArgumentOutOfRangeException)
        {
            first = default;
            last = default;
            return false;
        }
    }

    private static bool TryAddDays(DateTime value, int days, out DateTime result)
    {
        double shifted = value.Ticks + (days * (double)TimeSpan.TicksPerDay);
        if (shifted < DateTime.MinValue.Ticks || shifted > DateTime.MaxValue.Ticks)
        {
            result = default;
            return false;
        }

        result = new DateTime((long)shifted, DateTimeKind.Unspecified);
        return true;
    }
}
