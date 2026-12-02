using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

string sourceDir = args.Length > 0 ? args[0] : throw new InvalidOperationException("Pass the CLDR source directory.");
string outputPath = args.Length > 1 ? args[1] : throw new InvalidOperationException("Pass the output .cs path.");

using JsonDocument mappings = JsonDocument.Parse(File.ReadAllText(Path.Combine(sourceDir, "codeMappings.json")));
using JsonDocument territories = JsonDocument.Parse(File.ReadAllText(Path.Combine(sourceDir, "territories.json")));
using JsonDocument containment = JsonDocument.Parse(File.ReadAllText(Path.Combine(sourceDir, "territoryContainment.json")));
using JsonDocument currencyData = JsonDocument.Parse(File.ReadAllText(Path.Combine(sourceDir, "currencyData.json")));
using JsonDocument currencies = JsonDocument.Parse(File.ReadAllText(Path.Combine(sourceDir, "currencies.json")));

string cldrVersion = mappings.RootElement.GetProperty("supplemental").GetProperty("version").GetProperty("_cldrVersion").GetString()
    ?? throw new InvalidOperationException("CLDR version is missing.");

JsonElement codeMap = mappings.RootElement.GetProperty("supplemental").GetProperty("codeMappings");
JsonElement territoryNames = territories.RootElement.GetProperty("main").GetProperty("en").GetProperty("localeDisplayNames").GetProperty("territories");
JsonElement currencyNames = currencies.RootElement.GetProperty("main").GetProperty("en").GetProperty("numbers").GetProperty("currencies");
JsonElement regions = currencyData.RootElement.GetProperty("supplemental").GetProperty("currencyData").GetProperty("region");
JsonElement groups = containment.RootElement.GetProperty("supplemental").GetProperty("territoryContainment");

var names = new Dictionary<string, string>(StringComparer.Ordinal);
var alts = new Dictionary<string, List<string>>(StringComparer.Ordinal);
foreach (JsonProperty property in territoryNames.EnumerateObject())
{
    string key = property.Name;
    string value = property.Value.GetString() ?? string.Empty;
    int alt = key.IndexOf("-alt-", StringComparison.Ordinal);
    if (alt > 0)
    {
        string code = key.Substring(0, alt);
        if (!alts.TryGetValue(code, out List<string>? list))
        {
            list = new List<string>();
            alts.Add(code, list);
        }

        if (!list.Contains(value))
        {
            list.Add(value);
        }
    }
    else if (key.Length == 2 && IsLetters(key))
    {
        names[key] = value;
    }
    else
    {
        names[key] = value;
    }
}

var parents = new Dictionary<string, List<string>>(StringComparer.Ordinal);
foreach (JsonProperty group in groups.EnumerateObject())
{
    string key = group.Name;
    if (key.Contains('-', StringComparison.Ordinal))
    {
        continue;
    }

    if (group.Value.TryGetProperty("_grouping", out JsonElement grouping)
        && string.Equals(grouping.GetString(), "true", StringComparison.Ordinal))
    {
        continue;
    }

    if (!group.Value.TryGetProperty("_contains", out JsonElement contains))
    {
        continue;
    }

    foreach (string child in ReadCodes(contains))
    {
        if (!parents.TryGetValue(child, out List<string>? list))
        {
            list = new List<string>();
            parents.Add(child, list);
        }

        list.Add(key);
    }
}

var callingCodes = ReadCallingCodes(Path.Combine(sourceDir, "CountryCodeToRegionCodeMap.java"));
var countries = new List<CountryRow>();
int skipped = 0;
foreach (JsonProperty property in codeMap.EnumerateObject())
{
    string alpha2 = property.Name;
    if (alpha2.Length != 2 || !IsLetters(alpha2) || IsUserAssigned(alpha2))
    {
        skipped++;
        continue;
    }

    if (!property.Value.TryGetProperty("_alpha3", out JsonElement alpha3Element)
        || !property.Value.TryGetProperty("_numeric", out JsonElement numericElement))
    {
        skipped++;
        continue;
    }

    string alpha3 = alpha3Element.GetString() ?? string.Empty;
    string numeric = numericElement.GetString() ?? string.Empty;
    if (alpha3.Length != 3 || !IsLetters(alpha3) || numeric.Length != 3 || !IsDigits(numeric))
    {
        skipped++;
        continue;
    }

    if (!names.TryGetValue(alpha2, out string? name) || string.IsNullOrWhiteSpace(name))
    {
        skipped++;
        continue;
    }

    List<string>? path = BestPath(alpha2, parents);
    string region = string.Empty;
    string subregion = string.Empty;
    if (path != null && path.Count > 0)
    {
        region = Display(names, path[path.Count - 1]);
        if (path.Count > 1)
        {
            subregion = Display(names, path[0]);
        }
    }

    (string currencyCode, string currencyName) = CurrentCurrency(regions, currencyNames, alpha2);
    callingCodes.TryGetValue(alpha2, out string? calling);
    var alternatives = new List<string>();
    if (alts.TryGetValue(alpha2, out List<string>? extra))
    {
        foreach (string altName in extra)
        {
            if (!string.Equals(altName, name, StringComparison.Ordinal) && !alternatives.Contains(altName))
            {
                alternatives.Add(altName);
            }
        }
    }

    countries.Add(new CountryRow(name, alpha2, alpha3, numeric, region, subregion, currencyCode, currencyName, calling ?? string.Empty, alternatives));
}

var included = new HashSet<string>(countries.Select(country => country.Alpha2), StringComparer.Ordinal);
foreach (CountryRow country in countries)
{
    if (parents.TryGetValue(country.Alpha2, out List<string>? list))
    {
        country.Dependent = list.Any(parent => parent.Length == 2 && IsLetters(parent) && included.Contains(parent));
    }
}

countries.Sort((left, right) => string.CompareOrdinal(left.Alpha2, right.Alpha2));
NaturalEarthFacts.Attach(countries, sourceDir);

var builder = new StringBuilder();
builder.AppendLine("#region BSD License");
builder.AppendLine("/*");
builder.AppendLine(" *");
builder.AppendLine(" *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)");
builder.AppendLine(" *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.");
builder.AppendLine(" *");
builder.AppendLine(" */");
builder.AppendLine("#endregion");
builder.AppendLine();
builder.AppendLine("// Generated by Scripts/Data/Build-CountryCatalog.ps1. Do not edit by hand.");
builder.AppendLine("// Names, ISO codes, regions, and currencies: Unicode CLDR " + cldrVersion + " (English), Unicode License v3.");
builder.AppendLine("// Calling codes: libphonenumber CountryCodeToRegionCodeMap, Apache License 2.0.");
builder.AppendLine("// Largest city and population: Natural Earth 10m, public domain. Population is POP_EST.");
builder.AppendLine();
builder.AppendLine("namespace Krypton.Toolkit.Utilities;");
builder.AppendLine();
builder.AppendLine("/// <summary>");
builder.AppendLine("/// Built-in country rows generated from Unicode CLDR " + cldrVersion + ".");
builder.AppendLine("/// </summary>");
builder.AppendLine("internal static class CountryData");
builder.AppendLine("{");
builder.AppendLine("    internal const string CldrVersion = \"" + cldrVersion + "\";");
builder.AppendLine();
builder.AppendLine("    internal static CountryInfo[] CreateCountries()");
builder.AppendLine("    {");
builder.AppendLine("        return new CountryInfo[]");
builder.AppendLine("        {");
foreach (CountryRow country in countries)
{
    builder.Append("            new CountryInfo(");
    builder.Append(Cs(country.Name)).Append(", ");
    builder.Append(Cs(country.Name)).Append(", ");
    builder.Append(Cs(country.Alpha2)).Append(", ");
    builder.Append(Cs(country.Alpha3)).Append(", ");
    builder.Append(Cs(country.Numeric)).Append(", ");
    builder.Append(Cs(country.Region)).Append(", ");
    builder.Append(Cs(country.Subregion)).Append(", ");
    builder.Append(Cs(country.CurrencyCode)).Append(", ");
    builder.Append(Cs(country.CurrencyName)).Append(", ");
    builder.Append(Cs(country.CallingCode)).Append(", ");
    if (country.AlternativeNames.Count == 0)
    {
        builder.Append("Array.Empty<string>(), ");
    }
    else
    {
        builder.Append("new string[] { ");
        builder.Append(string.Join(", ", country.AlternativeNames.Select(Cs)));
        builder.Append(" }, ");
    }

    builder.Append(country.Dependent ? "CountryKind.DependentTerritory" : "CountryKind.Assigned");
    builder.Append(", ");
    builder.Append(Cs(country.LargestCity));
    builder.Append(", ");
    builder.Append(country.Population.HasValue
        ? country.Population.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)
        : "null");
    builder.AppendLine("),");
}

builder.AppendLine("        };");
builder.AppendLine("    }");
builder.AppendLine("}");

Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
string text = builder.ToString().Replace("\r\n", "\n").Replace("\n", "\r\n");
File.WriteAllText(outputPath, text, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

Console.WriteLine($"CLDR {cldrVersion}: wrote {countries.Count} countries, skipped {skipped} code mappings.");
foreach (string sample in new[] { "GB", "US", "FR", "DE", "AU", "CI", "AX", "AQ", "XK", "PR", "HK" })
{
    CountryRow? row = countries.FirstOrDefault(country => country.Alpha2 == sample);
    Console.WriteLine(row == null
        ? sample + " MISSING"
        : $"{row.Alpha2} {row.Alpha3} {row.Numeric} {row.Name} | {row.Region} / {row.Subregion} | {row.CurrencyCode} {row.CurrencyName} | +{row.CallingCode} | {row.LargestCity} | {row.Population} | {string.Join(", ", row.AlternativeNames)} | {(row.Dependent ? "dependent" : "assigned")}");
}

static string Display(Dictionary<string, string> names, string code) =>
    names.TryGetValue(code, out string? name) ? name : string.Empty;

static List<string>? BestPath(string start, Dictionary<string, List<string>> parents)
{
    List<string>? best = null;
    var stack = new Stack<(string Code, List<string> Path)>();
    stack.Push((start, new List<string>()));
    while (stack.Count > 0)
    {
        (string code, List<string> path) = stack.Pop();
        if (!parents.TryGetValue(code, out List<string>? nextParents))
        {
            continue;
        }

        foreach (string parent in nextParents)
        {
            if (path.Contains(parent))
            {
                continue;
            }

            var next = new List<string>(path) { parent };
            if (IsContinent(parent))
            {
                if (best == null || next.Count > best.Count)
                {
                    best = next;
                }
            }
            else
            {
                stack.Push((parent, next));
            }
        }
    }

    return best;
}

static bool IsContinent(string code) =>
    code is "002" or "009" or "019" or "142" or "150";

static IEnumerable<string> ReadCodes(JsonElement contains)
{
    if (contains.ValueKind == JsonValueKind.String)
    {
        string? value = contains.GetString();
        if (!string.IsNullOrEmpty(value))
        {
            foreach (string part in value.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                yield return part;
            }
        }

        yield break;
    }

    if (contains.ValueKind == JsonValueKind.Array)
    {
        foreach (JsonElement item in contains.EnumerateArray())
        {
            string? value = item.GetString();
            if (!string.IsNullOrEmpty(value))
            {
                yield return value;
            }
        }
    }
}

static (string Code, string Name) CurrentCurrency(JsonElement regions, JsonElement currencyNames, string alpha2)
{
    if (!regions.TryGetProperty(alpha2, out JsonElement entries))
    {
        return (string.Empty, string.Empty);
    }

    string? bestCode = null;
    string? bestFrom = null;
    bool bestCurrent = false;
    foreach (JsonElement entry in AsItems(entries))
    {
        foreach (JsonProperty currency in entry.EnumerateObject())
        {
            JsonElement body = currency.Value;
            if (body.ValueKind == JsonValueKind.Object
                && body.TryGetProperty("_tender", out JsonElement tender)
                && string.Equals(tender.GetString(), "false", StringComparison.Ordinal))
            {
                continue;
            }

            bool current = body.ValueKind != JsonValueKind.Object || !body.TryGetProperty("_to", out _);
            string from = body.ValueKind == JsonValueKind.Object && body.TryGetProperty("_from", out JsonElement fromElement)
                ? fromElement.GetString() ?? string.Empty
                : string.Empty;
            if (bestCode == null
                || (current && !bestCurrent)
                || (current == bestCurrent && string.CompareOrdinal(from, bestFrom) > 0))
            {
                bestCode = currency.Name;
                bestFrom = from;
                bestCurrent = current;
            }
        }
    }

    if (string.IsNullOrEmpty(bestCode))
    {
        return (string.Empty, string.Empty);
    }

    string currencyName = string.Empty;
    if (currencyNames.TryGetProperty(bestCode, out JsonElement nameElement)
        && nameElement.TryGetProperty("displayName", out JsonElement display)
        && display.ValueKind == JsonValueKind.String)
    {
        currencyName = display.GetString() ?? string.Empty;
    }

    return (bestCode, currencyName);
}

static IEnumerable<JsonElement> AsItems(JsonElement element)
{
    if (element.ValueKind == JsonValueKind.Array)
    {
        foreach (JsonElement item in element.EnumerateArray())
        {
            yield return item;
        }

        yield break;
    }

    if (element.ValueKind == JsonValueKind.Object)
    {
        yield return element;
    }
}

static Dictionary<string, string> ReadCallingCodes(string path)
{
    var map = new Dictionary<string, string>(StringComparer.Ordinal);
    var pending = new List<string>();
    var add = new Regex("^\\s*listWithRegionCode\\.add\\(\"([A-Z]{2})\"\\);", RegexOptions.CultureInvariant);
    var put = new Regex("countryCodeToRegionCodeMap\\.put\\((\\d+),", RegexOptions.CultureInvariant);
    foreach (string line in File.ReadLines(path))
    {
        Match added = add.Match(line);
        if (added.Success)
        {
            pending.Add(added.Groups[1].Value);
            continue;
        }

        Match placed = put.Match(line);
        if (!placed.Success)
        {
            continue;
        }

        string code = placed.Groups[1].Value;
        foreach (string region in pending)
        {
            if (!map.ContainsKey(region))
            {
                map.Add(region, code);
            }
        }

        pending.Clear();
    }

    return map;
}

static string Cs(string value)
{
    var builder = new StringBuilder(value.Length + 2);
    builder.Append('"');
    foreach (char c in value)
    {
        switch (c)
        {
            case '\\':
                builder.Append("\\\\");
                break;
            case '"':
                builder.Append("\\\"");
                break;
            case '\r':
                builder.Append("\\r");
                break;
            case '\n':
                builder.Append("\\n");
                break;
            default:
                builder.Append(c);
                break;
        }
    }

    builder.Append('"');
    return builder.ToString();
}

static bool IsLetters(string value)
{
    foreach (char c in value)
    {
        if (c < 'A' || c > 'Z')
        {
            return false;
        }
    }

    return value.Length > 0;
}

static bool IsDigits(string value)
{
    foreach (char c in value)
    {
        if (c < '0' || c > '9')
        {
            return false;
        }
    }

    return value.Length > 0;
}

static bool IsUserAssigned(string alpha2)
{
    if (alpha2 is "AA" or "ZZ" or "QO" or "QU")
    {
        return true;
    }

    char second = alpha2[1];
    if (alpha2[0] == 'Q' && second >= 'M' && second <= 'Z')
    {
        return true;
    }

    return alpha2[0] == 'X' && second >= 'A' && second <= 'Z';
}

sealed class CountryRow
{
    public CountryRow(
        string name,
        string alpha2,
        string alpha3,
        string numeric,
        string region,
        string subregion,
        string currencyCode,
        string currencyName,
        string callingCode,
        List<string> alternativeNames)
    {
        Name = name;
        Alpha2 = alpha2;
        Alpha3 = alpha3;
        Numeric = numeric;
        Region = region;
        Subregion = subregion;
        CurrencyCode = currencyCode;
        CurrencyName = currencyName;
        CallingCode = callingCode;
        AlternativeNames = alternativeNames;
    }

    public string Name { get; }
    public string Alpha2 { get; }
    public string Alpha3 { get; }
    public string Numeric { get; }
    public string Region { get; }
    public string Subregion { get; }
    public string CurrencyCode { get; }
    public string CurrencyName { get; }
    public string CallingCode { get; }
    public List<string> AlternativeNames { get; }
    public bool Dependent { get; set; }
    public string LargestCity { get; set; } = string.Empty;
    public long? Population { get; set; }
    public long CityPopulation { get; set; }
}

static class NaturalEarthFacts
{
internal static void Attach(List<CountryRow> countries, string sourceDir)
{
    var byAlpha2 = new Dictionary<string, CountryRow>(StringComparer.Ordinal);
    var byAlpha3 = new Dictionary<string, CountryRow>(StringComparer.Ordinal);
    foreach (CountryRow country in countries)
    {
        byAlpha2[country.Alpha2] = country;
        if (!byAlpha3.ContainsKey(country.Alpha3))
        {
            byAlpha3.Add(country.Alpha3, country);
        }
    }

    string countriesPath = Path.Combine(sourceDir, "ne_10m_admin_0_countries.geojson");
    string placesPath = Path.Combine(sourceDir, "ne_10m_populated_places.geojson");
    if (File.Exists(countriesPath))
    {
        using JsonDocument document = JsonDocument.Parse(File.ReadAllText(countriesPath));
        foreach (JsonElement feature in document.RootElement.GetProperty("features").EnumerateArray())
        {
            JsonElement properties = feature.GetProperty("properties");
            CountryRow? row = MatchCountry(properties, byAlpha2, byAlpha3);
            if (row == null || !TryNonNegative(properties, "POP_EST", out long population))
            {
                continue;
            }

            if (row.Population == null || population > row.Population.Value)
            {
                row.Population = population;
            }
        }
    }

    if (!File.Exists(placesPath))
    {
        return;
    }

    using JsonDocument places = JsonDocument.Parse(File.ReadAllText(placesPath));
    foreach (JsonElement feature in places.RootElement.GetProperty("features").EnumerateArray())
    {
        JsonElement properties = feature.GetProperty("properties");
        CountryRow? row = MatchCountry(properties, byAlpha2, byAlpha3);
        if (row == null || !TryNonNegative(properties, "POP_MAX", out long population) || population <= 0)
        {
            continue;
        }

        if (population <= row.CityPopulation)
        {
            continue;
        }

        string? name = Text(properties, "NAME");
        if (string.IsNullOrWhiteSpace(name))
        {
            continue;
        }

        row.CityPopulation = population;
        row.LargestCity = name.Trim();
    }
}

static CountryRow? MatchCountry(
    JsonElement properties,
    Dictionary<string, CountryRow> byAlpha2,
    Dictionary<string, CountryRow> byAlpha3)
{
    foreach (string propertyName in new[] { "ISO_A2", "ISO_A2_EH", "WB_A2" })
    {
        string? code = Text(properties, propertyName);
        if (code != null && code.Length == 2 && code[0] >= 'A' && code[0] <= 'Z' && code[1] >= 'A' && code[1] <= 'Z' && byAlpha2.TryGetValue(code, out CountryRow? row))
        {
            return row;
        }
    }

    foreach (string propertyName in new[] { "ADM0_A3", "ADM0A3", "ISO_A3" })
    {
        string? code = Text(properties, propertyName);
        if (code != null && byAlpha3.TryGetValue(code, out CountryRow? row))
        {
            return row;
        }
    }

    return null;
}

static string? Text(JsonElement properties, string name)
{
    if (!properties.TryGetProperty(name, out JsonElement value) || value.ValueKind != JsonValueKind.String)
    {
        return null;
    }

    return value.GetString();
}

static bool TryNonNegative(JsonElement properties, string name, out long number)
{
    number = 0;
    if (!properties.TryGetProperty(name, out JsonElement value) || value.ValueKind == JsonValueKind.Null)
    {
        return false;
    }

    double parsed;
    if (value.ValueKind == JsonValueKind.Number)
    {
        parsed = value.GetDouble();
    }
    else if (value.ValueKind != JsonValueKind.String
        || !double.TryParse(value.GetString(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out parsed))
    {
        return false;
    }

    if (parsed < 0 || double.IsNaN(parsed) || double.IsInfinity(parsed))
    {
        return false;
    }

    number = (long)Math.Round(parsed);
    return true;
}
}
