#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Translations;

/// <summary>Culture fallback: exact, neutral parent, catalog default, then application fallback.</summary>
public static class TranslationCultureResolver
{
    /// <summary>Enumerates fallback cultures in resolution order without duplicates.</summary>
    public static IEnumerable<CultureInfo> EnumerateFallback(CultureInfo requested, CultureInfo catalogDefault, CultureInfo? applicationFallback)
    {
        ThrowHelper.ThrowIfNull(requested);
        ThrowHelper.ThrowIfNull(catalogDefault);

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (CultureInfo culture in EnumerateCore(requested, catalogDefault, applicationFallback))
        {
            if (seen.Add(culture.Name))
            {
                yield return culture;
            }
        }
    }

    private static IEnumerable<CultureInfo> EnumerateCore(CultureInfo requested, CultureInfo catalogDefault, CultureInfo? applicationFallback)
    {
        yield return requested;

        CultureInfo? parent = requested.Parent;
        while (parent != null && !string.IsNullOrEmpty(parent.Name))
        {
            yield return parent;
            parent = parent.Parent;
        }

        yield return catalogDefault;

        if (applicationFallback != null)
        {
            yield return applicationFallback;
        }
    }
}
