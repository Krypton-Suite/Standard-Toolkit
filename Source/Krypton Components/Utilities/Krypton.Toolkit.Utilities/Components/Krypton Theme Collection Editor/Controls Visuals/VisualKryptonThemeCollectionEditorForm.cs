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
/// Modeless manager for a <c>.ktheme</c> collection. A kind-2 pack lists theme names.
/// A version 2 directory archive lists the stored files. Double-click a folder to open it, or <c>..</c> to return to the parent.
/// <see cref="ThemeEditRequested"/> asks the host to open the selected theme.
/// </summary>
[ToolboxItem(false)]
internal partial class VisualKryptonThemeCollectionEditorForm : KryptonForm
{
    private const string ReorderFormat = @"Krypton.ThemeCollectionReorder";

    private readonly KryptonThemeCollectionEditorStrings _strings;
    private string _currentFolder = string.Empty;
    private string _trackedCollectionPath = string.Empty;
    private int _fileCount;
    private bool _refreshing;
    private bool _droppedInside;

    private enum ThemeRowKind
    {
        Parent,
        Folder,
        File
    }

    private sealed class ThemeRow
    {
        internal ThemeRow(ThemeRowKind kind, string key)
        {
            Kind = kind;
            Key = key ?? string.Empty;
        }

        internal ThemeRowKind Kind { get; }

        internal string Key { get; }
    }

    /// <summary>
    /// Raised when the user asks to edit a theme. Set <see cref="KryptonThemeCollectionEditEventArgs.Cancel"/> when the theme is not opened.
    /// </summary>
    public event EventHandler<KryptonThemeCollectionEditEventArgs>? ThemeEditRequested;

    /// <summary>
    /// Raised after a theme or stored file is removed from the collection.
    /// </summary>
    public event EventHandler<KryptonThemeCollectionRemovedEventArgs>? ThemeRemoved;

    /// <summary>
    /// Initializes a new instance of the <see cref="VisualKryptonThemeCollectionEditorForm"/> class.
    /// </summary>
    internal VisualKryptonThemeCollectionEditorForm()
        : this(null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="VisualKryptonThemeCollectionEditorForm"/> class.
    /// </summary>
    /// <param name="strings">Localisable text. A default set is used when this is <c>null</c>.</param>
    internal VisualKryptonThemeCollectionEditorForm(KryptonThemeCollectionEditorStrings? strings)
    {
        _strings = strings ?? new KryptonThemeCollectionEditorStrings();
        InitializeComponent();
        ApplyStrings();
        kcmbView.SelectedIndex = 0;
        kcmbView.SelectedIndexChanged += kcmbView_SelectedIndexChanged;
        EnableFileDrop(this);
        WireListDrop(klvThemes.ListView);
    }

    /// <summary>
    /// Gets the collection path currently shown in the editor.
    /// </summary>
    internal string CollectionPath => ktxtCollectionPath.Text.Trim();

    /// <summary>
    /// Gets the name currently shown in the editor.
    /// </summary>
    internal string NameText => ktxtCollectionName.Text;

    /// <summary>
    /// Writes the name text without saving the file.
    /// </summary>
    /// <param name="name">Display name.</param>
    internal void SetNameText(string name) => ktxtCollectionName.Text = name ?? string.Empty;

    /// <summary>
    /// Gets the selected theme name or stored path. A folder row and the parent row return null.
    /// </summary>
    internal string? SelectedKey => SelectedThemeName();

    /// <summary>
    /// Gets the file keys visible in the open folder, in list order.
    /// </summary>
    internal string[] ItemKeys()
    {
        var keys = new List<string>();
        for (var i = 0; i < klvThemes.Items.Count; i++)
        {
            var key = FileKey(klvThemes.Items[i]);
            if (!string.IsNullOrEmpty(key))
            {
                keys.Add(key!);
            }
        }

        return keys.ToArray();
    }

    /// <summary>
    /// Opens <paramref name="folder"/> in the list. An empty value returns to the top.
    /// </summary>
    /// <param name="folder">Stored folder path, using <c>/</c>. May be empty.</param>
    internal void ShowFolder(string? folder)
    {
        _currentFolder = KryptonPaletteFile.NormalizeCollectionThemeName(folder);
        RefreshThemes();
    }

    /// <summary>
    /// Reloads the list from disk.
    /// </summary>
    internal void Reload() => RefreshThemes();

    /// <summary>
    /// Shows <paramref name="path"/> when it is not empty, then reloads the theme list.
    /// </summary>
    /// <param name="path">Existing or new <c>.ktheme</c> path. May be empty.</param>
    internal void ShowCollection(string? path)
    {
        if (!string.IsNullOrWhiteSpace(path))
        {
            ktxtCollectionPath.Text = path;
        }

        RefreshThemes();
    }

    private void ApplyStrings()
    {
        var selected = kcmbView.SelectedIndex;
        Text = _strings.WindowTitle;
        klblCollectionPath.Values.Text = _strings.CollectionFileLabel;
        kbtnBrowse.Values.Text = _strings.Browse;
        klblCollectionName.Values.Text = _strings.CollectionNameLabel;
        kbtnSaveName.Values.Text = _strings.SaveName;
        klblThemes.Values.Text = _strings.ThemesLabel;
        kbtnExtract.Values.Text = _strings.Extract;
        kbtnAdd.Values.Text = _strings.Add;
        kbtnRemove.Values.Text = _strings.Remove;
        kbtnEdit.Values.Text = _strings.Edit;
        kbtnClose.Values.Text = _strings.Close;
        columnTheme.Text = _strings.ColumnTheme;
        columnFolder.Text = _strings.ColumnFolder;
        klblStatus.Values.Text = _strings.StatusChooseThenAdd;
        kcmbView.Items.Clear();
        kcmbView.Items.AddRange(new object[]
        {
            _strings.ViewDetails,
            _strings.ViewLargeIcons,
            _strings.ViewSmallIcons,
            _strings.ViewList,
            _strings.ViewTiles
        });
        kcmbView.SelectedIndex = selected >= 0 && selected < kcmbView.Items.Count ? selected : 0;
    }

    private void KryptonThemeCollectionEditor_Activated(object? sender, EventArgs e)
    {
        if (_refreshing)
        {
            return;
        }

        RefreshThemes();
    }

    private void ktxtCollectionPath_Leave(object? sender, EventArgs e)
    {
        RefreshThemes();
    }

    private void kbtnBrowse_Click(object? sender, EventArgs e)
    {
        using var dialog = new KryptonOpenFileDialog
        {
            CheckFileExists = false,
            CheckPathExists = true,
            DefaultExt = KryptonPaletteFile.BinaryExtension,
            Filter = _strings.ThemeContainerDialogFilter,
            Title = _strings.OpenCollectionTitle,
            FileName = string.IsNullOrWhiteSpace(CollectionPath)
                ? _strings.CollectionFileStem + @"." + KryptonPaletteFile.BinaryExtension
                : Path.GetFileName(CollectionPath)
        };
        var directory = InitialDirectory(CollectionPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            dialog.InitialDirectory = directory;
        }

        if (dialog.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(dialog.FileName))
        {
            return;
        }

        ktxtCollectionPath.Text = dialog.FileName;
        if (string.IsNullOrWhiteSpace(ktxtCollectionName.Text))
        {
            ktxtCollectionName.Text = Path.GetFileNameWithoutExtension(dialog.FileName);
        }

        RefreshThemes();
    }

    private void kbtnSaveName_Click(object? sender, EventArgs e)
    {
        var path = RequireCollectionPath(createIfMissing: false);
        if (path == null)
        {
            return;
        }

        if (!File.Exists(path))
        {
            SetStatus(_strings.AddThemeBeforeSavingName);
            return;
        }

        if (KryptonPaletteFile.IsDirectoryArchive(path))
        {
            try
            {
                var name = ktxtCollectionName.Text.Trim();
                KryptonPaletteFile.SetDirectoryArchiveName(path, name);
                SetStatus(string.Format(_strings.SavedArchiveNameFormat, name));
            }
            catch (Exception ex)
            {
                ShowError(ex, _strings.SaveArchiveNameTitle);
            }

            return;
        }

        if (!KryptonPaletteFile.IsCollection(path))
        {
            SetStatus(_strings.AddThemeBeforeSavingName);
            return;
        }

        try
        {
            KryptonPaletteFile.SetCollectionName(path, ktxtCollectionName.Text.Trim());
            ktxtCollectionName.Text = KryptonPaletteFile.GetCollectionName(path);
            SetStatus(string.Format(_strings.SavedCollectionNameFormat, ktxtCollectionName.Text));
        }
        catch (Exception ex)
        {
            ShowError(ex, _strings.SaveCollectionNameTitle);
        }
    }

    private void kbtnAdd_Click(object? sender, EventArgs e)
    {
        var path = RequireCollectionPath(createIfMissing: true);
        if (path == null)
        {
            return;
        }

        using var dialog = new KryptonOpenFileDialog();
        dialog.CheckFileExists = true;
        dialog.CheckPathExists = true;
        dialog.DefaultExt = KryptonPaletteFile.Extension;
        dialog.Filter = KryptonPaletteFile.DialogFilter;
        dialog.Multiselect = true;
        dialog.Title = _strings.AddThemesTitle;
        var directory = InitialDirectory(path);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            dialog.InitialDirectory = directory;
        }

        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.FileNames.Length == 0)
        {
            return;
        }

        var added = 0;
        for (var i = 0; i < dialog.FileNames.Length; i++)
        {
            if (TryAddSource(path, dialog.FileNames[i]))
            {
                added++;
            }
        }

        PersistCollectionNameIfNeeded(path);
        RefreshThemes();
        if (added == 0)
        {
            SetStatus(_strings.NoThemesAdded);
        }
        else
        {
            SetStatus(string.Format(_strings.AddedFilesFormat, added));
        }
    }

    private void kbtnRemove_Click(object? sender, EventArgs e)
    {
        var path = RequireCollectionPath(createIfMissing: false);
        if (path == null)
        {
            return;
        }

        var themeName = SelectedThemeName();
        if (string.IsNullOrWhiteSpace(themeName))
        {
            SetStatus(_strings.SelectThemeToRemove);
            return;
        }

        try
        {
            KryptonThemeCollectionOperations.Remove(path, themeName!);
            NotifyThemeRemoved(path, themeName!);
            RefreshThemes();
            SetStatus(string.Format(_strings.RemovedThemeFormat, themeName));
        }
        catch (Exception ex)
        {
            ShowError(ex, _strings.RemoveFromCollectionTitle);
        }
    }

    private void kbtnEdit_Click(object? sender, EventArgs e)
    {
        EditSelectedTheme();
    }

    private void klvThemes_ItemActivate(object? sender, EventArgs e)
    {
        var row = SelectedRow();
        if (row == null || row.Kind == ThemeRowKind.File)
        {
            EditSelectedTheme();
            return;
        }

        _currentFolder = row.Kind == ThemeRowKind.Parent ? ParentFolder(_currentFolder) : row.Key;
        RefreshThemes();
    }

    private void klvThemes_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdateSelectionButtons();
    }

    private void kbtnClose_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void EditSelectedTheme()
    {
        var path = RequireCollectionPath(createIfMissing: false);
        if (path == null || !File.Exists(path))
        {
            SetStatus(_strings.ChooseCollectionFirst);
            return;
        }

        var themeName = SelectedThemeName();
        if (string.IsNullOrWhiteSpace(themeName))
        {
            SetStatus(_strings.SelectThemeToEdit);
            return;
        }

        if (KryptonPaletteFile.IsDirectoryArchive(path))
        {
            if (!TryChooseArchiveTheme(path, themeName!, out var theme))
            {
                SetStatus(_strings.StoredFileHasNoTheme);
                return;
            }

            if (string.IsNullOrWhiteSpace(theme))
            {
                return;
            }

            RequestThemeEdit(path, theme!, archiveFile: true);
            return;
        }

        RequestThemeEdit(path, themeName!, archiveFile: false);
    }

    private void RequestThemeEdit(string path, string themeName, bool archiveFile)
    {
        var args = new KryptonThemeCollectionEditEventArgs(path, themeName);
        ThemeEditRequested?.Invoke(this, args);
        if (ThemeEditRequested == null || args.Cancel)
        {
            return;
        }

        SetStatus(string.Format(archiveFile ? _strings.OpenedArchiveFormat : _strings.OpenedCollectionFormat, themeName));
    }

    private void NotifyThemeRemoved(string path, string themeName) =>
        ThemeRemoved?.Invoke(this, new KryptonThemeCollectionRemovedEventArgs(path, themeName));

    private bool TryChooseArchiveTheme(string archivePath, string relativePath, out string? themeName)
    {
        themeName = null;
        var names = KryptonPaletteFile.GetThemeNames(archivePath);
        var matches = new List<string>();
        for (var i = 0; i < names.Length; i++)
        {
            if (KryptonPaletteFile.TryResolveDirectoryArchiveTheme(archivePath, names[i], out var stored, out _)
                && string.Equals(stored, relativePath, StringComparison.OrdinalIgnoreCase))
            {
                matches.Add(names[i]);
            }
        }

        if (matches.Count == 0)
        {
            return false;
        }

        if (matches.Count == 1)
        {
            themeName = matches[0];
            return true;
        }

        var chosen = PromptThemeList(
            _strings.SelectThemeTitle,
            string.Format(_strings.SelectThemePromptFormat, relativePath, matches.Count),
            matches);
        if (chosen < 0)
        {
            return true;
        }

        themeName = matches[chosen];
        return true;
    }

    private int PromptThemeList(string title, string prompt, List<string> names)
    {
        using var dialog = new KryptonForm
        {
            Text = title,
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            ClientSize = new Size(480, 360),
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false
        };
        var label = new KryptonWrapLabel
        {
            Dock = DockStyle.Top,
            AutoSize = false,
            Height = 48,
            Text = prompt
        };
        var list = new KryptonListBox
        {
            Dock = DockStyle.Fill
        };
        for (var i = 0; i < names.Count; i++)
        {
            list.Items.Add(names[i]);
        }

        if (names.Count > 0)
        {
            list.SelectedIndex = 0;
        }

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            Height = 40,
            Padding = new Padding(8)
        };
        var ok = new KryptonButton { Text = _strings.Ok, DialogResult = DialogResult.OK, Width = 80 };
        var cancel = new KryptonButton { Text = _strings.Cancel, DialogResult = DialogResult.Cancel, Width = 80 };
        buttons.Controls.Add(ok);
        buttons.Controls.Add(cancel);
        list.DoubleClick += (_, _) =>
        {
            if (list.SelectedIndex >= 0)
            {
                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            }
        };
        dialog.Controls.Add(list);
        dialog.Controls.Add(buttons);
        dialog.Controls.Add(label);
        dialog.AcceptButton = ok;
        dialog.CancelButton = cancel;
        return dialog.ShowDialog(this) == DialogResult.OK ? list.SelectedIndex : -1;
    }

    private void kbtnExtract_Click(object? sender, EventArgs e)
    {
        var path = RequireCollectionPath(createIfMissing: false);
        if (path == null || !File.Exists(path))
        {
            SetStatus(_strings.ChooseCollectionFirst);
            return;
        }

        using var dialog = new KryptonFolderBrowserDialog
        {
            Title = _strings.ExtractTitle
        };
        var directory = InitialDirectory(path);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            dialog.SelectedPath = directory;
        }

        if (dialog.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(dialog.SelectedPath))
        {
            return;
        }

        try
        {
            var destination = KryptonThemeCollectionOperations.Extract(path, dialog.SelectedPath);
            SetStatus(string.Format(_strings.ExtractedFormat, destination));
        }
        catch (Exception ex)
        {
            ShowError(ex, _strings.ExtractErrorTitle);
        }
    }

    private bool TryAddSource(string collectionPath, string sourcePath)
    {
        try
        {
            return KryptonThemeCollectionOperations.AddFile(collectionPath, sourcePath, this, _strings, _currentFolder);
        }
        catch (Exception ex)
        {
            ShowError(ex, KryptonPaletteFile.IsDirectoryArchive(collectionPath) ? _strings.AddToArchiveTitle : _strings.AddToCollectionTitle);
            return false;
        }
    }

    private void RefreshThemes()
    {
        if (_refreshing)
        {
            return;
        }

        _refreshing = true;
        try
        {
            SyncFolderWithCollection();
            var selectedName = SelectedThemeName();
            imageListLarge.Images.Clear();
            imageListSmall.Images.Clear();
            klvThemes.Items.Clear();

            var path = CollectionPath;
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                _fileCount = 0;
                _currentFolder = string.Empty;
                if (!ktxtCollectionName.Focused && !string.IsNullOrWhiteSpace(path) && string.IsNullOrWhiteSpace(ktxtCollectionName.Text))
                {
                    ktxtCollectionName.Text = Path.GetFileNameWithoutExtension(path);
                }

                kbtnRemove.Enabled = false;
                kbtnEdit.Enabled = false;
                kbtnSaveName.Enabled = false;
                kbtnExtract.Enabled = false;
                SetStatus(string.IsNullOrWhiteSpace(path)
                    ? _strings.StatusChooseThenAdd
                    : _strings.CollectionMissing);
                return;
            }

            try
            {
                if (!ktxtCollectionName.Focused)
                {
                    var collectionName = KryptonPaletteFile.GetCollectionName(path);
                    ktxtCollectionName.Text = string.IsNullOrWhiteSpace(collectionName)
                        ? Path.GetFileNameWithoutExtension(path)
                        : collectionName;
                }

                var archive = KryptonPaletteFile.IsDirectoryArchive(path);
                var names = archive
                    ? KryptonPaletteFile.GetDirectoryArchiveFiles(path)
                    : KryptonPaletteFile.GetThemeNames(path);
                Image?[] thumbs;
                try
                {
                    thumbs = archive
                        ? ThumbnailsForArchiveFiles(path, names)
                        : KryptonPaletteFile.GetThemeThumbnails(path);
                }
                catch (Exception)
                {
                    thumbs = new Image?[names.Length];
                }

                _fileCount = names.Length;
                _currentFolder = NearestExistingFolder(names, _currentFolder);
                try
                {
                    var folderImage = AddNavigationIcon(up: false);
                    var parentImage = AddNavigationIcon(up: true);
                    var folders = new List<string>();
                    var files = new List<int>();
                    for (var i = 0; i < names.Length; i++)
                    {
                        var relative = RelativeChild(names[i], _currentFolder);
                        if (relative == null)
                        {
                            continue;
                        }

                        var slash = relative.IndexOf(KryptonPaletteFile.CollectionPathSeparator);
                        if (slash < 0)
                        {
                            files.Add(i);
                            continue;
                        }

                        var segment = relative.Substring(0, slash);
                        if (!ContainsFolder(folders, segment))
                        {
                            folders.Add(segment);
                        }
                    }

                    if (!string.IsNullOrEmpty(_currentFolder))
                    {
                        klvThemes.Items.Add(CreateParentItem(parentImage));
                    }

                    for (var i = 0; i < folders.Count; i++)
                    {
                        klvThemes.Items.Add(CreateFolderItem(folders[i], folderImage));
                    }

                    var badgeIndex = -1;
                    for (var i = 0; i < files.Count; i++)
                    {
                        var nameIndex = files[i];
                        var preview = nameIndex < thumbs.Length ? thumbs[nameIndex] : null;
                        int imageIndex;
                        if (preview == null)
                        {
                            if (badgeIndex < 0)
                            {
                                badgeIndex = AddThemeIcons(null);
                            }

                            imageIndex = badgeIndex;
                        }
                        else
                        {
                            imageIndex = AddThemeIcons(preview);
                        }

                        var item = CreateFileItem(names[nameIndex]);
                        item.ImageIndex = imageIndex;
                        klvThemes.Items.Add(item);
                    }
                }
                finally
                {
                    for (var i = 0; i < thumbs.Length; i++)
                    {
                        thumbs[i]?.Dispose();
                    }
                }

                var restored = false;
                if (!string.IsNullOrWhiteSpace(selectedName))
                {
                    for (var i = 0; i < klvThemes.Items.Count; i++)
                    {
                        if (string.Equals(FileKey(klvThemes.Items[i]), selectedName, StringComparison.OrdinalIgnoreCase))
                        {
                            klvThemes.Items[i].Selected = true;
                            klvThemes.Items[i].Focused = true;
                            restored = true;
                            break;
                        }
                    }
                }

                if (!restored)
                {
                    for (var i = 0; i < klvThemes.Items.Count; i++)
                    {
                        if (string.IsNullOrEmpty(FileKey(klvThemes.Items[i])))
                        {
                            continue;
                        }

                        klvThemes.Items[i].Selected = true;
                        klvThemes.Items[i].Focused = true;
                        restored = true;
                        break;
                    }
                }

                if (!restored && klvThemes.Items.Count > 0)
                {
                    klvThemes.Items[0].Selected = true;
                    klvThemes.Items[0].Focused = true;
                }

                kbtnSaveName.Enabled = archive || KryptonPaletteFile.IsCollection(path);
                kbtnExtract.Enabled = true;
                UpdateSelectionButtons();
                var detail = archive
                    ? string.Format(_strings.ArchiveFileCountFormat, names.Length)
                    : string.Format(_strings.ThemeCountFormat, names.Length, KryptonPaletteFile.IsCollection(path) ? _strings.CollectionKindCollection : _strings.CollectionKindSingle);
                SetBrowseStatus(detail);
            }
            catch (Exception ex)
            {
                kbtnRemove.Enabled = false;
                kbtnEdit.Enabled = false;
                kbtnSaveName.Enabled = false;
                kbtnExtract.Enabled = false;
                ShowError(ex, _strings.OpenCollectionErrorTitle);
            }
        }
        finally
        {
            _refreshing = false;
        }
    }

    private void kcmbView_SelectedIndexChanged(object? sender, EventArgs e)
    {
        klvThemes.View = kcmbView.SelectedIndex switch
        {
            1 => View.LargeIcon,
            2 => View.SmallIcon,
            3 => View.List,
            4 => View.Tile,
            _ => View.Details
        };
    }

    private void EnableFileDrop(Control control)
    {
        control.AllowDrop = true;
        control.DragEnter += Collection_DragEnter;
        control.DragOver += Collection_DragOver;
        control.DragDrop += Collection_DragDrop;
        foreach (Control child in control.Controls)
        {
            EnableFileDrop(child);
        }
    }

    private void WireListDrop(ListView list)
    {
        list.ItemDrag += ListView_ItemDrag;
        if (list.AllowDrop)
        {
            return;
        }

        list.AllowDrop = true;
        list.DragEnter += Collection_DragEnter;
        list.DragOver += Collection_DragOver;
        list.DragDrop += Collection_DragDrop;
    }

    private void ListView_ItemDrag(object? sender, ItemDragEventArgs e)
    {
        if (e.Item is not ListViewItem item)
        {
            return;
        }

        var row = item.Tag as ThemeRow;
        if (row == null || row.Kind != ThemeRowKind.File || string.IsNullOrWhiteSpace(row.Key)
            || string.IsNullOrWhiteSpace(CollectionPath) || !File.Exists(CollectionPath))
        {
            return;
        }

        var key = row.Key;

        string? tempDirectory = null;
        try
        {
            var dragFile = CreateDragExport(key, out tempDirectory);
            var data = new DataObject();
            data.SetData(ReorderFormat, key);
            data.SetData(DataFormats.FileDrop, true, new[] { dragFile });
            _droppedInside = false;
            var effect = klvThemes.ListView.DoDragDrop(data, DragDropEffects.Copy | DragDropEffects.Move);
            if (effect == DragDropEffects.Move && !_droppedInside)
            {
                RemoveDraggedTheme(key);
            }
        }
        catch (Exception ex)
        {
            ShowError(ex, _strings.DragThemeTitle);
        }
        finally
        {
            if (!string.IsNullOrEmpty(tempDirectory) && Directory.Exists(tempDirectory))
            {
                try
                {
                    Directory.Delete(tempDirectory, recursive: true);
                }
                catch (IOException)
                {
                    // Explorer may still be reading the copy. The temp folder can be removed later.
                }
            }
        }
    }

    private string CreateDragExport(string key, out string tempDirectory)
    {
        tempDirectory = Path.Combine(Path.GetTempPath(), @"krypton-palette-drag-" + Guid.NewGuid().ToString(@"N"));
        Directory.CreateDirectory(tempDirectory);
        var path = CollectionPath;
        if (KryptonPaletteFile.IsDirectoryArchive(path))
        {
            return KryptonPaletteFile.ExportDirectoryArchiveFile(path, key, tempDirectory);
        }

        using var palette = new KryptonCustomPaletteBase();
        if (KryptonPaletteFile.IsCollection(path))
        {
            palette.Import(path, key, silent: true);
        }
        else
        {
            palette.Import(path, silent: true);
        }

        var destination = Path.Combine(tempDirectory, DragFileName(key));
        palette.Export(destination, ignoreDefaults: false, silent: true);
        return destination;
    }

    private static string DragFileName(string themeName)
    {
        var normalised = KryptonPaletteFile.NormalizeCollectionThemeName(themeName);
        var slash = normalised.LastIndexOf(KryptonPaletteFile.CollectionPathSeparator);
        var name = slash >= 0 ? normalised.Substring(slash + 1) : normalised;
        var invalid = Path.GetInvalidFileNameChars();
        var builder = new StringBuilder(name.Length);
        for (var i = 0; i < name.Length; i++)
        {
            builder.Append(Array.IndexOf(invalid, name[i]) >= 0 ? '_' : name[i]);
        }

        var safe = builder.ToString().Trim();
        if (safe.Length == 0)
        {
            safe = @"Theme";
        }

        return safe + @"." + KryptonPaletteFile.Extension;
    }

    private void RemoveDraggedTheme(string key)
    {
        var path = CollectionPath;
        try
        {
            if (KryptonPaletteFile.IsDirectoryArchive(path))
            {
                KryptonPaletteFile.RemoveFromDirectoryArchive(path, key);
                NotifyThemeRemoved(path, key);
            }
            else
            {
                KryptonPaletteFile.RemoveFromCollection(path, key);
                NotifyThemeRemoved(path, key);
            }

            RefreshThemes();
            SetStatus(string.Format(_strings.RemovedThemeFormat, key));
        }
        catch (Exception ex)
        {
            KryptonMessageBox.Show(this,
                ex.Message + Environment.NewLine + Environment.NewLine + _strings.DragCopiedButStayed,
                _strings.DragThemeTitle,
                KryptonMessageBoxButtons.OK,
                KryptonMessageBoxIcon.Information);
            SetStatus(ex.Message);
        }
    }

    private void Collection_DragEnter(object? sender, DragEventArgs e)
    {
        ApplyDragEffect(e);
    }

    private void Collection_DragOver(object? sender, DragEventArgs e)
    {
        ApplyDragEffect(e);
    }

    private void Collection_DragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data == null)
        {
            return;
        }

        if (e.Data.GetDataPresent(ReorderFormat))
        {
            _droppedInside = true;
            var sourceKey = e.Data.GetData(ReorderFormat) as string;
            if (!string.IsNullOrWhiteSpace(sourceKey) && TryFileInsert(e, out var insertAt))
            {
                ReorderTo(sourceKey!, insertAt);
            }

            return;
        }

        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            var dropped = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (dropped != null && dropped.Length > 0)
            {
                AddDroppedPaths(dropped);
            }

            return;
        }
    }

    private void ApplyDragEffect(DragEventArgs e)
    {
        if (e.Data != null && e.Data.GetDataPresent(ReorderFormat))
        {
            var sourceKey = e.Data.GetData(ReorderFormat) as string;
            var sourceIndex = IndexOfFile(sourceKey);
            if (sourceIndex < 0 || CountFileRows() < 2 || !TryFileInsert(e, out var insertAt) || insertAt == sourceIndex || insertAt == sourceIndex + 1)
            {
                e.Effect = DragDropEffects.None;
                return;
            }

            e.Effect = DragDropEffects.Move;
            SetStatus(MoveStatus(sourceKey!, sourceIndex, insertAt));
            return;
        }

        if (e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            e.Effect = DragDropEffects.Copy;
            return;
        }

        e.Effect = DragDropEffects.None;
    }

    private void AddDroppedPaths(string[] paths)
    {
        var collectionPath = RequireCollectionPath(createIfMissing: true);
        if (collectionPath == null)
        {
            return;
        }

        var sources = new List<string>();
        for (var i = 0; i < paths.Length; i++)
        {
            var path = paths[i];
            if (string.IsNullOrWhiteSpace(path))
            {
                continue;
            }

            if (Directory.Exists(path))
            {
                var nested = KryptonPaletteFile.GetPaletteFiles(path, searchSubdirectories: true);
                for (var fileIndex = 0; fileIndex < nested.Length; fileIndex++)
                {
                    AddDroppedFile(sources, collectionPath, nested[fileIndex]);
                }
            }
            else
            {
                AddDroppedFile(sources, collectionPath, path);
            }
        }

        var added = 0;
        for (var i = 0; i < sources.Count; i++)
        {
            if (TryAddSource(collectionPath, sources[i]))
            {
                added++;
            }
        }

        PersistCollectionNameIfNeeded(collectionPath);
        RefreshThemes();
        SetStatus(added == 0 ? _strings.NoThemesAdded : string.Format(_strings.AddedFilesFormat, added));
    }

    private static void AddDroppedFile(List<string> sources, string collectionPath, string filePath)
    {
        if (!IsDroppedPaletteFile(filePath))
        {
            return;
        }

        if (string.Equals(Path.GetFullPath(filePath), Path.GetFullPath(collectionPath), StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        sources.Add(filePath);
    }

    private static bool IsDroppedPaletteFile(string path)
    {
        var extension = Path.GetExtension(path);
        return string.Equals(extension, @"." + KryptonPaletteFile.Extension, StringComparison.OrdinalIgnoreCase)
            || string.Equals(extension, @"." + KryptonPaletteFile.BinaryExtension, StringComparison.OrdinalIgnoreCase)
            || string.Equals(extension, @"." + KryptonPaletteFile.XmlExtension, StringComparison.OrdinalIgnoreCase);
    }

    private void ReorderTo(string sourceKey, int insertAt)
    {
        var path = CollectionPath;
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path) || CountFileRows() < 2)
        {
            return;
        }

        var visible = VisibleFileKeys();
        var sourceIndex = -1;
        for (var i = 0; i < visible.Count; i++)
        {
            if (string.Equals(visible[i], sourceKey, StringComparison.OrdinalIgnoreCase))
            {
                sourceIndex = i;
                break;
            }
        }

        if (sourceIndex < 0)
        {
            return;
        }

        if (insertAt > sourceIndex)
        {
            insertAt--;
        }

        if (insertAt == sourceIndex)
        {
            return;
        }

        if (insertAt < 0)
        {
            insertAt = 0;
        }

        if (insertAt > visible.Count - 1)
        {
            insertAt = visible.Count - 1;
        }

        var moving = visible[sourceIndex];
        visible.RemoveAt(sourceIndex);
        visible.Insert(insertAt, moving);
        var all = KryptonPaletteFile.IsDirectoryArchive(path)
            ? KryptonPaletteFile.GetDirectoryArchiveFiles(path)
            : KryptonPaletteFile.GetThemeNames(path);
        var keys = MergeFolderOrder(all, _currentFolder, visible);

        try
        {
            if (KryptonPaletteFile.IsDirectoryArchive(path))
            {
                KryptonPaletteFile.ReorderDirectoryArchive(path, keys);
            }
            else if (KryptonPaletteFile.IsCollection(path))
            {
                KryptonPaletteFile.ReorderCollection(path, keys);
            }
            else
            {
                return;
            }
        }
        catch (Exception ex)
        {
            ShowError(ex, _strings.ReorderTitle);
            return;
        }

        RefreshThemes();
        SetStatus(string.Format(_strings.MovedFormat, moving));
    }

    private int DropIndex(DragEventArgs e)
    {
        var list = klvThemes.ListView;
        var point = list.PointToClient(new Point(e.X, e.Y));
        var hit = list.HitTest(point);
        if (hit.Item == null)
        {
            return list.Items.Count;
        }

        var index = hit.Item.Index;
        var bounds = hit.Item.Bounds;
        if (point.Y >= bounds.Top + (bounds.Height / 2))
        {
            index++;
        }

        return index;
    }

    private string MoveStatus(string sourceKey, int sourceIndex, int insertAt)
    {
        var adjusted = insertAt > sourceIndex ? insertAt - 1 : insertAt;
        var neighborIndex = adjusted < sourceIndex ? adjusted : adjusted + 1;
        var files = VisibleFileKeys();
        if (neighborIndex < 0 || neighborIndex >= files.Count)
        {
            return string.Format(_strings.MoveToEndFormat, sourceKey);
        }

        return string.Format(_strings.MoveBeforeFormat, sourceKey, files[neighborIndex]);
    }

    private bool TryFileInsert(DragEventArgs e, out int insertAt)
    {
        insertAt = 0;
        var list = klvThemes.ListView;
        var point = list.PointToClient(new Point(e.X, e.Y));
        var hit = list.HitTest(point);
        if (hit.Item != null)
        {
            var row = hit.Item.Tag as ThemeRow;
            if (row == null || row.Kind != ThemeRowKind.File)
            {
                return false;
            }
        }

        insertAt = FileInsertIndex(DropIndex(e));
        return true;
    }

    private int FileInsertIndex(int dropIndex)
    {
        var fileCount = 0;
        for (var i = 0; i < klvThemes.Items.Count; i++)
        {
            if (string.IsNullOrEmpty(FileKey(klvThemes.Items[i])))
            {
                continue;
            }

            if (dropIndex <= i)
            {
                return fileCount;
            }

            fileCount++;
        }

        return fileCount;
    }

    private int IndexOfFile(string? key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return -1;
        }

        var files = VisibleFileKeys();
        for (var i = 0; i < files.Count; i++)
        {
            if (string.Equals(files[i], key, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return -1;
    }

    private int CountFileRows()
    {
        var count = 0;
        for (var i = 0; i < klvThemes.Items.Count; i++)
        {
            if (!string.IsNullOrEmpty(FileKey(klvThemes.Items[i])))
            {
                count++;
            }
        }

        return count;
    }

    private List<string> VisibleFileKeys()
    {
        var keys = new List<string>();
        for (var i = 0; i < klvThemes.Items.Count; i++)
        {
            var key = FileKey(klvThemes.Items[i]);
            if (!string.IsNullOrEmpty(key))
            {
                keys.Add(key!);
            }
        }

        return keys;
    }

    private static string? FileKey(ListViewItem item)
    {
        var row = item.Tag as ThemeRow;
        return row != null && row.Kind == ThemeRowKind.File ? row.Key : null;
    }

    private static Image?[] ThumbnailsForArchiveFiles(string archivePath, string[] files)
    {
        var result = new Image?[files.Length];
        var assigned = new bool[files.Length];
        var themes = KryptonPaletteFile.GetThemeNames(archivePath);
        var themeThumbs = KryptonPaletteFile.GetThemeThumbnails(archivePath);
        try
        {
            for (var themeIndex = 0; themeIndex < themes.Length; themeIndex++)
            {
                if (!KryptonPaletteFile.TryResolveDirectoryArchiveTheme(archivePath, themes[themeIndex], out var relativePath, out _))
                {
                    continue;
                }

                for (var fileIndex = 0; fileIndex < files.Length; fileIndex++)
                {
                    if (assigned[fileIndex]
                        || !string.Equals(files[fileIndex], relativePath, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    assigned[fileIndex] = true;
                    if (themeIndex < themeThumbs.Length && themeThumbs[themeIndex] != null)
                    {
                        result[fileIndex] = themeThumbs[themeIndex];
                        themeThumbs[themeIndex] = null;
                    }

                    break;
                }
            }
        }
        finally
        {
            for (var i = 0; i < themeThumbs.Length; i++)
            {
                themeThumbs[i]?.Dispose();
            }
        }

        return result;
    }

    private void UpdateSelectionButtons()
    {
        var hasFile = !string.IsNullOrWhiteSpace(SelectedThemeName());
        kbtnEdit.Enabled = hasFile;
        kbtnRemove.Enabled = hasFile && _fileCount > 1;
    }

    private string? RequireCollectionPath(bool createIfMissing)
    {
        var path = CollectionPath;
        if (!string.IsNullOrWhiteSpace(path))
        {
            return path;
        }

        if (!createIfMissing)
        {
            SetStatus(_strings.ChooseCollectionFirst);
            return null;
        }

        using var dialog = new KryptonSaveFileDialog
        {
            OverwritePrompt = true,
            DefaultExt = KryptonPaletteFile.BinaryExtension,
            Filter = _strings.ThemeContainerDialogFilter,
            Title = _strings.CreateCollectionTitle,
            FileName = _strings.CollectionFileStem + @"." + KryptonPaletteFile.BinaryExtension
        };
        if (dialog.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(dialog.FileName))
        {
            return null;
        }

        ktxtCollectionPath.Text = dialog.FileName;
        if (string.IsNullOrWhiteSpace(ktxtCollectionName.Text))
        {
            ktxtCollectionName.Text = Path.GetFileNameWithoutExtension(dialog.FileName);
        }

        return dialog.FileName;
    }

    private void PersistCollectionNameIfNeeded(string collectionPath)
    {
        if (!File.Exists(collectionPath))
        {
            return;
        }

        if (KryptonPaletteFile.IsDirectoryArchive(collectionPath))
        {
            var archiveName = ktxtCollectionName.Text.Trim();
            try
            {
                KryptonPaletteFile.SetDirectoryArchiveName(collectionPath, archiveName);
            }
            catch (Exception)
            {
                // The file was already added. The name can be saved again from the button.
            }

            return;
        }

        if (!KryptonPaletteFile.IsCollection(collectionPath))
        {
            return;
        }

        var desired = ktxtCollectionName.Text.Trim();
        var current = KryptonPaletteFile.GetCollectionName(collectionPath);
        if (string.Equals(desired, current, StringComparison.Ordinal))
        {
            return;
        }

        try
        {
            KryptonPaletteFile.SetCollectionName(collectionPath, desired);
            ktxtCollectionName.Text = KryptonPaletteFile.GetCollectionName(collectionPath);
        }
        catch (Exception)
        {
            // The themes were already written. The name can be saved again from the button.
        }
    }

    private string? SelectedThemeName()
    {
        var row = SelectedRow();
        return row != null && row.Kind == ThemeRowKind.File ? row.Key : null;
    }

    private ThemeRow? SelectedRow()
    {
        if (klvThemes.SelectedItems.Count == 0)
        {
            return null;
        }

        return klvThemes.SelectedItems[0].Tag as ThemeRow;
    }

    private ListViewItem CreateParentItem(int imageIndex)
    {
        var parent = ParentFolder(_currentFolder);
        var target = string.IsNullOrEmpty(parent)
            ? Path.GetFileName(CollectionPath)
            : KryptonPaletteFile.ToDisplayPath(parent);
        var item = new ListViewItem(_strings.ParentItem)
        {
            Tag = new ThemeRow(ThemeRowKind.Parent, parent),
            ImageIndex = imageIndex,
            ToolTipText = string.Format(_strings.ParentTooltipFormat, target)
        };
        item.SubItems.Add(string.IsNullOrEmpty(parent) ? string.Empty : KryptonPaletteFile.ToDisplayPath(parent));
        return item;
    }

    private ListViewItem CreateFolderItem(string segment, int imageIndex)
    {
        var full = KryptonPaletteFile.CombineCollectionThemePath(_currentFolder, segment);
        var item = new ListViewItem(segment)
        {
            Tag = new ThemeRow(ThemeRowKind.Folder, full),
            ImageIndex = imageIndex,
            ToolTipText = KryptonPaletteFile.ToDisplayPath(full)
        };
        item.SubItems.Add(string.Empty);
        return item;
    }

    private static ListViewItem CreateFileItem(string themeName)
    {
        var normalised = KryptonPaletteFile.NormalizeCollectionThemeName(themeName);
        var slash = normalised.LastIndexOf(KryptonPaletteFile.CollectionPathSeparator);
        var theme = slash < 0
            ? (string.IsNullOrEmpty(normalised) ? themeName : normalised)
            : normalised.Substring(slash + 1);
        var item = new ListViewItem(string.IsNullOrEmpty(theme) ? themeName : theme)
        {
            Tag = new ThemeRow(ThemeRowKind.File, themeName),
            ToolTipText = string.IsNullOrEmpty(normalised)
                ? themeName
                : KryptonPaletteFile.ToDisplayPath(normalised)
        };
        item.SubItems.Add(string.Empty);
        return item;
    }

    private int AddThemeIcons(Image? preview)
    {
        var index = imageListLarge.Images.Count;
        using (var large = KryptonPaletteFile.CreateThemeIcon(preview, imageListLarge.ImageSize))
        using (var small = KryptonPaletteFile.CreateThemeIcon(preview, imageListSmall.ImageSize))
        {
            imageListLarge.Images.Add(large);
            imageListSmall.Images.Add(small);
            _ = imageListLarge.Handle;
            _ = imageListSmall.Handle;
        }

        return index;
    }

    private static string InitialDirectory(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return string.Empty;
        }

        var directory = Path.GetDirectoryName(path);
        if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory))
        {
            return string.Empty;
        }

        return directory;
    }

    private void SetStatus(string text)
    {
        klblStatus.Text = text;
    }

    private void SetBrowseStatus(string detail)
    {
        if (string.IsNullOrEmpty(_currentFolder))
        {
            SetStatus(detail);
            return;
        }

        SetStatus(string.Format(_strings.OpenFolderStatusFormat, KryptonPaletteFile.ToDisplayPath(_currentFolder), detail));
    }

    private void SyncFolderWithCollection()
    {
        var path = CollectionPath;
        if (string.Equals(path, _trackedCollectionPath, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        _currentFolder = string.Empty;
        _trackedCollectionPath = path;
    }

    private int AddNavigationIcon(bool up)
    {
        var index = imageListLarge.Images.Count;
        using (var large = DrawNavigationIcon(up, imageListLarge.ImageSize))
        using (var small = DrawNavigationIcon(up, imageListSmall.ImageSize))
        {
            imageListLarge.Images.Add(large);
            imageListSmall.Images.Add(small);
            _ = imageListLarge.Handle;
            _ = imageListSmall.Handle;
        }

        return index;
    }

    private static Bitmap DrawNavigationIcon(bool up, Size size)
    {
        var bitmap = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppArgb);
        using (var graphics = Graphics.FromImage(bitmap))
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.Clear(Color.Transparent);
            if (up)
            {
                DrawUpArrow(graphics, size);
            }
            else
            {
                DrawFolder(graphics, size);
            }
        }

        return bitmap;
    }

    private static void DrawFolder(Graphics graphics, Size size)
    {
        var left = Math.Max(1, size.Width / 10);
        var top = Math.Max(1, size.Height / 6);
        var tabWidth = Math.Max(2, size.Width / 3);
        var tabHeight = Math.Max(2, size.Height / 6);
        var bodyTop = top + tabHeight;
        var bodyWidth = Math.Max(2, size.Width - (left * 2));
        var bodyHeight = Math.Max(2, size.Height - bodyTop - top);
        var tab = new Rectangle(left, top, tabWidth, tabHeight);
        var body = new Rectangle(left, bodyTop, bodyWidth, bodyHeight);
        using (var brush = new SolidBrush(Color.FromArgb(232, 176, 64)))
        using (var edge = new Pen(Color.FromArgb(168, 112, 24)))
        {
            graphics.FillRectangle(brush, tab);
            graphics.DrawRectangle(edge, tab);
            graphics.FillRectangle(brush, body);
            graphics.DrawRectangle(edge, body);
        }
    }

    private static void DrawUpArrow(Graphics graphics, Size size)
    {
        var mid = size.Width / 2;
        var head = Math.Max(2, size.Width / 5);
        var shaft = Math.Max(1, size.Width / 8);
        var top = Math.Max(1, size.Height / 6);
        var neck = size.Height / 2;
        var bottom = size.Height - Math.Max(1, size.Height / 5);
        var points = new[]
        {
            new Point(mid, top),
            new Point(mid + head, neck),
            new Point(mid + shaft, neck),
            new Point(mid + shaft, bottom),
            new Point(mid - shaft, bottom),
            new Point(mid - shaft, neck),
            new Point(mid - head, neck)
        };
        using (var brush = new SolidBrush(Color.FromArgb(30, 110, 190)))
        {
            graphics.FillPolygon(brush, points);
        }
    }

    private static string ParentFolder(string folder)
    {
        var normalised = KryptonPaletteFile.NormalizeCollectionThemeName(folder);
        var slash = normalised.LastIndexOf(KryptonPaletteFile.CollectionPathSeparator);
        return slash < 0 ? string.Empty : normalised.Substring(0, slash);
    }

    private static string NearestExistingFolder(string[] names, string folder)
    {
        var current = KryptonPaletteFile.NormalizeCollectionThemeName(folder);
        while (!string.IsNullOrEmpty(current) && !FolderContains(names, current))
        {
            current = ParentFolder(current);
        }

        return current;
    }

    private static bool FolderContains(string[] names, string folder)
    {
        var prefix = KryptonPaletteFile.NormalizeCollectionThemeName(folder) + KryptonPaletteFile.CollectionPathSeparator;
        for (var i = 0; i < names.Length; i++)
        {
            if (KryptonPaletteFile.NormalizeCollectionThemeName(names[i]).StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private static string? RelativeChild(string key, string folder)
    {
        var normalised = KryptonPaletteFile.NormalizeCollectionThemeName(key);
        var current = KryptonPaletteFile.NormalizeCollectionThemeName(folder);
        if (string.IsNullOrEmpty(current))
        {
            return normalised;
        }

        var prefix = current + KryptonPaletteFile.CollectionPathSeparator;
        if (!normalised.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return normalised.Substring(prefix.Length);
    }

    private static bool ContainsFolder(List<string> folders, string segment)
    {
        for (var i = 0; i < folders.Count; i++)
        {
            if (string.Equals(folders[i], segment, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsDirectFile(string key, string folder)
    {
        var relative = RelativeChild(key, folder);
        return relative != null && relative.IndexOf(KryptonPaletteFile.CollectionPathSeparator) < 0;
    }

    private static List<string> MergeFolderOrder(string[] all, string folder, IReadOnlyList<string> visibleOrder)
    {
        var merged = new List<string>(all.Length);
        var next = 0;
        for (var i = 0; i < all.Length; i++)
        {
            if (IsDirectFile(all[i], folder) && next < visibleOrder.Count)
            {
                merged.Add(visibleOrder[next]);
                next++;
            }
            else
            {
                merged.Add(all[i]);
            }
        }

        return merged;
    }

    private void ShowError(Exception ex, string title)
    {
        KryptonMessageBox.Show(this, ex.Message, title,
            KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error);
        SetStatus(ex.Message);
    }
}
