#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Translations;

/// <summary>Describes a registered translation catalog.</summary>
public sealed class TranslationCatalogDescriptor
{
    /// <summary>Initializes a new descriptor.</summary>
    public TranslationCatalogDescriptor(string id, string displayName, CultureInfo defaultCulture)
    {
        TranslationIdentifier.ValidateCatalogId(id);
        ThrowHelper.ThrowIfNull(defaultCulture);
        Id = id;
        DisplayName = string.IsNullOrWhiteSpace(displayName) ? id : displayName;
        DefaultCulture = defaultCulture;
    }

    /// <summary>Gets the stable catalog identifier.</summary>
    public string Id { get; }

    /// <summary>Gets the display name.</summary>
    public string DisplayName { get; }

    /// <summary>Gets the default culture.</summary>
    public CultureInfo DefaultCulture { get; }
}
