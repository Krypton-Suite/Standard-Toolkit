#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

internal static partial class SpreadsheetFunctions
{
    private static void RegisterDate(KryptonSpreadsheetFunctionRegistry registry)
    {
        registry.Register("DAYS360", Days360);
        registry.Register("ISOWEEKNUM", IsoWeekNum);
        registry.Register("WEEKNUM", WeekNum);
        registry.Register("NETWORKDAYS", args => NetworkDays(args, false));
        registry.Register("NETWORKDAYS.INTL", args => NetworkDays(args, true));
        registry.Register("WORKDAY", args => WorkDay(args, false));
        registry.Register("WORKDAY.INTL", args => WorkDay(args, true));
        registry.Register("YEARFRAC", YearFrac);
        registry.Register("TIMEVALUE", TimeValue);
        registry.Register("DATEDIF", DateDif);
    }

    private static KryptonSpreadsheetValue Days360(KryptonSpreadsheetFunctionArgs args)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count < 2 || args.Count > 3 || !TryDate(args.GetValue(0), out var start, out error) || !TryDate(args.GetValue(1), out var end, out error))
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : error);
        }

        var european = args.Count == 3 && FunctionNode.IsTrue(args.GetValue(2));
        var d1 = Math.Min(start.Day, 30);
        var d2 = end.Day;
        if (!european && d1 == 30 && d2 == 31)
        {
            d2 = 30;
        }

        if (european)
        {
            d2 = Math.Min(d2, 30);
        }

        return KryptonSpreadsheetValue.FromNumber(((end.Year - start.Year) * 360) + ((end.Month - start.Month) * 30) + (d2 - d1));
    }

    private static KryptonSpreadsheetValue IsoWeekNum(KryptonSpreadsheetFunctionArgs args)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count != 1 || !TryDate(args.GetValue(0), out var date, out error))
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : error);
        }

        var day = (int)date.DayOfWeek;
        if (day == 0)
        {
            day = 7;
        }

        var thursday = date.AddDays(4 - day);
        var start = new DateTime(thursday.Year, 1, 1);
        return KryptonSpreadsheetValue.FromNumber(1 + ((thursday - start).Days / 7));
    }

    private static KryptonSpreadsheetValue WeekNum(KryptonSpreadsheetFunctionArgs args)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count < 1 || args.Count > 2 || !TryDate(args.GetValue(0), out var date, out error))
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : error);
        }

        var start = args.Count == 2 ? (int)Number(args.GetValue(1), out error) : 1;
        if (start == 21)
        {
            return IsoWeekNum(args);
        }

        var first = new DateTime(date.Year, 1, 1);
        var offset = start == 2 ? ((int)first.DayOfWeek + 6) % 7 : (int)first.DayOfWeek;
        return KryptonSpreadsheetValue.FromNumber(1 + ((date.DayOfYear - 1 + offset) / 7));
    }

    private static KryptonSpreadsheetValue NetworkDays(KryptonSpreadsheetFunctionArgs args, bool intl)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count < 2 || !TryDate(args.GetValue(0), out var start, out error) || !TryDate(args.GetValue(1), out var end, out error))
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : error);
        }

        var weekend = intl && args.Count >= 3 ? (int)Number(args.GetValue(2), out error) : 1;
        var holidays = ReadHolidays(args, intl ? 3 : 2);
        var sign = start <= end ? 1 : -1;
        if (start > end)
        {
            var swap = start;
            start = end;
            end = swap;
        }

        var count = 0;
        for (var day = start.Date; day <= end.Date; day = day.AddDays(1))
        {
            if (!IsWeekend(day, weekend) && !holidays.Contains(day.Date))
            {
                count++;
            }
        }

        return KryptonSpreadsheetValue.FromNumber(sign * count);
    }

    private static KryptonSpreadsheetValue WorkDay(KryptonSpreadsheetFunctionArgs args, bool intl)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count < 2 || !TryDate(args.GetValue(0), out var start, out error))
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : error);
        }

        var days = (int)Number(args.GetValue(1), out error);
        var weekend = intl && args.Count >= 3 ? (int)Number(args.GetValue(2), out error) : 1;
        var holidays = ReadHolidays(args, intl ? 3 : 2);
        var step = days < 0 ? -1 : 1;
        var left = Math.Abs(days);
        var day = start.Date;
        while (left > 0)
        {
            day = day.AddDays(step);
            if (!IsWeekend(day, weekend) && !holidays.Contains(day))
            {
                left--;
            }
        }

        return KryptonSpreadsheetValue.FromDateTime(day);
    }

    private static HashSet<DateTime> ReadHolidays(KryptonSpreadsheetFunctionArgs args, int index)
    {
        var holidays = new HashSet<DateTime>();
        if (args.Count <= index)
        {
            return holidays;
        }

        foreach (var value in args.GetValues(index))
        {
            if (TryDate(value, out var date, out _))
            {
                holidays.Add(date.Date);
            }
        }

        return holidays;
    }

    private static bool IsWeekend(DateTime day, int weekend)
    {
        var dow = (int)day.DayOfWeek;
        switch (weekend)
        {
            case 2:
                return dow == 0 || dow == 1;
            case 3:
                return dow == 1 || dow == 2;
            case 4:
                return dow == 2 || dow == 3;
            case 5:
                return dow == 3 || dow == 4;
            case 6:
                return dow == 4 || dow == 5;
            case 7:
                return dow == 5 || dow == 6;
            case 11:
                return dow == 0;
            case 12:
                return dow == 1;
            case 13:
                return dow == 2;
            case 14:
                return dow == 3;
            case 15:
                return dow == 4;
            case 16:
                return dow == 5;
            case 17:
                return dow == 6;
            default:
                return dow == 0 || dow == 6;
        }
    }

    private static KryptonSpreadsheetValue YearFrac(KryptonSpreadsheetFunctionArgs args)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count < 2 || args.Count > 3 || !TryDate(args.GetValue(0), out var start, out error) || !TryDate(args.GetValue(1), out var end, out error))
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : error);
        }

        var basis = args.Count == 3 ? (int)Number(args.GetValue(2), out error) : 0;
        if (basis == 0)
        {
            return KryptonSpreadsheetValue.FromNumber(Days360(new KryptonSpreadsheetFunctionArgs(new[] { args.Node(0), args.Node(1) }, args.Context)).Number / 360d);
        }

        return KryptonSpreadsheetValue.FromNumber(Math.Abs((end - start).TotalDays) / 365d);
    }

    private static KryptonSpreadsheetValue DateDif(KryptonSpreadsheetFunctionArgs args)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count != 3 || !TryDate(args.GetValue(0), out var start, out error) || !TryDate(args.GetValue(1), out var end, out error))
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : error);
        }

        if (end < start)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var unit = Text(args.GetValue(2), out error).ToUpperInvariant();
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var years = end.Year - start.Year;
        if (end.Month < start.Month || (end.Month == start.Month && end.Day < start.Day))
        {
            years--;
        }

        var months = ((end.Year - start.Year) * 12) + end.Month - start.Month;
        if (end.Day < start.Day)
        {
            months--;
        }

        switch (unit)
        {
            case "Y":
                return KryptonSpreadsheetValue.FromNumber(years);
            case "M":
                return KryptonSpreadsheetValue.FromNumber(months);
            case "D":
                return KryptonSpreadsheetValue.FromNumber((end.Date - start.Date).TotalDays);
            case "MD":
                var mdStart = start.AddMonths(months);
                return KryptonSpreadsheetValue.FromNumber((end.Date - mdStart.Date).TotalDays);
            case "YM":
                return KryptonSpreadsheetValue.FromNumber(months % 12);
            case "YD":
                var yearStart = start.AddYears(years);
                return KryptonSpreadsheetValue.FromNumber((end.Date - yearStart.Date).TotalDays);
            default:
                return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }
    }

    private static KryptonSpreadsheetValue TimeValue(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var text = Text(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        return DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.NoCurrentDateDefault, out var date)
            ? KryptonSpreadsheetValue.FromNumber(date.TimeOfDay.TotalDays)
            : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
    }
}
