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
/// Built-in spreadsheet functions. Locale-specific names and functions that need a network, COM, OLAP, or a pivot cache are not implemented.
/// </summary>
internal static partial class SpreadsheetFunctions
{
    public static void Register(KryptonSpreadsheetFunctionRegistry registry)
    {
        registry.Register("SUM", Sum);
        registry.Register("PRODUCT", Product);
        registry.Register("ABS", Abs);
        registry.Register("ROUND", Round);
        registry.Register("ROUNDUP", RoundUp);
        registry.Register("ROUNDDOWN", RoundDown);
        registry.Register("INT", Int);
        registry.Register("MOD", Mod);
        registry.Register("POWER", Power);
        registry.Register("SQRT", Sqrt);
        registry.Register("MIN", Min);
        registry.Register("MAX", Max);
        registry.Register("AVERAGE", Average);
        registry.Register("COUNT", Count);
        registry.Register("COUNTA", CountA);
        registry.Register("COUNTBLANK", CountBlank);
        registry.Register("COUNTIF", CountIf);
        registry.Register("AND", And);
        registry.Register("OR", Or);
        registry.Register("NOT", Not);
        registry.Register("CONCATENATE", Concat);
        registry.Register("CONCAT", Concat);
        registry.Register("LEFT", Left);
        registry.Register("RIGHT", Right);
        registry.Register("MID", Mid);
        registry.Register("LEN", Len);
        registry.Register("LOWER", Lower);
        registry.Register("UPPER", Upper);
        registry.Register("TRIM", Trim);
        registry.Register("SUBSTITUTE", Substitute);
        registry.Register("FIND", Find);
        registry.Register("SEARCH", Search);
        registry.Register("TODAY", Today);
        registry.Register("NOW", Now);
        registry.Register("DATE", Date);
        registry.Register("YEAR", Year);
        registry.Register("MONTH", Month);
        registry.Register("DAY", Day);
        registry.Register("HOUR", Hour);
        registry.Register("MINUTE", Minute);
        registry.Register("SECOND", Second);
        registry.Register("VLOOKUP", VLookup);
        registry.Register("HLOOKUP", HLookup);
        registry.Register("INDEX", Index);
        registry.Register("MATCH", Match);
        RegisterMore(registry);
        RegisterCatalogue(registry);
    }

    private static KryptonSpreadsheetValue Sum(KryptonSpreadsheetFunctionArgs args) => Aggregate(args, 0d, true, (a, b) => a + b, emptyResult: 0d);

    private static KryptonSpreadsheetValue Product(KryptonSpreadsheetFunctionArgs args) => Aggregate(args, 1d, true, (a, b) => a * b, emptyResult: 0d);

    private static KryptonSpreadsheetValue Min(KryptonSpreadsheetFunctionArgs args) => Extreme(args, true);

    private static KryptonSpreadsheetValue Max(KryptonSpreadsheetFunctionArgs args) => Extreme(args, false);

    private static KryptonSpreadsheetValue Average(KryptonSpreadsheetFunctionArgs args)
    {
        double total = 0d;
        var count = 0;
        var error = WalkNumbers(args, (number, _) =>
        {
            total += number;
            count++;
            return KryptonSpreadsheetErrorKind.None;
        });
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (count == 0)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.DivisionByZero);
        }

        return KryptonSpreadsheetValue.FromNumber(total / count);
    }

    private static KryptonSpreadsheetValue Abs(KryptonSpreadsheetFunctionArgs args) => UnaryNumber(args, Math.Abs);

    private static KryptonSpreadsheetValue Sqrt(KryptonSpreadsheetFunctionArgs args) => UnaryNumber(args, value =>
    {
        if (value < 0d)
        {
            return double.NaN;
        }

        return Math.Sqrt(value);
    });

    private static KryptonSpreadsheetValue Int(KryptonSpreadsheetFunctionArgs args) => UnaryNumber(args, Math.Floor);

    private static KryptonSpreadsheetValue Power(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var left = Number(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var right = Number(args.GetValue(1), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        return KryptonSpreadsheetValue.FromNumber(Math.Pow(left, right));
    }

    private static KryptonSpreadsheetValue Mod(KryptonSpreadsheetFunctionArgs args)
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

        var divisor = Number(args.GetValue(1), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (divisor == 0d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.DivisionByZero);
        }

        var quotient = Math.Floor(number / divisor);
        return KryptonSpreadsheetValue.FromNumber(number - (divisor * quotient));
    }

    private static KryptonSpreadsheetValue Round(KryptonSpreadsheetFunctionArgs args) => RoundTo(args, 0);

    private static KryptonSpreadsheetValue RoundUp(KryptonSpreadsheetFunctionArgs args) => RoundTo(args, 1);

    private static KryptonSpreadsheetValue RoundDown(KryptonSpreadsheetFunctionArgs args) => RoundTo(args, -1);

    private static KryptonSpreadsheetValue RoundTo(KryptonSpreadsheetFunctionArgs args, int direction)
    {
        if (args.Count < 1 || args.Count > 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var number = Number(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var digits = 0d;
        if (args.Count == 2)
        {
            digits = Number(args.GetValue(1), out error);
            if (error != KryptonSpreadsheetErrorKind.None)
            {
                return KryptonSpreadsheetValue.FromError(error);
            }
        }

        var places = (int)Math.Truncate(digits);
        var scale = Math.Pow(10d, places);
        var scaled = number * scale;
        double rounded;
        if (direction == 0)
        {
            rounded = Math.Round(scaled, 0, MidpointRounding.AwayFromZero);
        }
        else if (direction > 0)
        {
            rounded = scaled < 0d ? Math.Floor(scaled) : Math.Ceiling(scaled);
        }
        else
        {
            rounded = scaled < 0d ? Math.Ceiling(scaled) : Math.Floor(scaled);
        }

        return KryptonSpreadsheetValue.FromNumber(rounded / scale);
    }

    private static KryptonSpreadsheetValue Count(KryptonSpreadsheetFunctionArgs args) =>
        KryptonSpreadsheetValue.FromNumber(CountWhere(args, value => value.Kind == KryptonSpreadsheetValueKind.Number || value.Kind == KryptonSpreadsheetValueKind.DateTime, false));

    private static KryptonSpreadsheetValue CountA(KryptonSpreadsheetFunctionArgs args) =>
        KryptonSpreadsheetValue.FromNumber(CountWhere(args, value => !value.IsEmpty, false));

    private static KryptonSpreadsheetValue CountBlank(KryptonSpreadsheetFunctionArgs args) =>
        KryptonSpreadsheetValue.FromNumber(CountWhere(args, value => value.IsEmpty, true));

    private static KryptonSpreadsheetValue CountIf(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var criteria = args.GetValue(1).ToGeneralString(CultureInfo.CurrentCulture);
        var count = 0;
        foreach (var value in args.GetValues(0))
        {
            if (value.IsError)
            {
                continue;
            }

            if (SpreadsheetCompare.MatchesCriteria(value, criteria))
            {
                count++;
            }
        }

        return KryptonSpreadsheetValue.FromNumber(count);
    }

    private static KryptonSpreadsheetValue And(KryptonSpreadsheetFunctionArgs args) => Logic(args, true);

    private static KryptonSpreadsheetValue Or(KryptonSpreadsheetFunctionArgs args) => Logic(args, false);

    private static KryptonSpreadsheetValue Not(KryptonSpreadsheetFunctionArgs args)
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

        if (value.Kind == KryptonSpreadsheetValueKind.Text)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        return KryptonSpreadsheetValue.FromBoolean(!FunctionNode.IsTrue(value));
    }

    private static KryptonSpreadsheetValue Concat(KryptonSpreadsheetFunctionArgs args)
    {
        var builder = new StringBuilder();
        for (var i = 0; i < args.Count; i++)
        {
            foreach (var value in args.GetValues(i))
            {
                if (value.IsError)
                {
                    return value;
                }

                if (!value.IsEmpty)
                {
                    builder.Append(value.ToGeneralString(CultureInfo.CurrentCulture));
                }
            }
        }

        return KryptonSpreadsheetValue.FromText(builder.ToString());
    }

    private static KryptonSpreadsheetValue Left(KryptonSpreadsheetFunctionArgs args) => Slice(args, true);

    private static KryptonSpreadsheetValue Right(KryptonSpreadsheetFunctionArgs args) => Slice(args, false);

    private static KryptonSpreadsheetValue Mid(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var text = Text(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var start = (int)Number(args.GetValue(1), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var length = (int)Number(args.GetValue(2), out error);
        if (error != KryptonSpreadsheetErrorKind.None || start < 1 || length < 0)
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : error);
        }

        var index = start - 1;
        if (index >= text.Length)
        {
            return KryptonSpreadsheetValue.FromText(string.Empty);
        }

        var count = Math.Min(length, text.Length - index);
        return KryptonSpreadsheetValue.FromText(text.Substring(index, count));
    }

    private static KryptonSpreadsheetValue Len(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var text = Text(args.GetValue(0), out var error);
        return error == KryptonSpreadsheetErrorKind.None
            ? KryptonSpreadsheetValue.FromNumber(text.Length)
            : KryptonSpreadsheetValue.FromError(error);
    }

    private static KryptonSpreadsheetValue Lower(KryptonSpreadsheetFunctionArgs args) => MapText(args, text => text.ToLower(CultureInfo.CurrentCulture));

    private static KryptonSpreadsheetValue Upper(KryptonSpreadsheetFunctionArgs args) => MapText(args, text => text.ToUpper(CultureInfo.CurrentCulture));

    private static KryptonSpreadsheetValue Trim(KryptonSpreadsheetFunctionArgs args) => MapText(args, text =>
    {
        var parts = text.Split([' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        return string.Join(" ", parts);
    });

    private static KryptonSpreadsheetValue Substitute(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 3 || args.Count > 4)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var text = Text(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var oldText = Text(args.GetValue(1), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var newText = Text(args.GetValue(2), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (args.Count == 3)
        {
            return KryptonSpreadsheetValue.FromText(text.Replace(oldText, newText));
        }

        var instance = (int)Number(args.GetValue(3), out error);
        if (error != KryptonSpreadsheetErrorKind.None || instance < 1 || oldText.Length == 0)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var found = 0;
        var index = 0;
        while (index <= text.Length - oldText.Length)
        {
            var at = text.IndexOf(oldText, index, StringComparison.Ordinal);
            if (at < 0)
            {
                break;
            }

            found++;
            if (found == instance)
            {
                return KryptonSpreadsheetValue.FromText(text.Substring(0, at) + newText + text.Substring(at + oldText.Length));
            }

            index = at + oldText.Length;
        }

        return KryptonSpreadsheetValue.FromText(text);
    }

    private static KryptonSpreadsheetValue Find(KryptonSpreadsheetFunctionArgs args) => FindCore(args, StringComparison.Ordinal);

    private static KryptonSpreadsheetValue Search(KryptonSpreadsheetFunctionArgs args) => FindCore(args, StringComparison.OrdinalIgnoreCase);

    private static KryptonSpreadsheetValue Today(KryptonSpreadsheetFunctionArgs args)
    {
        args.Context.Volatile = true;
        return args.Count == 0
            ? KryptonSpreadsheetValue.FromDateTime(DateTime.Today)
            : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
    }

    private static KryptonSpreadsheetValue Now(KryptonSpreadsheetFunctionArgs args)
    {
        args.Context.Volatile = true;
        return args.Count == 0
            ? KryptonSpreadsheetValue.FromDateTime(DateTime.Now)
            : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
    }

    internal static KryptonSpreadsheetValue FirstOrScalar(SpreadsheetValueList list)
    {
        if (list.Count == 0)
        {
            return KryptonSpreadsheetValue.Empty;
        }

        return list.Rows <= 1 && list.Columns <= 1 ? list[0] : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
    }

    private static KryptonSpreadsheetValue Date(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var year = (int)Number(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var month = (int)Number(args.GetValue(1), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var day = (int)Number(args.GetValue(2), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        try
        {
            return KryptonSpreadsheetValue.FromDateTime(new DateTime(year, 1, 1).AddMonths(month - 1).AddDays(day - 1));
        }
        catch (ArgumentOutOfRangeException)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }
    }

    private static KryptonSpreadsheetValue Year(KryptonSpreadsheetFunctionArgs args) => DatePart(args, date => date.Year);

    private static KryptonSpreadsheetValue Month(KryptonSpreadsheetFunctionArgs args) => DatePart(args, date => date.Month);

    private static KryptonSpreadsheetValue Day(KryptonSpreadsheetFunctionArgs args) => DatePart(args, date => date.Day);

    private static KryptonSpreadsheetValue Hour(KryptonSpreadsheetFunctionArgs args) => DatePart(args, date => date.Hour);

    private static KryptonSpreadsheetValue Minute(KryptonSpreadsheetFunctionArgs args) => DatePart(args, date => date.Minute);

    private static KryptonSpreadsheetValue Second(KryptonSpreadsheetFunctionArgs args) => DatePart(args, date => date.Second);

    private static KryptonSpreadsheetValue VLookup(KryptonSpreadsheetFunctionArgs args) => Lookup(args, true);

    private static KryptonSpreadsheetValue HLookup(KryptonSpreadsheetFunctionArgs args) => Lookup(args, false);

    private static KryptonSpreadsheetValue Index(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 2 || args.Count > 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var values = args.GetValues(0);
        if (values.Count == 0)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Reference);
        }

        var row = (int)Number(args.GetValue(1), out var error);
        if (error != KryptonSpreadsheetErrorKind.None || row < 1)
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : error);
        }

        var column = 1;
        if (args.Count == 3)
        {
            column = (int)Number(args.GetValue(2), out error);
            if (error != KryptonSpreadsheetErrorKind.None || column < 1)
            {
                return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : error);
            }
        }

        if (values.Columns == 1 && args.Count == 2)
        {
            column = 1;
        }

        var index = ((row - 1) * values.Columns) + (column - 1);
        if (row > values.Rows || column > values.Columns || index < 0 || index >= values.Count)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Reference);
        }

        return values[index];
    }

    private static KryptonSpreadsheetValue Match(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 2 || args.Count > 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var lookup = args.GetValue(0);
        var values = args.GetValues(1);
        var matchType = 1d;
        if (args.Count == 3)
        {
            matchType = Number(args.GetValue(2), out var error);
            if (error != KryptonSpreadsheetErrorKind.None)
            {
                return KryptonSpreadsheetValue.FromError(error);
            }
        }

        if (matchType == 0d)
        {
            for (var i = 0; i < values.Count; i++)
            {
                if (SpreadsheetCompare.Compare(values[i], lookup, SpreadsheetTokenKind.Equal))
                {
                    return KryptonSpreadsheetValue.FromNumber(i + 1);
                }
            }

            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable);
        }

        var best = -1;
        for (var i = 0; i < values.Count; i++)
        {
            var order = CompareOrder(values[i], lookup);
            if (matchType > 0d && order <= 0)
            {
                best = i;
            }
            else if (matchType < 0d && order >= 0)
            {
                best = i;
            }
            else if (matchType > 0d && order > 0)
            {
                break;
            }
            else if (matchType < 0d && order < 0)
            {
                break;
            }
        }

        return best < 0
            ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable)
            : KryptonSpreadsheetValue.FromNumber(best + 1);
    }

    private static KryptonSpreadsheetValue Lookup(KryptonSpreadsheetFunctionArgs args, bool vertical)
    {
        if (args.Count < 3 || args.Count > 4)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var lookup = args.GetValue(0);
        var table = args.GetValues(1);
        var index = (int)Number(args.GetValue(2), out var error);
        if (error != KryptonSpreadsheetErrorKind.None || index < 1)
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : error);
        }

        var approximate = true;
        if (args.Count == 4)
        {
            approximate = FunctionNode.IsTrue(args.GetValue(3));
        }

        var columns = Math.Max(1, table.Columns);
        var rows = Math.Max(1, table.Rows);
        if ((vertical && index > columns) || (!vertical && index > rows) || table.Count != rows * columns)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Reference);
        }

        var found = -1;
        var scan = vertical ? rows : columns;
        for (var i = 0; i < scan; i++)
        {
            var candidate = vertical ? table[i * columns] : table[i];
            if (approximate)
            {
                if (CompareOrder(candidate, lookup) <= 0)
                {
                    found = i;
                }
                else
                {
                    break;
                }
            }
            else if (SpreadsheetCompare.Compare(candidate, lookup, SpreadsheetTokenKind.Equal))
            {
                found = i;
                break;
            }
        }

        if (found < 0)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable);
        }

        return vertical
            ? table[(found * columns) + (index - 1)]
            : table[((index - 1) * columns) + found];
    }

    private static int CompareOrder(KryptonSpreadsheetValue left, KryptonSpreadsheetValue right)
    {
        if (SpreadsheetCompare.Compare(left, right, SpreadsheetTokenKind.Less))
        {
            return -1;
        }

        if (SpreadsheetCompare.Compare(left, right, SpreadsheetTokenKind.Greater))
        {
            return 1;
        }

        return 0;
    }

    private static KryptonSpreadsheetValue Aggregate(KryptonSpreadsheetFunctionArgs args, double seed, bool ignoreText, Func<double, double, double> step, double emptyResult)
    {
        var any = false;
        var total = seed;
        var error = WalkNumbers(args, (number, _) =>
        {
            any = true;
            total = step(total, number);
            return KryptonSpreadsheetErrorKind.None;
        }, ignoreText);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        return KryptonSpreadsheetValue.FromNumber(any ? total : emptyResult);
    }

    private static KryptonSpreadsheetValue Extreme(KryptonSpreadsheetFunctionArgs args, bool minimum)
    {
        var any = false;
        var extreme = 0d;
        var error = WalkNumbers(args, (number, _) =>
        {
            if (!any || (minimum ? number < extreme : number > extreme))
            {
                extreme = number;
            }

            any = true;
            return KryptonSpreadsheetErrorKind.None;
        });
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        return KryptonSpreadsheetValue.FromNumber(any ? extreme : 0d);
    }

    private static KryptonSpreadsheetErrorKind WalkNumbers(KryptonSpreadsheetFunctionArgs args, Func<double, KryptonSpreadsheetValue, KryptonSpreadsheetErrorKind> visit, bool ignoreText = true)
    {
        if (args.Count == 0)
        {
            return KryptonSpreadsheetErrorKind.None;
        }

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
                    return value.Error;
                }

                if (value.Kind == KryptonSpreadsheetValueKind.Text || value.Kind == KryptonSpreadsheetValueKind.Boolean)
                {
                    if (ignoreText)
                    {
                        continue;
                    }
                }

                if (!value.TryGetNumber(out var number, out var error))
                {
                    if (ignoreText && value.Kind == KryptonSpreadsheetValueKind.Text)
                    {
                        continue;
                    }

                    return error;
                }

                var visitError = visit(number, value);
                if (visitError != KryptonSpreadsheetErrorKind.None)
                {
                    return visitError;
                }
            }
        }

        return KryptonSpreadsheetErrorKind.None;
    }

    private static double CountWhere(KryptonSpreadsheetFunctionArgs args, Func<KryptonSpreadsheetValue, bool> predicate, bool countMissingInRange)
    {
        double count = 0d;
        for (var i = 0; i < args.Count; i++)
        {
            foreach (var value in args.GetValues(i))
            {
                if (predicate(value))
                {
                    count++;
                }
            }
        }

        return count;
    }

    private static KryptonSpreadsheetValue UnaryNumber(KryptonSpreadsheetFunctionArgs args, Func<double, double> convert)
    {
        if (args.Count != 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var number = Number(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        return KryptonSpreadsheetValue.FromNumber(convert(number));
    }

    private static KryptonSpreadsheetValue Logic(KryptonSpreadsheetFunctionArgs args, bool and)
    {
        if (args.Count == 0)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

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
                var flag = FunctionNode.IsTrue(value);
                if (and && !flag)
                {
                    return KryptonSpreadsheetValue.FromBoolean(false);
                }

                if (!and && flag)
                {
                    return KryptonSpreadsheetValue.FromBoolean(true);
                }
            }
        }

        if (!any)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        return KryptonSpreadsheetValue.FromBoolean(and);
    }

    private static KryptonSpreadsheetValue Slice(KryptonSpreadsheetFunctionArgs args, bool left)
    {
        if (args.Count < 1 || args.Count > 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var text = Text(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var count = 1d;
        if (args.Count == 2)
        {
            count = Number(args.GetValue(1), out error);
            if (error != KryptonSpreadsheetErrorKind.None || count < 0d)
            {
                return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
            }
        }

        var length = (int)count;
        if (length >= text.Length)
        {
            return KryptonSpreadsheetValue.FromText(text);
        }

        return KryptonSpreadsheetValue.FromText(left ? text.Substring(0, length) : text.Substring(text.Length - length));
    }

    private static KryptonSpreadsheetValue MapText(KryptonSpreadsheetFunctionArgs args, Func<string, string> map)
    {
        if (args.Count != 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var text = Text(args.GetValue(0), out var error);
        return error == KryptonSpreadsheetErrorKind.None
            ? KryptonSpreadsheetValue.FromText(map(text))
            : KryptonSpreadsheetValue.FromError(error);
    }

    private static KryptonSpreadsheetValue FindCore(KryptonSpreadsheetFunctionArgs args, StringComparison comparison)
    {
        if (args.Count < 2 || args.Count > 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var find = Text(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var within = Text(args.GetValue(1), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var start = 1;
        if (args.Count == 3)
        {
            start = (int)Number(args.GetValue(2), out error);
            if (error != KryptonSpreadsheetErrorKind.None || start < 1)
            {
                return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
            }
        }

        if (start > within.Length + 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        int at;
        if (comparison == StringComparison.OrdinalIgnoreCase && (find.IndexOf('*') >= 0 || find.IndexOf('?') >= 0))
        {
            at = WildcardIndex(within, find, start - 1);
        }
        else
        {
            at = within.IndexOf(find, start - 1, comparison);
        }

        return at < 0
            ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value)
            : KryptonSpreadsheetValue.FromNumber(at + 1);
    }

    private static int WildcardIndex(string text, string pattern, int start)
    {
        for (var i = start; i <= text.Length; i++)
        {
            if (SpreadsheetText.Wildcard(text.Substring(i), pattern.TrimEnd('*')) || SpreadsheetText.Wildcard(text.Substring(i), pattern))
            {
                if (pattern.IndexOf('*') >= 0 || pattern.IndexOf('?') >= 0)
                {
                    if (SpreadsheetText.Wildcard(text.Substring(i), pattern))
                    {
                        var probe = text.Substring(i);
                        if (SpreadsheetText.Wildcard(probe, pattern) || (pattern.EndsWith(@"*", StringComparison.Ordinal) && SpreadsheetText.Wildcard(probe, pattern)))
                        {
                            return i;
                        }
                    }
                }
            }
        }

        for (var i = start; i < text.Length; i++)
        {
            var slice = text.Substring(i);
            if (SpreadsheetText.Wildcard(slice, pattern.EndsWith(@"*", StringComparison.Ordinal) ? pattern : pattern + @"*")
                && (pattern.EndsWith(@"*", StringComparison.Ordinal) || slice.StartsWith(pattern.TrimEnd('*'), StringComparison.OrdinalIgnoreCase) || SpreadsheetText.Wildcard(slice, pattern)))
            {
                if (SpreadsheetText.Wildcard(FirstWildcardMatch(slice, pattern), pattern))
                {
                    return i;
                }
            }
        }

        return -1;
    }

    private static string FirstWildcardMatch(string text, string pattern)
    {
        if (SpreadsheetText.Wildcard(text, pattern))
        {
            return text;
        }

        for (var length = 0; length <= text.Length; length++)
        {
            var slice = text.Substring(0, length);
            if (SpreadsheetText.Wildcard(slice, pattern))
            {
                return slice;
            }
        }

        return text;
    }

    private static KryptonSpreadsheetValue DatePart(KryptonSpreadsheetFunctionArgs args, Func<DateTime, int> part)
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

        DateTime date;
        if (value.Kind == KryptonSpreadsheetValueKind.DateTime)
        {
            date = value.DateTime;
        }
        else if (value.TryGetNumber(out var serial, out var error))
        {
            try
            {
                date = DateTime.FromOADate(serial);
            }
            catch (ArgumentException)
            {
                return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
            }

            if (error != KryptonSpreadsheetErrorKind.None)
            {
                return KryptonSpreadsheetValue.FromError(error);
            }
        }
        else
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        return KryptonSpreadsheetValue.FromNumber(part(date));
    }

    private static double Number(KryptonSpreadsheetValue value, out KryptonSpreadsheetErrorKind error)
    {
        if (value.IsError)
        {
            error = value.Error;
            return 0d;
        }

        if (!value.TryGetNumber(out var number, out error))
        {
            return 0d;
        }

        error = KryptonSpreadsheetErrorKind.None;
        return number;
    }

    private static string Text(KryptonSpreadsheetValue value, out KryptonSpreadsheetErrorKind error)
    {
        if (value.IsError)
        {
            error = value.Error;
            return string.Empty;
        }

        error = KryptonSpreadsheetErrorKind.None;
        return value.ToGeneralString(CultureInfo.CurrentCulture);
    }
}
