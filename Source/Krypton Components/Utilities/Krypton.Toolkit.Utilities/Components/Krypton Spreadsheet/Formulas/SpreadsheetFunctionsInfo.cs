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
    private static void RegisterInfo(KryptonSpreadsheetFunctionRegistry registry)
    {
        registry.Register("ERROR.TYPE", ErrorType);
        registry.Register("ISERR", IsErr);
        registry.Register("ISEVEN", args => IsEvenOdd(args, true));
        registry.Register("ISODD", args => IsEvenOdd(args, false));
        registry.Register("ISFORMULA", IsFormula);
        registry.Register("ISNONTEXT", IsNonText);
        registry.Register("ISREF", IsRef);
        registry.Register("N", NFn);
        registry.Register("NA", args => args.Count == 0 ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value));
        registry.Register("SHEET", SheetFn);
        registry.Register("SHEETS", SheetsFn);
        registry.Register("TYPE", TypeFn);
        registry.Register("CELL", CellFn);
        registry.Register("INFO", InfoFn);
    }

    private static KryptonSpreadsheetValue ErrorType(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 1 || !args.GetValue(0).IsError)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable);
        }

        switch (args.GetValue(0).Error)
        {
            case KryptonSpreadsheetErrorKind.Null: return KryptonSpreadsheetValue.FromNumber(1d);
            case KryptonSpreadsheetErrorKind.DivisionByZero: return KryptonSpreadsheetValue.FromNumber(2d);
            case KryptonSpreadsheetErrorKind.Value: return KryptonSpreadsheetValue.FromNumber(3d);
            case KryptonSpreadsheetErrorKind.Reference: return KryptonSpreadsheetValue.FromNumber(4d);
            case KryptonSpreadsheetErrorKind.Name: return KryptonSpreadsheetValue.FromNumber(5d);
            case KryptonSpreadsheetErrorKind.Number: return KryptonSpreadsheetValue.FromNumber(6d);
            case KryptonSpreadsheetErrorKind.NotAvailable: return KryptonSpreadsheetValue.FromNumber(7d);
            case KryptonSpreadsheetErrorKind.Spill: return KryptonSpreadsheetValue.FromNumber(9d);
            case KryptonSpreadsheetErrorKind.Calc: return KryptonSpreadsheetValue.FromNumber(14d);
            default: return KryptonSpreadsheetValue.FromNumber(8d);
        }
    }

    private static KryptonSpreadsheetValue IsErr(KryptonSpreadsheetFunctionArgs args) =>
        args.Count == 1
            ? KryptonSpreadsheetValue.FromBoolean(args.GetValue(0).IsError && args.GetValue(0).Error != KryptonSpreadsheetErrorKind.NotAvailable)
            : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);

    private static KryptonSpreadsheetValue IsEvenOdd(KryptonSpreadsheetFunctionArgs args, bool even)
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

        var whole = (long)Math.Truncate(number);
        return KryptonSpreadsheetValue.FromBoolean(even ? (whole % 2) == 0 : (whole % 2) != 0);
    }

    private static KryptonSpreadsheetValue IsFormula(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 1 || !(args.Node(0) is ReferenceNode reference) || reference.IsRange)
        {
            return KryptonSpreadsheetValue.FromBoolean(false);
        }

        var sheet = string.IsNullOrEmpty(reference.Sheet) ? args.Context.Sheet : args.Context.Workbook.FindWorksheet(reference.Sheet);
        return KryptonSpreadsheetValue.FromBoolean(sheet != null && !string.IsNullOrEmpty(sheet.GetFormula(reference.Start)));
    }

    private static KryptonSpreadsheetValue IsNonText(KryptonSpreadsheetFunctionArgs args) =>
        args.Count == 1 ? KryptonSpreadsheetValue.FromBoolean(args.GetValue(0).Kind != KryptonSpreadsheetValueKind.Text) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);

    private static KryptonSpreadsheetValue IsRef(KryptonSpreadsheetFunctionArgs args) =>
        args.Count == 1 ? KryptonSpreadsheetValue.FromBoolean(args.Node(0).IsReferenceLike) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);

    private static KryptonSpreadsheetValue NFn(KryptonSpreadsheetFunctionArgs args)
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

        if (value.Kind == KryptonSpreadsheetValueKind.Boolean)
        {
            return KryptonSpreadsheetValue.FromNumber(value.Boolean ? 1d : 0d);
        }

        return value.TryGetNumber(out var number, out _) ? KryptonSpreadsheetValue.FromNumber(number) : KryptonSpreadsheetValue.FromNumber(0d);
    }

    private static KryptonSpreadsheetValue SheetFn(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count == 0)
        {
            return KryptonSpreadsheetValue.FromNumber(args.Context.Sheet.Index + 1);
        }

        if (args.Node(0) is ReferenceNode reference)
        {
            var sheet = string.IsNullOrEmpty(reference.Sheet) ? args.Context.Sheet : args.Context.Workbook.FindWorksheet(reference.Sheet);
            return sheet == null ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Reference) : KryptonSpreadsheetValue.FromNumber(sheet.Index + 1);
        }

        var name = Text(args.GetValue(0), out var error);
        var found = args.Context.Workbook.FindWorksheet(name);
        return found == null ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable) : KryptonSpreadsheetValue.FromNumber(found.Index + 1);
    }

    private static KryptonSpreadsheetValue SheetsFn(KryptonSpreadsheetFunctionArgs args) =>
        KryptonSpreadsheetValue.FromNumber(args.Context.Workbook.Worksheets.Count);

    private static KryptonSpreadsheetValue TypeFn(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var value = args.GetValue(0);
        if (value.IsError)
        {
            return KryptonSpreadsheetValue.FromNumber(16d);
        }

        if (value.Kind == KryptonSpreadsheetValueKind.Text)
        {
            return KryptonSpreadsheetValue.FromNumber(2d);
        }

        if (value.Kind == KryptonSpreadsheetValueKind.Boolean)
        {
            return KryptonSpreadsheetValue.FromNumber(4d);
        }

        return KryptonSpreadsheetValue.FromNumber(1d);
    }

    private static KryptonSpreadsheetValue CellFn(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var info = Text(args.GetValue(0), out var error).ToLowerInvariant();
        var address = args.Count >= 2 && args.Node(1) is ReferenceNode reference ? reference.Start : args.Context.Cell;
        var sheet = args.Context.Sheet;
        switch (info)
        {
            case "address":
                return KryptonSpreadsheetValue.FromText("$" + KryptonSpreadsheetAddress.ColumnName(address.Column) + "$" + address.Row.ToString(CultureInfo.InvariantCulture));
            case "col":
                return KryptonSpreadsheetValue.FromNumber(address.Column);
            case "row":
                return KryptonSpreadsheetValue.FromNumber(address.Row);
            case "contents":
                return sheet.GetValue(address);
            case "filename":
                return KryptonSpreadsheetValue.FromText(sheet.Name);
            case "type":
                var value = sheet.GetValue(address);
                return KryptonSpreadsheetValue.FromText(value.IsEmpty ? "b" : value.Kind == KryptonSpreadsheetValueKind.Text ? "l" : "v");
            default:
                return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }
    }

    private static KryptonSpreadsheetValue InfoFn(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var info = Text(args.GetValue(0), out var error).ToLowerInvariant();
        switch (info)
        {
            case "numfile":
                return KryptonSpreadsheetValue.FromNumber(args.Context.Workbook.Worksheets.Count);
            case "recalc":
                return KryptonSpreadsheetValue.FromText(args.Context.Workbook.CalculationMode == KryptonSpreadsheetCalculationMode.Automatic ? "Automatic" : "Manual");
            case "release":
                return KryptonSpreadsheetValue.FromText("KryptonSpreadsheet");
            case "system":
                return KryptonSpreadsheetValue.FromText("pcdos");
            default:
                return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }
    }
}
