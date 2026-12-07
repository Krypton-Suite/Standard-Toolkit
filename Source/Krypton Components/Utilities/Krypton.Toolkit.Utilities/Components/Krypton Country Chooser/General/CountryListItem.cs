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
/// One row in the country list. The list box draws <see cref="IContentValues"/> with the active palette.
/// </summary>
internal sealed class CountryListItem : IContentValues
{
    private readonly KryptonCountryChooser _owner;

    internal CountryListItem(KryptonCountryChooser owner, CountryInfo country)
    {
        _owner = owner;
        Country = country;
    }

    internal CountryInfo Country { get; }

    /// <inheritdoc />
    public Image? GetImage(PaletteState state) =>
        _owner.Values.ShowFlags ? CountryFlagCatalog.TryGetFlag(Country.Alpha2Code, CountryFlagCatalog.ListWidth, CountryFlagCatalog.ListHeight) : null;

    /// <inheritdoc />
    public Color GetImageTransparentColor(PaletteState state) => Color.Empty;

    /// <inheritdoc />
    public string GetShortText() => _owner.FormatCountry(Country);

    /// <inheritdoc />
    public string GetLongText() => string.Empty;

    /// <inheritdoc />
    public Image? GetOverlayImage(PaletteState state) => null;

    /// <inheritdoc />
    public Color GetOverlayImageTransparentColor(PaletteState state) => Color.Empty;

    /// <inheritdoc />
    public OverlayImagePosition GetOverlayImagePosition(PaletteState state) => OverlayImagePosition.TopRight;

    /// <inheritdoc />
    public OverlayImageScaleMode GetOverlayImageScaleMode(PaletteState state) => OverlayImageScaleMode.None;

    /// <inheritdoc />
    public float GetOverlayImageScaleFactor(PaletteState state) => 1f;

    /// <inheritdoc />
    public Size GetOverlayImageFixedSize(PaletteState state) => Size.Empty;

    /// <inheritdoc />
    public override string ToString() => GetShortText();
}
