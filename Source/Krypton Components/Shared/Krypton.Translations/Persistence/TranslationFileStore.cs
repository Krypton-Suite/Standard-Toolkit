#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Translations;

/// <summary>Resolves translation files under a configurable root without allowing path traversal.</summary>
public sealed class TranslationFileStore
{
    /// <summary>Initializes a store rooted at <paramref name="rootDirectory"/>.</summary>
    public TranslationFileStore(string rootDirectory)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(rootDirectory);
        RootDirectory = Path.GetFullPath(rootDirectory);
    }

    /// <summary>Gets the rooted store directory.</summary>
    public string RootDirectory { get; }

    /// <summary>Creates a store using <paramref name="directory"/> or the application base directory.</summary>
    public static TranslationFileStore CreateDefault(string? directory)
    {
        string root = string.IsNullOrWhiteSpace(directory)
            ? AppDomain.CurrentDomain.BaseDirectory
            : directory!;
        return new TranslationFileStore(root);
    }

    /// <summary>Returns candidate paths for a catalog culture, hierarchical first, then flat, then optional legacy basename.</summary>
    public IReadOnlyList<string> GetCandidatePaths(string catalogId, CultureInfo culture, string? legacyBaseName)
    {
        TranslationIdentifier.ValidateCatalogId(catalogId);
        ThrowHelper.ThrowIfNull(culture);

        var paths = new List<string>();
        AddCultureCandidates(paths, catalogId, culture, legacyBaseName);

        CultureInfo? parent = culture.Parent;
        while (parent != null && !string.IsNullOrEmpty(parent.Name))
        {
            AddCultureCandidates(paths, catalogId, parent, legacyBaseName);
            parent = parent.Parent;
        }

        AddDefaultCandidates(paths, catalogId, legacyBaseName);
        return paths;
    }

    /// <summary>Combines a relative file name under the root after validating the result stays inside the root.</summary>
    public string ResolveSafePath(string relativePath)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(relativePath);
        if (relativePath.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
        {
            ThrowHelper.ThrowArgumentException(@"Path contains invalid characters.", nameof(relativePath));
        }

        string combined = Path.GetFullPath(Path.Combine(RootDirectory, relativePath));
        string root = RootDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
        if (!combined.StartsWith(root, StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(combined, RootDirectory, StringComparison.OrdinalIgnoreCase))
        {
            ThrowHelper.ThrowArgumentException(@"Path resolves outside the translation root.", nameof(relativePath));
        }

        return combined;
    }

    /// <summary>Writes <paramref name="contents"/> atomically using a temporary file.</summary>
    public void WriteAtomic(string path, string contents)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(path);
        ThrowHelper.ThrowIfNull(contents);

        string fullPath = Path.GetFullPath(path);
        string? directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string tempPath = fullPath + @".tmp";
        File.WriteAllText(tempPath, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        if (File.Exists(fullPath))
        {
            File.Replace(tempPath, fullPath, destinationBackupFileName: null);
        }
        else
        {
            File.Move(tempPath, fullPath);
        }
    }

    private void AddCultureCandidates(List<string> paths, string catalogId, CultureInfo culture, string? legacyBaseName)
    {
        string cultureName = culture.Name;
        AddUnique(paths, ResolveSafePath(Path.Combine(@"Translations", catalogId, cultureName + @".xml")));
        AddUnique(paths, ResolveSafePath(Path.Combine(@"Translations", catalogId, cultureName + @".json")));
        AddUnique(paths, ResolveSafePath(catalogId + @"." + cultureName + @".xml"));
        AddUnique(paths, ResolveSafePath(catalogId + @"." + cultureName + @".json"));
        if (!string.IsNullOrWhiteSpace(legacyBaseName))
        {
            AddUnique(paths, ResolveSafePath(legacyBaseName + @"." + cultureName + @".xml"));
            AddUnique(paths, ResolveSafePath(legacyBaseName + @"." + cultureName + @".json"));
        }
    }

    private void AddDefaultCandidates(List<string> paths, string catalogId, string? legacyBaseName)
    {
        AddUnique(paths, ResolveSafePath(Path.Combine(@"Translations", catalogId, @"default.xml")));
        AddUnique(paths, ResolveSafePath(Path.Combine(@"Translations", catalogId, @"default.json")));
        AddUnique(paths, ResolveSafePath(catalogId + @".xml"));
        AddUnique(paths, ResolveSafePath(catalogId + @".json"));
        if (!string.IsNullOrWhiteSpace(legacyBaseName))
        {
            AddUnique(paths, ResolveSafePath(legacyBaseName + @".xml"));
            AddUnique(paths, ResolveSafePath(legacyBaseName + @".json"));
        }
    }

    private static void AddUnique(List<string> paths, string path)
    {
        for (int i = 0; i < paths.Count; i++)
        {
            if (string.Equals(paths[i], path, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }
        }

        paths.Add(path);
    }
}
