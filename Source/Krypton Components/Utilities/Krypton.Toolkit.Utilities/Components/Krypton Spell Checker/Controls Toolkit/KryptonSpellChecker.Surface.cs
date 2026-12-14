#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac & Ahmed Abdelhameed, tobitege et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

public partial class KryptonSpellChecker
{
    private void OnSurfacePaint(object? sender, KryptonTextSurfacePaintEventArgs e)
    {
        if (_disposed || sender is not Control control || !_bindings.TryGetValue(control, out SpellBinding? binding) || binding.Adapter == null)
        {
            return;
        }

        if (binding.Issues.Count == 0)
        {
            return;
        }

        SpellCheckAdorner.Draw(e.Graphics, e.ClientRectangle, binding.Adapter, binding.Issues);
    }

    private void OnContextMenu(object? sender, KryptonTextContextMenuEventArgs e)
    {
        if (_disposed || sender is not Control control || !_bindings.TryGetValue(control, out SpellBinding? binding))
        {
            return;
        }

        SpellCheckIssue? issue = IssueAt(binding, e.CharIndex);
        if (issue == null)
        {
            return;
        }

        if (control is VisualControlBase visual && visual.KryptonContextMenu != null)
        {
            InjectSuggestions(visual.KryptonContextMenu, binding, issue);
            return;
        }

        ShowSuggestionMenu(control, e.ScreenLocation, binding, issue);
        e.Handled = true;
    }

    private static SpellCheckIssue? IssueAt(SpellBinding binding, int index)
    {
        for (int i = 0; i < binding.Issues.Count; i++)
        {
            SpellCheckIssue issue = binding.Issues[i];
            if (index >= issue.Start && index <= issue.Start + issue.Length)
            {
                return issue;
            }
        }

        return null;
    }

    private void InjectSuggestions(KryptonContextMenu menu, SpellBinding binding, SpellCheckIssue issue)
    {
        RemoveInjected(binding);
        KryptonContextMenuItems group = BuildSuggestionGroup(binding, issue);
        menu.Items.Insert(0, group);
        binding.InjectedMenu = menu;
        binding.InjectedSuggestions = group;
        menu.Closed += OnInjectedMenuClosed;
    }

    private void ShowSuggestionMenu(Control control, Point screenPoint, SpellBinding binding, SpellCheckIssue issue)
    {
        RemoveInjected(binding);
        var menu = new KryptonContextMenu();
        menu.Items.Add(BuildSuggestionGroup(binding, issue));
        binding.InjectedMenu = menu;
        binding.InjectedSuggestions = null;
        menu.Closed += OnOwnedMenuClosed;
        menu.Show(control, screenPoint);
    }

    private KryptonContextMenuItems BuildSuggestionGroup(SpellBinding binding, SpellCheckIssue issue)
    {
        var group = new KryptonContextMenuItems();
        string heading = issue.Kind == SpellCheckKind.Spelling
            ? _strings.Spelling
            : issue.Kind == SpellCheckKind.Contextual
                ? _strings.Contextual
                : _strings.Grammar;
        group.Items.Add(new KryptonContextMenuHeading(heading));
        if (issue.Suggestions.Count == 0)
        {
            var none = new KryptonContextMenuItem(_strings.NoSuggestions);
            none.Enabled = false;
            group.Items.Add(none);
        }
        else
        {
            int limit = Math.Min(issue.Suggestions.Count, Math.Max(0, _suggestionLimit));
            for (int i = 0; i < limit; i++)
            {
                SpellCheckSuggestion suggestion = issue.Suggestions[i];
                string label = suggestion.Replacement.Length == 0 ? @"(" + _strings.Ignore + ")" : suggestion.Replacement;
                SpellCheckSuggestion captured = suggestion;
                group.Items.Add(new KryptonContextMenuItem(label, (sender, args) => ApplySuggestion(binding.Control, issue, captured)));
            }
        }

        group.Items.Add(new KryptonContextMenuSeparator());
        if (issue.Kind == SpellCheckKind.Spelling || issue.Kind == SpellCheckKind.Contextual)
        {
            group.Items.Add(new KryptonContextMenuItem(_strings.Ignore, (sender, args) => IgnoreOnce(binding.Control, issue)));
            group.Items.Add(new KryptonContextMenuItem(_strings.IgnoreAll, (sender, args) => IgnoreWord(binding.Control, issue.Text, issue.Culture)));
        }

        if (issue.Kind == SpellCheckKind.Spelling)
        {
            group.Items.Add(new KryptonContextMenuItem(_strings.AddToPersonalDictionary, (sender, args) => AddToPersonalDictionary(issue.Text, issue.Culture)));
            group.Items.Add(new KryptonContextMenuItem(_strings.AddToCustomDictionary, (sender, args) => AddToCustomDictionary(issue.Text, issue.Culture)));
        }

        group.Items.Add(new KryptonContextMenuItem(_strings.Recheck, (sender, args) => Observe(RecheckAsync(binding.Control))));
        return group;
    }

    private void OnInjectedMenuClosed(object? sender, ToolStripDropDownClosedEventArgs e)
    {
        if (sender is not KryptonContextMenu menu)
        {
            return;
        }

        menu.Closed -= OnInjectedMenuClosed;
        foreach (KeyValuePair<Control, SpellBinding> pair in _bindings)
        {
            if (ReferenceEquals(pair.Value.InjectedMenu, menu))
            {
                RemoveInjected(pair.Value);
                break;
            }
        }
    }

    private void OnOwnedMenuClosed(object? sender, ToolStripDropDownClosedEventArgs e)
    {
        if (sender is not KryptonContextMenu menu)
        {
            return;
        }

        menu.Closed -= OnOwnedMenuClosed;
        menu.Dispose();
    }

    private void RemoveInjected(SpellBinding binding)
    {
        if (binding.InjectedMenu != null)
        {
            binding.InjectedMenu.Closed -= OnInjectedMenuClosed;
            if (binding.InjectedSuggestions != null)
            {
                binding.InjectedMenu.Items.Remove(binding.InjectedSuggestions);
            }
        }

        binding.InjectedSuggestions = null;
        binding.InjectedSeparator = null;
        binding.InjectedActions = null;
        binding.InjectedMenu = null;
    }

    private void OnClosedTextPaint(object? sender, KryptonClosedTextPaintEventArgs e)
    {
        if (_disposed || sender is not KryptonComboBox combo || !_bindings.TryGetValue(combo, out SpellBinding? binding) || binding.Issues.Count == 0)
        {
            return;
        }

        string text = binding.Adapter != null ? binding.Adapter.GetText() : combo.Text ?? string.Empty;
        if (!string.Equals(text, e.Text, StringComparison.Ordinal))
        {
            return;
        }

        DataGridViewContentAlignment alignment = e.Alignment == StringAlignment.Center
            ? DataGridViewContentAlignment.MiddleCenter
            : e.Alignment == StringAlignment.Far
                ? DataGridViewContentAlignment.MiddleRight
                : DataGridViewContentAlignment.MiddleLeft;
        SpellCheckAdorner.DrawOver(e.Graphics, e.Text, e.Font, e.Bounds, alignment, e.RightToLeft, binding.Issues, combo);
    }

    internal void PaintTextSurface(Control control, IntPtr hdc)
    {
        if (_disposed || !_bindings.TryGetValue(control, out SpellBinding? binding) || binding.Adapter == null || binding.Issues.Count == 0)
        {
            return;
        }

        bool ownDc = hdc == IntPtr.Zero;
        if (ownDc)
        {
            hdc = GetWindowDc(control.Handle);
        }

        if (hdc == IntPtr.Zero)
        {
            return;
        }

        try
        {
            using (Graphics graphics = Graphics.FromHdc(hdc))
            {
                SpellCheckAdorner.Draw(graphics, control.ClientRectangle, binding.Adapter, binding.Issues);
            }
        }
        finally
        {
            if (ownDc)
            {
                ReleaseWindowDc(control.Handle, hdc);
            }
        }
    }

    private void ScheduleGrids()
    {
        var controls = new List<Control>(_bindings.Keys);
        for (int i = 0; i < controls.Count; i++)
        {
            if (_bindings.TryGetValue(controls[i], out SpellBinding? binding) && binding.IsGrid)
            {
                ScheduleGrid(binding);
            }
        }
    }

    private void ScheduleGrid(SpellBinding binding)
    {
        if (_disposed || !binding.IsGrid || !binding.Enabled || binding.Grid == null)
        {
            return;
        }

        if (!IsEnabled(binding.Continuous, _continuousChecking) && !IsEnabled(binding.OnDemand, _onDemandChecking))
        {
            return;
        }

        binding.Timer ??= new System.Windows.Forms.Timer();
        binding.Timer.Interval = Math.Max(1, _debounceInterval);
        binding.Timer.Tag = binding;
        binding.Timer.Tick -= OnGridTick;
        binding.Timer.Tick += OnGridTick;
        binding.Timer.Stop();
        binding.Timer.Start();
    }

    private void OnGridTick(object? sender, EventArgs e)
    {
        if (sender is not System.Windows.Forms.Timer timer)
        {
            return;
        }

        timer.Stop();
        if (_disposed || timer.Tag is not SpellBinding binding)
        {
            return;
        }

        binding.Cancel?.Cancel();
        binding.Cancel?.Dispose();
        binding.Cancel = new CancellationTokenSource();
        Observe(CheckGridAsync(binding, binding.Cancel.Token));
    }

    private void OnGridScroll(object? sender, ScrollEventArgs e)
    {
        if (sender is DataGridView grid && _bindings.TryGetValue(grid, out SpellBinding? binding))
        {
            ScheduleGrid(binding);
        }
    }

    private void OnGridCellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (sender is not DataGridView grid || !_bindings.TryGetValue(grid, out SpellBinding? binding))
        {
            return;
        }

        if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
        {
            binding.CellIssues.Remove(CellKey(e.RowIndex, e.ColumnIndex));
        }

        ScheduleGrid(binding);
    }

    private void OnGridCellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || sender is not DataGridView grid || !_bindings.TryGetValue(grid, out SpellBinding? binding))
        {
            return;
        }

        if (e.ColumnIndex >= grid.Columns.Count || !IsTextColumn(grid.Columns[e.ColumnIndex]) || IsEditingCell(grid, e.RowIndex, e.ColumnIndex))
        {
            return;
        }

        if (!binding.CellIssues.TryGetValue(CellKey(e.RowIndex, e.ColumnIndex), out List<SpellCheckIssue>? issues) || issues.Count == 0)
        {
            return;
        }

        DataGridViewCellStyle style = e.CellStyle ?? grid.DefaultCellStyle;
        Font? font = style.Font ?? grid.Font;
        if (e.Graphics == null || font == null)
        {
            return;
        }

        e.Paint(e.ClipBounds, DataGridViewPaintParts.All);
        string text = Convert.ToString(e.FormattedValue) ?? string.Empty;
        var content = new Rectangle(
            e.CellBounds.X + style.Padding.Left + 2,
            e.CellBounds.Y + style.Padding.Top,
            Math.Max(1, e.CellBounds.Width - style.Padding.Horizontal - 4),
            Math.Max(1, e.CellBounds.Height - style.Padding.Vertical));
        SpellCheckAdorner.DrawOver(e.Graphics, text, font, content, style.Alignment, grid.RightToLeft == RightToLeft.Yes, issues, grid);
        e.Handled = true;
    }

    private async Task CheckGridAsync(SpellBinding binding, CancellationToken cancellationToken)
    {
        DataGridView? grid = binding.Grid;
        if (grid == null || grid.IsDisposed || _disposed || !_spellingEnabled)
        {
            return;
        }

        if (!TryResolveLanguage(binding.Language, out CultureInfo? controlLanguage, out bool invalid) || invalid)
        {
            controlLanguage = null;
        }

        if (!TryResolveLanguage(_language, out CultureInfo? componentLanguage, out bool componentInvalid) || componentInvalid)
        {
            componentLanguage = null;
        }

        CultureInfo? culture = controlLanguage ?? componentLanguage;
        if (culture == null)
        {
            return;
        }

        if (binding.GridVersion != _dictionaryVersion)
        {
            binding.CellIssues.Clear();
            binding.TextIssues.Clear();
            binding.GridVersion = _dictionaryVersion;
        }

        int first = grid.FirstDisplayedScrollingRowIndex;
        if (first < 0)
        {
            return;
        }

        int visible = grid.DisplayedRowCount(true);
        var pending = new List<GridCellText>();
        for (int row = first; row < first + visible && row < grid.Rows.Count; row++)
        {
            if (grid.Rows[row].IsNewRow)
            {
                continue;
            }

            for (int column = 0; column < grid.Columns.Count; column++)
            {
                DataGridViewColumn gridColumn = grid.Columns[column];
                if (!gridColumn.Displayed || !IsTextColumn(gridColumn) || IsEditingCell(grid, row, column))
                {
                    continue;
                }

                string text = Convert.ToString(grid.Rows[row].Cells[column].FormattedValue) ?? string.Empty;
                long key = CellKey(row, column);
                if (text.Length == 0)
                {
                    binding.CellIssues[key] = EmptyIssues;
                    continue;
                }

                string cacheKey = _dictionaryVersion.ToString(CultureInfo.InvariantCulture) + "\n" + culture.Name + "\n" + text;
                if (binding.TextIssues.TryGetValue(cacheKey, out List<SpellCheckIssue>? cached))
                {
                    binding.CellIssues[key] = cached;
                    continue;
                }

                pending.Add(new GridCellText(row, column, text, cacheKey));
            }
        }

        for (int i = 0; i < pending.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (grid.IsDisposed)
            {
                return;
            }

            GridCellText item = pending[i];
            SpellCheckResult result = await RunAsync(item.Text, null, null, culture, culture, cancellationToken).ConfigureAwait(true);
            var issues = new List<SpellCheckIssue>();
            for (int n = 0; n < result.Issues.Count; n++)
            {
                if (result.Issues[n].Kind == SpellCheckKind.Spelling || result.Issues[n].Kind == SpellCheckKind.Contextual)
                {
                    issues.Add(result.Issues[n]);
                }
            }

            binding.TextIssues[item.CacheKey] = issues;
            binding.CellIssues[CellKey(item.Row, item.Column)] = issues;
            if (!grid.IsDisposed)
            {
                grid.InvalidateCell(item.Column, item.Row);
            }
        }
    }

    private static bool IsTextColumn(DataGridViewColumn column) =>
        column is DataGridViewTextBoxColumn || column is KryptonDataGridViewTextBoxColumn;

    private static bool IsEditingCell(DataGridView grid, int row, int column) =>
        grid.IsCurrentCellInEditMode &&
        grid.CurrentCell != null &&
        grid.CurrentCell.RowIndex == row &&
        grid.CurrentCell.ColumnIndex == column;

    private static long CellKey(int row, int column) => ((long)row << 32) | (uint)column;

    [DllImport("user32.dll", EntryPoint = "GetDC")]
    private static extern IntPtr GetWindowDc(IntPtr hWnd);

    [DllImport("user32.dll", EntryPoint = "ReleaseDC")]
    private static extern int ReleaseWindowDc(IntPtr hWnd, IntPtr hDC);

    private static readonly List<SpellCheckIssue> EmptyIssues = new List<SpellCheckIssue>();

    private readonly struct GridCellText
    {
        public GridCellText(int row, int column, string text, string cacheKey)
        {
            Row = row;
            Column = column;
            Text = text;
            CacheKey = cacheKey;
        }

        public int Row { get; }

        public int Column { get; }

        public string Text { get; }

        public string CacheKey { get; }
    }

    private sealed class SpellCheckTextWindow : NativeWindow
    {
        private const int WM_PAINT = 0x000F;
        private const int WM_PRINT = 0x0317;
        private const int WM_PRINTCLIENT = 0x0318;

        private readonly KryptonSpellChecker _owner;
        private readonly Control _control;
        private bool _detached;

        public SpellCheckTextWindow(KryptonSpellChecker owner, Control control)
        {
            _owner = owner;
            _control = control;
            control.HandleCreated += OnHandleCreated;
            control.HandleDestroyed += OnHandleDestroyed;
            if (control.IsHandleCreated)
            {
                AssignHandle(control.Handle);
            }
        }

        public void Detach()
        {
            if (_detached)
            {
                return;
            }

            _detached = true;
            _control.HandleCreated -= OnHandleCreated;
            _control.HandleDestroyed -= OnHandleDestroyed;
            ReleaseHandle();
        }

        private void OnHandleCreated(object? sender, EventArgs e)
        {
            if (!_detached && _control.IsHandleCreated)
            {
                AssignHandle(_control.Handle);
            }
        }

        private void OnHandleDestroyed(object? sender, EventArgs e) => ReleaseHandle();

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (_detached)
            {
                return;
            }

            if (m.Msg == WM_PAINT)
            {
                _owner.PaintTextSurface(_control, IntPtr.Zero);
            }
            else if ((m.Msg == WM_PRINT || m.Msg == WM_PRINTCLIENT) && m.WParam != IntPtr.Zero)
            {
                _owner.PaintTextSurface(_control, m.WParam);
            }
        }
    }
}
