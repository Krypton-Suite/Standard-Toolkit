#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Translations;

/// <summary>Identifies the catalog and culture affected by a translation change.</summary>
public sealed class TranslationCatalogEventArgs : EventArgs
{
    /// <summary>Initializes event data.</summary>
    public TranslationCatalogEventArgs(string catalogId, CultureInfo? culture, string? path = null, Exception? error = null)
    {
        CatalogId = catalogId ?? string.Empty;
        Culture = culture;
        Path = path;
        Error = error;
    }

    /// <summary>Gets the catalog identifier.</summary>
    public string CatalogId { get; }

    /// <summary>Gets the culture, if known.</summary>
    public CultureInfo? Culture { get; }

    /// <summary>Gets the related file path, if any.</summary>
    public string? Path { get; }

    /// <summary>Gets the error, if the operation failed.</summary>
    public Exception? Error { get; }
}
