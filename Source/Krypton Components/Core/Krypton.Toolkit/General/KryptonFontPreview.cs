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
/// One row in a font-selection list. The combo paints it itself and must not dispose <see cref="PreviewFont"/>.
/// </summary>
internal interface IKryptonFontPreviewItem
{
    /// <summary>Gets the text drawn for the row. For a family row this is the family name.</summary>
    string FamilyName { get; }

    /// <summary>Gets a value indicating that the row is a caption and cannot be selected.</summary>
    bool IsHeading { get; }

    /// <summary>Gets a value indicating that <see cref="PreviewFont"/> should be used when it is available.</summary>
    bool UsePreviewFont { get; }

    /// <summary>Gets the cache-owned preview face, or null when the face could not be created.</summary>
    Font? PreviewFont { get; }
}

/// <summary>
/// Family or heading row shared by the ribbon combo and any host that paints through <see cref="KryptonComboBox"/>.
/// </summary>
internal sealed class KryptonFontPreviewItem : IKryptonFontPreviewItem
{
    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonFontPreviewItem"/> class.
    /// </summary>
    public KryptonFontPreviewItem(string familyName, bool isHeading, bool usePreviewFont, Font? previewFont)
    {
        FamilyName = familyName ?? string.Empty;
        IsHeading = isHeading;
        UsePreviewFont = usePreviewFont && !isHeading;
        PreviewFont = previewFont;
    }

    /// <inheritdoc />
    public string FamilyName { get; }

    /// <inheritdoc />
    public bool IsHeading { get; }

    /// <inheritdoc />
    public bool UsePreviewFont { get; }

    /// <inheritdoc />
    public Font? PreviewFont { get; }

    /// <inheritdoc />
    public override string ToString() => FamilyName;
}

/// <summary>
/// Bounded cache of preview faces. Changing <see cref="Size"/> or disposing the cache releases every face it created.
/// </summary>
internal sealed class KryptonFontPreviewCache : IDisposable
{
    private const int Capacity = 48;

    private readonly Dictionary<string, Font?> _fonts = new Dictionary<string, Font?>(StringComparer.OrdinalIgnoreCase);
    private readonly List<string> _order = new List<string>();
    private float _size = 12f;
    private bool _disposed;

    /// <summary>Gets or sets the preview size in points. A change disposes the cached faces.</summary>
    public float Size
    {
        get => _size;
        set
        {
            if (value <= 0f || float.IsNaN(value) || float.IsInfinity(value))
            {
                value = 12f;
            }

            if (Math.Abs(_size - value) < 0.01f)
            {
                return;
            }

            _size = value;
            Clear();
        }
    }

    /// <summary>
    /// Returns a cache-owned regular face for <paramref name="familyName"/>. Callers must not dispose it.
    /// </summary>
    public Font? GetFont(KryptonFontSelectionSource source, string familyName)
    {
        if (_disposed || source == null || string.IsNullOrEmpty(familyName))
        {
            return null;
        }

        if (_fonts.TryGetValue(familyName, out Font? existing))
        {
            Touch(familyName);
            return existing;
        }

        Font? created = source.CreateFont(familyName, _size, FontStyle.Regular);
        _fonts[familyName] = created;
        _order.Add(familyName);
        Trim();
        return created;
    }

    /// <summary>Disposes every face this cache created.</summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Clear();
    }

    private void Touch(string familyName)
    {
        int index = _order.IndexOf(familyName);
        if (index < 0 || index == _order.Count - 1)
        {
            return;
        }

        _order.RemoveAt(index);
        _order.Add(familyName);
    }

    private void Trim()
    {
        while (_order.Count > Capacity)
        {
            string oldest = _order[0];
            _order.RemoveAt(0);
            if (_fonts.TryGetValue(oldest, out Font? font))
            {
                font?.Dispose();
            }

            _fonts.Remove(oldest);
        }
    }

    private void Clear()
    {
        foreach (KeyValuePair<string, Font?> pair in _fonts)
        {
            pair.Value?.Dispose();
        }

        _fonts.Clear();
        _order.Clear();
    }
}

/// <summary>
/// Builds the heading and family rows both font selectors display.
/// </summary>
internal static class KryptonFontSelectionList
{
    /// <summary>
    /// Creates the rows for <paramref name="filter"/>. A blank filter includes recent and favourite sections.
    /// </summary>
    public static KryptonFontPreviewItem[] Create(
        KryptonFontSelectionSource source,
        string? filter,
        bool showRecent,
        bool showFavourites,
        bool showPreview,
        KryptonFontPreviewCache cache)
    {
        ThrowHelper.ThrowIfNull(source);
        ThrowHelper.ThrowIfNull(cache);

        var rows = new List<KryptonFontPreviewItem>();
        bool filtering = !string.IsNullOrWhiteSpace(filter);
        IReadOnlyList<string> matches = source.Filter(filter);

        if (!filtering && showFavourites)
        {
            AddSection(rows, source.Strings.FavouritesHeading, source.FavouriteFontNames, showPreview, cache, source);
        }

        if (!filtering && showRecent)
        {
            AddSection(rows, source.Strings.RecentHeading, source.RecentFontNames, showPreview, cache, source);
        }

        if (matches.Count == 0)
        {
            string message = source.FontNames.Count == 0 ? source.Strings.NoFonts : source.Strings.NoMatches;
            rows.Add(new KryptonFontPreviewItem(message, true, false, null));
            return rows.ToArray();
        }

        for (int i = 0; i < matches.Count; i++)
        {
            rows.Add(CreateFamily(matches[i], showPreview, cache, source));
        }

        return rows.ToArray();
    }

    private static void AddSection(
        List<KryptonFontPreviewItem> rows,
        string heading,
        IReadOnlyList<string> names,
        bool showPreview,
        KryptonFontPreviewCache cache,
        KryptonFontSelectionSource source)
    {
        if (names.Count == 0)
        {
            return;
        }

        rows.Add(new KryptonFontPreviewItem(heading, true, false, null));
        for (int i = 0; i < names.Count; i++)
        {
            rows.Add(CreateFamily(names[i], showPreview, cache, source));
        }
    }

    private static KryptonFontPreviewItem CreateFamily(
        string familyName,
        bool showPreview,
        KryptonFontPreviewCache cache,
        KryptonFontSelectionSource source)
    {
        Font? preview = showPreview ? cache.GetFont(source, familyName) : null;
        return new KryptonFontPreviewItem(familyName, false, showPreview, preview);
    }
}
