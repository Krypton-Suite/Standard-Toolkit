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
    private static void RegisterLambdaHelpers(KryptonSpreadsheetFunctionRegistry registry)
    {
        registry.RegisterArray("MAP", Map);
        registry.Register("REDUCE", Reduce);
        registry.RegisterArray("SCAN", Scan);
        registry.RegisterArray("BYROW", ByRow);
        registry.RegisterArray("BYCOL", ByCol);
        registry.RegisterArray("MAKEARRAY", MakeArray);
        registry.Register("ISOMITTED", IsOmitted);
    }

    private static SpreadsheetValueList Map(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 2)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var lambda = args.Node(args.Count - 1).EvaluateLambda(args.Context);
        if (lambda == null)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var arrays = new SpreadsheetValueList[args.Count - 1];
        var rows = 1;
        var columns = 1;
        for (var i = 0; i < arrays.Length; i++)
        {
            arrays[i] = args.GetValues(i);
            rows = Math.Max(rows, arrays[i].Rows);
            columns = Math.Max(columns, arrays[i].Columns);
        }

        var list = new SpreadsheetValueList { Rows = rows, Columns = columns };
        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                var call = new FormulaNode[arrays.Length];
                for (var i = 0; i < arrays.Length; i++)
                {
                    call[i] = new LiteralNode(At(arrays[i], row, column));
                }

                var result = lambda.Invoke(args.Context, call);
                list.Add(result.Count == 0 ? KryptonSpreadsheetValue.Empty : result[0]);
            }
        }

        return list;
    }

    private static KryptonSpreadsheetValue Reduce(KryptonSpreadsheetFunctionArgs args)
    {
        var list = Scan(args);
        return list.Count == 0 ? KryptonSpreadsheetValue.Empty : list[list.Count - 1];
    }

    private static SpreadsheetValueList Scan(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var lambda = args.Node(2).EvaluateLambda(args.Context);
        if (lambda == null)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var accumulator = args.GetValue(0);
        var source = args.GetValues(1);
        var list = new SpreadsheetValueList { Rows = source.Rows, Columns = source.Columns };
        foreach (var value in source)
        {
            var result = lambda.Invoke(args.Context, new FormulaNode[]
            {
                new LiteralNode(accumulator),
                new LiteralNode(value)
            });
            accumulator = result.Count == 0 ? KryptonSpreadsheetValue.Empty : result[0];
            list.Add(accumulator);
        }

        return list;
    }

    private static SpreadsheetValueList ByRow(KryptonSpreadsheetFunctionArgs args) => ByAxis(args, true);

    private static SpreadsheetValueList ByCol(KryptonSpreadsheetFunctionArgs args) => ByAxis(args, false);

    private static SpreadsheetValueList ByAxis(KryptonSpreadsheetFunctionArgs args, bool row)
    {
        if (args.Count != 2)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var lambda = args.Node(1).EvaluateLambda(args.Context);
        if (lambda == null)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var source = args.GetValues(0);
        var count = row ? source.Rows : source.Columns;
        var list = new SpreadsheetValueList { Rows = row ? count : 1, Columns = row ? 1 : count };
        for (var i = 0; i < count; i++)
        {
            var slice = new SpreadsheetValueList
            {
                Rows = row ? 1 : source.Rows,
                Columns = row ? source.Columns : 1
            };
            if (row)
            {
                for (var column = 0; column < source.Columns; column++)
                {
                    slice.Add(source[(i * source.Columns) + column]);
                }
            }
            else
            {
                for (var r = 0; r < source.Rows; r++)
                {
                    slice.Add(source[(r * source.Columns) + i]);
                }
            }

            var result = lambda.Invoke(args.Context, new FormulaNode[] { new ArrayNode(slice.ToArray(), slice.Rows, slice.Columns) });
            list.Add(result.Count == 0 ? KryptonSpreadsheetValue.Empty : result[0]);
        }

        return list;
    }

    private static SpreadsheetValueList MakeArray(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var rows = (int)Number(args.GetValue(0), out _);
        var columns = (int)Number(args.GetValue(1), out _);
        var lambda = args.Node(2).EvaluateLambda(args.Context);
        if (lambda == null || rows < 1 || columns < 1)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var list = new SpreadsheetValueList { Rows = rows, Columns = columns };
        for (var row = 1; row <= rows; row++)
        {
            for (var column = 1; column <= columns; column++)
            {
                var result = lambda.Invoke(args.Context, new FormulaNode[]
                {
                    new LiteralNode(KryptonSpreadsheetValue.FromNumber(row)),
                    new LiteralNode(KryptonSpreadsheetValue.FromNumber(column))
                });
                list.Add(result.Count == 0 ? KryptonSpreadsheetValue.Empty : result[0]);
            }
        }

        return list;
    }

    private static KryptonSpreadsheetValue IsOmitted(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 1 || !(args.Node(0) is NameNode name))
        {
            return KryptonSpreadsheetValue.FromBoolean(false);
        }

        return KryptonSpreadsheetValue.FromBoolean(args.Context.TryGetBinding(name.Name + ".omitted", out _));
    }

    private static KryptonSpreadsheetValue At(SpreadsheetValueList list, int row, int column)
    {
        var rows = Math.Max(1, list.Rows);
        var columns = Math.Max(1, list.Columns);
        var useRow = rows == 1 ? 0 : row;
        var useColumn = columns == 1 ? 0 : column;
        var index = (useRow * columns) + useColumn;
        return index >= 0 && index < list.Count ? list[index] : KryptonSpreadsheetValue.Empty;
    }
}
