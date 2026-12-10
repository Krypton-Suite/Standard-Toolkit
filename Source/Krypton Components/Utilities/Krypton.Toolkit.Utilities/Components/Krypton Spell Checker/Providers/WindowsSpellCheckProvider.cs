#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac & Ahmed Abdelhameed, tobitege et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>
/// Spelling provider that uses the Windows 8+ spell checker. Languages are those with proofing tools installed on the machine.
/// Words are not added to the Windows user dictionary.
/// </summary>
internal sealed class WindowsSpellCheckProvider : ISpellCheckProvider, IDisposable
{
    private readonly object _gate = new object();
    private readonly Dictionary<string, ISpellChecker> _checkers = new Dictionary<string, ISpellChecker>(StringComparer.OrdinalIgnoreCase);
    private ISpellCheckerFactory? _factory;
    private bool _factoryFailed;
    private bool _disposed;

    /// <inheritdoc />
    public string Id => @"Windows";

    /// <inheritdoc />
    public bool IsAvailable
    {
        get
        {
            lock (_gate)
            {
                return !_disposed && EnsureFactory();
            }
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<CultureInfo> GetSupportedLanguages()
    {
        var cultures = new List<CultureInfo>();
        lock (_gate)
        {
            if (_disposed || !EnsureFactory() || _factory == null)
            {
                return cultures;
            }

            int hr = _factory.get_SupportedLanguages(out ISpellEnumString languages);
            if (WindowsSpellCheckerNative.Failed(hr) || languages == null)
            {
                return cultures;
            }

            try
            {
                while (WindowsSpellCheckerNative.TryReadString(languages, out string language))
                {
                    CultureInfo? culture = TryCulture(language);
                    if (culture != null)
                    {
                        cultures.Add(culture);
                    }
                }
            }
            finally
            {
                Release(languages);
            }
        }

        return cultures;
    }

    /// <inheritdoc />
    public bool SupportsLanguage(CultureInfo culture)
    {
        if (culture == null || string.IsNullOrEmpty(culture.Name))
        {
            return false;
        }

        lock (_gate)
        {
            if (_disposed || !EnsureFactory() || _factory == null)
            {
                return false;
            }

            int hr = _factory.IsSupported(culture.Name, out bool supported);
            return !WindowsSpellCheckerNative.Failed(hr) && supported;
        }
    }

    /// <inheritdoc />
    public SpellCheckProviderResult Check(string text, CultureInfo culture, int suggestionLimit, CancellationToken cancellationToken)
    {
        if (culture == null || string.IsNullOrEmpty(culture.Name))
        {
            return SpellCheckProviderResult.NotAvailable;
        }

        if (string.IsNullOrEmpty(text))
        {
            return SpellCheckProviderResult.Empty;
        }

        if (suggestionLimit < 0)
        {
            suggestionLimit = 0;
        }

        var issues = new List<SpellCheckIssue>();
        lock (_gate)
        {
            if (_disposed)
            {
                return SpellCheckProviderResult.NotAvailable;
            }

            foreach (TextPiece piece in Split(text))
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (piece.Length == 0)
                {
                    continue;
                }

                ISpellChecker? checker = Checker(culture.Name);
                if (checker == null)
                {
                    return SpellCheckProviderResult.NotAvailable;
                }

                string slice = text.Substring(piece.Start, piece.Length);
                int hr = checker.ComprehensiveCheck(slice, out IEnumSpellingError errors);
                if (WindowsSpellCheckerNative.Failed(hr) || errors == null)
                {
                    hr = checker.Check(slice, out errors);
                }

                if (WindowsSpellCheckerNative.Failed(hr) || errors == null)
                {
                    return new SpellCheckProviderResult(issues, false, false);
                }

                try
                {
                    ReadErrors(checker, errors, slice, piece.Start, culture, suggestionLimit, issues);
                }
                finally
                {
                    Release(errors);
                }
            }
        }

        return new SpellCheckProviderResult(issues, true, false);
    }

    /// <summary>Releases cached spell checkers.</summary>
    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            foreach (KeyValuePair<string, ISpellChecker> pair in _checkers)
            {
                Release(pair.Value);
            }

            _checkers.Clear();
            Release(_factory);
            _factory = null;
        }
    }

    private void ReadErrors(
        ISpellChecker checker,
        IEnumSpellingError errors,
        string slice,
        int sliceOffset,
        CultureInfo culture,
        int suggestionLimit,
        List<SpellCheckIssue> issues)
    {
        while (errors.Next(out ISpellingError error) == WindowsSpellCheckerNative.S_OK && error != null)
        {
            try
            {
                if (WindowsSpellCheckerNative.Failed(error.get_StartIndex(out uint start)) ||
                    WindowsSpellCheckerNative.Failed(error.get_Length(out uint length)))
                {
                    continue;
                }

                int index = sliceOffset + (int)start;
                int span = (int)length;
                int localStart = (int)start;
                int localLength = span;
                SpellCheckOffsets.Clamp(slice, ref localStart, ref localLength);
                if (localLength == 0)
                {
                    continue;
                }

                index = sliceOffset + localStart;
                span = localLength;
                string word = slice.Substring(localStart, localLength);
                var suggestions = new List<SpellCheckSuggestion>();
                int action = WindowsSpellCheckerNative.CORRECTIVE_ACTION_GET_SUGGESTIONS;
                error.get_CorrectiveAction(out action);
                if (action == WindowsSpellCheckerNative.CORRECTIVE_ACTION_DELETE)
                {
                    suggestions.Add(new SpellCheckSuggestion(string.Empty));
                }
                else if (action == WindowsSpellCheckerNative.CORRECTIVE_ACTION_REPLACE &&
                         error.get_Replacement(out IntPtr replacement) == WindowsSpellCheckerNative.S_OK &&
                         replacement != IntPtr.Zero)
                {
                    try
                    {
                        string? text = Marshal.PtrToStringUni(replacement);
                        if (!string.IsNullOrEmpty(text))
                        {
                            suggestions.Add(new SpellCheckSuggestion(text!));
                        }
                    }
                    finally
                    {
                        Marshal.FreeCoTaskMem(replacement);
                    }
                }

                if (suggestions.Count < suggestionLimit)
                {
                    AppendSuggestions(checker, word, suggestionLimit, suggestions);
                }

                // A known replacement is a contextual error (a real word in the wrong place). Other actions stay ordinary spelling.
                SpellCheckKind kind = action == WindowsSpellCheckerNative.CORRECTIVE_ACTION_REPLACE
                    ? SpellCheckKind.Contextual
                    : SpellCheckKind.Spelling;
                issues.Add(new SpellCheckIssue(
                    kind,
                    index,
                    span,
                    word,
                    culture,
                    Id,
                    suggestions,
                    string.Empty));
            }
            finally
            {
                Release(error);
            }
        }
    }

    private static void AppendSuggestions(ISpellChecker checker, string word, int suggestionLimit, List<SpellCheckSuggestion> suggestions)
    {
        int hr = checker.Suggest(word, out ISpellEnumString enumeration);
        if (WindowsSpellCheckerNative.Failed(hr) || enumeration == null)
        {
            return;
        }

        try
        {
            while (suggestions.Count < suggestionLimit &&
                   WindowsSpellCheckerNative.TryReadString(enumeration, out string suggestion))
            {
                if (!AlreadySuggested(suggestions, suggestion))
                {
                    suggestions.Add(new SpellCheckSuggestion(suggestion));
                }
            }
        }
        finally
        {
            Release(enumeration);
        }
    }

    private static bool AlreadySuggested(List<SpellCheckSuggestion> suggestions, string text)
    {
        for (int i = 0; i < suggestions.Count; i++)
        {
            if (string.Equals(suggestions[i].Replacement, text, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    private ISpellChecker? Checker(string language)
    {
        if (_checkers.TryGetValue(language, out ISpellChecker? cached))
        {
            return cached;
        }

        if (!EnsureFactory() || _factory == null)
        {
            return null;
        }

        int supported = _factory.IsSupported(language, out bool isSupported);
        if (WindowsSpellCheckerNative.Failed(supported) || !isSupported)
        {
            return null;
        }

        int hr = _factory.CreateSpellChecker(language, out ISpellChecker created);
        if (WindowsSpellCheckerNative.Failed(hr) || created == null)
        {
            return null;
        }

        _checkers.Add(language, created);
        return created;
    }

    private bool EnsureFactory()
    {
        if (_factory != null)
        {
            return true;
        }

        if (_factoryFailed)
        {
            return false;
        }

        try
        {
            Type? type = Type.GetTypeFromCLSID(typeof(SpellCheckerFactoryCoClass).GUID);
            object? created = type == null ? null : Activator.CreateInstance(type);
            _factory = created as ISpellCheckerFactory;
            if (_factory == null)
            {
                _factoryFailed = true;
                return false;
            }

            return true;
        }
        catch (COMException)
        {
            _factoryFailed = true;
            return false;
        }
        catch (InvalidCastException)
        {
            _factoryFailed = true;
            return false;
        }
        catch (TypeLoadException)
        {
            _factoryFailed = true;
            return false;
        }
        catch (FileNotFoundException)
        {
            _factoryFailed = true;
            return false;
        }
        catch (PlatformNotSupportedException)
        {
            _factoryFailed = true;
            return false;
        }
    }

    private static CultureInfo? TryCulture(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        try
        {
            return CultureInfo.GetCultureInfo(name);
        }
        catch (CultureNotFoundException)
        {
            return null;
        }
    }

    private static void Release(object? com)
    {
        if (com != null && Marshal.IsComObject(com))
        {
            Marshal.ReleaseComObject(com);
        }
    }

    private static IEnumerable<TextPiece> Split(string text)
    {
        int start = 0;
        for (int i = 0; i < text.Length; i++)
        {
            bool newline = text[i] == '\n';
            bool boundary = newline || ((i - start) >= 4000 && char.IsWhiteSpace(text[i]));
            if (!boundary)
            {
                continue;
            }

            yield return new TextPiece(start, i - start);
            start = i + (newline ? 1 : 0);
            if (!newline)
            {
                start = i;
            }
        }

        if (start <= text.Length)
        {
            yield return new TextPiece(start, text.Length - start);
        }
    }

    private readonly struct TextPiece
    {
        public TextPiece(int start, int length)
        {
            Start = start;
            Length = length;
        }

        public int Start { get; }

        public int Length { get; }
    }
}
