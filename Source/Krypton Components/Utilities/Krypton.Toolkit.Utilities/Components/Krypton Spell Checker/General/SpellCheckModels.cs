#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac & Ahmed Abdelhameed, tobitege et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>One suggested replacement. Applying it is always the application's or the user's choice.</summary>
public sealed class SpellCheckSuggestion
{
    /// <summary>Creates a suggestion.</summary>
    /// <param name="replacement">Text that would replace the diagnostic span. Empty deletes the span.</param>
    public SpellCheckSuggestion(string replacement) => Replacement = replacement ?? string.Empty;

    /// <summary>Gets the replacement text.</summary>
    public string Replacement { get; }
}

/// <summary>One diagnostic, with offsets in UTF-16 code units of the text that was checked.</summary>
public sealed class SpellCheckIssue
{
    /// <summary>Creates a diagnostic.</summary>
    /// <param name="kind">Diagnostic kind.</param>
    /// <param name="start">Start index in UTF-16 code units.</param>
    /// <param name="length">Length in UTF-16 code units.</param>
    /// <param name="text">The original span. This is the document text, not a message for logs.</param>
    /// <param name="culture">Language used for this span.</param>
    /// <param name="providerId">Provider that produced the diagnostic.</param>
    /// <param name="suggestions">Replacement suggestions. Null is treated as none.</param>
    /// <param name="message">Short explanation that does not need to repeat the document.</param>
    public SpellCheckIssue(
        SpellCheckKind kind,
        int start,
        int length,
        string text,
        CultureInfo culture,
        string providerId,
        IReadOnlyList<SpellCheckSuggestion>? suggestions,
        string? message)
    {
        Kind = kind;
        Start = start;
        Length = length < 0 ? 0 : length;
        Text = text ?? string.Empty;
        Culture = culture ?? CultureInfo.InvariantCulture;
        ProviderId = providerId ?? string.Empty;
        Suggestions = suggestions ?? Array.Empty<SpellCheckSuggestion>();
        Message = message ?? string.Empty;
    }

    /// <summary>Gets the diagnostic kind.</summary>
    public SpellCheckKind Kind { get; }

    /// <summary>Gets the start index in UTF-16 code units.</summary>
    public int Start { get; }

    /// <summary>Gets the length in UTF-16 code units.</summary>
    public int Length { get; }

    /// <summary>Gets the original span.</summary>
    public string Text { get; }

    /// <summary>Gets the language used for this span.</summary>
    public CultureInfo Culture { get; }

    /// <summary>Gets the provider identifier.</summary>
    public string ProviderId { get; }

    /// <summary>Gets the suggestions. The component never applies these on its own.</summary>
    public IReadOnlyList<SpellCheckSuggestion> Suggestions { get; }

    /// <summary>Gets a short explanation.</summary>
    public string Message { get; }
}

/// <summary>
/// A language override for a range of text. Offsets are UTF-16 code units relative to the text being checked,
/// after any <see cref="SpellCheckRequest.RangeStart"/> slice.
/// </summary>
public sealed class SpellCheckLanguageSpan
{
    /// <summary>Creates a span.</summary>
    /// <param name="start">Start index.</param>
    /// <param name="length">Length.</param>
    /// <param name="culture">Language for this span.</param>
    public SpellCheckLanguageSpan(int start, int length, CultureInfo culture)
    {
        Start = start;
        Length = length;
        Culture = culture ?? ThrowHelper.ThrowArgumentNullException(culture);
    }

    /// <summary>Gets the start index.</summary>
    public int Start { get; }

    /// <summary>Gets the length.</summary>
    public int Length { get; }

    /// <summary>Gets the language for this span.</summary>
    public CultureInfo Culture { get; }
}

/// <summary>
/// Options for one check. These choose language, spelling, grammar, range, and suggestion limit.
/// They do not turn a disabled mode back on.
/// </summary>
public sealed class SpellCheckRequest
{
    /// <summary>Gets or sets the language for this check. Null uses the control language, then the component language.</summary>
    public CultureInfo? Language { get; set; }

    /// <summary>Gets or sets whether to run spelling. Null uses <see cref="KryptonSpellChecker.SpellingEnabled"/>.</summary>
    public bool? Spelling { get; set; }

    /// <summary>Gets or sets whether to run grammar. Null uses <see cref="KryptonSpellChecker.GrammarEnabled"/>.</summary>
    public bool? Grammar { get; set; }

    /// <summary>Gets or sets the maximum number of suggestions per issue. Null uses the component limit.</summary>
    public int? SuggestionLimit { get; set; }

    /// <summary>Gets or sets the start of a sub-range. Null checks the whole text. The range is applied before <see cref="LanguageSpans"/>.</summary>
    public int? RangeStart { get; set; }

    /// <summary>Gets or sets the length of a sub-range. Null runs through the end of the text.</summary>
    public int? RangeLength { get; set; }

    /// <summary>
    /// Gets or sets optional language spans. Null or empty checks the whole text in one language.
    /// Controls do not infer spans; pass them on <see cref="KryptonSpellChecker.CheckTextAsync(string, SpellCheckRequest, CancellationToken)"/>.
    /// </summary>
    public IReadOnlyList<SpellCheckLanguageSpan>? LanguageSpans { get; set; }
}

/// <summary>What one provider can do for one language.</summary>
public sealed class SpellCheckLanguageInfo
{
    /// <summary>Creates a capability description.</summary>
    /// <param name="culture">The language.</param>
    /// <param name="spelling">True when a spelling provider can check it.</param>
    /// <param name="suggestions">True when that provider returns suggestions.</param>
    /// <param name="grammar">True when a grammar provider can check it.</param>
    /// <param name="spellingProviderId">Spelling provider id, or empty.</param>
    /// <param name="grammarProviderId">Grammar provider id, or empty.</param>
    public SpellCheckLanguageInfo(CultureInfo culture, bool spelling, bool suggestions, bool grammar, string spellingProviderId, string grammarProviderId)
    {
        Culture = culture ?? ThrowHelper.ThrowArgumentNullException(culture);
        Spelling = spelling;
        Suggestions = suggestions;
        Grammar = grammar;
        SpellingProviderId = spellingProviderId ?? string.Empty;
        GrammarProviderId = grammarProviderId ?? string.Empty;
    }

    /// <summary>Gets the language.</summary>
    public CultureInfo Culture { get; }

    /// <summary>Gets a value indicating that spelling is available.</summary>
    public bool Spelling { get; }

    /// <summary>Gets a value indicating that suggestions are available.</summary>
    public bool Suggestions { get; }

    /// <summary>Gets a value indicating that grammar is available.</summary>
    public bool Grammar { get; }

    /// <summary>Gets the spelling provider id.</summary>
    public string SpellingProviderId { get; }

    /// <summary>Gets the grammar provider id.</summary>
    public string GrammarProviderId { get; }
}

/// <summary>The outcome of one check.</summary>
public sealed class SpellCheckResult
{
    private SpellCheckResult(
        SpellCheckStatus status,
        IReadOnlyList<SpellCheckIssue> issues,
        IReadOnlyList<SpellCheckWarning> warnings,
        bool spellingPerformed,
        bool grammarPerformed,
        CultureInfo? language)
    {
        Status = status;
        Issues = issues;
        Warnings = warnings;
        SpellingPerformed = spellingPerformed;
        GrammarPerformed = grammarPerformed;
        Language = language;
    }

    /// <summary>Gets how the check finished.</summary>
    public SpellCheckStatus Status { get; }

    /// <summary>Gets the diagnostics. Offsets refer to the original text, including any range offset.</summary>
    public IReadOnlyList<SpellCheckIssue> Issues { get; }

    /// <summary>Gets warnings that do not contain document text.</summary>
    public IReadOnlyList<SpellCheckWarning> Warnings { get; }

    /// <summary>Gets a value indicating that a spelling provider ran.</summary>
    public bool SpellingPerformed { get; }

    /// <summary>Gets a value indicating that a grammar provider ran.</summary>
    public bool GrammarPerformed { get; }

    /// <summary>Gets the language used when the whole check had one language.</summary>
    public CultureInfo? Language { get; }

    /// <summary>Gets the number of diagnostics.</summary>
    public int IssueCount => Issues.Count;

    /// <summary>Gets a value indicating that at least one spelling diagnostic was returned.</summary>
    public bool HasSpellingIssues
    {
        get
        {
            for (int i = 0; i < Issues.Count; i++)
            {
                if (Issues[i].Kind == SpellCheckKind.Spelling)
                {
                    return true;
                }
            }

            return false;
        }
    }

    /// <summary>Gets a value indicating that at least one grammar diagnostic was returned. Contextual spelling is not grammar.</summary>
    public bool HasGrammarIssues
    {
        get
        {
            for (int i = 0; i < Issues.Count; i++)
            {
                SpellCheckKind kind = Issues[i].Kind;
                if (kind != SpellCheckKind.Spelling && kind != SpellCheckKind.Contextual)
                {
                    return true;
                }
            }

            return false;
        }
    }

    /// <summary>Gets a value indicating that at least one contextual spelling diagnostic was returned.</summary>
    public bool HasContextualIssues
    {
        get
        {
            for (int i = 0; i < Issues.Count; i++)
            {
                if (Issues[i].Kind == SpellCheckKind.Contextual)
                {
                    return true;
                }
            }

            return false;
        }
    }

    internal static SpellCheckResult Create(
        SpellCheckStatus status,
        IReadOnlyList<SpellCheckIssue>? issues,
        IReadOnlyList<SpellCheckWarning>? warnings,
        bool spellingPerformed,
        bool grammarPerformed,
        CultureInfo? language) =>
        new SpellCheckResult(
            status,
            issues ?? Array.Empty<SpellCheckIssue>(),
            warnings ?? Array.Empty<SpellCheckWarning>(),
            spellingPerformed,
            grammarPerformed,
            language);
}

/// <summary>Arguments for <see cref="KryptonSpellChecker.CheckCompleted"/>.</summary>
public sealed class SpellCheckCompletedEventArgs : EventArgs
{
    /// <summary>Creates the event arguments.</summary>
    /// <param name="control">The control that was checked, or null for a text-only check.</param>
    /// <param name="result">The result.</param>
    /// <param name="entry">The entry point that ran.</param>
    public SpellCheckCompletedEventArgs(Control? control, SpellCheckResult result, SpellCheckEntry entry)
    {
        Control = control;
        Result = result ?? ThrowHelper.ThrowArgumentNullException(result);
        Entry = entry;
    }

    /// <summary>Gets the control, or null for a text-only check.</summary>
    public Control? Control { get; }

    /// <summary>Gets the result.</summary>
    public SpellCheckResult Result { get; }

    /// <summary>Gets the entry point.</summary>
    public SpellCheckEntry Entry { get; }
}

/// <summary>Arguments for <see cref="KryptonSpellChecker.DiagnosticsChanged"/>.</summary>
public sealed class SpellCheckDiagnosticsEventArgs : EventArgs
{
    /// <summary>Creates the event arguments.</summary>
    /// <param name="control">The control whose adornments changed.</param>
    /// <param name="issues">The issues now shown on the control.</param>
    public SpellCheckDiagnosticsEventArgs(Control control, IReadOnlyList<SpellCheckIssue> issues)
    {
        Control = control ?? ThrowHelper.ThrowArgumentNullException(control);
        Issues = issues ?? Array.Empty<SpellCheckIssue>();
    }

    /// <summary>Gets the control.</summary>
    public Control Control { get; }

    /// <summary>Gets the issues now shown. Validation checks do not raise this event.</summary>
    public IReadOnlyList<SpellCheckIssue> Issues { get; }
}

/// <summary>Arguments for <see cref="KryptonSpellChecker.ProviderError"/>.</summary>
public sealed class SpellCheckProviderErrorEventArgs : EventArgs
{
    /// <summary>Creates the event arguments.</summary>
    /// <param name="message">A message that does not include document text.</param>
    /// <param name="providerId">Provider id, or empty.</param>
    public SpellCheckProviderErrorEventArgs(string message, string providerId)
    {
        Message = message ?? string.Empty;
        ProviderId = providerId ?? string.Empty;
    }

    /// <summary>Gets a message that does not include document text.</summary>
    public string Message { get; }

    /// <summary>Gets the provider id.</summary>
    public string ProviderId { get; }
}
