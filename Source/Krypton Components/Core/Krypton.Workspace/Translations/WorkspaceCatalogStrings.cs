#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Workspace;

/// <summary>Process-wide workspace context-menu strings used as catalog defaults.</summary>
public sealed class WorkspaceCatalogStrings
{
    /// <summary>Initializes English defaults.</summary>
    public WorkspaceCatalogStrings() => Reset();

    /// <summary>Gets or sets the close menu text.</summary>
    public string TextClose { get; set; } = @"&Close";

    /// <summary>Gets or sets the close-all-but-this menu text.</summary>
    public string TextCloseAllButThis { get; set; } = @"Close &All But This";

    /// <summary>Gets or sets the move-next menu text.</summary>
    public string TextMoveNext { get; set; } = @"Move &Next";

    /// <summary>Gets or sets the move-previous menu text.</summary>
    public string TextMovePrevious { get; set; } = @"Move &Previous";

    /// <summary>Gets or sets the split-vertical menu text.</summary>
    public string TextSplitVertical { get; set; } = @"Split &Vertical";

    /// <summary>Gets or sets the split-horizontal menu text.</summary>
    public string TextSplitHorizontal { get; set; } = @"Split &Horizontal";

    /// <summary>Gets or sets the rebalance menu text.</summary>
    public string TextRebalance { get; set; } = @"&Rebalance";

    /// <summary>Gets or sets the maximize menu text.</summary>
    public string TextMaximize { get; set; } = @"&Maximize";

    /// <summary>Gets or sets the restore menu text.</summary>
    public string TextRestore { get; set; } = @"Res&tore";

    /// <summary>Restores English defaults.</summary>
    public void Reset()
    {
        TextClose = @"&Close";
        TextCloseAllButThis = @"Close &All But This";
        TextMoveNext = @"Move &Next";
        TextMovePrevious = @"Move &Previous";
        TextSplitVertical = @"Split &Vertical";
        TextSplitHorizontal = @"Split &Horizontal";
        TextRebalance = @"&Rebalance";
        TextMaximize = @"&Maximize";
        TextRestore = @"Res&tore";
    }
}

/// <summary>Workspace library translation catalog.</summary>
public static class WorkspaceTranslationCatalog
{
    /// <summary>Stable catalog identifier.</summary>
    public const string CatalogId = @"Krypton.Workspace";

    /// <summary>Gets the process-wide workspace catalog strings.</summary>
    public static WorkspaceCatalogStrings Strings { get; } = new WorkspaceCatalogStrings();

    /// <summary>Registers the workspace catalog and auto-discovers <c>WorkspaceTranslations</c> files.</summary>
    public static ITranslationCatalog Ensure() =>
        TranslationCatalogBootstrap.EnsureObjectGraphCatalog(
            CatalogId,
            Strings,
            @"WorkspaceTranslations",
            Strings.Reset);
}
