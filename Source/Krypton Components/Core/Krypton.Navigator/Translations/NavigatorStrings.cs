#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Navigator;

/// <summary>
/// Shared navigator chrome strings. Per-page <c>Text</c> remains instance localisable data.
/// </summary>
public sealed class NavigatorStrings
{
    /// <summary>Initializes English defaults.</summary>
    public NavigatorStrings() => Reset();

    /// <summary>Gets or sets the Outlook more-buttons menu text.</summary>
    public string TextMoreButtons { get; set; } = @"Show &More Buttons";

    /// <summary>Gets or sets the Outlook fewer-buttons menu text.</summary>
    public string TextFewerButtons { get; set; } = @"Show Fe&wer Buttons";

    /// <summary>Gets or sets the Outlook add-or-remove-buttons menu text.</summary>
    public string TextAddRemoveButtons { get; set; } = @"&Add or Remove Buttons";

    /// <summary>Restores English defaults.</summary>
    public void Reset()
    {
        TextMoreButtons = @"Show &More Buttons";
        TextFewerButtons = @"Show Fe&wer Buttons";
        TextAddRemoveButtons = @"&Add or Remove Buttons";
    }
}

/// <summary>Navigator library translation catalog.</summary>
public static class NavigatorTranslationCatalog
{
    /// <summary>Stable catalog identifier.</summary>
    public const string CatalogId = @"Krypton.Navigator";

    /// <summary>Gets the process-wide navigator catalog strings.</summary>
    public static NavigatorStrings Strings { get; } = new NavigatorStrings();

    /// <summary>Registers the navigator catalog and auto-discovers <c>NavigatorTranslations</c> files.</summary>
    public static ITranslationCatalog Ensure() =>
        TranslationCatalogBootstrap.EnsureObjectGraphCatalog(
            CatalogId,
            Strings,
            @"NavigatorTranslations",
            Strings.Reset);
}
