#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

using System.IO;

using Krypton.Toolkit.Utilities;

namespace TestForm;

/// <summary>
/// Opens <see cref="KryptonThemeCollectionEditor"/> against a small version 2 archive.
/// </summary>
public partial class ThemeCollectionEditorDemo : KryptonForm
{
    private string? _archivePath;
    private KryptonThemeCollectionEditor? _editor;

    public ThemeCollectionEditorDemo()
    {
        InitializeComponent();
        kbtnOpen.Click += (_, _) => OpenSampleEditor();
    }

    /// <summary>
    /// Creates the sample archive if needed and shows the collection editor.
    /// </summary>
    public void OpenSampleEditor()
    {
        if (string.IsNullOrWhiteSpace(_archivePath) || !File.Exists(_archivePath))
        {
            _archivePath = CreateArchive();
        }

        if (_editor == null || _editor.IsDisposed)
        {
            _editor = new KryptonThemeCollectionEditor();
            _editor.ThemeEditRequested += (_, args) =>
            {
                kwlblStatus.Text = $@"Edit requested for '{args.ThemeName}'. This demo leaves the theme in the collection.";
            };
            _editor.ThemeRemoved += (_, args) =>
            {
                kwlblStatus.Text = $@"Removed '{args.ThemeName}' from '{args.CollectionPath}'.";
            };
            _editor.Closed += (_, _) => _editor = null;
        }

        _editor.ShowCollection(_archivePath);
        _editor.Show(this);
        kwlblStatus.Text = $@"Archive: {_archivePath}. Drag a row onto the desktop to copy it. Hold Shift to also remove it. Drop a row back on the list to reorder.";
    }

    private static string CreateArchive()
    {
        var folder = Path.Combine(Path.GetTempPath(), @"KryptonThemeCollectionEditorDemo");
        var source = Path.Combine(folder, @"source");
        Directory.CreateDirectory(Path.Combine(source, @"Office"));
        var limePath = Path.Combine(source, @"Office", @"Lime.xml");
        var orangePath = Path.Combine(source, @"Orange.xml");
        using (var lime = CreateNamed(@"Lime", Color.Lime))
        {
            lime.Export(limePath, ignoreDefaults: true, silent: true);
        }

        using (var orange = CreateNamed(@"Orange", Color.Orange))
        {
            orange.Export(orangePath, ignoreDefaults: true, silent: true);
        }

        var archive = Path.Combine(folder, @"sample-archive.ktheme");
        if (File.Exists(archive))
        {
            File.Delete(archive);
        }

        KryptonPaletteFile.ExportCollectionFromDirectory(archive, source, searchSubdirectories: true, ignoreDefaults: false, collectionName: @"Sample archive");
        return archive;
    }

    private static KryptonCustomPaletteBase CreateNamed(string name, Color marker)
    {
        var palette = new KryptonCustomPaletteBase();
        palette.SetPaletteName(name);
        palette.ToolMenuStatus.StatusStrip.StatusStripGradientBegin = marker;
        return palette;
    }
}
