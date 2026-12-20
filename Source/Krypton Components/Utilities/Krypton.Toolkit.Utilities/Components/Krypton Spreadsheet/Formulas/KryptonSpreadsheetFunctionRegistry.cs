#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>Case-insensitive function table for one workbook.</summary>
public sealed class KryptonSpreadsheetFunctionRegistry
{
    private readonly Dictionary<string, KryptonSpreadsheetFunction> _functions =
        new Dictionary<string, KryptonSpreadsheetFunction>(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, SpreadsheetArrayFunction> _arrays =
        new Dictionary<string, SpreadsheetArrayFunction>(StringComparer.OrdinalIgnoreCase);

    /// <summary>Creates a registry that already contains the built-in functions.</summary>
    public KryptonSpreadsheetFunctionRegistry()
    {
        SpreadsheetFunctions.Register(this);
    }

    /// <summary>Gets the registered names.</summary>
    public IEnumerable<string> Names => _functions.Keys;

    /// <summary>Adds or replaces a function. Names are stored without parentheses.</summary>
    public void Register(string name, KryptonSpreadsheetFunction function)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(name);
        ThrowHelper.ThrowIfNull(function);
        if (name.IndexOf('(') >= 0 || name.IndexOf(')') >= 0)
        {
            ThrowHelper.ThrowArgumentException("A function name cannot contain parentheses.", nameof(name));
        }

        _functions[name.Trim()] = function;
    }

    internal void RegisterArray(string name, SpreadsheetArrayFunction function)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(name);
        ThrowHelper.ThrowIfNull(function);
        _arrays[name.Trim()] = function;
        if (!_functions.ContainsKey(name.Trim()))
        {
            _functions[name.Trim()] = args => SpreadsheetFunctions.FirstOrScalar(function(args));
        }
    }

    /// <summary>Removes a function. Built-in names can be removed.</summary>
    public bool Unregister(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return false;
        }

        _arrays.Remove(name);
        return _functions.Remove(name);
    }

    internal bool TryGet(string name, out KryptonSpreadsheetFunction function) => _functions.TryGetValue(name, out function!);

    internal bool TryGetArray(string name, out SpreadsheetArrayFunction function) => _arrays.TryGetValue(name, out function!);
}

/// <summary>Evaluates a function to a rectangle of values.</summary>
internal delegate SpreadsheetValueList SpreadsheetArrayFunction(KryptonSpreadsheetFunctionArgs args);