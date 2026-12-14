#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>
/// File operations shared by <see cref="KryptonThemeCollectionEditor"/> and its window.
/// </summary>
internal static class KryptonThemeCollectionOperations
{
    internal static bool AddFile(string? collectionPath, string sourcePath, IWin32Window? owner, KryptonThemeCollectionEditorStrings strings) =>
        AddFile(collectionPath, sourcePath, owner, strings, relativeFolder: null);

    /// <summary>
    /// Adds <paramref name="sourcePath"/> under <paramref name="relativeFolder"/> when that folder is open.
    /// A null or empty folder stores the file at the top, which is what <see cref="KryptonThemeCollectionEditor.AddFile"/> uses.
    /// </summary>
    internal static bool AddFile(string? collectionPath, string sourcePath, IWin32Window? owner, KryptonThemeCollectionEditorStrings strings, string? relativeFolder)
    {
        if (KryptonPaletteFile.IsDirectoryArchive(collectionPath))
        {
            return AddArchive(collectionPath, sourcePath, owner, strings, relativeFolder);
        }

        var themeName = CollectionThemeName(relativeFolder, sourcePath);
        try
        {
            KryptonPaletteFile.AddToCollection(collectionPath, sourcePath, themeName, replaceExisting: false);
            return true;
        }
        catch (ArgumentException ex) when (IsDuplicate(ex))
        {
            if (!Confirm(owner, ex.Message + Environment.NewLine + Environment.NewLine + strings.ReplaceExistingTheme, strings.DuplicateThemeTitle))
            {
                return false;
            }

            KryptonPaletteFile.AddToCollection(collectionPath, sourcePath, themeName, replaceExisting: true);
            return true;
        }
    }

    internal static void Remove(string? collectionPath, string key)
    {
        if (KryptonPaletteFile.IsDirectoryArchive(collectionPath))
        {
            KryptonPaletteFile.RemoveFromDirectoryArchive(collectionPath, key);
            return;
        }

        KryptonPaletteFile.RemoveFromCollection(collectionPath, key);
    }

    internal static string Extract(string? collectionPath, string destinationDirectory) =>
        KryptonPaletteFile.ExportCollectionToDirectory(collectionPath, destinationDirectory);

    internal static void Reorder(string? collectionPath, IReadOnlyList<string> keys)
    {
        if (KryptonPaletteFile.IsDirectoryArchive(collectionPath))
        {
            KryptonPaletteFile.ReorderDirectoryArchive(collectionPath, keys);
            return;
        }

        KryptonPaletteFile.ReorderCollection(collectionPath, keys);
    }

    internal static void SetName(string? collectionPath, string name, VisualKryptonThemeCollectionEditorForm? form)
    {
        if (string.IsNullOrWhiteSpace(collectionPath) || !File.Exists(collectionPath))
        {
            form?.SetNameText(name);
            return;
        }

        if (KryptonPaletteFile.IsDirectoryArchive(collectionPath))
        {
            KryptonPaletteFile.SetDirectoryArchiveName(collectionPath, name);
        }
        else if (KryptonPaletteFile.IsCollection(collectionPath))
        {
            KryptonPaletteFile.SetCollectionName(collectionPath, name);
        }
        else
        {
            form?.SetNameText(name);
            return;
        }

        form?.SetNameText(name);
        form?.Reload();
    }

    private static bool AddArchive(string? archivePath, string sourcePath, IWin32Window? owner, KryptonThemeCollectionEditorStrings strings, string? relativeFolder)
    {
        var relativePath = StoredArchivePath(relativeFolder, Path.GetFileName(sourcePath));
        try
        {
            KryptonPaletteFile.AddToDirectoryArchive(archivePath, sourcePath, relativePath, replaceExisting: false);
            return true;
        }
        catch (ArgumentException ex) when (IsDuplicate(ex))
        {
            if (!Confirm(owner, ex.Message + Environment.NewLine + Environment.NewLine + strings.ReplaceExistingFile, strings.DuplicateArchiveFileTitle))
            {
                return false;
            }

            KryptonPaletteFile.AddToDirectoryArchive(archivePath, sourcePath, relativePath, replaceExisting: true);
            return true;
        }
    }

    private static string? CollectionThemeName(string? relativeFolder, string sourcePath)
    {
        if (string.IsNullOrWhiteSpace(relativeFolder) || KryptonPaletteFile.IsCollection(sourcePath))
        {
            return null;
        }

        var stem = Path.GetFileNameWithoutExtension(sourcePath);
        return string.IsNullOrWhiteSpace(stem)
            ? null
            : KryptonPaletteFile.CombineCollectionThemePath(relativeFolder, stem);
    }

    private static string StoredArchivePath(string? relativeFolder, string fileName) =>
        string.IsNullOrWhiteSpace(relativeFolder)
            ? fileName
            : KryptonPaletteFile.CombineCollectionThemePath(relativeFolder, fileName);

    private static bool Confirm(IWin32Window? owner, string message, string title)
    {
        var result = owner is null
            ? KryptonMessageBox.Show(message, title, KryptonMessageBoxButtons.YesNo, KryptonMessageBoxIcon.Question)
            : KryptonMessageBox.Show(owner, message, title, KryptonMessageBoxButtons.YesNo, KryptonMessageBoxIcon.Question);
        return result == DialogResult.Yes;
    }

    private static bool IsDuplicate(Exception ex)
    {
        var message = ex.GetBaseException().Message;
        return message.IndexOf(@"Duplicate palette name", StringComparison.OrdinalIgnoreCase) >= 0
               || message.IndexOf(@"Duplicate archive path", StringComparison.OrdinalIgnoreCase) >= 0;
    }
}