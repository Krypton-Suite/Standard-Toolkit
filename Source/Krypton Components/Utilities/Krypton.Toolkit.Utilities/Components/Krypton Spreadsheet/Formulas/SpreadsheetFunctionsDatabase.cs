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
    private static void RegisterDatabase(KryptonSpreadsheetFunctionRegistry registry)
    {
        registry.Register("DSUM", args => Database(args, 0));
        registry.Register("DAVERAGE", args => Database(args, 1));
        registry.Register("DCOUNT", args => Database(args, 2));
        registry.Register("DCOUNTA", args => Database(args, 3));
        registry.Register("DMAX", args => Database(args, 4));
        registry.Register("DMIN", args => Database(args, 5));
        registry.Register("DPRODUCT", args => Database(args, 6));
        registry.Register("DSTDEV", args => Database(args, 7));
        registry.Register("DSTDEVP", args => Database(args, 8));
        registry.Register("DVAR", args => Database(args, 9));
        registry.Register("DVARP", args => Database(args, 10));
        registry.Register("DGET", args => Database(args, 11));
    }

    private static KryptonSpreadsheetValue Database(KryptonSpreadsheetFunctionArgs args, int kind)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var database = args.GetValues(0);
        var field = args.GetValue(1);
        var criteria = args.GetValues(2);
        if (database.Rows < 2 || criteria.Rows < 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var column = FieldIndex(database, field);
        if (column < 0)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var matches = new List<KryptonSpreadsheetValue>();
        for (var row = 1; row < database.Rows; row++)
        {
            if (MatchesCriteriaRow(database, row, criteria))
            {
                matches.Add(database[(row * database.Columns) + column]);
            }
        }

        if (kind == 11)
        {
            return matches.Count == 1 ? matches[0] : KryptonSpreadsheetValue.FromError(matches.Count == 0 ? KryptonSpreadsheetErrorKind.Value : KryptonSpreadsheetErrorKind.Number);
        }

        if (kind == 3)
        {
            var count = 0;
            foreach (var value in matches)
            {
                if (!value.IsEmpty)
                {
                    count++;
                }
            }

            return KryptonSpreadsheetValue.FromNumber(count);
        }

        var numbers = new List<double>();
        foreach (var value in matches)
        {
            if (value.TryGetNumber(out var number, out _) && value.Kind != KryptonSpreadsheetValueKind.Text)
            {
                numbers.Add(number);
            }
        }

        switch (kind)
        {
            case 0: return SumOf(numbers);
            case 1: return AverageOf(numbers);
            case 2: return KryptonSpreadsheetValue.FromNumber(numbers.Count);
            case 4: return ExtremeOf(numbers, false);
            case 5: return ExtremeOf(numbers, true);
            case 6: return ProductOf(numbers);
            case 7: return StdevOf(numbers, true);
            case 8: return StdevOf(numbers, false);
            case 9: return VarOf(numbers, true);
            default: return VarOf(numbers, false);
        }
    }

    private static int FieldIndex(SpreadsheetValueList database, KryptonSpreadsheetValue field)
    {
        if (field.TryGetNumber(out var index, out _) && field.Kind != KryptonSpreadsheetValueKind.Text)
        {
            var column = (int)index - 1;
            return column >= 0 && column < database.Columns ? column : -1;
        }

        var name = field.ToGeneralString(CultureInfo.CurrentCulture);
        for (var column = 0; column < database.Columns; column++)
        {
            if (string.Equals(database[column].ToGeneralString(CultureInfo.CurrentCulture), name, StringComparison.OrdinalIgnoreCase))
            {
                return column;
            }
        }

        return -1;
    }

    private static bool MatchesCriteriaRow(SpreadsheetValueList database, int row, SpreadsheetValueList criteria)
    {
        for (var criteriaRow = 1; criteriaRow < criteria.Rows; criteriaRow++)
        {
            var rowMatch = true;
            var any = false;
            for (var column = 0; column < criteria.Columns; column++)
            {
                var header = criteria[column].ToGeneralString(CultureInfo.CurrentCulture);
                var test = criteria[(criteriaRow * criteria.Columns) + column];
                if (test.IsEmpty)
                {
                    continue;
                }

                any = true;
                var field = FieldIndex(database, criteria[column]);
                if (field < 0 || !SpreadsheetCompare.MatchesCriteria(database[(row * database.Columns) + field], test.ToGeneralString(CultureInfo.CurrentCulture)))
                {
                    rowMatch = false;
                    break;
                }
            }

            if (any && rowMatch)
            {
                return true;
            }
        }

        return criteria.Rows <= 1;
    }
}
