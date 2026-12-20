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
    private static void RegisterCatalogue(KryptonSpreadsheetFunctionRegistry registry)
    {
        registry.Register("LET", ShortCircuit);
        registry.Register("LAMBDA", ShortCircuit);
        RegisterMath(registry);
        RegisterStat(registry);
        RegisterText(registry);
        RegisterDate(registry);
        RegisterLookup(registry);
        RegisterInfo(registry);
        RegisterFinancial(registry);
        RegisterEngineering(registry);
        RegisterDatabase(registry);
        RegisterArray(registry);
        RegisterLambdaHelpers(registry);
        RegisterDist(registry);
        RegisterBond(registry);
        RegisterMoreText(registry);
        RegisterMoreLookup(registry);
    }

    internal static List<double> NumbersOf(KryptonSpreadsheetFunctionArgs args, int start, out KryptonSpreadsheetErrorKind error)
    {
        var numbers = new List<double>();
        error = KryptonSpreadsheetErrorKind.None;
        for (var i = start; i < args.Count; i++)
        {
            foreach (var value in args.GetValues(i))
            {
                if (value.IsEmpty || value.Kind == KryptonSpreadsheetValueKind.Text || value.Kind == KryptonSpreadsheetValueKind.Boolean)
                {
                    continue;
                }

                if (value.IsError)
                {
                    error = value.Error;
                    return numbers;
                }

                if (value.TryGetNumber(out var number, out var itemError))
                {
                    numbers.Add(number);
                }
                else if (itemError != KryptonSpreadsheetErrorKind.None)
                {
                    error = itemError;
                    return numbers;
                }
            }
        }

        return numbers;
    }

    internal static SpreadsheetValueList Fail(KryptonSpreadsheetErrorKind error) =>
        SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(error));
}
