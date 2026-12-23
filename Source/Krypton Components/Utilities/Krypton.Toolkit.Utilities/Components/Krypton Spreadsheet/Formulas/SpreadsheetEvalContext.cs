#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

internal sealed class SpreadsheetEvalContext
{
    public SpreadsheetEvalContext(KryptonSpreadsheetWorkbook workbook, KryptonSpreadsheetWorksheet sheet, KryptonSpreadsheetAddress cell, HashSet<long> stack)
    {
        Workbook = workbook;
        Sheet = sheet;
        Cell = cell;
        Stack = stack ?? new HashSet<long>();
        Precedents = new List<SpreadsheetPrecedent>();
    }

    private SpreadsheetEvalContext(KryptonSpreadsheetWorkbook workbook, KryptonSpreadsheetWorksheet sheet, KryptonSpreadsheetAddress cell, HashSet<long> stack, List<SpreadsheetPrecedent> precedents)
    {
        Workbook = workbook;
        Sheet = sheet;
        Cell = cell;
        Stack = stack ?? new HashSet<long>();
        Precedents = precedents ?? new List<SpreadsheetPrecedent>();
    }

    public KryptonSpreadsheetWorkbook Workbook { get; }

    public KryptonSpreadsheetWorksheet Sheet { get; }

    public KryptonSpreadsheetAddress Cell { get; }

    public HashSet<long> Stack { get; }

    public List<SpreadsheetPrecedent> Precedents { get; }

    public int Depth { get; set; }

    /// <summary>Local names bound by <c>LET</c> or a <c>LAMBDA</c> call.</summary>
    public Dictionary<string, SpreadsheetBinding>? Bindings { get; set; }

    /// <summary>The lambda produced by the formula, when the result is not a cell value.</summary>
    public SpreadsheetLambda? Lambda { get; set; }

    /// <summary>True when the formula used <c>INDIRECT</c>, <c>OFFSET</c>, <c>NOW</c>, <c>TODAY</c>, or <c>RAND</c>.</summary>
    public bool Volatile { get; set; }

    public bool TryGetBinding(string name, out SpreadsheetBinding binding)
    {
        binding = null!;
        return Bindings != null && Bindings.TryGetValue(name, out binding!);
    }

    public SpreadsheetEvalContext PushBindings()
    {
        var next = new SpreadsheetEvalContext(Workbook, Sheet, Cell, Stack, Precedents)
        {
            Depth = Depth,
            Volatile = Volatile,
            Bindings = Bindings == null
                ? new Dictionary<string, SpreadsheetBinding>(StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, SpreadsheetBinding>(Bindings, StringComparer.OrdinalIgnoreCase)
        };
        return next;
    }
}