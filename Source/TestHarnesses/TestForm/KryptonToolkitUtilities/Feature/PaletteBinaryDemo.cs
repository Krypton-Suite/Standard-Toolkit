#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

using System.IO;

using Krypton.Themes;
using Krypton.Toolkit.Utilities;

namespace TestForm;

/// <summary>
/// Demo for issue #2117: save and load custom palettes as <c>.kthemex</c> XML
/// (same document as legacy <c>.xml</c>), plus an optional native <c>.ktheme</c> persist stream.
/// Use <see cref="KryptonCustomPaletteBase.UpgradeXmlToKthemex(string, bool)"/> (or
/// <see cref="KryptonPaletteFile.UpgradeXmlToKthemex(string)"/>) to rewrite <c>.xml</c> as <c>.kthemex</c>.
/// Use <see cref="KryptonPaletteFile.UpgradeXmlToKthemexFromDirectory(string, bool)"/> to convert a folder.
/// <see cref="KryptonPaletteFile.ContainerVersion"/> is the KPLT version written into <c>.ktheme</c> files.
/// <see cref="KryptonPaletteFile.UpgradeContainer(string)"/> re-saves an older container and leaves a current file unchanged.
/// </summary>
public sealed class PaletteBinaryDemo : KryptonForm
{
    private readonly KryptonManager _manager = new();
    private KryptonCustomPaletteBase _palette = new();
    private readonly KryptonWrapLabel _lblStatus;
    private readonly KryptonListBox _lstLog;
    private readonly PaletteMode _savedPaletteMode;
    private readonly KryptonCustomPaletteBase? _savedCustomPalette;
    private readonly KryptonComboBox _cboExtraTheme;
    private readonly KryptonComboBox _cboPackTheme;
    private readonly KryptonPaletteFileComboBox _fileCombo;
    private readonly KryptonPaletteFileTreeView _fileTree;
    private readonly KryptonPaletteFileListBox _fileList;
    private readonly PaletteMode[] _extraModes;
    private string? _lastDirectory;
    private string? _collectionPath;

    public PaletteBinaryDemo()
    {
        Text = @"Feature #2117 - Palette binary save/load";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(960, 620);
        MinimumSize = new Size(840, 520);

        _savedPaletteMode = KryptonManager.CurrentGlobalPaletteMode;
        _savedCustomPalette = _manager.GlobalCustomPalette;
        KryptonPaletteFile.EnsureShellAssociations();

        var instructions = new KryptonWrapLabel
        {
            Dock = DockStyle.Top,
            AutoSize = false,
            Height = 200,
            Text =
                @"How to test issue #2117:" + Environment.NewLine +
                @"1) Pick an extra Krypton.Themes palette, populate from it, then Export .kthemex (XML). Optionally export native .ktheme or compressed-XML .ktheme. Prefer .kthemex over legacy .xml." + Environment.NewLine +
                @"2) Open the .kthemex file in a text editor — it is the KryptonPalette XML document. Import each file and confirm the sample header follows the theme." + Environment.NewLine +
                @"3) Import file… warns on legacy .xml and offers to upgrade to .kthemex before applying. Upgrade .xml to .kthemex… uses KryptonCustomPaletteBase.UpgradeXmlToKthemex. Upgrade folder .xml to .kthemex… uses UpgradeXmlToKthemexFromDirectory. Convert XML to .kthemex… uses ConvertFile. Export .ktheme collection stores several named themes. Collection folder to .ktheme stores the original files in a version 2 archive (relative / paths). Edit .ktheme collection… opens KryptonPaletteCollectionEditor to add .kthemex files and remove named themes. Selecting an .xml theme in the combo/tree/list also shows the upgrade warning. This demo registers per-user Explorer icons only; run Palette Designer once to add the Open verb (double-click) for the current Windows user." + Environment.NewLine +
                @"4) Issue #4719: KPLT container version is " + KryptonPaletteFile.ContainerVersion + @". Export a .ktheme, then Upgrade .ktheme container…. A file already at that version is left unchanged. Collection folder to .ktheme… writes a version " + KryptonPaletteFile.DirectoryArchiveVersion + @" archive of the original files. Extract .ktheme to folder… copies those files back."
        };

        _lblStatus = new KryptonWrapLabel
        {
            Dock = DockStyle.Top,
            AutoSize = false,
            Height = 36,
            Text = @"Status: KPLT container version is " + KryptonPaletteFile.ContainerVersion + @". Export a .ktheme, then upgrade the container."
        };

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(8),
            WrapContents = true
        };

        _extraModes = LoadExtraModes();
        _cboExtraTheme = new KryptonComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 280
        };
        foreach (var mode in _extraModes)
        {
            _cboExtraTheme.Items.Add(KryptonThemeCatalog.GetDisplayName(mode));
        }

        if (_cboExtraTheme.Items.Count > 0)
        {
            var macOs = Array.IndexOf(_extraModes, PaletteMode.MacOSLight);
            _cboExtraTheme.SelectedIndex = macOs >= 0 ? macOs : 0;
        }

        _cboPackTheme = new KryptonComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 220
        };

        var btnPopulate = new KryptonButton { Text = @"Populate from extra theme", AutoSize = true };
        btnPopulate.Click += (_, _) => PopulateFromBase();

        var btnExportKthemex = new KryptonButton { Text = @"Export .kthemex (XML)", AutoSize = true };
        btnExportKthemex.Click += (_, _) => Export(KryptonPaletteFileFormat.Xml, @"sample.kthemex");

        var btnExportBinary = new KryptonButton { Text = @"Export native .ktheme", AutoSize = true };
        btnExportBinary.Click += (_, _) => Export(KryptonPaletteFileFormat.PaletteBinary, @"sample.ktheme");

        var btnExportCompressed = new KryptonButton { Text = @"Export compressed-XML .ktheme", AutoSize = true };
        btnExportCompressed.Click += (_, _) => Export(KryptonPaletteFileFormat.PaletteCompressedXml, @"sample-xml.ktheme");

        var btnUpgradeContainer = new KryptonButton { Text = @"Upgrade .ktheme container...", AutoSize = true };
        btnUpgradeContainer.Click += (_, _) => UpgradeContainerFile();

        var btnExportXml = new KryptonButton { Text = @"Export XML", AutoSize = true };
        // ToDo V120 LTS: Remove the Export XML (.xml) button; keep Export .kthemex.
        btnExportXml.Click += (_, _) => Export(KryptonPaletteFileFormat.Xml, @"sample.xml");

        var btnImport = new KryptonButton { Text = @"Import file...", AutoSize = true };
        btnImport.Click += (_, _) => ImportFile();

        var btnConvert = new KryptonButton { Text = @"Convert XML to .kthemex...", AutoSize = true };
        btnConvert.Click += (_, _) => ConvertFile();

        var btnUpgradeXml = new KryptonButton { Text = @"Upgrade .xml to .kthemex...", AutoSize = true };
        btnUpgradeXml.Click += (_, _) => UpgradeXmlFile();

        var btnUpgradeXmlFolder = new KryptonButton { Text = @"Upgrade folder .xml to .kthemex...", AutoSize = true };
        btnUpgradeXmlFolder.Click += (_, _) => UpgradeXmlFolder();

        var btnExportCollection = new KryptonButton { Text = @"Export .ktheme collection", AutoSize = true };
        btnExportCollection.Click += (_, _) => ExportCollectionFile();

        var btnCollectionFolder = new KryptonButton { Text = @"Collection folder to .ktheme...", AutoSize = true };
        btnCollectionFolder.Click += (_, _) => ExportCollectionFromFolder();

        var btnExtractFolder = new KryptonButton { Text = @"Extract .ktheme to folder...", AutoSize = true };
        btnExtractFolder.Click += (_, _) => ExtractCollectionToFolder();

        var btnLoadPackTheme = new KryptonButton { Text = @"Load collection theme", AutoSize = true };
        btnLoadPackTheme.Click += (_, _) => LoadPackTheme();

        var btnEditCollection = new KryptonButton { Text = @"Edit .ktheme collection...", AutoSize = true };
        btnEditCollection.Click += (_, _) => EditPackFile();

        var btnApply = new KryptonButton { Text = @"Apply as global custom", AutoSize = true };
        btnApply.Click += (_, _) => ApplyCustom();

        var btnReset = new KryptonButton { Text = @"Reset global theme", AutoSize = true };
        btnReset.Click += (_, _) => ResetGlobal();

        buttonPanel.Controls.Add(_cboExtraTheme);
        buttonPanel.Controls.Add(btnPopulate);
        buttonPanel.Controls.Add(btnExportKthemex);
        buttonPanel.Controls.Add(btnExportBinary);
        buttonPanel.Controls.Add(btnExportCompressed);
        buttonPanel.Controls.Add(btnUpgradeContainer);
        buttonPanel.Controls.Add(btnExportXml);
        buttonPanel.Controls.Add(btnImport);
        buttonPanel.Controls.Add(btnConvert);
        buttonPanel.Controls.Add(btnUpgradeXml);
        buttonPanel.Controls.Add(btnUpgradeXmlFolder);
        buttonPanel.Controls.Add(btnExportCollection);
        buttonPanel.Controls.Add(btnCollectionFolder);
        buttonPanel.Controls.Add(btnExtractFolder);
        buttonPanel.Controls.Add(_cboPackTheme);
        buttonPanel.Controls.Add(btnLoadPackTheme);
        buttonPanel.Controls.Add(btnEditCollection);
        buttonPanel.Controls.Add(btnApply);
        buttonPanel.Controls.Add(btnReset);

        var sample = new KryptonHeaderGroup
        {
            Dock = DockStyle.Top,
            Height = 120
        };
        sample.ValuesPrimary.Heading = @"Sample header (follows the imported palette)";
        sample.ValuesPrimary.Description = @"Button, header, and panel chrome should match the loaded theme.";
        var sampleButton = new KryptonButton
        {
            Text = @"Sample button",
            Location = new Point(16, 16),
            AutoSize = true
        };
        sample.Panel.Controls.Add(sampleButton);

        _lstLog = new KryptonListBox
        {
            Dock = DockStyle.Fill
        };

        _fileCombo = new KryptonPaletteFileComboBox
        {
            Dock = DockStyle.Top,
            AutoApply = true,
            SearchSubdirectories = true
        };
        _fileCombo.KryptonManager = _manager;

        _fileTree = new KryptonPaletteFileTreeView
        {
            Dock = DockStyle.Fill,
            AutoApply = true,
            SearchSubdirectories = true
        };
        _fileTree.KryptonManager = _manager;

        _fileList = new KryptonPaletteFileListBox
        {
            Dock = DockStyle.Bottom,
            Height = 120,
            AutoApply = true,
            SearchSubdirectories = true
        };
        _fileList.KryptonManager = _manager;

        var fileLabel = new KryptonWrapLabel
        {
            Dock = DockStyle.Top,
            AutoSize = false,
            Height = 40,
            Text = @"Palette files (last export folder, including subfolders):"
        };

        var filePanel = new Panel
        {
            Dock = DockStyle.Left,
            Width = 300,
            Padding = new Padding(8, 0, 8, 8)
        };
        filePanel.Controls.Add(_fileTree);
        filePanel.Controls.Add(_fileList);
        filePanel.Controls.Add(_fileCombo);
        filePanel.Controls.Add(fileLabel);

        Controls.Add(_lstLog);
        Controls.Add(filePanel);
        Controls.Add(sample);
        Controls.Add(buttonPanel);
        Controls.Add(_lblStatus);
        Controls.Add(instructions);

        FormClosed += (_, _) => ResetGlobal();
    }

    private void PopulateFromBase()
    {
        if (_extraModes.Length == 0)
        {
            _palette.BasePaletteMode = PaletteMode.Office2010Silver;
            _palette.PopulateFromBase(silent: true);
            _palette.SetPaletteName(@"Office 2010 Silver (demo)");
            Log(@"Krypton.Themes extras were not catalogued; populated from core Office 2010 Silver.");
            _lblStatus.Text = @"Status: populated from core fallback. Export the three formats, then import each back.";
            return;
        }

        var mode = _extraModes[Math.Max(0, _cboExtraTheme.SelectedIndex)];
        var created = KryptonThemeCustomPaletteHelper.CreateCustomPalette(mode);
        var previous = _palette;
        _palette = created;
        previous.Dispose();
        Log($@"Populated from extra theme '{_palette.GetPaletteName()}' ({mode}) via Krypton.Themes.");
        _lblStatus.Text = @"Status: populated from Krypton.Themes. Export the three formats, then import each back.";
    }

    private static PaletteMode[] LoadExtraModes()
    {
        // Touch the Themes helper type so Krypton.Themes.dll is loaded before catalog discovery.
        _ = typeof(KryptonThemeCustomPaletteHelper);

        return KryptonThemeCatalog.GetDescriptors()
            .Where(descriptor => !descriptor.IsCore)
            .Select(descriptor => descriptor.Mode)
            .OrderBy(mode => KryptonThemeCatalog.GetDisplayName(mode), StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private void Export(KryptonPaletteFileFormat format, string suggestedName)
    {
        using var dialog = new SaveFileDialog
        {
            Title = @"Save palette",
            Filter = KryptonPaletteFile.DialogFilter,
            DefaultExt = format == KryptonPaletteFileFormat.Xml
                ? (string.Equals(Path.GetExtension(suggestedName), @"." + KryptonPaletteFile.XmlExtension, StringComparison.OrdinalIgnoreCase)
                    ? KryptonPaletteFile.XmlExtension
                    : KryptonPaletteFile.Extension)
                : KryptonPaletteFile.BinaryExtension,
            FileName = suggestedName,
            InitialDirectory = _lastDirectory ?? string.Empty,
            OverwritePrompt = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _lastDirectory = Path.GetDirectoryName(dialog.FileName) ?? _lastDirectory;
        _palette.Export(dialog.FileName, ignoreDefaults: true, silent: true, format);
        var info = new FileInfo(dialog.FileName);
        var containerNote = string.Empty;
        if (KryptonPaletteFile.TryGetContainerVersion(dialog.FileName, out var containerVersion))
        {
            containerNote = $@" KPLT container version {containerVersion}.";
        }

        Log($@"Exported {format} → {dialog.FileName} ({info.Length:N0} bytes).{containerNote}");
        _lblStatus.Text = $@"Status: exported {format} ({info.Length:N0} bytes).{containerNote}";
        RefreshFileSelectors();
    }

    private void ImportFile()
    {
        using var dialog = new OpenFileDialog
        {
            Title = @"Load palette",
            Filter = KryptonPaletteFile.DialogFilter,
            DefaultExt = KryptonPaletteFile.Extension,
            InitialDirectory = _lastDirectory ?? string.Empty,
            CheckFileExists = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _lastDirectory = Path.GetDirectoryName(dialog.FileName) ?? _lastDirectory;
        if (KryptonPaletteFile.IsCollection(dialog.FileName))
        {
            BindPackFile(dialog.FileName);
            LoadPackTheme();
            RefreshFileSelectors();
            return;
        }

        var path = KryptonPaletteFile.PromptLegacyXmlUpgrade(dialog.FileName, silent: false);
        if (path == null)
        {
            Log(@"Import cancelled.");
            _lblStatus.Text = @"Status: import cancelled.";
            return;
        }

        _palette.Import(path, silent: true);
        ApplyCustom();
        var info = new FileInfo(path);
        Log($@"Imported {path} ({info.Length:N0} bytes). Name='{_palette.GetPaletteName()}'.");
        _lblStatus.Text = $@"Status: imported '{_palette.GetPaletteName()}'.";
        RefreshFileSelectors();
    }

    private void ConvertFile()
    {
        using var open = new OpenFileDialog
        {
            Title = @"Convert palette from",
            Filter = KryptonPaletteFile.DialogFilter,
            // ToDo V120 LTS: Default this open dialog to Extension (.kthemex) once .xml is retired.
            DefaultExt = KryptonPaletteFile.XmlExtension,
            InitialDirectory = _lastDirectory ?? string.Empty,
            CheckFileExists = true
        };

        if (open.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _lastDirectory = Path.GetDirectoryName(open.FileName) ?? _lastDirectory;

        using var save = new SaveFileDialog
        {
            Title = @"Convert palette to",
            Filter = KryptonPaletteFile.DialogFilter,
            DefaultExt = KryptonPaletteFile.Extension,
            FileName = Path.GetFileNameWithoutExtension(open.FileName) + @"." + KryptonPaletteFile.Extension,
            InitialDirectory = _lastDirectory ?? string.Empty,
            OverwritePrompt = true
        };

        if (save.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _lastDirectory = Path.GetDirectoryName(save.FileName) ?? _lastDirectory;

        try
        {
            var destination = _palette.ConvertFile(open.FileName, save.FileName);
            var info = new FileInfo(destination);
            ApplyCustom();
            Log($@"Converted {open.FileName} → {destination} ({info.Length:N0} bytes). Name='{_palette.GetPaletteName()}'.");
            _lblStatus.Text = $@"Status: converted to '{_palette.GetPaletteName()}' ({info.Length:N0} bytes).";
            RefreshFileSelectors();
        }
        catch (Exception ex)
        {
            Log($@"Convert failed: {ex.Message}");
            _lblStatus.Text = @"Status: convert failed.";
            KryptonMessageBox.Show(this, ex.Message, @"Palette Convert", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error);
        }
    }

    private void UpgradeXmlFile()
    {
        using var open = new OpenFileDialog
        {
            Title = @"Upgrade legacy .xml palette",
            Filter = @"XML palette files (*.xml)|*.xml|All files (*.*)|*.*",
            DefaultExt = KryptonPaletteFile.XmlExtension,
            InitialDirectory = _lastDirectory ?? string.Empty,
            CheckFileExists = true
        };

        if (open.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _lastDirectory = Path.GetDirectoryName(open.FileName) ?? _lastDirectory;

        try
        {
            var destination = _palette.UpgradeXmlToKthemex(open.FileName);
            var info = new FileInfo(destination);
            ApplyCustom();
            Log($@"Upgraded {open.FileName} → {destination} ({info.Length:N0} bytes). Source .xml left in place. Name='{_palette.GetPaletteName()}'.");
            _lblStatus.Text = $@"Status: upgraded to '{_palette.GetPaletteName()}' ({info.Length:N0} bytes).";
            RefreshFileSelectors();
        }
        catch (Exception ex)
        {
            Log($@"Upgrade .xml failed: {ex.Message}");
            _lblStatus.Text = @"Status: upgrade failed.";
            KryptonMessageBox.Show(this, ex.Message, @"Palette Upgrade", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error);
        }
    }

    private void UpgradeContainerFile()
    {
        using var open = new OpenFileDialog
        {
            Title = @"Upgrade KPLT .ktheme container",
            Filter = @"Krypton theme containers (*.ktheme)|*.ktheme|All files (*.*)|*.*",
            DefaultExt = KryptonPaletteFile.BinaryExtension,
            InitialDirectory = _lastDirectory ?? string.Empty,
            CheckFileExists = true
        };

        if (open.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _lastDirectory = Path.GetDirectoryName(open.FileName) ?? _lastDirectory;

        try
        {
            var before = File.ReadAllBytes(open.FileName);
            var hadVersion = KryptonPaletteFile.TryGetContainerVersion(open.FileName, out var versionBefore);
            var destination = KryptonPaletteFile.UpgradeContainer(open.FileName);
            var after = File.ReadAllBytes(destination);
            var unchanged = before.SequenceEqual(after);
            KryptonPaletteFile.TryGetContainerVersion(destination, out var versionAfter);
            var versionText = hadVersion
                ? $@"version {versionBefore} → {versionAfter}"
                : $@"version {versionAfter}";
            var outcome = unchanged
                ? @"left unchanged (already the current container version)"
                : @"rewritten to the current container version";
            Log($@"Upgrade container {open.FileName}: {versionText}, {outcome}.");
            _lblStatus.Text = $@"Status: KPLT {versionText}, {outcome}.";
            RefreshFileSelectors();
        }
        catch (Exception ex)
        {
            Log($@"Upgrade container failed: {ex.Message}");
            _lblStatus.Text = @"Status: container upgrade failed.";
            KryptonMessageBox.Show(this, ex.Message, @"Palette Container", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error);
        }
    }

    private void UpgradeXmlFolder()
    {
        using var folder = new KryptonFolderBrowserDialog();
        folder.Title = @"Upgrade folder .xml to .kthemex";
        if (!string.IsNullOrWhiteSpace(_lastDirectory))
        {
            folder.SelectedPath = _lastDirectory;
        }

        if (folder.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(folder.SelectedPath))
        {
            return;
        }

        _lastDirectory = folder.SelectedPath;

        try
        {
            var result = KryptonPaletteFile.UpgradeXmlToKthemexFromDirectory(folder.SelectedPath, searchSubdirectories: true);
            Log(result.ToSummaryString().Replace(Environment.NewLine, @" "));
            _lblStatus.Text = $@"Status: converted {result.ConvertedCount} palette(s) to .kthemex ({result.SkippedCount} skipped, {result.ErrorCount} failed).";
            RefreshFileSelectors();
            var icon = result.ErrorCount > 0 ? KryptonMessageBoxIcon.Warning : KryptonMessageBoxIcon.Information;
            KryptonMessageBox.Show(this, result.ToSummaryString(), @"Upgrade folder .xml to .kthemex",
                KryptonMessageBoxButtons.OK, icon);
        }
        catch (Exception ex)
        {
            Log($@"Upgrade folder .xml failed: {ex.Message}");
            _lblStatus.Text = @"Status: folder upgrade failed.";
            KryptonMessageBox.Show(this, ex.Message, @"Palette Upgrade", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error);
        }
    }

    private void ExportCollectionFile()
    {
        using var dialog = new SaveFileDialog
        {
            Title = @"Save palette collection",
            Filter = KryptonPaletteFile.DialogFilter,
            DefaultExt = KryptonPaletteFile.BinaryExtension,
            FileName = @"themes.ktheme",
            InitialDirectory = _lastDirectory ?? string.Empty,
            OverwritePrompt = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _lastDirectory = Path.GetDirectoryName(dialog.FileName) ?? _lastDirectory;
        var palettes = new List<KryptonCustomPaletteBase>();
        try
        {
            if (_extraModes.Length >= 2)
            {
                palettes.Add(KryptonThemeCustomPaletteHelper.CreateCustomPalette(_extraModes[0]));
                palettes.Add(KryptonThemeCustomPaletteHelper.CreateCustomPalette(_extraModes[1]));
            }
            else
            {
                palettes.Add(CreateNamedMarker(@"Pack-Lime", Color.Lime));
                palettes.Add(CreateNamedMarker(@"Pack-Orange", Color.Orange));
            }

            var destination = KryptonPaletteFile.ExportCollection(dialog.FileName, palettes, ignoreDefaults: true, collectionName: @"2117-pack");
            var info = new FileInfo(destination);
            BindPackFile(destination);
            Log($@"Exported pack ({palettes.Count} themes) → {destination} ({info.Length:N0} bytes).");
            _lblStatus.Text = $@"Status: exported pack ({palettes.Count} themes, {info.Length:N0} bytes).";
            RefreshFileSelectors();
        }
        catch (Exception ex)
        {
            Log($@"Pack export failed: {ex.Message}");
            KryptonMessageBox.Show(this, ex.Message, @"Palette Collection", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error);
        }
        finally
        {
            for (var i = 0; i < palettes.Count; i++)
            {
                palettes[i].Dispose();
            }
        }
    }

    private void ExportCollectionFromFolder()
    {
        using var folder = new FolderBrowserDialog
        {
            Description = @"Select a folder of .kthemex / .ktheme / .xml palettes (subfolders are included).",
            ShowNewFolderButton = false
        };
        if (!string.IsNullOrWhiteSpace(_lastDirectory))
        {
            folder.SelectedPath = _lastDirectory;
        }

        if (folder.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var sourceFolder = folder.SelectedPath ?? string.Empty;
        if (string.IsNullOrWhiteSpace(sourceFolder))
        {
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = @"Save folder pack",
            Filter = KryptonPaletteFile.DialogFilter,
            DefaultExt = KryptonPaletteFile.BinaryExtension,
            FileName = Path.GetFileName(sourceFolder.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)) + @".ktheme",
            InitialDirectory = _lastDirectory ?? string.Empty,
            OverwritePrompt = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            var destination = KryptonPaletteFile.ExportCollectionFromDirectory(dialog.FileName, sourceFolder, searchSubdirectories: true, ignoreDefaults: true, collectionName: Path.GetFileName(sourceFolder));
            _lastDirectory = Path.GetDirectoryName(destination) ?? _lastDirectory;
            BindPackFile(destination);
            var names = KryptonPaletteFile.GetThemeNames(destination);
            var info = new FileInfo(destination);
            Log($@"Packed folder '{sourceFolder}' ({names.Length} themes) → {destination} ({info.Length:N0} bytes).");
            _lblStatus.Text = $@"Status: packed folder ({names.Length} themes, {info.Length:N0} bytes).";
            RefreshFileSelectors();
        }
        catch (Exception ex)
        {
            Log($@"Folder pack failed: {ex.Message}");
            KryptonMessageBox.Show(this, ex.Message, @"Palette Collection", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error);
        }
    }

    private void ExtractCollectionToFolder()
    {
        using var open = new OpenFileDialog
        {
            Title = @"Extract .ktheme to folder",
            Filter = KryptonPaletteFile.DialogFilter,
            DefaultExt = KryptonPaletteFile.BinaryExtension,
            CheckFileExists = true,
            InitialDirectory = _lastDirectory ?? string.Empty
        };

        if (open.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        using var folder = new FolderBrowserDialog
        {
            Description = @"Select the folder to write one .kthemex per theme.",
            ShowNewFolderButton = true
        };
        if (!string.IsNullOrWhiteSpace(_lastDirectory))
        {
            folder.SelectedPath = _lastDirectory;
        }

        if (folder.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var destinationFolder = folder.SelectedPath ?? string.Empty;
        if (string.IsNullOrWhiteSpace(destinationFolder))
        {
            return;
        }

        try
        {
            var destination = KryptonPaletteFile.ExportCollectionToDirectory(open.FileName, destinationFolder);
            _lastDirectory = destination;
            var names = KryptonPaletteFile.GetThemeNames(destination);
            Log($@"Extracted '{open.FileName}' ({names.Length} themes) → {destination}.");
            _lblStatus.Text = $@"Status: extracted {names.Length} themes to a folder.";
            RefreshFileSelectors();
        }
        catch (Exception ex)
        {
            Log($@"Extract to folder failed: {ex.Message}");
            KryptonMessageBox.Show(this, ex.Message, @"Palette Collection", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error);
        }
    }

    private void BindPackFile(string path)
    {
        _collectionPath = path;
        _cboPackTheme.Items.Clear();
        var names = KryptonPaletteFile.GetThemeNames(path);
        foreach (var name in names)
        {
            _cboPackTheme.Items.Add(name);
        }

        if (_cboPackTheme.Items.Count > 0)
        {
            _cboPackTheme.SelectedIndex = 0;
        }
    }

    private void EditPackFile()
    {
        var path = _collectionPath;
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            using var dialog = new OpenFileDialog
            {
                Title = @"Edit palette collection",
                Filter = @"Krypton theme containers (*.ktheme)|*.ktheme|All files (*.*)|*.*",
                DefaultExt = KryptonPaletteFile.BinaryExtension,
                CheckFileExists = false,
                InitialDirectory = _lastDirectory ?? string.Empty
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            path = dialog.FileName;
            _lastDirectory = Path.GetDirectoryName(path) ?? _lastDirectory;
        }

        KryptonPaletteCollectionEditor.Show(this, path);
        if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
        {
            BindPackFile(path!);
            RefreshFileSelectors();
            var names = KryptonPaletteFile.GetThemeNames(path!);
            Log($@"Edited pack '{path}' ({names.Length} theme(s)).");
            _lblStatus.Text = $@"Status: pack has {names.Length} theme(s).";
        }
    }

    private void LoadPackTheme()
    {
        if (string.IsNullOrWhiteSpace(_collectionPath) || _cboPackTheme.SelectedIndex < 0)
        {
            Log(@"Export or import a .ktheme collection first, then pick a theme name.");
            return;
        }

        var collectionPath = _collectionPath;
        var themeName = _cboPackTheme.GetItemText(_cboPackTheme.SelectedItem);
        if (string.IsNullOrWhiteSpace(collectionPath) || string.IsNullOrWhiteSpace(themeName))
        {
            Log(@"Export or import a .ktheme collection first, then pick a theme name.");
            return;
        }

        _palette.Import(collectionPath!, themeName!, silent: true);
        ApplyCustom();
        Log($@"Imported collection theme '{themeName}' from {_collectionPath}.");
        _lblStatus.Text = $@"Status: imported collection theme '{themeName}'.";
    }

    private static KryptonCustomPaletteBase CreateNamedMarker(string name, Color marker)
    {
        var palette = new KryptonCustomPaletteBase();
        palette.SetPaletteName(name);
        palette.ToolMenuStatus.StatusStrip.StatusStripGradientBegin = marker;
        return palette;
    }

    private void ApplyCustom()
    {
        _manager.GlobalCustomPalette = _palette;
        _manager.GlobalPaletteMode = PaletteMode.Custom;
        Log(@"Applied custom palette to KryptonManager.");
    }

    private void ResetGlobal()
    {
        _manager.GlobalCustomPalette = _savedCustomPalette;
        _manager.GlobalPaletteMode = _savedPaletteMode;
        _lblStatus.Text = @"Status: restored the previous global theme.";
        Log(@"Restored previous global theme.");
    }

    private void RefreshFileSelectors()
    {
        var directory = _lastDirectory ?? string.Empty;
        if (!string.Equals(_fileCombo.PaletteDirectory, directory, StringComparison.OrdinalIgnoreCase))
        {
            _fileCombo.PaletteDirectory = directory;
        }
        else
        {
            _fileCombo.Reload();
        }

        if (!string.Equals(_fileList.PaletteDirectory, directory, StringComparison.OrdinalIgnoreCase))
        {
            _fileList.PaletteDirectory = directory;
        }
        else
        {
            _fileList.Reload();
        }

        if (!string.Equals(_fileTree.PaletteDirectory, directory, StringComparison.OrdinalIgnoreCase))
        {
            _fileTree.PaletteDirectory = directory;
        }
        else
        {
            _fileTree.Reload();
        }
    }

    private void Log(string message) => _lstLog.Items.Insert(0, $@"{DateTime.Now:HH:mm:ss}  {message}");
}