#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>Process-wide Utilities component strings wrapped by the library catalog.</summary>
public sealed class ToolkitUtilitiesCatalogStrings
{
    /// <summary>Gets spreadsheet strings.</summary>
    public KryptonSpreadsheetStrings Spreadsheet { get; } = new KryptonSpreadsheetStrings();

    /// <summary>Gets spell-checker strings.</summary>
    public KryptonSpellCheckerStrings SpellChecker { get; } = new KryptonSpellCheckerStrings();

    /// <summary>Gets palette file selector strings.</summary>
    public KryptonPaletteFileSelectorStrings PaletteFileSelector { get; } = KryptonPaletteFileSelectorStrings.Default;

    /// <summary>Gets palette collection editor strings.</summary>
    public KryptonPaletteCollectionEditorStrings PaletteCollectionEditor { get; } = new KryptonPaletteCollectionEditorStrings();

    /// <summary>Gets theme collection editor strings.</summary>
    public KryptonThemeCollectionEditorStrings ThemeCollectionEditor { get; } = new KryptonThemeCollectionEditorStrings();

    /// <summary>Gets country chooser strings.</summary>
    public KryptonCountryChooserStrings CountryChooser { get; } = new KryptonCountryChooserStrings();

    /// <summary>Gets application updater strings.</summary>
    public KryptonApplicationUpdaterStrings ApplicationUpdater { get; } = new KryptonApplicationUpdaterStrings();

    /// <summary>Restores English defaults.</summary>
    public void Reset()
    {
        Spreadsheet.Reset();
        SpellChecker.Reset();
        PaletteFileSelector.Reset();
        PaletteCollectionEditor.Reset();
        ThemeCollectionEditor.Reset();
        CountryChooser.Reset();
        ApplicationUpdater.Reset();
    }
}

/// <summary>Utilities library translation catalog.</summary>
public static class ToolkitUtilitiesTranslationCatalog
{
    /// <summary>Stable catalog identifier.</summary>
    public const string CatalogId = @"Krypton.Toolkit.Utilities";

    /// <summary>Application-defined custom strings catalog identifier.</summary>
    public const string CustomCatalogId = @"Krypton.CustomStrings";

    /// <summary>Gets the process-wide Utilities catalog strings.</summary>
    public static ToolkitUtilitiesCatalogStrings Strings { get; } = new ToolkitUtilitiesCatalogStrings();

    /// <summary>Registers the Utilities catalog and the application custom-strings catalog.</summary>
    public static ITranslationCatalog Ensure()
    {
        ITranslationCatalog catalog = TranslationCatalogBootstrap.EnsureObjectGraphCatalog(
            CatalogId,
            Strings,
            @"UtilitiesTranslations",
            Strings.Reset);

        if (KryptonTranslationManager.GetCatalog(CustomCatalogId) == null)
        {
            var custom = new DictionaryTranslationCatalog(CustomCatalogId, new Dictionary<string, string>())
            {
                LegacyBaseName = @"CustomTranslations"
            };
            KryptonTranslationManager.TryRegisterCatalog(custom);
        }

        return catalog;
    }
}
