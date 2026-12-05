#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac & Ahmed Abdelhameed, tobitege et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>Inputs for one pass through <see cref="SpellCheckPipeline"/>. All three modes use this type.</summary>
internal sealed class SpellCheckRun
{
    public string Text { get; set; } = string.Empty;

    public SpellCheckRequest? Request { get; set; }

    public bool EntryEnabled { get; set; }

    public bool SpellingEnabled { get; set; }

    public bool GrammarEnabled { get; set; }

    public CultureInfo? ControlLanguage { get; set; }

    public CultureInfo? ComponentLanguage { get; set; }

    public bool AutomaticLanguageDetection { get; set; }

    public int SuggestionLimit { get; set; }

    public ISpellCheckProvider? SpellingProvider { get; set; }

    public IGrammarCheckProvider? GrammarProvider { get; set; }

    public SpellCheckWordList? Personal { get; set; }

    public SpellCheckWordList? Custom { get; set; }

    /// <summary>Extra custom-dictionary test, used for loaded Hunspell lexicons. Word lists are applied separately.</summary>
    public Func<string, CultureInfo, bool>? CustomAccepts { get; set; }

    public SpellCheckWordList? SessionIgnored { get; set; }

    public SpellCheckWordList? ControlIgnored { get; set; }

    public List<SpellCheckIssue>? IgnoredOnce { get; set; }
}

/// <summary>The single analysis path for continuous, on-demand, and validation checks.</summary>
internal static class SpellCheckPipeline
{
    public static async Task<SpellCheckResult> RunAsync(SpellCheckRun run, CancellationToken cancellationToken)
    {
        ThrowHelper.ThrowIfNull(run);
        if (!run.EntryEnabled)
        {
            return SpellCheckResult.Create(SpellCheckStatus.Disabled, null, null, false, false, null);
        }

        if (cancellationToken.IsCancellationRequested)
        {
            return SpellCheckResult.Create(SpellCheckStatus.Cancelled, null, null, false, false, null);
        }

        var warnings = new List<SpellCheckWarning>();
        CultureInfo? language = ResolveLanguage(run, warnings);
        if (language == null)
        {
            return SpellCheckResult.Create(SpellCheckStatus.Unavailable, null, warnings, false, false, null);
        }

        bool spelling = run.Request?.Spelling ?? run.SpellingEnabled;
        bool grammar = run.Request?.Grammar ?? run.GrammarEnabled;
        int limit = run.Request?.SuggestionLimit ?? run.SuggestionLimit;
        if (limit < 0)
        {
            limit = 0;
        }

        string text = run.Text ?? string.Empty;
        int rangeOffset = 0;
        if (run.Request?.RangeStart is int rangeStart)
        {
            int rangeLength = run.Request.RangeLength ?? Math.Max(0, text.Length - rangeStart);
            SpellCheckOffsets.Clamp(text, ref rangeStart, ref rangeLength);
            text = rangeLength == 0 ? string.Empty : text.Substring(rangeStart, rangeLength);
            rangeOffset = rangeStart;
        }

        var issues = new List<SpellCheckIssue>();
        bool spellingPerformed = false;
        bool grammarPerformed = false;

        try
        {
            foreach (TextSlice slice in BuildSlices(text, language, run.Request?.LanguageSpans))
            {
                cancellationToken.ThrowIfCancellationRequested();
                string sliceText = slice.Length == 0 ? string.Empty : text.Substring(slice.Start, slice.Length);
                if (spelling)
                {
                    bool ran = await CheckSpellingAsync(run, sliceText, slice, rangeOffset, limit, issues, warnings, cancellationToken).ConfigureAwait(true);
                    spellingPerformed |= ran;
                }

                if (grammar)
                {
                    bool ran = await CheckGrammarAsync(run, sliceText, slice, rangeOffset, issues, warnings, cancellationToken).ConfigureAwait(true);
                    grammarPerformed |= ran;
                }
            }
        }
        catch (OperationCanceledException)
        {
            return SpellCheckResult.Create(SpellCheckStatus.Cancelled, issues, warnings, spellingPerformed, grammarPerformed, language);
        }

        Filter(issues, run);
        bool failed = Contains(warnings, SpellCheckWarning.ProviderFailed);
        SpellCheckStatus status = ResolveStatus(spelling, grammar, spellingPerformed, grammarPerformed, failed, warnings);
        return SpellCheckResult.Create(status, issues, warnings, spellingPerformed, grammarPerformed, language);
    }

    private static async Task<bool> CheckSpellingAsync(
        SpellCheckRun run,
        string sliceText,
        TextSlice slice,
        int rangeOffset,
        int limit,
        List<SpellCheckIssue> issues,
        List<SpellCheckWarning> warnings,
        CancellationToken cancellationToken)
    {
        ISpellCheckProvider? provider = run.SpellingProvider;
        if (provider == null || !provider.IsAvailable || !provider.SupportsLanguage(slice.Culture))
        {
            Add(warnings, SpellCheckWarning.SpellingUnavailable);
            return false;
        }

        SpellCheckProviderResult providerResult;
        try
        {
            providerResult = await Task.Run(
                () => provider.Check(sliceText, slice.Culture, limit, cancellationToken),
                cancellationToken).ConfigureAwait(true);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            Add(warnings, SpellCheckWarning.ProviderFailed);
            return false;
        }

        if (providerResult.Unavailable || !providerResult.Succeeded)
        {
            Add(warnings, providerResult.Unavailable ? SpellCheckWarning.SpellingUnavailable : SpellCheckWarning.ProviderFailed);
            return false;
        }

        // Keep the provider kind. ComprehensiveCheck marks a contextual error separately from a misspelling.
        AddIssues(issues, providerResult.Issues, slice.Start + rangeOffset, sliceText, slice.Culture, provider.Id, null);
        return true;
    }

    private static async Task<bool> CheckGrammarAsync(
        SpellCheckRun run,
        string sliceText,
        TextSlice slice,
        int rangeOffset,
        List<SpellCheckIssue> issues,
        List<SpellCheckWarning> warnings,
        CancellationToken cancellationToken)
    {
        IGrammarCheckProvider? provider = run.GrammarProvider;
        if (provider == null || !provider.IsConfigured || !provider.SupportsLanguage(slice.Culture))
        {
            Add(warnings, SpellCheckWarning.GrammarUnavailable);
            return false;
        }

        SpellCheckProviderResult providerResult;
        try
        {
            providerResult = await provider.CheckAsync(sliceText, slice.Culture, cancellationToken).ConfigureAwait(true);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            Add(warnings, SpellCheckWarning.ProviderFailed);
            return false;
        }

        if (providerResult.Unavailable || !providerResult.Succeeded)
        {
            Add(warnings, providerResult.Unavailable ? SpellCheckWarning.GrammarUnavailable : SpellCheckWarning.ProviderFailed);
            return false;
        }

        AddIssues(issues, providerResult.Issues, slice.Start + rangeOffset, sliceText, slice.Culture, provider.Id, null);
        return true;
    }

    private static SpellCheckStatus ResolveStatus(
        bool spelling,
        bool grammar,
        bool spellingPerformed,
        bool grammarPerformed,
        bool failed,
        List<SpellCheckWarning> warnings)
    {
        if (!spelling && !grammar)
        {
            return SpellCheckStatus.Completed;
        }

        if ((!spelling || spellingPerformed) && (!grammar || grammarPerformed) && !failed)
        {
            bool partialLanguage = (spelling && Contains(warnings, SpellCheckWarning.SpellingUnavailable))
                || (grammar && Contains(warnings, SpellCheckWarning.GrammarUnavailable));
            return partialLanguage ? SpellCheckStatus.Partial : SpellCheckStatus.Completed;
        }

        if (!spellingPerformed && !grammarPerformed)
        {
            return failed && !Contains(warnings, SpellCheckWarning.SpellingUnavailable) && !Contains(warnings, SpellCheckWarning.GrammarUnavailable)
                ? SpellCheckStatus.Failed
                : SpellCheckStatus.Unavailable;
        }

        return SpellCheckStatus.Partial;
    }

    private static CultureInfo? ResolveLanguage(SpellCheckRun run, List<SpellCheckWarning> warnings)
    {
        CultureInfo? language = run.Request?.Language ?? run.ControlLanguage ?? run.ComponentLanguage;
        if (language != null)
        {
            return language;
        }

        if (run.AutomaticLanguageDetection)
        {
            // Version 120 does not detect language. An explicit language would already have won above.
            // The documented fallback is the component language, which is unset when we reach here.
            Add(warnings, SpellCheckWarning.LanguageDetectionNotAvailable);
        }

        Add(warnings, SpellCheckWarning.LanguageUnavailable);
        return null;
    }

    private static List<TextSlice> BuildSlices(string text, CultureInfo language, IReadOnlyList<SpellCheckLanguageSpan>? spans)
    {
        var slices = new List<TextSlice>();
        if (spans == null || spans.Count == 0)
        {
            slices.Add(new TextSlice(0, text.Length, language));
            return slices;
        }

        for (int i = 0; i < spans.Count; i++)
        {
            SpellCheckLanguageSpan span = spans[i];
            int start = span.Start;
            int length = span.Length;
            SpellCheckOffsets.Clamp(text, ref start, ref length);
            slices.Add(new TextSlice(start, length, span.Culture ?? language));
        }

        return slices.Count == 0
            ? new List<TextSlice> { new TextSlice(0, text.Length, language) }
            : slices;
    }

    private static void AddIssues(
        List<SpellCheckIssue> target,
        IReadOnlyList<SpellCheckIssue> source,
        int offset,
        string sliceText,
        CultureInfo culture,
        string providerId,
        SpellCheckKind? forceKind)
    {
        for (int i = 0; i < source.Count; i++)
        {
            SpellCheckIssue issue = source[i];
            int start = issue.Start;
            int length = issue.Length;
            SpellCheckOffsets.Clamp(sliceText, ref start, ref length);
            if (length == 0)
            {
                continue;
            }

            var suggestions = new List<SpellCheckSuggestion>(issue.Suggestions.Count);
            for (int s = 0; s < issue.Suggestions.Count; s++)
            {
                suggestions.Add(issue.Suggestions[s]);
            }

            target.Add(new SpellCheckIssue(
                forceKind ?? issue.Kind,
                start + offset,
                length,
                sliceText.Substring(start, length),
                culture,
                string.IsNullOrEmpty(issue.ProviderId) ? providerId : issue.ProviderId,
                suggestions,
                issue.Message));
        }
    }

    private static void Filter(List<SpellCheckIssue> issues, SpellCheckRun run)
    {
        for (int i = issues.Count - 1; i >= 0; i--)
        {
            SpellCheckIssue issue = issues[i];
            if (issue.Kind != SpellCheckKind.Spelling && issue.Kind != SpellCheckKind.Contextual)
            {
                continue;
            }

            // A contextual error is a real word, so a dictionary must not hide it.
            bool acceptedByDictionary = issue.Kind == SpellCheckKind.Spelling &&
                                        (Listed(run.Personal, issue) ||
                                         Listed(run.Custom, issue) ||
                                         (run.CustomAccepts != null && run.CustomAccepts(issue.Text, issue.Culture)));
            if (IsIgnoredOnce(run.IgnoredOnce, issue) ||
                acceptedByDictionary ||
                Listed(run.SessionIgnored, issue) ||
                Listed(run.ControlIgnored, issue))
            {
                issues.RemoveAt(i);
            }
        }
    }

    private static bool Listed(SpellCheckWordList? list, SpellCheckIssue issue) =>
        list != null && list.Contains(issue.Text, issue.Culture);

    private static bool IsIgnoredOnce(List<SpellCheckIssue>? ignored, SpellCheckIssue issue)
    {
        if (ignored == null)
        {
            return false;
        }

        for (int i = 0; i < ignored.Count; i++)
        {
            SpellCheckIssue candidate = ignored[i];
            if (candidate.Start == issue.Start && candidate.Length == issue.Length)
            {
                return true;
            }
        }

        return false;
    }

    private static void Add(List<SpellCheckWarning> warnings, SpellCheckWarning warning)
    {
        if (!Contains(warnings, warning))
        {
            warnings.Add(warning);
        }
    }

    private static bool Contains(List<SpellCheckWarning> warnings, SpellCheckWarning warning)
    {
        for (int i = 0; i < warnings.Count; i++)
        {
            if (warnings[i] == warning)
            {
                return true;
            }
        }

        return false;
    }

    private readonly struct TextSlice
    {
        public TextSlice(int start, int length, CultureInfo culture)
        {
            Start = start;
            Length = length;
            Culture = culture;
        }

        public int Start { get; }

        public int Length { get; }

        public CultureInfo Culture { get; }
    }
}

/// <summary>UTF-16 index helpers. A provider offset that lands inside a surrogate pair is expanded to the whole pair.</summary>
internal static class SpellCheckOffsets
{
    public static void Clamp(string? text, ref int start, ref int length)
    {
        if (text == null)
        {
            start = 0;
            length = 0;
            return;
        }

        if (start < 0)
        {
            length += start;
            start = 0;
        }

        if (start > text.Length)
        {
            start = text.Length;
        }

        if (length < 0)
        {
            length = 0;
        }

        if (start + length > text.Length)
        {
            length = text.Length - start;
        }

        if (start > 0 && start < text.Length && char.IsLowSurrogate(text[start]))
        {
            start--;
            length++;
            if (start + length > text.Length)
            {
                length = text.Length - start;
            }
        }

        int end = start + length;
        if (end > 0 && end < text.Length && char.IsHighSurrogate(text[end - 1]))
        {
            length++;
            end++;
        }

        while (start > 0 && start < text.Length && IsCombining(text[start]))
        {
            start--;
            length++;
            if (start > 0 && char.IsLowSurrogate(text[start]))
            {
                start--;
                length++;
            }
        }

        end = start + length;
        while (end < text.Length && IsCombining(text[end]))
        {
            length++;
            end++;
        }
    }

    private static bool IsCombining(char value)
    {
        UnicodeCategory category = char.GetUnicodeCategory(value);
        return category == UnicodeCategory.NonSpacingMark
            || category == UnicodeCategory.SpacingCombiningMark
            || category == UnicodeCategory.EnclosingMark;
    }
}
