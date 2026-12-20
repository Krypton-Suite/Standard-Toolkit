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
    private static void RegisterMore(KryptonSpreadsheetFunctionRegistry registry)
    {
        registry.Register("SUMIF", SumIf);
        registry.Register("AVERAGEIF", AverageIf);
        registry.Register("SUMIFS", SumIfs);
        registry.Register("AVERAGEIFS", AverageIfs);
        registry.Register("COUNTIFS", CountIfs);
        registry.Register("IF", ShortCircuit);
        registry.Register("IFERROR", ShortCircuit);
        registry.Register("IFNA", ShortCircuit);
        registry.Register("IFS", ShortCircuit);
        registry.Register("SWITCH", ShortCircuit);
        registry.Register("XOR", Xor);
        registry.Register("ISBLANK", IsBlank);
        registry.Register("ISNUMBER", IsNumber);
        registry.Register("ISTEXT", IsText);
        registry.Register("ISERROR", IsError);
        registry.Register("ISNA", IsNa);
        registry.Register("ISLOGICAL", IsLogical);
        registry.Register("ROW", Row);
        registry.Register("COLUMN", Column);
        registry.Register("ROWS", Rows);
        registry.Register("COLUMNS", Columns);
        registry.Register("TEXT", TextFormat);
        registry.Register("VALUE", Value);
        registry.Register("TEXTJOIN", TextJoin);
        registry.Register("REPLACE", Replace);
        registry.Register("REPT", Rept);
        registry.Register("EXACT", Exact);
        registry.Register("PROPER", Proper);
        registry.Register("CEILING", Ceiling);
        registry.Register("FLOOR", Floor);
        registry.Register("MEDIAN", Median);
        registry.Register("SUMPRODUCT", SumProduct);
        registry.Register("WEEKDAY", Weekday);
        registry.Register("DAYS", Days);
        registry.Register("EDATE", EDate);
        registry.Register("EOMONTH", EoMonth);
        registry.Register("DATEVALUE", DateValue);
        registry.Register("TIME", Time);
        registry.Register("TRUE", args => args.Count == 0 ? KryptonSpreadsheetValue.FromBoolean(true) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value));
        registry.Register("FALSE", args => args.Count == 0 ? KryptonSpreadsheetValue.FromBoolean(false) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value));
    }

    // FunctionNode evaluates these before the registry. The entries keep the names in completion.
    private static KryptonSpreadsheetValue ShortCircuit(KryptonSpreadsheetFunctionArgs args) =>
        KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);

    private static KryptonSpreadsheetValue SumIf(KryptonSpreadsheetFunctionArgs args) => Conditional(args, false, false);

    private static KryptonSpreadsheetValue AverageIf(KryptonSpreadsheetFunctionArgs args) => Conditional(args, false, true);

    private static KryptonSpreadsheetValue SumIfs(KryptonSpreadsheetFunctionArgs args) => Conditional(args, true, false);

    private static KryptonSpreadsheetValue AverageIfs(KryptonSpreadsheetFunctionArgs args) => Conditional(args, true, true);

    private static KryptonSpreadsheetValue Conditional(KryptonSpreadsheetFunctionArgs args, bool multi, bool average)
    {
        SpreadsheetValueList values;
        var pairs = new List<(SpreadsheetValueList Range, string Criteria)>();
        if (multi)
        {
            if (args.Count < 3 || ((args.Count - 1) % 2) != 0)
            {
                return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
            }

            values = args.GetValues(0);
            for (var i = 1; i < args.Count; i += 2)
            {
                pairs.Add((args.GetValues(i), args.GetValue(i + 1).ToGeneralString(CultureInfo.CurrentCulture)));
            }
        }
        else
        {
            if (args.Count < 2 || args.Count > 3)
            {
                return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
            }

            var range = args.GetValues(0);
            pairs.Add((range, args.GetValue(1).ToGeneralString(CultureInfo.CurrentCulture)));
            values = args.Count == 3 ? args.GetValues(2) : range;
        }

        double total = 0d;
        var count = 0;
        for (var i = 0; i < values.Count; i++)
        {
            var matched = true;
            foreach (var pair in pairs)
            {
                if (i >= pair.Range.Count || !SpreadsheetCompare.MatchesCriteria(pair.Range[i], pair.Criteria))
                {
                    matched = false;
                    break;
                }
            }

            if (!matched)
            {
                continue;
            }

            var value = values[i];
            if (value.IsError)
            {
                return value;
            }

            if (value.IsEmpty || value.Kind == KryptonSpreadsheetValueKind.Text || value.Kind == KryptonSpreadsheetValueKind.Boolean)
            {
                continue;
            }

            if (!value.TryGetNumber(out var number, out var error))
            {
                return KryptonSpreadsheetValue.FromError(error);
            }

            total += number;
            count++;
        }

        if (average)
        {
            return count == 0
                ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.DivisionByZero)
                : KryptonSpreadsheetValue.FromNumber(total / count);
        }

        return KryptonSpreadsheetValue.FromNumber(total);
    }

    private static KryptonSpreadsheetValue CountIfs(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 2 || (args.Count % 2) != 0)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var pairs = new List<(SpreadsheetValueList Range, string Criteria)>();
        var length = -1;
        for (var i = 0; i < args.Count; i += 2)
        {
            var range = args.GetValues(i);
            if (length < 0)
            {
                length = range.Count;
            }

            pairs.Add((range, args.GetValue(i + 1).ToGeneralString(CultureInfo.CurrentCulture)));
        }

        var count = 0;
        for (var i = 0; i < length; i++)
        {
            var matched = true;
            foreach (var pair in pairs)
            {
                if (i >= pair.Range.Count || !SpreadsheetCompare.MatchesCriteria(pair.Range[i], pair.Criteria))
                {
                    matched = false;
                    break;
                }
            }

            if (matched)
            {
                count++;
            }
        }

        return KryptonSpreadsheetValue.FromNumber(count);
    }

    private static KryptonSpreadsheetValue Xor(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count == 0)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var trues = 0;
        var any = false;
        for (var i = 0; i < args.Count; i++)
        {
            foreach (var value in args.GetValues(i))
            {
                if (value.IsEmpty)
                {
                    continue;
                }

                if (value.IsError)
                {
                    return value;
                }

                if (value.Kind == KryptonSpreadsheetValueKind.Text)
                {
                    return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
                }

                any = true;
                if (FunctionNode.IsTrue(value))
                {
                    trues++;
                }
            }
        }

        return any
            ? KryptonSpreadsheetValue.FromBoolean((trues % 2) != 0)
            : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
    }

    private static KryptonSpreadsheetValue IsBlank(KryptonSpreadsheetFunctionArgs args) =>
        args.Count == 1 ? KryptonSpreadsheetValue.FromBoolean(args.GetValue(0).IsEmpty) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);

    private static KryptonSpreadsheetValue IsNumber(KryptonSpreadsheetFunctionArgs args) =>
        args.Count == 1
            ? KryptonSpreadsheetValue.FromBoolean(args.GetValue(0).Kind == KryptonSpreadsheetValueKind.Number || args.GetValue(0).Kind == KryptonSpreadsheetValueKind.DateTime)
            : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);

    private static KryptonSpreadsheetValue IsText(KryptonSpreadsheetFunctionArgs args) =>
        args.Count == 1 ? KryptonSpreadsheetValue.FromBoolean(args.GetValue(0).Kind == KryptonSpreadsheetValueKind.Text) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);

    private static KryptonSpreadsheetValue IsError(KryptonSpreadsheetFunctionArgs args) =>
        args.Count == 1 ? KryptonSpreadsheetValue.FromBoolean(args.GetValue(0).IsError) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);

    private static KryptonSpreadsheetValue IsNa(KryptonSpreadsheetFunctionArgs args) =>
        args.Count == 1
            ? KryptonSpreadsheetValue.FromBoolean(args.GetValue(0).IsError && args.GetValue(0).Error == KryptonSpreadsheetErrorKind.NotAvailable)
            : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);

    private static KryptonSpreadsheetValue IsLogical(KryptonSpreadsheetFunctionArgs args) =>
        args.Count == 1 ? KryptonSpreadsheetValue.FromBoolean(args.GetValue(0).Kind == KryptonSpreadsheetValueKind.Boolean) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);

    private static KryptonSpreadsheetValue Row(KryptonSpreadsheetFunctionArgs args) => Axis(args, true);

    private static KryptonSpreadsheetValue Column(KryptonSpreadsheetFunctionArgs args) => Axis(args, false);

    private static KryptonSpreadsheetValue Axis(KryptonSpreadsheetFunctionArgs args, bool row)
    {
        if (args.Count == 0)
        {
            return KryptonSpreadsheetValue.FromNumber(row ? args.Context.Cell.Row : args.Context.Cell.Column);
        }

        if (args.Count != 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        if (!IntersectionNode.TryRectangle(args.Node(0), args.Context, out _, out var top, out var left, out _, out _))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        return KryptonSpreadsheetValue.FromNumber(row ? top : left);
    }

    private static KryptonSpreadsheetValue Rows(KryptonSpreadsheetFunctionArgs args) =>
        args.Count == 1 ? KryptonSpreadsheetValue.FromNumber(args.GetValues(0).Rows) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);

    private static KryptonSpreadsheetValue Columns(KryptonSpreadsheetFunctionArgs args) =>
        args.Count == 1 ? KryptonSpreadsheetValue.FromNumber(args.GetValues(0).Columns) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);

    private static KryptonSpreadsheetValue TextFormat(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var value = args.GetValue(0);
        if (value.IsError)
        {
            return value;
        }

        var format = args.GetValue(1);
        if (format.IsError)
        {
            return format;
        }

        return KryptonSpreadsheetValue.FromText(KryptonSpreadsheetNumberFormat.Custom(format.ToGeneralString(CultureInfo.CurrentCulture)).FormatValue(value, CultureInfo.CurrentCulture));
    }

    private static KryptonSpreadsheetValue Value(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var value = args.GetValue(0);
        if (value.IsError)
        {
            return value;
        }

        if (value.Kind == KryptonSpreadsheetValueKind.Number || value.Kind == KryptonSpreadsheetValueKind.DateTime)
        {
            return value.Kind == KryptonSpreadsheetValueKind.DateTime
                ? KryptonSpreadsheetValue.FromNumber(value.DateTime.ToOADate())
                : value;
        }

        var parsed = KryptonSpreadsheetValue.ParseInput(value.ToGeneralString(CultureInfo.CurrentCulture), CultureInfo.CurrentCulture);
        if (parsed.Kind == KryptonSpreadsheetValueKind.DateTime)
        {
            return KryptonSpreadsheetValue.FromNumber(parsed.DateTime.ToOADate());
        }

        return parsed.Kind == KryptonSpreadsheetValueKind.Number
            ? parsed
            : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
    }

    private static KryptonSpreadsheetValue TextJoin(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var delimiter = Text(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var ignoreEmpty = FunctionNode.IsTrue(args.GetValue(1));
        var parts = new List<string>();
        for (var i = 2; i < args.Count; i++)
        {
            foreach (var value in args.GetValues(i))
            {
                if (value.IsError)
                {
                    return value;
                }

                if (ignoreEmpty && (value.IsEmpty || value.Kind == KryptonSpreadsheetValueKind.Text && value.Text.Length == 0))
                {
                    continue;
                }

                parts.Add(value.ToGeneralString(CultureInfo.CurrentCulture));
            }
        }

        return KryptonSpreadsheetValue.FromText(string.Join(delimiter, parts.ToArray()));
    }

    private static KryptonSpreadsheetValue Replace(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 4)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var text = Text(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var start = (int)Number(args.GetValue(1), out error);
        if (error != KryptonSpreadsheetErrorKind.None || start < 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var count = (int)Number(args.GetValue(2), out error);
        if (error != KryptonSpreadsheetErrorKind.None || count < 0)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var replacement = Text(args.GetValue(3), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var index = Math.Min(start - 1, text.Length);
        var remove = Math.Min(count, text.Length - index);
        return KryptonSpreadsheetValue.FromText(text.Substring(0, index) + replacement + text.Substring(index + remove));
    }

    private static KryptonSpreadsheetValue Rept(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var text = Text(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var count = (int)Number(args.GetValue(1), out error);
        if (error != KryptonSpreadsheetErrorKind.None || count < 0 || (long)text.Length * count > 32767)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var builder = new StringBuilder(text.Length * count);
        for (var i = 0; i < count; i++)
        {
            builder.Append(text);
        }

        return KryptonSpreadsheetValue.FromText(builder.ToString());
    }

    private static KryptonSpreadsheetValue Exact(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var left = Text(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var right = Text(args.GetValue(1), out error);
        return error == KryptonSpreadsheetErrorKind.None
            ? KryptonSpreadsheetValue.FromBoolean(string.Equals(left, right, StringComparison.Ordinal))
            : KryptonSpreadsheetValue.FromError(error);
    }

    private static KryptonSpreadsheetValue Proper(KryptonSpreadsheetFunctionArgs args) =>
        MapText(args, text => CultureInfo.CurrentCulture.TextInfo.ToTitleCase(text.ToLower(CultureInfo.CurrentCulture)));

    private static KryptonSpreadsheetValue Ceiling(KryptonSpreadsheetFunctionArgs args) => RoundToMultiple(args, true);

    private static KryptonSpreadsheetValue Floor(KryptonSpreadsheetFunctionArgs args) => RoundToMultiple(args, false);

    private static KryptonSpreadsheetValue RoundToMultiple(KryptonSpreadsheetFunctionArgs args, bool ceiling)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var number = Number(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var significance = Number(args.GetValue(1), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (significance == 0d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.DivisionByZero);
        }

        if (number != 0d && Math.Sign(number) != Math.Sign(significance))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var magnitude = Math.Abs(number) / Math.Abs(significance);
        var rounded = ceiling ? Math.Ceiling(magnitude) : Math.Floor(magnitude);
        var result = rounded * Math.Abs(significance);
        return KryptonSpreadsheetValue.FromNumber(number < 0d ? -result : result);
    }

    private static KryptonSpreadsheetValue Median(KryptonSpreadsheetFunctionArgs args)
    {
        var numbers = new List<double>();
        var error = WalkNumbers(args, (number, _) =>
        {
            numbers.Add(number);
            return KryptonSpreadsheetErrorKind.None;
        });
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (numbers.Count == 0)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        numbers.Sort();
        var mid = numbers.Count / 2;
        var median = (numbers.Count % 2) == 1 ? numbers[mid] : (numbers[mid - 1] + numbers[mid]) / 2d;
        return KryptonSpreadsheetValue.FromNumber(median);
    }

    private static KryptonSpreadsheetValue SumProduct(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count == 0)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var arrays = new SpreadsheetValueList[args.Count];
        var length = -1;
        for (var i = 0; i < args.Count; i++)
        {
            arrays[i] = args.GetValues(i);
            if (length < 0)
            {
                length = arrays[i].Count;
            }
            else if (arrays[i].Count != length)
            {
                return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
            }
        }

        double total = 0d;
        for (var i = 0; i < length; i++)
        {
            var product = 1d;
            for (var a = 0; a < arrays.Length; a++)
            {
                var value = arrays[a][i];
                if (value.IsError)
                {
                    return value;
                }

                if (value.IsEmpty || value.Kind == KryptonSpreadsheetValueKind.Text)
                {
                    product = 0d;
                    break;
                }

                if (!value.TryGetNumber(out var number, out var error))
                {
                    return KryptonSpreadsheetValue.FromError(error);
                }

                product *= number;
            }

            total += product;
        }

        return KryptonSpreadsheetValue.FromNumber(total);
    }

    private static KryptonSpreadsheetValue Weekday(KryptonSpreadsheetFunctionArgs args)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count < 1 || args.Count > 2 || !TryDate(args.GetValue(0), out var date, out error))
        {
            return KryptonSpreadsheetValue.FromError(args.Count < 1 || args.Count > 2 ? KryptonSpreadsheetErrorKind.Value : error);
        }

        var type = 1;
        if (args.Count == 2)
        {
            type = (int)Number(args.GetValue(1), out error);
            if (error != KryptonSpreadsheetErrorKind.None)
            {
                return KryptonSpreadsheetValue.FromError(error);
            }
        }

        var sunday = (int)date.DayOfWeek;
        return type switch
        {
            1 => KryptonSpreadsheetValue.FromNumber(sunday + 1),
            2 => KryptonSpreadsheetValue.FromNumber(sunday == 0 ? 7 : sunday),
            3 => KryptonSpreadsheetValue.FromNumber(sunday == 0 ? 6 : sunday - 1),
            _ => KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number)
        };
    }

    private static KryptonSpreadsheetValue Days(KryptonSpreadsheetFunctionArgs args)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count != 2 || !TryDate(args.GetValue(0), out var end, out error) || !TryDate(args.GetValue(1), out var start, out error))
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : error);
        }

        return KryptonSpreadsheetValue.FromNumber((end.Date - start.Date).TotalDays);
    }

    private static KryptonSpreadsheetValue EDate(KryptonSpreadsheetFunctionArgs args) => ShiftMonth(args, false);

    private static KryptonSpreadsheetValue EoMonth(KryptonSpreadsheetFunctionArgs args) => ShiftMonth(args, true);

    private static KryptonSpreadsheetValue ShiftMonth(KryptonSpreadsheetFunctionArgs args, bool endOfMonth)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count != 2 || !TryDate(args.GetValue(0), out var date, out error))
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : error);
        }

        var months = (int)Number(args.GetValue(1), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        try
        {
            var shifted = date.AddMonths(months);
            if (endOfMonth)
            {
                shifted = new DateTime(shifted.Year, shifted.Month, DateTime.DaysInMonth(shifted.Year, shifted.Month));
            }

            return KryptonSpreadsheetValue.FromDateTime(shifted);
        }
        catch (ArgumentOutOfRangeException)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }
    }

    private static KryptonSpreadsheetValue DateValue(KryptonSpreadsheetFunctionArgs args)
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

        return DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out var date)
            ? KryptonSpreadsheetValue.FromNumber(date.Date.ToOADate())
            : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
    }

    private static KryptonSpreadsheetValue Time(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var hour = Number(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var minute = Number(args.GetValue(1), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var second = Number(args.GetValue(2), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var fraction = ((hour * 3600d) + (minute * 60d) + second) / 86400d;
        fraction -= Math.Floor(fraction);
        return KryptonSpreadsheetValue.FromNumber(fraction);
    }

    private static bool TryDate(KryptonSpreadsheetValue value, out DateTime date, out KryptonSpreadsheetErrorKind error)
    {
        date = default;
        error = KryptonSpreadsheetErrorKind.None;
        if (value.IsError)
        {
            error = value.Error;
            return false;
        }

        if (value.Kind == KryptonSpreadsheetValueKind.DateTime)
        {
            date = value.DateTime;
            return true;
        }

        if (!value.TryGetNumber(out var serial, out error))
        {
            return false;
        }

        try
        {
            date = DateTime.FromOADate(serial);
            return true;
        }
        catch (ArgumentException)
        {
            error = KryptonSpreadsheetErrorKind.Number;
            return false;
        }
    }
}
