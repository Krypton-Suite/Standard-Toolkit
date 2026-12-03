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
/// A version 2 directory archive lists the stored files. <see cref="ThemeEditRequested"/> asks the host to open the selected theme.
/// </summary>
[ToolboxItem(false)]
internal partial class VisualKryptonThemeCollectionEditorForm : KryptonForm
{
    private const string ReorderFormat = @"Krypton.ThemeCollectionReorder";

    private readonly KryptonThemeCollectionEditorStrings _strings;
    private bool _refreshing;
    private bool _droppedInside;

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
    /// Gets the selected theme name or stored path.
    /// </summary>
    internal string? SelectedKey => SelectedThemeName();

    /// <summary>
    /// Gets the listed theme names or stored paths.
    /// </summary>
    internal string[] ItemKeys()
    {
        var keys = new string[klvThemes.Items.Count];
        for (var i = 0; i < keys.Length; i++)
        {
            keys[i] = ItemKey(klvThemes.Items[i]);
        }

        return keys;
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
        EditSelectedTheme();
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
            return KryptonThemeCollectionOperations.AddFile(collectionPath, sourcePath, this, _strings);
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
            var selectedName = SelectedThemeName();
            imageListLarge.Images.Clear();
            imageListSmall.Images.Clear();
            klvThemes.Items.Clear();

            var path = CollectionPath;
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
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

                try
                {
                    var badgeIndex = -1;
                    for (var i = 0; i < names.Length; i++)
                    {
                        var preview = i < thumbs.Length ? thumbs[i] : null;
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

                        var item = CreateThemeItem(names[i]);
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
                        var itemName = klvThemes.Items[i].Tag as string;
                        if (string.Equals(itemName, selectedName, StringComparison.OrdinalIgnoreCase))
                        {
                            klvThemes.Items[i].Selected = true;
                            klvThemes.Items[i].Focused = true;
                            restored = true;
                            break;
                        }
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
                if (archive)
                {
                    SetStatus(string.Format(_strings.ArchiveFileCountFormat, names.Length));
                }
                else
                {
                    var kind = KryptonPaletteFile.IsCollection(path) ? _strings.CollectionKindCollection : _strings.CollectionKindSingle;
                    SetStatus(string.Format(_strings.ThemeCountFormat, names.Length, kind));
                }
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

        var key = ItemKey(item);
        if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(CollectionPath) || !File.Exists(CollectionPath))
        {
            return;
        }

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
            if (!string.IsNullOrWhiteSpace(sourceKey))
            {
                ReorderTo(sourceKey!, DropIndex(e));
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
            var sourceIndex = IndexOfKey(sourceKey);
            var dropIndex = DropIndex(e);
            if (sourceIndex < 0 || klvThemes.Items.Count < 2 || IsSameSlot(sourceIndex, dropIndex, klvThemes.Items.Count))
            {
                e.Effect = DragDropEffects.None;
                return;
            }

            e.Effect = DragDropEffects.Move;
            SetStatus(MoveStatus(sourceKey!, sourceIndex, dropIndex));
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

    private void ReorderTo(string sourceKey, int dropIndex)
    {
        var path = CollectionPath;
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path) || klvThemes.Items.Count < 2)
        {
            return;
        }

        var keys = new List<string>(klvThemes.Items.Count);
        var sourceIndex = -1;
        for (var i = 0; i < klvThemes.Items.Count; i++)
        {
            var key = ItemKey(klvThemes.Items[i]);
            if (string.Equals(key, sourceKey, StringComparison.OrdinalIgnoreCase))
            {
                sourceIndex = i;
            }

            keys.Add(key);
        }

        if (sourceIndex < 0 || IsSameSlot(sourceIndex, dropIndex, keys.Count))
        {
            return;
        }

        var insertAt = dropIndex > sourceIndex ? dropIndex - 1 : dropIndex;
        if (insertAt < 0)
        {
            insertAt = 0;
        }

        if (insertAt > keys.Count - 1)
        {
            insertAt = keys.Count - 1;
        }

        var moving = keys[sourceIndex];
        keys.RemoveAt(sourceIndex);
        keys.Insert(insertAt, moving);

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

    private string MoveStatus(string sourceKey, int sourceIndex, int dropIndex)
    {
        var insertAt = dropIndex > sourceIndex ? dropIndex - 1 : dropIndex;
        var neighborIndex = insertAt < sourceIndex ? insertAt : insertAt + 1;
        if (neighborIndex < 0 || neighborIndex >= klvThemes.Items.Count)
        {
            return string.Format(_strings.MoveToEndFormat, sourceKey);
        }

        return string.Format(_strings.MoveBeforeFormat, sourceKey, ItemKey(klvThemes.Items[neighborIndex]));
    }

    private static bool IsSameSlot(int sourceIndex, int dropIndex, int count)
    {
        if (dropIndex < 0)
        {
            dropIndex = 0;
        }

        if (dropIndex > count)
        {
            dropIndex = count;
        }

        var insertAt = dropIndex > sourceIndex ? dropIndex - 1 : dropIndex;
        return insertAt == sourceIndex;
    }

    private int IndexOfKey(string? key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return -1;
        }

        for (var i = 0; i < klvThemes.Items.Count; i++)
        {
            if (string.Equals(ItemKey(klvThemes.Items[i]), key, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return -1;
    }

    private static string ItemKey(ListViewItem item) => item.Tag as string ?? item.Text;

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
        var hasSelection = !string.IsNullOrWhiteSpace(SelectedThemeName());
        kbtnEdit.Enabled = hasSelection;
        kbtnRemove.Enabled = hasSelection && klvThemes.Items.Count > 1;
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
        if (klvThemes.SelectedItems.Count == 0)
        {
            return null;
        }

        var selected = klvThemes.SelectedItems[0];
        return selected.Tag as string ?? selected.Text;
    }

    private static ListViewItem CreateThemeItem(string themeName)
    {
        var normalised = KryptonPaletteFile.NormalizeCollectionThemeName(themeName);
        var slash = normalised.LastIndexOf(KryptonPaletteFile.CollectionPathSeparator);
        string theme;
        string folder;
        if (slash <= 0)
        {
            theme = string.IsNullOrEmpty(normalised) ? themeName : normalised;
            folder = string.Empty;
        }
        else
        {
            folder = KryptonPaletteFile.ToDisplayPath(normalised.Substring(0, slash));
            theme = normalised.Substring(slash + 1);
        }

        var item = new ListViewItem(theme)
        {
            Tag = themeName,
            ToolTipText = string.IsNullOrEmpty(normalised)
                ? themeName
                : KryptonPaletteFile.ToDisplayPath(normalised)
        };
        item.SubItems.Add(folder);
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

    private void ShowError(Exception ex, string title)
    {
        KryptonMessageBox.Show(this, ex.Message, title,
            KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error);
        SetStatus(ex.Message);
    }
}
