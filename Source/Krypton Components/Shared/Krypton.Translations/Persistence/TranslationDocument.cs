#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Translations;

/// <summary>In-memory translation catalog document shared by XML and JSON serializers.</summary>
public sealed class TranslationDocument
{
    /// <summary>Initializes an empty document.</summary>
    public TranslationDocument()
    {
        Translations = new Dictionary<string, string>(StringComparer.Ordinal);
        SchemaVersion = TranslationLimits.CurrentSchemaVersion;
        CatalogId = string.Empty;
        Culture = string.Empty;
    }

    /// <summary>Gets or sets the schema version.</summary>
    public int SchemaVersion { get; set; }

    /// <summary>Gets or sets the catalog identifier.</summary>
    public string CatalogId { get; set; }

    /// <summary>Gets or sets the culture name.</summary>
    public string Culture { get; set; }

    /// <summary>Gets the translation map.</summary>
    public Dictionary<string, string> Translations { get; }
}
