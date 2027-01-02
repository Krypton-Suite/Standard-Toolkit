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
/// A library-owned set of translation keys and values. Catalogs can load, save, and change culture
/// without using <see cref="KryptonTranslationManager"/>.
/// </summary>
public interface ITranslationCatalog
{
    /// <summary>Gets the stable catalog identifier, for example <c>Krypton.Toolkit</c>.</summary>
    string Id { get; }

    /// <summary>Gets the display name used in diagnostics and tooling.</summary>
    string DisplayName { get; }

    /// <summary>Gets the catalog default culture used when a requested culture file is missing.</summary>
    CultureInfo DefaultCulture { get; }

    /// <summary>Gets the culture currently applied to this catalog. Changing it does not change thread UI culture.</summary>
    CultureInfo CurrentCulture { get; }

    /// <summary>Gets the built-in translation keys owned by this catalog.</summary>
    IReadOnlyList<string> Keys { get; }

    /// <summary>Gets the cultures this catalog can currently resolve, including the default culture.</summary>
    IReadOnlyList<CultureInfo> GetAvailableCultures();

    /// <summary>
    /// Returns the translated value for <paramref name="key"/>, falling back to the built-in default when needed.
    /// </summary>
    /// <param name="key">Stable translation key.</param>
    /// <returns>The resolved string.</returns>
    string GetString(string key);

    /// <summary>Tries to resolve <paramref name="key"/> without throwing when the key is unknown.</summary>
    bool TryGetString(string key, out string? value);

    /// <summary>Sets a translation value on the live catalog.</summary>
    void SetString(string key, string? value);

    /// <summary>Restores built-in default values.</summary>
    void Reset();

    /// <summary>
    /// Applies <paramref name="culture"/> to this catalog only. Thread and application cultures are left unchanged.
    /// </summary>
    /// <returns><see langword="true"/> when a matching configuration was loaded; otherwise built-in defaults remain or are restored.</returns>
    bool TrySetCulture(CultureInfo culture, string? directory = null);

    /// <summary>Exports the live catalog values.</summary>
    TranslationDocument ExportDocument();

    /// <summary>Applies a previously loaded document. Failed imports leave the previous values in place.</summary>
    void ImportDocument(TranslationDocument document, bool resetFirst);
}
