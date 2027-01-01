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
/// A workbook. The model does not reference a Windows Forms control, so it can be built on a background thread and then attached to <see cref="KryptonSpreadsheet"/>.
/// The instance is not thread-safe. The control calls it on the UI thread.
/// </summary>
public sealed class KryptonSpreadsheetWorkbook
{
    private readonly List<KryptonSpreadsheetWorksheet> _sheets = new List<KryptonSpreadsheetWorksheet>();
    private readonly List<KryptonSpreadsheetNamedRange> _names = new List<KryptonSpreadsheetNamedRange>();
    private readonly SpreadsheetDependencyGraph _dependencies = new SpreadsheetDependencyGraph();
    private int _nextSheetId = 1;
    private bool _modified;
    private KryptonSpreadsheetWorksheet _active;
    private bool _calculating;
    private int _updateDepth;
    private bool _pendingRecalc;
    private CellBatchCommand? _batch;

    /// <summary>Creates a workbook with one sheet named <c>Sheet1</c>.</summary>
    public KryptonSpreadsheetWorkbook()
    {
        Styles = new KryptonSpreadsheetStyleTable();
        Functions = new KryptonSpreadsheetFunctionRegistry();
        History = new KryptonSpreadsheetHistory(this);
        Culture = CultureInfo.CurrentCulture;
        DefaultColumnWidth = 64;
        DefaultRowHeight = 20;
        _active = AddWorksheetCore("Sheet1");
    }

    /// <summary>Gets the shared styles.</summary>
    public KryptonSpreadsheetStyleTable Styles { get; }

    /// <summary>Gets the function registry. Built-in functions are already registered. Callers may add their own.</summary>
    public KryptonSpreadsheetFunctionRegistry Functions { get; }

    /// <summary>Gets the undo stack.</summary>
    public KryptonSpreadsheetHistory History { get; }

    /// <summary>Gets the worksheets in tab order.</summary>
    public IReadOnlyList<KryptonSpreadsheetWorksheet> Worksheets => _sheets;

    /// <summary>Gets the named ranges.</summary>
    public IReadOnlyList<KryptonSpreadsheetNamedRange> NamedRanges => _names;

    /// <summary>Gets or sets the culture used to parse typed numbers and dates and to format values.</summary>
    public CultureInfo Culture { get; set; }

    /// <summary>Gets or sets the default column width in pixels for new sheets.</summary>
    public int DefaultColumnWidth { get; set; }

    /// <summary>Gets or sets the default row height in pixels for new sheets.</summary>
    public int DefaultRowHeight { get; set; }

    /// <summary>Gets or sets when formulas run.</summary>
    public KryptonSpreadsheetCalculationMode CalculationMode { get; set; } = KryptonSpreadsheetCalculationMode.Automatic;

    /// <summary>Gets a value indicating that the workbook has changed since it was created, loaded, or saved.</summary>
    public bool IsModified => _modified;

    /// <summary>Gets or sets the document title stored with the workbook.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the document creator stored with the workbook.</summary>
    public string Creator { get; set; } = string.Empty;

    /// <summary>Gets or sets the document subject stored with the workbook.</summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>Gets parts that were kept from a loaded package and were not rewritten by this component.</summary>
    public IReadOnlyList<string> PreservedParts => _preservedParts;

    /// <summary>Gets warnings produced while loading a file.</summary>
    public IReadOnlyList<string> LoadWarnings => _loadWarnings;

    /// <summary>Gets or sets the active worksheet.</summary>
    public KryptonSpreadsheetWorksheet ActiveWorksheet
    {
        get => _active;
        set
        {
            ThrowHelper.ThrowIfNull(value);
            if (!_sheets.Contains(value))
            {
                ThrowHelper.ThrowArgumentException("The worksheet belongs to another workbook.", nameof(value));
            }

            if (ReferenceEquals(_active, value))
            {
                return;
            }

            _active = value;
            ActiveWorksheetChanged?.Invoke(this, new KryptonSpreadsheetWorksheetEventArgs(value));
        }
    }

    /// <summary>Raised when worksheets are added, removed, renamed, or reordered.</summary>
    public event EventHandler<KryptonSpreadsheetWorksheetEventArgs> WorksheetChanged;

    /// <summary>Raised when <see cref="ActiveWorksheet"/> changes.</summary>
    public event EventHandler<KryptonSpreadsheetWorksheetEventArgs> ActiveWorksheetChanged;

    /// <summary>Raised when a cell value changes.</summary>
    public event EventHandler<KryptonSpreadsheetCellEventArgs> CellValueChanged;

    /// <summary>Raised when a cell formula changes.</summary>
    public event EventHandler<KryptonSpreadsheetCellEventArgs> CellFormulaChanged;

    /// <summary>Raised before a recalculation batch.</summary>
    public event EventHandler CalculationStarted;

    /// <summary>Raised after a recalculation batch.</summary>
    public event EventHandler CalculationCompleted;

    /// <summary>Raised when a formula result is an error.</summary>
    public event EventHandler<KryptonSpreadsheetCalculationErrorEventArgs> CalculationError;

    internal SpreadsheetDependencyGraph Dependencies => _dependencies;

    internal bool SuppressHistory { get; set; }

    internal bool SuspendCalculation { get; set; }

    internal Dictionary<string, byte[]> PreservedPackage { get; } = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);

    private readonly List<string> _preservedParts = new List<string>();

    private readonly List<string> _loadWarnings = new List<string>();

    /// <summary>Adds a worksheet with the next unused <c>SheetN</c> name.</summary>
    public KryptonSpreadsheetWorksheet AddWorksheet() => AddWorksheet(null);

    /// <summary>Adds a worksheet. A null name chooses the next <c>SheetN</c> name.</summary>
    public KryptonSpreadsheetWorksheet AddWorksheet(string? name)
    {
        var before = CaptureOrder();
        var beforeSheets = CaptureSheetMap();
        var sheet = AddWorksheetCore(string.IsNullOrWhiteSpace(name) ? NextSheetName() : name!.Trim());
        RememberSheets(before, beforeSheets);
        OnWorksheetChanged(sheet);
        MarkModified();
        return sheet;
    }

    /// <summary>Deletes a worksheet. The last sheet cannot be deleted.</summary>
    public void DeleteWorksheet(KryptonSpreadsheetWorksheet worksheet)
    {
        ThrowHelper.ThrowIfNull(worksheet);
        EnsureOwned(worksheet);
        if (_sheets.Count == 1)
        {
            ThrowHelper.ThrowInvalidOperationException("A workbook must keep at least one worksheet.");
        }

        var visible = 0;
        for (var i = 0; i < _sheets.Count; i++)
        {
            if (!_sheets[i].Hidden || ReferenceEquals(_sheets[i], worksheet))
            {
                if (!ReferenceEquals(_sheets[i], worksheet) && !_sheets[i].Hidden)
                {
                    visible++;
                }
            }
        }

        if (!worksheet.Hidden && visible == 0)
        {
            ThrowHelper.ThrowInvalidOperationException("At least one worksheet must stay visible.");
        }

        var before = CaptureOrder();
        var beforeSheets = CaptureSheetMap();
        _sheets.Remove(worksheet);
        _dependencies.ClearSheet(worksheet.Id);
        if (ReferenceEquals(_active, worksheet))
        {
            ActiveWorksheet = _sheets[0];
        }

        RememberSheets(before, beforeSheets);
        OnWorksheetChanged(worksheet);
        MarkModified();
    }

    /// <summary>Renames a worksheet.</summary>
    public void RenameWorksheet(KryptonSpreadsheetWorksheet worksheet, string name)
    {
        ThrowHelper.ThrowIfNull(worksheet);
        EnsureOwned(worksheet);
        var validated = ValidateSheetName(name, worksheet);
        if (string.Equals(worksheet.Name, validated, StringComparison.Ordinal))
        {
            return;
        }

        var before = CaptureOrder();
        var beforeSheets = CaptureSheetMap();
        worksheet.SetNameDirect(validated);
        RememberSheets(before, beforeSheets);
        OnWorksheetChanged(worksheet);
        MarkModified();
    }

    /// <summary>Moves a worksheet to a zero-based index.</summary>
    public void MoveWorksheet(KryptonSpreadsheetWorksheet worksheet, int index)
    {
        ThrowHelper.ThrowIfNull(worksheet);
        EnsureOwned(worksheet);
        if (index < 0 || index >= _sheets.Count)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(index));
        }

        var before = CaptureOrder();
        var beforeSheets = CaptureSheetMap();
        _sheets.Remove(worksheet);
        _sheets.Insert(index, worksheet);
        RememberSheets(before, beforeSheets);
        OnWorksheetChanged(worksheet);
        MarkModified();
    }

    /// <summary>Copies a worksheet and returns the copy.</summary>
    public KryptonSpreadsheetWorksheet CopyWorksheet(KryptonSpreadsheetWorksheet worksheet, string? name)
    {
        ThrowHelper.ThrowIfNull(worksheet);
        EnsureOwned(worksheet);
        var before = CaptureOrder();
        var beforeSheets = CaptureSheetMap();
        var copy = AddWorksheetCore(string.IsNullOrWhiteSpace(name) ? NextCopyName(worksheet.Name) : name!.Trim());
        var copyName = copy.Name;
        copy.RestoreMemento(worksheet.CaptureMemento());
        copy.SetNameDirect(copyName);
        RememberSheets(before, beforeSheets);
        OnWorksheetChanged(copy);
        MarkModified();
        return copy;
    }

    /// <summary>Defines or replaces a named range.</summary>
    public KryptonSpreadsheetNamedRange SetNamedRange(string name, KryptonSpreadsheetWorksheet worksheet, KryptonSpreadsheetRange range)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(name);
        ThrowHelper.ThrowIfNull(worksheet);
        EnsureOwned(worksheet);
        var existing = FindName(name);
        if (existing != null)
        {
            existing.Range = range;
            return existing;
        }

        var named = new KryptonSpreadsheetNamedRange(name.Trim(), worksheet.Name, range);
        _names.Add(named);
        MarkModified();
        return named;
    }

    /// <summary>Removes a named range.</summary>
    public bool RemoveNamedRange(string name)
    {
        var existing = FindName(name);
        if (existing == null)
        {
            return false;
        }

        _names.Remove(existing);
        MarkModified();
        return true;
    }

    /// <summary>Looks up a named range.</summary>
    public bool TryGetNamedRange(string name, out KryptonSpreadsheetNamedRange? named)
    {
        named = FindName(name);
        return named != null;
    }

    /// <summary>Finds a table by name on any sheet. The comparison is case-insensitive.</summary>
    public KryptonSpreadsheetTable? FindTable(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return null;
        }

        foreach (var sheet in _sheets)
        {
            var table = sheet.FindTable(name);
            if (table != null)
            {
                return table;
            }
        }

        return null;
    }

    /// <summary>Finds a worksheet by name. The comparison is case-insensitive.</summary>
    public KryptonSpreadsheetWorksheet? FindWorksheet(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return null;
        }

        foreach (var t in _sheets)
        {
            if (string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return t;
            }
        }

        return null;
    }

    /// <summary>Gets a value indicating that <see cref="BeginUpdate"/> is in effect.</summary>
    public bool IsUpdating => _updateDepth > 0;

    /// <summary>
    /// Starts a batch. Cell edits share one undo step, and formulas are recalculated when the matching <see cref="EndUpdate"/> runs.
    /// Calls nest. Each <see cref="BeginUpdate"/> needs its own <see cref="EndUpdate"/>.
    /// </summary>
    public void BeginUpdate()
    {
        if (_updateDepth == 0)
        {
            SuspendCalculation = true;
            _batch = new CellBatchCommand();
            _pendingRecalc = false;
        }

        _updateDepth++;
    }

    /// <summary>Ends a batch started by <see cref="BeginUpdate"/> and recalculates when this is the outer call.</summary>
    /// <exception cref="InvalidOperationException">Thrown when no batch is open.</exception>
    public void EndUpdate()
    {
        if (_updateDepth == 0)
        {
            ThrowHelper.ThrowInvalidOperationException("EndUpdate was called without BeginUpdate.");
        }

        _updateDepth--;
        if (_updateDepth > 0)
        {
            return;
        }

        var batch = _batch;
        _batch = null;
        var pending = _pendingRecalc;
        _pendingRecalc = false;
        SuspendCalculation = false;
        if (pending)
        {
            MarkFormulasDirty();
        }

        if (batch is { Count: > 0 } && !SuppressHistory && History.Limit > 0)
        {
            History.Remember(batch);
        }

        RecalculateIfAutomatic();
    }

    /// <summary>Recalculates every formula.</summary>
    public void Calculate()
    {
        MarkFormulasDirty();
        RecalculateDirty();
    }

    /// <summary>Clears <see cref="IsModified"/> after a successful save.</summary>
    public void AcceptChanges() => _modified = false;

    /// <summary>Loads a workbook from a file. The format is taken from the extension.</summary>
    public static KryptonSpreadsheetWorkbook Load(string path) => Load(path, null, CancellationToken.None);

    /// <summary>Loads a workbook from a file.</summary>
    public static KryptonSpreadsheetWorkbook Load(string path, KryptonSpreadsheetLoadOptions? options, CancellationToken cancellation) =>
        KryptonSpreadsheetFormats.Load(path, options, cancellation);

    /// <summary>Loads a workbook from a stream.</summary>
    public static KryptonSpreadsheetWorkbook Load(Stream stream, KryptonSpreadsheetFileFormat format) =>
        Load(stream, format, null, CancellationToken.None);

    /// <summary>Loads a workbook from a stream.</summary>
    public static KryptonSpreadsheetWorkbook Load(Stream stream, KryptonSpreadsheetFileFormat format, KryptonSpreadsheetLoadOptions? options, CancellationToken cancellation) =>
        KryptonSpreadsheetFormats.Load(stream, format, options, cancellation);

    /// <summary>Saves the workbook. The format is taken from the extension.</summary>
    public void Save(string path) => Save(path, null, CancellationToken.None);

    /// <summary>Saves the workbook.</summary>
    public void Save(string path, KryptonSpreadsheetSaveOptions? options, CancellationToken cancellation)
    {
        KryptonSpreadsheetFormats.Save(this, path, options, cancellation);
        AcceptChanges();
    }

    /// <summary>Saves the workbook to a stream.</summary>
    public void Save(Stream stream, KryptonSpreadsheetFileFormat format) => Save(stream, format, null, CancellationToken.None);

    /// <summary>Saves the workbook to a stream.</summary>
    public void Save(Stream stream, KryptonSpreadsheetFileFormat format, KryptonSpreadsheetSaveOptions? options, CancellationToken cancellation)
    {
        KryptonSpreadsheetFormats.Save(this, stream, format, options, cancellation);
        AcceptChanges();
    }

    internal int IndexOf(KryptonSpreadsheetWorksheet worksheet) => _sheets.IndexOf(worksheet);

    internal KryptonSpreadsheetWorksheet? FindWorksheet(int id)
    {
        foreach (var t in _sheets)
        {
            if (t.Id == id)
            {
                return t;
            }
        }

        return null;
    }

    internal void SetHidden(KryptonSpreadsheetWorksheet worksheet, bool hidden)
    {
        EnsureOwned(worksheet);
        if (hidden && !worksheet.Hidden)
        {
            var visible = 0;
            for (var i = 0; i < _sheets.Count; i++)
            {
                if (!_sheets[i].Hidden)
                {
                    visible++;
                }
            }

            if (visible <= 1)
            {
                ThrowHelper.ThrowInvalidOperationException("At least one worksheet must stay visible.");
            }
        }

        worksheet.Hidden = hidden;
        if (hidden && ReferenceEquals(_active, worksheet))
        {
            for (var i = 0; i < _sheets.Count; i++)
            {
                if (!_sheets[i].Hidden)
                {
                    ActiveWorksheet = _sheets[i];
                    break;
                }
            }
        }

        OnWorksheetChanged(worksheet);
        MarkModified();
    }

    internal void MarkModified() => _modified = true;

    internal void RecordEdit(KryptonSpreadsheetCommand command)
    {
        if (command == null || SuppressHistory || History.Limit == 0)
        {
            return;
        }

        if (_updateDepth > 0 && _batch != null)
        {
            _batch.Add(command);
            return;
        }

        History.Remember(command);
    }

    internal void NotePendingRecalc() => _pendingRecalc = true;

    internal void MarkFormulasDirty()
    {
        for (var i = 0; i < _sheets.Count; i++)
        {
            foreach (var pair in _sheets[i].EnumerateCells())
            {
                if (!string.IsNullOrEmpty(pair.Value.Formula))
                {
                    pair.Value.Dirty = true;
                }
            }
        }
    }

    private void MarkVolatileDirty()
    {
        for (var i = 0; i < _sheets.Count; i++)
        {
            foreach (var pair in _sheets[i].EnumerateCells())
            {
                if (pair.Value.Volatile && !string.IsNullOrEmpty(pair.Value.Formula))
                {
                    pair.Value.Dirty = true;
                }
            }
        }
    }

    internal void OnCellValueChanged(KryptonSpreadsheetWorksheet worksheet, KryptonSpreadsheetAddress address) =>
        CellValueChanged?.Invoke(this, new KryptonSpreadsheetCellEventArgs(worksheet, address));

    internal void OnCellFormulaChanged(KryptonSpreadsheetWorksheet worksheet, KryptonSpreadsheetAddress address) =>
        CellFormulaChanged?.Invoke(this, new KryptonSpreadsheetCellEventArgs(worksheet, address));

    internal void InvalidateFrom(int sheetId, int row, int column)
    {
        var pending = new HashSet<long>();
        var queue = new Queue<long>();
        _dependencies.CollectDependents(sheetId, row, column, pending);
        foreach (var item in pending)
        {
            queue.Enqueue(item);
        }

        var seen = new HashSet<long>();
        while (queue.Count > 0)
        {
            var key = queue.Dequeue();
            if (!seen.Add(key))
            {
                continue;
            }

            var ownerId = (int)(key >> 40);
            var ownerRow = (int)((key >> 14) & 0xFFFFF);
            var ownerColumn = (int)(key & 0x3FFF);
            var owner = FindWorksheet(ownerId);
            var data = owner?.TryGet(KryptonSpreadsheetAddress.FromKey(((long)ownerRow << 14) | (uint)ownerColumn));
            if (data != null)
            {
                data.Dirty = true;
            }

            var more = new HashSet<long>();
            _dependencies.CollectDependents(ownerId, ownerRow, ownerColumn, more);
            foreach (var next in more)
            {
                if (!seen.Contains(next))
                {
                    queue.Enqueue(next);
                }
            }
        }
    }

    internal void RecalculateIfAutomatic()
    {
        if (!SuspendCalculation && CalculationMode == KryptonSpreadsheetCalculationMode.Automatic)
        {
            RecalculateDirty();
        }
    }

    internal KryptonSpreadsheetValue EvaluateCell(KryptonSpreadsheetWorksheet sheet, KryptonSpreadsheetAddress address, SpreadsheetEvalContext? caller)
    {
        var data = sheet.TryGet(address);
        if (data == null)
        {
            return KryptonSpreadsheetValue.Empty;
        }

        if (string.IsNullOrEmpty(data.Formula) || data.Node == null)
        {
            return data.Value;
        }

        if (!data.Dirty)
        {
            return data.Cached;
        }

        var stack = caller?.Stack ?? new HashSet<long>();
        var key = SpreadsheetKeys.Cell(sheet.Id, address.Row, address.Column);
        if (!stack.Add(key))
        {
            data.Cached = KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Circular);
            data.Dirty = false;
            CalculationError?.Invoke(this, new KryptonSpreadsheetCalculationErrorEventArgs(sheet, address, KryptonSpreadsheetErrorKind.Circular));
            return data.Cached;
        }

        try
        {
            var depth = caller?.Depth ?? 0;
            if (depth >= KryptonSpreadsheetLimits.MaxFormulaDepth)
            {
                data.Cached = KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
                data.Dirty = false;
                return data.Cached;
            }

            sheet.ClearSpill(address);
            var context = new SpreadsheetEvalContext(this, sheet, address, stack) { Depth = depth };
            var lambda = data.Node.EvaluateLambda(context);
            SpreadsheetValueList list;
            if (lambda != null)
            {
                context.Lambda = lambda;
                list = SpreadsheetArray.Single(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Calc));
            }
            else
            {
                list = data.Node.EvaluateList(context);
            }

            _dependencies.Replace(key, context.Precedents);
            data.Volatile = context.Volatile;
            KryptonSpreadsheetValue result;
            if (list.Rows <= 1 && list.Columns <= 1)
            {
                result = list.Count == 0 ? KryptonSpreadsheetValue.Empty : list[0];
            }
            else if (!sheet.TryWriteSpill(address, list))
            {
                result = KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Spill);
            }
            else
            {
                result = list.Count == 0 ? KryptonSpreadsheetValue.Empty : list[0];
            }

            data.Cached = result;
            data.Dirty = false;
            if (result.IsError)
            {
                CalculationError?.Invoke(this, new KryptonSpreadsheetCalculationErrorEventArgs(sheet, address, result.Error));
            }

            return result;
        }
        finally
        {
            stack.Remove(key);
        }
    }

    internal void ReplacePackage(Dictionary<string, byte[]> parts, IList<string> preserved, IList<string> warnings)
    {
        PreservedPackage.Clear();
        foreach (var pair in parts)
        {
            PreservedPackage[pair.Key] = pair.Value;
        }

        _preservedParts.Clear();
        if (preserved != null)
        {
            _preservedParts.AddRange(preserved);
        }

        _loadWarnings.Clear();
        if (warnings != null)
        {
            _loadWarnings.AddRange(warnings);
        }
    }

    internal void RestoreSheets(List<int> order, Dictionary<int, SpreadsheetSheetMemento> sheets)
    {
        SuspendCalculation = true;
        SuppressHistory = true;
        try
        {
            var live = new Dictionary<int, KryptonSpreadsheetWorksheet>();
            for (var i = 0; i < _sheets.Count; i++)
            {
                live[_sheets[i].Id] = _sheets[i];
            }

            _sheets.Clear();
            for (var i = 0; i < order.Count; i++)
            {
                var id = order[i];
                if (!live.TryGetValue(id, out var sheet))
                {
                    var memento = sheets[id];
                    sheet = new KryptonSpreadsheetWorksheet(this, id, memento.Name);
                    if (id >= _nextSheetId)
                    {
                        _nextSheetId = id + 1;
                    }
                }

                if (sheets.TryGetValue(id, out var state))
                {
                    sheet.RestoreMemento(state);
                }

                _sheets.Add(sheet);
            }

            _active = _sheets[0];
        }
        finally
        {
            SuspendCalculation = false;
            SuppressHistory = false;
        }

        RecalculateIfAutomatic();
    }

    private void RecalculateDirty()
    {
        if (_calculating)
        {
            return;
        }

        _calculating = true;
        CalculationStarted?.Invoke(this, EventArgs.Empty);
        try
        {
            MarkVolatileDirty();
            for (var guard = 0; guard < 8; guard++)
            {
                var any = false;
                for (var i = 0; i < _sheets.Count; i++)
                {
                    var pending = new List<long>();
                    foreach (var pair in _sheets[i].EnumerateCells())
                    {
                        if (pair.Value.Dirty && !string.IsNullOrEmpty(pair.Value.Formula))
                        {
                            pending.Add(pair.Key);
                        }
                    }

                    foreach (var t in pending)
                    {
                        any = true;
                        EvaluateCell(_sheets[i], KryptonSpreadsheetAddress.FromKey(t), null);
                    }
                }

                if (!any)
                {
                    break;
                }
            }
        }
        finally
        {
            _calculating = false;
            CalculationCompleted?.Invoke(this, EventArgs.Empty);
        }
    }

    private KryptonSpreadsheetWorksheet AddWorksheetCore(string name)
    {
        var validated = ValidateSheetName(name, null);
        var sheet = new KryptonSpreadsheetWorksheet(this, _nextSheetId++, validated);
        _sheets.Add(sheet);
        return sheet;
    }

    private void RememberSheets(List<int> beforeOrder, Dictionary<int, SpreadsheetSheetMemento> beforeSheets)
    {
        if (SuppressHistory || History.Limit == 0)
        {
            return;
        }

        History.Remember(new WorkbookSheetsCommand(beforeOrder, CaptureOrder(), beforeSheets, CaptureSheetMap()));
    }

    private List<int> CaptureOrder()
    {
        var order = new List<int>(_sheets.Count);
        for (var i = 0; i < _sheets.Count; i++)
        {
            order.Add(_sheets[i].Id);
        }

        return order;
    }

    private Dictionary<int, SpreadsheetSheetMemento> CaptureSheetMap()
    {
        var map = new Dictionary<int, SpreadsheetSheetMemento>();
        for (var i = 0; i < _sheets.Count; i++)
        {
            map[_sheets[i].Id] = _sheets[i].CaptureMemento();
        }

        return map;
    }

    private void OnWorksheetChanged(KryptonSpreadsheetWorksheet worksheet) =>
        WorksheetChanged?.Invoke(this, new KryptonSpreadsheetWorksheetEventArgs(worksheet));

    private void EnsureOwned(KryptonSpreadsheetWorksheet worksheet)
    {
        if (!_sheets.Contains(worksheet))
        {
            ThrowHelper.ThrowArgumentException("The worksheet belongs to another workbook.", nameof(worksheet));
        }
    }

    private KryptonSpreadsheetNamedRange? FindName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        for (var i = 0; i < _names.Count; i++)
        {
            if (string.Equals(_names[i].Name, name.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return _names[i];
            }
        }

        return null;
    }

    private string ValidateSheetName(string name, KryptonSpreadsheetWorksheet? ignore)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(name);
        var trimmed = name.Trim();
        if (trimmed.Length > KryptonSpreadsheetLimits.MaxSheetNameLength)
        {
            ThrowHelper.ThrowArgumentException("A worksheet name cannot be longer than 31 characters.", nameof(name));
        }

        if (trimmed[0] == '\'' || trimmed[trimmed.Length - 1] == '\'')
        {
            ThrowHelper.ThrowArgumentException("A worksheet name cannot start or end with a single quote.", nameof(name));
        }

        if (string.Equals(trimmed, "History", StringComparison.OrdinalIgnoreCase))
        {
            ThrowHelper.ThrowArgumentException("History is a reserved worksheet name.", nameof(name));
        }

        for (var i = 0; i < trimmed.Length; i++)
        {
            var ch = trimmed[i];
            if (ch == ':' || ch == '\\' || ch == '/' || ch == '?' || ch == '*' || ch == '[' || ch == ']')
            {
                ThrowHelper.ThrowArgumentException("A worksheet name cannot contain : \\ / ? * [ or ].", nameof(name));
            }
        }

        for (var i = 0; i < _sheets.Count; i++)
        {
            if (!ReferenceEquals(_sheets[i], ignore) && string.Equals(_sheets[i].Name, trimmed, StringComparison.OrdinalIgnoreCase))
            {
                ThrowHelper.ThrowArgumentException("A worksheet with that name already exists.", nameof(name));
            }
        }

        return trimmed;
    }

    private string NextSheetName()
    {
        for (var i = 1; i < 10000; i++)
        {
            var candidate = "Sheet" + i.ToString(CultureInfo.InvariantCulture);
            if (FindWorksheet(candidate) == null)
            {
                return candidate;
            }
        }

        return "Sheet";
    }

    private string NextCopyName(string name)
    {
        for (var i = 2; i < 10000; i++)
        {
            var candidate = name + " (" + i.ToString(CultureInfo.InvariantCulture) + ")";
            if (candidate.Length > KryptonSpreadsheetLimits.MaxSheetNameLength)
            {
                candidate = candidate.Substring(0, KryptonSpreadsheetLimits.MaxSheetNameLength);
            }

            if (FindWorksheet(candidate) == null)
            {
                return candidate;
            }
        }

        return name;
    }
}
