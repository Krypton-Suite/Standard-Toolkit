#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>Undo and redo stack for one workbook.</summary>
public sealed class KryptonSpreadsheetHistory
{
    private readonly KryptonSpreadsheetWorkbook _workbook;
    private readonly List<KryptonSpreadsheetCommand> _undo = new List<KryptonSpreadsheetCommand>();
    private readonly List<KryptonSpreadsheetCommand> _redo = new List<KryptonSpreadsheetCommand>();
    private int _limit = KryptonSpreadsheetLimits.DefaultHistoryLimit;

    internal KryptonSpreadsheetHistory(KryptonSpreadsheetWorkbook workbook)
    {
        _workbook = workbook;
    }

    /// <summary>Gets or sets the maximum number of undo steps. Zero disables history.</summary>
    public int Limit
    {
        get => _limit;
        set
        {
            _limit = value < 0 ? 0 : value;
            Trim();
        }
    }

    /// <summary>Gets a value indicating that <see cref="Undo"/> can run.</summary>
    public bool CanUndo => _undo.Count > 0;

    /// <summary>Gets a value indicating that <see cref="Redo"/> can run.</summary>
    public bool CanRedo => _redo.Count > 0;

    /// <summary>Gets the name of the next undo command.</summary>
    public string UndoName => _undo.Count == 0 ? string.Empty : _undo[_undo.Count - 1].Name;

    /// <summary>Gets the name of the next redo command.</summary>
    public string RedoName => _redo.Count == 0 ? string.Empty : _redo[_redo.Count - 1].Name;

    /// <summary>Undoes the latest command.</summary>
    public void Undo()
    {
        if (_undo.Count == 0)
        {
            return;
        }

        var command = _undo[_undo.Count - 1];
        _undo.RemoveAt(_undo.Count - 1);
        _workbook.SuppressHistory = true;
        try
        {
            command.Undo(_workbook);
        }
        finally
        {
            _workbook.SuppressHistory = false;
        }

        _redo.Add(command);
    }

    /// <summary>Redoes the latest undone command.</summary>
    public void Redo()
    {
        if (_redo.Count == 0)
        {
            return;
        }

        var command = _redo[_redo.Count - 1];
        _redo.RemoveAt(_redo.Count - 1);
        _workbook.SuppressHistory = true;
        try
        {
            command.Redo(_workbook);
        }
        finally
        {
            _workbook.SuppressHistory = false;
        }

        _undo.Add(command);
    }

    /// <summary>Drops both stacks.</summary>
    public void Clear()
    {
        _undo.Clear();
        _redo.Clear();
    }

    internal void Remember(KryptonSpreadsheetCommand? command)
    {
        if (_limit == 0 || command == null)
        {
            return;
        }

        _undo.Add(command);
        _redo.Clear();
        Trim();
    }

    private void Trim()
    {
        while (_undo.Count > _limit)
        {
            _undo.RemoveAt(0);
        }
    }
}