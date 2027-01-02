#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Docking;

/// <summary>Process-wide docking chrome strings used as catalog defaults for new managers.</summary>
public sealed class DockingCatalogStrings
{
    /// <summary>Initializes English defaults.</summary>
    public DockingCatalogStrings() => Reset();

    /// <summary>Gets or sets the auto-hide tooltip.</summary>
    public string TextAutoHide { get; set; } = @"Auto Hide";

    /// <summary>Gets or sets the close tooltip.</summary>
    public string TextClose { get; set; } = @"Close";

    /// <summary>Gets or sets the close-all-but-this menu text.</summary>
    public string TextCloseAllButThis { get; set; } = @"Close All But This";

    /// <summary>Gets or sets the dock menu text.</summary>
    public string TextDock { get; set; } = @"Dock";

    /// <summary>Gets or sets the float menu text.</summary>
    public string TextFloat { get; set; } = @"Float";

    /// <summary>Gets or sets the hide menu text.</summary>
    public string TextHide { get; set; } = @"Hide";

    /// <summary>Gets or sets the tabbed-document menu text.</summary>
    public string TextTabbedDocument { get; set; } = @"Tabbed Document";

    /// <summary>Gets or sets the window-position menu text.</summary>
    public string TextWindowLocation { get; set; } = @"Window Position";

    /// <summary>Restores English defaults.</summary>
    public void Reset()
    {
        TextAutoHide = @"Auto Hide";
        TextClose = @"Close";
        TextCloseAllButThis = @"Close All But This";
        TextDock = @"Dock";
        TextFloat = @"Float";
        TextHide = @"Hide";
        TextTabbedDocument = @"Tabbed Document";
        TextWindowLocation = @"Window Position";
    }
}

/// <summary>Docking library translation catalog.</summary>
public static class DockingTranslationCatalog
{
    /// <summary>Stable catalog identifier.</summary>
    public const string CatalogId = @"Krypton.Docking";

    /// <summary>Gets the process-wide docking catalog strings.</summary>
    public static DockingCatalogStrings Strings { get; } = new DockingCatalogStrings();

    /// <summary>Registers the docking catalog and auto-discovers <c>DockingTranslations</c> files.</summary>
    public static ITranslationCatalog Ensure() =>
        TranslationCatalogBootstrap.EnsureObjectGraphCatalog(
            CatalogId,
            Strings,
            @"DockingTranslations",
            Strings.Reset);
}
