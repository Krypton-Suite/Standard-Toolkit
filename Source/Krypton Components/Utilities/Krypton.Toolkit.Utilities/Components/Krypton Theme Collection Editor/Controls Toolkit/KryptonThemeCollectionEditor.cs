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
/// Toolbox component that shows <see cref="VisualKryptonThemeCollectionEditorForm"/> and edits a <c>.ktheme</c> collection.
/// Set <see cref="CollectionPath"/>, then call <see cref="Show(IWin32Window?)"/> or <see cref="ShowDialog(IWin32Window?)"/>.
/// </summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(KryptonListBox), "ToolboxBitmaps.KryptonListBox.bmp")]
[DesignerCategory(@"code")]
[DefaultProperty(nameof(CollectionPath))]
[Description(@"Manage a .ktheme collection: add, remove, rename, extract, and reorder themes.")]
public class KryptonThemeCollectionEditor : Component
{
    private string _collectionPath = string.Empty;
    private VisualKryptonThemeCollectionEditorForm? _form;
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonThemeCollectionEditor"/> class.
    /// </summary>
    public KryptonThemeCollectionEditor()
    {
        Strings = new KryptonThemeCollectionEditorStrings();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonThemeCollectionEditor"/> class.
    /// </summary>
    /// <param name="container">The container that owns this component.</param>
    public KryptonThemeCollectionEditor(IContainer container)
        : this()
    {
        ThrowHelper.ThrowIfNull(container);
        container.Add(this);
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
    /// Raised when the modeless editor window closes.
    /// </summary>
    public event EventHandler? Closed;

    /// <summary>
    /// Collection file shown when the editor opens. May be empty so the user can browse or create one.
    /// </summary>
    [Category(@"Data")]
    [DefaultValue(@"")]
    [Description(@"Path of the .ktheme collection to edit.")]
    public string CollectionPath
    {
        get => OpenForm?.CollectionPath ?? _collectionPath;
        set
        {
            _collectionPath = value ?? string.Empty;
            OpenForm?.ShowCollection(_collectionPath);
        }
    }

    /// <summary>
    /// Gets or sets the collection display name. The set writes the archive or kind-2 header and refreshes an open window.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string CollectionName
    {
        get
        {
            var form = OpenForm;
            if (form != null)
            {
                return form.NameText;
            }

            var path = _collectionPath;
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                return string.Empty;
            }

            var name = KryptonPaletteFile.GetCollectionName(path);
            return string.IsNullOrWhiteSpace(name) ? Path.GetFileNameWithoutExtension(path) : name;
        }
        set => KryptonThemeCollectionOperations.SetName(CollectionPath, value ?? string.Empty, OpenForm);
    }

    /// <summary>
    /// Gets the selected theme name or stored relative path. Empty when the window is closed or nothing is selected.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? SelectedItem => OpenForm?.SelectedKey;

    /// <summary>
    /// Gets the theme names or stored paths in list order. Empty when the window is closed.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IReadOnlyList<string> Items => OpenForm?.ItemKeys() ?? Array.Empty<string>();

    /// <summary>
    /// Gets whether this component has been disposed.
    /// </summary>
    [Browsable(false)]
    [DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsDisposed => _disposed;

    /// <summary>
    /// Gets the localisable strings used by the editor window.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Localizable strings used by the theme collection editor.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    [Localizable(true)]
    public KryptonThemeCollectionEditorStrings Strings { get; }

    private bool ShouldSerializeStrings() => !Strings.IsDefault;

    private void ResetStrings() => Strings.Reset();

    /// <summary>
    /// Shows the editor without an owner window. The window stays open and is reused.
    /// </summary>
    public void Show() => Show(null);

    /// <summary>
    /// Shows the editor owned by <paramref name="owner"/>. The window stays open and is reused.
    /// </summary>
    /// <param name="owner">Owner window, or <c>null</c>.</param>
    public void Show(IWin32Window? owner)
    {
        var form = EnsureForm();
        form.ShowCollection(CollectionPath);
        if (!form.Visible)
        {
            if (owner is null)
            {
                form.Show();
            }
            else
            {
                form.Show(owner);
            }
        }

        form.BringToFront();
    }

    /// <summary>
    /// Shows the editor as a modal dialog without an owner window. The dialog is disposed when it closes.
    /// </summary>
    /// <returns>The dialog result.</returns>
    public DialogResult ShowDialog() => ShowDialog(null);

    /// <summary>
    /// Shows the editor as a modal dialog owned by <paramref name="owner"/>. The dialog is disposed when it closes.
    /// </summary>
    /// <param name="owner">Owner window, or <c>null</c>.</param>
    /// <returns>The dialog result.</returns>
    public DialogResult ShowDialog(IWin32Window? owner)
    {
        using var form = CreateForm(modeless: false);
        form.ShowCollection(_collectionPath);
        var result = owner is null ? form.ShowDialog() : form.ShowDialog(owner);
        _collectionPath = form.CollectionPath;
        return result;
    }

    /// <summary>
    /// Shows a modeless editor. The component is disposed when the window closes.
    /// </summary>
    /// <param name="owner">Owner window, or <c>null</c>.</param>
    /// <param name="collectionPath">Existing or new <c>.ktheme</c> path. May be empty.</param>
    public static void Show(IWin32Window? owner, string? collectionPath)
    {
        var editor = new KryptonThemeCollectionEditor();
        if (!string.IsNullOrWhiteSpace(collectionPath))
        {
            editor.CollectionPath = collectionPath!;
        }

        editor.Closed += (_, _) => editor.Dispose();
        editor.Show(owner);
    }

    /// <summary>
    /// Shows the editor as a modal dialog.
    /// </summary>
    /// <param name="owner">Owner window, or <c>null</c>.</param>
    /// <param name="collectionPath">Existing or new <c>.ktheme</c> path. May be empty.</param>
    /// <returns>The dialog result.</returns>
    public static DialogResult ShowDialog(IWin32Window? owner, string? collectionPath)
    {
        using var editor = new KryptonThemeCollectionEditor();
        if (!string.IsNullOrWhiteSpace(collectionPath))
        {
            editor.CollectionPath = collectionPath!;
        }

        return editor.ShowDialog(owner);
    }

    /// <summary>
    /// Shows <paramref name="path"/> in an open window. Does not create the window.
    /// </summary>
    /// <param name="path">Existing or new <c>.ktheme</c> path. May be empty.</param>
    public void ShowCollection(string? path)
    {
        if (!string.IsNullOrWhiteSpace(path))
        {
            _collectionPath = path!;
        }

        OpenForm?.ShowCollection(_collectionPath);
    }

    /// <summary>
    /// Adds one palette file to <see cref="CollectionPath"/>. A duplicate prompts when a window is open.
    /// </summary>
    /// <param name="sourcePath">Palette file to add.</param>
    /// <returns><see langword="true"/> when the file was added or replaced.</returns>
    public bool AddFile(string sourcePath)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(sourcePath);
        var added = KryptonThemeCollectionOperations.AddFile(RequirePath(), sourcePath, OpenForm, Strings);
        OpenForm?.Reload();
        return added;
    }

    /// <summary>
    /// Removes one theme or stored file. The last remaining item cannot be removed.
    /// </summary>
    /// <param name="key">Theme name, or the stored relative path of an archive file.</param>
    public void Remove(string key)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(key);
        var path = RequirePath();
        KryptonThemeCollectionOperations.Remove(path, key);
        ThemeRemoved?.Invoke(this, new KryptonThemeCollectionRemovedEventArgs(path, key));
        OpenForm?.Reload();
    }

    /// <summary>
    /// Extracts the collection into <paramref name="destinationDirectory"/>.
    /// </summary>
    /// <param name="destinationDirectory">Folder that receives the files.</param>
    /// <returns>The destination directory.</returns>
    public string Extract(string destinationDirectory)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(destinationDirectory);
        var destination = KryptonThemeCollectionOperations.Extract(RequirePath(), destinationDirectory);
        OpenForm?.Reload();
        return destination;
    }

    /// <summary>
    /// Rewrites the collection in <paramref name="keys"/> order. An archive keeps each file’s bytes.
    /// </summary>
    /// <param name="keys">Every theme name or stored path exactly once.</param>
    public void Reorder(IReadOnlyList<string> keys)
    {
        ThrowHelper.ThrowIfNull(keys);
        KryptonThemeCollectionOperations.Reorder(RequirePath(), keys);
        OpenForm?.Reload();
    }

    /// <summary>
    /// Reloads an open window from disk.
    /// </summary>
    public void Refresh() => OpenForm?.Reload();

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (_disposed)
        {
            base.Dispose(disposing);
            return;
        }

        _disposed = true;
        if (disposing)
        {
            var form = _form;
            _form = null;
            if (form != null && !form.IsDisposed)
            {
                form.Close();
            }
        }

        base.Dispose(disposing);
    }

    private string RequirePath()
    {
        var path = CollectionPath;
        if (string.IsNullOrWhiteSpace(path))
        {
            ThrowHelper.ThrowInvalidOperationException(Strings.ChooseCollectionFirst);
        }

        return path;
    }

    private VisualKryptonThemeCollectionEditorForm? OpenForm =>
        _form != null && !_form.IsDisposed ? _form : null;

    private VisualKryptonThemeCollectionEditorForm EnsureForm()
    {
        var form = OpenForm;
        if (form != null)
        {
            return form;
        }

        _form = CreateForm(modeless: true);
        return _form;
    }

    private VisualKryptonThemeCollectionEditorForm CreateForm(bool modeless)
    {
        var form = new VisualKryptonThemeCollectionEditorForm(Strings);
        form.ThemeEditRequested += (_, args) => ThemeEditRequested?.Invoke(this, args);
        form.ThemeRemoved += (_, args) => ThemeRemoved?.Invoke(this, args);
        if (modeless)
        {
            form.FormClosed += (_, _) =>
            {
                _collectionPath = form.IsDisposed ? _collectionPath : form.CollectionPath;
                if (ReferenceEquals(_form, form))
                {
                    _form = null;
                }

                Closed?.Invoke(this, EventArgs.Empty);
            };
        }

        return form;
    }
}

/// <summary>
/// File operations shared by <see cref="KryptonThemeCollectionEditor"/> and its window.
/// </summary>
internal static class KryptonThemeCollectionOperations
{
    internal static bool AddFile(string collectionPath, string sourcePath, IWin32Window? owner, KryptonThemeCollectionEditorStrings strings)
    {
        if (KryptonPaletteFile.IsDirectoryArchive(collectionPath))
        {
            return AddArchive(collectionPath, sourcePath, owner, strings);
        }

        try
        {
            KryptonPaletteFile.AddToCollection(collectionPath, sourcePath, themeName: null, replaceExisting: false);
            return true;
        }
        catch (ArgumentException ex) when (IsDuplicate(ex))
        {
            if (!Confirm(owner, ex.Message + Environment.NewLine + Environment.NewLine + strings.ReplaceExistingTheme, strings.DuplicateThemeTitle))
            {
                return false;
            }

            KryptonPaletteFile.AddToCollection(collectionPath, sourcePath, themeName: null, replaceExisting: true);
            return true;
        }
    }

    internal static void Remove(string collectionPath, string key)
    {
        if (KryptonPaletteFile.IsDirectoryArchive(collectionPath))
        {
            KryptonPaletteFile.RemoveFromDirectoryArchive(collectionPath, key);
            return;
        }

        KryptonPaletteFile.RemoveFromCollection(collectionPath, key);
    }

    internal static string Extract(string collectionPath, string destinationDirectory) =>
        KryptonPaletteFile.ExportCollectionToDirectory(collectionPath, destinationDirectory);

    internal static void Reorder(string collectionPath, IReadOnlyList<string> keys)
    {
        if (KryptonPaletteFile.IsDirectoryArchive(collectionPath))
        {
            KryptonPaletteFile.ReorderDirectoryArchive(collectionPath, keys);
            return;
        }

        KryptonPaletteFile.ReorderCollection(collectionPath, keys);
    }

    internal static void SetName(string collectionPath, string name, VisualKryptonThemeCollectionEditorForm? form)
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

    private static bool AddArchive(string archivePath, string sourcePath, IWin32Window? owner, KryptonThemeCollectionEditorStrings strings)
    {
        var relativePath = Path.GetFileName(sourcePath);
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
