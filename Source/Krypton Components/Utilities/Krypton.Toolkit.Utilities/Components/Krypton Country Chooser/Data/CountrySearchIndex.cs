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
/// Cached, culture-aware search over a <see cref="CountryInfo"/> list.
/// </summary>
/// <remarks>
/// Normalization is case-insensitive and diacritic-insensitive for the catalog culture.
/// Punctuation is ignored so a query can match names that contain apostrophes.
/// The normalized haystack is built once per repository.
/// </remarks>
internal sealed class CountrySearchIndex
{
    private readonly CountryInfo[] _ordered;
    private readonly string[] _haystack;

    internal CountrySearchIndex(IReadOnlyList<CountryInfo> countries)
    {
        var ordered = new List<CountryInfo>(countries);
        ordered.Sort(CompareNames);
        _ordered = ordered.ToArray();
        _haystack = new string[_ordered.Length];
        for (int i = 0; i < _ordered.Length; i++)
        {
            _haystack[i] = BuildHaystack(_ordered[i]);
        }
    }

    internal IReadOnlyList<CountryInfo> Ordered => _ordered;

    internal CountryInfo[] Match(string? searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return _ordered;
        }

        string query = Normalize(searchText ?? string.Empty);
        if (query.Length == 0)
        {
            return _ordered;
        }

        var matches = new List<CountryInfo>();
        for (int i = 0; i < _ordered.Length; i++)
        {
            if (_haystack[i].IndexOf(query, StringComparison.Ordinal) >= 0)
            {
                matches.Add(_ordered[i]);
            }
        }

        return matches.ToArray();
    }

    internal static string Normalize(string text)
    {
        string lower = text.Trim().ToLower(CountryRepository.CatalogCulture);
        string formD = lower.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(formD.Length);
        bool pendingSpace = false;
        foreach (var c in formD)
        {
            UnicodeCategory category = CharUnicodeInfo.GetUnicodeCategory(c);
            if (category == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if (char.IsLetterOrDigit(c))
            {
                if (pendingSpace && builder.Length > 0)
                {
                    builder.Append(' ');
                }

                pendingSpace = false;
                builder.Append(c);
            }
            else if (char.IsWhiteSpace(c))
            {
                pendingSpace = true;
            }
        }

        return builder.ToString();
    }

    private static string BuildHaystack(CountryInfo country)
    {
        var builder = new StringBuilder();
        Append(builder, country.Name);
        Append(builder, country.OfficialName);
        Append(builder, country.Alpha2Code);
        Append(builder, country.Alpha3Code);
        Append(builder, country.NumericCode);
        Append(builder, country.NumericCode.TrimStart('0'));
        Append(builder, country.CallingCode);
        Append(builder, country.Region);
        Append(builder, country.Subregion);
        Append(builder, country.CurrencyCode);
        Append(builder, country.CurrencyName);
        IReadOnlyList<string> names = country.AlternativeNames;
        foreach (var name in names)
        {
            Append(builder, name);
        }

        return builder.ToString();
    }

    private static void Append(StringBuilder builder, string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        if (builder.Length > 0)
        {
            builder.Append('\n');
        }

        builder.Append(Normalize(value));
    }

    private static int CompareNames(CountryInfo left, CountryInfo right) =>
        CountryRepository.CatalogCulture.CompareInfo.Compare(
            left.Name,
            right.Name,
            CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace);
}
