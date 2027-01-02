#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Translations;

/// <summary>Controls how a merge treats existing translations.</summary>
public sealed class TranslationMergePolicy
{
    /// <summary>Gets or sets whether existing translated values are preserved. Defaults to <see langword="true"/>.</summary>
    public bool PreserveExisting { get; set; } = true;

    /// <summary>Gets or sets whether missing keys are added from source defaults. Defaults to <see langword="true"/>.</summary>
    public bool AddMissing { get; set; } = true;

    /// <summary>Gets or sets whether obsolete keys are removed. Defaults to <see langword="false"/>.</summary>
    public bool RemoveObsolete { get; set; }

    /// <summary>Gets or sets whether the merge is preview-only.</summary>
    public bool PreviewOnly { get; set; }
}

/// <summary>Merge preview or result.</summary>
public sealed class TranslationMergeResult
{
    /// <summary>Initializes an empty result.</summary>
    public TranslationMergeResult()
    {
        Added = new List<string>();
        Preserved = new List<string>();
        Removed = new List<string>();
        Missing = new List<string>();
        Document = new TranslationDocument();
    }

    /// <summary>Gets keys added from source defaults.</summary>
    public List<string> Added { get; }

    /// <summary>Gets keys whose existing translations were preserved.</summary>
    public List<string> Preserved { get; }

    /// <summary>Gets obsolete keys identified during the merge.</summary>
    public List<string> Removed { get; }

    /// <summary>Gets source keys that remain untranslated.</summary>
    public List<string> Missing { get; }

    /// <summary>Gets the merged document.</summary>
    public TranslationDocument Document { get; set; }
}

/// <summary>Non-destructive merge of source defaults with an existing translation document.</summary>
public static class TranslationMerger
{
    /// <summary>Merges <paramref name="existing"/> onto <paramref name="sourceDefaults"/>.</summary>
    public static TranslationMergeResult Merge(TranslationDocument sourceDefaults, TranslationDocument existing, TranslationMergePolicy? policy = null)
    {
        ThrowHelper.ThrowIfNull(sourceDefaults);
        ThrowHelper.ThrowIfNull(existing);
        policy ??= new TranslationMergePolicy();

        var result = new TranslationMergeResult
        {
            Document = new TranslationDocument
            {
                SchemaVersion = TranslationLimits.CurrentSchemaVersion,
                CatalogId = string.IsNullOrEmpty(existing.CatalogId) ? sourceDefaults.CatalogId : existing.CatalogId,
                Culture = string.IsNullOrEmpty(existing.Culture) ? sourceDefaults.Culture : existing.Culture
            }
        };

        foreach (KeyValuePair<string, string> source in sourceDefaults.Translations)
        {
            if (existing.Translations.TryGetValue(source.Key, out string? existingValue) && policy.PreserveExisting)
            {
                result.Document.Translations[source.Key] = existingValue ?? string.Empty;
                result.Preserved.Add(source.Key);
            }
            else if (policy.AddMissing)
            {
                result.Document.Translations[source.Key] = source.Value ?? string.Empty;
                result.Added.Add(source.Key);
                result.Missing.Add(source.Key);
            }
        }

        foreach (KeyValuePair<string, string> pair in existing.Translations)
        {
            if (sourceDefaults.Translations.ContainsKey(pair.Key))
            {
                continue;
            }

            result.Removed.Add(pair.Key);
            if (!policy.RemoveObsolete)
            {
                result.Document.Translations[pair.Key] = pair.Value ?? string.Empty;
            }
        }

        return result;
    }
}
