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
/// In-memory catalog for third-party applications. Values are stored in dictionaries rather than UI controls.
/// </summary>
public sealed class DictionaryTranslationCatalog : TranslationCatalogBase
{
    private readonly Dictionary<string, string> _live;

    /// <summary>Initializes a dictionary catalog from built-in defaults.</summary>
    public DictionaryTranslationCatalog(string id, IDictionary<string, string> defaults, CultureInfo? defaultCulture = null, string? displayName = null)
        : base(id, displayName ?? id, defaultCulture ?? CultureInfo.GetCultureInfo(@"en"), defaults)
    {
        _live = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (KeyValuePair<string, string> pair in defaults)
        {
            _live[pair.Key] = pair.Value ?? string.Empty;
        }
    }

    /// <inheritdoc />
    protected override void ApplyLiveValue(string key, string value) => _live[key] = value ?? string.Empty;

    /// <inheritdoc />
    protected override string ReadLiveValue(string key) =>
        _live.TryGetValue(key, out string? value) ? value : string.Empty;
}
