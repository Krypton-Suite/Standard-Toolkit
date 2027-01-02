#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Translations;

/// <summary>Optional manifest describing available catalogs. Catalogs remain usable when no manifest exists.</summary>
public sealed class TranslationManifest
{
    /// <summary>Initializes an empty manifest.</summary>
    public TranslationManifest()
    {
        Catalogs = new List<TranslationManifestCatalog>();
        SchemaVersion = TranslationLimits.CurrentSchemaVersion;
    }

    /// <summary>Gets or sets the schema version.</summary>
    public int SchemaVersion { get; set; }

    /// <summary>Gets the catalog entries.</summary>
    public List<TranslationManifestCatalog> Catalogs { get; }

    /// <summary>Loads <c>Translations/manifest.json</c> when present; otherwise returns <see langword="null"/>.</summary>
    public static TranslationManifest? TryLoad(string? directory = null)
    {
        TranslationFileStore store = TranslationFileStore.CreateDefault(directory);
        string path = store.ResolveSafePath(Path.Combine(@"Translations", @"manifest.json"));
        if (!File.Exists(path))
        {
            return null;
        }

        string json = File.ReadAllText(path, Encoding.UTF8);
        using (JsonDocument parsed = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 8 }))
        {
            var manifest = new TranslationManifest();
            JsonElement root = parsed.RootElement;
            if (root.TryGetProperty(@"schemaVersion", out JsonElement schema))
            {
                manifest.SchemaVersion = schema.GetInt32();
            }

            if (manifest.SchemaVersion != TranslationLimits.CurrentSchemaVersion)
            {
                ThrowHelper.ThrowInvalidOperationException(@"Unsupported manifest schema version.");
            }

            if (!root.TryGetProperty(@"catalogs", out JsonElement catalogs) || catalogs.ValueKind != JsonValueKind.Array)
            {
                return manifest;
            }

            foreach (JsonElement item in catalogs.EnumerateArray())
            {
                string id = item.TryGetProperty(@"id", out JsonElement idElement) ? idElement.GetString() ?? string.Empty : string.Empty;
                TranslationIdentifier.ValidateCatalogId(id);
                var entry = new TranslationManifestCatalog
                {
                    Id = id,
                    DefaultCulture = item.TryGetProperty(@"defaultCulture", out JsonElement cultureElement)
                        ? cultureElement.GetString() ?? @"en"
                        : @"en"
                };
                manifest.Catalogs.Add(entry);
            }

            return manifest;
        }
    }
}

/// <summary>One catalog entry in an optional translation manifest.</summary>
public sealed class TranslationManifestCatalog
{
    /// <summary>Gets or sets the catalog identifier.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>Gets or sets the default culture name.</summary>
    public string DefaultCulture { get; set; } = @"en";
}
