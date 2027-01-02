#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Graphs;

/// <summary>Library default graph label format strings.</summary>
public sealed class GraphStrings
{
    /// <summary>Initializes English defaults.</summary>
    public GraphStrings() => Reset();

    /// <summary>Gets or sets the default speed label format.</summary>
    public string SpeedLabelFormat { get; set; } = @"Speed: {0}";

    /// <summary>Gets or sets the default progress label format.</summary>
    public string ProgressLabelFormat { get; set; } = @"Progress: {0}";

    /// <summary>Restores English defaults.</summary>
    public void Reset()
    {
        SpeedLabelFormat = @"Speed: {0}";
        ProgressLabelFormat = @"Progress: {0}";
    }
}

/// <summary>Graphs library translation catalog.</summary>
public static class GraphsTranslationCatalog
{
    /// <summary>Stable catalog identifier.</summary>
    public const string CatalogId = @"Krypton.Graphs";

    /// <summary>Gets the process-wide graph catalog strings.</summary>
    public static GraphStrings Strings { get; } = new GraphStrings();

    /// <summary>Registers the Graphs catalog and auto-discovers <c>GraphsTranslations</c> files.</summary>
    public static ITranslationCatalog Ensure() =>
        TranslationCatalogBootstrap.EnsureObjectGraphCatalog(
            CatalogId,
            Strings,
            @"GraphsTranslations",
            Strings.Reset);
}
