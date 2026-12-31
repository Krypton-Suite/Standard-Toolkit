#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>One visible row or column in the virtual grid.</summary>
internal struct SpreadsheetSlot
{
    public int Index;
    public int Start;
    public int Size;
}

/// <summary>A cell or header the accessible tree can expose.</summary>
internal struct SpreadsheetVisibleCell
{
    public KryptonSpreadsheetAddress Address;
    public Rectangle Bounds;
    public string Text;
    public bool Header;
}

/// <summary>Built-in in-place editor. One text box is reused for every cell.</summary>
internal sealed class SpreadsheetTextEditor : IKryptonSpreadsheetCellEditor
{
    private readonly KryptonTextBox _box = new KryptonTextBox();

    public SpreadsheetTextEditor()
    {
        _box.Visible = false;
        _box.TabStop = false;
    }

    /// <inheritdoc />
    public Control Editor => _box;

    /// <inheritdoc />
    public void BeginEdit(KryptonSpreadsheetWorksheet? worksheet, KryptonSpreadsheetAddress address, string text, Rectangle bounds)
    {
        _box.Bounds = bounds;
        _box.Text = text ?? string.Empty;
        _box.Visible = true;
        _box.BringToFront();
        _box.Focus();
        _box.SelectAll();
    }

    /// <inheritdoc />
    public string EndEdit()
    {
        _box.Visible = false;
        return _box.Text ?? string.Empty;
    }

    /// <inheritdoc />
    public void CancelEdit() => _box.Visible = false;
}

/// <summary>
/// Virtual grid for <see cref="KryptonSpreadsheet"/>. Only the visible window is measured and painted.
/// </summary>
internal sealed class KryptonSpreadsheetGrid : Control
{
    private readonly KryptonSpreadsheet _owner;
    private readonly VScrollBar _vertical;
    private readonly HScrollBar _horizontal;
    private readonly List<SpreadsheetSlot> _rows = new List<SpreadsheetSlot>();
    private readonly List<SpreadsheetSlot> _columns = new List<SpreadsheetSlot>();
    private IKryptonSpreadsheetCellEditor _editor;
    private int _firstRow = 1;
    private int _firstColumn = 1;
    private KryptonSpreadsheetAddress _anchor;
    private KryptonSpreadsheetAddress _active;
    private bool _editing;
    private bool _adjustingScroll;
    private bool _dragSelect;
    private int _resizeColumn;
    private int _resizeRow;
    private int _resizeStart;
    private int _resizeOriginal;
    private bool _fillDrag;
    private KryptonSpreadsheetRange _fillSource;
    private KryptonSpreadsheetAddress _fillTarget;
    private readonly List<SpreadsheetHighlight> _highlights = new List<SpreadsheetHighlight>();

    public KryptonSpreadsheetGrid(KryptonSpreadsheet owner)
    {
        _owner = owner;
        _editor = new SpreadsheetTextEditor();
        _active = new KryptonSpreadsheetAddress(1, 1);
        _anchor = _active;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        TabStop = true;
        _vertical = new VScrollBar { Minimum = 1, SmallChange = 1, LargeChange = 10, Maximum = 40 };
        _horizontal = new HScrollBar { Minimum = 1, SmallChange = 1, LargeChange = 5, Maximum = 20 };
        _vertical.ValueChanged += OnVerticalScroll;
        _horizontal.ValueChanged += OnHorizontalScroll;
        Controls.Add(_vertical);
        Controls.Add(_horizontal);
        Controls.Add(_editor.Editor);
        _editor.Editor.KeyDown += OnEditorKeyDown;
        _editor.Editor.Leave += OnEditorLeave;
        _editor.Editor.TextChanged += OnEditorTextChanged;
    }

    public IKryptonSpreadsheetCellEditor Editor => _editor;

    public event EventHandler SelectionChanged;

    public KryptonSpreadsheetAddress Active => _active;

    public KryptonSpreadsheetRange Selection => new KryptonSpreadsheetRange(_anchor, _active);

    public bool IsEditing => _editing;

    public int FirstRow => _firstRow;

    public int FirstColumn => _firstColumn;

    public void UseEditor(IKryptonSpreadsheetCellEditor editor)
    {
        ThrowHelper.ThrowIfNull(editor);
        if (ReferenceEquals(editor, _editor))
        {
            return;
        }

        CancelEdit();
        _editor.Editor.KeyDown -= OnEditorKeyDown;
        _editor.Editor.Leave -= OnEditorLeave;
        _editor.Editor.TextChanged -= OnEditorTextChanged;
        Controls.Remove(_editor.Editor);
        _editor = editor;
        _editor.Editor.Visible = false;
        _editor.Editor.KeyDown += OnEditorKeyDown;
        _editor.Editor.Leave += OnEditorLeave;
        _editor.Editor.TextChanged += OnEditorTextChanged;
        Controls.Add(_editor.Editor);
    }

    public void Select(KryptonSpreadsheetAddress address, bool extend)
    {
        CancelEdit();
        if (!extend)
        {
            _anchor = address;
        }

        _active = address;
        EnsureVisible(address);
        SelectionChanged.Invoke(this, EventArgs.Empty);
        Invalidate();
    }

    public void SelectRange(KryptonSpreadsheetAddress anchor, KryptonSpreadsheetAddress active)
    {
        CancelEdit();
        _anchor = anchor;
        _active = active;
        EnsureVisible(active);
        SelectionChanged.Invoke(this, EventArgs.Empty);
        Invalidate();
    }

    public void EnsureVisible(KryptonSpreadsheetAddress address)
    {
        var sheet = _owner.ActiveWorksheet;
        var freezeRows = sheet?.FreezeRows ?? 0;
        var freezeColumns = sheet?.FreezeColumns ?? 0;
        if (address.Row > freezeRows && address.Row < _firstRow)
        {
            _firstRow = address.Row;
        }

        if (address.Column > freezeColumns && address.Column < _firstColumn)
        {
            _firstColumn = address.Column;
        }

        RebuildSlots();
        if (!RowVisible(address.Row) && address.Row > freezeRows)
        {
            _firstRow = address.Row;
        }

        if (!ColumnVisible(address.Column) && address.Column > freezeColumns)
        {
            _firstColumn = address.Column;
        }

        SyncScrollBars();
        Invalidate();
    }

    public bool BeginEdit(string? seed)
    {
        if (_editing || !_owner.AllowEditing || _owner.ReadOnly)
        {
            return false;
        }

        var sheet = _owner.ActiveWorksheet;
        if (sheet == null)
        {
            return false;
        }

        var args = new KryptonSpreadsheetCancelEventArgs(sheet, _active);
        _owner.RaiseBeginEdit(args);
        if (args.Cancel)
        {
            return false;
        }

        RebuildSlots();
        if (!TryCellBounds(_active.Row, _active.Column, out var bounds))
        {
            EnsureVisible(_active);
            RebuildSlots();
            if (!TryCellBounds(_active.Row, _active.Column, out bounds))
            {
                return false;
            }
        }

        var text = seed ?? (_activeFormula(sheet) ?? string.Empty);
        _editing = true;
        _editor.BeginEdit(sheet, _active, text, bounds);
        _owner.SyncFormulaBar(text, false);
        return true;
    }

    public void CommitEdit()
    {
        if (!_editing)
        {
            return;
        }

        var sheet = _owner.ActiveWorksheet;
        _editing = false;
        var text = _editor.EndEdit();
        var args = new KryptonSpreadsheetCancelEventArgs(sheet, _active);
        _owner.RaiseEndEdit(args);
        if (args.Cancel)
        {
            _editing = true;
            _editor.BeginEdit(sheet, _active, text, _editor.Editor.Bounds);
            return;
        }

        _owner.ApplyEdit(sheet, _active, text);
        _owner.ClearFormulaAssist();
        Focus();
        Invalidate();
    }

    public void CancelEdit()
    {
        if (!_editing)
        {
            return;
        }

        _editing = false;
        _editor.CancelEdit();
        _owner.SyncFormulaBar(null, true);
        _owner.ClearFormulaAssist();
        Focus();
    }

    internal void SetFormulaHighlights(List<SpreadsheetHighlight>? highlights)
    {
        _highlights.Clear();
        if (highlights != null)
        {
            _highlights.AddRange(highlights);
        }

        Invalidate();
    }

    public void CollectVisible(List<SpreadsheetVisibleCell> list)
    {
        RebuildSlots();
        var sheet = _owner.ActiveWorksheet;
        if (_owner.ShowColumnHeaders)
        {
            list.AddRange(_columns.Select(slot => new SpreadsheetVisibleCell { Address = new KryptonSpreadsheetAddress(slot.Index, 1), Bounds = HeaderBounds(slot, true), Text = KryptonSpreadsheetAddress.ColumnName(slot.Index), Header = true }));
        }

        if (_owner.ShowRowHeaders)
        {
            list.AddRange(_rows.Select(slot => new SpreadsheetVisibleCell { Address = new KryptonSpreadsheetAddress(1, slot.Index), Bounds = HeaderBounds(slot, false), Text = slot.Index.ToString(CultureInfo.InvariantCulture), Header = true }));
        }

        if (sheet == null)
        {
            return;
        }

        for (var r = 0; r < _rows.Count; r++)
        {
            for (var c = 0; c < _columns.Count; c++)
            {
                var address = new KryptonSpreadsheetAddress(_columns[c].Index, _rows[r].Index);
                list.Add(new SpreadsheetVisibleCell
                {
                    Address = address,
                    Bounds = CellBounds(_rows[r], _columns[c]),
                    Text = _owner.PaintText(sheet, address),
                    Header = false
                });
            }
        }
    }

    protected override void OnLayout(LayoutEventArgs e)
    {
        var rtl = RightToLeft == RightToLeft.Yes;
        var scroll = SystemInformation.VerticalScrollBarWidth;
        if (rtl)
        {
            _vertical.SetBounds(0, 0, scroll, Math.Max(0, Height - scroll));
            _horizontal.SetBounds(scroll, Math.Max(0, Height - scroll), Math.Max(0, Width - scroll), scroll);
        }
        else
        {
            _vertical.SetBounds(Math.Max(0, Width - scroll), 0, scroll, Math.Max(0, Height - scroll));
            _horizontal.SetBounds(0, Math.Max(0, Height - scroll), Math.Max(0, Width - scroll), scroll);
        }

        RebuildSlots();
        SyncScrollBars();
        base.OnLayout(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        RebuildSlots();
        var palette = _owner.GetResolvedPalette();
        var state = Enabled ? PaletteState.Normal : PaletteState.Disabled;
        var high = SystemInformation.HighContrast;
        var headerBack = high ? SystemColors.Control : palette.GetBackColor1(PaletteBackStyle.GridHeaderColumnList, state);
        var headerText = high ? SystemColors.ControlText : palette.GetContentShortTextColor1(PaletteContentStyle.GridHeaderColumnList, state);
        var cellBack = high ? SystemColors.Window : palette.GetBackColor1(PaletteBackStyle.GridDataCellList, state);
        var cellText = high ? SystemColors.WindowText : palette.GetContentShortTextColor1(PaletteContentStyle.GridDataCellList, state);
        var gridLine = high ? SystemColors.ControlDark : palette.GetBorderColor1(PaletteBorderStyle.GridDataCellList, state);
        var highlight = high ? SystemColors.Highlight : palette.GetBackColor1(PaletteBackStyle.GridDataCellList, PaletteState.CheckedNormal);
        if (highlight.ToArgb() == cellBack.ToArgb())
        {
            highlight = SystemColors.Highlight;
        }

        var g = e.Graphics;
        var selection = Selection;
        var sheet = _owner.ActiveWorksheet;
        using var headerBrush = new SolidBrush(headerBack);
        using var cellBrush = new SolidBrush(cellBack);
        using var selectedBrush = new SolidBrush(Color.FromArgb(88, highlight));
        using var gridPen = new Pen(gridLine);
        using var activePen = new Pen(highlight, 2f);
        using var headerTextBrush = new SolidBrush(headerText);
        using var textBrush = new SolidBrush(cellText);
        using var format = new StringFormat(StringFormatFlags.NoWrap | StringFormatFlags.LineLimit);
        format.Trimming = StringTrimming.EllipsisCharacter;
        format.Alignment = StringAlignment.Near;
        format.LineAlignment = StringAlignment.Far;
        g.FillRectangle(cellBrush, ClientRectangle);
        if (_owner.ShowColumnHeaders || _owner.ShowRowHeaders)
        {
            g.FillRectangle(headerBrush, new Rectangle(ContentLeft(), 0, ContentWidth(), ColumnHeader));
            g.FillRectangle(headerBrush, new Rectangle(RowHeaderLeft(), 0, RowHeader, Height));
        }

        foreach (var column in _columns)
        {
            var header = HeaderBounds(column, true);
            if (_owner.ShowColumnHeaders)
            {
                g.FillRectangle(headerBrush, header);
                g.DrawRectangle(gridPen, header.X, header.Y, header.Width - 1, header.Height - 1);
                DrawAligned(g, KryptonSpreadsheetAddress.ColumnName(column.Index), Font, headerTextBrush, header, format, StringAlignment.Center, StringAlignment.Center);
            }
        }

        foreach (var row in _rows)
        {
            var header = HeaderBounds(row, false);
            if (_owner.ShowRowHeaders)
            {
                g.FillRectangle(headerBrush, header);
                g.DrawRectangle(gridPen, header.X, header.Y, header.Width - 1, header.Height - 1);
                DrawAligned(g, row.Index.ToString(CultureInfo.InvariantCulture), Font, headerTextBrush, header, format, StringAlignment.Center, StringAlignment.Center);
            }
        }

        if (sheet != null)
        {
            foreach (var t in _rows)
            {
                foreach (var t1 in _columns)
                {
                    PaintCell(g, sheet, t, t1, selection, cellBrush, selectedBrush, textBrush, gridPen, format, cellText);
                }
            }
        }

        if (TryCellBounds(_active.Row, _active.Column, out var active))
        {
            g.DrawRectangle(activePen, active.X + 1, active.Y + 1, Math.Max(1, active.Width - 3), Math.Max(1, active.Height - 3));
        }

        DrawFormulaHighlights(g);

        if (_fillDrag)
        {
            DrawFillPreview(g, activePen);
        }

        if (TryFillHandle(out var handle))
        {
            // Same colour as the selection border, so a contrasting outline keeps the handle visible.
            using var handleBrush = new SolidBrush(highlight);
            using var handlePen = new Pen(cellText);
            g.FillRectangle(handleBrush, handle);
            g.DrawRectangle(handlePen, handle.X, handle.Y, Math.Max(1, handle.Width - 1), Math.Max(1, handle.Height - 1));
        }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        Focus();
        if (e.Button == MouseButtons.Right)
        {
            SelectFromPoint(e.Location, false, false);
            _owner.ShowCellMenu(PointToScreen(e.Location));
            return;
        }

        if (e.Button != MouseButtons.Left)
        {
            return;
        }

        if (TryResizeStart(e.Location))
        {
            return;
        }

        if (TryFillHandle(out var handle) && handle.Contains(e.Location))
        {
            CancelEdit();
            _fillDrag = true;
            _fillSource = Selection;
            _fillTarget = new KryptonSpreadsheetAddress(Selection.Right, Selection.Bottom);
            Capture = true;
            return;
        }

        _dragSelect = true;
        SelectFromPoint(e.Location, (ModifierKeys & Keys.Shift) == Keys.Shift, true);
        Capture = true;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_resizeColumn > 0 || _resizeRow > 0)
        {
            ApplyResize(e.Location);
            return;
        }

        if (_fillDrag)
        {
            UpdateFillTarget(e.Location);
            return;
        }

        if (TryFillHandle(out var handle) && handle.Contains(e.Location))
        {
            Cursor = Cursors.Cross;
            return;
        }

        Cursor = ResizeCursor(e.Location);
        if (_dragSelect && e.Button == MouseButtons.Left)
        {
            SelectFromPoint(e.Location, true, true);
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        _dragSelect = false;
        if (_fillDrag)
        {
            CompleteFill();
        }

        RecordResize();
        _resizeColumn = 0;
        _resizeRow = 0;
        Capture = false;
    }

    protected override void OnMouseDoubleClick(MouseEventArgs e)
    {
        base.OnMouseDoubleClick(e);
        if (HitTest(e.Location, out var row, out var column, out var header) && !header)
        {
            BeginEdit(null);
        }
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        if ((ModifierKeys & Keys.Control) == Keys.Control)
        {
            return;
        }

        SetFirstRow(_firstRow + (e.Delta > 0 ? -3 : 3));
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        var extend = e.Shift;
        if (_fillDrag && e.KeyCode == Keys.Escape)
        {
            _fillDrag = false;
            Capture = false;
            Invalidate();
            e.Handled = true;
            return;
        }

        if (e is { Control: true, KeyCode: Keys.Home })
        {
            Select(new KryptonSpreadsheetAddress(1, 1), false);
            e.Handled = true;
            return;
        }

        if (e is { Control: true, KeyCode: Keys.End })
        {
            var sheet = _owner.ActiveWorksheet;
            var end = new KryptonSpreadsheetAddress(1, 1);
            if (sheet != null && sheet.TryGetUsedRange(out var used))
            {
                end = new KryptonSpreadsheetAddress(used.Right, used.Bottom);
            }

            Select(end, false);
            e.Handled = true;
            return;
        }

        if (e.KeyCode == Keys.Home)
        {
            Select(new KryptonSpreadsheetAddress(1, _active.Row), extend);
            e.Handled = true;
            return;
        }

        if (e.KeyCode == Keys.F2)
        {
            BeginEdit(null);
            e.Handled = true;
            return;
        }

        if (e.KeyCode == Keys.Delete)
        {
            _owner.ClearSelection(KryptonSpreadsheetPasteMode.Values);
            e.Handled = true;
            return;
        }

        if (e.KeyCode == Keys.Enter)
        {
            MoveActive(0, e.Shift ? -1 : 1, false);
            e.Handled = true;
            return;
        }

        if (e.KeyCode == Keys.Tab)
        {
            MoveActive(e.Shift ? -1 : 1, 0, false);
            e.Handled = true;
            return;
        }

        if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Right || e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
        {
            var horizontal = e.KeyCode == Keys.Left || e.KeyCode == Keys.Right;
            var delta = e.KeyCode == Keys.Left || e.KeyCode == Keys.Up ? -1 : 1;
            if (RightToLeft == RightToLeft.Yes && horizontal)
            {
                delta = -delta;
            }

            if (e.Control)
            {
                Jump(horizontal, delta, extend);
            }
            else if (e.KeyCode == Keys.PageDown || e.KeyCode == Keys.PageUp)
            {
                MoveActive(0, delta * Math.Max(1, _rows.Count - 1), extend);
            }
            else
            {
                MoveActive(horizontal ? delta : 0, horizontal ? 0 : delta, extend);
            }

            e.Handled = true;
            return;
        }

        if (e.KeyCode == Keys.PageDown || e.KeyCode == Keys.PageUp)
        {
            MoveActive(0, e.KeyCode == Keys.PageUp ? -Math.Max(1, _rows.Count - 1) : Math.Max(1, _rows.Count - 1), extend);
            e.Handled = true;
        }
    }

    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        base.OnKeyPress(e);
        if (!char.IsControl(e.KeyChar))
        {
            BeginEdit(e.KeyChar.ToString());
            e.Handled = true;
        }
    }

    private void PaintCell(Graphics g, KryptonSpreadsheetWorksheet sheet, SpreadsheetSlot row, SpreadsheetSlot column, KryptonSpreadsheetRange selection, Brush cellBrush, Brush selectedBrush, Brush textBrush, Pen gridPen, StringFormat format, Color cellText)
    {
        var address = new KryptonSpreadsheetAddress(column.Index, row.Index);
        if (CoveredByEarlierMerge(address))
        {
            return;
        }

        var bounds = MergeBounds(row, column, address);
        var style = sheet.GetStyle(address);
        var value = sheet.GetValue(address);
        if (_owner.CellRenderer != null && _owner.CellRenderer.TryPaint(g, bounds, sheet, address, value, style))
        {
            return;
        }

        if (!style.FillColor.IsEmpty)
        {
            using var brush = new SolidBrush(style.FillColor);
            g.FillRectangle(brush, bounds);
        }
        else
        {
            g.FillRectangle(cellBrush, bounds);
        }

        if (selection.Contains(address))
        {
            g.FillRectangle(selectedBrush, bounds);
        }

        if (_owner.ShowGridLines)
        {
            g.DrawRectangle(gridPen, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
        }

        DrawBorders(g, bounds, style.Borders, gridPen.Color);
        var text = _owner.PaintText(sheet, address);
        if (text.Length == 0)
        {
            return;
        }

        var font = CreateFont(style, out var owned);
        var color = style.FontColor.IsEmpty ? cellText : style.FontColor;
        using (var brush = new SolidBrush(color))
        {
            var align = Horizontal(style, value);
            var line = style.VerticalAlignment == KryptonSpreadsheetVerticalAlignment.Top
                ? StringAlignment.Near
                : style.VerticalAlignment == KryptonSpreadsheetVerticalAlignment.Center
                    ? StringAlignment.Center
                    : StringAlignment.Far;
            var inset = bounds;
            inset.Inflate(-2 - (style.Indent * Px(8)), -1);
            if (style.WrapText)
            {
                format.FormatFlags &= ~StringFormatFlags.NoWrap;
            }

            DrawAligned(g, text, font, brush, inset, format, align, line);
            format.FormatFlags |= StringFormatFlags.NoWrap;
        }

        if (owned)
        {
            font.Dispose();
        }
    }

    private void SelectFromPoint(Point point, bool extend, bool fromMouse)
    {
        if (!HitTest(point, out var row, out var column, out var header))
        {
            return;
        }

        if (header && row == 0 && column == 0)
        {
            SelectRange(new KryptonSpreadsheetAddress(1, 1), new KryptonSpreadsheetAddress(KryptonSpreadsheetLimits.MaxColumn, KryptonSpreadsheetLimits.MaxRow));
            return;
        }

        if (header && row == 0)
        {
            var edge = extend ? _anchor : new KryptonSpreadsheetAddress(column, 1);
            SelectRange(new KryptonSpreadsheetAddress(edge.Column, 1), new KryptonSpreadsheetAddress(column, KryptonSpreadsheetLimits.MaxRow));
            return;
        }

        if (header && column == 0)
        {
            var edge = extend ? _anchor : new KryptonSpreadsheetAddress(1, row);
            SelectRange(new KryptonSpreadsheetAddress(1, edge.Row), new KryptonSpreadsheetAddress(KryptonSpreadsheetLimits.MaxColumn, row));
            return;
        }

        Select(new KryptonSpreadsheetAddress(column, row), extend || fromMouse && _dragSelect && extend);
    }

    private void MoveActive(int columnDelta, int rowDelta, bool extend)
    {
        var column = _active.Column;
        var row = _active.Row;
        var sheet = _owner.ActiveWorksheet;
        if (columnDelta != 0)
        {
            var step = columnDelta > 0 ? 1 : -1;
            for (var i = 0; i < Math.Abs(columnDelta); i++)
            {
                var next = column + step;
                if (next < 1 || next > KryptonSpreadsheetLimits.MaxColumn)
                {
                    break;
                }

                column = next;
                if (sheet != null && sheet.IsColumnHidden(column))
                {
                    i--;
                }
            }
        }

        if (rowDelta != 0)
        {
            var step = rowDelta > 0 ? 1 : -1;
            for (var i = 0; i < Math.Abs(rowDelta); i++)
            {
                var next = row + step;
                if (next < 1 || next > KryptonSpreadsheetLimits.MaxRow)
                {
                    break;
                }

                row = next;
                if (sheet != null && sheet.IsRowHidden(row))
                {
                    i--;
                }
            }
        }

        Select(new KryptonSpreadsheetAddress(column, row), extend);
    }

    private void Jump(bool horizontal, int delta, bool extend)
    {
        var sheet = _owner.ActiveWorksheet;
        var row = _active.Row;
        var column = _active.Column;
        if (sheet == null)
        {
            MoveActive(horizontal ? delta : 0, horizontal ? 0 : delta, extend);
            return;
        }

        bool Has(int r, int c) 
        {
            var data = sheet.TryGet(new KryptonSpreadsheetAddress(c, r));
            return data != null && (!string.IsNullOrEmpty(data.Formula) || data.Value.Kind != KryptonSpreadsheetValueKind.Empty);
        }

        if (horizontal)
        {
            var next = column + delta;
            if (next < 1 || next > KryptonSpreadsheetLimits.MaxColumn)
            {
                return;
            }

            if (Has(row, column) && Has(row, next))
            {
                while (next + delta >= 1 && next + delta <= KryptonSpreadsheetLimits.MaxColumn && Has(row, next + delta))
                {
                    next += delta;
                }
            }
            else
            {
                while (next is >= 1 and <= KryptonSpreadsheetLimits.MaxColumn && !Has(row, next))
                {
                    var further = next + delta;
                    if (further < 1 || further > KryptonSpreadsheetLimits.MaxColumn)
                    {
                        break;
                    }

                    next = further;
                }
            }

            Select(new KryptonSpreadsheetAddress(next, row), extend);
            return;
        }

        var nextRow = row + delta;
        if (nextRow < 1 || nextRow > KryptonSpreadsheetLimits.MaxRow)
        {
            return;
        }

        if (Has(row, column) && Has(nextRow, column))
        {
            while (nextRow + delta >= 1 && nextRow + delta <= KryptonSpreadsheetLimits.MaxRow && Has(nextRow + delta, column))
            {
                nextRow += delta;
            }
        }
        else
        {
            while (nextRow is >= 1 and <= KryptonSpreadsheetLimits.MaxRow && !Has(nextRow, column))
            {
                var further = nextRow + delta;
                if (further < 1 || further > KryptonSpreadsheetLimits.MaxRow)
                {
                    break;
                }

                nextRow = further;
            }
        }

        Select(new KryptonSpreadsheetAddress(column, nextRow), extend);
    }

    private void OnEditorKeyDown(object? sender, KeyEventArgs e)
    {
        if (_owner.HandleFormulaKey(e))
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            return;
        }

        if (e.KeyCode == Keys.Enter)
        {
            CommitEdit();
            MoveActive(0, e.Shift ? -1 : 1, false);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.Escape)
        {
            CancelEdit();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.Tab)
        {
            CommitEdit();
            MoveActive(e.Shift ? -1 : 1, 0, false);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
    }

    private void OnEditorTextChanged(object? sender, EventArgs e)
    {
        if (_editing)
        {
            _owner.UpdateFormulaAssist(_editor.Editor);
        }
    }

    private void OnEditorLeave(object? sender, EventArgs e)
    {
        if (_editing && !_editor.Editor.Focused && !_owner.FormulaAssistHasFocus)
        {
            CommitEdit();
        }
    }

    private void OnVerticalScroll(object? sender, EventArgs e)
    {
        if (_adjustingScroll)
        {
            return;
        }

        _firstRow = Math.Max(1, _vertical.Value);
        Invalidate();
    }

    private void OnHorizontalScroll(object? sender, EventArgs e)
    {
        if (_adjustingScroll)
        {
            return;
        }

        _firstColumn = Math.Max(1, _horizontal.Value);
        Invalidate();
    }

    private void SetFirstRow(int row)
    {
        _firstRow = Math.Max(1, Math.Min(KryptonSpreadsheetLimits.MaxRow, row));
        SyncScrollBars();
        Invalidate();
    }

    private void RebuildSlots()
    {
        _rows.Clear();
        _columns.Clear();
        var sheet = _owner.ActiveWorksheet;
        var view = ViewRectangle();
        var y = ColumnHeader;
        var row = 1;
        var frozenRows = sheet?.FreezeRows ?? 0;
        while (y < view.Bottom && row <= KryptonSpreadsheetLimits.MaxRow && _rows.Count < 500)
        {
            if (row > frozenRows)
            {
                row = Math.Max(row, Math.Max(_firstRow, frozenRows + 1));
            }

            if (sheet != null && sheet.IsRowHidden(row))
            {
                row++;
                continue;
            }

            var size = Px(sheet?.GetRowHeight(row) ?? _owner.DefaultRowHeight);
            _rows.Add(new SpreadsheetSlot { Index = row, Start = y, Size = size });
            y += size;
            row++;
            if (frozenRows > 0 && row > frozenRows && _rows[_rows.Count - 1].Index <= frozenRows)
            {
                row = Math.Max(_firstRow, frozenRows + 1);
            }
        }

        var rtl = RightToLeft == RightToLeft.Yes;
        var x = rtl ? view.Right - RowHeader : view.Left + RowHeader;
        var column = 1;
        var frozenColumns = sheet?.FreezeColumns ?? 0;
        while (column <= KryptonSpreadsheetLimits.MaxColumn && _columns.Count < 200)
        {
            if (column > frozenColumns)
            {
                column = Math.Max(column, Math.Max(_firstColumn, frozenColumns + 1));
            }

            if (sheet != null && sheet.IsColumnHidden(column))
            {
                column++;
                continue;
            }

            var size = Px(sheet?.GetColumnWidth(column) ?? _owner.DefaultColumnWidth);
            if (rtl)
            {
                x -= size;
                if (x + size < view.Left)
                {
                    break;
                }
            }
            else if (x >= view.Right)
            {
                break;
            }

            _columns.Add(new SpreadsheetSlot { Index = column, Start = x, Size = size });
            if (!rtl)
            {
                x += size;
            }

            column++;
            if (frozenColumns > 0 && column > frozenColumns && _columns[_columns.Count - 1].Index <= frozenColumns)
            {
                column = Math.Max(_firstColumn, frozenColumns + 1);
            }
        }
    }

    private void SyncScrollBars()
    {
        var sheet = _owner.ActiveWorksheet;
        var lastRow = 40;
        var lastColumn = 16;
        if (sheet != null && sheet.TryGetUsedRange(out var used))
        {
            lastRow = Math.Min(KryptonSpreadsheetLimits.MaxRow, used.Bottom + 20);
            lastColumn = Math.Min(KryptonSpreadsheetLimits.MaxColumn, used.Right + 8);
        }

        _adjustingScroll = true;
        try
        {
            var pageRows = Math.Max(1, _rows.Count);
            var pageColumns = Math.Max(1, _columns.Count);
            _vertical.LargeChange = pageRows;
            _horizontal.LargeChange = pageColumns;
            _vertical.Maximum = Math.Max(_firstRow, lastRow) + pageRows;
            _horizontal.Maximum = Math.Max(_firstColumn, lastColumn) + pageColumns;
            var rowValue = Math.Max(_vertical.Minimum, Math.Min(_firstRow, _vertical.Maximum - _vertical.LargeChange + 1));
            var columnValue = Math.Max(_horizontal.Minimum, Math.Min(_firstColumn, _horizontal.Maximum - _horizontal.LargeChange + 1));
            if (_vertical.Value != rowValue)
            {
                _vertical.Value = rowValue;
            }

            if (_horizontal.Value != columnValue)
            {
                _horizontal.Value = columnValue;
            }
        }
        finally
        {
            _adjustingScroll = false;
        }
    }

    private bool HitTest(Point point, out int row, out int column, out bool header)
    {
        row = 0;
        column = 0;
        header = false;
        RebuildSlots();
        var onRowHeader = _owner.ShowRowHeaders && point.X >= RowHeaderLeft() && point.X < RowHeaderLeft() + RowHeader;
        var onColumnHeader = _owner.ShowColumnHeaders && point.Y >= 0 && point.Y < ColumnHeader;
        if (onRowHeader && onColumnHeader)
        {
            header = true;
            return true;
        }

        for (var i = 0; i < _columns.Count; i++)
        {
            var slot = _columns[i];
            if (point.X >= slot.Start && point.X < slot.Start + slot.Size)
            {
                column = slot.Index;
                break;
            }
        }

        for (var i = 0; i < _rows.Count; i++)
        {
            var slot = _rows[i];
            if (point.Y >= slot.Start && point.Y < slot.Start + slot.Size)
            {
                row = slot.Index;
                break;
            }
        }

        if (onColumnHeader && column > 0)
        {
            header = true;
            return true;
        }

        if (onRowHeader && row > 0)
        {
            header = true;
            return true;
        }

        return row > 0 && column > 0;
    }

    private bool TryResizeStart(Point point)
    {
        if (_owner.ShowColumnHeaders && point.Y < ColumnHeader)
        {
            for (var i = 0; i < _columns.Count; i++)
            {
                var edge = _columns[i].Start + _columns[i].Size;
                if (Math.Abs(point.X - edge) <= Px(4))
                {
                    _resizeColumn = _columns[i].Index;
                    _resizeStart = point.X;
                    _resizeOriginal = _owner.ActiveWorksheet?.GetColumnWidth(_resizeColumn) ?? _owner.DefaultColumnWidth;
                    return true;
                }
            }
        }

        if (_owner.ShowRowHeaders && point.X >= RowHeaderLeft() && point.X < RowHeaderLeft() + RowHeader)
        {
            for (var i = 0; i < _rows.Count; i++)
            {
                var edge = _rows[i].Start + _rows[i].Size;
                if (Math.Abs(point.Y - edge) <= Px(4))
                {
                    _resizeRow = _rows[i].Index;
                    _resizeStart = point.Y;
                    _resizeOriginal = _owner.ActiveWorksheet?.GetRowHeight(_resizeRow) ?? _owner.DefaultRowHeight;
                    return true;
                }
            }
        }

        return false;
    }

    private void ApplyResize(Point point)
    {
        var sheet = _owner.ActiveWorksheet;
        if (sheet == null)
        {
            return;
        }

        var scale = Math.Max(0.01f, Zoom * DeviceDpi / 96f * TouchScale);
        if (_resizeColumn > 0)
        {
            var width = _resizeOriginal + (int)Math.Round((point.X - _resizeStart) / scale);
            sheet.SetColumnWidthDirect(_resizeColumn, Math.Max(1, width));
            Invalidate();
        }
        else if (_resizeRow > 0)
        {
            var height = _resizeOriginal + (int)Math.Round((point.Y - _resizeStart) / scale);
            sheet.SetRowHeightDirect(_resizeRow, Math.Max(1, height));
            Invalidate();
        }
    }

    private void RecordResize()
    {
        var sheet = _owner.ActiveWorksheet;
        if (sheet == null)
        {
            return;
        }

        if (_resizeColumn > 0)
        {
            var after = sheet.GetColumnWidth(_resizeColumn);
            if (after != _resizeOriginal)
            {
                sheet.Workbook.RecordEdit(new AxisSizeCommand(sheet.Id, false, _resizeColumn, _resizeOriginal, after));
            }
        }
        else if (_resizeRow > 0)
        {
            var after = sheet.GetRowHeight(_resizeRow);
            if (after != _resizeOriginal)
            {
                sheet.Workbook.RecordEdit(new AxisSizeCommand(sheet.Id, true, _resizeRow, _resizeOriginal, after));
            }
        }
    }

    private bool TryFillHandle(out Rectangle handle)
    {
        handle = Rectangle.Empty;
        if (!_owner.AllowAutoFill || !_owner.AllowEditing || _owner.ReadOnly || _editing)
        {
            return false;
        }

        if (!TrySelectionBounds(out var bounds))
        {
            return false;
        }

        var size = Math.Max(Px(8), 8);
        handle = new Rectangle(bounds.Right - (size / 2), bounds.Bottom - (size / 2), size, size);
        return true;
    }

    private bool TrySelectionBounds(out Rectangle bounds)
    {
        bounds = Rectangle.Empty;
        var selection = _fillDrag ? _fillSource : Selection;
        if (!TryCellBounds(selection.Top, selection.Left, out var topLeft)
            || !TryCellBounds(selection.Bottom, selection.Right, out var bottomRight))
        {
            return false;
        }

        var left = Math.Min(topLeft.Left, bottomRight.Left);
        var top = Math.Min(topLeft.Top, bottomRight.Top);
        var right = Math.Max(topLeft.Right, bottomRight.Right);
        var bottom = Math.Max(topLeft.Bottom, bottomRight.Bottom);
        bounds = Rectangle.FromLTRB(left, top, right, bottom);
        return bounds.Width > 0 && bounds.Height > 0;
    }

    private void UpdateFillTarget(Point point)
    {
        if (!HitTest(point, out var row, out var column, out var header) || header || row < 1 || column < 1)
        {
            return;
        }

        _fillTarget = new KryptonSpreadsheetAddress(column, row);
        Invalidate();
    }

    private void CompleteFill()
    {
        _fillDrag = false;
        var destination = FillDestination();
        if (destination.Left == _fillSource.Left
            && destination.Top == _fillSource.Top
            && destination.Right == _fillSource.Right
            && destination.Bottom == _fillSource.Bottom)
        {
            Invalidate();
            return;
        }

        try
        {
            _owner.FillSelection(destination);
        }
        catch (ArgumentException)
        {
            Invalidate();
        }
    }

    private KryptonSpreadsheetRange FillDestination()
    {
        var left = Math.Min(_fillSource.Left, _fillTarget.Column);
        var top = Math.Min(_fillSource.Top, _fillTarget.Row);
        var right = Math.Max(_fillSource.Right, _fillTarget.Column);
        var bottom = Math.Max(_fillSource.Bottom, _fillTarget.Row);
        return new KryptonSpreadsheetRange(new KryptonSpreadsheetAddress(left, top), new KryptonSpreadsheetAddress(right, bottom));
    }

    private void DrawFormulaHighlights(Graphics g)
    {
        if (_highlights.Count == 0)
        {
            return;
        }

        var colors = new[]
        {
            Color.FromArgb(0, 112, 192),
            Color.FromArgb(192, 80, 0),
            Color.FromArgb(112, 48, 160),
            Color.FromArgb(0, 128, 64),
            Color.FromArgb(192, 0, 64),
            Color.FromArgb(0, 128, 128)
        };
        var sheetName = _owner.ActiveWorksheet?.Name ?? string.Empty;
        for (var i = 0; i < _highlights.Count; i++)
        {
            var highlight = _highlights[i];
            if (!string.IsNullOrEmpty(highlight.Sheet) && !string.Equals(highlight.Sheet, sheetName, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (!TryHighlightBounds(highlight, out var bounds))
            {
                continue;
            }

            using var pen = new Pen(colors[i % colors.Length], 2f);
            g.DrawRectangle(pen, bounds.X + 1, bounds.Y + 1, Math.Max(1, bounds.Width - 3), Math.Max(1, bounds.Height - 3));
        }
    }

    private bool TryHighlightBounds(SpreadsheetHighlight highlight, out Rectangle bounds)
    {
        bounds = Rectangle.Empty;
        var found = false;
        var left = 0;
        var top = 0;
        var right = 0;
        var bottom = 0;
        foreach (var row in _rows)
        {
            if (row.Index < highlight.Row1 || row.Index > highlight.Row2)
            {
                continue;
            }

            foreach (var column in _columns)
            {
                if (column.Index < highlight.Column1 || column.Index > highlight.Column2)
                {
                    continue;
                }

                var cell = CellBounds(row, column);
                if (!found)
                {
                    left = cell.Left;
                    top = cell.Top;
                    right = cell.Right;
                    bottom = cell.Bottom;
                    found = true;
                }
                else
                {
                    left = Math.Min(left, cell.Left);
                    top = Math.Min(top, cell.Top);
                    right = Math.Max(right, cell.Right);
                    bottom = Math.Max(bottom, cell.Bottom);
                }
            }
        }

        if (!found)
        {
            return false;
        }

        bounds = Rectangle.FromLTRB(left, top, right, bottom);
        return true;
    }

    private void DrawFillPreview(Graphics g, Pen pen)
    {
        var destination = FillDestination();
        if (!TryCellBounds(destination.Top, destination.Left, out var topLeft)
            || !TryCellBounds(destination.Bottom, destination.Right, out var bottomRight))
        {
            return;
        }

        var left = Math.Min(topLeft.Left, bottomRight.Left);
        var top = Math.Min(topLeft.Top, bottomRight.Top);
        var right = Math.Max(topLeft.Right, bottomRight.Right);
        var bottom = Math.Max(topLeft.Bottom, bottomRight.Bottom);
        using var preview = new Pen(pen.Color, 1f) { DashStyle = DashStyle.Dash };
        g.DrawRectangle(preview, left, top, Math.Max(1, right - left - 1), Math.Max(1, bottom - top - 1));
    }

    private Cursor ResizeCursor(Point point)
    {
        if (_owner.ShowColumnHeaders && point.Y < ColumnHeader)
        {
            for (var i = 0; i < _columns.Count; i++)
            {
                if (Math.Abs(point.X - (_columns[i].Start + _columns[i].Size)) <= Px(4))
                {
                    return Cursors.SizeWE;
                }
            }
        }

        if (_owner.ShowRowHeaders)
        {
            for (var i = 0; i < _rows.Count; i++)
            {
                if (Math.Abs(point.Y - (_rows[i].Start + _rows[i].Size)) <= Px(4))
                {
                    return Cursors.SizeNS;
                }
            }
        }

        return Cursors.Default;
    }

    private bool TryCellBounds(int row, int column, out Rectangle bounds)
    {
        bounds = Rectangle.Empty;
        SpreadsheetSlot rowSlot = default;
        SpreadsheetSlot columnSlot = default;
        var foundRow = false;
        var foundColumn = false;
        for (var i = 0; i < _rows.Count; i++)
        {
            if (_rows[i].Index == row)
            {
                rowSlot = _rows[i];
                foundRow = true;
                break;
            }
        }

        for (var i = 0; i < _columns.Count; i++)
        {
            if (_columns[i].Index == column)
            {
                columnSlot = _columns[i];
                foundColumn = true;
                break;
            }
        }

        if (!foundRow || !foundColumn)
        {
            return false;
        }

        bounds = CellBounds(rowSlot, columnSlot);
        return true;
    }

    private Rectangle CellBounds(SpreadsheetSlot row, SpreadsheetSlot column) =>
        new Rectangle(column.Start, row.Start, column.Size, row.Size);

    private Rectangle HeaderBounds(SpreadsheetSlot slot, bool column)
    {
        if (column)
        {
            return new Rectangle(slot.Start, 0, slot.Size, ColumnHeader);
        }

        return new Rectangle(RowHeaderLeft(), slot.Start, RowHeader, slot.Size);
    }

    private Rectangle MergeBounds(SpreadsheetSlot row, SpreadsheetSlot column, KryptonSpreadsheetAddress address)
    {
        var bounds = CellBounds(row, column);
        var sheet = _owner.ActiveWorksheet;
        if (sheet == null)
        {
            return bounds;
        }

        for (var i = 0; i < sheet.MergedRanges.Count; i++)
        {
            var merge = sheet.MergedRanges[i];
            if (!merge.Contains(address) || address.Row != merge.Top || address.Column != merge.Left)
            {
                continue;
            }

            var right = bounds.Right;
            var bottom = bounds.Bottom;
            for (var c = 0; c < _columns.Count; c++)
            {
                if (_columns[c].Index > merge.Left && _columns[c].Index <= merge.Right)
                {
                    right = Math.Max(right, _columns[c].Start + _columns[c].Size);
                }
            }

            for (var r = 0; r < _rows.Count; r++)
            {
                if (_rows[r].Index > merge.Top && _rows[r].Index <= merge.Bottom)
                {
                    bottom = Math.Max(bottom, _rows[r].Start + _rows[r].Size);
                }
            }

            return Rectangle.FromLTRB(bounds.Left, bounds.Top, right, bottom);
        }

        return bounds;
    }

    private bool CoveredByEarlierMerge(KryptonSpreadsheetAddress address)
    {
        var sheet = _owner.ActiveWorksheet;
        if (sheet == null)
        {
            return false;
        }

        for (var i = 0; i < sheet.MergedRanges.Count; i++)
        {
            var merge = sheet.MergedRanges[i];
            if (merge.Contains(address) && (address.Row != merge.Top || address.Column != merge.Left))
            {
                return true;
            }
        }

        return false;
    }

    private bool RowVisible(int row)
    {
        for (var i = 0; i < _rows.Count; i++)
        {
            if (_rows[i].Index == row)
            {
                return true;
            }
        }

        return false;
    }

    private bool ColumnVisible(int column)
    {
        for (var i = 0; i < _columns.Count; i++)
        {
            if (_columns[i].Index == column)
            {
                return true;
            }
        }

        return false;
    }

    private string _activeFormula(KryptonSpreadsheetWorksheet sheet)
    {
        var formula = sheet.GetFormula(_active);
        return string.IsNullOrEmpty(formula) ? sheet.GetDisplayText(_active) : formula;
    }

    private Font CreateFont(KryptonSpreadsheetStyle style, out bool owned)
    {
        owned = false;
        var styleBits = FontStyle.Regular;
        if (style.Bold)
        {
            styleBits |= FontStyle.Bold;
        }

        if (style.Italic)
        {
            styleBits |= FontStyle.Italic;
        }

        if (style.Underline)
        {
            styleBits |= FontStyle.Underline;
        }

        if (style.Strikethrough)
        {
            styleBits |= FontStyle.Strikeout;
        }

        var size = Math.Max(1f, style.FontSize * Zoom);
        if (styleBits == FontStyle.Regular && Math.Abs(size - Font.Size) < 0.1f && string.Equals(style.FontName, Font.FontFamily.Name, StringComparison.OrdinalIgnoreCase))
        {
            return Font;
        }

        try
        {
            owned = true;
            return new Font(string.IsNullOrEmpty(style.FontName) ? Font.Name : style.FontName, size, styleBits, GraphicsUnit.Point);
        }
        catch (ArgumentException)
        {
            owned = false;
            return Font;
        }
    }

    private static StringAlignment Horizontal(KryptonSpreadsheetStyle style, KryptonSpreadsheetValue value)
    {
        var align = style.HorizontalAlignment;
        if (align == KryptonSpreadsheetHorizontalAlignment.General)
        {
            if (value.Kind == KryptonSpreadsheetValueKind.Number || value.Kind == KryptonSpreadsheetValueKind.DateTime)
            {
                return StringAlignment.Far;
            }

            if (value.Kind == KryptonSpreadsheetValueKind.Boolean || value.Kind == KryptonSpreadsheetValueKind.Error)
            {
                return StringAlignment.Center;
            }

            return StringAlignment.Near;
        }

        if (align == KryptonSpreadsheetHorizontalAlignment.Center)
        {
            return StringAlignment.Center;
        }

        return align == KryptonSpreadsheetHorizontalAlignment.Right ? StringAlignment.Far : StringAlignment.Near;
    }

    private static void DrawAligned(Graphics g, string text, Font font, Brush brush, Rectangle bounds, StringFormat format, StringAlignment alignment, StringAlignment line)
    {
        format.Alignment = alignment;
        format.LineAlignment = line;
        g.DrawString(text, font, brush, bounds, format);
    }

    private static void DrawBorders(Graphics g, Rectangle bounds, KryptonSpreadsheetBorders borders, Color fallback)
    {
        if (borders == null)
        {
            return;
        }

        DrawEdge(g, borders.Left, bounds.Left, bounds.Top, bounds.Left, bounds.Bottom, fallback);
        DrawEdge(g, borders.Right, bounds.Right - 1, bounds.Top, bounds.Right - 1, bounds.Bottom, fallback);
        DrawEdge(g, borders.Top, bounds.Left, bounds.Top, bounds.Right, bounds.Top, fallback);
        DrawEdge(g, borders.Bottom, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1, fallback);
    }

    private static void DrawEdge(Graphics g, KryptonSpreadsheetBorderEdge edge, int x1, int y1, int x2, int y2, Color fallback)
    {
        if (edge.IsEmpty)
        {
            return;
        }

        var width = edge.Style == KryptonSpreadsheetBorderLineStyle.Thick ? 3f : edge.Style == KryptonSpreadsheetBorderLineStyle.Medium ? 2f : 1f;
        var color = edge.Color.IsEmpty ? fallback : edge.Color;
        using var pen = new Pen(color, width);
        pen.DashStyle = edge.Style == KryptonSpreadsheetBorderLineStyle.Dashed
            ? DashStyle.Dash
            : edge.Style == KryptonSpreadsheetBorderLineStyle.Dotted ? DashStyle.Dot : DashStyle.Solid;
        g.DrawLine(pen, x1, y1, x2, y2);
        if (edge.Style == KryptonSpreadsheetBorderLineStyle.Double)
        {
            g.DrawLine(pen, x1 + 2, y1 + 2, x2 + 2, y2 + 2);
        }
    }

    private int Px(int pixels)
    {
        var scale = Zoom * DeviceDpi / 96f * TouchScale;
        return Math.Max(1, (int)Math.Round(pixels * scale));
    }

    private float Zoom
    {
        get
        {
            var zoom = (float)_owner.ZoomFactor;
            return zoom < 0.25f ? 0.25f : zoom > 4f ? 4f : zoom;
        }
    }

    private static float TouchScale => KryptonManager.UseTouchscreenSupport ? KryptonManager.TouchscreenScaleFactor : 1f;

    private int ColumnHeader => _owner.ShowColumnHeaders ? Px(22) : 0;

    private int RowHeader => _owner.ShowRowHeaders ? Px(46) : 0;

    private int RowHeaderLeft() => RightToLeft == RightToLeft.Yes ? ViewRectangle().Right - RowHeader : ViewRectangle().Left;

    private int ContentLeft() => RightToLeft == RightToLeft.Yes ? ViewRectangle().Left : ViewRectangle().Left + RowHeader;

    private int ContentWidth() => Math.Max(0, ViewRectangle().Width - RowHeader);

    private Rectangle ViewRectangle()
    {
        var scroll = SystemInformation.VerticalScrollBarWidth;
        var rtl = RightToLeft == RightToLeft.Yes;
        var left = rtl ? scroll : 0;
        return new Rectangle(left, 0, Math.Max(0, Width - scroll), Math.Max(0, Height - scroll));
    }
}
