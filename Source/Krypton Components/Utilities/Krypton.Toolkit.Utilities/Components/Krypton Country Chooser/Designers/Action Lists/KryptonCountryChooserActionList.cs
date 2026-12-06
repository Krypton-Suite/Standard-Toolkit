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
/// Smart-tag action list for <see cref="KryptonCountryChooser"/>.
/// </summary>
internal class KryptonCountryChooserActionList : DesignerActionList
{
    private readonly KryptonCountryChooser _control;
    private readonly IComponentChangeService? _service;

    /// <summary>
    /// Initialize a new instance of the <see cref="KryptonCountryChooserActionList"/> class.
    /// </summary>
    /// <param name="owner">Designer that owns this action list.</param>
    public KryptonCountryChooserActionList(KryptonCountryChooserDesigner owner)
        : base(owner.Component)
    {
        _control = (KryptonCountryChooser)owner.Component!;
        _service = GetService(typeof(IComponentChangeService)) as IComponentChangeService;
    }

    /// <summary>Gets or sets the empty-selection cue.</summary>
    public string? PlaceholderText
    {
        get => _control.Values.PlaceholderText;
        set => Set(() => _control.Values.PlaceholderText, value, text => _control.Values.PlaceholderText = text);
    }

    /// <summary>Gets or sets whether flags are shown.</summary>
    public bool ShowFlags
    {
        get => _control.Values.ShowFlags;
        set => Set(() => _control.Values.ShowFlags, value, flag => _control.Values.ShowFlags = flag);
    }

    /// <summary>Gets or sets whether alpha-2 codes are shown.</summary>
    public bool ShowCountryCodes
    {
        get => _control.Values.ShowCountryCodes;
        set => Set(() => _control.Values.ShowCountryCodes, value, show => _control.Values.ShowCountryCodes = show);
    }

    /// <summary>Gets or sets whether the drop-down map draws a natural-colour satellite image.</summary>
    public bool MapShowSatellite
    {
        get => _control.Values.MapShowSatellite;
        set => Set(() => _control.Values.MapShowSatellite, value, show => _control.Values.MapShowSatellite = show);
    }

    /// <summary>Gets or sets whether the drop-down map can zoom and pan.</summary>
    public bool MapAllowZoom
    {
        get => _control.Values.MapAllowZoom;
        set => Set(() => _control.Values.MapAllowZoom, value, zoom => _control.Values.MapAllowZoom = zoom);
    }

    /// <summary>Gets or sets whether the drop-down map uses political-map colours.</summary>
    public bool MapColorCountries
    {
        get => _control.Values.MapColorCountries;
        set => Set(() => _control.Values.MapColorCountries, value, color => _control.Values.MapColorCountries = color);
    }

    /// <summary>Gets or sets whether the world map is shown in the drop-down.</summary>
    public bool ShowWorldMap
    {
        get => _control.Values.ShowWorldMap;
        set => Set(() => _control.Values.ShowWorldMap, value, show => _control.Values.ShowWorldMap = show);
    }

    /// <inheritdoc />
    public override DesignerActionItemCollection GetSortedActionItems()
    {
        var actions = new DesignerActionItemCollection();
        actions.Add(new DesignerActionHeaderItem(@"Appearance"));
        actions.Add(new DesignerActionPropertyItem(nameof(PlaceholderText), @"Placeholder", @"Appearance", @"Cue shown when no country is selected."));
        actions.Add(new DesignerActionPropertyItem(nameof(ShowFlags), @"Flags", @"Appearance", @"Show country flags."));
        actions.Add(new DesignerActionPropertyItem(nameof(ShowCountryCodes), @"ISO codes", @"Appearance", @"Show the alpha-2 code beside the name."));
        actions.Add(new DesignerActionPropertyItem(nameof(ShowWorldMap), @"World map", @"Appearance", @"Show the optional world map in the drop-down."));
        actions.Add(new DesignerActionPropertyItem(nameof(MapColorCountries), @"Colour map", @"Appearance", @"Fill the drop-down map with political-map colours."));
        actions.Add(new DesignerActionPropertyItem(nameof(MapAllowZoom), @"Allow zoom", @"Appearance", @"Allow the drop-down map to zoom and pan."));
        actions.Add(new DesignerActionPropertyItem(nameof(MapShowSatellite), @"Satellite map", @"Appearance", @"Draw a natural-colour satellite image in the drop-down map."));
        return actions;
    }

    private void Set<T>(Func<T> get, T value, Action<T> apply)
    {
        T current = get();
        if (EqualityComparer<T>.Default.Equals(current, value))
        {
            return;
        }

        _service?.OnComponentChanged(_control, null, current, value);
        apply(value);
    }
}
