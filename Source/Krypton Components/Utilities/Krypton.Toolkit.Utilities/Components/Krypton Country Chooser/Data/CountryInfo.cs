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
/// Immutable description of one country or territory, identified by ISO 3166-1 codes.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="Alpha2Code"/> is the canonical identifier. Names are display data and are not used as keys.
/// </para>
/// <para>
/// The built-in instances are produced from Unicode CLDR. <see cref="OfficialName"/> equals
/// <see cref="Name"/> when the source has no separate official form. <see cref="CallingCode"/> is a
/// digit string without a leading plus, or empty when the source has no calling code.
/// <see cref="LargestCity"/> and <see cref="Population"/> come from Natural Earth when that extract
/// has them, and are empty or null otherwise. <see cref="LargestCity"/> is the most populous place,
/// which is not always the capital.
/// </para>
/// </remarks>
[DebuggerDisplay("{Alpha2Code} {Name}")]
public sealed class CountryInfo : IEquatable<CountryInfo>
{
    /// <summary>
    /// Initialize a new instance of the <see cref="CountryInfo"/> class.
    /// </summary>
    /// <param name="name">Display name. Required.</param>
    /// <param name="officialName">Official name. When null or whitespace, <paramref name="name"/> is used.</param>
    /// <param name="alpha2Code">ISO 3166-1 alpha-2 code. Stored in uppercase.</param>
    /// <param name="alpha3Code">ISO 3166-1 alpha-3 code. Stored in uppercase.</param>
    /// <param name="numericCode">ISO 3166-1 numeric code, three digits, preserving leading zeroes.</param>
    /// <param name="region">Continent or macro-region display name. Empty when unknown.</param>
    /// <param name="subregion">Finer region display name. Empty when unknown.</param>
    /// <param name="currencyCode">ISO 4217 alphabetic code. Empty when unknown.</param>
    /// <param name="currencyName">Currency display name. Empty when unknown.</param>
    /// <param name="callingCode">International calling code digits, without a leading plus. Empty when unknown.</param>
    /// <param name="alternativeNames">Other names that search should match. Null is treated as none.</param>
    /// <param name="kind">Containment classification. See <see cref="CountryKind"/>.</param>
    /// <param name="largestCity">Most populous place. Null or whitespace is stored as empty.</param>
    /// <param name="population">Estimated population. Null when unknown. Negative values are rejected.</param>
    /// <exception cref="ArgumentNullException">A required string argument is null.</exception>
    /// <exception cref="ArgumentException">A required string is blank or a code has the wrong shape.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="population"/> is negative.</exception>
    public CountryInfo(
        string name,
        string? officialName,
        string alpha2Code,
        string alpha3Code,
        string numericCode,
        string? region,
        string? subregion,
        string? currencyCode,
        string? currencyName,
        string? callingCode,
        IReadOnlyList<string>? alternativeNames,
        CountryKind kind,
        string? largestCity = null,
        long? population = null)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(name);
        ThrowHelper.ThrowIfNullOrWhiteSpace(alpha2Code);
        ThrowHelper.ThrowIfNullOrWhiteSpace(alpha3Code);
        ThrowHelper.ThrowIfNullOrWhiteSpace(numericCode);

        Alpha2Code = RequireCode(alpha2Code, 2, @"ISO 3166-1 alpha-2 code must be two letters.", nameof(alpha2Code));
        Alpha3Code = RequireCode(alpha3Code, 3, @"ISO 3166-1 alpha-3 code must be three letters.", nameof(alpha3Code));
        NumericCode = RequireNumeric(numericCode);
        Name = name.Trim();
        string official = officialName ?? string.Empty;
        OfficialName = string.IsNullOrWhiteSpace(official) ? Name : official.Trim();
        Region = (region ?? string.Empty).Trim();
        Subregion = (subregion ?? string.Empty).Trim();
        CurrencyCode = RequireOptionalCode(currencyCode, 3, @"Currency code must be three letters.", nameof(currencyCode));
        CurrencyName = (currencyName ?? string.Empty).Trim();
        CallingCode = RequireCallingCode(callingCode);
        AlternativeNames = CopyNames(alternativeNames);
        LargestCity = (largestCity ?? string.Empty).Trim();
        if (population < 0)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(population), population, @"Population cannot be negative.");
        }

        Population = population;
        if (!Enum.IsDefined(typeof(CountryKind), kind))
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(kind), kind, @"Country kind is not defined.");
        }

        Kind = kind;
    }

    /// <summary>Gets the display name.</summary>
    public string Name { get; }

    /// <summary>Gets the official name. Equals <see cref="Name"/> when the source has no separate form.</summary>
    public string OfficialName { get; }

    /// <summary>Gets the ISO 3166-1 alpha-2 code, uppercase.</summary>
    public string Alpha2Code { get; }

    /// <summary>Gets the ISO 3166-1 alpha-3 code, uppercase.</summary>
    public string Alpha3Code { get; }

    /// <summary>Gets the ISO 3166-1 numeric code as three digits, including leading zeroes.</summary>
    public string NumericCode { get; }

    /// <summary>Gets the continent or macro-region, or an empty string.</summary>
    public string Region { get; }

    /// <summary>Gets the finer region, or an empty string.</summary>
    public string Subregion { get; }

    /// <summary>Gets the ISO 4217 alphabetic currency code, or an empty string.</summary>
    public string CurrencyCode { get; }

    /// <summary>Gets the currency display name, or an empty string.</summary>
    public string CurrencyName { get; }

    /// <summary>Gets the calling code digits without a leading plus, or an empty string.</summary>
    public string CallingCode { get; }

    /// <summary>Gets names other than <see cref="Name"/> that search should match.</summary>
    public IReadOnlyList<string> AlternativeNames { get; }

    /// <summary>Gets the containment classification.</summary>
    public CountryKind Kind { get; }

    /// <summary>Gets the most populous place, or an empty string when the catalog has none.</summary>
    public string LargestCity { get; }

    /// <summary>Gets the estimated population, or null when the catalog has none.</summary>
    public long? Population { get; }

    /// <summary>
    /// Builds tooltip body text: largest city, population, and currency. Missing facts are omitted.
    /// </summary>
    /// <returns>One fact per line, or an empty string when none are known.</returns>
    public string FormatTooltipContent()
    {
        var lines = new List<string>(3);
        if (LargestCity.Length > 0)
        {
            lines.Add(@"Largest city: " + LargestCity);
        }

        if (Population is { } population)
        {
            lines.Add(@"Population: " + population.ToString("N0", CultureInfo.GetCultureInfo("en")));
        }

        if (CurrencyCode.Length > 0 || CurrencyName.Length > 0)
        {
            string currency = CurrencyName.Length == 0
                ? CurrencyCode
                : CurrencyCode.Length == 0
                    ? CurrencyName
                    : CurrencyCode + @" " + CurrencyName;
            lines.Add(@"Currency: " + currency);
        }

        return lines.Count == 0 ? string.Empty : string.Join(Environment.NewLine, lines.ToArray());
    }

    /// <summary>Returns whether this entry is a dependent territory in the catalog's containment data.</summary>
    public bool IsDependentTerritory => Kind == CountryKind.DependentTerritory;

    /// <inheritdoc />
    public bool Equals(CountryInfo? other) =>
        other != null && string.Equals(Alpha2Code, other.Alpha2Code, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc />
    public override bool Equals(object? obj) => Equals(obj as CountryInfo);

    /// <inheritdoc />
    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Alpha2Code);

    /// <inheritdoc />
    public override string ToString() => Alpha2Code + @" " + Name;

    private static string RequireCode(string value, int length, string message, string paramName)
    {
        string code = value.Trim().ToUpperInvariant();
        if (code.Length != length || !IsLetters(code))
        {
            ThrowHelper.ThrowArgumentException(message, paramName);
        }

        return code;
    }

    private static string RequireNumeric(string value)
    {
        string code = value.Trim();
        if (code.Length != 3 || !IsDigits(code))
        {
            ThrowHelper.ThrowArgumentException(@"ISO 3166-1 numeric code must be three digits.", nameof(value));
        }

        return code;
    }

    private static string RequireOptionalCode(string? value, int length, string message, string paramName)
    {
        string text = value ?? string.Empty;
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        string code = text.Trim().ToUpperInvariant();
        if (code.Length != length || !IsLetters(code))
        {
            ThrowHelper.ThrowArgumentException(message, paramName);
        }

        return code;
    }

    private static string RequireCallingCode(string? value)
    {
        string text = value ?? string.Empty;
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        string code = text.Trim();
        if (code.Length > 4 || !IsDigits(code))
        {
            ThrowHelper.ThrowArgumentException(@"Calling code must be one to four digits.", nameof(value));
        }

        return code;
    }

    private static IReadOnlyList<string> CopyNames(IReadOnlyList<string>? alternativeNames)
    {
        if (alternativeNames == null || alternativeNames.Count == 0)
        {
            return [];
        }

        var copy = new List<string>(alternativeNames.Count);
        foreach (var name in alternativeNames)
        {
            if (name == null)
            {
                ThrowHelper.ThrowArgumentException(@"Alternative names cannot contain null.", nameof(alternativeNames));
            }

            string trimmed = name.Trim();
            if (trimmed.Length == 0 || copy.Contains(trimmed))
            {
                continue;
            }

            copy.Add(trimmed);
        }

        return copy.Count == 0 ? Array.Empty<string>() : copy.ToArray();
    }

    private static bool IsLetters(string value)
    {
        foreach (var c in value)
        {
            if (c is < 'A' or > 'Z')
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsDigits(string value)
    {
        foreach (var c in value)
        {
            if (c is < '0' or > '9')
            {
                return false;
            }
        }

        return value.Length > 0;
    }
}
