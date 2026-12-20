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
/// A view of one cell. The object is not stored. Empty cells are not allocated until a value, formula, or style is written.
/// </summary>
public sealed class KryptonSpreadsheetCell
{
    private readonly KryptonSpreadsheetWorksheet _worksheet;
    private readonly KryptonSpreadsheetAddress _address;

    internal KryptonSpreadsheetCell(KryptonSpreadsheetWorksheet worksheet, KryptonSpreadsheetAddress address)
    {
        _worksheet = worksheet;
        _address = address;
    }

    /// <summary>Gets the worksheet that owns the cell.</summary>
    public KryptonSpreadsheetWorksheet Worksheet => _worksheet;

    /// <summary>Gets the address.</summary>
    public KryptonSpreadsheetAddress Address => _address;

    /// <summary>
    /// Gets the calculated value, or sets a literal value and clears any formula.
    /// Integers and decimals are stored as <see cref="double"/>.
    /// </summary>
    public KryptonSpreadsheetValue Value
    {
        get => _worksheet.GetValue(_address);
        set => _worksheet.SetValue(_address, value);
    }

    /// <summary>
    /// Gets the formula including the leading <c>=</c>, or sets one.
    /// Null or empty clears the formula and leaves the current calculated value as a literal.
    /// </summary>
    public string? Formula
    {
        get => _worksheet.GetFormula(_address);
        set => _worksheet.SetFormula(_address, value);
    }

    /// <summary>Gets or sets a copy of the cell style. The setter interns an equal style.</summary>
    public KryptonSpreadsheetStyle Style
    {
        get => _worksheet.GetStyle(_address).Clone();
        set => _worksheet.SetStyle(_address, value);
    }

    /// <summary>Gets the formatted display text. Formatting does not change <see cref="Value"/>.</summary>
    public string DisplayText => _worksheet.GetDisplayText(_address);
}

internal sealed class SpreadsheetCellData
{
    public KryptonSpreadsheetValue Value;
    public string? Formula;
    public FormulaNode? Node;
    public KryptonSpreadsheetValue Cached;
    public bool Dirty = true;
    public int StyleIndex;
    public int SpillOwnerRow;
    public int SpillOwnerColumn;
    public int SpillRows;
    public int SpillColumns;
    public bool Volatile;

    public bool IsSpillCell => SpillOwnerRow > 0 && SpillOwnerColumn > 0;
}

internal sealed class SpreadsheetRowInfo
{
    public int Height;
    public bool Hidden;
    public bool FilterHidden;
}

internal sealed class SpreadsheetColumnInfo
{
    public int Width;
    public bool Hidden;
}

internal sealed class SpreadsheetCellMemento
{
    public long Key;
    public KryptonSpreadsheetValue Value;
    public string? Formula;
    public int StyleIndex;
}

internal sealed class SpreadsheetSheetMemento
{
    public int Id;
    public string Name;
    public bool Hidden;
    public int FreezeRows;
    public int FreezeColumns;
    public int DefaultColumnWidth;
    public int DefaultRowHeight;
    public bool IsProtected;
    public List<SpreadsheetCellMemento> Cells = new List<SpreadsheetCellMemento>();
    public Dictionary<int, SpreadsheetRowInfo> Rows = new Dictionary<int, SpreadsheetRowInfo>();
    public Dictionary<int, SpreadsheetColumnInfo> Columns = new Dictionary<int, SpreadsheetColumnInfo>();
    public List<KryptonSpreadsheetRange> Merges = new List<KryptonSpreadsheetRange>();
    public List<KryptonSpreadsheetColumnFilter> Filters = new List<KryptonSpreadsheetColumnFilter>();
    public List<KryptonSpreadsheetChartDefinition> Charts = new List<KryptonSpreadsheetChartDefinition>();
    public List<KryptonSpreadsheetTable> Tables = new List<KryptonSpreadsheetTable>();
}

/// <summary>One column filter. Matching rows stay visible. The first used row is treated as a header and is not hidden.</summary>
public sealed class KryptonSpreadsheetColumnFilter
{
    /// <summary>Creates a filter.</summary>
    public KryptonSpreadsheetColumnFilter(int column, KryptonSpreadsheetFilterOperator op, string criteria)
    {
        if (column < 1 || column > KryptonSpreadsheetLimits.MaxColumn)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(column));
        }

        Column = column;
        Operator = op;
        Criteria = criteria ?? string.Empty;
    }

    /// <summary>Gets the one-based column.</summary>
    public int Column { get; }

    /// <summary>Gets the comparison.</summary>
    public KryptonSpreadsheetFilterOperator Operator { get; }

    /// <summary>Gets the criteria text.</summary>
    public string Criteria { get; }
}

/// <summary>
/// One worksheet. Cells are stored sparsely. The sheet does not allocate a cell for every address in the grid.
/// </summary>
public sealed class KryptonSpreadsheetWorksheet
{
    private readonly Dictionary<long, SpreadsheetCellData> _cells = new Dictionary<long, SpreadsheetCellData>();
    private readonly Dictionary<int, SpreadsheetRowInfo> _rows = new Dictionary<int, SpreadsheetRowInfo>();
    private readonly Dictionary<int, SpreadsheetColumnInfo> _columns = new Dictionary<int, SpreadsheetColumnInfo>();
    private readonly List<KryptonSpreadsheetRange> _merges = new List<KryptonSpreadsheetRange>();
    private readonly List<KryptonSpreadsheetColumnFilter> _filters = new List<KryptonSpreadsheetColumnFilter>();
    private readonly List<KryptonSpreadsheetChartDefinition> _charts = new List<KryptonSpreadsheetChartDefinition>();
    private readonly List<(string Id, string Type, string Target)> _extraRelationships = new List<(string, string, string)>();
    private readonly List<KryptonSpreadsheetTable> _tables = new List<KryptonSpreadsheetTable>();
    private string _name;

    internal KryptonSpreadsheetWorksheet(KryptonSpreadsheetWorkbook workbook, int id, string name)
    {
        Workbook = workbook;
        Id = id;
        _name = name;
        DefaultColumnWidth = workbook.DefaultColumnWidth;
        DefaultRowHeight = workbook.DefaultRowHeight;
    }

    /// <summary>Gets the workbook.</summary>
    public KryptonSpreadsheetWorkbook Workbook { get; }

    /// <summary>Gets the stable sheet id. It does not change when the sheet is reordered.</summary>
    public int Id { get; }

    /// <summary>Gets or sets the sheet name. Invalid and duplicate names throw <see cref="ArgumentException"/>.</summary>
    public string Name
    {
        get => _name;
        set => Workbook.RenameWorksheet(this, value);
    }

    /// <summary>Gets the zero-based position in <see cref="KryptonSpreadsheetWorkbook.Worksheets"/>.</summary>
    public int Index => Workbook.IndexOf(this);

    /// <summary>Gets or sets a value indicating that the sheet tab is hidden. At least one sheet must stay visible.</summary>
    public bool IsHidden
    {
        get => Hidden;
        set => Workbook.SetHidden(this, value);
    }

    /// <summary>Gets or sets a value indicating that protection metadata is set. This release does not enforce a password.</summary>
    public bool IsProtected { get; set; }

    /// <summary>Gets or sets the default column width in pixels.</summary>
    public int DefaultColumnWidth { get; set; }

    /// <summary>Gets or sets the default row height in pixels.</summary>
    public int DefaultRowHeight { get; set; }

    /// <summary>Gets the number of frozen rows. Zero means the freeze is off.</summary>
    public int FreezeRows { get; private set; }

    /// <summary>Gets the number of frozen columns.</summary>
    public int FreezeColumns { get; private set; }

    /// <summary>Gets the merged ranges.</summary>
    public IReadOnlyList<KryptonSpreadsheetRange> MergedRanges => _merges;

    /// <summary>Gets the tables on this sheet.</summary>
    public IReadOnlyList<KryptonSpreadsheetTable> Tables => _tables;

    /// <summary>Gets the active column filters.</summary>
    public IReadOnlyList<KryptonSpreadsheetColumnFilter> Filters => _filters;

    /// <summary>Gets chart placeholders. The control does not draw them.</summary>
    public IList<KryptonSpreadsheetChartDefinition> Charts => _charts;

    /// <summary>Gets the number of populated cells.</summary>
    public int PopulatedCellCount => _cells.Count;

    internal bool Hidden { get; set; }

    internal IList<(string Id, string Type, string Target)> ExtraRelationships => _extraRelationships;

    /// <summary>Gets a cell view. Reading an empty cell does not store one.</summary>
    public KryptonSpreadsheetCell this[int row, int column] => this[new KryptonSpreadsheetAddress(column, row)];

    /// <summary>Gets a cell view from an A1 address.</summary>
    public KryptonSpreadsheetCell this[string address] => this[KryptonSpreadsheetAddress.Parse(address)];

    /// <summary>Gets a cell view.</summary>
    public KryptonSpreadsheetCell this[KryptonSpreadsheetAddress address] => new KryptonSpreadsheetCell(this, address);

    /// <summary>Gets the calculated value.</summary>
    public KryptonSpreadsheetValue GetValue(KryptonSpreadsheetAddress address)
    {
        var data = TryGet(address);
        if (data == null)
        {
            return KryptonSpreadsheetValue.Empty;
        }

        if (!string.IsNullOrEmpty(data.Formula))
        {
            if (data.Dirty && Workbook.CalculationMode == KryptonSpreadsheetCalculationMode.Automatic)
            {
                return Workbook.EvaluateCell(this, address, null);
            }

            return data.Dirty ? KryptonSpreadsheetValue.Empty : data.Cached;
        }

        return data.Value;
    }

    /// <summary>Sets a literal value and clears a formula.</summary>
    public void SetValue(KryptonSpreadsheetAddress address, KryptonSpreadsheetValue value) =>
        ChangeCell(address, () => SetValueCore(address, value));

    /// <summary>Sets a literal from a CLR object.</summary>
    public void SetValue(KryptonSpreadsheetAddress address, object value) =>
        SetValue(address, KryptonSpreadsheetValue.FromObject(value));

    /// <summary>Gets the formula with a leading <c>=</c>, or an empty string.</summary>
    public string GetFormula(KryptonSpreadsheetAddress address)
    {
        var data = TryGet(address);
        return data == null || string.IsNullOrEmpty(data.Formula) ? string.Empty : "=" + data.Formula;
    }

    /// <summary>Sets or clears a formula.</summary>
    public void SetFormula(KryptonSpreadsheetAddress address, string? formula)
    {
        if (string.IsNullOrWhiteSpace(formula))
        {
            var current = GetValue(address);
            SetValue(address, current);
            return;
        }

        ChangeCell(address, () => SetFormulaCore(address, formula));
    }

    /// <summary>Gets the interned style. The caller must clone before editing.</summary>
    public KryptonSpreadsheetStyle GetStyle(KryptonSpreadsheetAddress address)
    {
        var data = TryGet(address);
        return Workbook.Styles[data?.StyleIndex ?? 0];
    }

    /// <summary>Applies a style. Equal styles share one table entry.</summary>
    public void SetStyle(KryptonSpreadsheetAddress address, KryptonSpreadsheetStyle? style) =>
        ChangeCell(address, () => SetStyleCore(address, style));

    /// <summary>
    /// Fills <paramref name="destination"/> from <paramref name="source"/>. The destination must contain the source.
    /// A straight run of numbers, dates, or text ending in a number continues as a series. Other cells are tiled.
    /// Formulas are adjusted for the new cell. The fill is one undo step. At most 100,000 destination cells are written.
    /// </summary>
    public void Fill(KryptonSpreadsheetRange source, KryptonSpreadsheetRange destination) =>
        KryptonSpreadsheetFill.Apply(this, source, destination);

    /// <summary>Gets formatted text for the calculated value.</summary>
    public string GetDisplayText(KryptonSpreadsheetAddress address)
    {
        var value = GetValue(address);
        var style = GetStyle(address);
        var format = style.NumberFormat ?? KryptonSpreadsheetNumberFormat.General;
        return format.FormatValue(value, Workbook.Culture);
    }

    /// <summary>Gets the row height in pixels.</summary>
    public int GetRowHeight(int row) => _rows.TryGetValue(row, out var info) && info.Height > 0 ? info.Height : DefaultRowHeight;

    /// <summary>Gets the column width in pixels.</summary>
    public int GetColumnWidth(int column) => _columns.TryGetValue(column, out var info) && info.Width > 0 ? info.Width : DefaultColumnWidth;

    /// <summary>Gets a value indicating that the row is hidden by the user or by a filter.</summary>
    public bool IsRowHidden(int row) => _rows.TryGetValue(row, out var info) && (info.Hidden || info.FilterHidden);

    /// <summary>Gets a value indicating that the column is hidden.</summary>
    public bool IsColumnHidden(int column) => _columns.TryGetValue(column, out var info) && info.Hidden;

    /// <summary>Sets the row height in pixels.</summary>
    public void SetRowHeight(int row, int height)
    {
        var before = GetRowHeight(row);
        var after = height < 1 ? 1 : height;
        if (before == after)
        {
            return;
        }

        SetRowHeightDirect(row, after);
        Workbook.RecordEdit(new AxisSizeCommand(Id, true, row, before, after));
    }

    /// <summary>Sets the column width in pixels.</summary>
    public void SetColumnWidth(int column, int width)
    {
        var before = GetColumnWidth(column);
        var after = width < 1 ? 1 : width;
        if (before == after)
        {
            return;
        }

        SetColumnWidthDirect(column, after);
        Workbook.RecordEdit(new AxisSizeCommand(Id, false, column, before, after));
    }

    /// <summary>Sets the row height without recording history. Used while a header is dragged and when a resize is undone.</summary>
    internal void SetRowHeightDirect(int row, int height)
    {
        Row(row).Height = height < 1 ? 1 : height;
        Workbook.MarkModified();
    }

    /// <summary>Sets the column width without recording history. Used while a header is dragged and when a resize is undone.</summary>
    internal void SetColumnWidthDirect(int column, int width)
    {
        Column(column).Width = width < 1 ? 1 : width;
        Workbook.MarkModified();
    }

    /// <summary>Hides or shows a row. This is independent of the filter.</summary>
    public void SetRowHidden(int row, bool hidden)
    {
        Row(row).Hidden = hidden;
        Workbook.MarkModified();
    }

    /// <summary>Hides or shows a column.</summary>
    public void SetColumnHidden(int column, bool hidden)
    {
        Column(column).Hidden = hidden;
        Workbook.MarkModified();
    }

    /// <summary>Freezes the top rows and left columns. Zero clears that axis.</summary>
    public void FreezePanes(int rows, int columns)
    {
        if (rows < 0 || columns < 0)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(rows));
        }

        FreezeRows = rows;
        FreezeColumns = columns;
        Workbook.MarkModified();
    }

    /// <summary>Gets the smallest rectangle that contains every populated cell. Returns false when the sheet is empty.</summary>
    public bool TryGetUsedRange(out KryptonSpreadsheetRange range)
    {
        range = default;
        if (_cells.Count == 0)
        {
            return false;
        }

        var top = int.MaxValue;
        var left = int.MaxValue;
        var bottom = 0;
        var right = 0;
        foreach (var key in _cells.Keys)
        {
            var address = KryptonSpreadsheetAddress.FromKey(key);
            if (address.Row < top) top = address.Row;
            if (address.Row > bottom) bottom = address.Row;
            if (address.Column < left) left = address.Column;
            if (address.Column > right) right = address.Column;
        }

        range = new KryptonSpreadsheetRange(new KryptonSpreadsheetAddress(left, top), new KryptonSpreadsheetAddress(right, bottom));
        return true;
    }

    /// <summary>Clears values, formulas, and styles in the range. Cells outside the range are left alone.</summary>
    public void Clear(KryptonSpreadsheetRange range) => Clear(range, KryptonSpreadsheetPasteMode.All);

    /// <summary>Clears the selected parts of each populated cell in the range.</summary>
    public void Clear(KryptonSpreadsheetRange range, KryptonSpreadsheetPasteMode mode)
    {
        var before = CaptureMemento();
        ClearCore(range, mode);
        RememberStructure(before);
    }

    /// <summary>Copies a range to a destination corner.</summary>
    public void CopyRange(KryptonSpreadsheetRange source, KryptonSpreadsheetAddress destination, KryptonSpreadsheetPasteMode mode)
    {
        var before = CaptureMemento();
        CopyRangeCore(source, destination, mode, true);
        RememberStructure(before);
    }

    /// <summary>Moves a range to a destination corner.</summary>
    public void MoveRange(KryptonSpreadsheetRange source, KryptonSpreadsheetAddress destination)
    {
        var before = CaptureMemento();
        CopyRangeCore(source, destination, KryptonSpreadsheetPasteMode.All, true);
        ClearCore(source, KryptonSpreadsheetPasteMode.All);
        RememberStructure(before);
    }

    /// <summary>Inserts rows and shifts references at or below <paramref name="row"/>.</summary>
    public void InsertRows(int row, int count) => Shift(true, row, count, false);

    /// <summary>Deletes rows. References to the deleted rows become <c>#REF!</c>.</summary>
    public void DeleteRows(int row, int count) => Shift(true, row, count, true);

    /// <summary>Inserts columns and shifts references at or to the right of <paramref name="column"/>.</summary>
    public void InsertColumns(int column, int count) => Shift(false, column, count, false);

    /// <summary>Deletes columns.</summary>
    public void DeleteColumns(int column, int count) => Shift(false, column, count, true);

    /// <summary>
    /// Adds a table. When <paramref name="hasHeaders"/> is true, column names are read from the first row.
    /// </summary>
    public KryptonSpreadsheetTable AddTable(string name, KryptonSpreadsheetRange range, bool hasHeaders = true, bool hasTotals = false)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(name);
        if (Workbook.FindTable(name) != null)
        {
            ThrowHelper.ThrowArgumentException("A table with that name already exists.", nameof(name));
        }

        var table = new KryptonSpreadsheetTable(this, name.Trim(), range, hasHeaders, hasTotals);
        table.RefreshColumnNames();
        _tables.Add(table);
        Workbook.MarkModified();
        Workbook.MarkFormulasDirty();
        Workbook.RecalculateIfAutomatic();
        return table;
    }

    /// <summary>Renames a table. Structured references keep the old name until the formulas are edited.</summary>
    public void RenameTable(string name, string newName)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(newName);
        var table = FindTable(name);
        if (table == null)
        {
            ThrowHelper.ThrowArgumentException("The table was not found.", nameof(name));
        }

        if (Workbook.FindTable(newName) != null && !string.Equals(name, newName, StringComparison.OrdinalIgnoreCase))
        {
            ThrowHelper.ThrowArgumentException("A table with that name already exists.", nameof(newName));
        }

        table!.Name = newName.Trim();
        Workbook.MarkModified();
    }

    /// <summary>Changes the table rectangle and refreshes column names from the header row.</summary>
    public void ResizeTable(string name, KryptonSpreadsheetRange range)
    {
        var table = FindTable(name);
        if (table == null)
        {
            ThrowHelper.ThrowArgumentException("The table was not found.", nameof(name));
        }

        table!.Range = range;
        table.RefreshColumnNames();
        Workbook.MarkModified();
        Workbook.MarkFormulasDirty();
        Workbook.RecalculateIfAutomatic();
    }

    /// <summary>Removes a table. Formulas that used the name then return <c>#NAME?</c> or <c>#REF!</c>.</summary>
    public bool RemoveTable(string name)
    {
        var table = FindTable(name);
        if (table == null)
        {
            return false;
        }

        _tables.Remove(table);
        Workbook.MarkModified();
        Workbook.MarkFormulasDirty();
        Workbook.RecalculateIfAutomatic();
        return true;
    }

    /// <summary>Finds a table on this sheet.</summary>
    public KryptonSpreadsheetTable? FindTable(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return null;
        }

        foreach (var table in _tables)
        {
            if (string.Equals(table.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return table;
            }
        }

        return null;
    }

    /// <summary>Adds a merged range. Existing merges that overlap are replaced.</summary>
    public void Merge(KryptonSpreadsheetRange range)
    {
        Unmerge(range);
        _merges.Add(range);
        Workbook.MarkModified();
    }

    /// <summary>Removes merges that intersect the range.</summary>
    public void Unmerge(KryptonSpreadsheetRange range)
    {
        _merges.RemoveAll(item => Intersects(item, range));
        Workbook.MarkModified();
    }

    /// <summary>
    /// Sorts rows inside <paramref name="range"/> by <paramref name="column"/>.
    /// Cells outside the range are not rewritten.
    /// </summary>
    public void Sort(KryptonSpreadsheetRange range, int column, KryptonSpreadsheetSortDirection direction)
    {
        if (column < range.Left || column > range.Right)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(column));
        }

        var before = CaptureMemento();
        var width = range.ColumnCount;
        var rows = new List<KeyValuePair<int, SpreadsheetCellData[]>>(range.RowCount);
        for (var row = range.Top; row <= range.Bottom; row++)
        {
            var line = new SpreadsheetCellData?[width];
            for (var offset = 0; offset < width; offset++)
            {
                var address = new KryptonSpreadsheetAddress(range.Left + offset, row);
                var data = CloneData(TryGet(address));
                if (data != null && !string.IsNullOrEmpty(data.Formula) && data.Dirty)
                {
                    data.Cached = GetValue(address);
                }

                line[offset] = data;
            }

            rows.Add(new KeyValuePair<int, SpreadsheetCellData[]>(row, line!));
            
        }

        var keyOffset = column - range.Left;
        rows.Sort((left, right) =>
        {
            var order = CompareSort(ValueOf(left.Value[keyOffset]), ValueOf(right.Value[keyOffset]));
            return direction == KryptonSpreadsheetSortDirection.Ascending ? order : -order;
        });

        for (var rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            var destinationRow = range.Top + rowIndex;
            var rowDelta = destinationRow - rows[rowIndex].Key;
            for (var columnOffset = 0; columnOffset < width; columnOffset++)
            {
                var address = new KryptonSpreadsheetAddress(range.Left + columnOffset, destinationRow);
                var data = rows[rowIndex].Value[columnOffset];
                if (data == null)
                {
                    Remove(address);
                    continue;
                }

                if (!string.IsNullOrEmpty(data.Formula) && rowDelta != 0)
                {
                    data.Formula = Strip(SpreadsheetFormulaEngine.Adjust(data.Formula, 0, rowDelta));
                    SpreadsheetFormulaEngine.TryParse(data.Formula, out data.Node);
                    data.Dirty = true;
                }

                _cells[address.Key] = data;
            }
        }

        Workbook.RecalculateIfAutomatic();
        Workbook.MarkModified();
        RememberStructure(before);
    }

    /// <summary>Filters the used rows below the header. Previous filter-hidden rows are cleared first.</summary>
    public void ApplyFilter(KryptonSpreadsheetColumnFilter filter)
    {
        ThrowHelper.ThrowIfNull(filter);
        _filters.RemoveAll(item => item.Column == filter.Column);
        _filters.Add(filter);
        RebuildFilter();
        Workbook.MarkModified();
    }

    /// <summary>Removes every column filter and shows rows that were hidden only by the filter.</summary>
    public void ClearFilter()
    {
        _filters.Clear();
        foreach (var row in _rows.Values)
        {
            row.FilterHidden = false;
        }

        Workbook.MarkModified();
    }

    /// <summary>Finds the next cell whose value or formula contains <paramref name="text"/>.</summary>
    public bool TryFind(string text, KryptonSpreadsheetAddress start, bool matchCase, bool searchFormulas, bool searchValues, out KryptonSpreadsheetAddress found)
    {
        found = default;
        if (string.IsNullOrEmpty(text) || _cells.Count == 0)
        {
            return false;
        }

        var comparison = matchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
        var ordered = OrderedKeys();
        var startIndex = 0;
        for (var i = 0; i < ordered.Count; i++)
        {
            if (ordered[i] == start.Key)
            {
                startIndex = i + 1;
                break;
            }
        }

        for (var pass = 0; pass < ordered.Count; pass++)
        {
            var key = ordered[(startIndex + pass) % ordered.Count];
            var data = _cells[key];
            var haystack = string.Empty;
            if (searchFormulas && !string.IsNullOrEmpty(data.Formula))
            {
                haystack = "=" + data.Formula;
            }
            else if (searchValues)
            {
                haystack = GetDisplayText(KryptonSpreadsheetAddress.FromKey(key));
            }

            if (haystack.IndexOf(text, comparison) >= 0)
            {
                found = KryptonSpreadsheetAddress.FromKey(key);
                return true;
            }
        }

        return false;
    }

    /// <summary>Replaces text in values or formulas. Returns the number of cells changed.</summary>
    public int Replace(string find, string replace, bool matchCase, bool formulas, bool values)
    {
        if (string.IsNullOrEmpty(find))
        {
            return 0;
        }

        var before = CaptureMemento();
        var comparison = matchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
        var count = 0;
        foreach (var pair in _cells.ToArray())
        {
            var address = KryptonSpreadsheetAddress.FromKey(pair.Key);
            var data = pair.Value;
            if (formulas && !string.IsNullOrEmpty(data.Formula))
            {
                var source = "=" + data.Formula;
                var updated = ReplaceText(source, find, replace ?? string.Empty, comparison);
                if (!string.Equals(source, updated, StringComparison.Ordinal))
                {
                    SetFormulaCore(address, updated);
                    count++;
                }
            }
            else if (values && data.Value.Kind == KryptonSpreadsheetValueKind.Text)
            {
                var updated = ReplaceText(data.Value.Text, find, replace ?? string.Empty, comparison);
                if (!string.Equals(data.Value.Text, updated, StringComparison.Ordinal))
                {
                    SetValueCore(address, KryptonSpreadsheetValue.FromText(updated));
                    count++;
                }
            }
        }

        if (count > 0)
        {
            RememberStructure(before);
        }

        return count;
    }

    internal SpreadsheetCellData? TryGet(KryptonSpreadsheetAddress address)
    {
        _cells.TryGetValue(address.Key, out var data);
        return data;
    }

    internal IEnumerable<KeyValuePair<long, SpreadsheetCellData>> EnumerateCells() => _cells;

    internal void SetValueCore(KryptonSpreadsheetAddress address, KryptonSpreadsheetValue value)
    {
        RejectSpillEdit(address);
        ClearSpill(address);
        var data = GetOrCreate(address);
        var hadFormula = !string.IsNullOrEmpty(data.Formula);
        data.Formula = null;
        data.Node = null;
        data.Value = value;
        data.Cached = value;
        data.Dirty = false;
        Workbook.Dependencies.Clear(SpreadsheetKeys.Cell(Id, address.Row, address.Column));
        if (Workbook.IsUpdating)
        {
            Workbook.NotePendingRecalc();
        }
        else
        {
            Workbook.InvalidateFrom(Id, address.Row, address.Column);
        }

        Workbook.MarkModified();
        Workbook.OnCellValueChanged(this, address);
        if (hadFormula)
        {
            Workbook.OnCellFormulaChanged(this, address);
        }

        if (!Workbook.IsUpdating)
        {
            Workbook.RecalculateIfAutomatic();
        }
    }

    internal void SetFormulaCore(KryptonSpreadsheetAddress address, string? formula)
    {
        RejectSpillEdit(address);
        ClearSpill(address);
        var source = (formula ?? string.Empty).Trim();
        if (source.StartsWith("=", StringComparison.Ordinal))
        {
            source = source.Substring(1);
        }

        SpreadsheetFormulaEngine.TryParse(source, out var node);
        var data = GetOrCreate(address);
        data.Formula = source;
        data.Node = node;
        data.Value = KryptonSpreadsheetValue.Empty;
        data.Dirty = true;
        data.Cached = KryptonSpreadsheetValue.Empty;
        if (Workbook.IsUpdating)
        {
            Workbook.NotePendingRecalc();
        }
        else
        {
            Workbook.InvalidateFrom(Id, address.Row, address.Column);
        }

        Workbook.MarkModified();
        Workbook.OnCellFormulaChanged(this, address);
        if (!Workbook.IsUpdating)
        {
            Workbook.RecalculateIfAutomatic();
        }
    }

    internal void SetStyleCore(KryptonSpreadsheetAddress address, KryptonSpreadsheetStyle? style)
    {
        var data = GetOrCreate(address);
        data.StyleIndex = Workbook.Styles.Intern(style);
        if (IsEmptyData(data))
        {
            _cells.Remove(address.Key);
        }

        Workbook.MarkModified();
    }

    internal void RestoreCell(SpreadsheetCellMemento memento)
    {
        var address = KryptonSpreadsheetAddress.FromKey(memento.Key);
        if (string.IsNullOrEmpty(memento.Formula) && memento.Value.IsEmpty && memento.StyleIndex == 0)
        {
            _cells.Remove(memento.Key);
            Workbook.Dependencies.Clear(SpreadsheetKeys.Cell(Id, address.Row, address.Column));
        }
        else if (string.IsNullOrEmpty(memento.Formula))
        {
            SetValueCore(address, memento.Value);
            if (memento.StyleIndex != 0)
            {
                GetOrCreate(address).StyleIndex = memento.StyleIndex;
            }
        }
        else
        {
            SetFormulaCore(address, memento.Formula);
            GetOrCreate(address).StyleIndex = memento.StyleIndex;
        }
    }

    internal SpreadsheetSheetMemento CaptureMemento()
    {
        var memento = new SpreadsheetSheetMemento
        {
            Id = Id,
            Name = _name,
            Hidden = Hidden,
            FreezeRows = FreezeRows,
            FreezeColumns = FreezeColumns,
            DefaultColumnWidth = DefaultColumnWidth,
            DefaultRowHeight = DefaultRowHeight,
            IsProtected = IsProtected
        };
        foreach (var pair in _cells)
        {
            memento.Cells.Add(new SpreadsheetCellMemento
            {
                Key = pair.Key,
                Value = pair.Value.Value,
                Formula = pair.Value.Formula,
                StyleIndex = pair.Value.StyleIndex
            });
        }

        foreach (var pair in _rows)
        {
            memento.Rows[pair.Key] = new SpreadsheetRowInfo { Height = pair.Value.Height, Hidden = pair.Value.Hidden, FilterHidden = pair.Value.FilterHidden };
        }

        foreach (var pair in _columns)
        {
            memento.Columns[pair.Key] = new SpreadsheetColumnInfo { Width = pair.Value.Width, Hidden = pair.Value.Hidden };
        }

        memento.Merges.AddRange(_merges);
        memento.Filters.AddRange(_filters);
        memento.Charts.AddRange(_charts);
        foreach (var table in _tables)
        {
            memento.Tables.Add(table.Clone(this));
        }

        return memento;
    }

    internal void RestoreMemento(SpreadsheetSheetMemento memento)
    {
        _cells.Clear();
        _rows.Clear();
        _columns.Clear();
        _merges.Clear();
        _filters.Clear();
        _charts.Clear();
        _tables.Clear();
        Workbook.Dependencies.ClearSheet(Id);
        _name = memento.Name;
        Hidden = memento.Hidden;
        FreezeRows = memento.FreezeRows;
        FreezeColumns = memento.FreezeColumns;
        DefaultColumnWidth = memento.DefaultColumnWidth;
        DefaultRowHeight = memento.DefaultRowHeight;
        IsProtected = memento.IsProtected;
        _merges.AddRange(memento.Merges);
        _filters.AddRange(memento.Filters);
        _charts.AddRange(memento.Charts);
        foreach (var table in memento.Tables)
        {
            _tables.Add(table.Clone(this));
        }
        foreach (var pair in memento.Rows)
        {
            _rows[pair.Key] = pair.Value;
        }

        foreach (var pair in memento.Columns)
        {
            _columns[pair.Key] = pair.Value;
        }

        Workbook.SuspendCalculation = true;
        try
        {
            for (var i = 0; i < memento.Cells.Count; i++)
            {
                var cell = memento.Cells[i];
                var address = KryptonSpreadsheetAddress.FromKey(cell.Key);
                if (!string.IsNullOrEmpty(cell.Formula))
                {
                    SetFormulaCore(address, cell.Formula);
                }
                else
                {
                    SetValueCore(address, cell.Value);
                }

                if (_cells.TryGetValue(cell.Key, out var data))
                {
                    data.StyleIndex = cell.StyleIndex;
                }
            }
        }
        finally
        {
            Workbook.SuspendCalculation = false;
        }
    }

    internal void SetNameDirect(string name) => _name = name;

    internal SpreadsheetCellMemento CaptureCell(KryptonSpreadsheetAddress address)
    {
        var data = TryGet(address);
        return new SpreadsheetCellMemento
        {
            Key = address.Key,
            Value = data?.Value ?? KryptonSpreadsheetValue.Empty,
            Formula = data?.Formula,
            StyleIndex = data?.StyleIndex ?? 0
        };
    }

    private void ChangeCell(KryptonSpreadsheetAddress address, Action change)
    {
        var before = CaptureCell(address);
        change();
        Workbook.RecordEdit(new CellChangeCommand(Id, before, CaptureCell(address)));
    }

    private void RememberStructure(SpreadsheetSheetMemento before)
    {
        if (Workbook is { SuppressHistory: false, History.Limit: > 0 })
        {
            Workbook.History.Remember(new SheetMementoCommand(Id, before, CaptureMemento()));
        }
    }

    private void Shift(bool rows, int index, int count, bool delete)
    {
        if (index < 1 || count < 1)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(index));
        }

        var before = CaptureMemento();
        ClearAllSpills();
        var moved = new List<KeyValuePair<KryptonSpreadsheetAddress, SpreadsheetCellData>>();
        foreach (var pair in _cells)
        {
            var address = KryptonSpreadsheetAddress.FromKey(pair.Key);
            var position = rows ? address.Row : address.Column;
            if (delete && position >= index && position < index + count)
            {
                continue;
            }

            var delta = 0;
            if (delete && position >= index + count)
            {
                delta = -count;
            }
            else if (!delete && position >= index)
            {
                delta = count;
            }

            var nextRow = rows ? address.Row + delta : address.Row;
            var nextColumn = rows ? address.Column : address.Column + delta;
            if (nextRow < 1 || nextColumn < 1 || nextRow > KryptonSpreadsheetLimits.MaxRow || nextColumn > KryptonSpreadsheetLimits.MaxColumn)
            {
                continue;
            }

            var data = pair.Value;
            if (!string.IsNullOrEmpty(data.Formula))
            {
                data.Formula = Strip(SpreadsheetFormulaEngine.Shift(data.Formula, rows, index, count, delete));
                SpreadsheetFormulaEngine.TryParse(data.Formula, out data.Node);
                data.Dirty = true;
            }

            moved.Add(new KeyValuePair<KryptonSpreadsheetAddress, SpreadsheetCellData>(new KryptonSpreadsheetAddress(nextColumn, nextRow), data));
        }

        _cells.Clear();
        Workbook.Dependencies.ClearSheet(Id);
        foreach (var t in moved)
        {
            _cells[t.Key.Key] = t.Value;
        }

        Workbook.RecalculateIfAutomatic();
        Workbook.MarkModified();
        RememberStructure(before);
    }

    private void CopyRangeCore(KryptonSpreadsheetRange source, KryptonSpreadsheetAddress destination, KryptonSpreadsheetPasteMode mode, bool adjust)
    {
        var items = new List<KeyValuePair<KryptonSpreadsheetAddress, KeyValuePair<KryptonSpreadsheetAddress, SpreadsheetCellData?>>>();
        foreach (var key in _cells.Keys)
        {
            var address = KryptonSpreadsheetAddress.FromKey(key);
            if (!source.Contains(address))
            {
                continue;
            }

            var data = TryGet(address);
            if (data == null)
            {
                continue;
            }

            var column = destination.Column + (address.Column - source.Left);
            var row = destination.Row + (address.Row - source.Top);
            if (column < 1 || row < 1 || column > KryptonSpreadsheetLimits.MaxColumn || row > KryptonSpreadsheetLimits.MaxRow)
            {
                continue;
            }

            var target = new KryptonSpreadsheetAddress(column, row);
            items.Add(new KeyValuePair<KryptonSpreadsheetAddress, KeyValuePair<KryptonSpreadsheetAddress, SpreadsheetCellData?>>(
                address,
                new KeyValuePair<KryptonSpreadsheetAddress, SpreadsheetCellData?>(target, CloneData(data))));
        }

        Workbook.SuspendCalculation = true;
        try
        {
            foreach (var t in items)
            {
                var origin = t.Key;
                var target = t.Value.Key;
                var data = t.Value.Value;
                if (mode == KryptonSpreadsheetPasteMode.Formats)
                {
                    if (data != null)
                    {
                        SetStyleCore(target, Workbook.Styles[data.StyleIndex].Clone());
                    }

                    continue;
                }

                if (mode == KryptonSpreadsheetPasteMode.Values)
                {
                    var value = string.IsNullOrEmpty(data!.Formula) ? data.Value : data.Cached;
                    SetValueCore(target, value);
                    continue;
                }

                if (!string.IsNullOrEmpty(data!.Formula) && mode != KryptonSpreadsheetPasteMode.Values)
                {
                    var formula = data.Formula;
                    if (adjust)
                    {
                        formula = Strip(SpreadsheetFormulaEngine.Adjust(formula, target.Column - origin.Column, target.Row - origin.Row));
                    }

                    SetFormulaCore(target, formula);
                }
                else if (mode != KryptonSpreadsheetPasteMode.Formats)
                {
                    SetValueCore(target, data.Value);
                }

                if (mode == KryptonSpreadsheetPasteMode.All)
                {
                    GetOrCreate(target).StyleIndex = data.StyleIndex;
                }
            }
        }
        finally
        {
            Workbook.SuspendCalculation = false;
            Workbook.RecalculateIfAutomatic();
        }
    }

    private void ClearCore(KryptonSpreadsheetRange range, KryptonSpreadsheetPasteMode mode)
    {
        var keys = new List<long>();
        foreach (var key in _cells.Keys)
        {
            if (range.Contains(KryptonSpreadsheetAddress.FromKey(key)))
            {
                keys.Add(key);
            }
        }

        foreach (var t in keys)
        {
            var address = KryptonSpreadsheetAddress.FromKey(t);
            if (mode == KryptonSpreadsheetPasteMode.Formats)
            {
                if (_cells.TryGetValue(t, out var data))
                {
                    data.StyleIndex = 0;
                }

                continue;
            }

            if (mode == KryptonSpreadsheetPasteMode.All)
            {
                _cells.Remove(t);
                Workbook.Dependencies.Clear(SpreadsheetKeys.Cell(Id, address.Row, address.Column));
                continue;
            }

            SetValueCore(address, KryptonSpreadsheetValue.Empty);
        }

        Workbook.MarkModified();
    }

    private void RebuildFilter()
    {
        foreach (var row in _rows.Values)
        {
            row.FilterHidden = false;
        }

        if (_filters.Count == 0 || !TryGetUsedRange(out var used))
        {
            return;
        }

        for (var row = used.Top + 1; row <= used.Bottom; row++)
        {
            var hide = false;
            foreach (var filter in _filters)
            {
                var value = GetValue(new KryptonSpreadsheetAddress(filter.Column, row));
                if (!Matches(value, filter))
                {
                    hide = true;
                    break;
                }
            }

            if (hide)
            {
                Row(row).FilterHidden = true;
            }
        }
    }

    private static bool Matches(KryptonSpreadsheetValue value, KryptonSpreadsheetColumnFilter filter)
    {
        var criteria = KryptonSpreadsheetValue.ParseInput(filter.Criteria, CultureInfo.CurrentCulture);
        return filter.Operator switch
        {
            KryptonSpreadsheetFilterOperator.Equals => SpreadsheetCompare.Compare(value, criteria,
                SpreadsheetTokenKind.Equal),
            KryptonSpreadsheetFilterOperator.NotEquals => SpreadsheetCompare.Compare(value, criteria,
                SpreadsheetTokenKind.NotEqual),
            KryptonSpreadsheetFilterOperator.Contains => value.ToGeneralString(CultureInfo.CurrentCulture)
                .IndexOf(filter.Criteria ?? string.Empty, StringComparison.OrdinalIgnoreCase) >= 0,
            KryptonSpreadsheetFilterOperator.GreaterThan => SpreadsheetCompare.Compare(value, criteria,
                SpreadsheetTokenKind.Greater),
            KryptonSpreadsheetFilterOperator.LessThan => SpreadsheetCompare.Compare(value, criteria,
                SpreadsheetTokenKind.Less),
            KryptonSpreadsheetFilterOperator.GreaterOrEqual => SpreadsheetCompare.Compare(value, criteria,
                SpreadsheetTokenKind.GreaterOrEqual),
            KryptonSpreadsheetFilterOperator.LessOrEqual => SpreadsheetCompare.Compare(value, criteria,
                SpreadsheetTokenKind.LessOrEqual),
            _ => true
        };
    }

    private static int CompareSort(KryptonSpreadsheetValue left, KryptonSpreadsheetValue right)
    {
        if (left.IsEmpty && right.IsEmpty)
        {
            return 0;
        }

        if (left.IsEmpty)
        {
            return 1;
        }

        if (right.IsEmpty)
        {
            return -1;
        }

        if (SpreadsheetCompare.Compare(left, right, SpreadsheetTokenKind.Less))
        {
            return -1;
        }

        if (SpreadsheetCompare.Compare(left, right, SpreadsheetTokenKind.Greater))
        {
            return 1;
        }

        return 0;
    }

    private static KryptonSpreadsheetValue ValueOf(SpreadsheetCellData data)
    {
        if (data == null)
        {
            return KryptonSpreadsheetValue.Empty;
        }

        return string.IsNullOrEmpty(data.Formula) ? data.Value : data.Cached;
    }

    private static SpreadsheetCellData? CloneData(SpreadsheetCellData? data)
    {
        if (data == null)
        {
            return null;
        }

        return new SpreadsheetCellData
        {
            Value = data.Value,
            Formula = data.Formula,
            Node = data.Node,
            Cached = data.Cached,
            Dirty = data.Dirty,
            StyleIndex = data.StyleIndex,
            SpillOwnerRow = data.SpillOwnerRow,
            SpillOwnerColumn = data.SpillOwnerColumn,
            SpillRows = data.SpillRows,
            SpillColumns = data.SpillColumns,
            Volatile = data.Volatile
        };
    }

    private static bool IsEmptyData(SpreadsheetCellData data) =>
        data is { StyleIndex: 0, Value.IsEmpty: true } && string.IsNullOrEmpty(data.Formula) && !data.IsSpillCell;

    private static string Strip(string? formula)
    {
        if (string.IsNullOrEmpty(formula))
        {
            return string.Empty;
        }

        return formula!.StartsWith("=", StringComparison.Ordinal) ? formula.Substring(1) : formula;
    }

    private static string ReplaceText(string source, string find, string replace, StringComparison comparison)
    {
        var index = 0;
        var builder = new StringBuilder();
        while (index < source.Length)
        {
            var at = source.IndexOf(find, index, comparison);
            if (at < 0)
            {
                builder.Append(source, index, source.Length - index);
                break;
            }

            builder.Append(source, index, at - index);
            builder.Append(replace);
            index = at + find.Length;
        }

        return builder.ToString();
    }

    private static bool Intersects(KryptonSpreadsheetRange left, KryptonSpreadsheetRange right) =>
        left.Left <= right.Right && left.Right >= right.Left && left.Top <= right.Bottom && left.Bottom >= right.Top;

    private List<long> OrderedKeys()
    {
        var keys = new List<long>(_cells.Keys);
        keys.Sort((left, right) =>
        {
            var a = KryptonSpreadsheetAddress.FromKey(left);
            var b = KryptonSpreadsheetAddress.FromKey(right);
            var row = a.Row.CompareTo(b.Row);
            return row != 0 ? row : a.Column.CompareTo(b.Column);
        });
        return keys;
    }

    internal void RejectSpillEdit(KryptonSpreadsheetAddress address)
    {
        var data = TryGet(address);
        if (data != null && data.IsSpillCell)
        {
            ThrowHelper.ThrowInvalidOperationException("A spilled cell cannot be edited while the spill is live.");
        }
    }

    internal void ClearSpill(KryptonSpreadsheetAddress anchor)
    {
        var data = TryGet(anchor);
        if (data == null || data.SpillRows <= 0 || data.SpillColumns <= 0)
        {
            return;
        }

        var rows = data.SpillRows;
        var columns = data.SpillColumns;
        data.SpillRows = 0;
        data.SpillColumns = 0;
        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                if (row == 0 && column == 0)
                {
                    continue;
                }

                var address = new KryptonSpreadsheetAddress(anchor.Column + column, anchor.Row + row);
                var spill = TryGet(address);
                if (spill == null || spill.SpillOwnerRow != anchor.Row || spill.SpillOwnerColumn != anchor.Column)
                {
                    continue;
                }

                spill.Value = KryptonSpreadsheetValue.Empty;
                spill.Cached = KryptonSpreadsheetValue.Empty;
                spill.SpillOwnerRow = 0;
                spill.SpillOwnerColumn = 0;
                if (IsEmptyData(spill))
                {
                    Remove(address);
                }

                Workbook.InvalidateFrom(Id, address.Row, address.Column);
                Workbook.OnCellValueChanged(this, address);
            }
        }
    }

    internal void ClearAllSpills()
    {
        var anchors = new List<KryptonSpreadsheetAddress>();
        foreach (var pair in _cells)
        {
            if (pair.Value.SpillRows > 0 && pair.Value.SpillColumns > 0 && !string.IsNullOrEmpty(pair.Value.Formula))
            {
                anchors.Add(KryptonSpreadsheetAddress.FromKey(pair.Key));
            }
        }

        foreach (var anchor in anchors)
        {
            ClearSpill(anchor);
        }
    }

    internal bool TryWriteSpill(KryptonSpreadsheetAddress anchor, SpreadsheetValueList list)
    {
        var rows = Math.Max(1, list.Rows);
        var columns = Math.Max(1, list.Columns);
        if (anchor.Row + rows - 1 > KryptonSpreadsheetLimits.MaxRow || anchor.Column + columns - 1 > KryptonSpreadsheetLimits.MaxColumn)
        {
            return false;
        }

        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                var address = new KryptonSpreadsheetAddress(anchor.Column + column, anchor.Row + row);
                if (IsMerged(address) && !(row == 0 && column == 0 && !IsMerged(anchor)))
                {
                    if (IsMerged(address))
                    {
                        return false;
                    }
                }

                if (row == 0 && column == 0)
                {
                    continue;
                }

                var data = TryGet(address);
                if (data == null)
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(data.Formula) || !data.Value.IsEmpty || data.IsSpillCell)
                {
                    return false;
                }
            }
        }

        var owner = GetOrCreate(anchor);
        owner.SpillRows = rows;
        owner.SpillColumns = columns;
        var index = 0;
        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                var value = index < list.Count ? list[index] : KryptonSpreadsheetValue.Empty;
                index++;
                if (row == 0 && column == 0)
                {
                    continue;
                }

                var address = new KryptonSpreadsheetAddress(anchor.Column + column, anchor.Row + row);
                var spill = GetOrCreate(address);
                spill.Value = value;
                spill.Cached = value;
                spill.Formula = null;
                spill.Node = null;
                spill.Dirty = false;
                spill.SpillOwnerRow = anchor.Row;
                spill.SpillOwnerColumn = anchor.Column;
                Workbook.InvalidateFrom(Id, address.Row, address.Column);
                Workbook.OnCellValueChanged(this, address);
            }
        }

        return true;
    }

    internal bool IsMerged(KryptonSpreadsheetAddress address)
    {
        foreach (var merge in _merges)
        {
            if (merge.Contains(address))
            {
                return true;
            }
        }

        return false;
    }

    private SpreadsheetCellData GetOrCreate(KryptonSpreadsheetAddress address)
    {
        if (!_cells.TryGetValue(address.Key, out var data))
        {
            data = new SpreadsheetCellData();
            _cells.Add(address.Key, data);
        }

        return data;
    }

    private void Remove(KryptonSpreadsheetAddress address) => _cells.Remove(address.Key);

    private SpreadsheetRowInfo Row(int row)
    {
        if (row < 1 || row > KryptonSpreadsheetLimits.MaxRow)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(row));
        }

        if (!_rows.TryGetValue(row, out var info))
        {
            info = new SpreadsheetRowInfo();
            _rows.Add(row, info);
        }

        return info;
    }

    private SpreadsheetColumnInfo Column(int column)
    {
        if (column < 1 || column > KryptonSpreadsheetLimits.MaxColumn)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(column));
        }

        if (!_columns.TryGetValue(column, out var info))
        {
            info = new SpreadsheetColumnInfo();
            _columns.Add(column, info);
        }

        return info;
    }
}
