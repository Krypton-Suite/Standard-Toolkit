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
    private static void RegisterArray(KryptonSpreadsheetFunctionRegistry registry)
    {
        registry.RegisterArray("FILTER", Filter);
        registry.RegisterArray("UNIQUE", Unique);
        registry.RegisterArray("SORT", Sort);
        registry.RegisterArray("SORTBY", SortBy);
        registry.RegisterArray("SEQUENCE", Sequence);
        registry.RegisterArray("TAKE", Take);
        registry.RegisterArray("DROP", Drop);
        registry.RegisterArray("CHOOSECOLS", ChooseCols);
        registry.RegisterArray("CHOOSEROWS", ChooseRows);
        registry.RegisterArray("HSTACK", HStack);
        registry.RegisterArray("VSTACK", VStack);
        registry.RegisterArray("TOROW", ToRow);
        registry.RegisterArray("TOCOL", ToCol);
        registry.RegisterArray("WRAPROWS", WrapRows);
        registry.RegisterArray("WRAPCOLS", WrapCols);
        registry.RegisterArray("EXPAND", Expand);
        registry.RegisterArray("TRIMRANGE", TrimRange);
        registry.RegisterArray("GROUPBY", GroupBy);
        registry.RegisterArray("PIVOTBY", PivotBy);
    }

    private static SpreadsheetValueList Sequence(KryptonSpreadsheetFunctionArgs args)
    {
        var rows = args.Count >= 1 ? (int)Number(args.GetValue(0), out _) : 1;
        var columns = args.Count >= 2 ? (int)Number(args.GetValue(1), out _) : 1;
        var start = args.Count >= 3 ? Number(args.GetValue(2), out _) : 1d;
        var step = args.Count >= 4 ? Number(args.GetValue(3), out _) : 1d;
        if (rows < 1 || columns < 1 || rows * columns > 100000)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var list = new SpreadsheetValueList { Rows = rows, Columns = columns };
        var value = start;
        for (var i = 0; i < rows * columns; i++)
        {
            list.Add(KryptonSpreadsheetValue.FromNumber(value));
            value += step;
        }

        return list;
    }

    private static SpreadsheetValueList Filter(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 2)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var source = args.GetValues(0);
        var include = args.GetValues(1);
        var byColumn = source.Columns == include.Count && source.Rows != include.Count;
        var list = new SpreadsheetValueList();
        if (!byColumn)
        {
            var rows = 0;
            for (var row = 0; row < source.Rows; row++)
            {
                if (row < include.Count && FunctionNode.IsTrue(include[row]))
                {
                    for (var column = 0; column < source.Columns; column++)
                    {
                        list.Add(source[(row * source.Columns) + column]);
                    }

                    rows++;
                }
            }

            if (rows == 0)
            {
                return args.Count >= 3 ? SpreadsheetArray.Single(args.GetValue(2)) : Fail(KryptonSpreadsheetErrorKind.Calc);
            }

            list.Rows = rows;
            list.Columns = source.Columns;
            return list;
        }

        var columns = 0;
        var keep = new bool[source.Columns];
        for (var column = 0; column < source.Columns; column++)
        {
            keep[column] = column < include.Count && FunctionNode.IsTrue(include[column]);
            if (keep[column])
            {
                columns++;
            }
        }

        if (columns == 0)
        {
            return args.Count >= 3 ? SpreadsheetArray.Single(args.GetValue(2)) : Fail(KryptonSpreadsheetErrorKind.Calc);
        }

        for (var row = 0; row < source.Rows; row++)
        {
            for (var column = 0; column < source.Columns; column++)
            {
                if (keep[column])
                {
                    list.Add(source[(row * source.Columns) + column]);
                }
            }
        }

        list.Rows = source.Rows;
        list.Columns = columns;
        return list;
    }

    private static SpreadsheetValueList Unique(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 1)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var source = args.GetValues(0);
        var byColumn = args.Count >= 2 && FunctionNode.IsTrue(args.GetValue(1));
        var once = args.Count >= 3 && FunctionNode.IsTrue(args.GetValue(2));
        var keys = new List<string>();
        var rows = new List<int>();
        var count = byColumn ? source.Columns : source.Rows;
        for (var i = 0; i < count; i++)
        {
            var key = SliceKey(source, i, byColumn);
            var seen = 0;
            foreach (var existing in keys)
            {
                if (string.Equals(existing, key, StringComparison.OrdinalIgnoreCase))
                {
                    seen++;
                }
            }

            if ((!once && seen == 0) || (once && CountKey(source, key, byColumn) == 1))
            {
                keys.Add(key);
                rows.Add(i);
            }
        }

        var list = new SpreadsheetValueList
        {
            Rows = byColumn ? source.Rows : rows.Count,
            Columns = byColumn ? rows.Count : source.Columns
        };
        if (byColumn)
        {
            for (var row = 0; row < source.Rows; row++)
            {
                foreach (var column in rows)
                {
                    list.Add(source[(row * source.Columns) + column]);
                }
            }
        }
        else
        {
            foreach (var row in rows)
            {
                for (var column = 0; column < source.Columns; column++)
                {
                    list.Add(source[(row * source.Columns) + column]);
                }
            }
        }

        return list;
    }

    private static int CountKey(SpreadsheetValueList source, string key, bool byColumn)
    {
        var count = 0;
        var n = byColumn ? source.Columns : source.Rows;
        for (var i = 0; i < n; i++)
        {
            if (string.Equals(SliceKey(source, i, byColumn), key, StringComparison.OrdinalIgnoreCase))
            {
                count++;
            }
        }

        return count;
    }

    private static string SliceKey(SpreadsheetValueList source, int index, bool byColumn)
    {
        var builder = new StringBuilder();
        if (byColumn)
        {
            for (var row = 0; row < source.Rows; row++)
            {
                builder.Append(source[(row * source.Columns) + index].ToGeneralString(CultureInfo.InvariantCulture));
                builder.Append('\u001f');
            }
        }
        else
        {
            for (var column = 0; column < source.Columns; column++)
            {
                builder.Append(source[(index * source.Columns) + column].ToGeneralString(CultureInfo.InvariantCulture));
                builder.Append('\u001f');
            }
        }

        return builder.ToString();
    }

    private static SpreadsheetValueList Sort(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 1)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var source = args.GetValues(0);
        var index = args.Count >= 2 ? (int)Number(args.GetValue(1), out _) : 1;
        var order = args.Count >= 3 ? (int)Number(args.GetValue(2), out _) : 1;
        var byColumn = args.Count >= 4 && FunctionNode.IsTrue(args.GetValue(3));
        return SortCore(source, index, order >= 0, byColumn);
    }

    private static SpreadsheetValueList SortBy(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 2)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var source = args.GetValues(0);
        var by = args.GetValues(1);
        var order = args.Count >= 3 ? (int)Number(args.GetValue(2), out _) : 1;
        var rows = new List<int>();
        for (var i = 0; i < source.Rows; i++)
        {
            rows.Add(i);
        }

        rows.Sort((left, right) =>
        {
            var a = left < by.Count ? by[left] : KryptonSpreadsheetValue.Empty;
            var b = right < by.Count ? by[right] : KryptonSpreadsheetValue.Empty;
            var compare = CompareOrder(a, b);
            return order >= 0 ? compare : -compare;
        });
        return TakeRows(source, rows);
    }

    private static SpreadsheetValueList SortCore(SpreadsheetValueList source, int index, bool ascending, bool byColumn)
    {
        if (byColumn)
        {
            var columns = new List<int>();
            for (var i = 0; i < source.Columns; i++)
            {
                columns.Add(i);
            }

            var row = Math.Max(0, index - 1);
            columns.Sort((left, right) =>
            {
                var compare = CompareOrder(source[(row * source.Columns) + left], source[(row * source.Columns) + right]);
                return ascending ? compare : -compare;
            });
            var list = new SpreadsheetValueList { Rows = source.Rows, Columns = source.Columns };
            for (var r = 0; r < source.Rows; r++)
            {
                foreach (var column in columns)
                {
                    list.Add(source[(r * source.Columns) + column]);
                }
            }

            return list;
        }

        var rows = new List<int>();
        for (var i = 0; i < source.Rows; i++)
        {
            rows.Add(i);
        }

        var columnIndex = Math.Max(0, index - 1);
        rows.Sort((left, right) =>
        {
            var compare = CompareOrder(source[(left * source.Columns) + columnIndex], source[(right * source.Columns) + columnIndex]);
            return ascending ? compare : -compare;
        });
        return TakeRows(source, rows);
    }

    private static SpreadsheetValueList TakeRows(SpreadsheetValueList source, List<int> rows)
    {
        var list = new SpreadsheetValueList { Rows = rows.Count, Columns = source.Columns };
        foreach (var row in rows)
        {
            for (var column = 0; column < source.Columns; column++)
            {
                list.Add(source[(row * source.Columns) + column]);
            }
        }

        return list;
    }

    private static SpreadsheetValueList Take(KryptonSpreadsheetFunctionArgs args) => TakeDrop(args, true);

    private static SpreadsheetValueList Drop(KryptonSpreadsheetFunctionArgs args) => TakeDrop(args, false);

    private static SpreadsheetValueList TakeDrop(KryptonSpreadsheetFunctionArgs args, bool take)
    {
        if (args.Count < 2)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var source = args.GetValues(0);
        var rows = (int)Number(args.GetValue(1), out _);
        var columns = args.Count >= 3 ? (int)Number(args.GetValue(2), out _) : (take ? source.Columns : 0);
        var rowStart = 0;
        var rowCount = source.Rows;
        var columnStart = 0;
        var columnCount = source.Columns;
        if (take)
        {
            rowCount = Math.Abs(rows);
            rowStart = rows < 0 ? Math.Max(0, source.Rows - rowCount) : 0;
            if (args.Count >= 3)
            {
                columnCount = Math.Abs(columns);
                columnStart = columns < 0 ? Math.Max(0, source.Columns - columnCount) : 0;
            }
        }
        else
        {
            if (rows >= 0)
            {
                rowStart = Math.Min(source.Rows, rows);
                rowCount = source.Rows - rowStart;
            }
            else
            {
                rowCount = Math.Max(0, source.Rows + rows);
            }

            if (args.Count >= 3)
            {
                if (columns >= 0)
                {
                    columnStart = Math.Min(source.Columns, columns);
                    columnCount = source.Columns - columnStart;
                }
                else
                {
                    columnCount = Math.Max(0, source.Columns + columns);
                }
            }
        }

        rowCount = Math.Min(rowCount, source.Rows - rowStart);
        columnCount = Math.Min(columnCount, source.Columns - columnStart);
        if (rowCount <= 0 || columnCount <= 0)
        {
            return Fail(KryptonSpreadsheetErrorKind.Calc);
        }

        var list = new SpreadsheetValueList { Rows = rowCount, Columns = columnCount };
        for (var row = 0; row < rowCount; row++)
        {
            for (var column = 0; column < columnCount; column++)
            {
                list.Add(source[((rowStart + row) * source.Columns) + columnStart + column]);
            }
        }

        return list;
    }

    private static SpreadsheetValueList ChooseCols(KryptonSpreadsheetFunctionArgs args) => ChooseAxis(args, true);

    private static SpreadsheetValueList ChooseRows(KryptonSpreadsheetFunctionArgs args) => ChooseAxis(args, false);

    private static SpreadsheetValueList ChooseAxis(KryptonSpreadsheetFunctionArgs args, bool columns)
    {
        if (args.Count < 2)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var source = args.GetValues(0);
        var indexes = new List<int>();
        for (var i = 1; i < args.Count; i++)
        {
            var index = (int)Number(args.GetValue(i), out _);
            var size = columns ? source.Columns : source.Rows;
            if (index < 0)
            {
                index = size + index + 1;
            }

            if (index < 1 || index > size)
            {
                return Fail(KryptonSpreadsheetErrorKind.Value);
            }

            indexes.Add(index - 1);
        }

        var list = new SpreadsheetValueList
        {
            Rows = columns ? source.Rows : indexes.Count,
            Columns = columns ? indexes.Count : source.Columns
        };
        if (columns)
        {
            for (var row = 0; row < source.Rows; row++)
            {
                foreach (var column in indexes)
                {
                    list.Add(source[(row * source.Columns) + column]);
                }
            }
        }
        else
        {
            foreach (var row in indexes)
            {
                for (var column = 0; column < source.Columns; column++)
                {
                    list.Add(source[(row * source.Columns) + column]);
                }
            }
        }

        return list;
    }

    private static SpreadsheetValueList HStack(KryptonSpreadsheetFunctionArgs args) => Stack(args, true);

    private static SpreadsheetValueList VStack(KryptonSpreadsheetFunctionArgs args) => Stack(args, false);

    private static SpreadsheetValueList Stack(KryptonSpreadsheetFunctionArgs args, bool horizontal)
    {
        if (args.Count < 1)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var parts = new List<SpreadsheetValueList>();
        var rows = 0;
        var columns = 0;
        for (var i = 0; i < args.Count; i++)
        {
            var part = args.GetValues(i);
            parts.Add(part);
            if (horizontal)
            {
                rows = Math.Max(rows, part.Rows);
                columns += part.Columns;
            }
            else
            {
                rows += part.Rows;
                columns = Math.Max(columns, part.Columns);
            }
        }

        var list = new SpreadsheetValueList { Rows = rows, Columns = columns };
        if (horizontal)
        {
            for (var row = 0; row < rows; row++)
            {
                foreach (var part in parts)
                {
                    for (var column = 0; column < part.Columns; column++)
                    {
                        list.Add(row < part.Rows ? part[(row * part.Columns) + column] : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable));
                    }
                }
            }
        }
        else
        {
            foreach (var part in parts)
            {
                for (var row = 0; row < part.Rows; row++)
                {
                    for (var column = 0; column < columns; column++)
                    {
                        list.Add(column < part.Columns ? part[(row * part.Columns) + column] : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable));
                    }
                }
            }
        }

        return list;
    }

    private static SpreadsheetValueList ToRow(KryptonSpreadsheetFunctionArgs args) => ToVector(args, true);

    private static SpreadsheetValueList ToCol(KryptonSpreadsheetFunctionArgs args) => ToVector(args, false);

    private static SpreadsheetValueList ToVector(KryptonSpreadsheetFunctionArgs args, bool row)
    {
        if (args.Count < 1)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var source = args.GetValues(0);
        var list = new SpreadsheetValueList { Rows = row ? 1 : source.Count, Columns = row ? source.Count : 1 };
        foreach (var value in source)
        {
            list.Add(value);
        }

        return list;
    }

    private static SpreadsheetValueList WrapRows(KryptonSpreadsheetFunctionArgs args) => Wrap(args, true);

    private static SpreadsheetValueList WrapCols(KryptonSpreadsheetFunctionArgs args) => Wrap(args, false);

    private static SpreadsheetValueList Wrap(KryptonSpreadsheetFunctionArgs args, bool rows)
    {
        if (args.Count < 2)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var source = args.GetValues(0);
        var wrap = (int)Number(args.GetValue(1), out _);
        var pad = args.Count >= 3 ? args.GetValue(2) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable);
        if (wrap < 1)
        {
            return Fail(KryptonSpreadsheetErrorKind.Number);
        }

        var count = source.Count;
        var lines = (int)Math.Ceiling(count / (double)wrap);
        var list = new SpreadsheetValueList
        {
            Rows = rows ? lines : wrap,
            Columns = rows ? wrap : lines
        };
        for (var i = 0; i < lines * wrap; i++)
        {
            list.Add(i < count ? source[i] : pad);
        }

        if (!rows)
        {
            var transposed = new SpreadsheetValueList { Rows = wrap, Columns = lines };
            for (var r = 0; r < wrap; r++)
            {
                for (var c = 0; c < lines; c++)
                {
                    transposed.Add(list[(c * wrap) + r]);
                }
            }

            return transposed;
        }

        return list;
    }

    private static SpreadsheetValueList Expand(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 2)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var source = args.GetValues(0);
        var rows = (int)Number(args.GetValue(1), out _);
        var columns = args.Count >= 3 ? (int)Number(args.GetValue(2), out _) : source.Columns;
        var pad = args.Count >= 4 ? args.GetValue(3) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable);
        if (rows < source.Rows || columns < source.Columns)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var list = new SpreadsheetValueList { Rows = rows, Columns = columns };
        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                list.Add(row < source.Rows && column < source.Columns
                    ? source[(row * source.Columns) + column]
                    : pad);
            }
        }

        return list;
    }

    private static SpreadsheetValueList TrimRange(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 1 || args.Count > 3)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var source = args.GetValues(0);
        var trimRows = args.Count < 2 ? 3 : (int)Number(args.GetValue(1), out _);
        var trimCols = args.Count < 3 ? 3 : (int)Number(args.GetValue(2), out _);
        var top = 0;
        var bottom = source.Rows - 1;
        var left = 0;
        var right = source.Columns - 1;
        if (trimRows == 1 || trimRows == 3)
        {
            while (top <= bottom && RowBlank(source, top))
            {
                top++;
            }
        }

        if (trimRows == 2 || trimRows == 3)
        {
            while (bottom >= top && RowBlank(source, bottom))
            {
                bottom--;
            }
        }

        if (trimCols == 1 || trimCols == 3)
        {
            while (left <= right && ColumnBlank(source, left, top, bottom))
            {
                left++;
            }
        }

        if (trimCols == 2 || trimCols == 3)
        {
            while (right >= left && ColumnBlank(source, right, top, bottom))
            {
                right--;
            }
        }

        if (top > bottom || left > right)
        {
            return Fail(KryptonSpreadsheetErrorKind.Calc);
        }

        var list = new SpreadsheetValueList { Rows = bottom - top + 1, Columns = right - left + 1 };
        for (var row = top; row <= bottom; row++)
        {
            for (var column = left; column <= right; column++)
            {
                list.Add(source[(row * source.Columns) + column]);
            }
        }

        return list;
    }

    private static bool RowBlank(SpreadsheetValueList source, int row)
    {
        for (var column = 0; column < source.Columns; column++)
        {
            if (!source[(row * source.Columns) + column].IsEmpty)
            {
                return false;
            }
        }

        return true;
    }

    private static bool ColumnBlank(SpreadsheetValueList source, int column, int top, int bottom)
    {
        for (var row = Math.Max(0, top); row <= bottom; row++)
        {
            if (!source[(row * source.Columns) + column].IsEmpty)
            {
                return false;
            }
        }

        return true;
    }

    private static SpreadsheetValueList GroupBy(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 3)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var keys = args.GetValues(0);
        var values = args.GetValues(1);
        var groups = new Dictionary<string, List<double>>(StringComparer.OrdinalIgnoreCase);
        var order = new List<string>();
        var rows = Math.Min(keys.Rows, values.Rows);
        for (var row = 0; row < rows; row++)
        {
            var key = keys[(row * keys.Columns)].ToGeneralString(CultureInfo.CurrentCulture);
            if (!groups.TryGetValue(key, out var bucket))
            {
                bucket = new List<double>();
                groups[key] = bucket;
                order.Add(key);
            }

            var cell = values[(row * values.Columns)];
            if (cell.TryGetNumber(out var number, out _) && cell.Kind != KryptonSpreadsheetValueKind.Text)
            {
                bucket.Add(number);
            }
        }

        var list = new SpreadsheetValueList { Rows = order.Count, Columns = 2 };
        foreach (var key in order)
        {
            list.Add(KryptonSpreadsheetValue.FromText(key));
            list.Add(KryptonSpreadsheetValue.FromNumber(AggregateGroup(args, groups[key])));
        }

        return list;
    }

    private static SpreadsheetValueList PivotBy(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 4)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var rowKeys = args.GetValues(0);
        var colKeys = args.GetValues(1);
        var values = args.GetValues(2);
        var rows = new List<string>();
        var cols = new List<string>();
        var buckets = new Dictionary<string, List<double>>(StringComparer.OrdinalIgnoreCase);
        var count = Math.Min(values.Rows, Math.Min(rowKeys.Rows, colKeys.Rows));
        for (var i = 0; i < count; i++)
        {
            var row = rowKeys[i * rowKeys.Columns].ToGeneralString(CultureInfo.CurrentCulture);
            var col = colKeys[i * colKeys.Columns].ToGeneralString(CultureInfo.CurrentCulture);
            if (!rows.Contains(row))
            {
                rows.Add(row);
            }

            if (!cols.Contains(col))
            {
                cols.Add(col);
            }

            var key = row + "\u001f" + col;
            if (!buckets.TryGetValue(key, out var bucket))
            {
                bucket = new List<double>();
                buckets[key] = bucket;
            }

            var cell = values[i * values.Columns];
            if (cell.TryGetNumber(out var number, out _) && cell.Kind != KryptonSpreadsheetValueKind.Text)
            {
                bucket.Add(number);
            }
        }

        var list = new SpreadsheetValueList { Rows = rows.Count + 1, Columns = cols.Count + 1 };
        list.Add(KryptonSpreadsheetValue.Empty);
        foreach (var col in cols)
        {
            list.Add(KryptonSpreadsheetValue.FromText(col));
        }

        foreach (var row in rows)
        {
            list.Add(KryptonSpreadsheetValue.FromText(row));
            foreach (var col in cols)
            {
                var key = row + "\u001f" + col;
                var bucket = buckets.TryGetValue(key, out var found) ? found : new List<double>();
                list.Add(KryptonSpreadsheetValue.FromNumber(AggregateGroup(args, bucket, 3)));
            }
        }

        return list;
    }

    private static double AggregateGroup(KryptonSpreadsheetFunctionArgs args, List<double> numbers, int functionIndex = 2)
    {
        if (numbers.Count == 0)
        {
            return 0d;
        }

        var lambda = args.Node(functionIndex).EvaluateLambda(args.Context);
        if (lambda != null)
        {
            var array = new SpreadsheetValueList { Rows = numbers.Count, Columns = 1 };
            foreach (var number in numbers)
            {
                array.Add(KryptonSpreadsheetValue.FromNumber(number));
            }

            var result = lambda.Invoke(args.Context, new FormulaNode[] { new ArrayNode(array.ToArray(), array.Rows, array.Columns) });
            return result.Count == 0 ? 0d : result[0].Number;
        }

        var total = 0d;
        foreach (var number in numbers)
        {
            total += number;
        }

        return total;
    }
}
