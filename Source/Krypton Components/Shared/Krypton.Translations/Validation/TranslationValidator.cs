#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Translations;

/// <summary>Validates catalogs and documents against built-in keys and placeholders.</summary>
public static class TranslationValidator
{
    /// <summary>Validates the live catalog against its built-in keys.</summary>
    public static TranslationValidationResult ValidateCatalog(ITranslationCatalog catalog)
    {
        ThrowHelper.ThrowIfNull(catalog);
        TranslationDocument document = catalog.ExportDocument();
        return ValidateDocument(catalog, document);
    }

    /// <summary>Validates <paramref name="document"/> against <paramref name="catalog"/>.</summary>
    public static TranslationValidationResult ValidateDocument(ITranslationCatalog catalog, TranslationDocument document)
    {
        ThrowHelper.ThrowIfNull(catalog);
        ThrowHelper.ThrowIfNull(document);

        var result = new TranslationValidationResult();
        if (document.SchemaVersion != TranslationLimits.CurrentSchemaVersion)
        {
            result.Add(TranslationValidationSeverity.Error, @"schema.unsupported", @"Unsupported schema version.");
        }

        if (!string.IsNullOrEmpty(document.CatalogId) &&
            !string.Equals(document.CatalogId, catalog.Id, StringComparison.OrdinalIgnoreCase))
        {
            result.Add(TranslationValidationSeverity.Error, @"catalog.mismatch", @"Catalog identifier does not match.");
        }

        IReadOnlyList<string> keys = catalog.Keys;
        for (int i = 0; i < keys.Count; i++)
        {
            string key = keys[i];
            if (!document.Translations.ContainsKey(key))
            {
                result.Add(TranslationValidationSeverity.Warning, @"key.missing", @"Translation key is missing.", key);
                continue;
            }

            catalog.TryGetString(key, out string? current);
            string source = current ?? string.Empty;
            // Compare placeholders against the live/default value currently on the catalog after export.
            ValidatePlaceholders(result, key, catalog.GetString(key), document.Translations[key]);
        }

        foreach (KeyValuePair<string, string> pair in document.Translations)
        {
            if (!ContainsKey(keys, pair.Key))
            {
                result.Add(TranslationValidationSeverity.Warning, @"key.obsolete", @"Translation key is not part of the catalog.", pair.Key);
            }
        }

        return result;
    }

    private static void ValidatePlaceholders(TranslationValidationResult result, string key, string source, string translated)
    {
        List<string> sourceTokens = ExtractPlaceholders(source);
        List<string> translatedTokens = ExtractPlaceholders(translated);
        for (int i = 0; i < sourceTokens.Count; i++)
        {
            if (!translatedTokens.Contains(sourceTokens[i]))
            {
                result.Add(TranslationValidationSeverity.Error, @"placeholder.missing", @"Translated value is missing placeholder " + sourceTokens[i] + @".", key);
            }
        }
    }

    private static List<string> ExtractPlaceholders(string value)
    {
        var tokens = new List<string>();
        if (string.IsNullOrEmpty(value))
        {
            return tokens;
        }

        for (int i = 0; i < value.Length; i++)
        {
            if (value[i] != '{')
            {
                continue;
            }

            int end = value.IndexOf('}', i + 1);
            if (end < 0)
            {
                break;
            }

            tokens.Add(value.Substring(i, end - i + 1));
            i = end;
        }

        return tokens;
    }

    private static bool ContainsKey(IReadOnlyList<string> keys, string key)
    {
        for (int i = 0; i < keys.Count; i++)
        {
            if (string.Equals(keys[i], key, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }
}
