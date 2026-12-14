#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>
/// Drop-down list for <see cref="KryptonFontComboBox"/>. Rows show each family name in that face when preview is on.
/// </summary>
internal sealed class KryptonFontComboBoxDropDown : UserControl, IKryptonDropDownUserControl, IKryptonDropDownFilterable
{
    private readonly KryptonFontComboBox _owner;
    private readonly ListBox _list;
    private int _rowHeight = 22;

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonFontComboBoxDropDown"/> class.
    /// </summary>
    /// <param name="owner">Host that owns the catalog and preview cache.</param>
    public KryptonFontComboBoxDropDown(KryptonFontComboBox owner)
    {
        _owner = owner;
        _list = new ListBox
        {
            BorderStyle = BorderStyle.None,
            Dock = DockStyle.Fill,
            DrawMode = DrawMode.OwnerDrawVariable,
            IntegralHeight = false,
            TabStop = false
        };
        _list.DrawItem += OnDrawItem;
        _list.MeasureItem += OnMeasureItem;
        _list.MouseClick += OnListClick;
        _list.KeyDown += OnListKeyDown;
        Controls.Add(_list);
        KryptonManager.GlobalPaletteChanged += OnPaletteChanged;
        ApplyPalette();
    }

    /// <inheritdoc />
    public event EventHandler<KryptonDropDownCommitEventArgs>? CommitValue;

    /// <inheritdoc />
    public event EventHandler? RequestClose;

    /// <inheritdoc />
    public Size GetPreferredDropSize(Size proposedSize) => Size.Empty;

    /// <inheritdoc />
    public void OnDropDownOpening(object owner)
    {
        ApplyPalette();
        string text = _owner.Text ?? string.Empty;
        bool showAll = !_owner.FilterEnabled || string.Equals(text, _owner.SelectedFontFamilyName, StringComparison.CurrentCultureIgnoreCase);
        ApplyFilter(showAll ? string.Empty : text);
        Highlight(_owner.SelectedFontFamilyName);
    }

    /// <inheritdoc />
    public void OnDropDownOpened(object owner)
    {
    }

    /// <inheritdoc />
    public void OnDropDownClosing(object owner, ref bool cancel)
    {
    }

    /// <inheritdoc />
    public void OnDropDownClosed(object owner)
    {
    }

    /// <inheritdoc />
    public bool ApplyFilter(string text)
    {
        string previous = SelectedFamilyName();
        KryptonFontPreviewItem[] rows = KryptonFontSelectionList.Create(
            _owner.FontSource,
            text,
            _owner.ShowRecentFonts,
            _owner.ShowFavouriteFonts,
            _owner.ShowFontPreview,
            _owner.PreviewCache);
        UpdateRowHeight();
        _list.BeginUpdate();
        try
        {
            _list.Items.Clear();
            for (int i = 0; i < rows.Length; i++)
            {
                _list.Items.Add(rows[i]);
            }
        }
        finally
        {
            _list.EndUpdate();
        }

        Highlight(previous.Length > 0 ? previous : _owner.SelectedFontFamilyName);
        return CountSelectable() > 0;
    }

    /// <inheritdoc />
    public void NavigateSelection(int direction)
    {
        if (_list.Items.Count == 0 || direction == 0)
        {
            return;
        }

        int step = direction < 0 ? -1 : 1;
        int index = _list.SelectedIndex;
        if (index < 0)
        {
            index = step > 0 ? -1 : _list.Items.Count;
        }

        for (int i = index + step; i >= 0 && i < _list.Items.Count; i += step)
        {
            if (IsSelectable(i))
            {
                _list.SelectedIndex = i;
                return;
            }
        }
    }

    /// <inheritdoc />
    public bool CommitSelection()
    {
        string name = SelectedFamilyName();
        if (name.Length == 0)
        {
            return false;
        }

        CommitValue?.Invoke(this, new KryptonDropDownCommitEventArgs(name, name));
        return true;
    }

    /// <summary>Selects the first family whose name starts with the typed prefix.</summary>
    /// <param name="prefix">Characters typed while filtering is off.</param>
    public void SelectPrefix(string prefix)
    {
        if (string.IsNullOrEmpty(prefix))
        {
            return;
        }

        IReadOnlyList<string> names = _owner.FontSource.FontNames;
        for (int i = 0; i < names.Count; i++)
        {
            if (names[i].StartsWith(prefix, StringComparison.CurrentCultureIgnoreCase))
            {
                CommitValue?.Invoke(this, new KryptonDropDownCommitEventArgs(names[i], names[i]));
                return;
            }
        }
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            KryptonManager.GlobalPaletteChanged -= OnPaletteChanged;
            _list.DrawItem -= OnDrawItem;
            _list.MeasureItem -= OnMeasureItem;
            _list.MouseClick -= OnListClick;
            _list.KeyDown -= OnListKeyDown;
        }

        base.Dispose(disposing);
    }

    private void OnPaletteChanged(object? sender, EventArgs e)
    {
        if (IsDisposed)
        {
            return;
        }

        ApplyPalette();
        _list.Invalidate();
    }

    private void ApplyPalette()
    {
        PaletteBase? palette = KryptonManager.CurrentGlobalPalette;
        if (palette == null)
        {
            return;
        }

        Color back = palette.GetBackColor1(PaletteBackStyle.InputControlStandalone, PaletteState.Normal);
        Color fore = palette.GetContentShortTextColor1(PaletteContentStyle.InputControlStandalone, PaletteState.Normal);
        BackColor = back;
        _list.BackColor = back;
        _list.ForeColor = fore;
    }

    private void UpdateRowHeight()
    {
        Font measure = UiFont();
        Font? created = null;
        if (_owner.ShowFontPreview)
        {
            try
            {
                created = new Font(FontFamily.GenericSansSerif, _owner.PreviewFontSize, FontStyle.Regular, GraphicsUnit.Point);
                measure = created;
            }
            catch (ArgumentException)
            {
                measure = UiFont();
            }
        }

        try
        {
            _rowHeight = Math.Max(TextRenderer.MeasureText(@"Ag", measure).Height + 8, 18);
        }
        finally
        {
            created?.Dispose();
        }
    }

    private Font UiFont()
    {
        PaletteBase? palette = KryptonManager.CurrentGlobalPalette;
        Font? paletteFont = palette?.GetContentShortTextFont(PaletteContentStyle.InputControlStandalone, PaletteState.Normal);
        return paletteFont ?? _owner.Font;
    }

    private void OnMeasureItem(object? sender, MeasureItemEventArgs e)
    {
        e.ItemHeight = _rowHeight;
    }

    private void OnDrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= _list.Items.Count)
        {
            return;
        }

        var preview = _list.Items[e.Index] as IKryptonFontPreviewItem;
        if (preview == null)
        {
            return;
        }

        PaletteBase? palette = KryptonManager.CurrentGlobalPalette;
        bool selected = !preview.IsHeading && (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        PaletteState state = preview.IsHeading || !_owner.Enabled ? PaletteState.Disabled : selected ? PaletteState.Tracking : PaletteState.Normal;
        Color back = palette != null
            ? palette.GetBackColor1(selected ? PaletteBackStyle.ButtonListItem : PaletteBackStyle.InputControlStandalone, state)
            : selected ? SystemColors.Highlight : _list.BackColor;
        Color fore = palette != null
            ? palette.GetContentShortTextColor1(selected ? PaletteContentStyle.ButtonListItem : PaletteContentStyle.InputControlStandalone, state)
            : selected ? SystemColors.HighlightText : _list.ForeColor;
        Font drawFont = preview.UsePreviewFont && preview.PreviewFont != null ? preview.PreviewFont : UiFont();

        using (var brush = new SolidBrush(back))
        {
            e.Graphics.FillRectangle(brush, e.Bounds);
        }

        if (preview.IsHeading && e.Bounds.Width > 0)
        {
            Color line = palette != null
                ? palette.GetBorderColor1(PaletteBorderStyle.InputControlStandalone, PaletteState.Normal)
                : SystemColors.ControlDark;
            using (var pen = new Pen(line))
            {
                e.Graphics.DrawLine(pen, e.Bounds.Left, e.Bounds.Top, e.Bounds.Right, e.Bounds.Top);
            }
        }

        Rectangle textRect = e.Bounds;
        textRect.X += 4;
        textRect.Width -= 6;
        TextFormatFlags flags = TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
        if (RightToLeft == RightToLeft.Yes)
        {
            flags |= TextFormatFlags.Right;
        }

        TextRenderer.DrawText(e.Graphics, preview.FamilyName, drawFont, textRect, fore, back, flags);
        if (selected)
        {
            e.DrawFocusRectangle();
        }
    }

    private void OnListClick(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left)
        {
            return;
        }

        int index = _list.IndexFromPoint(e.Location);
        if (index >= 0 && IsSelectable(index))
        {
            _list.SelectedIndex = index;
            CommitSelection();
        }
    }

    private void OnListKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
        {
            RequestClose?.Invoke(this, EventArgs.Empty);
            e.Handled = true;
            return;
        }

        if (e.KeyCode == Keys.Enter)
        {
            CommitSelection();
            e.Handled = true;
        }
    }

    private void Highlight(string familyName)
    {
        if (familyName.Length == 0)
        {
            _list.SelectedIndex = -1;
            return;
        }

        for (int i = 0; i < _list.Items.Count; i++)
        {
            var preview = _list.Items[i] as IKryptonFontPreviewItem;
            if (preview != null && !preview.IsHeading && string.Equals(preview.FamilyName, familyName, StringComparison.CurrentCultureIgnoreCase))
            {
                _list.SelectedIndex = i;
                return;
            }
        }

        _list.SelectedIndex = -1;
    }

    private string SelectedFamilyName()
    {
        if (!IsSelectable(_list.SelectedIndex))
        {
            return string.Empty;
        }

        var preview = _list.Items[_list.SelectedIndex] as IKryptonFontPreviewItem;
        return preview == null ? string.Empty : preview.FamilyName;
    }

    private bool IsSelectable(int index)
    {
        if (index < 0 || index >= _list.Items.Count)
        {
            return false;
        }

        var preview = _list.Items[index] as IKryptonFontPreviewItem;
        return preview != null && !preview.IsHeading;
    }

    private int CountSelectable()
    {
        int count = 0;
        for (int i = 0; i < _list.Items.Count; i++)
        {
            if (IsSelectable(i))
            {
                count++;
            }
        }

        return count;
    }
}
