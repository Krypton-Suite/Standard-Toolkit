#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Shared, UI-free catalog of font families for the font combo box and the ribbon font combo box.
/// </summary>
/// <remarks>
/// <para>
/// Installed families are read once, on the first query, from <see cref="InstalledFontCollection"/>.
/// Only names are kept. The collection and its <see cref="FontFamily"/> instances are disposed before the method returns.
/// </para>
/// <para>
/// <see cref="IncludeFontFamily"/> records a caller-owned <see cref="FontFamily"/>. This source never disposes that instance
/// and never installs the font for the operating system. A private collection stays the caller's responsibility.
/// </para>
/// <para>
/// <see cref="CreateFont"/> returns a new <see cref="Font"/> the caller must dispose, or null when the face cannot be created.
/// <see cref="SaveLists(string)"/> and <see cref="LoadLists(string)"/> store the recent list and the favourite list. The catalog itself is not stored.
/// <see cref="IncludeFontFile"/> loads a font file into a private collection owned by this source. The font is not installed for Windows.
/// </para>
/// </remarks>
public sealed class KryptonFontSelectionSource : IDisposable
{
    private const int DefaultMaxRecent = 8;

    private readonly List<FontFamily> _custom = new List<FontFamily>();
    private readonly List<string> _recent = new List<string>();
    private readonly List<string> _favourites = new List<string>();
    private PrivateFontCollection? _fileFonts;
    private List<string>? _installed;
    private string[]? _names;
    private int _maxRecent = DefaultMaxRecent;
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonFontSelectionSource"/> class.
    /// Enumeration is deferred until the first query.
    /// </summary>
    public KryptonFontSelectionSource()
    {
        Strings = new KryptonFontSelectionStrings();
    }

    /// <summary>Raised when the catalog, recent list, or favourite list changes.</summary>
    public event EventHandler? Changed;

    /// <summary>Gets the localizable list captions.</summary>
    [Category(@"Appearance")]
    [Description(@"Captions for recent fonts, favourites, and empty results.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonFontSelectionStrings Strings { get; }

    /// <summary>Gets the installed and caller-supplied family names, sorted for the current culture.</summary>
    public IReadOnlyList<string> FontNames
    {
        get
        {
            ThrowIfDisposed();
            EnsureNames();
            return _names!;
        }
    }

    /// <summary>Gets the most recently remembered family names, newest first.</summary>
    public IReadOnlyList<string> RecentFontNames
    {
        get
        {
            ThrowIfDisposed();
            return _recent.ToArray();
        }
    }

    /// <summary>Gets the favourite family names, in the order they were added.</summary>
    public IReadOnlyList<string> FavouriteFontNames
    {
        get
        {
            ThrowIfDisposed();
            return _favourites.ToArray();
        }
    }

    /// <summary>Gets or sets how many recent families are kept. The minimum is 1.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is less than 1.</exception>
    [DefaultValue(DefaultMaxRecent)]
    public int MaxRecentFonts
    {
        get => _maxRecent;
        set
        {
            ThrowIfDisposed();
            if (value < 1)
            {
                ThrowHelper.ThrowArgumentOutOfRangeException(nameof(value), value, @"Recent font capacity must be at least 1.");
            }

            if (_maxRecent == value)
            {
                return;
            }

            _maxRecent = value;
            if (TrimRecent())
            {
                OnChanged();
            }
        }
    }

    /// <summary>
    /// Records <paramref name="family"/> by name. The caller keeps ownership and must dispose it.
    /// </summary>
    /// <param name="family">Family supplied by the application. Not disposed by this source.</param>
    /// <exception cref="ArgumentNullException"><paramref name="family"/> is null.</exception>
    public void IncludeFontFamily(FontFamily family)
    {
        ThrowIfDisposed();
        ThrowHelper.ThrowIfNull(family);

        string name;
        try
        {
            name = family.Name;
        }
        catch (Exception ex) when (ex is ArgumentException || ex is ObjectDisposedException)
        {
            ThrowHelper.ThrowArgumentException(@"The font family is not available.", nameof(family));
            return;
        }

        if (string.IsNullOrEmpty(name))
        {
            ThrowHelper.ThrowArgumentException(@"The font family has no name.", nameof(family));
        }

        for (int i = 0; i < _custom.Count; i++)
        {
            if (NamesEqual(SafeName(_custom[i]), name))
            {
                _custom[i] = family;
                InvalidateNames();
                OnChanged();
                return;
            }
        }

        _custom.Add(family);
        InvalidateNames();
        OnChanged();
    }

    /// <summary>
    /// Loads the font families in <paramref name="path"/> into a private collection owned by this source.
    /// </summary>
    /// <param name="path">A .ttf or .otf file. The file is not installed for Windows.</param>
    /// <returns>The number of families read from the file. Zero when the file is not a usable font.</returns>
    /// <exception cref="ArgumentException"><paramref name="path"/> is empty or the file does not exist.</exception>
    public int IncludeFontFile(string path)
    {
        ThrowIfDisposed();
        ThrowHelper.ThrowIfNullOrWhiteSpace(path);
        if (!File.Exists(path))
        {
            ThrowHelper.ThrowArgumentException(@"The font file was not found.", nameof(path));
        }

        _fileFonts ??= new PrivateFontCollection();
        int before = _fileFonts.Families.Length;
        try
        {
            _fileFonts.AddFontFile(path);
        }
        catch (Exception ex) when (ex is ArgumentException || ex is FileNotFoundException || ex is ExternalException || ex is IOException || ex is UnauthorizedAccessException)
        {
            return 0;
        }

        FontFamily[] families = _fileFonts.Families;
        int added = 0;
        for (int i = before; i < families.Length; i++)
        {
            IncludeFontFamily(families[i]);
            added++;
        }

        return added;
    }

    /// <summary>
    /// Resolves <paramref name="familyName"/> to the canonical catalog name.
    /// </summary>
    /// <param name="familyName">Name typed or stored by the caller. Comparison is case-insensitive.</param>
    /// <param name="canonical">Canonical catalog name when the method returns true; otherwise empty.</param>
    /// <returns>true when the catalog contains the name.</returns>
    public bool TryResolveFamilyName(string? familyName, out string canonical)
    {
        canonical = string.Empty;
        if (_disposed || string.IsNullOrWhiteSpace(familyName))
        {
            return false;
        }

        IReadOnlyList<string> names = FontNames;
        for (int i = 0; i < names.Count; i++)
        {
            if (NamesEqual(names[i], familyName))
            {
                canonical = names[i];
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Returns family names that contain <paramref name="filter"/>. An empty filter returns the full catalog.
    /// </summary>
    /// <param name="filter">Text to match. Null, empty, and whitespace restore the full list.</param>
    public IReadOnlyList<string> Filter(string? filter)
    {
        ThrowIfDisposed();
        IReadOnlyList<string> names = FontNames;
        if (string.IsNullOrWhiteSpace(filter))
        {
            return names;
        }

        var matches = new List<string>();
        for (int i = 0; i < names.Count; i++)
        {
            if (names[i].IndexOf(filter, StringComparison.CurrentCultureIgnoreCase) >= 0)
            {
                matches.Add(names[i]);
            }
        }

        return matches;
    }

    /// <summary>
    /// Moves <paramref name="familyName"/> to the front of the recent list when it is in the catalog.
    /// </summary>
    /// <param name="familyName">Family to remember.</param>
    /// <returns>true when the name was known and the recent list changed.</returns>
    public bool Remember(string? familyName)
    {
        ThrowIfDisposed();
        if (!TryResolveFamilyName(familyName, out string canonical))
        {
            return false;
        }

        int existing = IndexOfName(_recent, canonical);
        if (existing == 0)
        {
            return false;
        }

        if (existing > 0)
        {
            _recent.RemoveAt(existing);
        }

        _recent.Insert(0, canonical);
        TrimRecent();
        OnChanged();
        return true;
    }

    /// <summary>
    /// Adds <paramref name="familyName"/> to the favourite list when it is known and not already present.
    /// </summary>
    /// <param name="familyName">Family to pin.</param>
    /// <returns>true when the favourite list gained an entry.</returns>
    public bool AddFavourite(string? familyName)
    {
        ThrowIfDisposed();
        if (!TryResolveFamilyName(familyName, out string canonical))
        {
            return false;
        }

        if (ContainsName(_favourites, canonical))
        {
            return false;
        }

        _favourites.Add(canonical);
        OnChanged();
        return true;
    }

    /// <summary>
    /// Removes <paramref name="familyName"/> from the favourite list.
    /// </summary>
    /// <param name="familyName">Family to unpin.</param>
    /// <returns>true when an entry was removed.</returns>
    public bool RemoveFavourite(string? familyName)
    {
        ThrowIfDisposed();
        if (string.IsNullOrWhiteSpace(familyName))
        {
            return false;
        }

        if (!RemoveName(_favourites, familyName))
        {
            return false;
        }

        OnChanged();
        return true;
    }

    /// <summary>
    /// Creates a font for <paramref name="familyName"/>. The caller disposes the result.
    /// </summary>
    /// <param name="familyName">Catalog name. Unknown names return null.</param>
    /// <param name="size">Size in points. Non-positive values return null.</param>
    /// <param name="style">Requested style. When the family lacks it, Regular is tried.</param>
    /// <returns>A new <see cref="Font"/>, or null when the face cannot be created.</returns>
    public Font? CreateFont(string? familyName, float size, FontStyle style)
    {
        ThrowIfDisposed();
        if (string.IsNullOrWhiteSpace(familyName) || size <= 0f || float.IsNaN(size) || float.IsInfinity(size))
        {
            return null;
        }

        if (!TryResolveFamilyName(familyName, out string canonical))
        {
            return null;
        }

        Font? created = TryCreate(canonical, size, style);
        if (created != null)
        {
            return created;
        }

        if (style != FontStyle.Regular)
        {
            return TryCreate(canonical, size, FontStyle.Regular);
        }

        return null;
    }

    /// <summary>
    /// Reports whether <paramref name="familyName"/> can draw <paramref name="style"/>.
    /// </summary>
    /// <param name="familyName">Catalog name.</param>
    /// <param name="style">Style to test. Combined values such as bold italic are tested as one style.</param>
    /// <returns>true when the face accepts that style. Unknown names return false.</returns>
    public bool IsStyleAvailable(string? familyName, FontStyle style)
    {
        ThrowIfDisposed();
        if (!TryResolveFamilyName(familyName, out string canonical))
        {
            return false;
        }

        FontFamily? custom = FindCustom(canonical);
        try
        {
            if (custom != null)
            {
                return custom.IsStyleAvailable(style);
            }

            using (var family = new FontFamily(canonical))
            {
                return family.IsStyleAvailable(style);
            }
        }
        catch (Exception ex) when (ex is ArgumentException || ex is ExternalException || ex is InvalidOperationException || ex is ObjectDisposedException)
        {
            return false;
        }
    }

    /// <summary>
    /// Writes the recent list and the favourite list. The catalog is not written.
    /// </summary>
    /// <param name="stream">Destination. It is left open.</param>
    public void SaveLists(Stream stream)
    {
        ThrowIfDisposed();
        ThrowHelper.ThrowIfNull(stream);
        using (var writer = new StreamWriter(stream, new UTF8Encoding(false), 1024, true))
        {
            writer.WriteLine(@"krypton-font-lists 1");
            writer.WriteLine(@"recent");
            for (int i = 0; i < _recent.Count; i++)
            {
                writer.WriteLine(_recent[i]);
            }

            writer.WriteLine(@"favourites");
            for (int i = 0; i < _favourites.Count; i++)
            {
                writer.WriteLine(_favourites[i]);
            }
        }
    }

    /// <summary>
    /// Writes the recent list and the favourite list to <paramref name="path"/>.
    /// </summary>
    /// <param name="path">File to create or replace. Parent folders are created.</param>
    public void SaveLists(string path)
    {
        ThrowIfDisposed();
        ThrowHelper.ThrowIfNullOrWhiteSpace(path);
        string? directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using (FileStream stream = File.Create(path))
        {
            SaveLists(stream);
        }
    }

    /// <summary>
    /// Replaces the recent list and the favourite list from a file written by <see cref="SaveLists(Stream)"/>.
    /// </summary>
    /// <param name="stream">Source. It is left open.</param>
    /// <remarks>Names that are not in the catalog are ignored. The first recent name stays the most recent.</remarks>
    public void LoadLists(Stream stream)
    {
        ThrowIfDisposed();
        ThrowHelper.ThrowIfNull(stream);
        var recent = new List<string>();
        var favourites = new List<string>();
        using (var reader = new StreamReader(stream, Encoding.UTF8, true, 1024, true))
        {
            string? header = reader.ReadLine();
            if (!string.Equals(header, @"krypton-font-lists 1", StringComparison.Ordinal))
            {
                ThrowHelper.ThrowArgumentException(@"The font list file is not a version 1 list.", nameof(stream));
            }

            int section = 0;
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                if (line.Length == 0)
                {
                    continue;
                }

                if (string.Equals(line, @"recent", StringComparison.Ordinal))
                {
                    section = 1;
                    continue;
                }

                if (string.Equals(line, @"favourites", StringComparison.Ordinal))
                {
                    section = 2;
                    continue;
                }

                if (section == 1)
                {
                    recent.Add(line);
                }
                else if (section == 2)
                {
                    favourites.Add(line);
                }
            }
        }

        _recent.Clear();
        _favourites.Clear();
        for (int i = 0; i < recent.Count; i++)
        {
            if (TryResolveFamilyName(recent[i], out string canonical) && !ContainsName(_recent, canonical))
            {
                _recent.Add(canonical);
            }
        }

        TrimRecent();
        for (int i = 0; i < favourites.Count; i++)
        {
            if (TryResolveFamilyName(favourites[i], out string canonical) && !ContainsName(_favourites, canonical))
            {
                _favourites.Add(canonical);
            }
        }

        OnChanged();
    }

    /// <summary>
    /// Replaces the recent list and the favourite list from <paramref name="path"/>.
    /// </summary>
    /// <param name="path">File written by <see cref="SaveLists(string)"/>.</param>
    public void LoadLists(string path)
    {
        ThrowIfDisposed();
        ThrowHelper.ThrowIfNullOrWhiteSpace(path);
        if (!File.Exists(path))
        {
            ThrowHelper.ThrowArgumentException(@"The font list file was not found.", nameof(path));
        }

        byte[] bytes = File.ReadAllBytes(path);
        using (var stream = new MemoryStream(bytes, writable: false))
        {
            LoadLists(stream);
        }
    }

    /// <summary>
    /// Replaces the installed-family catalog with <paramref name="familyNames"/>.
    /// </summary>
    /// <param name="familyNames">Names to list. Null or empty clears the catalog. Duplicate names are ignored.</param>
    /// <remarks>
    /// Caller-supplied families from <see cref="IncludeFontFamily"/> and families loaded with <see cref="IncludeFontFile"/> are dropped.
    /// A name that is not installed on this machine can still appear in the list;
    /// <see cref="CreateFont"/> returns null when that face cannot be created.
    /// Recent and favourite names that are no longer in the catalog are removed.
    /// </remarks>
    public void SetFontNames(IEnumerable<string>? familyNames)
    {
        ThrowIfDisposed();
        ReleaseFileFonts();
        _custom.Clear();
        _installed = new List<string>();
        if (familyNames != null)
        {
            foreach (string name in familyNames)
            {
                if (!string.IsNullOrWhiteSpace(name) && !ContainsName(_installed, name))
                {
                    _installed.Add(name);
                }
            }
        }

        _installed.Sort(StringComparer.CurrentCultureIgnoreCase);
        Prune(_recent);
        Prune(_favourites);
        InvalidateNames();
        OnChanged();
    }

    /// <summary>
    /// Clears cached names. Caller-supplied <see cref="FontFamily"/> instances are not disposed.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        ReleaseFileFonts();
        _custom.Clear();
        _installed = null;
        _names = null;
        _recent.Clear();
        _favourites.Clear();
    }

    private void EnsureNames()
    {
        if (_names != null)
        {
            return;
        }

        EnsureCatalog();
        var names = new List<string>(_installed!);
        for (int i = 0; i < _custom.Count; i++)
        {
            string name = SafeName(_custom[i]);
            if (name.Length > 0 && !ContainsName(names, name))
            {
                names.Add(name);
            }
        }

        if (names.Count != _installed!.Count)
        {
            names.Sort(StringComparer.CurrentCultureIgnoreCase);
        }

        _names = names.ToArray();
    }

    private void EnsureCatalog()
    {
        if (_installed != null)
        {
            return;
        }

        var names = new List<string>();
        try
        {
            using (var collection = new InstalledFontCollection())
            {
                FontFamily[] families = collection.Families;
                for (int i = 0; i < families.Length; i++)
                {
                    string name = families[i].Name;
                    if (name.Length > 0 && !ContainsName(names, name))
                    {
                        names.Add(name);
                    }
                }
            }
        }
        catch (Exception ex) when (ex is ArgumentException || ex is ExternalException || ex is InvalidOperationException)
        {
            names.Clear();
        }

        for (int i = 0; i < _custom.Count; i++)
        {
            string name = SafeName(_custom[i]);
            if (name.Length > 0 && !ContainsName(names, name))
            {
                names.Add(name);
            }
        }

        names.Sort(StringComparer.CurrentCultureIgnoreCase);
        _installed = names;
    }

    private void InvalidateNames() => _names = null;

    private void ReleaseFileFonts()
    {
        if (_fileFonts == null)
        {
            return;
        }

        FontFamily[] owned = _fileFonts.Families;
        for (int i = _custom.Count - 1; i >= 0; i--)
        {
            for (int j = 0; j < owned.Length; j++)
            {
                if (ReferenceEquals(_custom[i], owned[j]))
                {
                    _custom.RemoveAt(i);
                    break;
                }
            }
        }

        _fileFonts.Dispose();
        _fileFonts = null;
    }

    private Font? TryCreate(string canonical, float size, FontStyle style)
    {
        FontFamily? custom = FindCustom(canonical);
        try
        {
            if (custom != null)
            {
                if (!custom.IsStyleAvailable(style))
                {
                    return null;
                }

                return new Font(custom, size, style, GraphicsUnit.Point);
            }

            using (var family = new FontFamily(canonical))
            {
                if (!family.IsStyleAvailable(style))
                {
                    return null;
                }
            }

            return new Font(canonical, size, style, GraphicsUnit.Point);
        }
        catch (Exception ex) when (ex is ArgumentException || ex is ExternalException || ex is InvalidOperationException || ex is ObjectDisposedException)
        {
            return null;
        }
    }

    private FontFamily? FindCustom(string canonical)
    {
        for (int i = 0; i < _custom.Count; i++)
        {
            if (NamesEqual(SafeName(_custom[i]), canonical))
            {
                return _custom[i];
            }
        }

        return null;
    }

    private bool TrimRecent()
    {
        bool trimmed = false;
        while (_recent.Count > _maxRecent)
        {
            _recent.RemoveAt(_recent.Count - 1);
            trimmed = true;
        }

        return trimmed;
    }

    private void Prune(List<string> names)
    {
        for (int i = names.Count - 1; i >= 0; i--)
        {
            if (!ContainsName(_installed!, names[i]))
            {
                names.RemoveAt(i);
            }
        }
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            ThrowHelper.ThrowObjectDisposedException(nameof(KryptonFontSelectionSource));
        }
    }

    private void OnChanged() => Changed?.Invoke(this, EventArgs.Empty);

    private static bool RemoveName(List<string> names, string? familyName)
    {
        if (string.IsNullOrEmpty(familyName))
        {
            return false;
        }

        for (int i = names.Count - 1; i >= 0; i--)
        {
            if (NamesEqual(names[i], familyName))
            {
                names.RemoveAt(i);
                return true;
            }
        }

        return false;
    }

    private static int IndexOfName(List<string> names, string familyName)
    {
        for (int i = 0; i < names.Count; i++)
        {
            if (NamesEqual(names[i], familyName))
            {
                return i;
            }
        }

        return -1;
    }

    private static bool ContainsName(List<string> names, string familyName) => IndexOfName(names, familyName) >= 0;

    private static bool NamesEqual(string? left, string? right) =>
        string.Equals(left, right, StringComparison.CurrentCultureIgnoreCase);

    private static string SafeName(FontFamily family)
    {
        try
        {
            return family.Name ?? string.Empty;
        }
        catch (Exception ex) when (ex is ArgumentException || ex is ObjectDisposedException)
        {
            return string.Empty;
        }
    }
}
