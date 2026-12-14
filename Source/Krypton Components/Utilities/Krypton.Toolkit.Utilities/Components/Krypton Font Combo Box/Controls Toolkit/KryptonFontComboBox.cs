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
/// Selects an installed font family. The closed editor shows the family name; the drop-down can draw that name in the face itself.
/// </summary>
/// <remarks>
/// <para>
/// Family, style, and size are separate. <see cref="PreviewFontSize"/> only affects the list.
/// <see cref="CreateSelectedFont"/> returns a new <see cref="Font"/> the caller must dispose.
/// </para>
/// <para>
/// Assign the same <see cref="FontSource"/> to a <c>KryptonFontRibbonComboBox</c> when both controls should share the catalog, recent list, and favourites.
/// Set <see cref="ListsPath"/> to save and reload those two lists. The catalog is not stored.
/// </para>
/// </remarks>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(KryptonComboBox), "ToolboxBitmaps.KryptonComboBox.bmp")]
[DefaultEvent(nameof(SelectedFontFamilyChanged))]
[DefaultProperty(nameof(SelectedFontFamilyName))]
[Designer("Krypton.Toolkit.Utilities.KryptonFontComboBoxDesigner, " + KryptonWinFormsDesignerSdk.AssemblyName)]
[DesignerCategory(@"code")]
[Description(@"Selects a font family, with optional preview, filter, recent families, and favourites.")]
public class KryptonFontComboBox : KryptonComboBoxUserControl
{
    private const int DefaultDropWidth = 280;
    private const int DefaultDropHeight = 360;
    private const float DefaultFontSize = 12f;
    private const int DefaultMaxRecent = 8;

    private readonly KryptonFontSelectionSource _ownedSource;
    private readonly KryptonFontComboBoxDropDown _dropDown;
    private readonly KryptonFontPreviewCache _previewCache;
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
    private string _prefix = string.Empty;
    private int _prefixTick;
    private string _listsPath = string.Empty;
    private bool _writingLists;

    /// <summary>
    /// Occurs when the selected family, style, or output size changes.
    /// </summary>
    [Category(@"Property Changed")]
    [Description(@"Occurs when the selected font family, style, or size changes.")]
    public event EventHandler<KryptonFontFamilyEventArgs>? SelectedFontFamilyChanged;

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonFontComboBox"/> class.
    /// Installed fonts are not enumerated until the list is opened or queried.
    /// </summary>
    public KryptonFontComboBox()
    {
        SetFactoryDropDown(DefaultDropWidth, DefaultDropHeight, true, false);
        _ownedSource = new KryptonFontSelectionSource();
        _source = _ownedSource;
        _previewCache = new KryptonFontPreviewCache();
        _source.Changed += OnSourceChanged;
        _source.Strings.Changed += OnStringsChanged;
        CueHint.CaptureFactoryCueHintText(_source.Strings.Cue);
        AccessibleRole = AccessibleRole.ComboBox;

        _dropDown = new KryptonFontComboBoxDropDown(this);
        DropContent = _dropDown;
        ValueCommitted += OnValueCommitted;
        TextChanged += OnFontTextChanged;
        KeyPress += OnFontKeyPress;
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ValueCommitted -= OnValueCommitted;
            TextChanged -= OnFontTextChanged;
            KeyPress -= OnFontKeyPress;
            _source.Changed -= OnSourceChanged;
            _source.Strings.Changed -= OnStringsChanged;
            _previewCache.Dispose();
            _ownedSource.Dispose();
        }

        base.Dispose(disposing);
        if (disposing && !_dropDown.IsDisposed)
        {
            _dropDown.Dispose();
        }
    }

    /// <summary>
    /// Gets or sets the shared catalog. Null restores the source this control created.
    /// The control does not dispose a source it does not own.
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
    [Description(@"Captions for the cue, recent fonts, favourites, and empty results.")]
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
        set => CommitFamily(value ?? string.Empty, true, true);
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
            RefreshOpenList();
        }
    }

    /// <summary>Gets or sets the point size used only for the list preview.</summary>
    [Category(@"Appearance")]
    [Description(@"Point size used to draw family names in the drop-down. It does not change the selected family.")]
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
            _previewCache.Size = value;
            RefreshOpenList();
        }
    }

    /// <summary>Gets or sets whether typing filters the list. When false, typing jumps to a matching prefix.</summary>
    [Category(@"Behavior")]
    [Description(@"When true, typing filters the list. When false, typing jumps to a family with that prefix.")]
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
            RefreshOpenList();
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
            RefreshOpenList();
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

    /// <summary>Gets the preview cache. Faces it returns are owned by the cache.</summary>
    internal KryptonFontPreviewCache PreviewCache => _previewCache;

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

    /// <inheritdoc />
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        ApplyAccessibleText();
    }

    /// <summary>
    /// Hidden. This control supplies its own font list.
    /// </summary>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new Control? DropContent
    {
        get => base.DropContent;
        set => base.DropContent = value;
    }

    private void OnValueCommitted(object? sender, KryptonDropDownCommitEventArgs e) =>
        CommitFamily(e.DisplayText ?? string.Empty, true, true);

    private void CommitFamily(string name, bool raise, bool remember)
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

        if (!string.Equals(Text, stored, StringComparison.Ordinal))
        {
            _updating = true;
            try
            {
                SetCommittedValue(stored, stored);
            }
            finally
            {
                _updating = false;
            }
        }

        if (changed && raise)
        {
            OnSelectedFontFamilyChanged();
        }
    }

    private void OnFontTextChanged(object? sender, EventArgs e)
    {
        if (_updating || !_filterEnabled || DesignMode || !IsHandleCreated)
        {
            return;
        }

        if (!IsDroppedDown)
        {
            if (Text.Length == 0 || string.Equals(Text, _selectedName, StringComparison.CurrentCultureIgnoreCase))
            {
                return;
            }

            ShowDropDown(true);
        }

        if (IsDroppedDown)
        {
            _dropDown.ApplyFilter(Text);
        }
    }

    private void OnFontKeyPress(object? sender, KeyPressEventArgs e)
    {
        if (_filterEnabled || char.IsControl(e.KeyChar) || e.Handled)
        {
            return;
        }

        int now = Environment.TickCount;
        if (unchecked(now - _prefixTick) > 800)
        {
            _prefix = string.Empty;
        }

        _prefixTick = now;
        _prefix += e.KeyChar;
        _dropDown.SelectPrefix(_prefix);
        e.Handled = true;
    }

    private void OnSourceChanged(object? sender, EventArgs e)
    {
        RefreshOpenList();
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

    private void OnStringsChanged(object? sender, EventArgs e)
    {
        if (!IsDisposed)
        {
            CueHint.CueHintText = Strings.Cue;
            ApplyAccessibleText();
        }

        RefreshOpenList();
    }

    private void ApplyAccessibleText()
    {
        if (string.IsNullOrEmpty(AccessibleName) || AccessibleName == KryptonFontSelectionStrings.DEFAULT_ACCESSIBLE_NAME)
        {
            AccessibleName = Strings.AccessibleName;
        }

        if (string.IsNullOrEmpty(AccessibleDescription) || AccessibleDescription == KryptonFontSelectionStrings.DEFAULT_ACCESSIBLE_DESCRIPTION)
        {
            AccessibleDescription = Strings.AccessibleDescription;
        }
    }

    private void RefreshOpenList()
    {
        if (IsDroppedDown)
        {
            _dropDown.ApplyFilter(Text);
        }
    }

    private void OnSelectedFontFamilyChanged() =>
        SelectedFontFamilyChanged?.Invoke(this, new KryptonFontFamilyEventArgs(_selectedName, _selectedStyle));
}
