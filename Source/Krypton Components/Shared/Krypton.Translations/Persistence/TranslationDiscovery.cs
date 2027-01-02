#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Translations;

/// <summary>Result of probing the file store for a catalog culture.</summary>
public sealed class TranslationDiscoveryResult
{
    /// <summary>Initializes a discovery result.</summary>
    public TranslationDiscoveryResult(string? path, CultureInfo requestedCulture, CultureInfo? resolvedCulture)
    {
        Path = path;
        RequestedCulture = requestedCulture;
        ResolvedCulture = resolvedCulture;
    }

    /// <summary>Gets the matched file path, if any.</summary>
    public string? Path { get; }

    /// <summary>Gets the requested culture.</summary>
    public CultureInfo RequestedCulture { get; }

    /// <summary>Gets the culture inferred from the matched file, if any.</summary>
    public CultureInfo? ResolvedCulture { get; }
}

/// <summary>Discovers translation configuration files for a catalog.</summary>
public static class TranslationDiscovery
{
    /// <summary>Finds the first existing candidate path for <paramref name="culture"/>.</summary>
    public static TranslationDiscoveryResult FindBestMatch(TranslationFileStore store, string catalogId, CultureInfo culture, string? legacyBaseName)
    {
        ThrowHelper.ThrowIfNull(store);
        ThrowHelper.ThrowIfNull(culture);

        IReadOnlyList<string> candidates = store.GetCandidatePaths(catalogId, culture, legacyBaseName);
        for (int i = 0; i < candidates.Count; i++)
        {
            string path = candidates[i];
            if (File.Exists(path))
            {
                return new TranslationDiscoveryResult(path, culture, culture);
            }
        }

        return new TranslationDiscoveryResult(null, culture, null);
    }
}
