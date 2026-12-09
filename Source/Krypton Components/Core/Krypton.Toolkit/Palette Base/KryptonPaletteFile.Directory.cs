#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit;

/// <content>
/// Directory scan, folder-as-package, and pack-from-folder helpers for <see cref="KryptonPaletteFile"/>.
/// Theme names use <c>/</c> as a portable folder separator (no container-version bump).
/// </content>
public static partial class KryptonPaletteFile
{
    /// <summary>
    /// Separator stored in collection theme names that represent a folder path.
    /// </summary>
    public const char CollectionPathSeparator = '/';

    /// <summary>
    /// Returns whether <paramref name="themeName"/> encodes a folder path (<c>/</c> or <c>\</c>).
    /// </summary>
    /// <param name="themeName">Pack theme name or relative file path.</param>
    /// <returns><see langword="true"/> when the name contains a path separator.</returns>
    public static bool IsCollectionThemePath(string? themeName)
    {
        if (string.IsNullOrWhiteSpace(themeName))
        {
            return false;
        }

        return themeName!.IndexOf(CollectionPathSeparator) >= 0
               || themeName.IndexOf(Path.DirectorySeparatorChar) >= 0
               || themeName.IndexOf(Path.AltDirectorySeparatorChar) >= 0;
    }

    /// <summary>
    /// Normalises a relative palette path to collection form: <c>/</c> separators, no leading or trailing slash.
    /// </summary>
    /// <param name="relativePath">Disk-relative or collection theme name. May be empty.</param>
    /// <returns>Normalised path, or empty when <paramref name="relativePath"/> is empty.</returns>
    public static string NormalizeCollectionThemeName(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return string.Empty;
        }

        var normalised = relativePath?.Trim().Replace('\\', CollectionPathSeparator);
        while (normalised != null && normalised.IndexOf(@"//", StringComparison.Ordinal) >= 0)
        {
            normalised = normalised.Replace(@"//", @"/");
        }

        return normalised?.Trim(CollectionPathSeparator) ?? string.Empty;
    }

    /// <summary>
    /// Splits a collection theme name or relative path into folder and leaf segments.
    /// </summary>
    /// <param name="themeName">Pack theme name.</param>
    /// <returns>Segments in order. Empty when <paramref name="themeName"/> is empty.</returns>
    public static string[] SplitCollectionThemePath(string? themeName)
    {
        var normalised = NormalizeCollectionThemeName(themeName);
        return string.IsNullOrEmpty(normalised)
            ? []
            : normalised.Split([CollectionPathSeparator], StringSplitOptions.RemoveEmptyEntries);
    }

    /// <summary>
    /// Joins two pack path fragments with <see cref="CollectionPathSeparator"/>.
    /// </summary>
    /// <param name="left">Parent path. May be empty.</param>
    /// <param name="right">Child path. May be empty.</param>
    /// <returns>Combined path. <paramref name="right"/> is returned unchanged when it already starts with <paramref name="left"/>.</returns>
    public static string CombineCollectionThemePath(string? left, string? right)
    {
        var parent = NormalizeCollectionThemeName(left);
        var child = NormalizeCollectionThemeName(right);
        if (string.IsNullOrEmpty(parent))
        {
            return child;
        }

        if (string.IsNullOrEmpty(child))
        {
            return parent;
        }

        if (string.Equals(child, parent, StringComparison.OrdinalIgnoreCase)
            || child.StartsWith(parent + CollectionPathSeparator, StringComparison.OrdinalIgnoreCase))
        {
            return child;
        }

        return parent + CollectionPathSeparator + child;
    }

    /// <summary>
    /// Converts a collection theme name to a display path using the platform directory separator.
    /// </summary>
    /// <param name="themeName">Pack theme name or relative path.</param>
    /// <returns>Display string, or empty when <paramref name="themeName"/> is empty.</returns>
    public static string ToDisplayPath(string? themeName) =>
        NormalizeCollectionThemeName(themeName).Replace(CollectionPathSeparator, Path.DirectorySeparatorChar);

    /// <summary>
    /// Returns the collection theme name for a file under <paramref name="rootDirectory"/>
    /// (relative path, <c>/</c> separators, palette extension removed).
    /// </summary>
    /// <param name="filePath">Palette file path.</param>
    /// <param name="rootDirectory">Folder that is treated as the path root.</param>
    /// <returns>Relative pack name, or the file stem when the file is not under the root.</returns>
    public static string GetRelativeCollectionThemeName(string filePath, string rootDirectory)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(filePath);

        var relative = GetRelativePath(rootDirectory, filePath);
        return StripPaletteExtension(NormalizeCollectionThemeName(relative));
    }

    /// <summary>
    /// Lists palette files in a folder. Missing folders yield an empty array.
    /// </summary>
    /// <param name="directory">Folder to scan.</param>
    /// <param name="searchSubdirectories">When <see langword="true"/>, include nested folders.</param>
    /// <param name="includeKthemex">Include <c>*.kthemex</c>.</param>
    /// <param name="includeKtheme">Include <c>*.ktheme</c>.</param>
    /// <param name="includeXml">Include legacy <c>*.xml</c>.</param>
    /// <returns>Full paths, sorted ordinal ignore-case.</returns>
    // ToDo V120 LTS: Remove includeXml (default listing of *.xml). Callers should UpgradeXmlToKthemex first.
    public static string[] GetPaletteFiles(string directory,
        bool searchSubdirectories = false,
        bool includeKthemex = true,
        bool includeKtheme = true,
        bool includeXml = true)
    {
        if (string.IsNullOrWhiteSpace(directory) || !Directory.Exists(directory))
        {
            return [];
        }

        var option = searchSubdirectories ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
        var files = new List<string>();
        AddPaletteFiles(files, directory, @"*." + Extension, includeKthemex, option);
        AddPaletteFiles(files, directory, @"*." + BinaryExtension, includeKtheme, option);
        // ToDo V120 LTS: Stop scanning *.xml once XmlExtension is removed.
        AddPaletteFiles(files, directory, @"*." + XmlExtension, includeXml, option);
        files.Sort(StringComparer.OrdinalIgnoreCase);
        return [.. files];
    }

    /// <summary>
    /// Rewrites every Krypton palette <c>.xml</c> under <paramref name="directory"/> as <c>.kthemex</c>
    /// beside the source (nested folders included). Source files are left in place.
    /// </summary>
    /// <param name="directory">Folder to scan.</param>
    /// <returns>Converted paths, skipped non-palette XML, and per-file errors.</returns>
    /// <exception cref="ArgumentException">The folder does not exist.</exception>
    // ToDo V120 LTS: Remove with XmlExtension. Callers should already have .kthemex files.
    public static KryptonPaletteDirectoryUpgradeResult UpgradeXmlToKthemexFromDirectory(string directory) =>
        UpgradeXmlToKthemexFromDirectory(directory, searchSubdirectories: true);

    /// <summary>
    /// Rewrites every Krypton palette <c>.xml</c> under <paramref name="directory"/> as <c>.kthemex</c>
    /// beside the source. Source files are left in place. Non-palette <c>.xml</c> is skipped.
    /// A failure on one file does not stop the rest.
    /// </summary>
    /// <param name="directory">Folder to scan.</param>
    /// <param name="searchSubdirectories">When <see langword="true"/>, include nested folders.</param>
    /// <returns>Converted paths, skipped non-palette XML, and per-file errors.</returns>
    /// <exception cref="ArgumentException">The folder does not exist.</exception>
    // ToDo V120 LTS: Remove with XmlExtension. Callers should already have .kthemex files.
    public static KryptonPaletteDirectoryUpgradeResult UpgradeXmlToKthemexFromDirectory(string directory,
        bool searchSubdirectories)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(directory);

        if (!Directory.Exists(directory))
        {
            ThrowHelper.ThrowArgumentException(@"Palette folder does not exist.", nameof(directory));
        }

        var xmlFiles = GetPaletteFiles(directory, searchSubdirectories, includeKthemex: false, includeKtheme: false,
            includeXml: true);
        var converted = new List<string>();
        var sources = new List<string>();
        var skipped = new List<string>();
        var errors = new List<KryptonPaletteDirectoryUpgradeError>();

        for (var i = 0; i < xmlFiles.Length; i++)
        {
            var sourcePath = xmlFiles[i];
            try
            {
                if (!IsKryptonPaletteXmlFile(sourcePath))
                {
                    skipped.Add(sourcePath);
                    continue;
                }

                converted.Add(UpgradeXmlToKthemex(sourcePath));
                sources.Add(sourcePath);
            }
            catch (Exception ex)
            {
                errors.Add(new KryptonPaletteDirectoryUpgradeError(sourcePath, ex.Message));
            }
        }

        return new KryptonPaletteDirectoryUpgradeResult([.. converted], [.. sources], [.. skipped],
            [.. errors]);
    }

    private static bool IsKryptonPaletteXmlFile(string path)
    {
        using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            return KryptonPaletteBinaryPersistence.TryGetSchemaVersion(stream, out _);
        }
    }

    /// <summary>
    /// Stores every palette file under <paramref name="sourceDirectory"/> into one version
    /// <see cref="DirectoryArchiveVersion"/> <c>.ktheme</c> archive. The original file bytes and relative
    /// <c>/</c> paths are kept. Theme names still come from the directory walk, so a nested <c>.ktheme</c> is flattened on import.
    /// </summary>
    /// <param name="destinationPath">File to create or overwrite. Must be <c>.ktheme</c>.</param>
    /// <param name="sourceDirectory">Folder of <c>.kthemex</c> / <c>.ktheme</c> / legacy <c>.xml</c> files.</param>
    /// <returns>The full destination path.</returns>
    public static string ExportCollectionFromDirectory(string destinationPath, string sourceDirectory) =>
        ExportCollectionFromDirectory(destinationPath, sourceDirectory, searchSubdirectories: true, ignoreDefaults: false, collectionName: null);

    /// <summary>
    /// Stores palette files under <paramref name="sourceDirectory"/> into one <c>.ktheme</c>.
    /// </summary>
    /// <param name="destinationPath">File to create or overwrite. Must be <c>.ktheme</c>.</param>
    /// <param name="sourceDirectory">Folder of palette files.</param>
    /// <param name="searchSubdirectories">When <see langword="true"/>, include nested folders.</param>
    /// <param name="ignoreDefaults">Ignored. The archive stores the original file bytes and does not re-serialize them.</param>
    /// <param name="collectionName">Optional collection display name (header). Defaults to the folder name.</param>
    /// <returns>The full destination path.</returns>
    public static string ExportCollectionFromDirectory(string destinationPath,
        string sourceDirectory,
        bool searchSubdirectories,
        bool ignoreDefaults,
        string? collectionName)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(destinationPath);
        ThrowHelper.ThrowIfNullOrWhiteSpace(sourceDirectory);

        if (!Directory.Exists(sourceDirectory))
        {
            ThrowHelper.ThrowArgumentException(@"Palette folder does not exist.", nameof(sourceDirectory));
        }

        RejectJsonPalettePath(destinationPath, nameof(destinationPath));
        // Original bytes are stored, so ignoreDefaults does not re-serialize the folder.
        _ = ignoreDefaults;
        if (FormatFromPath(destinationPath) != KryptonPaletteFileFormat.PaletteBinary)
        {
            ThrowHelper.ThrowArgumentException(@"Multi-theme collections can only be written as .ktheme.", nameof(destinationPath));
        }

        var destFull = Path.GetFullPath(destinationPath);
        var sources = GetPaletteFiles(sourceDirectory, searchSubdirectories);
        var stored = new List<KryptonPaletteBinaryPersistence.DirectoryArchiveFile>();
        for (var i = 0; i < sources.Length; i++)
        {
            var file = sources[i];
            if (string.Equals(Path.GetFullPath(file), destFull, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var relative = NormalizeCollectionThemeName(GetRelativePath(sourceDirectory, file));
            EnsureLegalArchiveRelativePath(relative);
            stored.Add(new KryptonPaletteBinaryPersistence.DirectoryArchiveFile(relative, File.ReadAllBytes(file)));
        }

        if (stored.Count == 0)
        {
            ThrowHelper.ThrowArgumentException(@"The folder does not contain any palette files.", nameof(sourceDirectory));
        }

        var headerName = string.IsNullOrWhiteSpace(collectionName)
            ? DirectoryDisplayName(sourceDirectory)
            : collectionName;
        using (var stream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            KryptonPaletteBinaryPersistence.WriteDirectoryArchive(stream, headerName, [.. stored]);
        }

        return destFull;
    }

    /// <summary>
    /// Writes each theme in a palette file to a <c>.kthemex</c> under <paramref name="destinationDirectory"/>.
    /// A theme name <c>Office Themes/2013/Access 2013</c> becomes
    /// <c>Office Themes\2013\Access 2013.kthemex</c>. Existing files at those paths are overwritten.
    /// Other files in the destination are left in place.
    /// </summary>
    /// <param name="sourcePath">Existing <c>.ktheme</c>, <c>.kthemex</c>, or legacy <c>.xml</c> file.</param>
    /// <param name="destinationDirectory">Folder to create or fill. A directory source is rejected.</param>
    /// <returns>The full destination directory.</returns>
    /// <exception cref="ArgumentException">The source is a directory, is missing, or a theme name is not a legal path.</exception>
    public static string ExportCollectionToDirectory(string? sourcePath, string destinationDirectory)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(sourcePath);
        ThrowHelper.ThrowIfNullOrWhiteSpace(destinationDirectory);
        RejectJsonPalettePath(sourcePath, nameof(sourcePath));

        if (Directory.Exists(sourcePath))
        {
            ThrowHelper.ThrowArgumentException(@"Source is already a palette folder.", nameof(sourcePath));
        }

        if (!File.Exists(sourcePath))
        {
            throw new FileNotFoundException(@"Palette file was not found.", sourcePath);
        }

        if (IsDirectoryArchive(sourcePath))
        {
            Directory.CreateDirectory(destinationDirectory);
            using (var stream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                var files = KryptonPaletteBinaryPersistence.ReadDirectoryArchive(stream, out _);
                WriteArchiveFiles(destinationDirectory, files);
            }

            return Path.GetFullPath(destinationDirectory);
        }

        var names = GetThemeNames(sourcePath);
        if (names.Length == 0)
        {
            ThrowHelper.ThrowArgumentException(@"The palette file does not contain any themes.", nameof(sourcePath));
        }

        Directory.CreateDirectory(destinationDirectory);
        for (var i = 0; i < names.Length; i++)
        {
            var destinationFile = CombineThemeFilePath(destinationDirectory, names[i]);
            var folder = Path.GetDirectoryName(destinationFile);
            if (!string.IsNullOrEmpty(folder))
            {
                Directory.CreateDirectory(folder);
            }

            using var palette = new KryptonCustomPaletteBase();
            if (string.IsNullOrWhiteSpace(names[i]))
            {
                palette.Import(sourcePath, silent: true);
            }
            else
            {
                palette.Import(sourcePath, names[i], silent: true);
            }

            palette.Export(destinationFile, ignoreDefaults: false, silent: true, KryptonPaletteFileFormat.Xml);
        }

        return Path.GetFullPath(destinationDirectory);
    }

    /// <summary>
    /// Returns whether <paramref name="path"/> is a version <see cref="DirectoryArchiveVersion"/> directory archive.
    /// </summary>
    /// <param name="path">File to test. A missing file or a folder returns <see langword="false"/>.</param>
    /// <returns><see langword="true"/> when the file is a directory archive.</returns>
    public static bool IsDirectoryArchive(string? path)
    {
        if (string.IsNullOrWhiteSpace(path) || Directory.Exists(path) || !File.Exists(path))
        {
            return false;
        }

        return TryGetContainerVersion(path, out var version) && version == DirectoryArchiveVersion;
    }

    /// <summary>
    /// Returns the relative <c>/</c> paths stored in a directory archive, including file extensions.
    /// </summary>
    /// <param name="archivePath">Existing directory archive.</param>
    /// <returns>Stored paths in archive order.</returns>
    public static string[] GetDirectoryArchiveFiles(string archivePath)
    {
        var files = ReadArchiveFiles(archivePath, out _);
        var paths = new string[files.Length];
        for (var i = 0; i < files.Length; i++)
        {
            paths[i] = files[i].RelativePath;
        }

        return paths;
    }

    /// <summary>
    /// Finds the stored file that produces <paramref name="themeName"/>.
    /// </summary>
    /// <param name="archivePath">Existing directory archive.</param>
    /// <param name="themeName">Theme name from <see cref="GetThemeNames"/>.</param>
    /// <param name="relativePath">Stored relative path, including the extension, when the theme is found.</param>
    /// <param name="wholeFile">
    /// <see langword="true"/> when that stored file contains only this theme.
    /// </param>
    /// <returns><see langword="false"/> when the archive has no theme with that name.</returns>
    public static bool TryResolveDirectoryArchiveTheme(string archivePath, string themeName, out string relativePath, out bool wholeFile)
    {
        relativePath = string.Empty;
        wholeFile = false;
        EnsureDirectoryArchive(archivePath);
        if (string.IsNullOrWhiteSpace(themeName))
        {
            return false;
        }

        var files = ReadArchiveFiles(archivePath, out _);
        var temp = WriteArchiveFilesToTemp(files);
        try
        {
            var themes = ListDirectoryThemes(temp);
            var match = -1;
            for (var i = 0; i < themes.Count; i++)
            {
                if (string.Equals(themes[i].ThemeName, themeName, StringComparison.OrdinalIgnoreCase))
                {
                    match = i;
                    break;
                }
            }

            if (match < 0)
            {
                return false;
            }

            var filePath = themes[match].FilePath;
            var themesInFile = 0;
            for (var i = 0; i < themes.Count; i++)
            {
                if (string.Equals(themes[i].FilePath, filePath, StringComparison.OrdinalIgnoreCase))
                {
                    themesInFile++;
                }
            }

            relativePath = NormalizeCollectionThemeName(GetRelativePath(temp, filePath));
            wholeFile = themesInFile == 1;
            return true;
        }
        finally
        {
            DeleteMaterializedDirectory(temp);
        }
    }

    /// <summary>
    /// Copies <paramref name="sourcePath"/> into a directory archive. Other stored files are unchanged.
    /// </summary>
    /// <param name="archivePath">Existing directory archive.</param>
    /// <param name="sourcePath">Palette file to copy (<c>.kthemex</c>, <c>.ktheme</c>, or <c>.xml</c>).</param>
    /// <param name="relativePath">Stored path. The source file name is used when this is empty.</param>
    /// <param name="replaceExisting"><see langword="true"/> to overwrite a stored file with the same path.</param>
    /// <returns>The full archive path.</returns>
    public static string AddToDirectoryArchive(string? archivePath, string sourcePath, string? relativePath, bool replaceExisting)
    {
        EnsureDirectoryArchive(archivePath);
        ThrowHelper.ThrowIfNullOrWhiteSpace(sourcePath);
        if (!File.Exists(sourcePath))
        {
            throw new FileNotFoundException(@"Palette file was not found.", sourcePath);
        }

        if (!IsArchivePaletteFile(sourcePath))
        {
            ThrowHelper.ThrowArgumentException(@"Only a .kthemex, .ktheme, or .xml palette file can be added to a directory archive.", nameof(sourcePath));
        }

        var storedPath = string.IsNullOrWhiteSpace(relativePath)
            ? NormalizeCollectionThemeName(Path.GetFileName(sourcePath))
            : NormalizeCollectionThemeName(relativePath);
        EnsureLegalArchiveRelativePath(storedPath);

        var files = ReadArchiveFiles(archivePath, out var displayName).ToList();
        var index = FindArchiveFile(files, storedPath);
        var bytes = File.ReadAllBytes(sourcePath);
        if (index >= 0)
        {
            if (!replaceExisting)
            {
                ThrowHelper.ThrowArgumentException($@"Duplicate archive path '{storedPath}'.", nameof(relativePath));
            }

            files[index] = new KryptonPaletteBinaryPersistence.DirectoryArchiveFile(files[index].RelativePath, bytes);
        }
        else
        {
            files.Add(new KryptonPaletteBinaryPersistence.DirectoryArchiveFile(storedPath, bytes));
        }

        return RewriteDirectoryArchive(archivePath, displayName, files);
    }

    /// <summary>
    /// Removes one stored file from a directory archive. The last remaining file cannot be removed.
    /// </summary>
    /// <param name="archivePath">Existing directory archive.</param>
    /// <param name="relativePath">Stored relative path, including the extension.</param>
    /// <returns>The full archive path.</returns>
    public static string RemoveFromDirectoryArchive(string? archivePath, string relativePath)
    {
        EnsureDirectoryArchive(archivePath);
        var storedPath = NormalizeCollectionThemeName(relativePath);
        var files = ReadArchiveFiles(archivePath, out var displayName).ToList();
        if (files.Count <= 1)
        {
            ThrowHelper.ThrowArgumentException(@"The last file in a directory archive cannot be removed.", nameof(relativePath));
        }

        var index = FindArchiveFile(files, storedPath);
        if (index < 0)
        {
            ThrowHelper.ThrowArgumentException($@"Archive file '{storedPath}' was not found.", nameof(relativePath));
        }

        files.RemoveAt(index);
        return RewriteDirectoryArchive(archivePath, displayName, files);
    }

    /// <summary>
    /// Replaces the bytes of one stored file. The other files and the display name stay the same.
    /// </summary>
    /// <param name="archivePath">Existing directory archive.</param>
    /// <param name="relativePath">Stored relative path, including the extension.</param>
    /// <param name="sourcePath">File whose bytes replace the stored file.</param>
    /// <returns>The full archive path.</returns>
    public static string ReplaceDirectoryArchiveFile(string archivePath, string relativePath, string sourcePath)
    {
        EnsureDirectoryArchive(archivePath);
        ThrowHelper.ThrowIfNullOrWhiteSpace(sourcePath);
        if (!File.Exists(sourcePath))
        {
            throw new FileNotFoundException(@"Palette file was not found.", sourcePath);
        }

        var storedPath = NormalizeCollectionThemeName(relativePath);
        var files = ReadArchiveFiles(archivePath, out var displayName).ToList();
        var index = FindArchiveFile(files, storedPath);
        if (index < 0)
        {
            ThrowHelper.ThrowArgumentException($@"Archive file '{storedPath}' was not found.", nameof(relativePath));
        }

        files[index] = new KryptonPaletteBinaryPersistence.DirectoryArchiveFile(files[index].RelativePath, File.ReadAllBytes(sourcePath));
        return RewriteDirectoryArchive(archivePath, displayName, files);
    }

    /// <summary>
    /// Changes the display name stored in a directory archive. Stored files are unchanged.
    /// </summary>
    /// <param name="archivePath">Existing directory archive.</param>
    /// <param name="displayName">New header name. May be empty.</param>
    /// <returns>The full archive path.</returns>
    public static string SetDirectoryArchiveName(string? archivePath, string? displayName)
    {
        EnsureDirectoryArchive(archivePath);
        var files = ReadArchiveFiles(archivePath, out _);
        return RewriteDirectoryArchive(archivePath, displayName ?? string.Empty, [.. files]);
    }

    /// <summary>
    /// Rewrites a directory archive so the stored files are in <paramref name="relativePaths"/> order.
    /// Each file’s bytes and the display name stay the same.
    /// </summary>
    /// <param name="archivePath">Existing directory archive.</param>
    /// <param name="relativePaths">Every stored path exactly once, including extensions.</param>
    /// <returns>The full archive path.</returns>
    public static string ReorderDirectoryArchive(string? archivePath, IReadOnlyList<string> relativePaths)
    {
        EnsureDirectoryArchive(archivePath);
        ThrowHelper.ThrowIfNull(relativePaths);
        var files = ReadArchiveFiles(archivePath, out var displayName).ToList();
        if (relativePaths.Count != files.Count)
        {
            ThrowHelper.ThrowArgumentException(@"Archive order must list every stored file exactly once.", nameof(relativePaths));
        }

        var used = new bool[files.Count];
        var ordered = new List<KryptonPaletteBinaryPersistence.DirectoryArchiveFile>(files.Count);
        for (var i = 0; i < relativePaths.Count; i++)
        {
            var storedPath = NormalizeCollectionThemeName(relativePaths[i]);
            var index = -1;
            for (var fileIndex = 0; fileIndex < files.Count; fileIndex++)
            {
                if (used[fileIndex])
                {
                    continue;
                }

                if (string.Equals(NormalizeCollectionThemeName(files[fileIndex].RelativePath), storedPath, StringComparison.OrdinalIgnoreCase))
                {
                    index = fileIndex;
                    break;
                }
            }

            if (index < 0)
            {
                ThrowHelper.ThrowArgumentException(@"Archive order must list every stored file exactly once.", nameof(relativePaths));
            }

            used[index] = true;
            ordered.Add(files[index]);
        }

        return RewriteDirectoryArchive(archivePath, displayName, ordered);
    }

    /// <summary>
    /// Copies one stored file out of a directory archive. The archive is not changed.
    /// </summary>
    /// <param name="archivePath">Existing directory archive.</param>
    /// <param name="relativePath">Stored relative path, including the extension.</param>
    /// <param name="destinationDirectory">Folder to create or fill. Relative folders inside the archive are recreated.</param>
    /// <returns>The full path of the written file.</returns>
    public static string ExportDirectoryArchiveFile(string archivePath, string relativePath, string destinationDirectory)
    {
        EnsureDirectoryArchive(archivePath);
        ThrowHelper.ThrowIfNullOrWhiteSpace(relativePath);
        ThrowHelper.ThrowIfNullOrWhiteSpace(destinationDirectory);
        var storedPath = NormalizeCollectionThemeName(relativePath);
        EnsureLegalArchiveRelativePath(storedPath);
        var files = ReadArchiveFiles(archivePath, out _).ToList();
        var index = FindArchiveFile(files, storedPath);
        if (index < 0)
        {
            ThrowHelper.ThrowArgumentException($@"Archive file '{storedPath}' was not found.", nameof(relativePath));
        }

        Directory.CreateDirectory(destinationDirectory);
        var destinationFile = CombineArchiveRelativePath(destinationDirectory, files[index].RelativePath);
        var folder = Path.GetDirectoryName(destinationFile);
        if (!string.IsNullOrEmpty(folder))
        {
            Directory.CreateDirectory(folder);
        }

        File.WriteAllBytes(destinationFile, files[index].Bytes);
        return Path.GetFullPath(destinationFile);
    }

    private static void EnsureDirectoryArchive(string? archivePath)
    {
        if (!IsDirectoryArchive(archivePath))
        {
            ThrowHelper.ThrowArgumentException(@"File is not a directory archive.", nameof(archivePath));
        }
    }

    private static bool IsArchivePaletteFile(string path)
    {
        var extension = Path.GetExtension(path);
        return string.Equals(extension, @"." + Extension, StringComparison.OrdinalIgnoreCase)
            || string.Equals(extension, @"." + BinaryExtension, StringComparison.OrdinalIgnoreCase)
            || string.Equals(extension, @"." + XmlExtension, StringComparison.OrdinalIgnoreCase);
    }

    private static KryptonPaletteBinaryPersistence.DirectoryArchiveFile[] ReadArchiveFiles(string? archivePath, out string displayName)
    {
        if (archivePath != null)
        {
            using var stream = new FileStream(archivePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return KryptonPaletteBinaryPersistence.ReadDirectoryArchive(stream, out displayName);
        }

        displayName = string.Empty;
        return [];
    }

    private static int FindArchiveFile(List<KryptonPaletteBinaryPersistence.DirectoryArchiveFile> files, string relativePath)
    {
        for (var i = 0; i < files.Count; i++)
        {
            if (string.Equals(NormalizeCollectionThemeName(files[i].RelativePath), relativePath, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return -1;
    }

    private static string RewriteDirectoryArchive(string? archivePath,
        string? displayName,
        List<KryptonPaletteBinaryPersistence.DirectoryArchiveFile> files)
    {
        var fullPath = Path.GetFullPath(archivePath!);
        var directory = Path.GetDirectoryName(fullPath) ?? string.Empty;
        var tempPath = Path.Combine(directory, Path.GetFileNameWithoutExtension(fullPath) + @"." + Guid.NewGuid().ToString(@"N") + @"." + BinaryExtension);
        try
        {
            using (var stream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                KryptonPaletteBinaryPersistence.WriteDirectoryArchive(stream, displayName, [.. files]);
            }

            File.Replace(tempPath, fullPath, destinationBackupFileName: null);
        }
        finally
        {
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
        }

        return fullPath;
    }

    internal static string MaterializeDirectoryArchive(string archivePath)
    {
        using var stream = new FileStream(archivePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        var files = KryptonPaletteBinaryPersistence.ReadDirectoryArchive(stream, out _);
        return WriteArchiveFilesToTemp(files);
    }

    internal static void ImportArchivePayload(KryptonCustomPaletteBase palette,
        KryptonPaletteBinaryPersistence.DirectoryArchiveFile[] files,
        string? themeName)
    {
        var temp = WriteArchiveFilesToTemp(files);
        try
        {
            ImportDirectoryPackage(palette, temp, themeName);
        }
        finally
        {
            DeleteMaterializedDirectory(temp);
        }
    }

    internal static string[] ThemeNamesForArchivePayload(KryptonPaletteBinaryPersistence.DirectoryArchiveFile[] files)
    {
        var temp = WriteArchiveFilesToTemp(files);
        try
        {
            return GetThemeNames(temp);
        }
        finally
        {
            DeleteMaterializedDirectory(temp);
        }
    }

    internal static bool ArchiveHasMultipleThemes(KryptonPaletteBinaryPersistence.DirectoryArchiveFile[] files)
    {
        var temp = WriteArchiveFilesToTemp(files);
        try
        {
            return ListDirectoryThemes(temp).Count > 1;
        }
        finally
        {
            DeleteMaterializedDirectory(temp);
        }
    }

    internal static void DeleteMaterializedDirectory(string directory)
    {
        if (!string.IsNullOrEmpty(directory) && Directory.Exists(directory))
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private static string WriteArchiveFilesToTemp(KryptonPaletteBinaryPersistence.DirectoryArchiveFile[] files)
    {
        var temp = Path.Combine(Path.GetTempPath(), @"krypton-palette-" + Guid.NewGuid().ToString(@"N"));
        Directory.CreateDirectory(temp);
        try
        {
            WriteArchiveFiles(temp, files);
            return temp;
        }
        catch
        {
            DeleteMaterializedDirectory(temp);
            throw;
        }
    }

    private static void WriteArchiveFiles(string destinationDirectory, KryptonPaletteBinaryPersistence.DirectoryArchiveFile[] files)
    {
        Directory.CreateDirectory(destinationDirectory);
        for (var i = 0; i < files.Length; i++)
        {
            EnsureLegalArchiveRelativePath(files[i].RelativePath);
            var destinationFile = CombineArchiveRelativePath(destinationDirectory, files[i].RelativePath);
            var folder = Path.GetDirectoryName(destinationFile);
            if (!string.IsNullOrEmpty(folder))
            {
                Directory.CreateDirectory(folder);
            }

            File.WriteAllBytes(destinationFile, files[i].Bytes);
        }
    }

    private static string CombineArchiveRelativePath(string destinationDirectory, string relativePath)
    {
        var segments = SplitCollectionThemePath(relativePath);
        var path = destinationDirectory;
        for (var i = 0; i < segments.Length; i++)
        {
            path = Path.Combine(path, segments[i]);
        }

        return path;
    }

    private static void EnsureLegalArchiveRelativePath(string? relativePath)
    {
        var segments = SplitCollectionThemePath(relativePath);
        if (segments.Length == 0)
        {
            ThrowHelper.ThrowArgumentException(@"Palette path is empty.", nameof(relativePath));
        }

        var invalid = Path.GetInvalidFileNameChars();
        for (var i = 0; i < segments.Length; i++)
        {
            var segment = segments[i];
            if (segment == @"." || segment == @"..")
            {
                ThrowHelper.ThrowArgumentException(
                    $@"Palette path '{relativePath}' contains an illegal path segment.",
                    nameof(relativePath));
            }

            if (segment.IndexOfAny(invalid) >= 0)
            {
                ThrowHelper.ThrowArgumentException(
                    $@"Palette path '{relativePath}' contains characters that cannot be used in a file name.",
                    nameof(relativePath));
            }
        }
    }

    internal static string ImportDirectoryPackage(KryptonCustomPaletteBase palette, string directory, string? themeName)
    {
        ThrowHelper.ThrowIfNull(palette);
        var themes = ListDirectoryThemes(directory, excludeFullPath: null);
        var selected = SelectDirectoryTheme(themes, themeName);
        ImportDirectoryTheme(palette, selected);
        return Path.GetFullPath(selected.FilePath);
    }

    private static List<DirectoryTheme> ListDirectoryThemes(string directory) =>
        ListDirectoryThemes(directory, excludeFullPath: null);

    internal static string DirectoryDisplayName(string directory)
    {
        var full = Path.GetFullPath(directory).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        var name = Path.GetFileName(full);
        return string.IsNullOrEmpty(name) ? full : name;
    }

    private readonly struct DirectoryTheme
    {
        internal string ThemeName { get; }
        internal string FilePath { get; }
        internal string InnerName { get; }
        internal bool ImportWholeFile { get; }
        internal int ThumbnailIndex { get; }

        internal DirectoryTheme(string themeName, string filePath, string innerName, bool importWholeFile, int thumbnailIndex)
        {
            ThemeName = themeName;
            FilePath = filePath;
            InnerName = innerName;
            ImportWholeFile = importWholeFile;
            ThumbnailIndex = thumbnailIndex;
        }
    }

    private static List<DirectoryTheme> ListDirectoryThemes(string directory, string? excludeFullPath)
    {
        var files = GetPaletteFiles(directory, searchSubdirectories: true);
        var themes = new List<DirectoryTheme>();
        var usedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < files.Length; i++)
        {
            var file = files[i];
            if (!string.IsNullOrEmpty(excludeFullPath)
                && string.Equals(Path.GetFullPath(file), excludeFullPath, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            AppendDirectoryThemes(themes, usedNames, file, directory);
        }

        return themes;
    }

    private static void AppendDirectoryThemes(List<DirectoryTheme> themes,
        HashSet<string> usedNames,
        string file,
        string rootDirectory)
    {
        var relativeName = GetRelativeCollectionThemeName(file, rootDirectory);
        var relativeDir = ParentCollectionPath(relativeName);
        var names = Array.Empty<string>();
        var isCollection = false;
        try
        {
            names = GetThemeNames(file);
            isCollection = IsCollection(file);
        }
        catch (Exception ex)
        {
            ThrowHelper.ThrowInvalidOperationException($@"Could not read palette file '{file}'. {ex.Message}");
        }

        if (isCollection || names.Length > 1)
        {
            for (var n = 0; n < names.Length; n++)
            {
                var innerName = names[n];
                var collectionKey = IsCollectionThemePath(innerName)
                    ? CombineCollectionThemePath(relativeDir, innerName)
                    : CombineCollectionThemePath(relativeName,
                        string.IsNullOrWhiteSpace(innerName) ? Path.GetFileNameWithoutExtension(file) : innerName);
                collectionKey = UniqueCollectionName(collectionKey, usedNames);
                themes.Add(new DirectoryTheme(collectionKey, file, innerName, importWholeFile: false, thumbnailIndex: n));
            }

            return;
        }

        var singleKey = UniqueCollectionName(relativeName, usedNames);
        var singleInner = names.Length == 1 ? names[0] : string.Empty;
        themes.Add(new DirectoryTheme(singleKey, file, singleInner, importWholeFile: true, thumbnailIndex: 0));
    }

    private static DirectoryTheme SelectDirectoryTheme(List<DirectoryTheme> themes, string? themeName)
    {
        if (themes.Count == 0)
        {
            ThrowHelper.ThrowArgumentException(@"The folder does not contain any palette files.", nameof(themes));
        }

        if (string.IsNullOrWhiteSpace(themeName))
        {
            if (themes.Count > 1)
            {
                ThrowHelper.ThrowArgumentException(
                    $@"This palette folder contains multiple themes ({FormatDirectoryThemeNames(themes)}). Pass a theme name to Import.",
                    nameof(themeName));
            }

            return themes[0];
        }

        for (var i = 0; i < themes.Count; i++)
        {
            if (string.Equals(themes[i].ThemeName, themeName, StringComparison.OrdinalIgnoreCase))
            {
                return themes[i];
            }
        }

        ThrowHelper.ThrowArgumentException(
            $@"Theme '{themeName}' was not found in this palette folder. Available: {FormatDirectoryThemeNames(themes)}.",
            nameof(themeName));
        return default;
    }

    private static void ImportDirectoryTheme(KryptonCustomPaletteBase palette, DirectoryTheme theme)
    {
        if (theme.ImportWholeFile)
        {
            using var stream = new FileStream(theme.FilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            palette.ImportWithUpgrade(stream);
            return;
        }

        palette.Import(theme.FilePath, theme.InnerName, silent: true);
    }

    private static string FormatDirectoryThemeNames(List<DirectoryTheme> themes)
    {
        var names = new string[themes.Count];
        for (var i = 0; i < themes.Count; i++)
        {
            names[i] = themes[i].ThemeName;
        }

        return string.Join(@", ", names);
    }

    private static string CombineThemeFilePath(string destinationDirectory, string? themeName)
    {
        var segments = SplitCollectionThemePath(themeName);
        if (segments.Length == 0)
        {
            segments = [@"Palette"];
        }

        var invalid = Path.GetInvalidFileNameChars();
        var path = destinationDirectory;
        for (var i = 0; i < segments.Length; i++)
        {
            var segment = segments[i];
            if (segment == @"." || segment == @"..")
            {
                ThrowHelper.ThrowArgumentException(
                    $@"Theme name '{themeName}' contains an illegal path segment.",
                    nameof(themeName));
            }

            if (segment.IndexOfAny(invalid) >= 0)
            {
                ThrowHelper.ThrowArgumentException(
                    $@"Theme name '{themeName}' contains characters that cannot be used in a file name.",
                    nameof(themeName));
            }

            path = Path.Combine(path, segment);
        }

        return path + @"." + Extension;
    }

    internal static Image?[] GetDirectoryThemeThumbnails(string directory)
    {
        var themes = ListDirectoryThemes(directory);
        var images = new Image?[themes.Count];
        var cache = new Dictionary<string, Image?[]>(StringComparer.OrdinalIgnoreCase);
        try
        {
            for (var i = 0; i < themes.Count; i++)
            {
                var theme = themes[i];
                if (!cache.TryGetValue(theme.FilePath, out var fileImages))
                {
                    fileImages = GetThemeThumbnails(theme.FilePath);
                    cache.Add(theme.FilePath, fileImages);
                }

                if (theme.ThumbnailIndex < 0 || theme.ThumbnailIndex >= fileImages.Length)
                {
                    continue;
                }

                var source = fileImages[theme.ThumbnailIndex];
                if (source != null)
                {
                    images[i] = new Bitmap(source);
                }
            }
        }
        finally
        {
            foreach (var pair in cache)
            {
                var fileImages = pair.Value;
                for (var i = 0; i < fileImages.Length; i++)
                {
                    fileImages[i]?.Dispose();
                }
            }
        }

        return images;
    }

    private static string ParentCollectionPath(string collectionThemeName)
    {
        var slash = collectionThemeName.LastIndexOf(CollectionPathSeparator);
        return slash <= 0 ? string.Empty : collectionThemeName.Substring(0, slash);
    }

    private static string UniqueCollectionName(string candidate, HashSet<string> used)
    {
        var name = string.IsNullOrWhiteSpace(candidate) ? @"Palette" : candidate;
        var suffix = 2;
        var unique = name;
        while (!used.Add(unique))
        {
            unique = name + @" (" + suffix + @")";
            suffix++;
        }

        return unique;
    }

    private static string StripPaletteExtension(string relativePath)
    {
        var extension = Path.GetExtension(relativePath);
        if (string.IsNullOrEmpty(extension))
        {
            return relativePath;
        }

        if (string.Equals(extension, @"." + Extension, StringComparison.OrdinalIgnoreCase)
            || string.Equals(extension, @"." + BinaryExtension, StringComparison.OrdinalIgnoreCase)
            // ToDo V120 LTS: Stop stripping .xml from collection theme names.
            || string.Equals(extension, @"." + XmlExtension, StringComparison.OrdinalIgnoreCase))
        {
            return relativePath.Substring(0, relativePath.Length - extension.Length);
        }

        return relativePath;
    }

    private static string GetRelativePath(string rootDirectory, string filePath)
    {
        if (string.IsNullOrWhiteSpace(rootDirectory))
        {
            return Path.GetFileName(filePath);
        }

        var rootFull = Path.GetFullPath(rootDirectory)
            .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            + Path.DirectorySeparatorChar;
        var fileFull = Path.GetFullPath(filePath);
        if (fileFull.StartsWith(rootFull, StringComparison.OrdinalIgnoreCase))
        {
            return fileFull.Substring(rootFull.Length);
        }

        return Path.GetFileName(filePath);
    }

    private static void AddPaletteFiles(List<string> files, string directory, string pattern, bool include, SearchOption option)
    {
        if (!include)
        {
            return;
        }

        var found = Directory.GetFiles(directory, pattern, option);
        for (var i = 0; i < found.Length; i++)
        {
            var path = found[i];
            if (files.Find(existing => string.Equals(existing, path, StringComparison.OrdinalIgnoreCase)) == null)
            {
                files.Add(path);
            }
        }
    }
}
