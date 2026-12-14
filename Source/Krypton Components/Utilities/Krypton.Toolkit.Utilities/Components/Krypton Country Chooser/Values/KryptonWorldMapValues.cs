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
/// Highlight, colour, and zoom settings for <see cref="KryptonWorldMap"/>.
/// </summary>
[TypeConverter(typeof(ExpandableObjectConverter))]
public class KryptonWorldMapValues : Storage
{
    private readonly KryptonWorldMap _owner;
    private string _selectedCode = string.Empty;
    private bool _showTooltip = true;
    private bool _colorCountries;
    private bool _showSatellite;
    private bool _allowZoom;
    private double _zoom = KryptonWorldMap.MinimumZoomLevel;

    /// <summary>
    /// Initialize a new instance of the <see cref="KryptonWorldMapValues"/> class.
    /// </summary>
    /// <param name="owner">Map that paints and raises events for these values.</param>
    public KryptonWorldMapValues(KryptonWorldMap owner) => _owner = owner;

    /// <summary>Gets a value indicating that every setting is still the factory default.</summary>
    [Browsable(false)]
    public override bool IsDefault =>
        string.IsNullOrEmpty(SelectedCountryCode) &&
        ShowTooltip &&
        !ColorCountries &&
        !ShowSatellite &&
        !AllowZoom &&
        Math.Abs(Zoom - MinimumZoom) < 0.0001d;

    /// <summary>Gets or sets the highlighted ISO alpha-2 code. Empty clears the highlight.</summary>
    [Category(@"Data")]
    [Description(@"ISO alpha-2 code of the highlighted country. Empty clears the highlight.")]
    [DefaultValue("")]
    public string? SelectedCountryCode
    {
        get => _selectedCode;
        set => _owner.SetSelectedCode(value, raise: true);
    }

    /// <summary>Gets or sets whether a <see cref="KryptonToolTip"/> names the country under the pointer.</summary>
    [Category(@"Appearance")]
    [Description(@"Show the country name in a themed tooltip while hovering.")]
    [DefaultValue(true)]
    public bool ShowTooltip
    {
        get => _showTooltip;
        set
        {
            if (_showTooltip == value)
            {
                return;
            }

            _showTooltip = value;
            _owner.OnShowTooltipChanged();
        }
    }

    /// <summary>Gets or sets whether each country is filled with a political-map colour.</summary>
    /// <remarks>
    /// The default fill follows the palette. When this is true, neighbouring countries use different colours from Natural Earth <c>MAPCOLOR7</c>. The selected country still uses the palette highlight.
    /// </remarks>
    [Category(@"Appearance")]
    [Description(@"Fill each country with a political-map colour. Neighbouring countries use different colours.")]
    [DefaultValue(false)]
    public bool ColorCountries
    {
        get => _colorCountries;
        set
        {
            if (_colorCountries == value)
            {
                return;
            }

            _colorCountries = value;
            _owner.RefreshAppearance();
        }
    }

    /// <summary>Gets or sets whether the map draws a natural-colour satellite image.</summary>
    /// <remarks>
    /// The default is false, so the map uses the palette or political fills. When this is true, NASA Blue Marble land, ocean, and ice replace those fills. Country borders, hover, and the selection stay on top. <see cref="ColorCountries"/> is ignored while this is on.
    /// </remarks>
    [Category(@"Appearance")]
    [Description(@"Draw a natural-colour satellite image. Country borders stay on top.")]
    [DefaultValue(false)]
    public bool ShowSatellite
    {
        get => _showSatellite;
        set
        {
            if (_showSatellite == value)
            {
                return;
            }

            _showSatellite = value;
            _owner.RefreshAppearance();
        }
    }

    /// <summary>Gets or sets whether the mouse wheel, zoom buttons, and dragging change the view.</summary>
    /// <remarks>The default is false, so a new map shows the whole world with no zoom controls. Turning this off returns the map to the whole world.</remarks>
    [Category(@"Behavior")]
    [Description(@"Allow the mouse wheel, zoom buttons, and dragging to change the map view.")]
    [DefaultValue(false)]
    public bool AllowZoom
    {
        get => _allowZoom;
        set
        {
            if (_allowZoom == value)
            {
                return;
            }

            _allowZoom = value;
            if (!_allowZoom)
            {
                _owner.OnAllowZoomDisabled();
            }

            _owner.Invalidate();
        }
    }

    /// <summary>Gets the zoom that shows the whole world.</summary>
    [Browsable(false)]
    public double MinimumZoom => KryptonWorldMap.MinimumZoomLevel;

    /// <summary>Gets the closest zoom.</summary>
    [Browsable(false)]
    public double MaximumZoom => KryptonWorldMap.MaximumZoomLevel;

    /// <summary>Gets or sets the zoom. 1 shows the whole world. Larger values zoom in. Values outside the range are clamped.</summary>
    [Category(@"Behavior")]
    [Description(@"Zoom level. 1 shows the whole world.")]
    [DefaultValue(KryptonWorldMap.MinimumZoomLevel)]
    public double Zoom
    {
        get => _zoom;
        set
        {
            double next = value;
            if (next < KryptonWorldMap.MinimumZoomLevel)
            {
                next = KryptonWorldMap.MinimumZoomLevel;
            }
            else if (next > KryptonWorldMap.MaximumZoomLevel)
            {
                next = KryptonWorldMap.MaximumZoomLevel;
            }

            if (Math.Abs(next - _zoom) < 0.0001d)
            {
                return;
            }

            _zoom = next;
            _owner.OnZoomChanged();
        }
    }

    /// <summary>Stores a zoom chosen by a pan or framing gesture. The map updates the view itself.</summary>
    /// <param name="zoom">Zoom already clamped by the caller.</param>
    internal void AssignZoom(double zoom) => _zoom = zoom;

    /// <summary>Stores a validated alpha-2 code. The map raises <see cref="KryptonWorldMap.SelectedCountryChanged"/>.</summary>
    /// <param name="code">Empty, or a two-letter code.</param>
    internal void AssignSelectedCode(string code) => _selectedCode = code;
}
