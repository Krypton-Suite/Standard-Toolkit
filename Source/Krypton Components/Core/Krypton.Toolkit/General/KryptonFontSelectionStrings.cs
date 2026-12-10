#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Localizable captions for a font-selection list. Font family names themselves are not translated.
/// </summary>
[TypeConverter(typeof(ExpandableObjectConverter))]
public class KryptonFontSelectionStrings : GlobalId
{
    internal const string DEFAULT_CUE = @"Select a font";
    internal const string DEFAULT_RECENT = @"Recent";
    internal const string DEFAULT_FAVOURITES = @"Favourites";
    internal const string DEFAULT_NO_FONTS = @"No fonts available";
    internal const string DEFAULT_NO_MATCHES = @"No matching fonts";
    internal const string DEFAULT_ACCESSIBLE_NAME = @"Font";
    internal const string DEFAULT_ACCESSIBLE_DESCRIPTION = @"Select a font family. Type to filter the list. The font name is always available as text.";

    private string _cue = DEFAULT_CUE;
    private string _recent = DEFAULT_RECENT;
    private string _favourites = DEFAULT_FAVOURITES;
    private string _noFonts = DEFAULT_NO_FONTS;
    private string _noMatches = DEFAULT_NO_MATCHES;
    private string _accessibleName = DEFAULT_ACCESSIBLE_NAME;
    private string _accessibleDescription = DEFAULT_ACCESSIBLE_DESCRIPTION;

    /// <summary>Raised when a caption changes so a host can refresh chrome.</summary>
    public event EventHandler? Changed;

    /// <summary>Gets a value indicating that every caption is still the English default.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsDefault =>
        _cue == DEFAULT_CUE &&
        _recent == DEFAULT_RECENT &&
        _favourites == DEFAULT_FAVOURITES &&
        _noFonts == DEFAULT_NO_FONTS &&
        _noMatches == DEFAULT_NO_MATCHES &&
        _accessibleName == DEFAULT_ACCESSIBLE_NAME &&
        _accessibleDescription == DEFAULT_ACCESSIBLE_DESCRIPTION;

    /// <inheritdoc />
    public override string ToString() => IsDefault ? string.Empty : @"Modified";

    /// <summary>Restores every caption to the English default.</summary>
    public void Reset()
    {
        Cue = DEFAULT_CUE;
        RecentHeading = DEFAULT_RECENT;
        FavouritesHeading = DEFAULT_FAVOURITES;
        NoFonts = DEFAULT_NO_FONTS;
        NoMatches = DEFAULT_NO_MATCHES;
        AccessibleName = DEFAULT_ACCESSIBLE_NAME;
        AccessibleDescription = DEFAULT_ACCESSIBLE_DESCRIPTION;
    }

    /// <summary>Gets or sets the cue shown when no family is selected.</summary>
    [Category(@"Appearance")]
    [Description(@"Cue shown when no font family is selected.")]
    [Localizable(true)]
    [DefaultValue(DEFAULT_CUE)]
    public string Cue
    {
        get => _cue;
        set => Set(ref _cue, value, DEFAULT_CUE);
    }

    /// <summary>Gets or sets the heading above recently chosen families.</summary>
    [Category(@"Appearance")]
    [Description(@"Heading above recently chosen font families.")]
    [Localizable(true)]
    [DefaultValue(DEFAULT_RECENT)]
    public string RecentHeading
    {
        get => _recent;
        set => Set(ref _recent, value, DEFAULT_RECENT);
    }

    /// <summary>Gets or sets the heading above favourite families.</summary>
    [Category(@"Appearance")]
    [Description(@"Heading above favourite font families.")]
    [Localizable(true)]
    [DefaultValue(DEFAULT_FAVOURITES)]
    public string FavouritesHeading
    {
        get => _favourites;
        set => Set(ref _favourites, value, DEFAULT_FAVOURITES);
    }

    /// <summary>Gets or sets the message shown when the catalog is empty.</summary>
    [Category(@"Appearance")]
    [Description(@"Message shown when no font families are available.")]
    [Localizable(true)]
    [DefaultValue(DEFAULT_NO_FONTS)]
    public string NoFonts
    {
        get => _noFonts;
        set => Set(ref _noFonts, value, DEFAULT_NO_FONTS);
    }

    /// <summary>Gets or sets the message shown when a filter matches nothing.</summary>
    [Category(@"Appearance")]
    [Description(@"Message shown when the filter matches no font families.")]
    [Localizable(true)]
    [DefaultValue(DEFAULT_NO_MATCHES)]
    public string NoMatches
    {
        get => _noMatches;
        set => Set(ref _noMatches, value, DEFAULT_NO_MATCHES);
    }

    /// <summary>Gets or sets the accessible name announced for the selector.</summary>
    [Category(@"Appearance")]
    [Description(@"Accessible name announced for the font selector.")]
    [Localizable(true)]
    [DefaultValue(DEFAULT_ACCESSIBLE_NAME)]
    public string AccessibleName
    {
        get => _accessibleName;
        set => Set(ref _accessibleName, value, DEFAULT_ACCESSIBLE_NAME);
    }

    /// <summary>Gets or sets the accessible description announced for the selector.</summary>
    [Category(@"Appearance")]
    [Description(@"Accessible description announced for the font selector.")]
    [Localizable(true)]
    [DefaultValue(DEFAULT_ACCESSIBLE_DESCRIPTION)]
    public string AccessibleDescription
    {
        get => _accessibleDescription;
        set => Set(ref _accessibleDescription, value, DEFAULT_ACCESSIBLE_DESCRIPTION);
    }

    private void Set(ref string field, string? value, string fallback)
    {
        string text = string.IsNullOrEmpty(value) ? fallback : value!;
        if (field == text)
        {
            return;
        }

        field = text;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
