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
    private static void RegisterText(KryptonSpreadsheetFunctionRegistry registry)
    {
        registry.Register("CHAR", CharFn);
        registry.Register("CODE", CodeFn);
        registry.Register("CLEAN", Clean);
        registry.Register("T", TFn);
        registry.Register("UNICHAR", CharFn);
        registry.Register("UNICODE", CodeFn);
        registry.Register("FIXED", Fixed);
        registry.Register("DOLLAR", Dollar);
        registry.Register("NUMBERVALUE", NumberValue);
        registry.Register("ASC", args => args.Count == 1 ? args.GetValue(0) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value));
        registry.Register("DBCS", args => args.Count == 1 ? args.GetValue(0) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value));
        registry.Register("BAHTTEXT", BahtText);
        registry.Register("TEXTBEFORE", TextBefore);
        registry.Register("TEXTAFTER", TextAfter);
        registry.Register("ARRAYTOTEXT", ArrayToText);
        registry.Register("VALUETOTEXT", ValueToText);
        registry.Register("TEXTSPLIT", args => FirstOrScalar(TextSplit(args)));
        registry.RegisterArray("TEXTSPLIT", TextSplit);
    }

    private static KryptonSpreadsheetValue CharFn(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var code = (int)Number(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None || code < 1 || code > 65535)
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : error);
        }

        return KryptonSpreadsheetValue.FromText(((char)code).ToString());
    }

    private static KryptonSpreadsheetValue CodeFn(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var text = Text(args.GetValue(0), out var error);
        return error != KryptonSpreadsheetErrorKind.None || text.Length == 0
            ? KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : error)
            : KryptonSpreadsheetValue.FromNumber(text[0]);
    }

    private static KryptonSpreadsheetValue Clean(KryptonSpreadsheetFunctionArgs args)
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

        var builder = new StringBuilder();
        foreach (var ch in text)
        {
            if (ch >= 32)
            {
                builder.Append(ch);
            }
        }

        return KryptonSpreadsheetValue.FromText(builder.ToString());
    }

    private static KryptonSpreadsheetValue TFn(KryptonSpreadsheetFunctionArgs args) =>
        args.Count == 1
            ? args.GetValue(0).Kind == KryptonSpreadsheetValueKind.Text ? args.GetValue(0) : KryptonSpreadsheetValue.FromText(string.Empty)
            : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);

    private static KryptonSpreadsheetValue Fixed(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 1 || args.Count > 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var number = Number(args.GetValue(0), out var error);
        var digits = args.Count >= 2 ? (int)Number(args.GetValue(1), out error) : 2;
        var noCommas = args.Count == 3 && FunctionNode.IsTrue(args.GetValue(2));
        var format = noCommas ? "0." + new string('0', Math.Max(0, digits)) : "#,##0." + new string('0', Math.Max(0, digits));
        if (digits <= 0)
        {
            format = noCommas ? "0" : "#,##0";
        }

        return KryptonSpreadsheetValue.FromText(number.ToString(format, CultureInfo.CurrentCulture));
    }

    private static KryptonSpreadsheetValue Dollar(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 1 || args.Count > 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var number = Number(args.GetValue(0), out var error);
        var digits = args.Count == 2 ? (int)Number(args.GetValue(1), out error) : 2;
        return KryptonSpreadsheetValue.FromText(number.ToString("C" + Math.Max(0, digits).ToString(CultureInfo.InvariantCulture), CultureInfo.CurrentCulture));
    }

    private static KryptonSpreadsheetValue NumberValue(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 1 || args.Count > 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var text = Text(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        return double.TryParse(text, NumberStyles.Any, CultureInfo.CurrentCulture, out var number)
            ? KryptonSpreadsheetValue.FromNumber(number)
            : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
    }

    private static KryptonSpreadsheetValue BahtText(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var number = Number(args.GetValue(0), out var error);
        return error != KryptonSpreadsheetErrorKind.None
            ? KryptonSpreadsheetValue.FromError(error)
            : KryptonSpreadsheetValue.FromText(number.ToString("0.00", CultureInfo.InvariantCulture) + " Baht");
    }

    private static KryptonSpreadsheetValue TextBefore(KryptonSpreadsheetFunctionArgs args) => TextSplitSide(args, true);

    private static KryptonSpreadsheetValue TextAfter(KryptonSpreadsheetFunctionArgs args) => TextSplitSide(args, false);

    private static KryptonSpreadsheetValue TextSplitSide(KryptonSpreadsheetFunctionArgs args, bool before)
    {
        if (args.Count < 2 || args.Count > 6)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var text = Text(args.GetValue(0), out var error);
        var delimiter = Text(args.GetValue(1), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var instance = args.Count >= 3 ? (int)Number(args.GetValue(2), out error) : 1;
        var ignoreCase = args.Count >= 4 && FunctionNode.IsTrue(args.GetValue(3));
        var comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        if (string.IsNullOrEmpty(delimiter))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var index = -1;
        if (instance >= 0)
        {
            var start = 0;
            for (var i = 0; i < instance; i++)
            {
                index = text.IndexOf(delimiter, start, comparison);
                if (index < 0)
                {
                    break;
                }

                start = index + delimiter.Length;
            }
        }
        else
        {
            var start = text.Length;
            for (var i = 0; i < -instance; i++)
            {
                index = text.LastIndexOf(delimiter, start - 1, comparison);
                if (index < 0)
                {
                    break;
                }

                start = index;
            }
        }

        if (index < 0)
        {
            return args.Count >= 6 ? args.GetValue(5) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable);
        }

        return KryptonSpreadsheetValue.FromText(before ? text.Substring(0, index) : text.Substring(index + delimiter.Length));
    }

    private static SpreadsheetValueList TextSplit(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 2)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var text = Text(args.GetValue(0), out var error);
        var columnDelimiter = Text(args.GetValue(1), out error);
        var rowDelimiter = args.Count >= 3 ? Text(args.GetValue(2), out error) : string.Empty;
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return Fail(error);
        }

        var rows = string.IsNullOrEmpty(rowDelimiter) ? new[] { text } : text.Split(new[] { rowDelimiter }, StringSplitOptions.None);
        var grid = new List<string[]>();
        var columns = 1;
        foreach (var row in rows)
        {
            var parts = string.IsNullOrEmpty(columnDelimiter) ? new[] { row } : row.Split(new[] { columnDelimiter }, StringSplitOptions.None);
            columns = Math.Max(columns, parts.Length);
            grid.Add(parts);
        }

        var list = new SpreadsheetValueList { Rows = grid.Count, Columns = columns };
        foreach (var parts in grid)
        {
            for (var i = 0; i < columns; i++)
            {
                list.Add(i < parts.Length ? KryptonSpreadsheetValue.FromText(parts[i]) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable));
            }
        }

        return list;
    }

    private static KryptonSpreadsheetValue ArrayToText(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var values = args.GetValues(0);
        var strict = args.Count >= 2 && Number(args.GetValue(1), out _) == 1d;
        var builder = new StringBuilder();
        if (strict)
        {
            builder.Append('{');
        }

        for (var row = 0; row < Math.Max(1, values.Rows); row++)
        {
            if (row > 0)
            {
                builder.Append(strict ? ";" : ", ");
            }

            for (var column = 0; column < Math.Max(1, values.Columns); column++)
            {
                if (column > 0)
                {
                    builder.Append(strict ? "," : ", ");
                }

                var index = (row * Math.Max(1, values.Columns)) + column;
                var value = index < values.Count ? values[index] : KryptonSpreadsheetValue.Empty;
                if (strict && value.Kind == KryptonSpreadsheetValueKind.Text)
                {
                    builder.Append('"');
                    builder.Append(value.Text);
                    builder.Append('"');
                }
                else
                {
                    builder.Append(value.ToGeneralString(CultureInfo.CurrentCulture));
                }
            }
        }

        if (strict)
        {
            builder.Append('}');
        }

        return KryptonSpreadsheetValue.FromText(builder.ToString());
    }

    private static KryptonSpreadsheetValue ValueToText(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var value = args.GetValue(0);
        var strict = args.Count >= 2 && Number(args.GetValue(1), out _) == 1d;
        if (strict && value.Kind == KryptonSpreadsheetValueKind.Text)
        {
            return KryptonSpreadsheetValue.FromText("\"" + value.Text + "\"");
        }

        return KryptonSpreadsheetValue.FromText(value.ToGeneralString(CultureInfo.CurrentCulture));
    }
}
