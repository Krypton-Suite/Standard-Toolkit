#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Gauges;

/// <summary>
/// Library default gauge chrome strings. Per-instance <c>Caption</c> and <c>Units</c> remain control values.
/// </summary>
public sealed class GaugeStrings
{
    /// <summary>Initializes English defaults.</summary>
    public GaugeStrings() => Reset();

    /// <summary>Gets or sets the default caption applied to new gauges when the instance caption is empty.</summary>
    public string DefaultCaption { get; set; } = string.Empty;

    /// <summary>Gets or sets the default units applied to new gauges when the instance units are empty.</summary>
    public string DefaultUnits { get; set; } = string.Empty;

    /// <summary>Gets or sets the accessible value format. Arguments are caption, value, and units.</summary>
    public string AccessibleValueFormat { get; set; } = @"{0} {1} {2}";

    /// <summary>Restores English defaults.</summary>
    public void Reset()
    {
        DefaultCaption = string.Empty;
        DefaultUnits = string.Empty;
        AccessibleValueFormat = @"{0} {1} {2}";
    }
}

/// <summary>Gauges library translation catalog.</summary>
public static class GaugesTranslationCatalog
{
    /// <summary>Stable catalog identifier.</summary>
    public const string CatalogId = @"Krypton.Gauges";

    /// <summary>Gets the process-wide gauge catalog strings.</summary>
    public static GaugeStrings Strings { get; } = new GaugeStrings();

    /// <summary>Registers the Gauges catalog and auto-discovers <c>GaugesTranslations</c> files.</summary>
    public static ITranslationCatalog Ensure() =>
        TranslationCatalogBootstrap.EnsureObjectGraphCatalog(
            CatalogId,
            Strings,
            @"GaugesTranslations",
            Strings.Reset);
}
