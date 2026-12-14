#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac & Ahmed Abdelhameed, tobitege et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

#if NET8_0_OR_GREATER
using System.Text.Json;
#else
using System.Web.Script.Serialization;
#endif

namespace Krypton.Toolkit.Utilities;

/// <summary>
/// Optional grammar provider for a LanguageTool-compatible HTTP endpoint.
/// Nothing is sent until <see cref="Endpoint"/> is set. There is no default server.
/// </summary>
internal sealed class LanguageToolGrammarProvider : IGrammarCheckProvider, IDisposable
{
    private readonly HttpClient _http = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
    private readonly object _gate = new object();
    private HashSet<string>? _languages;
    private string _endpoint = string.Empty;

    /// <inheritdoc />
    public string Id => @"LanguageTool";

    /// <summary>Gets or sets the server. Empty disables grammar. A value ending in <c>/v2/check</c> is used as-is.</summary>
    public string Endpoint
    {
        get => _endpoint;
        set
        {
            string next = value?.Trim() ?? string.Empty;
            if (!string.Equals(_endpoint, next, StringComparison.Ordinal))
            {
                _endpoint = next;
                lock (_gate)
                {
                    _languages = null;
                }
            }
        }
    }

    /// <inheritdoc />
    public bool IsConfigured => _endpoint.Length > 0;

    /// <inheritdoc />
    public bool SupportsLanguage(CultureInfo culture)
    {
        if (!IsConfigured || culture == null || string.IsNullOrEmpty(culture.Name))
        {
            return false;
        }

        lock (_gate)
        {
            // Languages are loaded on the first check. Until then a configured endpoint is willing to try.
            return _languages == null || _languages.Contains(culture.Name) || _languages.Contains(culture.TwoLetterISOLanguageName);
        }
    }

    /// <inheritdoc />
    public async Task<SpellCheckProviderResult> CheckAsync(string text, CultureInfo culture, CancellationToken cancellationToken)
    {
        if (!IsConfigured || culture == null)
        {
            return SpellCheckProviderResult.NotAvailable;
        }

        if (!await EnsureLanguagesAsync(cancellationToken).ConfigureAwait(true) || !SupportsLanguage(culture))
        {
            return SpellCheckProviderResult.NotAvailable;
        }

        if (string.IsNullOrEmpty(text))
        {
            return SpellCheckProviderResult.Empty;
        }

        try
        {
            using (var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("language", culture.Name),
                new KeyValuePair<string, string>("text", text)
            }))
            using (HttpResponseMessage response = await _http.PostAsync(CheckUri(), content, cancellationToken).ConfigureAwait(true))
            {
                if (!response.IsSuccessStatusCode)
                {
                    return new SpellCheckProviderResult(null, false, false);
                }

                string body = await response.Content.ReadAsStringAsync().ConfigureAwait(true);
                return new SpellCheckProviderResult(ParseMatches(body, culture), true, false);
            }
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (HttpRequestException)
        {
            return new SpellCheckProviderResult(null, false, false);
        }
        catch (Exception exception) when (IsParseFailure(exception))
        {
            return new SpellCheckProviderResult(null, false, false);
        }
    }

    /// <summary>Releases the HTTP client.</summary>
    public void Dispose() => _http.Dispose();

    private async Task<bool> EnsureLanguagesAsync(CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            if (_languages != null)
            {
                return true;
            }
        }

        try
        {
            string json = await _http.GetStringAsync(LanguagesUri()).ConfigureAwait(true);
            cancellationToken.ThrowIfCancellationRequested();
            HashSet<string> names = ParseLanguages(json);

            lock (_gate)
            {
                _languages = names;
            }

            return true;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (HttpRequestException)
        {
            return false;
        }
        catch (Exception exception) when (IsParseFailure(exception))
        {
            return false;
        }
    }

    private static bool IsParseFailure(Exception exception)
    {
#if NET8_0_OR_GREATER
        return exception is JsonException;
#else
        return exception is ArgumentException || exception is InvalidOperationException;
#endif
    }

#if NET8_0_OR_GREATER
    private static void AddCode(HashSet<string> names, JsonElement item, string property)
    {
        if (item.TryGetProperty(property, out JsonElement value) && value.ValueKind == JsonValueKind.String)
        {
            string? code = value.GetString();
            if (!string.IsNullOrWhiteSpace(code))
            {
                names.Add(code!);
            }
        }
    }

    private static List<SpellCheckIssue> ParseMatches(string json, CultureInfo culture)
    {
        var issues = new List<SpellCheckIssue>();
        using (JsonDocument document = JsonDocument.Parse(json))
        {
            if (!document.RootElement.TryGetProperty("matches", out JsonElement matches) || matches.ValueKind != JsonValueKind.Array)
            {
                return issues;
            }

            foreach (JsonElement match in matches.EnumerateArray())
            {
                SpellCheckKind kind = MapKind(ReadRule(match, "issueType"), ReadRule(match, "category"));
                if (kind == SpellCheckKind.Spelling)
                {
                    continue;
                }

                int start = match.TryGetProperty("offset", out JsonElement offset) ? offset.GetInt32() : 0;
                int length = match.TryGetProperty("length", out JsonElement lengthElement) ? lengthElement.GetInt32() : 0;
                string message = match.TryGetProperty("message", out JsonElement messageElement) ? messageElement.GetString() ?? string.Empty : string.Empty;
                var suggestions = new List<SpellCheckSuggestion>();
                if (match.TryGetProperty("replacements", out JsonElement replacements) && replacements.ValueKind == JsonValueKind.Array)
                {
                    foreach (JsonElement replacement in replacements.EnumerateArray())
                    {
                        if (suggestions.Count >= 8)
                        {
                            break;
                        }

                        if (replacement.TryGetProperty("value", out JsonElement replacementValue) && replacementValue.ValueKind == JsonValueKind.String)
                        {
                            suggestions.Add(new SpellCheckSuggestion(replacementValue.GetString() ?? string.Empty));
                        }
                    }
                }

                issues.Add(new SpellCheckIssue(kind, start, length, string.Empty, culture, @"LanguageTool", suggestions, message));
            }
        }

        return issues;
    }

    private static string ReadRule(JsonElement match, string leaf)
    {
        if (!match.TryGetProperty("rule", out JsonElement rule))
        {
            return string.Empty;
        }

        if (leaf == "issueType" && rule.TryGetProperty("issueType", out JsonElement typeElement) && typeElement.ValueKind == JsonValueKind.String)
        {
            return typeElement.GetString() ?? string.Empty;
        }

        if (leaf == "category" &&
            rule.TryGetProperty("category", out JsonElement categoryElement) &&
            categoryElement.TryGetProperty("id", out JsonElement idElement) &&
            idElement.ValueKind == JsonValueKind.String)
        {
            return idElement.GetString() ?? string.Empty;
        }

        return string.Empty;
    }

    private static HashSet<string> ParseLanguages(string json)
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using (JsonDocument document = JsonDocument.Parse(json))
        {
            if (document.RootElement.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement item in document.RootElement.EnumerateArray())
                {
                    AddCode(names, item, "longCode");
                    AddCode(names, item, "code");
                }
            }
        }

        return names;
    }
#else
    private static List<SpellCheckIssue> ParseMatches(string json, CultureInfo culture)
    {
        var issues = new List<SpellCheckIssue>();
        var root = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(json);
        if (root == null || !root.TryGetValue("matches", out object? matches) || matches is not ArrayList list)
        {
            return issues;
        }

        foreach (object entry in list)
        {
            if (entry is not Dictionary<string, object> match)
            {
                continue;
            }

            SpellCheckKind kind = MapKind(LegacyRule(match, "issueType"), LegacyRule(match, "category"));
            if (kind == SpellCheckKind.Spelling)
            {
                continue;
            }

            int start = match.TryGetValue("offset", out object? offset) ? ReadInt(offset) : 0;
            int length = match.TryGetValue("length", out object? lengthValue) ? ReadInt(lengthValue) : 0;
            string message = match.TryGetValue("message", out object? messageValue) ? messageValue as string ?? string.Empty : string.Empty;
            var suggestions = new List<SpellCheckSuggestion>();
            if (match.TryGetValue("replacements", out object? replacements) && replacements is ArrayList replacementList)
            {
                foreach (object replacement in replacementList)
                {
                    if (suggestions.Count >= 8)
                    {
                        break;
                    }

                    if (replacement is Dictionary<string, object> item &&
                        item.TryGetValue("value", out object? replacementValue) &&
                        replacementValue is string text)
                    {
                        suggestions.Add(new SpellCheckSuggestion(text));
                    }
                }
            }

            issues.Add(new SpellCheckIssue(kind, start, length, string.Empty, culture, @"LanguageTool", suggestions, message));
        }

        return issues;
    }

    private static string LegacyRule(Dictionary<string, object> match, string leaf)
    {
        if (!match.TryGetValue("rule", out object? ruleValue) || ruleValue is not Dictionary<string, object> rule)
        {
            return string.Empty;
        }

        if (leaf == "issueType" && rule.TryGetValue("issueType", out object? typeValue) && typeValue is string issueType)
        {
            return issueType;
        }

        if (leaf == "category" &&
            rule.TryGetValue("category", out object? categoryValue) &&
            categoryValue is Dictionary<string, object> category &&
            category.TryGetValue("id", out object? idValue) &&
            idValue is string id)
        {
            return id;
        }

        return string.Empty;
    }

    private static int ReadInt(object? value)
    {
        switch (value)
        {
            case int number:
                return number;
            case long number:
                return (int)number;
            case decimal number:
                return (int)number;
            default:
                return 0;
        }
    }

    private static HashSet<string> ParseLanguages(string json)
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var items = new JavaScriptSerializer().Deserialize<List<Dictionary<string, object>>>(json);
        if (items == null)
        {
            return names;
        }

        for (int i = 0; i < items.Count; i++)
        {
            AddLegacyCode(names, items[i], "longCode");
            AddLegacyCode(names, items[i], "code");
        }

        return names;
    }

    private static void AddLegacyCode(HashSet<string> names, Dictionary<string, object> item, string property)
    {
        if (item != null && item.TryGetValue(property, out object? value) && value is string code && !string.IsNullOrWhiteSpace(code))
        {
            names.Add(code);
        }
    }
#endif

    private static SpellCheckKind MapKind(string issueType, string category)
    {
        if (issueType.Equals("misspelling", StringComparison.OrdinalIgnoreCase))
        {
            return SpellCheckKind.Spelling;
        }

        if (category.Equals("CASING", StringComparison.OrdinalIgnoreCase) ||
            issueType.Equals("capitalization", StringComparison.OrdinalIgnoreCase))
        {
            return SpellCheckKind.Capitalisation;
        }

        if (category.Equals("PUNCTUATION", StringComparison.OrdinalIgnoreCase) ||
            issueType.Equals("typographical", StringComparison.OrdinalIgnoreCase))
        {
            return SpellCheckKind.Punctuation;
        }

        if (category.Equals("STYLE", StringComparison.OrdinalIgnoreCase) ||
            issueType.Equals("style", StringComparison.OrdinalIgnoreCase))
        {
            return SpellCheckKind.Style;
        }

        return SpellCheckKind.Grammar;
    }

    private Uri CheckUri() => Build(@"v2/check");

    private Uri LanguagesUri() => Build(@"v2/languages");

    private Uri Build(string suffix)
    {
        string endpoint = _endpoint.TrimEnd('/');
        if (endpoint.EndsWith("/" + suffix, StringComparison.OrdinalIgnoreCase) ||
            endpoint.EndsWith("/v2/check", StringComparison.OrdinalIgnoreCase) && suffix == "v2/languages")
        {
            if (suffix == "v2/languages" && endpoint.EndsWith("/v2/check", StringComparison.OrdinalIgnoreCase))
            {
                return new Uri(endpoint.Substring(0, endpoint.Length - "v2/check".Length) + suffix);
            }

            if (endpoint.EndsWith("/" + suffix, StringComparison.OrdinalIgnoreCase))
            {
                return new Uri(endpoint);
            }
        }

        return new Uri(endpoint + "/" + suffix);
    }
}
