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
/// Localizable chrome strings for <see cref="KryptonCountryChooser"/>. Country names stay in the catalog.
/// </summary>
[TypeConverter(typeof(ExpandableObjectConverter))]
public class KryptonCountryChooserStrings : GlobalId
{
    internal const string DEFAULT_PLACEHOLDER = @"Select a country";
    internal const string DEFAULT_SEARCH = @"Search countries";
    internal const string DEFAULT_NO_MATCHES = @"No matching countries";
    internal const string DEFAULT_CLEAR = @"Clear";
    internal const string DEFAULT_ACCESSIBLE_NAME = @"Country";
    internal const string DEFAULT_ACCESSIBLE_DESCRIPTION = @"Select a country. Search by name or ISO code, or choose from the list.";

    private string _placeholder = DEFAULT_PLACEHOLDER;
    private string _search = DEFAULT_SEARCH;
    private string _noMatches = DEFAULT_NO_MATCHES;
    private string _clear = DEFAULT_CLEAR;
    private string _accessibleName = DEFAULT_ACCESSIBLE_NAME;
    private string _accessibleDescription = DEFAULT_ACCESSIBLE_DESCRIPTION;

    /// <summary>Gets a value indicating that every string is still the English default.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsDefault =>
        _placeholder == DEFAULT_PLACEHOLDER &&
        _search == DEFAULT_SEARCH &&
        _noMatches == DEFAULT_NO_MATCHES &&
        _clear == DEFAULT_CLEAR &&
        _accessibleName == DEFAULT_ACCESSIBLE_NAME &&
        _accessibleDescription == DEFAULT_ACCESSIBLE_DESCRIPTION;

    /// <inheritdoc />
    public override string ToString() => IsDefault ? string.Empty : @"Modified";

    /// <summary>Resets every string to the English default.</summary>
    public void Reset()
    {
        Placeholder = DEFAULT_PLACEHOLDER;
        SearchCue = DEFAULT_SEARCH;
        NoMatches = DEFAULT_NO_MATCHES;
        Clear = DEFAULT_CLEAR;
        AccessibleName = DEFAULT_ACCESSIBLE_NAME;
        AccessibleDescription = DEFAULT_ACCESSIBLE_DESCRIPTION;
    }

    /// <summary>Gets or sets the cue shown when no country is selected.</summary>
    [Category(@"Appearance")]
    [Description(@"Cue shown when no country is selected.")]
    [Localizable(true)]
    [DefaultValue(DEFAULT_PLACEHOLDER)]
    public string Placeholder
    {
        get => _placeholder;
        set
        {
            string text = value ?? DEFAULT_PLACEHOLDER;
            if (_placeholder == text)
            {
                return;
            }

            _placeholder = text;
            PlaceholderChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>Raised when <see cref="Placeholder"/> changes so the editor cue can follow it.</summary>
    internal event EventHandler? PlaceholderChanged;

    /// <summary>Gets or sets the cue in the drop-down search box.</summary>
    [Category(@"Appearance")]
    [Description(@"Cue in the drop-down search box.")]
    [Localizable(true)]
    [DefaultValue(DEFAULT_SEARCH)]
    public string SearchCue
    {
        get => _search;
        set => _search = value ?? DEFAULT_SEARCH;
    }

    /// <summary>Gets or sets the text shown when a search matches nothing.</summary>
    [Category(@"Appearance")]
    [Description(@"Text shown when a search matches nothing.")]
    [Localizable(true)]
    [DefaultValue(DEFAULT_NO_MATCHES)]
    public string NoMatches
    {
        get => _noMatches;
        set => _noMatches = value ?? DEFAULT_NO_MATCHES;
    }

    /// <summary>Gets or sets the tooltip on the clear button.</summary>
    [Category(@"Appearance")]
    [Description(@"Tooltip on the clear button.")]
    [Localizable(true)]
    [DefaultValue(DEFAULT_CLEAR)]
    public string Clear
    {
        get => _clear;
        set => _clear = value ?? DEFAULT_CLEAR;
    }

    /// <summary>Gets or sets the accessible name used when the control has none of its own.</summary>
    [Category(@"Accessibility")]
    [Description(@"Accessible name used when the control has none of its own.")]
    [Localizable(true)]
    [DefaultValue(DEFAULT_ACCESSIBLE_NAME)]
    public string AccessibleName
    {
        get => _accessibleName;
        set => _accessibleName = value ?? DEFAULT_ACCESSIBLE_NAME;
    }

    /// <summary>Gets or sets the accessible description used when the control has none of its own.</summary>
    [Category(@"Accessibility")]
    [Description(@"Accessible description used when the control has none of its own.")]
    [Localizable(true)]
    [DefaultValue(DEFAULT_ACCESSIBLE_DESCRIPTION)]
    public string AccessibleDescription
    {
        get => _accessibleDescription;
        set => _accessibleDescription = value ?? DEFAULT_ACCESSIBLE_DESCRIPTION;
    }

    private bool ShouldSerializePlaceholder() => _placeholder != DEFAULT_PLACEHOLDER;
    private void ResetPlaceholder() => Placeholder = DEFAULT_PLACEHOLDER;
    private bool ShouldSerializeSearchCue() => _search != DEFAULT_SEARCH;
    private void ResetSearchCue() => SearchCue = DEFAULT_SEARCH;
    private bool ShouldSerializeNoMatches() => _noMatches != DEFAULT_NO_MATCHES;
    private void ResetNoMatches() => NoMatches = DEFAULT_NO_MATCHES;
    private bool ShouldSerializeClear() => _clear != DEFAULT_CLEAR;
    private void ResetClear() => Clear = DEFAULT_CLEAR;
    private bool ShouldSerializeAccessibleName() => _accessibleName != DEFAULT_ACCESSIBLE_NAME;
    private void ResetAccessibleName() => AccessibleName = DEFAULT_ACCESSIBLE_NAME;
    private bool ShouldSerializeAccessibleDescription() => _accessibleDescription != DEFAULT_ACCESSIBLE_DESCRIPTION;
    private void ResetAccessibleDescription() => AccessibleDescription = DEFAULT_ACCESSIBLE_DESCRIPTION;
}
