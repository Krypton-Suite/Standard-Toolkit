#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Ribbon;

/// <summary>
/// Process-wide ribbon chrome catalog. Adapts Toolkit <see cref="GeneralRibbonStrings"/> without moving the type.
/// Per-ribbon caption files stay on <c>RibbonTranslations</c>.
/// </summary>
public static class RibbonTranslationCatalog
{
    /// <summary>Stable catalog identifier.</summary>
    public const string CatalogId = @"Krypton.Ribbon";

    /// <summary>Registers the ribbon chrome catalog and auto-discovers <c>RibbonChromeTranslations</c> files.</summary>
    public static ITranslationCatalog Ensure() =>
        TranslationCatalogBootstrap.EnsureObjectGraphCatalog(
            CatalogId,
            KryptonManager.Strings.RibbonStrings,
            @"RibbonChromeTranslations",
            KryptonManager.Strings.RibbonStrings.Reset);
}
