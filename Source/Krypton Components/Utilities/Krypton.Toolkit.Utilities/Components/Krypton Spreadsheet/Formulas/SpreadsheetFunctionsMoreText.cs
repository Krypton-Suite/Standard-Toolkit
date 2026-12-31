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
    private static void RegisterMoreText(KryptonSpreadsheetFunctionRegistry registry)
    {
        registry.Register("LEFTB", Left);
        registry.Register("RIGHTB", Right);
        registry.Register("MIDB", Mid);
        registry.Register("LENB", Len);
        registry.Register("FINDB", Find);
        registry.Register("SEARCHB", Search);
        registry.Register("REPLACEB", Replace);
        registry.Register("ENCODEURL", EncodeUrl);
        registry.Register("REGEXTEST", RegexTest);
        registry.Register("REGEXEXTRACT", RegexExtract);
        registry.Register("REGEXREPLACE", RegexReplace);
        registry.Register("FORMATNUMBER", FormatNumber);
        registry.Register("JIS", args => args.Count == 1 ? args.GetValue(0) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value));
        registry.Register("PHONETIC", Phonetic);
    }

    private static void RegisterMoreLookup(KryptonSpreadsheetFunctionRegistry registry)
    {
    }

    private static KryptonSpreadsheetValue EncodeUrl(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var text = Text(args.GetValue(0), out var error);
        return error != KryptonSpreadsheetErrorKind.None
            ? KryptonSpreadsheetValue.FromError(error)
            : KryptonSpreadsheetValue.FromText(Uri.EscapeDataString(text));
    }

    private static KryptonSpreadsheetValue RegexTest(KryptonSpreadsheetFunctionArgs args)
    {
        if (!TryRegex(args, out var text, out var pattern, out var error))
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        return KryptonSpreadsheetValue.FromBoolean(Regex.IsMatch(text, pattern));
    }

    private static KryptonSpreadsheetValue RegexExtract(KryptonSpreadsheetFunctionArgs args)
    {
        if (!TryRegex(args, out var text, out var pattern, out var error))
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var match = Regex.Match(text, pattern);
        return match.Success ? KryptonSpreadsheetValue.FromText(match.Value) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable);
    }

    private static KryptonSpreadsheetValue RegexReplace(KryptonSpreadsheetFunctionArgs args)
    {
        var error = KryptonSpreadsheetErrorKind.Value;
        if (args.Count < 3 || !TryRegex(args, out var text, out var pattern, out error))
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : error);
        }

        var replacement = Text(args.GetValue(2), out error);
        return error != KryptonSpreadsheetErrorKind.None
            ? KryptonSpreadsheetValue.FromError(error)
            : KryptonSpreadsheetValue.FromText(Regex.Replace(text, pattern, replacement));
    }

    private static bool TryRegex(KryptonSpreadsheetFunctionArgs args, out string text, out string pattern, out KryptonSpreadsheetErrorKind error)
    {
        text = string.Empty;
        pattern = string.Empty;
        error = KryptonSpreadsheetErrorKind.Value;
        if (args.Count < 2)
        {
            return false;
        }

        text = Text(args.GetValue(0), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return false;
        }

        pattern = Text(args.GetValue(1), out error);
        return error == KryptonSpreadsheetErrorKind.None;
    }

    private static KryptonSpreadsheetValue FormatNumber(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var nested = args.Count >= 2
            ? new KryptonSpreadsheetFunctionArgs(new[] { args.Node(0), args.Node(1) }, args.Context)
            : new KryptonSpreadsheetFunctionArgs(new[] { args.Node(0), new LiteralNode(KryptonSpreadsheetValue.FromText("G")) }, args.Context);
        return TextFormat(nested);
    }

    private static KryptonSpreadsheetValue Phonetic(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var value = args.GetValue(0);
        return value.IsError ? value : KryptonSpreadsheetValue.FromText(value.ToGeneralString(CultureInfo.CurrentCulture));
    }
}
