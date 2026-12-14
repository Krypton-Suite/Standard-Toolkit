#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Ribbon;

/// <summary>
/// Ribbon group combo box that selects a font family.
/// </summary>
/// <remarks>
/// <para>
/// The item is a <see cref="KryptonRibbonGroupComboBox"/>. Ribbon focus, key tips, and sizing stay on that path.
/// The list rows are painted by <see cref="KryptonComboBox"/> when the item implements the internal preview contract.
/// </para>
/// <para>
/// Family, style, and size are separate. <see cref="PreviewFontSize"/> only affects the list.
/// <see cref="CreateSelectedFont"/> returns a new <see cref="Font"/> the caller must dispose.
/// Share <see cref="FontSource"/> with <c>KryptonFontComboBox</c> when both controls should use one catalog.
/// <see cref="ListsPath"/> loads and saves the recent list and the favourite list. The catalog itself is not stored.
/// </para>
/// <para>
/// Typing filters the open list. Enter commits the highlighted family. Escape closes the list and keeps the previous family.
/// Left, Right, and Tab stay with the ribbon.
/// </para>
/// </remarks>
[ToolboxItem(false)]
[ToolboxBitmap(typeof(KryptonRibbonGroupComboBox), "ToolboxBitmaps.KryptonRibbonGroupComboBox.bmp")]
[Designer("Krypton.Ribbon.KryptonRibbonGroupComboBoxDesigner, " + KryptonWinFormsDesignerSdk.AssemblyName)]
[DesignerCategory(@"code")]
[DesignTimeVisible(false)]
[DefaultEvent(nameof(SelectedFontFamilyChanged))]
[DefaultProperty(nameof(SelectedFontFamilyName))]
public class KryptonFontRibbonComboBox : KryptonRibbonGroupComboBox
{
    private const float DefaultFontSize = 12f;
    private const int DefaultMaxRecent = 8;

    private readonly KryptonFontSelectionSource _ownedSource;
    private readonly KryptonFontPreviewCache _cache;
    private KryptonFontSelectionSource _source;
    private string _selectedName = string.Empty;
    private FontStyle _selectedStyle = FontStyle.Regular;
    private float _selectedSize = DefaultFontSize;
    private float _previewSize = DefaultFontSize;
    private bool _showPreview = true;
    private bool _showRecent = true;
    private bool _showFavourites;
    private bool _filterEnabled = true;
    private bool _updating;
    private int _navigationIndex = -1;
    private string _listsPath = string.Empty;
    private bool _writingLists;

    /// <summary>
    /// Occurs when the selected family, style, or output size changes.
    /// </summary>
    [Category(@"Property Changed")]
    [Description(@"Occurs when the selected font family, style, or size changes.")]
    public event EventHandler<KryptonFontFamilyEventArgs>? SelectedFontFamilyChanged;

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonFontRibbonComboBox"/> class.
    /// Installed fonts are not enumerated until the list is opened.
    /// </summary>
    public KryptonFontRibbonComboBox()
    {
        MinimumSize = new Size(180, 0);
        MaximumSize = new Size(180, 0);
        DropDownWidth = 280;
        DropDownHeight = 320;
        ComboBox.MaxDropDownItems = 18;
        ComboBox.Sorted = false;

        _ownedSource = new KryptonFontSelectionSource();
        _source = _ownedSource;
        _cache = new KryptonFontPreviewCache();
        _source.Changed += OnSourceChanged;
        _source.Strings.Changed += OnStringsChanged;

        DropDown += OnFontDropDown;
        DropDownClosed += OnFontDropDownClosed;
        TextUpdate += OnFontTextUpdate;
        SelectedIndexChanged += OnFontSelectedIndexChanged;
        SelectionChangeCommitted += OnFontCommitted;
        ApplyAccessibleText();
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            DropDown -= OnFontDropDown;
            DropDownClosed -= OnFontDropDownClosed;
            TextUpdate -= OnFontTextUpdate;
            SelectedIndexChanged -= OnFontSelectedIndexChanged;
            SelectionChangeCommitted -= OnFontCommitted;
            _source.Changed -= OnSourceChanged;
            _source.Strings.Changed -= OnStringsChanged;
            _cache.Dispose();
            _ownedSource.Dispose();
        }

        base.Dispose(disposing);
    }

    /// <summary>Gets or sets the hosted combo width. The default leaves room for a long family name.</summary>
    [Category(@"Layout")]
    [Description(@"Minimum width of the font combo box.")]
    [DefaultValue(typeof(Size), "180, 0")]
    public new Size MinimumSize
    {
        get => base.MinimumSize;
        set => base.MinimumSize = value;
    }

    /// <summary>Gets or sets the hosted combo width. The default matches <see cref="MinimumSize"/>.</summary>
    [Category(@"Layout")]
    [Description(@"Maximum width of the font combo box.")]
    [DefaultValue(typeof(Size), "180, 0")]
    public new Size MaximumSize
    {
        get => base.MaximumSize;
        set => base.MaximumSize = value;
    }

    /// <summary>Gets or sets the width of the open list.</summary>
    [Category(@"Behavior")]
    [Description(@"Width of the open font list.")]
    [DefaultValue(280)]
    public new int DropDownWidth
    {
        get => base.DropDownWidth;
        set => base.DropDownWidth = value;
    }

    /// <summary>Gets or sets the height of the open list.</summary>
    [Category(@"Behavior")]
    [Description(@"Height of the open font list.")]
    [DefaultValue(320)]
    public new int DropDownHeight
    {
        get => base.DropDownHeight;
        set => base.DropDownHeight = value;
    }

    /// <summary>
    /// The font list is filled by this control. It is not a free-form item collection.
    /// </summary>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new ComboBox.ObjectCollection Items => base.Items;

    /// <summary>Sorting would move section headings. The catalog is already sorted.</summary>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new bool Sorted
    {
        get => false;
        set => ComboBox.Sorted = false;
    }

    /// <summary>
    /// Gets or sets the shared catalog. Null restores the source this control created.
    /// A source this control does not own is not disposed.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public KryptonFontSelectionSource FontSource
    {
        get => _source;
        set
        {
            KryptonFontSelectionSource next = value ?? _ownedSource;
            if (ReferenceEquals(next, _source))
            {
                return;
            }

            _source.Changed -= OnSourceChanged;
            _source.Strings.Changed -= OnStringsChanged;
            _source = next;
            _source.Changed += OnSourceChanged;
            _source.Strings.Changed += OnStringsChanged;
            OnStringsChanged(this, EventArgs.Empty);
        }
    }

    /// <summary>Gets the list captions. They follow <see cref="FontSource"/>.</summary>
    [Category(@"Appearance")]
    [Description(@"Captions for recent fonts, favourites, and empty results.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    [Localizable(true)]
    public KryptonFontSelectionStrings Strings => _source.Strings;

    /// <summary>Gets or sets the selected family name. An unknown name is kept and does not throw.</summary>
    [Category(@"Appearance")]
    [Description(@"Selected font family name. An unknown name is kept and does not throw.")]
    [DefaultValue(@"")]
    public string SelectedFontFamilyName
    {
        get => _selectedName;
        set => ApplyFamily(value ?? string.Empty, true, true, true);
    }

    /// <summary>Gets or sets the style used by <see cref="CreateSelectedFont"/>. It does not change the family.</summary>
    [Category(@"Appearance")]
    [Description(@"Style applied when CreateSelectedFont is called. It does not change the selected family.")]
    [DefaultValue(FontStyle.Regular)]
    public FontStyle SelectedFontStyle
    {
        get => _selectedStyle;
        set
        {
            if (_selectedStyle == value)
            {
                return;
            }

            _selectedStyle = value;
            OnSelectedFontFamilyChanged();
        }
    }

    /// <summary>Gets or sets the point size used by <see cref="CreateSelectedFont"/>.</summary>
    [Category(@"Appearance")]
    [Description(@"Point size applied when CreateSelectedFont is called.")]
    [DefaultValue(DefaultFontSize)]
    public float SelectedFontSize
    {
        get => _selectedSize;
        set
        {
            if (value <= 0f || float.IsNaN(value) || float.IsInfinity(value))
            {
                ThrowHelper.ThrowArgumentOutOfRangeException(nameof(value), value, @"Font size must be greater than zero.");
            }

            if (Math.Abs(_selectedSize - value) < 0.01f)
            {
                return;
            }

            _selectedSize = value;
            OnSelectedFontFamilyChanged();
        }
    }

    /// <summary>Gets or sets whether list rows are drawn in their own face.</summary>
    [Category(@"Appearance")]
    [Description(@"Draw each family name in that face. The name remains the accessible text.")]
    [DefaultValue(true)]
    public bool ShowFontPreview
    {
        get => _showPreview;
        set
        {
            if (_showPreview == value)
            {
                return;
            }

            _showPreview = value;
            if (ComboBox.DroppedDown)
            {
                Rebuild(ComboBox.Text, true);
            }
            else
            {
                ShowClosedSelection();
            }
        }
    }

    /// <summary>Gets or sets the point size used only for the list preview.</summary>
    [Category(@"Appearance")]
    [Description(@"Point size used to draw family names in the drop-down.")]
    [DefaultValue(DefaultFontSize)]
    public float PreviewFontSize
    {
        get => _previewSize;
        set
        {
            if (value <= 0f || float.IsNaN(value) || float.IsInfinity(value))
            {
                ThrowHelper.ThrowArgumentOutOfRangeException(nameof(value), value, @"Preview size must be greater than zero.");
            }

            if (Math.Abs(_previewSize - value) < 0.01f)
            {
                return;
            }

            _previewSize = value;
            _cache.Size = value;
            if (ComboBox.DroppedDown)
            {
                Rebuild(ComboBox.Text, true);
            }
            else
            {
                ShowClosedSelection();
            }
        }
    }

    /// <summary>Gets or sets whether typing filters the open list.</summary>
    [Category(@"Behavior")]
    [Description(@"When true, typing filters the open list.")]
    [DefaultValue(true)]
    public bool FilterEnabled
    {
        get => _filterEnabled;
        set => _filterEnabled = value;
    }

    /// <summary>Gets or sets whether recently chosen families are pinned above the full list.</summary>
    [Category(@"Behavior")]
    [Description(@"Show recently chosen families above the full list.")]
    [DefaultValue(true)]
    public bool ShowRecentFonts
    {
        get => _showRecent;
        set
        {
            if (_showRecent == value)
            {
                return;
            }

            _showRecent = value;
            if (ComboBox.DroppedDown)
            {
                Rebuild(string.Empty, false);
            }
        }
    }

    /// <summary>Gets or sets whether favourite families are pinned above the full list.</summary>
    [Category(@"Behavior")]
    [Description(@"Show favourite families above the full list.")]
    [DefaultValue(false)]
    public bool ShowFavouriteFonts
    {
        get => _showFavourites;
        set
        {
            if (_showFavourites == value)
            {
                return;
            }

            _showFavourites = value;
            if (ComboBox.DroppedDown)
            {
                Rebuild(string.Empty, false);
            }
        }
    }

    /// <summary>Gets or sets the file that stores recent and favourite names. Empty does not read or write a file.</summary>
    [Category(@"Behavior")]
    [Description(@"File that stores recent and favourite names for FontSource. Empty does not persist.")]
    [DefaultValue("")]
    public string ListsPath
    {
        get => _listsPath;
        set
        {
            value ??= string.Empty;
            if (string.Equals(_listsPath, value, StringComparison.Ordinal))
            {
                return;
            }

            _listsPath = value;
            if (_listsPath.Length > 0 && File.Exists(_listsPath))
            {
                _writingLists = true;
                try
                {
                    _source.LoadLists(_listsPath);
                }
                finally
                {
                    _writingLists = false;
                }
            }
        }
    }

    /// <summary>Gets or sets how many recent families <see cref="FontSource"/> keeps.</summary>
    [Category(@"Behavior")]
    [Description(@"Maximum number of recent font families kept by the font source.")]
    [DefaultValue(DefaultMaxRecent)]
    public int MaxRecentFonts
    {
        get => _source.MaxRecentFonts;
        set => _source.MaxRecentFonts = value;
    }

    /// <summary>
    /// Creates a font for the current family, <see cref="SelectedFontStyle"/>, and <see cref="SelectedFontSize"/>.
    /// </summary>
    /// <returns>A new <see cref="Font"/> the caller must dispose, or null when no face can be created.</returns>
    public Font? CreateSelectedFont()
    {
        if (_selectedName.Length == 0)
        {
            return null;
        }

        return _source.CreateFont(_selectedName, _selectedSize, _selectedStyle);
    }

    /// <summary>Adds a known family to the favourite list.</summary>
    /// <param name="familyName">Catalog name.</param>
    /// <returns>true when the favourite list gained an entry.</returns>
    public bool AddFavourite(string? familyName) => _source.AddFavourite(familyName);

    /// <summary>Removes a family from the favourite list.</summary>
    /// <param name="familyName">Catalog name.</param>
    /// <returns>true when an entry was removed.</returns>
    public bool RemoveFavourite(string? familyName) => _source.RemoveFavourite(familyName);

    private bool ShouldSerializeStrings() => !Strings.IsDefault;

    private void ResetStrings() => Strings.Reset();

    private void OnFontDropDown(object? sender, EventArgs e)
    {
        if (_updating)
        {
            return;
        }

        Rebuild(string.Empty, false);
        Highlight(_selectedName);
    }

    private void OnFontDropDownClosed(object? sender, EventArgs e) => ShowClosedSelection();

    private void OnFontTextUpdate(object? sender, EventArgs e)
    {
        if (_updating || !_filterEnabled)
        {
            return;
        }

        Rebuild(ComboBox.Text, true);
    }

    private void OnFontSelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_updating)
        {
            return;
        }

        var item = ComboBox.SelectedItem as KryptonFontPreviewItem;
        if (item == null || !item.IsHeading)
        {
            _navigationIndex = ComboBox.SelectedIndex;
            return;
        }

        int current = ComboBox.SelectedIndex;
        int direction = current >= _navigationIndex ? 1 : -1;
        int next = FindSelectable(current, direction);
        _updating = true;
        try
        {
            if (next >= 0)
            {
                ComboBox.SelectedIndex = next;
                _navigationIndex = next;
            }
            else if (_navigationIndex >= 0 && _navigationIndex < ComboBox.Items.Count)
            {
                ComboBox.SelectedIndex = _navigationIndex;
            }
        }
        finally
        {
            _updating = false;
        }
    }

    private void OnFontCommitted(object? sender, EventArgs e)
    {
        if (_updating)
        {
            return;
        }

        var item = ComboBox.SelectedItem as KryptonFontPreviewItem;
        if (item == null || item.IsHeading)
        {
            return;
        }

        ApplyFamily(item.FamilyName, true, true, false);
    }

    private void ApplyFamily(string name, bool raise, bool remember, bool showClosed)
    {
        string stored = name;
        if (_source.TryResolveFamilyName(name, out string canonical))
        {
            stored = canonical;
        }

        bool changed = !string.Equals(_selectedName, stored, StringComparison.Ordinal);
        _selectedName = stored;
        if (remember && stored.Length > 0)
        {
            _source.Remember(stored);
        }

        if (showClosed)
        {
            ShowClosedSelection();
        }

        if (changed && raise)
        {
            OnSelectedFontFamilyChanged();
        }
    }

    private void ShowClosedSelection()
    {
        if (ComboBox.IsDisposed)
        {
            return;
        }

        _updating = true;
        try
        {
            ComboBox.BeginUpdate();
            ComboBox.Items.Clear();
            if (_selectedName.Length > 0)
            {
                ComboBox.Items.Add(CreateRow(_selectedName));
                ComboBox.SelectedIndex = 0;
            }

            ComboBox.Text = _selectedName;
            ComboBox.SelectionStart = ComboBox.Text.Length;
            ComboBox.SelectionLength = 0;
            _navigationIndex = ComboBox.SelectedIndex;
        }
        finally
        {
            ComboBox.EndUpdate();
            _updating = false;
        }
    }

    private void Rebuild(string? filter, bool restoreTypedText)
    {
        if (ComboBox.IsDisposed)
        {
            return;
        }

        string typed = ComboBox.Text;
        _updating = true;
        try
        {
            ComboBox.BeginUpdate();
            ComboBox.Sorted = false;
            ComboBox.Items.Clear();
            KryptonFontPreviewItem[] rows = KryptonFontSelectionList.Create(
                _source,
                filter,
                _showRecent,
                _showFavourites,
                _showPreview,
                _cache);
            for (int i = 0; i < rows.Length; i++)
            {
                ComboBox.Items.Add(rows[i]);
            }

            if (restoreTypedText)
            {
                ComboBox.Text = typed;
                ComboBox.SelectionStart = ComboBox.Text.Length;
                ComboBox.SelectionLength = 0;
                Highlight(string.Empty);
                SelectFirstSelectable();
            }
            else
            {
                Highlight(_selectedName);
            }
        }
        finally
        {
            ComboBox.EndUpdate();
            _updating = false;
        }
    }

    private KryptonFontPreviewItem CreateRow(string familyName)
    {
        Font? preview = _showPreview ? _cache.GetFont(_source, familyName) : null;
        return new KryptonFontPreviewItem(familyName, false, _showPreview, preview);
    }

    private void Highlight(string familyName)
    {
        if (familyName.Length == 0)
        {
            return;
        }

        for (int i = 0; i < ComboBox.Items.Count; i++)
        {
            var item = ComboBox.Items[i] as KryptonFontPreviewItem;
            if (item != null && !item.IsHeading && string.Equals(item.FamilyName, familyName, StringComparison.CurrentCultureIgnoreCase))
            {
                ComboBox.SelectedIndex = i;
                _navigationIndex = i;
                return;
            }
        }
    }

    private void SelectFirstSelectable()
    {
        int next = FindSelectable(-1, 1);
        if (next >= 0)
        {
            ComboBox.SelectedIndex = next;
            _navigationIndex = next;
        }
    }

    private int FindSelectable(int start, int direction)
    {
        int step = direction < 0 ? -1 : 1;
        for (int i = start + step; i >= 0 && i < ComboBox.Items.Count; i += step)
        {
            var item = ComboBox.Items[i] as KryptonFontPreviewItem;
            if (item != null && !item.IsHeading)
            {
                return i;
            }
        }

        return -1;
    }

    private void OnSourceChanged(object? sender, EventArgs e)
    {
        if (ComboBox.DroppedDown)
        {
            Rebuild(ComboBox.Text, true);
        }

        WriteLists();
    }

    private void WriteLists()
    {
        if (_writingLists || _listsPath.Length == 0)
        {
            return;
        }

        _writingLists = true;
        try
        {
            _source.SaveLists(_listsPath);
        }
        finally
        {
            _writingLists = false;
        }
    }

    private void OnStringsChanged(object? sender, EventArgs e) => ApplyAccessibleText();

    private void ApplyAccessibleText()
    {
        if (ComboBox.IsDisposed)
        {
            return;
        }

        ComboBox.AccessibleName = _source.Strings.AccessibleName;
        ComboBox.AccessibleDescription = _source.Strings.AccessibleDescription;
        ComboBox.AccessibleRole = AccessibleRole.ComboBox;
    }

    private void OnSelectedFontFamilyChanged() =>
        SelectedFontFamilyChanged?.Invoke(this, new KryptonFontFamilyEventArgs(_selectedName, _selectedStyle));
}
