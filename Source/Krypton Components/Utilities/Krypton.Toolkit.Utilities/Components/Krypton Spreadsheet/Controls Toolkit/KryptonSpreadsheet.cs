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
/// Palette-aware spreadsheet. The grid is a view over <see cref="Workbook"/> and paints only the visible window.
/// Selection is one rectangle. Non-contiguous selections are not supported.
/// </summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(Panel))]
[DefaultEvent(nameof(SelectionChanged))]
[DefaultProperty(nameof(ZoomFactor))]
[DesignerCategory(@"code")]
[Designer("Krypton.Toolkit.Utilities.KryptonSpreadsheetDesigner, " + KryptonWinFormsDesignerSdk.AssemblyName)]
[Description("Displays a workbook of worksheets, values, and formulas.")]
public class KryptonSpreadsheet : VisualPanel
{
    /// <summary>Clipboard format that keeps formulas and style indexes for a later paste in this process.</summary>
    public const string ClipboardFormat = "Krypton.Spreadsheet.Cells";

    private readonly KryptonSpreadsheetStrings _strings = new KryptonSpreadsheetStrings();
    private readonly Panel _top = new Panel();
    private readonly Panel _bottom = new Panel();
    private readonly KryptonTextBox _name = new KryptonTextBox();
    private readonly KryptonTextBox _formula = new KryptonTextBox();
    private readonly FlowLayoutPanel _tabs = new FlowLayoutPanel();
    private readonly KryptonLabel _status = new KryptonLabel();
    private readonly KryptonSpreadsheetGrid _grid;
    private KryptonSpreadsheetWorkbook? _workbook;
    private bool _sync;
    private bool _formulaDirty;
    private string? _filePath = string.Empty;
    private static string _clipboardPayload = string.Empty;
    private static KryptonSpreadsheetWorkbook? _clipboardWorkbook;

    /// <summary>Creates a spreadsheet with a new workbook and one sheet.</summary>
    public KryptonSpreadsheet()
    {
        SetStyle(ControlStyles.Selectable | ControlStyles.ResizeRedraw, true);
        _workbook = new KryptonSpreadsheetWorkbook();
        _grid = new KryptonSpreadsheetGrid(this);
        _grid.SelectionChanged += OnGridSelectionChanged;
        _grid.MouseWheel += OnGridWheel;
        Size = new Size(640, 400);
        _name.TabIndex = 0;
        _formula.TabIndex = 1;
        _name.KeyDown += OnNameKeyDown;
        _formula.KeyDown += OnFormulaKeyDown;
        _formula.TextChanged += OnFormulaTextChanged;
        _formula.Leave += OnFormulaLeave;
        _tabs.WrapContents = false;
        _tabs.AutoScroll = true;
        _tabs.FlowDirection = FlowDirection.LeftToRight;
        _top.Controls.Add(_name);
        _top.Controls.Add(_formula);
        _bottom.Controls.Add(_tabs);
        _bottom.Controls.Add(_status);
        Controls.Add(_grid);
        Controls.Add(_top);
        Controls.Add(_bottom);
        Attach(_workbook);
        UpdateChrome();
    }

    /// <summary>Localisable command and status text.</summary>
    [Category(@"Appearance")]
    [Description(@"Localisable command and status text.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonSpreadsheetStrings Strings => _strings;

    /// <summary>Gets or sets the workbook. The control calls it on the UI thread.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public KryptonSpreadsheetWorkbook? Workbook
    {
        get => _workbook;
        set
        {
            ThrowHelper.ThrowIfNull(value);
            if (ReferenceEquals(value, _workbook))
            {
                return;
            }

            Detach(_workbook);
            _workbook = value;
            Attach(_workbook);
            _grid.Select(new KryptonSpreadsheetAddress(1, 1), false);
            OnWorkbookChanged(EventArgs.Empty);
        }
    }

    /// <summary>Gets the active worksheet.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public KryptonSpreadsheetWorksheet? ActiveWorksheet => _workbook?.ActiveWorksheet;

    /// <summary>Gets or sets the active cell. The setter replaces the selection with that cell.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public KryptonSpreadsheetAddress ActiveCell
    {
        get => _grid.Active;
        set => _grid.Select(value, false);
    }

    /// <summary>Gets or sets the selected rectangle. The setter selects that range and moves the active cell to its end.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public KryptonSpreadsheetRange SelectedRange
    {
        get => _grid.Selection;
        set => _grid.SelectRange(value.Start, value.End);
    }

    /// <summary>Gets or sets a value indicating that the user cannot change cells.</summary>
    [Category(@"Behavior")]
    [DefaultValue(false)]
    public bool ReadOnly { get; set; }

    /// <summary>Gets or sets a value indicating that typing and the formula bar can change cells.</summary>
    [Category(@"Behavior")]
    [DefaultValue(true)]
    public bool AllowEditing { get; set; } = true;

    /// <summary>Gets or sets a value indicating that paste and clear may change formatting.</summary>
    [Category(@"Behavior")]
    [DefaultValue(true)]
    public bool AllowFormatting { get; set; } = true;

    /// <summary>Gets or sets a value indicating that sheet tabs can insert, rename, delete, and hide sheets.</summary>
    [Category(@"Behavior")]
    [DefaultValue(true)]
    public bool AllowWorksheetManagement { get; set; } = true;

    /// <summary>Gets or sets a value indicating that the sort commands are available.</summary>
    [Category(@"Behavior")]
    [DefaultValue(true)]
    public bool AllowSorting { get; set; } = true;

    /// <summary>Gets or sets a value indicating that the filter commands are available.</summary>
    [Category(@"Behavior")]
    [DefaultValue(true)]
    public bool AllowFiltering { get; set; } = true;

    /// <summary>Gets or sets a value indicating that the formula bar is visible.</summary>
    [Category(@"Appearance")]
    [DefaultValue(true)]
    public bool ShowFormulaBar
    {
        get => _showFormulaBar;
        set { _showFormulaBar = value; PerformLayout(); }
    }

    /// <summary>Gets or sets a value indicating that the name box is visible.</summary>
    [Category(@"Appearance")]
    [DefaultValue(true)]
    public bool ShowNameBox
    {
        get => _showNameBox;
        set { _showNameBox = value; PerformLayout(); }
    }

    /// <summary>Gets or sets a value indicating that column letters are visible.</summary>
    [Category(@"Appearance")]
    [DefaultValue(true)]
    public bool ShowColumnHeaders
    {
        get => _showColumnHeaders;
        set { _showColumnHeaders = value; _grid.Invalidate(); }
    }

    /// <summary>Gets or sets a value indicating that row numbers are visible.</summary>
    [Category(@"Appearance")]
    [DefaultValue(true)]
    public bool ShowRowHeaders
    {
        get => _showRowHeaders;
        set { _showRowHeaders = value; _grid.Invalidate(); }
    }

    /// <summary>Gets or sets a value indicating that grid lines are painted.</summary>
    [Category(@"Appearance")]
    [DefaultValue(true)]
    public bool ShowGridLines
    {
        get => _showGridLines;
        set { _showGridLines = value; _grid.Invalidate(); }
    }

    /// <summary>Gets or sets a value indicating that the sheet tabs are visible.</summary>
    [Category(@"Appearance")]
    [DefaultValue(true)]
    public bool ShowSheetTabs
    {
        get => _showSheetTabs;
        set { _showSheetTabs = value; PerformLayout(); }
    }

    /// <summary>Gets or sets a value indicating that the status text is visible.</summary>
    [Category(@"Appearance")]
    [DefaultValue(true)]
    public bool ShowStatusBar
    {
        get => _showStatusBar;
        set { _showStatusBar = value; PerformLayout(); }
    }

    /// <summary>Gets or sets the default column width in pixels for the active sheet and for sheets created afterwards.</summary>
    [Category(@"Appearance")]
    [DefaultValue(64)]
    public int DefaultColumnWidth
    {
        get => _workbook?.DefaultColumnWidth ?? 64;
        set
        {
            _workbook?.DefaultColumnWidth = value < 1 ? 1 : value;
            if (_workbook != null)
            {
                ActiveWorksheet?.DefaultColumnWidth = _workbook.DefaultColumnWidth;
            }

            _grid.Invalidate();
        }
    }

    /// <summary>Gets or sets the default row height in pixels for the active sheet and for sheets created afterwards.</summary>
    [Category(@"Appearance")]
    [DefaultValue(20)]
    public int DefaultRowHeight
    {
        get => _workbook?.DefaultRowHeight ?? 20;
        set
        {
            _workbook?.DefaultRowHeight = value < 1 ? 1 : value;
            if (_workbook != null)
            {
                ActiveWorksheet?.DefaultRowHeight = _workbook.DefaultRowHeight;
            }

            _grid.Invalidate();
        }
    }

    /// <summary>Gets or sets the zoom factor. 1 is 100 percent.</summary>
    [Category(@"Appearance")]
    [DefaultValue(typeof(decimal), "1")]
    public decimal ZoomFactor
    {
        get => _zoom;
        set
        {
            var next = value < 0.25m ? 0.25m : value > 4m ? 4m : value;
            if (next == _zoom)
            {
                return;
            }

            _zoom = next;
            _grid.Invalidate();
        }
    }

    /// <summary>Gets or sets the path used by <see cref="SaveFile()"/>.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? FilePath
    {
        get => _filePath;
        set => _filePath = value ?? string.Empty;
    }

    /// <summary>Gets or sets the in-place editor. Null restores the built-in text box.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IKryptonSpreadsheetCellEditor? CellEditor
    {
        get => _grid.Editor;
        set
        {
            if (value != null)
            {
                _grid.UseEditor(value);
            }
        }
    }

    /// <summary>Gets or sets an optional per-cell paint hook.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IKryptonSpreadsheetCellRenderer CellRenderer { get; set; }

    private bool _showFormulaBar = true;
    private bool _showNameBox = true;
    private bool _showColumnHeaders = true;
    private bool _showRowHeaders = true;
    private bool _showGridLines = true;
    private bool _showSheetTabs = true;
    private bool _showStatusBar = true;
    private decimal _zoom = 1m;

    /// <summary>Raised when <see cref="Workbook"/> is replaced.</summary>
    [Category(@"Action")]
    public event EventHandler WorkbookChanged;

    /// <summary>Raised when a worksheet is added, removed, renamed, or otherwise changed.</summary>
    [Category(@"Action")]
    public event EventHandler<KryptonSpreadsheetWorksheetEventArgs> WorksheetChanged;

    /// <summary>Raised when the active worksheet changes.</summary>
    [Category(@"Action")]
    public event EventHandler<KryptonSpreadsheetWorksheetEventArgs> ActiveWorksheetChanged;

    /// <summary>Raised when the selection changes.</summary>
    [Category(@"Action")]
    public event EventHandler SelectionChanged;

    /// <summary>Raised when a cell value changes.</summary>
    [Category(@"Action")]
    public event EventHandler<KryptonSpreadsheetCellEventArgs> CellValueChanged;

    /// <summary>Raised when a cell formula changes.</summary>
    [Category(@"Action")]
    public event EventHandler<KryptonSpreadsheetCellEventArgs> CellFormulaChanged;

    /// <summary>Raised before an in-place edit. Cancel to keep the cell unchanged.</summary>
    [Category(@"Action")]
    public event EventHandler<KryptonSpreadsheetCancelEventArgs> CellBeginEdit;

    /// <summary>Raised before an edit is written. Cancel to leave the editor open.</summary>
    [Category(@"Action")]
    public event EventHandler<KryptonSpreadsheetCancelEventArgs> CellEndEdit;

    /// <summary>Raised while a cell is painted. The listener may replace the display text.</summary>
    [Category(@"Action")]
    public event EventHandler<KryptonSpreadsheetCellFormattingEventArgs> CellFormatting;

    /// <summary>Raised before a file is read. Cancel to keep the current workbook.</summary>
    [Category(@"Action")]
    public event EventHandler<KryptonSpreadsheetCancelEventArgs> WorkbookLoading;

    /// <summary>Raised after a file has been read and attached.</summary>
    [Category(@"Action")]
    public event EventHandler WorkbookLoaded;

    /// <summary>Raised before a file is written. Cancel to skip the write.</summary>
    [Category(@"Action")]
    public event EventHandler<KryptonSpreadsheetCancelEventArgs> WorkbookSaving;

    /// <summary>Raised after a file has been written.</summary>
    [Category(@"Action")]
    public event EventHandler WorkbookSaved;

    /// <summary>Raised when calculation starts.</summary>
    [Category(@"Action")]
    public event EventHandler CalculationStarted;

    /// <summary>Raised when calculation finishes.</summary>
    [Category(@"Action")]
    public event EventHandler CalculationCompleted;

    /// <summary>Raised when a formula produces an error value.</summary>
    [Category(@"Action")]
    public event EventHandler<KryptonSpreadsheetCalculationErrorEventArgs> CalculationError;

    /// <summary>Recalculates the workbook.</summary>
    public void Calculate() => _workbook?.Calculate();

    /// <summary>Undoes the last command.</summary>
    public void Undo()
    {
        _workbook?.History.Undo();
        RefreshView();
    }

    /// <summary>Redoes the last undone command.</summary>
    public void Redo()
    {
        _workbook?.History.Redo();
        RefreshView();
    }

    /// <summary>Copies the selection. Returns the internal payload and also places text on the clipboard when the clipboard is available.</summary>
    public string Copy()
    {
        var payload = BuildPayload(out var plain);
        _clipboardPayload = payload;
        _clipboardWorkbook = _workbook;
        try
        {
            var data = new DataObject();
            data.SetData(ClipboardFormat, payload);
            data.SetText(plain);
            Clipboard.SetDataObject(data, true);
        }
        catch (Exception ex) when (ex is ExternalException or ThreadStateException or InvalidOperationException)
        {
            // The payload is still returned. A session without a clipboard must not fail the copy.
        }

        return payload;
    }

    /// <summary>Copies the selection and clears it.</summary>
    public void Cut()
    {
        Copy();
        ClearSelection(KryptonSpreadsheetPasteMode.All);
    }

    /// <summary>Pastes the clipboard, or the last in-process copy when the clipboard has no spreadsheet text.</summary>
    public void Paste() => Paste(KryptonSpreadsheetPasteMode.All);

    /// <summary>Pastes using the requested mode.</summary>
    public void Paste(KryptonSpreadsheetPasteMode mode)
    {
        var text = _clipboardPayload;
        try
        {
            var data = Clipboard.GetDataObject();
            if (data != null && data.GetDataPresent(ClipboardFormat))
            {
                text = data.GetData(ClipboardFormat) as string ?? text;
            }
            else if (data != null && data.GetDataPresent(DataFormats.UnicodeText))
            {
                text = data.GetData(DataFormats.UnicodeText) as string ?? text;
            }
        }
        catch (Exception ex) when (ex is ExternalException or ThreadStateException or InvalidOperationException)
        {
        }

        PasteText(text, mode);
    }

    /// <summary>Pastes a payload or tab-separated text at the active cell.</summary>
    public void PasteText(string text, KryptonSpreadsheetPasteMode mode)
    {
        if (!AllowEditing || ReadOnly || string.IsNullOrEmpty(text) || ActiveWorksheet == null)
        {
            return;
        }

        if (mode == KryptonSpreadsheetPasteMode.Formats && !AllowFormatting)
        {
            return;
        }

        if (text.StartsWith("KSS1", StringComparison.Ordinal))
        {
            PastePayload(text, mode);
            return;
        }

        var lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
        for (var row = 0; row < lines.Length; row++)
        {
            if (row == lines.Length - 1 && lines[row].Length == 0)
            {
                break;
            }

            var cells = lines[row].Split('\t');
            for (var column = 0; column < cells.Length; column++)
            {
                var targetRow = ActiveCell.Row + row;
                var targetColumn = ActiveCell.Column + column;
                if (targetRow > KryptonSpreadsheetLimits.MaxRow || targetColumn > KryptonSpreadsheetLimits.MaxColumn)
                {
                    continue;
                }

                ApplyEdit(ActiveWorksheet, new KryptonSpreadsheetAddress(targetColumn, targetRow), cells[column]);
            }
        }

        RefreshView();
    }

    /// <summary>Clears the selected rectangle. A selection larger than the used range clears populated cells only.</summary>
    public void ClearSelection(KryptonSpreadsheetPasteMode mode)
    {
        if (!AllowEditing || ReadOnly || ActiveWorksheet == null)
        {
            return;
        }

        if (mode == KryptonSpreadsheetPasteMode.Formats && !AllowFormatting)
        {
            return;
        }

        ActiveWorksheet.Clear(SelectedRange, mode);
        RefreshView();
    }

    /// <summary>Sorts the selection, limited to the used rows and columns inside it.</summary>
    public void SortSelection(KryptonSpreadsheetSortDirection direction)
    {
        if (!AllowSorting || ActiveWorksheet == null)
        {
            return;
        }

        var range = UsedSelection();
        ActiveWorksheet.Sort(range, ActiveCell.Column < range.Left || ActiveCell.Column > range.Right ? range.Left : ActiveCell.Column, direction);
        RefreshView();
    }

    /// <summary>Filters the used rows by the active cell's display text.</summary>
    public void FilterByActiveCell()
    {
        if (!AllowFiltering || ActiveWorksheet == null)
        {
            return;
        }

        var text = ActiveWorksheet.GetDisplayText(ActiveCell);
        ActiveWorksheet.ApplyFilter(new KryptonSpreadsheetColumnFilter(ActiveCell.Column, KryptonSpreadsheetFilterOperator.Equals, text));
        RefreshView();
    }

    /// <summary>Clears the filter on the active sheet.</summary>
    public void ClearFilter()
    {
        ActiveWorksheet?.ClearFilter();
        RefreshView();
    }

    /// <summary>Finds the next cell on the active sheet.</summary>
    public bool FindNext(string text, bool matchCase)
    {
        if (ActiveWorksheet == null || !ActiveWorksheet.TryFind(text, ActiveCell, matchCase, true, true, out var found))
        {
            return false;
        }

        ActiveCell = found;
        return true;
    }

    /// <summary>Replaces on the active sheet, or across every sheet when <paramref name="workbook"/> is true.</summary>
    public int Replace(string find, string replace, bool matchCase, bool workbook)
    {
        if (!AllowEditing || ReadOnly || _workbook == null)
        {
            return 0;
        }

        var count = 0;
        if (!workbook)
        {
            count = ActiveWorksheet?.Replace(find, replace, matchCase, true, true) ?? 0;
        }
        else
        {
            for (var i = 0; i < _workbook.Worksheets.Count; i++)
            {
                count += _workbook.Worksheets[i].Replace(find, replace, matchCase, true, true);
            }
        }

        RefreshView();
        return count;
    }

    /// <summary>Shows the find and replace dialog.</summary>
    public void ShowFindReplace(bool replace)
    {
        using var form = new KryptonForm();

        // ToDo: Replace with a proper Find/Replace dialog
        form.Text = replace ? "Replace" : "Find";
        form.FormBorderStyle = FormBorderStyle.FixedDialog;
        form.StartPosition = FormStartPosition.CenterParent;
        form.ClientSize = new Size(420, replace ? 160 : 120);
        form.MaximizeBox = false;
        form.MinimizeBox = false;
        var find = new KryptonTextBox { Location = new Point(80, 16), Width = 320 };
        var replaceBox = new KryptonTextBox { Location = new Point(80, 48), Width = 320, Visible = replace };
        var match = new CheckBox { Text = @"Match case", Location = new Point(80, replace ? 80 : 48), AutoSize = true };
        var next = new KryptonButton { Text = @"Find next", Location = new Point(80, replace ? 112 : 80), AutoSize = true };
        var all = new KryptonButton { Text = @"Replace all", Location = new Point(190, 112), AutoSize = true, Visible = replace };
        next.Click += (sender, args) => FindNext(find.Text, match.Checked);
        all.Click += (sender, args) => Replace(find.Text, replaceBox.Text, match.Checked, false);
        form.Controls.Add(new Label { Text = @"Find", Location = new Point(16, 20), AutoSize = true });
        form.Controls.Add(find);
        form.Controls.Add(replaceBox);
        form.Controls.Add(match);
        form.Controls.Add(next);
        form.Controls.Add(all);
        if (replace)
        {
            form.Controls.Add(new Label { Text = @"Replace", Location = new Point(16, 52), AutoSize = true });
        }

        form.ShowDialog(FindForm());
    }

    /// <summary>Loads a workbook from a path. The extension selects the format.</summary>
    public void LoadFile(string path)
    {
        LoadFile(path, null, CancellationToken.None);
    }

    /// <summary>Loads a workbook from a path.</summary>
    public void LoadFile(string path, KryptonSpreadsheetLoadOptions? options, CancellationToken cancellation)
    {
        var args = new KryptonSpreadsheetCancelEventArgs(ActiveWorksheet, ActiveCell);
        WorkbookLoading?.Invoke(this, args);
        if (args.Cancel)
        {
            return;
        }

        Workbook = KryptonSpreadsheetWorkbook.Load(path, options, cancellation);
        FilePath = path;
        WorkbookLoaded?.Invoke(this, EventArgs.Empty);
        RefreshView();
    }

    /// <summary>Saves to <see cref="FilePath"/> when that path is set.</summary>
    public void SaveFile()
    {
        if (!string.IsNullOrEmpty(_filePath))
        {
            SaveFile(_filePath!, null, CancellationToken.None);
        }
    }

    /// <summary>Saves the workbook. The extension selects the format.</summary>
    public void SaveFile(string path, KryptonSpreadsheetSaveOptions? options, CancellationToken cancellation)
    {
        var args = new KryptonSpreadsheetCancelEventArgs(ActiveWorksheet, ActiveCell);
        WorkbookSaving?.Invoke(this, args);
        if (args.Cancel)
        {
            return;
        }

        _workbook?.Save(path, options, cancellation);
        FilePath = path;
        WorkbookSaved?.Invoke(this, EventArgs.Empty);
        UpdateChrome();
    }

    /// <summary>Creates a print document for the active sheet.</summary>
    public KryptonSpreadsheetPrintDocument CreatePrintDocument()
    {
        return new KryptonSpreadsheetPrintDocument
        {
            Worksheet = ActiveWorksheet,
            DocumentName = string.IsNullOrEmpty(_filePath) ? "Workbook" : Path.GetFileName(_filePath)
        };
    }

    /// <summary>Shows a print preview for the active sheet.</summary>
    public void ShowPrintPreview()
    {
        using var document = CreatePrintDocument();
        using var dialog = new KryptonPrintPreviewDialog();
        dialog.Document = document;
        dialog.ShowDialog(FindForm());
    }

    /// <inheritdoc />
    protected override void OnLayout(LayoutEventArgs levent)
    {
        var dpi = Math.Max(1f, DeviceDpi / 96f);
        var top = ShowFormulaBar ? (int)Math.Round(30 * dpi) : 0;
        var bottom = ShowSheetTabs || ShowStatusBar ? (int)Math.Round(28 * dpi) : 0;
        _top.Visible = top > 0;
        _bottom.Visible = bottom > 0;
        _top.SetBounds(0, 0, ClientSize.Width, top);
        _bottom.SetBounds(0, Math.Max(0, ClientSize.Height - bottom), ClientSize.Width, bottom);
        _grid.SetBounds(0, top, ClientSize.Width, Math.Max(0, ClientSize.Height - top - bottom));
        var nameWidth = ShowNameBox ? (int)Math.Round(88 * dpi) : 0;
        _name.Visible = ShowNameBox;
        _name.SetBounds(4, 3, Math.Max(0, nameWidth), Math.Max(0, top - 6));
        _formula.SetBounds(nameWidth + 8, 3, Math.Max(0, _top.Width - nameWidth - 16), Math.Max(0, top - 6));
        var statusWidth = ShowStatusBar ? (int)Math.Round(180 * dpi) : 0;
        _status.Visible = ShowStatusBar;
        _tabs.Visible = ShowSheetTabs;
        _status.SetBounds(Math.Max(0, _bottom.Width - statusWidth), 2, statusWidth, Math.Max(0, bottom - 4));
        _tabs.SetBounds(0, 0, Math.Max(0, _bottom.Width - statusWidth), bottom);
        base.OnLayout(levent);
    }

    /// <inheritdoc />
    protected override void OnPaletteChanged(EventArgs e)
    {
        base.OnPaletteChanged(e);
        var back = GetResolvedPalette().GetBackColor1(PaletteBackStyle.PanelClient, PaletteState.Normal);
        _top.BackColor = back;
        _bottom.BackColor = back;
        _tabs.BackColor = back;
        _grid.Invalidate();
    }

    /// <inheritdoc />
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if ((keyData & Keys.Control) != Keys.Control)
        {
            return base.ProcessCmdKey(ref msg, keyData);
        }

        var code = keyData & Keys.KeyCode;
        var typing = _formula.ContainsFocus || _name.ContainsFocus || _grid.IsEditing;
        if (typing && code is Keys.A or Keys.C or Keys.V or Keys.X or Keys.Z)
        {
            return base.ProcessCmdKey(ref msg, keyData);
        }

        switch (code)
        {
            case Keys.S:
                SaveFile();
                return true;
            case Keys.C:
                Copy();
                return true;
            case Keys.X:
                Cut();
                return true;
            case Keys.V:
                Paste();
                return true;
            case Keys.Z:
                Undo();
                return true;
            case Keys.Y:
                Redo();
                return true;
            case Keys.A:
                _grid.SelectRange(new KryptonSpreadsheetAddress(1, 1), new KryptonSpreadsheetAddress(KryptonSpreadsheetLimits.MaxColumn, KryptonSpreadsheetLimits.MaxRow));
                return true;
            case Keys.F:
                ShowFindReplace(false);
                return true;
            case Keys.H:
                ShowFindReplace(true);
                return true;
            case Keys.KeyCode:
            case Keys.Modifiers:
            case Keys.None:
            case Keys.LButton:
            case Keys.RButton:
            case Keys.Cancel:
            case Keys.MButton:
            case Keys.XButton1:
            case Keys.XButton2:
            case Keys.Back:
            case Keys.Tab:
            case Keys.LineFeed:
            case Keys.Clear:
            case Keys.Return:
            case Keys.ShiftKey:
            case Keys.ControlKey:
            case Keys.Menu:
            case Keys.Pause:
            case Keys.Capital:
            case Keys.KanaMode:
            case Keys.JunjaMode:
            case Keys.FinalMode:
            case Keys.HanjaMode:
            case Keys.Escape:
            case Keys.IMEConvert:
            case Keys.IMENonconvert:
            case Keys.IMEAccept:
            case Keys.IMEModeChange:
            case Keys.Space:
            case Keys.Prior:
            case Keys.Next:
            case Keys.End:
            case Keys.Home:
            case Keys.Left:
            case Keys.Up:
            case Keys.Right:
            case Keys.Down:
            case Keys.Select:
            case Keys.Print:
            case Keys.Execute:
            case Keys.Snapshot:
            case Keys.Insert:
            case Keys.Delete:
            case Keys.Help:
            case Keys.D0:
            case Keys.D1:
            case Keys.D2:
            case Keys.D3:
            case Keys.D4:
            case Keys.D5:
            case Keys.D6:
            case Keys.D7:
            case Keys.D8:
            case Keys.D9:
            case Keys.B:
            case Keys.D:
            case Keys.E:
            case Keys.G:
            case Keys.I:
            case Keys.J:
            case Keys.K:
            case Keys.L:
            case Keys.M:
            case Keys.N:
            case Keys.O:
            case Keys.P:
            case Keys.Q:
            case Keys.R:
            case Keys.T:
            case Keys.U:
            case Keys.W:
            case Keys.LWin:
            case Keys.RWin:
            case Keys.Apps:
            case Keys.Sleep:
            case Keys.NumPad0:
            case Keys.NumPad1:
            case Keys.NumPad2:
            case Keys.NumPad3:
            case Keys.NumPad4:
            case Keys.NumPad5:
            case Keys.NumPad6:
            case Keys.NumPad7:
            case Keys.NumPad8:
            case Keys.NumPad9:
            case Keys.Multiply:
            case Keys.Add:
            case Keys.Separator:
            case Keys.Subtract:
            case Keys.Decimal:
            case Keys.Divide:
            case Keys.F1:
            case Keys.F2:
            case Keys.F3:
            case Keys.F4:
            case Keys.F5:
            case Keys.F6:
            case Keys.F7:
            case Keys.F8:
            case Keys.F9:
            case Keys.F10:
            case Keys.F11:
            case Keys.F12:
            case Keys.F13:
            case Keys.F14:
            case Keys.F15:
            case Keys.F16:
            case Keys.F17:
            case Keys.F18:
            case Keys.F19:
            case Keys.F20:
            case Keys.F21:
            case Keys.F22:
            case Keys.F23:
            case Keys.F24:
            case Keys.NumLock:
            case Keys.Scroll:
            case Keys.LShiftKey:
            case Keys.RShiftKey:
            case Keys.LControlKey:
            case Keys.RControlKey:
            case Keys.LMenu:
            case Keys.RMenu:
            case Keys.BrowserBack:
            case Keys.BrowserForward:
            case Keys.BrowserRefresh:
            case Keys.BrowserStop:
            case Keys.BrowserSearch:
            case Keys.BrowserFavorites:
            case Keys.BrowserHome:
            case Keys.VolumeMute:
            case Keys.VolumeDown:
            case Keys.VolumeUp:
            case Keys.MediaNextTrack:
            case Keys.MediaPreviousTrack:
            case Keys.MediaStop:
            case Keys.MediaPlayPause:
            case Keys.LaunchMail:
            case Keys.SelectMedia:
            case Keys.LaunchApplication1:
            case Keys.LaunchApplication2:
            case Keys.OemSemicolon:
            case Keys.Oemplus:
            case Keys.Oemcomma:
            case Keys.OemMinus:
            case Keys.OemPeriod:
            case Keys.OemQuestion:
            case Keys.Oem3:
            case Keys.OemOpenBrackets:
            case Keys.OemPipe:
            case Keys.OemCloseBrackets:
            case Keys.Oem7:
            case Keys.Oem8:
            case Keys.Oem102:
            case Keys.ProcessKey:
            case Keys.Packet:
            case Keys.Attn:
            case Keys.Crsel:
            case Keys.Exsel:
            case Keys.EraseEof:
            case Keys.Play:
            case Keys.Zoom:
            case Keys.NoName:
            case Keys.Pa1:
            case Keys.OemClear:
            case Keys.Shift:
            case Keys.Control:
            case Keys.Alt:
            default:
                return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    /// <inheritdoc />
    protected override AccessibleObject CreateAccessibilityInstance() => new SpreadsheetAccessibleObject(this);

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Detach(_workbook);
        }

        base.Dispose(disposing);
    }

    internal IKryptonSpreadsheetCellEditor Editor => _grid.Editor;

    internal void RaiseBeginEdit(KryptonSpreadsheetCancelEventArgs args) => CellBeginEdit?.Invoke(this, args);

    internal void RaiseEndEdit(KryptonSpreadsheetCancelEventArgs args) => CellEndEdit?.Invoke(this, args);

    internal string PaintText(KryptonSpreadsheetWorksheet sheet, KryptonSpreadsheetAddress address)
    {
        var text = sheet.GetDisplayText(address);
        var args = new KryptonSpreadsheetCellFormattingEventArgs(sheet, address, text);
        CellFormatting?.Invoke(this, args);
        return args.Text ?? string.Empty;
    }

    internal void SyncFormulaBar(string? text, bool fromCell)
    {
        _sync = true;
        try
        {
            if (fromCell)
            {
                var sheet = ActiveWorksheet;
                text = sheet == null ? string.Empty : FormulaOrDisplay(sheet, ActiveCell);
            }

            _formula.Text = text ?? string.Empty;
            _formulaDirty = false;
            _name.Text = _grid.Selection.IsSingleCell ? ActiveCell.ToString() : _grid.Selection.ToString();
        }
        finally
        {
            _sync = false;
        }
    }

    internal void ApplyEdit(KryptonSpreadsheetWorksheet? sheet, KryptonSpreadsheetAddress address, string text)
    {
        if (sheet == null || !AllowEditing || ReadOnly)
        {
            return;
        }

        if (string.IsNullOrEmpty(text))
        {
            sheet.Clear(new KryptonSpreadsheetRange(address, address), KryptonSpreadsheetPasteMode.Values);
        }
        else if (text[0] == '=')
        {
            sheet.SetFormula(address, text);
        }
        else
        {
            sheet.SetValue(address, KryptonSpreadsheetValue.ParseInput(text, _workbook?.Culture));
        }

        _formulaDirty = false;
        RefreshView();
    }

    internal void ShowCellMenu(Point screen)
    {
        var menu = new KryptonContextMenu();
        var items = new KryptonContextMenuItems();
        menu.Items.Add(items);
        AddItem(items, _strings.Cut, (sender, args) => Cut());
        AddItem(items, _strings.Copy, (sender, args) => Copy());
        AddItem(items, _strings.Paste, (sender, args) => Paste());
        AddItem(items, _strings.PasteValues, (sender, args) => Paste(KryptonSpreadsheetPasteMode.Values));
        AddItem(items, _strings.PasteFormulas, (sender, args) => Paste(KryptonSpreadsheetPasteMode.Formulas));
        AddItem(items, _strings.PasteFormats, (sender, args) => Paste(KryptonSpreadsheetPasteMode.Formats));
        AddItem(items, _strings.ClearContents, (sender, args) => ClearSelection(KryptonSpreadsheetPasteMode.Values));
        AddItem(items, _strings.ClearFormatting, (sender, args) => ClearSelection(KryptonSpreadsheetPasteMode.Formats));
        AddItem(items, _strings.InsertRow, (sender, args) => ActiveWorksheet?.InsertRows(ActiveCell.Row, 1));
        AddItem(items, _strings.InsertColumn, (sender, args) => ActiveWorksheet?.InsertColumns(ActiveCell.Column, 1));
        AddItem(items, _strings.DeleteRow, (sender, args) => ActiveWorksheet?.DeleteRows(ActiveCell.Row, 1));
        AddItem(items, _strings.DeleteColumn, (sender, args) => ActiveWorksheet?.DeleteColumns(ActiveCell.Column, 1));
        AddItem(items, _strings.SortAscending, (sender, args) => SortSelection(KryptonSpreadsheetSortDirection.Ascending));
        AddItem(items, _strings.SortDescending, (sender, args) => SortSelection(KryptonSpreadsheetSortDirection.Descending));
        AddItem(items, _strings.FilterEquals, (sender, args) => FilterByActiveCell());
        AddItem(items, _strings.ClearFilter, (sender, args) => ClearFilter());
        menu.Show(this, screen);
    }

    private void Attach(KryptonSpreadsheetWorkbook workbook)
    {
        workbook.WorksheetChanged += OnWorksheetChanged;
        workbook.ActiveWorksheetChanged += OnActiveWorksheetChanged;
        workbook.CellValueChanged += OnCellValueChanged;
        workbook.CellFormulaChanged += OnCellFormulaChanged;
        workbook.CalculationStarted += OnCalculationStarted;
        workbook.CalculationCompleted += OnCalculationCompleted;
        workbook.CalculationError += OnCalculationError;
        RebuildTabs();
        SyncFormulaBar(null, true);
    }

    private void Detach(KryptonSpreadsheetWorkbook? workbook)
    {
        if (workbook == null)
        {
            return;
        }

        workbook.WorksheetChanged -= OnWorksheetChanged;
        workbook.ActiveWorksheetChanged -= OnActiveWorksheetChanged;
        workbook.CellValueChanged -= OnCellValueChanged;
        workbook.CellFormulaChanged -= OnCellFormulaChanged;
        workbook.CalculationStarted -= OnCalculationStarted;
        workbook.CalculationCompleted -= OnCalculationCompleted;
        workbook.CalculationError -= OnCalculationError;
    }

    private void OnWorkbookChanged(EventArgs e) => WorkbookChanged?.Invoke(this, e);

    private void OnWorksheetChanged(object? sender, KryptonSpreadsheetWorksheetEventArgs e)
    {
        RebuildTabs();
        WorksheetChanged?.Invoke(this, e);
        _grid.Invalidate();
    }

    private void OnActiveWorksheetChanged(object? sender, KryptonSpreadsheetWorksheetEventArgs e)
    {
        RebuildTabs();
        SyncFormulaBar(null, true);
        ActiveWorksheetChanged?.Invoke(this, e);
        _grid.Invalidate();
    }

    private void OnCellValueChanged(object? sender, KryptonSpreadsheetCellEventArgs e)
    {
        CellValueChanged?.Invoke(this, e);
        RefreshView();
    }

    private void OnCellFormulaChanged(object? sender, KryptonSpreadsheetCellEventArgs e)
    {
        CellFormulaChanged?.Invoke(this, e);
        RefreshView();
    }

    private void OnCalculationStarted(object? sender, EventArgs e) => CalculationStarted?.Invoke(this, e);

    private void OnCalculationCompleted(object? sender, EventArgs e)
    {
        CalculationCompleted?.Invoke(this, e);
        _grid.Invalidate();
    }

    private void OnCalculationError(object? sender, KryptonSpreadsheetCalculationErrorEventArgs e) => CalculationError?.Invoke(this, e);

    private void OnGridSelectionChanged(object? sender, EventArgs e)
    {
        SyncFormulaBar(null, true);
        UpdateChrome();
        SelectionChanged?.Invoke(this, e);
    }

    private void OnGridWheel(object? sender, MouseEventArgs e)
    {
        if ((ModifierKeys & Keys.Control) == Keys.Control)
        {
            ZoomFactor += e.Delta > 0 ? 0.1m : -0.1m;
        }
    }

    private void OnNameKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
        {
            return;
        }

        if (KryptonSpreadsheetRange.TryParse(_name.Text, out var range))
        {
            _grid.SelectRange(range.Start, range.End);
        }

        e.Handled = true;
        e.SuppressKeyPress = true;
    }

    private void OnFormulaKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter || ActiveWorksheet == null)
        {
            return;
        }

        ApplyEdit(ActiveWorksheet, ActiveCell, _formula.Text);
        _grid.Focus();
        e.Handled = true;
        e.SuppressKeyPress = true;
    }

    private void OnFormulaTextChanged(object? sender, EventArgs e)
    {
        if (!_sync)
        {
            _formulaDirty = true;
        }
    }

    private void OnFormulaLeave(object? sender, EventArgs e)
    {
        if (_formulaDirty && ActiveWorksheet != null)
        {
            ApplyEdit(ActiveWorksheet, ActiveCell, _formula.Text);
        }
    }

    private void RefreshView()
    {
        if (!_grid.IsEditing)
        {
            SyncFormulaBar(null, true);
        }

        UpdateChrome();
        _grid.Invalidate();
    }

    private void UpdateChrome()
    {
        var range = _grid.Selection;
        var label = range.IsSingleCell ? ActiveCell.ToString() : range.ToString();
        var modified = _workbook is { IsModified: true } ? "*" : string.Empty;
        _status.Values.Text = label + @"  " + _strings.Ready + modified;
    }

    private void RebuildTabs()
    {
        _tabs.SuspendLayout();
        _tabs.Controls.Clear();
        for (var i = 0; i < _workbook?.Worksheets.Count; i++)
        {
            var sheet = _workbook.Worksheets[i];
            if (sheet.IsHidden)
            {
                continue;
            }

            var button = new KryptonCheckButton
            {
                Text = sheet.Name,
                AutoSize = false,
                Tag = sheet,
                Checked = ReferenceEquals(sheet, _workbook.ActiveWorksheet),
                Margin = new Padding(1)
            };
            var textWidth = TextRenderer.MeasureText(sheet.Name, Font).Width;
            button.Size = new Size(Math.Max(72, textWidth + 28), 24);
            button.Click += OnTabClick;
            button.MouseDoubleClick += OnTabDoubleClick;
            button.MouseUp += OnTabMouseUp;
            _tabs.Controls.Add(button);
        }

        var add = new KryptonButton { Text = @"+", AutoSize = true, Margin = new Padding(1) };
        add.Click += (sender, args) =>
        {
            if (AllowWorksheetManagement)
            {
                _workbook?.AddWorksheet();
            }
        };
        _tabs.Controls.Add(add);
        _tabs.ResumeLayout();
    }

    private void OnTabClick(object? sender, EventArgs e)
    {
        if (sender is KryptonCheckButton { Tag: KryptonSpreadsheetWorksheet sheet })
        {
            _workbook?.ActiveWorksheet = sheet;
        }
    }

    private void OnTabDoubleClick(object? sender, MouseEventArgs e)
    {
        if (!AllowWorksheetManagement || !(sender is KryptonCheckButton { Tag: KryptonSpreadsheetWorksheet sheet }))
        {
            return;
        }

        var name = Prompt(FindForm(), _strings.RenameSheet, sheet.Name);
        if (!string.IsNullOrWhiteSpace(name))
        {
            _workbook?.RenameWorksheet(sheet, name!);
        }
    }

    private void OnTabMouseUp(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Right || sender is not KryptonCheckButton { Tag: KryptonSpreadsheetWorksheet sheet } button)
        {
            return;
        }

        _workbook?.ActiveWorksheet = sheet;
        var menu = new KryptonContextMenu();
        var items = new KryptonContextMenuItems();
        menu.Items.Add(items);
        AddItem(items, _strings.InsertSheet, (s, args) =>
        {
            if (AllowWorksheetManagement)
            {
                _workbook?.AddWorksheet();
            }
        });
        AddItem(items, _strings.RenameSheet, (s, args) => OnTabDoubleClick(button, e));
        AddItem(items, _strings.DeleteSheet, (s, args) =>
        {
            if (AllowWorksheetManagement && _workbook?.Worksheets.Count > 1)
            {
                _workbook?.DeleteWorksheet(sheet);
            }
        });
        AddItem(items, _strings.HideSheet, (s, args) =>
        {
            if (AllowWorksheetManagement)
            {
                sheet.IsHidden = true;
            }
        });
        menu.Show(button, button.PointToScreen(e.Location));
    }

    private string BuildPayload(out string plain)
    {
        var sheet = ActiveWorksheet;
        var range = UsedSelection();
        var builder = new StringBuilder();
        var plainBuilder = new StringBuilder();
        builder.Append("KSS1\t").Append(range.RowCount).Append('\t').Append(range.ColumnCount).Append('\n');
        for (var row = range.Top; row <= range.Bottom; row++)
        {
            for (var column = range.Left; column <= range.Right; column++)
            {
                var address = new KryptonSpreadsheetAddress(column, row);
                var data = sheet?.TryGet(address);
                var display = sheet == null ? string.Empty : sheet.GetDisplayText(address);
                if (column > range.Left)
                {
                    plainBuilder.Append('\t');
                }

                plainBuilder.Append(display);
                if (data == null)
                {
                    continue;
                }

                builder.Append(row - range.Top).Append('\t')
                    .Append(column - range.Left).Append('\t')
                    .Append(data.StyleIndex).Append('\t')
                    .Append(Escape(data.Formula)).Append('\t')
                    .Append(Escape(data.Value.ToGeneralString(_workbook?.Culture))).Append('\n');
            }

            if (row < range.Bottom)
            {
                plainBuilder.Append('\n');
            }
        }

        plain = plainBuilder.ToString();
        return builder.ToString();
    }

    private void PastePayload(string text, KryptonSpreadsheetPasteMode mode)
    {
        var lines = text.Split('\n');
        if (lines.Length == 0 || ActiveWorksheet == null)
        {
            return;
        }

        var sameBook = ReferenceEquals(_clipboardWorkbook, _workbook);
        for (var i = 1; i < lines.Length; i++)
        {
            if (lines[i].Length == 0)
            {
                continue;
            }

            var parts = lines[i].Split('\t');
            if (parts.Length < 5 || !int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var row) || !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var column))
            {
                continue;
            }

            var targetRow = ActiveCell.Row + row;
            var targetColumn = ActiveCell.Column + column;
            if (targetRow < 1 || targetColumn < 1 || targetRow > KryptonSpreadsheetLimits.MaxRow || targetColumn > KryptonSpreadsheetLimits.MaxColumn)
            {
                continue;
            }

            var address = new KryptonSpreadsheetAddress(targetColumn, targetRow);
            if (mode == KryptonSpreadsheetPasteMode.Formats)
            {
                ApplyStyle(address, parts[2], sameBook);
                continue;
            }

            var formula = Unescape(parts[3]);
            var value = Unescape(parts[4]);
            if (mode != KryptonSpreadsheetPasteMode.Values && !string.IsNullOrEmpty(formula))
            {
                ActiveWorksheet.SetFormula(address, formula.StartsWith("=", StringComparison.Ordinal) ? formula : "=" + formula);
            }
            else if (mode != KryptonSpreadsheetPasteMode.Formats)
            {
                ApplyEdit(ActiveWorksheet, address, value);
            }

            if (mode == KryptonSpreadsheetPasteMode.All && AllowFormatting)
            {
                ApplyStyle(address, parts[2], sameBook);
            }
        }

        RefreshView();
    }

    private void ApplyStyle(KryptonSpreadsheetAddress address, string indexText, bool sameBook)
    {
        if (!AllowFormatting || !sameBook || ActiveWorksheet == null || !int.TryParse(indexText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var index))
        {
            return;
        }

        if (index < 0 || index >=   _workbook?.Styles.Count)
        {
            return;
        }

        ActiveWorksheet.SetStyle(address, _workbook?.Styles[index].Clone());
    }

    private KryptonSpreadsheetRange UsedSelection()
    {
        var range = SelectedRange;
        var sheet = ActiveWorksheet;
        if (sheet == null || range.CellCount <= 10000 || !sheet.TryGetUsedRange(out var used))
        {
            if (range.CellCount > 10000)
            {
                return new KryptonSpreadsheetRange(ActiveCell, ActiveCell);
            }

            return range;
        }

        var top = Math.Max(range.Top, used.Top);
        var bottom = Math.Min(range.Bottom, used.Bottom);
        var left = Math.Max(range.Left, used.Left);
        var right = Math.Min(range.Right, used.Right);
        if (top > bottom || left > right)
        {
            return new KryptonSpreadsheetRange(ActiveCell, ActiveCell);
        }

        return new KryptonSpreadsheetRange(new KryptonSpreadsheetAddress(left, top), new KryptonSpreadsheetAddress(right, bottom));
    }

    private static string FormulaOrDisplay(KryptonSpreadsheetWorksheet sheet, KryptonSpreadsheetAddress address)
    {
        var formula = sheet.GetFormula(address);
        return string.IsNullOrEmpty(formula) ? sheet.GetDisplayText(address) : formula;
    }

    private static string Escape(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        return text!.Replace("\\", "\\\\").Replace("\t", "\\t").Replace("\n", "\\n").Replace("\r", string.Empty);
    }

    private static string Unescape(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        return text.Replace("\\t", "\t").Replace("\\n", "\n").Replace("\\\\", "\\");
    }

    private static void AddItem(KryptonContextMenuItems items, string text, EventHandler click)
    {
        var item = new KryptonContextMenuItem { Text = text };
        item.Click += click;
        items.Items.Add(item);
    }

    private bool ShouldSerializeStrings() => !_strings.IsDefault;

    /// <summary>Restores the factory strings.</summary>
    public void ResetStrings() => _strings.Reset();

    private static string? Prompt(IWin32Window? owner, string title, string value)
    {
        using var form = new KryptonForm();
        form.Text = title;
        form.FormBorderStyle = FormBorderStyle.FixedDialog;
        form.StartPosition = FormStartPosition.CenterParent;
        form.ClientSize = new Size(360, 110);
        form.MaximizeBox = false;
        form.MinimizeBox = false;
        var box = new KryptonTextBox { Text = value ?? string.Empty, Location = new Point(12, 16), Width = 336 };
        var ok = new KryptonButton { Text = "OK", DialogResult = DialogResult.OK, Location = new Point(172, 56) };
        var cancel = new KryptonButton { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(260, 56) };
        form.Controls.Add(box);
        form.Controls.Add(ok);
        form.Controls.Add(cancel);
        form.AcceptButton = ok;
        form.CancelButton = cancel;
        var result = owner == null ? form.ShowDialog() : form.ShowDialog(owner);
        return result == DialogResult.OK ? box.Text : null;
    }

    private sealed class SpreadsheetAccessibleObject : ControlAccessibleObject
    {
        private readonly KryptonSpreadsheet _owner;
        private readonly List<SpreadsheetVisibleCell> _cells = new List<SpreadsheetVisibleCell>();

        public SpreadsheetAccessibleObject(KryptonSpreadsheet owner)
            : base(owner)
        {
            _owner = owner;
        }

        public override AccessibleRole Role => AccessibleRole.Table;

        public override string Name => string.IsNullOrEmpty(_owner.AccessibleName) ? "Cell " + _owner.ActiveCell : _owner.AccessibleName;

        public override string Value
        {
            get
            {
                var sheet = _owner.ActiveWorksheet;
                return sheet == null ? string.Empty : sheet.GetDisplayText(_owner.ActiveCell);
            }
        }

        public override int GetChildCount()
        {
            _cells.Clear();
            _owner._grid.CollectVisible(_cells);
            return _cells.Count;
        }

        public override AccessibleObject GetChild(int index)
        {
            if (index < 0 || index >= GetChildCount())
            {
                return null!;
            }

            return new CellAccessibleObject(this, _owner, _cells[index]);
        }
    }

    private sealed class CellAccessibleObject : AccessibleObject
    {
        private readonly AccessibleObject _parent;
        private readonly KryptonSpreadsheet _owner;
        private readonly SpreadsheetVisibleCell _cell;

        public CellAccessibleObject(AccessibleObject parent, KryptonSpreadsheet owner, SpreadsheetVisibleCell cell)
        {
            _parent = parent;
            _owner = owner;
            _cell = cell;
        }

        public override AccessibleObject Parent => _parent;

        public override AccessibleRole Role => _cell.Header ? AccessibleRole.ColumnHeader : AccessibleRole.Cell;

        public override string Name => _cell.Header ? _cell.Text : _cell.Address.ToString();

        public override string Value => _cell.Text;

        public override Rectangle Bounds => _owner._grid.RectangleToScreen(_cell.Bounds);
    }
}
