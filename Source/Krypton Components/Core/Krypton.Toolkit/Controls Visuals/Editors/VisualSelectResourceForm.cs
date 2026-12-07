#region BSD License
/*
 *
 * New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 * Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Krypton-themed Select Resource dialog for choosing an <see cref="Image"/>.
/// </summary>
internal partial class VisualSelectResourceForm : KryptonForm
{
    #region Types
    private enum ResourceSource
    {
        Local,
        Project,
        Import
    }

    private sealed class ResourceEntry : IContentValues
    {
        private const int ThumbnailEdge = 32;

        private Image? _thumbnail;
        private bool _thumbnailReleased;
        private bool _imageReleased;

        public ResourceEntry(string name, Image? image)
        {
            Name = name;
            Image = image;
        }

        public string Name { get; }

        public Image? Image { get; }

        public override string ToString() => Name;

        /// <summary>
        /// Releases the list thumbnail. The full image is left for the caller to keep or release.
        /// </summary>
        public void ReleaseThumbnail()
        {
            _thumbnailReleased = true;
            if (_thumbnail is null)
            {
                return;
            }

            _thumbnail.Dispose();
            _thumbnail = null;
        }

        /// <summary>
        /// Releases a copied image that the dialog owns. The original property value and the image
        /// returned to the caller are left alone. Safe to call more than once for the same entry.
        /// </summary>
        public void ReleaseOwnedImage(Image? keep, Image? original)
        {
            ReleaseThumbnail();
            if (_imageReleased
                || Image is null
                || ReferenceEquals(Image, keep)
                || ReferenceEquals(Image, original))
            {
                return;
            }

            _imageReleased = true;
            Image.Dispose();
        }

        /// <inheritdoc />
        public Image? GetImage(PaletteState state)
        {
            if (_thumbnailReleased || Image is null)
            {
                return null;
            }

            if (_thumbnail is not null)
            {
                return _thumbnail;
            }

            // A small copy keeps a large project bitmap from becoming the list row height.
            var thumbnail = new Bitmap(ThumbnailEdge, ThumbnailEdge);
            try
            {
                using var graphics = Graphics.FromImage(thumbnail);
                graphics.Clear(Color.Transparent);
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.DrawImage(Image, new Rectangle(0, 0, ThumbnailEdge, ThumbnailEdge));
                _thumbnail = thumbnail;
                return _thumbnail;
            }
            catch (Exception)
            {
                thumbnail.Dispose();
                return null;
            }
        }

        /// <inheritdoc />
        public Color GetImageTransparentColor(PaletteState state) => SharedStaticVariables.EMPTY_COLOR;

        /// <inheritdoc />
        public string GetShortText() => Name;

        /// <inheritdoc />
        public string GetLongText() => string.Empty;

        /// <inheritdoc />
        public Image? GetOverlayImage(PaletteState state) => null;

        /// <inheritdoc />
        public Color GetOverlayImageTransparentColor(PaletteState state) => SharedStaticVariables.EMPTY_COLOR;

        /// <inheritdoc />
        public OverlayImagePosition GetOverlayImagePosition(PaletteState state) => OverlayImagePosition.TopRight;

        /// <inheritdoc />
        public OverlayImageScaleMode GetOverlayImageScaleMode(PaletteState state) => OverlayImageScaleMode.None;

        /// <inheritdoc />
        public float GetOverlayImageScaleFactor(PaletteState state) => 0.5f;

        /// <inheritdoc />
        public Size GetOverlayImageFixedSize(PaletteState state) => new Size(ThumbnailEdge, ThumbnailEdge);
    }
    #endregion

    #region Instance Fields
    private readonly ITypeDescriptorContext? _context;
    private readonly List<ResourceEntry> _projectEntries = new List<ResourceEntry>();
    private readonly List<ResourceEntry> _localEntries = new List<ResourceEntry>();
    private Image? _selectedImage;
    private Image? _importedImage;
    private string? _importedPath;
    private readonly Image? _originalImage;
    private ResourceSource _source = ResourceSource.Local;
    private bool _updating;
    private bool _entriesLoaded;
    #endregion

    #region Identity
    /// <summary>
    /// Initialize a new instance of the <see cref="VisualSelectResourceForm"/> class for the WinForms designer.
    /// </summary>
    public VisualSelectResourceForm()
    {
        SetInheritedControlOverride();
        InitializeComponent();
        ConfigureDesignerChrome();
    }

    /// <summary>
    /// Initialize a new instance of the <see cref="VisualSelectResourceForm"/> class.
    /// </summary>
    /// <param name="context">Designer context.</param>
    /// <param name="currentImage">Current property value.</param>
    public VisualSelectResourceForm(ITypeDescriptorContext context, Image? currentImage)
    {
        SetInheritedControlOverride();
        _context = context;
        _originalImage = currentImage;
        _selectedImage = currentImage;

        InitializeComponent();
        ConfigureDesignerChrome();

        Text = @"Select Resource";
        ControlBox = false;
        FormBorderStyle = FormBorderStyle.Sizable;
        MinimizeBox = false;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = KryptonDesignerEditorDpi.Scale(this, new Size(520, 420));
        MinimumSize = KryptonDesignerEditorDpi.Scale(this, new Size(460, 360));
        KryptonDialogLayout.EnableResizable(this);

        EnsureEntriesLoaded();
        _source = _projectEntries.Count > 0 ? ResourceSource.Project : ResourceSource.Local;
        _updating = true;
        if (_source == ResourceSource.Project)
        {
            _radioProject.Checked = true;
        }
        else
        {
            _radioLocal.Checked = true;
        }

        _updating = false;
        ApplySource();
        UpdatePreview();
    }

    /// <inheritdoc />
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        // Keep the image the caller will read after ShowDialog. Release every other copy.
        var keep = DialogResult == DialogResult.OK ? _selectedImage : null;
        ReleaseEntries(_projectEntries, keep);
        ReleaseEntries(_localEntries, keep);
        ReleaseListedEntries(keep);
        base.OnFormClosed(e);
    }
    #endregion

    #region Public
    /// <summary>
    /// Gets the image selected by the user.
    /// </summary>
    public Image? SelectedImage => _selectedImage;
    #endregion

    #region Implementation
    private void ConfigureDesignerChrome()
    {
        InternalDesignerEditorFormChrome.Apply(this, kpnlContent, kpnlButtonBar);
        kpnlButtonBar.OkButton.Values.Text = KryptonManager.Strings.GeneralStrings.OK;
        kpnlButtonBar.CancelButton.Values.Text = KryptonManager.Strings.GeneralStrings.Cancel;
    }

    private KryptonRadioButton CreateRadio(string text, ResourceSource source)
    {
        var radio = new KryptonRadioButton
        {
            AutoSize = true,
            Values = { Text = text }
        };
        radio.CheckedChanged += (_, _) =>
        {
            if (!_updating && radio.Checked)
            {
                _source = source;
                ApplySource();
            }
        };
        return radio;
    }

    private void ApplySource()
    {
        switch (_source)
        {
            case ResourceSource.Project:
                _buttonImport.Enabled = false;
                PopulateProjectEntries();
                break;
            case ResourceSource.Import:
                _buttonImport.Enabled = true;
                PopulateImportEntries();
                break;
            default:
                _buttonImport.Enabled = true;
                PopulateLocalEntries();
                break;
        }

        UpdatePreview();
    }

    private void PopulateLocalEntries()
    {
        EnsureEntriesLoaded();
        _resourceList.Items.Clear();
        _resourceList.Items.Add(new ResourceEntry(@"(none)", null));
        if (_originalImage is not null)
        {
            _resourceList.Items.Add(new ResourceEntry(@"(current)", _originalImage));
        }

        if (_importedImage is not null)
        {
            _resourceList.Items.Add(new ResourceEntry(@"(imported)", _importedImage));
        }

        foreach (var entry in _localEntries)
        {
            _resourceList.Items.Add(entry);
        }

        SelectEntryMatching(_selectedImage);
    }

    private void PopulateProjectEntries()
    {
        EnsureEntriesLoaded();
        _resourceList.Items.Clear();
        _resourceList.Items.Add(new ResourceEntry(@"(none)", null));

        foreach (var entry in _projectEntries)
        {
            _resourceList.Items.Add(entry);
        }

        if (_resourceList.Items.Count == 1)
        {
            _resourceList.Items.Add(new ResourceEntry(@"(no project images found)", null));
        }

        SelectEntryMatching(_selectedImage);
    }

    private void PopulateImportEntries()
    {
        _resourceList.Items.Clear();
        _resourceList.Items.Add(new ResourceEntry(@"(none)", null));
        if (_importedImage is not null)
        {
            var name = string.IsNullOrWhiteSpace(_importedPath)
                ? @"imported"
                : Path.GetFileName(_importedPath);
            _resourceList.Items.Add(new ResourceEntry(name, _importedImage));
            _resourceList.SelectedIndex = 1;
            _selectedImage = _importedImage;
        }
        else
        {
            _resourceList.SelectedIndex = 0;
            _selectedImage = null;
        }
    }

    private void SelectEntryMatching(Image? image)
    {
        if (image is null)
        {
            _resourceList.SelectedIndex = _resourceList.Items.Count > 0 ? 0 : -1;
            return;
        }

        for (var i = 0; i < _resourceList.Items.Count; i++)
        {
            if (_resourceList.Items[i] is ResourceEntry entry && ReferenceEquals(entry.Image, image))
            {
                _resourceList.SelectedIndex = i;
                return;
            }
        }

        // Fall back to current/original entry when present.
        for (var i = 0; i < _resourceList.Items.Count; i++)
        {
            if (_resourceList.Items[i] is ResourceEntry { Name: @"(current)" or @"(imported)" })
            {
                _resourceList.SelectedIndex = i;
                return;
            }
        }

        if (_resourceList.Items.Count > 0)
        {
            _resourceList.SelectedIndex = 0;
        }
    }

    private void OnResourceSelected()
    {
        if (_resourceList.SelectedItem is ResourceEntry entry)
        {
            _selectedImage = entry.Image;
            UpdatePreview();
        }
    }

    private void ResourceList_SelectedIndexChanged(object? sender, EventArgs e) => OnResourceSelected();

    private void ButtonImport_Click(object? sender, EventArgs e) => ImportImage();

    private void ButtonClear_Click(object? sender, EventArgs e) => ClearImage();

    private void UpdatePreview()
    {
        _preview.Image = _selectedImage;
        _previewLabel.Values.Text = _selectedImage is null
            ? @"Preview:"
            : $@"Preview: {_selectedImage.Width} × {_selectedImage.Height}";
    }

    /// <summary>
    /// Palette-backed preview. The image is centered and aspect-fit on the panel background.
    /// </summary>
    private sealed class ResourcePreviewPanel : KryptonPanel
    {
        private Image? _image;

        public ResourcePreviewPanel()
        {
            PanelBackStyle = PaletteBackStyle.PanelClient;
        }

        [Description(@"The image to preview.")]
        [Category(@"Appearance")]
        [DefaultValue(null)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Image? Image
        {
            get => _image;
            set
            {
                if (ReferenceEquals(_image, value))
                {
                    return;
                }

                _image = value;
                Invalidate();
            }
        }

        /// <inheritdoc />
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (_image is null || _image.Width <= 0 || _image.Height <= 0)
            {
                return;
            }

            var bounds = ClientRectangle;
            bounds.Inflate(-6, -6);
            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                return;
            }

            var scale = Math.Min(bounds.Width / (float)_image.Width, bounds.Height / (float)_image.Height);
            var drawWidth = Math.Max(1, (int)Math.Round(_image.Width * scale));
            var drawHeight = Math.Max(1, (int)Math.Round(_image.Height * scale));
            var destination = new Rectangle(
                bounds.X + ((bounds.Width - drawWidth) / 2),
                bounds.Y + ((bounds.Height - drawHeight) / 2),
                drawWidth,
                drawHeight);

            var state = e.Graphics.Save();
            try
            {
                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                e.Graphics.DrawImage(_image, destination);
            }
            catch (Exception)
            {
                // The selected image can be released while the panel is closing.
            }
            finally
            {
                e.Graphics.Restore(state);
            }
        }
    }

    private void ImportImage()
    {
        using var dialog = new KryptonOpenFileDialog
        {
            Title = @"Import Image",
            Filter = @"Image Files|*.bmp;*.gif;*.jpg;*.jpeg;*.png;*.ico;*.emf;*.wmf|All Files|*.*",
            Multiselect = false
        };

        if (dialog.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(dialog.FileName))
        {
            return;
        }

        try
        {
            using var stream = File.OpenRead(dialog.FileName);
            var buffer = new byte[stream.Length];
            _ = stream.Read(buffer, 0, buffer.Length);
            using var memory = new MemoryStream(buffer);
            var loaded = Image.FromStream(memory);
            _importedImage = (Image)loaded.Clone();
            _importedPath = dialog.FileName;
            _selectedImage = _importedImage;

            if (_source != ResourceSource.Import)
            {
                _updating = true;
                _radioImport.Checked = true;
                _source = ResourceSource.Import;
                _updating = false;
            }

            ApplySource();
        }
        catch (Exception ex)
        {
            KryptonMessageBox.Show(this,
                $@"Could not import image:{Environment.NewLine}{ex.Message}",
                @"Select Resource",
                KryptonMessageBoxButtons.OK,
                KryptonMessageBoxIcon.Error);
        }
    }

    private void ClearImage()
    {
        _selectedImage = null;
        _importedImage = null;
        _importedPath = null;
        UpdatePreview();
        if (_source == ResourceSource.Local)
        {
            PopulateLocalEntries();
        }
    }

    private void EnsureEntriesLoaded()
    {
        if (_entriesLoaded || _context is null)
        {
            _entriesLoaded = true;
            return;
        }

        _entriesLoaded = true;
        var rootTypeName = string.Empty;
        Assembly? rootAssembly = null;
        if (_context.GetService(typeof(IDesignerHost)) is IDesignerHost host
            && host.RootComponent?.GetType() is { } rootType)
        {
            rootTypeName = rootType.Name;
            rootAssembly = rootType.Assembly;
        }

        var seenProject = new HashSet<string>(StringComparer.Ordinal);
        var seenLocal = new HashSet<string>(StringComparer.Ordinal);
        CollectResxPaths(_context, rootTypeName, out var projectResxPaths, out var formResxPaths);

        // The project .resx on disk is the source Visual Studio uses. Reflection on the
        // design-time assembly often cannot see those images until a full rebuild.
        foreach (var path in projectResxPaths)
        {
            AppendResxImages(path, seenProject, _projectEntries);
        }

        AppendReflectedProjectImages(rootAssembly, seenProject, _projectEntries);

        AppendResourceServiceImages(_context, seenLocal, _localEntries);
        foreach (var path in formResxPaths)
        {
            AppendResxImages(path, seenLocal, _localEntries);
        }
    }

    private static void AppendReflectedProjectImages(Assembly? assembly,
                                                     HashSet<string> seen,
                                                     List<ResourceEntry> target)
    {
        if (assembly is null)
        {
            return;
        }

        var candidates = new List<Type>();
        try
        {
            foreach (var type in assembly.GetTypes())
            {
                if (type is { Name: @"Resources", Namespace: not null }
                    && type.Namespace.EndsWith(@".Properties", StringComparison.Ordinal))
                {
                    candidates.Add(type);
                }
            }
        }
        catch (ReflectionTypeLoadException)
        {
            // Ignore partially loaded designer project assemblies.
        }

        foreach (var resourcesType in candidates.Distinct())
        {
            PropertyInfo[] properties;
            try
            {
                properties = resourcesType.GetProperties(BindingFlags.Public | BindingFlags.Static);
            }
            catch (Exception)
            {
                continue;
            }

            foreach (var property in properties)
            {
                if (!typeof(Image).IsAssignableFrom(property.PropertyType)
                    && !typeof(Icon).IsAssignableFrom(property.PropertyType))
                {
                    continue;
                }

                if (!seen.Add(property.Name))
                {
                    continue;
                }

                object? raw = null;
                try
                {
                    raw = property.GetValue(null, null);
                }
                catch (Exception)
                {
                    // Skip resources that cannot be loaded at design time.
                }

                var image = CopyOwnedImage(raw);
                if (image is not null)
                {
                    target.Add(new ResourceEntry(property.Name, image));
                }
            }
        }
    }

    private static void AppendResourceServiceImages(IServiceProvider provider,
                                                    HashSet<string> seen,
                                                    List<ResourceEntry> target)
    {
        if (provider.GetService(typeof(IResourceService)) is not IResourceService resourceService)
        {
            return;
        }

        IResourceReader? reader = null;
        try
        {
            reader = resourceService.GetResourceReader(CultureInfo.InvariantCulture);
            if (reader is null)
            {
                return;
            }

            foreach (DictionaryEntry entry in reader)
            {
                if (entry.Key is not string name || !seen.Add(name))
                {
                    continue;
                }

                var image = CopyImage(entry.Value);
                if (image is not null)
                {
                    target.Add(new ResourceEntry(name, image));
                }
            }
        }
        catch (Exception)
        {
            // The form resx is not available outside the designer.
        }
        finally
        {
            reader?.Dispose();
        }
    }

    private static void CollectResxPaths(IServiceProvider provider,
                                         string rootTypeName,
                                         out List<string> projectResxPaths,
                                         out List<string> formResxPaths)
    {
        projectResxPaths = new List<string>();
        formResxPaths = new List<string>();
        var dte = TryGetEnvDte(provider);
        if (dte is null)
        {
            return;
        }

        var projectItemLists = new List<object>();
        if (TryGetProperty(dte, @"ActiveSolutionProjects") is Array activeProjects)
        {
            foreach (var project in activeProjects)
            {
                if (project is not null && TryGetProperty(project, @"ProjectItems") is { } items)
                {
                    projectItemLists.Add(items);
                }
            }
        }

        if (projectItemLists.Count == 0
            && TryGetProperty(dte, @"Solution") is { } solution
            && TryGetProperty(solution, @"Projects") is { } projects)
        {
            foreach (var project in EnumerateComItems(projects))
            {
                if (TryGetProperty(project, @"ProjectItems") is { } items)
                {
                    projectItemLists.Add(items);
                }
            }
        }

        foreach (var items in projectItemLists)
        {
            CollectResxPaths(items, rootTypeName, projectResxPaths, formResxPaths, 0);
        }

        if (formResxPaths.Count == 0 || projectResxPaths.Count <= 1)
        {
            return;
        }

        // Keep the Resources.resx that sits beside the form being designed.
        var formDirectory = Path.GetDirectoryName(formResxPaths[0]);
        var matched = new List<string>();
        foreach (var path in projectResxPaths)
        {
            var resourceDirectory = Path.GetDirectoryName(path);
            var resourceParent = resourceDirectory is null ? null : Path.GetDirectoryName(resourceDirectory);
            if (formDirectory is not null
                && (string.Equals(resourceParent, formDirectory, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(resourceDirectory, formDirectory, StringComparison.OrdinalIgnoreCase)))
            {
                matched.Add(path);
            }
        }

        if (matched.Count > 0)
        {
            projectResxPaths = matched;
        }
    }

    private static void CollectResxPaths(object projectItems,
                                         string rootTypeName,
                                         List<string> projectResxPaths,
                                         List<string> formResxPaths,
                                         int depth)
    {
        if (depth > 16)
        {
            return;
        }

        foreach (var item in EnumerateComItems(projectItems))
        {
            var path = TryGetProjectItemPath(item);
            if (path is { } resxPath
                && resxPath.EndsWith(@".resx", StringComparison.OrdinalIgnoreCase))
            {
                var fileName = Path.GetFileName(resxPath);
                if (string.Equals(fileName, @"Resources.resx", StringComparison.OrdinalIgnoreCase))
                {
                    projectResxPaths.Add(resxPath);
                }
                else if (rootTypeName.Length > 0
                         && string.Equals(fileName, rootTypeName + @".resx", StringComparison.OrdinalIgnoreCase))
                {
                    formResxPaths.Add(resxPath);
                }
            }

            if (TryGetProperty(item, @"ProjectItems") is { } children)
            {
                CollectResxPaths(children, rootTypeName, projectResxPaths, formResxPaths, depth + 1);
            }
        }
    }

    private static object? TryGetEnvDte(IServiceProvider provider)
    {
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            string? assemblyName;
            try
            {
                assemblyName = assembly.GetName().Name;
            }
            catch (Exception)
            {
                continue;
            }

            if (!string.Equals(assemblyName, @"EnvDTE", StringComparison.Ordinal))
            {
                continue;
            }

            var dteType = assembly.GetType(@"EnvDTE.DTE", throwOnError: false);
            if (dteType is null)
            {
                return null;
            }

            try
            {
                return provider.GetService(dteType);
            }
            catch (Exception)
            {
                return null;
            }
        }

        return null;
    }

    private static void AppendResxImages(string path, HashSet<string> seen, List<ResourceEntry> target)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            return;
        }

        var readerType = ResolveResxReaderType();
        if (readerType is null)
        {
            return;
        }

        object? reader = null;
        try
        {
            reader = Activator.CreateInstance(readerType, path);
            if (reader is null)
            {
                return;
            }

            readerType.GetProperty(@"UseResXDataNodes")?.SetValue(reader, false, null);
            if (reader is not IEnumerable entries)
            {
                return;
            }

            foreach (var entry in entries)
            {
                if (entry is not DictionaryEntry dictionary || dictionary.Key is not string name || !seen.Add(name))
                {
                    continue;
                }

                var image = CopyOwnedImage(dictionary.Value);
                if (image is not null)
                {
                    target.Add(new ResourceEntry(name, image));
                }
            }
        }
        catch (Exception)
        {
            // Skip a resx that cannot be read at design time.
        }
        finally
        {
            (reader as IDisposable)?.Dispose();
        }
    }

    private static Type? ResolveResxReaderType()
    {
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            string? assemblyName;
            try
            {
                assemblyName = assembly.GetName().Name;
            }
            catch (Exception)
            {
                continue;
            }

            if (!string.Equals(assemblyName, @"System.Windows.Forms", StringComparison.Ordinal)
                && !string.Equals(assemblyName, @"System.Resources.Extensions", StringComparison.Ordinal))
            {
                continue;
            }

            var type = assembly.GetType(@"System.Resources.ResXResourceReader", throwOnError: false);
            if (type is not null)
            {
                return type;
            }
        }

        return Type.GetType(@"System.Resources.ResXResourceReader, System.Windows.Forms", throwOnError: false);
    }

    private static IEnumerable<object> EnumerateComItems(object collection)
    {
        int count;
        try
        {
            var countValue = TryGetProperty(collection, @"Count");
            count = countValue switch
            {
                int intCount => intCount,
                short shortCount => shortCount,
                _ => 0
            };
        }
        catch (Exception)
        {
            count = 0;
        }

        for (var index = 1; index <= count; index++)
        {
            object? item;
            try
            {
                item = collection.GetType().InvokeMember(@"Item",
                    BindingFlags.InvokeMethod | BindingFlags.GetProperty | BindingFlags.Public | BindingFlags.Instance,
                    null,
                    collection,
                    new object[] { index });
            }
            catch (Exception)
            {
                continue;
            }

            if (item is not null)
            {
                yield return item;
            }
        }
    }

    private static string? TryGetProjectItemPath(object projectItem)
    {
        try
        {
            var path = projectItem.GetType().InvokeMember(@"FileNames",
                BindingFlags.InvokeMethod | BindingFlags.GetProperty | BindingFlags.Public | BindingFlags.Instance,
                null,
                projectItem,
                new object[] { (short)1 });
            return path as string;
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static object? TryGetProperty(object instance, string name)
    {
        try
        {
            return instance.GetType().InvokeMember(name,
                BindingFlags.GetProperty | BindingFlags.Public | BindingFlags.Instance,
                null,
                instance,
                null);
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static Image? CopyOwnedImage(object? value)
    {
        var copy = CopyImage(value);
        if (copy is null)
        {
            return null;
        }

        try
        {
            // Reflection and ResX readers hand back a new instance. Drop that source after the copy.
            if (value is Image image && !ReferenceEquals(image, copy))
            {
                image.Dispose();
            }
            else if (value is Icon icon)
            {
                icon.Dispose();
            }
        }
        catch (Exception)
        {
            // The copy is still usable when the source cannot be released.
        }

        return copy;
    }

    private static Image? CopyImage(object? value)
    {
        try
        {
            if (value is Image image)
            {
                return (Image)image.Clone();
            }

            if (value is Icon icon)
            {
                return icon.ToBitmap();
            }
        }
        catch (Exception)
        {
            // Skip a resource that cannot be copied.
        }

        return null;
    }

    private void ReleaseEntries(List<ResourceEntry> entries, Image? keep)
    {
        foreach (var entry in entries)
        {
            entry.ReleaseOwnedImage(keep, _originalImage);
        }
    }

    private void ReleaseListedEntries(Image? keep)
    {
        foreach (var item in _resourceList.Items)
        {
            if (item is ResourceEntry entry)
            {
                entry.ReleaseOwnedImage(keep, _originalImage);
            }
        }
    }
    #endregion
}
