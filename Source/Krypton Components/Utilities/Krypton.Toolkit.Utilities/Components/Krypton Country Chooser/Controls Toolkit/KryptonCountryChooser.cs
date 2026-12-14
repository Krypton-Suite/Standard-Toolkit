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
/// Compact country selector. The closed editor shows the current country; the drop-down searches the catalog.
/// </summary>
/// <remarks>
/// <para>
/// The catalog is a <see cref="CountryRepository"/> and can be used without this control.
/// ISO alpha-2 is the selection key. <see cref="KryptonWorldMap"/> is optional and is not required for selection.
/// </para>
/// <para>
/// Keyboard: Enter or Down opens the list, Escape closes it without changing the committed country,
/// and Ctrl+Delete clears the selection when <see cref="KryptonCountryChooserValues.AllowNullSelection"/> is true.
/// </para>
/// </remarks>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(KryptonComboBox), "ToolboxBitmaps.KryptonComboBox.bmp")]
[DefaultEvent(nameof(SelectedCountryChanged))]
[DefaultProperty(nameof(Values))]
[Designer("Krypton.Toolkit.Utilities.KryptonCountryChooserDesigner, " + KryptonWinFormsDesignerSdk.AssemblyName)]
[DesignerCategory(@"code")]
[Description(@"Selects a country by name or ISO code, with optional flags and a world map.")]
public class KryptonCountryChooser : KryptonComboBoxUserControl
{
    private const int DefaultDropDownWidth = 320;
    private const int DefaultDropDownHeight = 360;

    private readonly KryptonCountryChooserDropDown _dropDown;
    private readonly ButtonSpecAny _flagButton;
    private readonly ButtonSpecAny _clearButton;
    private bool _updating;

    /// <summary>
    /// Occurs when <see cref="KryptonCountryChooserValues.SelectedCountry"/> changes, including a clear.
    /// </summary>
    [Category(@"Property Changed")]
    [Description(@"Occurs when the selected country changes.")]
    public event EventHandler? SelectedCountryChanged;

    /// <summary>
    /// Occurs when the text in the drop-down search box changes.
    /// </summary>
    [Category(@"Action")]
    [Description(@"Occurs when the drop-down search text changes.")]
    public event EventHandler? SearchTextChanged;

    /// <summary>
    /// Initialize a new instance of the <see cref="KryptonCountryChooser"/> class.
    /// </summary>
    public KryptonCountryChooser()
    {
        SetFactoryDropDown(DefaultDropDownWidth, DefaultDropDownHeight, true, true);
        Values = new KryptonCountryChooserValues(this);
        Values.Strings.PlaceholderChanged += OnPlaceholderChanged;
        Values.IncludedCountryCodes.Changed += OnFilterChanged;
        Values.ExcludedCountryCodes.Changed += OnFilterChanged;
        CueHint.CaptureFactoryCueHintText(Values.Strings.Placeholder);

        _flagButton = new ButtonSpecAny
        {
            Type = PaletteButtonSpecStyle.Generic,
            Style = PaletteButtonStyle.ButtonSpec,
            Edge = PaletteRelativeEdgeAlign.Near,
            Visible = false
        };
        _flagButton.Click += OnFlagClick;
        ButtonSpecs.Add(_flagButton);

        _clearButton = new ButtonSpecAny
        {
            Type = PaletteButtonSpecStyle.Close,
            Style = PaletteButtonStyle.ButtonSpec,
            Edge = PaletteRelativeEdgeAlign.Far,
            Visible = false
        };
        _clearButton.Click += OnClearClick;
        ButtonSpecs.Add(_clearButton);

        _dropDown = new KryptonCountryChooserDropDown(this);
        DropContent = _dropDown;
        ValueCommitted += OnValueCommitted;
        KeyDown += OnChooserKeyDown;
        ApplyChrome();
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ValueCommitted -= OnValueCommitted;
            KeyDown -= OnChooserKeyDown;
            Values.Strings.PlaceholderChanged -= OnPlaceholderChanged;
            Values.IncludedCountryCodes.Changed -= OnFilterChanged;
            Values.ExcludedCountryCodes.Changed -= OnFilterChanged;
            _flagButton.Click -= OnFlagClick;
            _clearButton.Click -= OnClearClick;
        }

        base.Dispose(disposing);
        if (disposing && !_dropDown.IsDisposed)
        {
            _dropDown.Dispose();
        }
    }
    /// <summary>Gets the selection, catalog, and chrome settings.</summary>
    [Category(@"Appearance")]
    [Description(@"Selection, catalog, and chrome for the country chooser.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonCountryChooserValues Values { get; }


    /// <summary>Builds the editor and list caption for <paramref name="country"/>.</summary>
    /// <param name="country">Country to format.</param>
    internal string FormatCountry(CountryInfo country)
    {
        ThrowHelper.ThrowIfNull(country);
        bool names = Values.ShowCountryNames;
        bool codes = Values.ShowCountryCodes;
        if (!names && !codes)
        {
            names = true;
        }

        if (names && codes)
        {
            return country.Name + @" (" + country.Alpha2Code + @")";
        }

        return names ? country.Name : country.Alpha2Code;
    }

    /// <summary>Builds the details line for <paramref name="country"/>. Empty fields are omitted.</summary>
    /// <param name="country">Country to describe.</param>
    internal string Describe(CountryInfo country)
    {
        ThrowHelper.ThrowIfNull(country);
        var parts = new List<string>(5);
        if (country.Region.Length > 0)
        {
            parts.Add(country.Subregion.Length == 0 ? country.Region : country.Region + @" / " + country.Subregion);
        }

        if (country.CurrencyCode.Length > 0)
        {
            parts.Add(country.CurrencyName.Length == 0 ? country.CurrencyCode : country.CurrencyCode + @" " + country.CurrencyName);
        }

        if (country.CallingCode.Length > 0)
        {
            parts.Add(@"+" + country.CallingCode);
        }

        parts.Add(country.Alpha3Code);
        parts.Add(country.NumericCode);
        return string.Join(@" · ", parts.ToArray());
    }

    /// <summary>Returns whether <paramref name="country"/> survives the include and exclude lists.</summary>
    /// <param name="country">Catalog entry.</param>
    internal bool Accepts(CountryInfo? country)
    {
        if (country == null || Values.ExcludedCountryCodes.ContainsCode(country.Alpha2Code))
        {
            return false;
        }

        return Values.IncludedCountryCodes.Count == 0 || Values.IncludedCountryCodes.ContainsCode(country.Alpha2Code);
    }

    internal void RaiseSearchTextChanged() => SearchTextChanged?.Invoke(this, EventArgs.Empty);

    /// <inheritdoc />
    protected override AccessibleObject CreateAccessibilityInstance() => new KryptonCountryChooserAccessibleObject(this);

    /// <summary>
    /// Hidden. The country list is fixed for this control.
    /// </summary>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new Control? DropContent
    {
        get => base.DropContent;
        set => base.DropContent = value;
    }

    internal void SetSelectedCountry(CountryInfo? value, bool raise)
    {
        if (value == null)
        {
            if (!Values.AllowNullSelection && Values.SelectedCountry != null)
            {
                ThrowHelper.ThrowArgumentException(@"This country chooser does not allow an empty selection.", nameof(value));
            }
        }
        else
        {
            CountryInfo? known = Values.Repository.GetByAlpha2(value.Alpha2Code);
            if (known == null)
            {
                ThrowHelper.ThrowArgumentException(@"The country is not in the current catalog.", nameof(value));
            }

            if (!Accepts(known))
            {
                ThrowHelper.ThrowArgumentException(@"The country is excluded by the current filters.", nameof(value));
            }

            value = known;
        }

        if (Equals(Values.SelectedCountry, value))
        {
            return;
        }

        Values.AssignSelected(value);
        _updating = true;
        try
        {
            SetCommittedValue(Values.SelectedCountry, Values.SelectedCountry == null ? string.Empty : FormatCountry(Values.SelectedCountry));
            ApplyChrome();
            _dropDown.SyncMap();
        }
        finally
        {
            _updating = false;
        }

        if (raise)
        {
            SelectedCountryChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    internal void OnRepositoryChanged()
    {
        ReconcileSelection();
        _dropDown.ApplyChrome();
    }

    internal void ApplyChrome()
    {
        CountryInfo? selected = Values.SelectedCountry;
        _clearButton.Visible = Values.ShowClearButton && Values.AllowNullSelection && selected != null;
        _clearButton.ToolTipBody = Values.ShowToolTips ? Values.Strings.Clear : string.Empty;
        Image? flag = Values.ShowFlags && selected != null
            ? CountryFlagCatalog.TryGetFlag(selected.Alpha2Code, CountryFlagCatalog.ListWidth, CountryFlagCatalog.ListHeight)
            : null;
        _flagButton.Image = flag;
        _flagButton.Visible = flag != null;
        _flagButton.ToolTipBody = Values.ShowToolTips && selected != null ? Describe(selected) : string.Empty;
        if (!_updating && selected != null)
        {
            string caption = FormatCountry(selected);
            if (!string.Equals(Text, caption, StringComparison.Ordinal))
            {
                SetCommittedValue(selected, caption);
            }
        }

        if (!DesignMode)
        {
            _dropDown.ApplyChrome();
        }
    }

    private void ReconcileSelection()
    {
        CountryInfo? selected = Values.SelectedCountry;
        if (selected == null)
        {
            return;
        }

        CountryInfo? known = Values.Repository.GetByAlpha2(selected.Alpha2Code);
        if (known == null || !Accepts(known))
        {
            bool allow = Values.AllowNullSelection;
            Values.SetAllowNullSelectionCore(true);
            try
            {
                SetSelectedCountry(null, raise: true);
            }
            finally
            {
                Values.SetAllowNullSelectionCore(allow);
            }
        }
    }

    private void OnFilterChanged(object? sender, EventArgs e)
    {
        if (Values.SelectedCountry != null && !Accepts(Values.SelectedCountry))
        {
            bool allow = Values.AllowNullSelection;
            Values.SetAllowNullSelectionCore(true);
            try
            {
                SetSelectedCountry(null, raise: true);
            }
            finally
            {
                Values.SetAllowNullSelectionCore(allow);
            }
        }

        _dropDown.ApplyChrome();
    }

    private void OnPlaceholderChanged(object? sender, EventArgs e)
    {
        CueHint.CueHintText = Values.Strings.Placeholder;
    }

    private void OnValueCommitted(object? sender, KryptonDropDownCommitEventArgs e)
    {
        if (_updating)
        {
            return;
        }

        SetSelectedCountry(e.Value as CountryInfo, raise: true);
    }

    private void OnFlagClick(object? sender, EventArgs e)
    {
        if (!IsDroppedDown)
        {
            ShowDropDown();
        }
    }

    private void OnClearClick(object? sender, EventArgs e)
    {
        if (Values.AllowNullSelection)
        {
            Values.SelectedCountry = null;
        }
    }

    private void OnChooserKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.Delete)
        {
            if (Values.AllowNullSelection)
            {
                Values.SelectedCountry = null;
            }

            e.Handled = true;
            e.SuppressKeyPress = true;
            return;
        }

        if (!IsDroppedDown)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Down)
            {
                ShowDropDown();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }

            return;
        }

        if (e.KeyCode == Keys.Home)
        {
            _dropDown.SelectEdge(false);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.End)
        {
            _dropDown.SelectEdge(true);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.PageDown)
        {
            _dropDown.MovePage(1);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.PageUp)
        {
            _dropDown.MovePage(-1);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
    }
}
