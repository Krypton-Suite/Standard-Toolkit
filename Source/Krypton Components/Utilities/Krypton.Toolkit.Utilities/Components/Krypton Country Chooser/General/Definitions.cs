#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

#region Enum CountryKind

/// <summary>
/// How a <see cref="CountryInfo"/> relates to other entries in the country catalog.
/// </summary>
/// <remarks>
/// This is a containment fact from the data source, not a sovereignty judgement.
/// The built-in catalog marks <see cref="DependentTerritory"/> only when Unicode CLDR lists the
/// code as contained by another ISO 3166-1 alpha-2 country. CLDR region groupings such as the
/// European Union are not treated as parent countries.
/// </remarks>
public enum CountryKind
{
    /// <summary>
    /// An ISO 3166-1 entry that the catalog does not list as contained by another country.
    /// </summary>
    Assigned = 0,

    /// <summary>
    /// An entry the catalog lists as contained by another ISO 3166-1 alpha-2 country.
    /// </summary>
    DependentTerritory = 1
}

#endregion

#region Enum CountryMapPlacement

/// <summary>
/// Where the optional world map sits relative to the country list inside
/// <see cref="KryptonCountryChooser"/>.
/// </summary>
public enum CountryMapPlacement
{
    /// <summary>Map to the left of the list.</summary>
    Left = 0,

    /// <summary>Map to the right of the list.</summary>
    Right = 1,

    /// <summary>Map above the list.</summary>
    Above = 2,

    /// <summary>Map below the list.</summary>
    Below = 3
}

#endregion
