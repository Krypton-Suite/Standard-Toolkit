#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Translations;

/// <summary>
/// Optional coordinator for registered catalogs. Individual catalogs remain usable without this type.
/// </summary>
public static class KryptonTranslationManager
{
    private static readonly object Sync = new object();
    private static readonly Dictionary<string, ITranslationCatalog> Catalogs =
        new Dictionary<string, ITranslationCatalog>(StringComparer.OrdinalIgnoreCase);

    /// <summary>Occurs when a catalog is registered.</summary>
    public static event EventHandler<TranslationCatalogEventArgs>? CatalogRegistered;

    /// <summary>Occurs when a catalog is unregistered.</summary>
    public static event EventHandler<TranslationCatalogEventArgs>? CatalogUnregistered;

    /// <summary>Occurs when a catalog is loaded.</summary>
    public static event EventHandler<TranslationCatalogEventArgs>? CatalogLoaded;

    /// <summary>Occurs when a catalog is saved.</summary>
    public static event EventHandler<TranslationCatalogEventArgs>? CatalogSaved;

    /// <summary>Occurs when a catalog culture changes.</summary>
    public static event EventHandler<TranslationCatalogEventArgs>? CultureChanged;

    /// <summary>Occurs when a load, save, or culture change fails.</summary>
    public static event EventHandler<TranslationCatalogEventArgs>? OperationFailed;

    /// <summary>Gets or sets the optional application fallback culture used after catalog defaults.</summary>
    public static CultureInfo? ApplicationFallbackCulture { get; set; }

    /// <summary>Gets or sets whether automatic file discovery is enabled. Defaults to <see langword="true"/>.</summary>
    public static bool AutoDiscover { get; set; } = true;

    /// <summary>Gets or sets the translation root directory. When null, the application base directory is used.</summary>
    public static string? RootDirectory { get; set; }

    /// <summary>Registers <paramref name="catalog"/>. Duplicate identifiers throw.</summary>
    public static void RegisterCatalog(ITranslationCatalog catalog)
    {
        ThrowHelper.ThrowIfNull(catalog);
        TranslationIdentifier.ValidateCatalogId(catalog.Id);

        lock (Sync)
        {
            if (Catalogs.ContainsKey(catalog.Id))
            {
                ThrowHelper.ThrowInvalidOperationException(@"A catalog with identifier '" + catalog.Id + @"' is already registered.");
            }

            Catalogs[catalog.Id] = catalog;
        }

        CatalogRegistered?.Invoke(null, new TranslationCatalogEventArgs(catalog.Id, catalog.CurrentCulture));
    }

    /// <summary>Registers <paramref name="catalog"/> when the identifier is not already present.</summary>
    public static bool TryRegisterCatalog(ITranslationCatalog catalog)
    {
        ThrowHelper.ThrowIfNull(catalog);
        lock (Sync)
        {
            if (Catalogs.ContainsKey(catalog.Id))
            {
                return false;
            }
        }

        RegisterCatalog(catalog);
        return true;
    }

    /// <summary>Unregisters a catalog by identifier.</summary>
    public static bool UnregisterCatalog(string catalogId)
    {
        TranslationIdentifier.ValidateCatalogId(catalogId);
        bool removed;
        lock (Sync)
        {
            removed = Catalogs.Remove(catalogId);
        }

        if (removed)
        {
            CatalogUnregistered?.Invoke(null, new TranslationCatalogEventArgs(catalogId, null));
        }

        return removed;
    }

    /// <summary>Returns a registered catalog or <see langword="null"/>.</summary>
    public static ITranslationCatalog? GetCatalog(string catalogId)
    {
        TranslationIdentifier.ValidateCatalogId(catalogId);
        lock (Sync)
        {
            return Catalogs.TryGetValue(catalogId, out ITranslationCatalog? catalog) ? catalog : null;
        }
    }

    /// <summary>Returns a snapshot of registered catalogs.</summary>
    public static IReadOnlyList<ITranslationCatalog> GetCatalogs()
    {
        lock (Sync)
        {
            var list = new ITranslationCatalog[Catalogs.Count];
            Catalogs.Values.CopyTo(list, 0);
            return list;
        }
    }

    /// <summary>Loads a catalog from the best matching file for <paramref name="culture"/>.</summary>
    public static bool LoadCatalog(string catalogId, string culture, string? directory = null)
    {
        ITranslationCatalog catalog = RequireCatalog(catalogId);
        CultureInfo cultureInfo = TranslationIdentifier.ParseCulture(culture);
        bool loaded = catalog.TrySetCulture(cultureInfo, directory ?? RootDirectory);
        if (loaded)
        {
            CatalogLoaded?.Invoke(null, new TranslationCatalogEventArgs(catalog.Id, cultureInfo));
        }

        return loaded;
    }

    /// <summary>Saves the live catalog to <paramref name="path"/>.</summary>
    public static void SaveCatalog(string catalogId, string path)
    {
        ITranslationCatalog catalog = RequireCatalog(catalogId);
        TranslationDocument document = catalog.ExportDocument();
        TranslationSerializer.SaveFile(path, document);
        CatalogSaved?.Invoke(null, new TranslationCatalogEventArgs(catalog.Id, catalog.CurrentCulture, path));
    }

    /// <summary>Changes one catalog culture without changing thread UI culture.</summary>
    public static bool SetCulture(string catalogId, string culture, string? directory = null) =>
        LoadCatalog(catalogId, culture, directory);

    /// <summary>Changes every registered catalog to <paramref name="culture"/>.</summary>
    public static void SetCultureAll(string culture, string? directory = null)
    {
        IReadOnlyList<ITranslationCatalog> catalogs = GetCatalogs();
        for (int i = 0; i < catalogs.Count; i++)
        {
            catalogs[i].TrySetCulture(TranslationIdentifier.ParseCulture(culture), directory ?? RootDirectory);
        }
    }

    /// <summary>Returns a translation from a registered catalog.</summary>
    public static string GetString(string catalogId, string key) =>
        RequireCatalog(catalogId).GetString(key);

    /// <summary>Validates a registered catalog.</summary>
    public static TranslationValidationResult ValidateCatalog(string catalogId) =>
        TranslationValidator.ValidateCatalog(RequireCatalog(catalogId));

    /// <summary>Exports a registered catalog to <paramref name="path"/>.</summary>
    public static void ExportCatalog(string catalogId, string path) =>
        SaveCatalog(catalogId, path);

    /// <summary>Loads a catalog file into a registered catalog without using discovery.</summary>
    public static void ImportCatalog(string catalogId, string path)
    {
        ITranslationCatalog catalog = RequireCatalog(catalogId);
        TranslationDocument document = TranslationSerializer.LoadFile(path);
        catalog.ImportDocument(document, resetFirst: true);
        CatalogLoaded?.Invoke(null, new TranslationCatalogEventArgs(catalog.Id, catalog.CurrentCulture, path));
    }

    internal static void NotifyCultureChanged(ITranslationCatalog catalog, CultureInfo culture, bool loaded) =>
        CultureChanged?.Invoke(null, new TranslationCatalogEventArgs(catalog.Id, culture));

    internal static void NotifyFailure(ITranslationCatalog catalog, CultureInfo culture, Exception error) =>
        OperationFailed?.Invoke(null, new TranslationCatalogEventArgs(catalog.Id, culture, error: error));

    private static ITranslationCatalog RequireCatalog(string catalogId)
    {
        ITranslationCatalog? catalog = GetCatalog(catalogId);
        if (catalog == null)
        {
            ThrowHelper.ThrowInvalidOperationException(@"Catalog '" + catalogId + @"' is not registered.");
        }

        return catalog!;
    }
}
