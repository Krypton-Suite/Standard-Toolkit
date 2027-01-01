#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>A callable formula body with named parameters and the bindings captured when it was created.</summary>
internal sealed class SpreadsheetLambda
{
    public SpreadsheetLambda(string[] parameters, FormulaNode body, Dictionary<string, SpreadsheetBinding>? captured)
    {
        Parameters = parameters ?? Array.Empty<string>();
        Body = body;
        Captured = captured;
    }

    public string[] Parameters { get; }

    public FormulaNode Body { get; }

    public Dictionary<string, SpreadsheetBinding>? Captured { get; }

    public SpreadsheetValueList Invoke(SpreadsheetEvalContext context, FormulaNode[] arguments)
    {
        var next = context.PushBindings();
        if (Captured != null)
        {
            foreach (var pair in Captured)
            {
                next.Bindings![pair.Key] = pair.Value;
            }
        }

        var required = 0;
        for (var i = 0; i < Parameters.Length; i++)
        {
            if (!Parameters[i].StartsWith("[", StringComparison.Ordinal))
            {
                required++;
            }
        }

        if (arguments.Length < required || arguments.Length > Parameters.Length)
        {
            return Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value));
        }

        for (var i = 0; i < Parameters.Length; i++)
        {
            var name = Parameters[i];
            var optional = name.StartsWith("[", StringComparison.Ordinal) && name.EndsWith("]", StringComparison.Ordinal);
            if (optional)
            {
                name = name.Substring(1, name.Length - 2);
            }

            if (i < arguments.Length)
            {
                next.Bindings![name] = BindArgument(arguments[i], next);
            }
            else
            {
                next.Bindings![name] = SpreadsheetBinding.FromScalar(KryptonSpreadsheetValue.Empty);
                next.Bindings[name + ".omitted"] = SpreadsheetBinding.FromScalar(KryptonSpreadsheetValue.FromBoolean(true));
            }
        }

        if (next.Depth >= KryptonSpreadsheetLimits.MaxFormulaDepth)
        {
            return Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value));
        }

        next.Depth++;
        try
        {
            return Body.EvaluateList(next);
        }
        finally
        {
            next.Depth--;
        }
    }

    private static SpreadsheetBinding BindArgument(FormulaNode node, SpreadsheetEvalContext context)
    {
        var lambda = node.EvaluateLambda(context);
        if (lambda != null)
        {
            return SpreadsheetBinding.FromLambda(lambda);
        }

        var list = node.EvaluateList(context);
        return list.Count == 1 && list.Rows <= 1 && list.Columns <= 1
            ? SpreadsheetBinding.FromScalar(list.Count == 0 ? KryptonSpreadsheetValue.Empty : list[0])
            : SpreadsheetBinding.FromArray(list);
    }

    internal static SpreadsheetValueList Single(KryptonSpreadsheetValue value)
    {
        var list = new SpreadsheetValueList { Rows = 1, Columns = 1 };
        list.Add(value);
        return list;
    }
}
