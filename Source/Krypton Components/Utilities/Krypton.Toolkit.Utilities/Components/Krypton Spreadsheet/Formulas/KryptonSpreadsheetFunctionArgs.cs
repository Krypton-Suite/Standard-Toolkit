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
/// Arguments passed to a spreadsheet function. Values are read on demand so <c>IF</c> can skip the unused branch.
/// </summary>
public sealed class KryptonSpreadsheetFunctionArgs
{
    private readonly FormulaNode[] _nodes;
    private readonly SpreadsheetEvalContext _context;
    private readonly KryptonSpreadsheetValue[] _cache;
    private readonly bool[] _ready;

    internal KryptonSpreadsheetFunctionArgs(FormulaNode[] nodes, SpreadsheetEvalContext context)
    {
        _nodes = nodes ?? Array.Empty<FormulaNode>();
        _context = context;
        _cache = new KryptonSpreadsheetValue[_nodes.Length];
        _ready = new bool[_nodes.Length];
    }

    /// <summary>Gets the number of arguments.</summary>
    public int Count => _nodes.Length;

    /// <summary>
    /// Gets argument <paramref name="index"/> as one value.
    /// A multi-cell range is <see cref="KryptonSpreadsheetErrorKind.Value"/> unless the caller uses <see cref="GetValues"/>.
    /// </summary>
    public KryptonSpreadsheetValue GetValue(int index)
    {
        if (index < 0 || index >= _nodes.Length)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(index));
        }

        if (!_ready[index])
        {
            _cache[index] = _nodes[index].EvaluateScalar(_context);
            _ready[index] = true;
        }

        return _cache[index];
    }

    /// <summary>The evaluation context for the formula that owns these arguments.</summary>
    internal SpreadsheetEvalContext Context => _context;

    /// <summary>Gets the unevaluated node for argument <paramref name="index"/>.</summary>
    internal FormulaNode Node(int index)
    {
        if (index < 0 || index >= _nodes.Length)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(index));
        }

        return _nodes[index];
    }

    /// <summary>Gets argument <paramref name="index"/>, expanding a range in row-major order.</summary>
    public SpreadsheetValueList GetValues(int index)
    {
        if (index < 0 || index >= _nodes.Length)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(index));
        }

        return _nodes[index].EvaluateList(_context);
    }
}