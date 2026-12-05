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
/// Read-only country catalog with ISO lookup and search.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="Default"/> is the built-in catalog and does not require a control.
/// <see cref="Create"/> validates an application-supplied collection and rejects duplicate or malformed codes.
/// </para>
/// <para>
/// Lookup methods throw for a null, blank, or wrongly shaped identifier, and return null when the
/// identifier is well-formed but absent. Search is case-insensitive and diacritic-insensitive.
/// An empty search returns every entry, sorted by display name.
/// </para>
/// </remarks>
public sealed class CountryRepository
{
    internal const string CatalogCultureName = @"en";

    internal static readonly CultureInfo CatalogCulture = CultureInfo.GetCultureInfo(CatalogCultureName);

    private static readonly Lazy<CountryRepository> _default = new Lazy<CountryRepository>(
        () => Create(CountryData.CreateCountries()));

    private readonly Dictionary<string, CountryInfo> _byAlpha2;
    private readonly Dictionary<string, CountryInfo> _byAlpha3;
    private readonly Dictionary<string, CountryInfo> _byNumeric;
    private readonly CountrySearchIndex _search;
    private readonly ReadOnlyCollection<CountryInfo> _countries;

    private CountryRepository(IReadOnlyList<CountryInfo> countries)
    {
        var list = new List<CountryInfo>(countries.Count);
        _byAlpha2 = new Dictionary<string, CountryInfo>(countries.Count, StringComparer.OrdinalIgnoreCase);
        _byAlpha3 = new Dictionary<string, CountryInfo>(countries.Count, StringComparer.OrdinalIgnoreCase);
        _byNumeric = new Dictionary<string, CountryInfo>(countries.Count, StringComparer.Ordinal);

        foreach (var t in countries)
        {
            CountryInfo country = t
                                  ?? ThrowHelper.ThrowArgumentNullException<CountryInfo>(nameof(countries), @"A country entry cannot be null.");
            AddUnique(_byAlpha2, country.Alpha2Code, country, @"Duplicate ISO alpha-2 code.");
            AddUnique(_byAlpha3, country.Alpha3Code, country, @"Duplicate ISO alpha-3 code.");
            AddUnique(_byNumeric, country.NumericCode, country, @"Duplicate ISO numeric code.");
            string unpadded = country.NumericCode.TrimStart('0');
            if (unpadded.Length == 0)
            {
                unpadded = @"0";
            }

            if (!string.Equals(unpadded, country.NumericCode, StringComparison.Ordinal)
                && !_byNumeric.ContainsKey(unpadded))
            {
                _byNumeric.Add(unpadded, country);
            }

            list.Add(country);
        }

        _search = new CountrySearchIndex(list);
        _countries = new ReadOnlyCollection<CountryInfo>(_search.Ordered.ToArray());
    }

    /// <summary>
    /// Gets the built-in catalog.
    /// </summary>
    public static CountryRepository Default => _default.Value;

    /// <summary>
    /// Gets the Unicode CLDR version the built-in names and codes were taken from.
    /// </summary>
    public static string CldrVersion => CountryData.CldrVersion;

    /// <summary>
    /// Gets the catalog culture used to sort and search the built-in English names.
    /// </summary>
    public static CultureInfo Culture => CatalogCulture;

    /// <summary>
    /// Gets every country in this catalog, sorted by display name.
    /// </summary>
    public IReadOnlyList<CountryInfo> Countries => _countries;

    /// <summary>
    /// Builds a catalog from <paramref name="countries"/>.
    /// </summary>
    /// <param name="countries">Entries to validate and index.</param>
    /// <returns>A read-only catalog.</returns>
    /// <exception cref="ArgumentNullException">The collection or an entry is null.</exception>
    /// <exception cref="ArgumentException">The collection contains a duplicate ISO code.</exception>
    public static CountryRepository Create(IEnumerable<CountryInfo> countries)
    {
        ThrowHelper.ThrowIfNull(countries);
        return new CountryRepository(new List<CountryInfo>(countries));
    }

    /// <summary>Gets every country in the built-in catalog, sorted by display name.</summary>
    public static IReadOnlyList<CountryInfo> GetAllCountries() => Default.GetAll();

    /// <summary>
    /// Looks up a built-in country by ISO alpha-2 code.
    /// </summary>
    /// <param name="alpha2Code">Alpha-2 code, any case.</param>
    public static CountryInfo? GetByAlpha2Code(string? alpha2Code) => Default.GetByAlpha2(alpha2Code);

    /// <summary>
    /// Looks up a built-in country by ISO alpha-3 code.
    /// </summary>
    /// <param name="alpha3Code">Alpha-3 code, any case.</param>
    public static CountryInfo? GetByAlpha3Code(string alpha3Code) => Default.GetByAlpha3(alpha3Code);

    /// <summary>
    /// Looks up a built-in country by ISO numeric code. <c>36</c> and <c>036</c> match the same entry.
    /// </summary>
    /// <param name="numericCode">Numeric code, with or without leading zeroes.</param>
    public static CountryInfo? GetByNumericCode(string numericCode) => Default.GetByNumeric(numericCode);

    /// <summary>
    /// Searches the built-in catalog. Null or empty text returns every entry.
    /// </summary>
    /// <param name="searchText">Text matched against names, ISO codes, calling codes, and currency.</param>
    public static IReadOnlyList<CountryInfo> SearchCountries(string? searchText) => Default.Search(searchText);

    /// <summary>Gets every country in this catalog, sorted by display name.</summary>
    public IReadOnlyList<CountryInfo> GetAll() => _countries;

    /// <summary>
    /// Looks up a country by ISO alpha-2 code.
    /// </summary>
    /// <param name="alpha2Code">Alpha-2 code, any case.</param>
    /// <returns>The country, or null when the code is not in this catalog.</returns>
    public CountryInfo? GetByAlpha2(string? alpha2Code)
    {
        RequireShape(alpha2Code, 2, false, nameof(alpha2Code));
        return _byAlpha2.TryGetValue(alpha2Code!.Trim(), out CountryInfo? country) ? country : null;
    }

    /// <summary>
    /// Looks up a country by ISO alpha-3 code.
    /// </summary>
    /// <param name="alpha3Code">Alpha-3 code, any case.</param>
    /// <returns>The country, or null when the code is not in this catalog.</returns>
    public CountryInfo? GetByAlpha3(string alpha3Code)
    {
        RequireShape(alpha3Code, 3, false, nameof(alpha3Code));
        return _byAlpha3.TryGetValue(alpha3Code.Trim(), out CountryInfo? country) ? country : null;
    }

    /// <summary>
    /// Looks up a country by ISO numeric code.
    /// </summary>
    /// <param name="numericCode">One to three digits. Leading zeroes are optional.</param>
    /// <returns>The country, or null when the code is not in this catalog.</returns>
    public CountryInfo? GetByNumeric(string numericCode)
    {
        string key = RequireNumericKey(numericCode);
        if (_byNumeric.TryGetValue(key, out CountryInfo? country))
        {
            return country;
        }

        string padded = key.PadLeft(3, '0');
        return _byNumeric.TryGetValue(padded, out country) ? country : null;
    }

    /// <summary>
    /// Returns countries whose name, alternative name, ISO code, calling code, region, or currency matches
    /// <paramref name="searchText"/>.
    /// </summary>
    /// <param name="searchText">Text to match. Null, empty, or whitespace returns the full sorted catalog.</param>
    public IReadOnlyList<CountryInfo> Search(string? searchText)
    {
        CountryInfo[] matches = _search.Match(searchText);
        if (ReferenceEquals(matches, _search.Ordered))
        {
            return _countries;
        }

        return matches;
    }

    /// <summary>
    /// Returns countries in the given region. Matching is case-insensitive against <see cref="CountryInfo.Region"/>.
    /// </summary>
    /// <param name="region">Region display name, such as <c>Europe</c>.</param>
    public IReadOnlyList<CountryInfo> GetByRegion(string region)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(region);
        string wanted = region.Trim();
        var matches = new List<CountryInfo>();
        foreach (var country in _countries)
        {
            if (string.Equals(country.Region, wanted, StringComparison.OrdinalIgnoreCase))
            {
                matches.Add(country);
            }
        }

        return matches.ToArray();
    }

    private static void AddUnique(Dictionary<string, CountryInfo> map, string key, CountryInfo country, string message)
    {
        if (map.ContainsKey(key))
        {
            ThrowHelper.ThrowArgumentException(message + @" '" + key + @"'.");
        }

        map.Add(key, country);
    }

    private static void RequireShape(string? code, int length, bool digits, string paramName)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(code);
        string trimmed = code.Trim();
        if (trimmed.Length != length || !IsShape(trimmed, digits))
        {
            ThrowHelper.ThrowArgumentException(
                digits
                    ? @"The numeric code must be three digits."
                    : @"The code must be " + length.ToString(CultureInfo.InvariantCulture) + @" letters.",
                paramName);
        }
    }

    private static string RequireNumericKey(string numericCode)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(numericCode);
        string trimmed = numericCode.Trim();
        if (trimmed.Length < 1 || trimmed.Length > 3 || !IsShape(trimmed, true))
        {
            ThrowHelper.ThrowArgumentException(@"The numeric code must be one to three digits.", nameof(numericCode));
        }

        return trimmed;
    }

    private static bool IsShape(string value, bool digits)
    {
        foreach (var c in value)
        {
            if (digits)
            {
                if (c is < '0' or > '9')
                {
                    return false;
                }
            }
            else if (c is (< 'A' or > 'Z') and (< 'a' or > 'z'))
            {
                return false;
            }
        }

        return true;
    }
}
