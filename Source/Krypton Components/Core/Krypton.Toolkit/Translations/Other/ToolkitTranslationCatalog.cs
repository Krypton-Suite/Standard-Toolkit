#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Registers the Toolkit string catalog with <see cref="KryptonTranslationManager"/>.
/// Existing <see cref="KryptonManager"/> load, save, discover, and culture-switch APIs stay unchanged.
/// </summary>
public static class ToolkitTranslationCatalog
{
    /// <summary>Stable catalog identifier.</summary>
    public const string CatalogId = @"Krypton.Toolkit";

    /// <summary>
    /// Registers the Toolkit catalog without replacing <c>ToolkitTranslations</c> auto-discovery.
    /// </summary>
    public static ITranslationCatalog Ensure() =>
        TranslationCatalogBootstrap.EnsureObjectGraphCatalog(
            CatalogId,
            KryptonManager.Strings,
            KryptonManager.DefaultTranslationsBaseName,
            KryptonManager.Strings.Reset,
            autoDiscover: false);
}
