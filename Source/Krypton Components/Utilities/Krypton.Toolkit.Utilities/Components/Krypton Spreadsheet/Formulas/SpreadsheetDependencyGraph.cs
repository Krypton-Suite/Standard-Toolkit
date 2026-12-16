#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>Tracks which formula cells must be recalculated when a value changes.</summary>
internal sealed class SpreadsheetDependencyGraph
{
    private readonly Dictionary<long, List<SpreadsheetPrecedent>> _precedents = new Dictionary<long, List<SpreadsheetPrecedent>>();
    private readonly Dictionary<long, HashSet<long>> _dependents = new Dictionary<long, HashSet<long>>();
    private readonly List<KeyValuePair<SpreadsheetPrecedent, long>> _large = new List<KeyValuePair<SpreadsheetPrecedent, long>>();

    public void Replace(long dependent, IList<SpreadsheetPrecedent>? precedents)
    {
        Clear(dependent);
        if (precedents == null || precedents.Count == 0)
        {
            return;
        }

        var copy = new List<SpreadsheetPrecedent>(precedents.Count);
        foreach (var precedent in precedents)
        {
            copy.Add(precedent);
            if (precedent.CellCount <= KryptonSpreadsheetLimits.MaxIndexedPrecedentCells)
            {
                for (var row = precedent.Row1; row <= precedent.Row2; row++)
                {
                    for (var column = precedent.Column1; column <= precedent.Column2; column++)
                    {
                        var key = SpreadsheetKeys.Cell(precedent.SheetId, row, column);
                        if (!_dependents.TryGetValue(key, out var set))
                        {
                            set = new HashSet<long>();
                            _dependents.Add(key, set);
                        }

                        set.Add(dependent);
                    }
                }
            }
            else
            {
                _large.Add(new KeyValuePair<SpreadsheetPrecedent, long>(precedent, dependent));
            }
        }

        _precedents[dependent] = copy;
    }

    public void Clear(long dependent)
    {
        if (!_precedents.TryGetValue(dependent, out var existing))
        {
            return;
        }

        _precedents.Remove(dependent);

        foreach (var precedent in existing)
        {
            if (precedent.CellCount > KryptonSpreadsheetLimits.MaxIndexedPrecedentCells)
            {
                continue;
            }

            for (var row = precedent.Row1; row <= precedent.Row2; row++)
            {
                for (var column = precedent.Column1; column <= precedent.Column2; column++)
                {
                    var key = SpreadsheetKeys.Cell(precedent.SheetId, row, column);
                    if (_dependents.TryGetValue(key, out var set))
                    {
                        set.Remove(dependent);
                    }
                }
            }
        }

        for (var i = _large.Count - 1; i >= 0; i--)
        {
            if (_large[i].Value == dependent)
            {
                _large.RemoveAt(i);
            }
        }
    }

    public void ClearSheet(int sheetId)
    {
        var doomed = new List<long>();
        foreach (var pair in _precedents)
        {
            var sheet = (int)(pair.Key >> 40);
            if (sheet == sheetId)
            {
                doomed.Add(pair.Key);
            }
        }

        foreach (var t in doomed)
        {
            Clear(t);
        }
    }

    public void CollectDependents(int sheetId, int row, int column, HashSet<long> into)
    {
        var key = SpreadsheetKeys.Cell(sheetId, row, column);
        if (_dependents.TryGetValue(key, out var set))
        {
            foreach (var dependent in set)
            {
                into.Add(dependent);
            }
        }

        foreach (var t in _large)
        {
            if (t.Key.Contains(sheetId, row, column))
            {
                into.Add(t.Value);
            }
        }
    }
}