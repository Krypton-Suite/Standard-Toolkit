#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Navigator.Utilities;

/// <summary>
/// Navigator.Utilities catalog. Adapts Toolkit <see cref="NavigatorFormIntegrationStrings"/> without moving the type.
/// </summary>
public static class NavigatorUtilitiesTranslationCatalog
{
    /// <summary>Stable catalog identifier.</summary>
    public const string CatalogId = @"Krypton.Navigator.Utilities";

    /// <summary>Registers the catalog and auto-discovers <c>NavigatorUtilitiesTranslations</c> files.</summary>
    public static ITranslationCatalog Ensure() =>
        TranslationCatalogBootstrap.EnsureObjectGraphCatalog(
            CatalogId,
            KryptonManager.Strings.NavigatorIntegrationStrings,
            @"NavigatorUtilitiesTranslations",
            KryptonManager.Strings.NavigatorIntegrationStrings.Reset);
}
