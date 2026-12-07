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
/// Reads and rewrites the KPLT container version on <c>.ktheme</c> files.
/// Single-theme and kind-2 writers emit <see cref="ContainerVersion"/>.
/// A directory archive is <see cref="DirectoryArchiveVersion"/> and is left unchanged.
/// </content>
public static partial class KryptonPaletteFile
{
    /// <summary>
    /// Reads the KPLT container version from <paramref name="path"/>.
    /// </summary>
    /// <param name="path">Existing palette file.</param>
    /// <param name="containerVersion">
    /// The <see langword="ushort"/> stored after <see cref="ContainerMagic"/>, or 0 when the file is not a KPLT container.
    /// </param>
    /// <returns>
    /// <see langword="true"/> for a KPLT <c>.ktheme</c> file, including a version this toolkit cannot import.
    /// <see langword="false"/> for <c>.kthemex</c>, legacy <c>.xml</c>, and any other non-container.
    /// </returns>
    /// <exception cref="FileNotFoundException">The file does not exist.</exception>
    /// <exception cref="ArgumentException">The path is JSON, which is not a palette format.</exception>
    public static bool TryGetContainerVersion(string? path, out int containerVersion)
    {
        containerVersion = 0;
        ThrowHelper.ThrowIfNullOrWhiteSpace(path);
        RejectJsonPalettePath(path, nameof(path));

        if (!File.Exists(path))
        {
            throw new FileNotFoundException(@"Palette file was not found.", path);
        }

        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        return KryptonPaletteBinaryPersistence.TryGetContainerVersion(stream, out containerVersion);
    }

    /// <summary>
    /// Re-saves a KPLT <c>.ktheme</c> whose container version is older than <see cref="ContainerVersion"/>.
    /// </summary>
    /// <param name="path">Existing <c>.ktheme</c> file.</param>
    /// <returns>The full path. A version 1 file and a directory archive are not written.</returns>
    /// <remarks>
    /// Single-theme files keep their payload kind (compressed XML or native). Kind-2 collections keep the
    /// collection name, theme names, and thumbnail catalog. A <see cref="DirectoryArchiveVersion"/> archive is
    /// left unchanged. This does not raise the palette schema version inside a native payload; compressed XML
    /// still follows <see cref="KryptonCustomPaletteBase.ImportWithUpgrade(Stream)"/>.
    /// </remarks>
    /// <exception cref="FileNotFoundException">The file does not exist.</exception>
    /// <exception cref="ArgumentException">
    /// The path is not a <c>.ktheme</c> container, the container version is below 1, or it is newer than this toolkit.
    /// </exception>
    public static string UpgradeContainer(string path)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(path);
        RejectJsonPalettePath(path, nameof(path));

        if (!File.Exists(path))
        {
            throw new FileNotFoundException(@"Palette file was not found.", path);
        }

        if (!string.Equals(Path.GetExtension(path), @"." + BinaryExtension, StringComparison.OrdinalIgnoreCase))
        {
            ThrowHelper.ThrowArgumentException(@"UpgradeContainer requires a KPLT .ktheme file.", nameof(path));
        }

        int version;
        using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            if (!KryptonPaletteBinaryPersistence.TryGetContainerVersion(stream, out version))
            {
                ThrowHelper.ThrowArgumentException(@"File is not a KPLT .ktheme container.", nameof(path));
            }
        }

        if (version < 1)
        {
            ThrowHelper.ThrowArgumentException(
                $@"Palette container version '{version}' is not supported.",
                nameof(path));
        }

        if (version > DirectoryArchiveVersion)
        {
            ThrowHelper.ThrowArgumentException(
                $@"Palette container version '{version}' is newer than this toolkit ({DirectoryArchiveVersion}).",
                nameof(path));
        }

        var fullPath = Path.GetFullPath(path);
        if (version == ContainerVersion || version == DirectoryArchiveVersion)
        {
            return fullPath;
        }

        // Older supported layout: load with that version's reader and write the current container.
        RewriteOlderContainer(fullPath);
        return fullPath;
    }

    private static void RewriteOlderContainer(string path)
    {
        ushort kind;
        using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            kind = KryptonPaletteBinaryPersistence.ReadContainerKind(stream);
        }

        var directory = Path.GetDirectoryName(path) ?? string.Empty;
        var tempPath = Path.Combine(
            directory,
            Path.GetFileNameWithoutExtension(path) + @"." + Guid.NewGuid().ToString(@"N") + @"." + BinaryExtension);

        try
        {
            if (kind == KryptonPaletteBinaryPersistence.KindCollection)
            {
                RewriteCollection(path, tempPath);
            }
            else if (kind == KryptonPaletteBinaryPersistence.KindCompressedXml
                     || kind == KryptonPaletteBinaryPersistence.KindNative)
            {
                RewriteSingle(path, tempPath, kind);
            }
            else
            {
                ThrowHelper.ThrowArgumentException($@"Unknown palette payload kind '{kind}'.", nameof(path));
            }

            File.Replace(tempPath, path, destinationBackupFileName: null);
        }
        finally
        {
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
        }
    }

    private static void RewriteSingle(string sourcePath, string tempPath, ushort kind)
    {
        var format = kind == KryptonPaletteBinaryPersistence.KindCompressedXml
            ? KryptonPaletteFileFormat.PaletteCompressedXml
            : KryptonPaletteFileFormat.PaletteBinary;

        using var palette = new KryptonCustomPaletteBase();
        using (var stream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            palette.ImportWithUpgrade(stream);
        }

        palette.Export(tempPath, ignoreDefaults: false, silent: true, format);
    }

    private static void RewriteCollection(string sourcePath, string tempPath)
    {
        var palettes = new List<KryptonCustomPaletteBase>();
        Image?[]? thumbs = null;
        try
        {
            var collectionName = LoadDestinationPalettes(sourcePath, palettes);
            thumbs = GetThemeThumbnails(sourcePath);
            var count = palettes.Count < thumbs.Length ? palettes.Count : thumbs.Length;
            for (var i = 0; i < count; i++)
            {
                palettes[i].Thumbnail = thumbs[i];
            }

            ExportCollection(tempPath, palettes, ignoreDefaults: false, collectionName);
        }
        finally
        {
            if (thumbs != null)
            {
                for (var i = 0; i < thumbs.Length; i++)
                {
                    thumbs[i]?.Dispose();
                }
            }

            for (var i = 0; i < palettes.Count; i++)
            {
                palettes[i].Thumbnail = null;
            }

            DisposePalettes(palettes);
        }
    }
}
