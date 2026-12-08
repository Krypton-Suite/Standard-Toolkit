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
/// Selection, catalog, and chrome for <see cref="KryptonCountryChooser"/>.
/// </summary>
[TypeConverter(typeof(ExpandableObjectConverter))]
public class KryptonCountryChooserValues : Storage
{
    private readonly KryptonCountryChooser _owner;
    private readonly KryptonCountryChooserStrings _strings;
    private readonly CountryCodeCollection _included;
    private readonly CountryCodeCollection _excluded;
    private CountryRepository _repository;
    private CountryInfo? _selected;
    private bool _allowNullSelection = true;
    private bool _showFlags = true;
    private bool _showCountryNames = true;
    private bool _showCountryCodes;
    private bool _showToolTips = true;
    private bool _showSearchBox = true;
    private bool _showClearButton = true;
    private bool _autoCloseOnSelection = true;
    private bool _showWorldMap;
    private bool _mapColorCountries;
    private bool _mapAllowZoom;
    private bool _mapShowSatellite;
    private int _maxVisibleItems = 12;
    private int _mapWidth = 280;
    private int _mapHeight = 180;
    private CountryMapPlacement _mapPlacement = CountryMapPlacement.Right;

    /// <summary>
    /// Initialize a new instance of the <see cref="KryptonCountryChooserValues"/> class.
    /// </summary>
    /// <param name="owner">Chooser that applies these values.</param>
    public KryptonCountryChooserValues(KryptonCountryChooser owner)
    {
        _owner = owner;
        _repository = CountryRepository.Default;
        _strings = new KryptonCountryChooserStrings();
        _included = new CountryCodeCollection();
        _excluded = new CountryCodeCollection();
    }

    /// <summary>Gets a value indicating that every setting is still the factory default.</summary>
    [Browsable(false)]
    public override bool IsDefault =>
        _selected == null &&
        ReferenceEquals(_repository, CountryRepository.Default) &&
        _included.Count == 0 &&
        _excluded.Count == 0 &&
        _strings.IsDefault &&
        _allowNullSelection &&
        _showFlags &&
        _showCountryNames &&
        !_showCountryCodes &&
        _showToolTips &&
        _showSearchBox &&
        _showClearButton &&
        _autoCloseOnSelection &&
        !_showWorldMap &&
        !_mapColorCountries &&
        !_mapAllowZoom &&
        !_mapShowSatellite &&
        _maxVisibleItems == 12 &&
        _mapWidth == 280 &&
        _mapHeight == 180 &&
        _mapPlacement == CountryMapPlacement.Right;

    /// <summary>Gets or sets the selected country. Null clears the selection when <see cref="AllowNullSelection"/> is true.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Bindable(true)]
    public CountryInfo? SelectedCountry
    {
        get => _selected;
        set => _owner.SetSelectedCountry(value, raise: true);
    }

    /// <summary>Gets or sets the selected ISO alpha-2 code. Empty clears the selection.</summary>
    [Category(@"Data")]
    [Description(@"ISO alpha-2 code of the selected country. Empty clears the selection.")]
    [DefaultValue("")]
    public string? SelectedCountryCode
    {
        get => _selected == null ? string.Empty : _selected.Alpha2Code;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                SelectedCountry = null;
                return;
            }

            CountryInfo? country = _repository.GetByAlpha2(value);
            if (country == null)
            {
                ThrowHelper.ThrowArgumentException(@"The ISO alpha-2 code is not in the country catalog.", nameof(value));
            }

            SelectedCountry = country;
        }
    }

    /// <summary>Gets the catalog used for lookup, search, and the drop-down list.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public CountryRepository Repository
    {
        get => _repository;
        set
        {
            ThrowHelper.ThrowIfNull(value);
            if (ReferenceEquals(_repository, value))
            {
                return;
            }

            _repository = value;
            _owner.OnRepositoryChanged();
        }
    }

    /// <summary>Gets alpha-2 codes that limit the list. An empty collection shows the whole catalog.</summary>
    [Category(@"Data")]
    [Description(@"Alpha-2 codes to include. Empty shows the whole catalog. Excluded codes still win.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public CountryCodeCollection IncludedCountryCodes => _included;

    /// <summary>Gets alpha-2 codes removed from the list.</summary>
    [Category(@"Data")]
    [Description(@"Alpha-2 codes to exclude. These win over IncludedCountryCodes.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public CountryCodeCollection ExcludedCountryCodes => _excluded;

    /// <summary>Gets the localizable chrome strings. Country names are not stored here.</summary>
    [Category(@"Appearance")]
    [Description(@"Localizable chrome strings. Country names come from the catalog.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonCountryChooserStrings Strings => _strings;

    /// <summary>Gets or sets the cue shown when no country is selected.</summary>
    [Category(@"Appearance")]
    [Description(@"Cue shown when no country is selected.")]
    [Localizable(true)]
    [DefaultValue(KryptonCountryChooserStrings.DEFAULT_PLACEHOLDER)]
    public string? PlaceholderText
    {
        get => _strings.Placeholder;
        set => _strings.Placeholder = value ?? KryptonCountryChooserStrings.DEFAULT_PLACEHOLDER;
    }

    /// <summary>Gets or sets whether a null selection is allowed.</summary>
    [Category(@"Behavior")]
    [Description(@"When false, the selection cannot be cleared.")]
    [DefaultValue(true)]
    public bool AllowNullSelection
    {
        get => _allowNullSelection;
        set
        {
            _allowNullSelection = value;
            _owner.ApplyChrome();
        }
    }

    /// <summary>Gets or sets whether flag images are shown.</summary>
    [Category(@"Appearance")]
    [Description(@"Show a flag for the selected country and for each list row.")]
    [DefaultValue(true)]
    public bool ShowFlags
    {
        get => _showFlags;
        set
        {
            _showFlags = value;
            _owner.ApplyChrome();
        }
    }

    /// <summary>Gets or sets whether the display name is shown.</summary>
    [Category(@"Appearance")]
    [Description(@"Show the country display name.")]
    [DefaultValue(true)]
    public bool ShowCountryNames
    {
        get => _showCountryNames;
        set
        {
            _showCountryNames = value;
            _owner.ApplyChrome();
        }
    }

    /// <summary>Gets or sets whether the alpha-2 code is shown beside the name.</summary>
    [Category(@"Appearance")]
    [Description(@"Show the ISO alpha-2 code beside the country name.")]
    [DefaultValue(false)]
    public bool ShowCountryCodes
    {
        get => _showCountryCodes;
        set
        {
            _showCountryCodes = value;
            _owner.ApplyChrome();
        }
    }

    /// <summary>Gets or sets whether the details line and tooltips are shown.</summary>
    [Category(@"Appearance")]
    [Description(@"Show region, currency, calling code, and ISO codes for the highlighted country.")]
    [DefaultValue(true)]
    public bool ShowToolTips
    {
        get => _showToolTips;
        set
        {
            _showToolTips = value;
            _owner.ApplyChrome();
        }
    }

    /// <summary>Gets or sets whether the drop-down shows a search box.</summary>
    [Category(@"Appearance")]
    [Description(@"Show the search box in the drop-down.")]
    [DefaultValue(true)]
    public bool ShowSearchBox
    {
        get => _showSearchBox;
        set
        {
            _showSearchBox = value;
            _owner.ApplyChrome();
        }
    }

    /// <summary>Gets or sets whether the clear button is shown.</summary>
    [Category(@"Appearance")]
    [Description(@"Show a button that clears the selection.")]
    [DefaultValue(true)]
    public bool ShowClearButton
    {
        get => _showClearButton;
        set
        {
            _showClearButton = value;
            _owner.ApplyChrome();
        }
    }

    /// <summary>Gets or sets whether the drop-down closes after a country is chosen.</summary>
    [Category(@"Behavior")]
    [Description(@"Close the drop-down after a country is chosen.")]
    [DefaultValue(true)]
    public bool AutoCloseOnSelection
    {
        get => _autoCloseOnSelection;
        set => _autoCloseOnSelection = value;
    }

    /// <summary>Gets or sets how many list rows the drop-down tries to show.</summary>
    [Category(@"Behavior")]
    [Description(@"Preferred number of visible country rows.")]
    [DefaultValue(12)]
    public int MaxVisibleItems
    {
        get => _maxVisibleItems;
        set => _maxVisibleItems = Math.Max(1, value);
    }

    /// <summary>Gets or sets whether the drop-down includes a world map.</summary>
    [Category(@"Appearance")]
    [Description(@"Show a world map beside the country list. The list still works when this is false.")]
    [DefaultValue(false)]
    public bool ShowWorldMap
    {
        get => _showWorldMap;
        set
        {
            _showWorldMap = value;
            _owner.ApplyChrome();
        }
    }

    /// <summary>Gets or sets where the map sits relative to the list.</summary>
    [Category(@"Appearance")]
    [Description(@"Position of the world map relative to the country list.")]
    [DefaultValue(CountryMapPlacement.Right)]
    public CountryMapPlacement MapPlacement
    {
        get => _mapPlacement;
        set
        {
            if (!Enum.IsDefined(typeof(CountryMapPlacement), value))
            {
                ThrowHelper.ThrowArgumentOutOfRangeException(nameof(value), value, @"Map placement is not defined.");
            }

            _mapPlacement = value;
            _owner.ApplyChrome();
        }
    }

    /// <summary>Gets or sets whether the drop-down map fills countries with political-map colours.</summary>
    [Category(@"Appearance")]
    [Description(@"Colour the drop-down world map. Neighbouring countries use different colours.")]
    [DefaultValue(false)]
    public bool MapColorCountries
    {
        get => _mapColorCountries;
        set
        {
            _mapColorCountries = value;
            _owner.ApplyChrome();
        }
    }

    /// <summary>Gets or sets whether the drop-down map can zoom and pan.</summary>
    /// <remarks>The default is false. The map stays on the whole world until this is set.</remarks>
    [Category(@"Appearance")]
    [Description(@"Allow the drop-down world map to zoom and pan.")]
    [DefaultValue(false)]
    public bool MapAllowZoom
    {
        get => _mapAllowZoom;
        set
        {
            _mapAllowZoom = value;
            _owner.ApplyChrome();
        }
    }

    /// <summary>Gets or sets whether the drop-down map draws a natural-colour satellite image.</summary>
    /// <remarks>The default is false. Country borders stay on top. Political colours are not drawn while this is on.</remarks>
    [Category(@"Appearance")]
    [Description(@"Draw a natural-colour satellite image in the drop-down map.")]
    [DefaultValue(false)]
    public bool MapShowSatellite
    {
        get => _mapShowSatellite;
        set
        {
            _mapShowSatellite = value;
            _owner.ApplyChrome();
        }
    }

    /// <summary>Gets or sets the map width when it is placed to the left or right.</summary>
    [Category(@"Appearance")]
    [Description(@"Map width in pixels when the map is beside the list.")]
    [DefaultValue(280)]
    public int MapWidth
    {
        get => _mapWidth;
        set
        {
            _mapWidth = Math.Max(80, value);
            _owner.ApplyChrome();
        }
    }

    /// <summary>Gets or sets the map height when it is placed above or below the list.</summary>
    [Category(@"Appearance")]
    [Description(@"Map height in pixels when the map is above or below the list.")]
    [DefaultValue(180)]
    public int MapHeight
    {
        get => _mapHeight;
        set
        {
            _mapHeight = Math.Max(60, value);
            _owner.ApplyChrome();
        }
    }

    internal void AssignSelected(CountryInfo? value) => _selected = value;

    internal void SetAllowNullSelectionCore(bool value) => _allowNullSelection = value;

    private bool ShouldSerializeIncludedCountryCodes() => _included.Count > 0;

    private void ResetIncludedCountryCodes() => _included.Clear();

    private bool ShouldSerializeExcludedCountryCodes() => _excluded.Count > 0;

    private void ResetExcludedCountryCodes() => _excluded.Clear();

    private bool ShouldSerializeStrings() => !_strings.IsDefault;

    private void ResetStrings() => _strings.Reset();
}
