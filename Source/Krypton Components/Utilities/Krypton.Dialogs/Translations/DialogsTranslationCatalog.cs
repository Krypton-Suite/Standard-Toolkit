#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Dialogs;

/// <summary>Process-wide Dialogs strings wrapped by the library catalog.</summary>
public sealed class DialogsCatalogStrings
{
    /// <summary>Gets system information strings.</summary>
    public KryptonSystemInformationStrings SystemInformation { get; } = KryptonSystemInformationStrings.Current;

    /// <summary>Gets log viewer strings.</summary>
    public KryptonLogViewerStrings LogViewer { get; } = KryptonLogViewer.Strings;

    /// <summary>Gets bug reporting strings.</summary>
    public KryptonBugReportingDialogStrings BugReporting { get; } = KryptonBugReportingDialog.Strings;

    /// <summary>Gets file operation strings.</summary>
    public KryptonFileOperationStrings FileOperation { get; } = new KryptonFileOperationStrings();

    /// <summary>Restores English defaults.</summary>
    public void Reset()
    {
        SystemInformation.Reset();
        LogViewer.Reset();
        BugReporting.Reset();
        FileOperation.Reset();
    }
}

/// <summary>Dialogs library translation catalog.</summary>
public static class DialogsTranslationCatalog
{
    /// <summary>Stable catalog identifier.</summary>
    public const string CatalogId = @"Krypton.Dialogs";

    /// <summary>Gets the process-wide Dialogs catalog strings.</summary>
    public static DialogsCatalogStrings Strings { get; } = new DialogsCatalogStrings();

    /// <summary>Registers the Dialogs catalog and auto-discovers <c>DialogsTranslations</c> files.</summary>
    public static ITranslationCatalog Ensure() =>
        TranslationCatalogBootstrap.EnsureObjectGraphCatalog(
            CatalogId,
            Strings,
            @"DialogsTranslations",
            Strings.Reset);
}
