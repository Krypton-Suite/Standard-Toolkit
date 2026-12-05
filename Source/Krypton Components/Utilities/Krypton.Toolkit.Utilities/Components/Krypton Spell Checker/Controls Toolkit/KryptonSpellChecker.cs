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
/// Checks spelling, and optional grammar, for editable controls.
/// Continuous, on-demand, and validation checking are independent. Any of them can be turned off.
/// The component does not change text unless <see cref="ApplySuggestion"/> is called, and it does not block validation.
/// Spelling uses the Windows proofing tools for languages installed on the machine. Grammar runs only when
/// <see cref="GrammarEndpoint"/> is set or a grammar provider is registered, and then the text is sent only to that endpoint.
/// Call this component on the UI thread that owns the controls. <see cref="CheckTextAsync(string, CultureInfo?, CancellationToken)"/> may be called from any thread.
/// </summary>
[ToolboxItem(true)]
[DesignerCategory(@"Component")]
[DefaultProperty(nameof(Language))]
[DefaultEvent(nameof(CheckCompleted))]
[ProvideProperty("SpellCheckEnabled", typeof(Control))]
[ProvideProperty("ContinuousChecking", typeof(Control))]
[ProvideProperty("OnDemandChecking", typeof(Control))]
[ProvideProperty("ValidationChecking", typeof(Control))]
[ProvideProperty("Language", typeof(Control))]
[Description(@"Checks spelling and optional grammar for registered editable controls.")]
public partial class KryptonSpellChecker : Component, IExtenderProvider
{
    private readonly Dictionary<Control, SpellBinding> _bindings = new Dictionary<Control, SpellBinding>();
    private readonly List<ISpellCheckProvider> _spellingProviders = new List<ISpellCheckProvider>();
    private readonly List<Func<Control, ISpellCheckerControlAdapter?>> _adapterFactories = new List<Func<Control, ISpellCheckerControlAdapter?>>();
    private readonly SpellCheckWordList _personal = new SpellCheckWordList();
    private readonly SpellCheckWordList _custom = new SpellCheckWordList();
    private readonly Dictionary<string, HunspellLexicon> _lexicons = new Dictionary<string, HunspellLexicon>(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, LoadedKdic> _kdicFiles = new Dictionary<string, LoadedKdic>(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _userCustomWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    private readonly SpellCheckWordList _sessionIgnored = new SpellCheckWordList();
    private KryptonSpellCheckerStrings _strings = new KryptonSpellCheckerStrings();
    private WindowsSpellCheckProvider? _windows;
    private LanguageToolGrammarProvider? _ownedGrammar;
    private IGrammarCheckProvider? _grammarProvider;
    private bool _continuousChecking = true;
    private bool _onDemandChecking = true;
    private bool _validationChecking = true;
    private bool _spellingEnabled = true;
    private bool _grammarEnabled;
    private bool _automaticLanguageDetection;
    private bool _useWindowsSpellChecker = true;
    private string _language = string.Empty;
    private string _grammarEndpoint = string.Empty;
    private int _debounceInterval = 400;
    private int _suggestionLimit = 8;
    private int _dictionaryVersion;
    private bool _disposed;

    /// <summary>Initializes a new instance of the <see cref="KryptonSpellChecker"/> class.</summary>
    public KryptonSpellChecker()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="KryptonSpellChecker"/> class and adds it to <paramref name="container"/>.</summary>
    /// <param name="container">The container, or null.</param>
    public KryptonSpellChecker(IContainer? container) => container?.Add(this);

    /// <summary>
    /// Gets the application-wide checker used when <see cref="KryptonManager.GlobalSpellCheck"/> is enabled.
    /// Load dictionaries and handle events on this instance. Call it on the UI thread.
    /// </summary>
    public static KryptonSpellChecker Global => KryptonSpellCheckGlobal.Checker;

    /// <summary>Enables a supported editor or grid for the application-wide checker.</summary>
    /// <param name="control">The control to consider.</param>
    /// <returns>True when the control was registered.</returns>
    internal bool TryEnableForGlobal(Control control)
    {
        ISpellCheckerControlAdapter? adapter = control is DataGridView ? null : CreateAdapter(control);
        if (!(control is DataGridView) && (adapter == null || !adapter.CanCheck))
        {
            return false;
        }

        SetSpellCheckEnabled(control, true);
        return GetSpellCheckEnabled(control);
    }

    /// <summary>Occurs when a check finishes. One event is raised per pass.</summary>
    [Category(@"Spell Checking")]
    [Description(@"Occurs when a spelling or grammar check finishes.")]
    public event EventHandler<SpellCheckCompletedEventArgs>? CheckCompleted;

    /// <summary>Occurs when the diagnostics drawn on a control change. Validation does not raise this event.</summary>
    [Category(@"Spell Checking")]
    [Description(@"Occurs when the diagnostics shown on a control change.")]
    public event EventHandler<SpellCheckDiagnosticsEventArgs>? DiagnosticsChanged;

    /// <summary>Occurs when a provider fails. The message does not include document text.</summary>
    [Category(@"Spell Checking")]
    [Description(@"Occurs when a spelling or grammar provider fails.")]
    public event EventHandler<SpellCheckProviderErrorEventArgs>? ProviderError;

    /// <summary>Gets or sets a value indicating that text is checked after <see cref="DebounceInterval"/> milliseconds of idle typing.</summary>
    [Category(@"Spell Checking")]
    [Description(@"Check text as the user types.")]
    [DefaultValue(true)]
    public bool ContinuousChecking
    {
        get => _continuousChecking;
        set
        {
            _continuousChecking = value;
            if (value)
            {
                ScheduleGrids();
            }
        }
    }

    /// <summary>Gets or sets a value indicating that <see cref="CheckAsync(Control, CancellationToken)"/> and <see cref="CheckTextAsync(string, CultureInfo?, CancellationToken)"/> run.</summary>
    [Category(@"Spell Checking")]
    [Description(@"Allow CheckAsync and CheckTextAsync.")]
    [DefaultValue(true)]
    public bool OnDemandChecking
    {
        get => _onDemandChecking;
        set => _onDemandChecking = value;
    }

    /// <summary>Gets or sets a value indicating that <see cref="ValidateAsync(Control, CancellationToken)"/> runs. Validation never changes text or adornments.</summary>
    [Category(@"Spell Checking")]
    [Description(@"Allow ValidateAsync. Validation does not change text or adornments.")]
    [DefaultValue(true)]
    public bool ValidationChecking
    {
        get => _validationChecking;
        set => _validationChecking = value;
    }

    /// <summary>Gets or sets a value indicating that spelling runs when a check is allowed.</summary>
    [Category(@"Spell Checking")]
    [Description(@"Run spelling analysis.")]
    [DefaultValue(true)]
    public bool SpellingEnabled
    {
        get => _spellingEnabled;
        set => _spellingEnabled = value;
    }

    /// <summary>Gets or sets a value indicating that grammar runs when a provider is configured. Spelling does not require this.</summary>
    [Category(@"Spell Checking")]
    [Description(@"Run grammar analysis when a grammar provider is configured.")]
    [DefaultValue(false)]
    public bool GrammarEnabled
    {
        get => _grammarEnabled;
        set => _grammarEnabled = value;
    }

    /// <summary>
    /// Gets or sets the default language name, such as <c>en-GB</c>. Empty means no language is selected.
    /// A culture name is not a dictionary. The Windows provider only checks languages that have proofing tools installed.
    /// </summary>
    [Category(@"Spell Checking")]
    [Description(@"Default language name, such as en-GB. Empty selects no language.")]
    [DefaultValue("")]
    public string Language
    {
        get => _language;
        set => _language = value ?? string.Empty;
    }

    /// <summary>Gets or sets the idle time, in milliseconds, before continuous checking runs.</summary>
    [Category(@"Spell Checking")]
    [Description(@"Milliseconds to wait after typing before a continuous check.")]
    [DefaultValue(400)]
    public int DebounceInterval
    {
        get => _debounceInterval;
        set
        {
            if (value < 0)
            {
                ThrowHelper.ThrowArgumentOutOfRangeException(nameof(value));
            }

            _debounceInterval = value;
        }
    }

    /// <summary>Gets or sets the maximum number of suggestions stored on each issue.</summary>
    [Category(@"Spell Checking")]
    [Description(@"Maximum suggestions stored on each issue.")]
    [DefaultValue(8)]
    public int SuggestionLimit
    {
        get => _suggestionLimit;
        set
        {
            if (value < 0)
            {
                ThrowHelper.ThrowArgumentOutOfRangeException(nameof(value));
            }

            _suggestionLimit = value;
        }
    }

    /// <summary>
    /// Gets or sets a value indicating that automatic language detection is requested.
    /// An explicit language always wins. Version 120 does not detect language: when this is true and no language is set,
    /// the check reports <see cref="SpellCheckWarning.LanguageDetectionNotAvailable"/> and uses no guessed language.
    /// </summary>
    [Category(@"Spell Checking")]
    [Description(@"Reserved. Version 120 does not detect language and never overrides an explicit language.")]
    [DefaultValue(false)]
    public bool AutomaticLanguageDetection
    {
        get => _automaticLanguageDetection;
        set => _automaticLanguageDetection = value;
    }

    /// <summary>Gets or sets a value indicating that the Windows spell checker is used when no registered provider supports the language.</summary>
    [Category(@"Spell Checking")]
    [Description(@"Use the Windows spell checker for installed proofing languages.")]
    [DefaultValue(true)]
    public bool UseWindowsSpellChecker
    {
        get => _useWindowsSpellChecker;
        set => _useWindowsSpellChecker = value;
    }

    /// <summary>
    /// Gets or sets a LanguageTool-compatible endpoint. Empty disables the built-in grammar client.
    /// Text is sent only to this endpoint, and only when grammar is requested. There is no default server.
    /// </summary>
    [Category(@"Spell Checking")]
    [Description(@"Optional LanguageTool endpoint. Empty sends nothing.")]
    [DefaultValue("")]
    public string GrammarEndpoint
    {
        get => _grammarEndpoint;
        set => _grammarEndpoint = value ?? string.Empty;
    }

    /// <summary>Gets the localisable menu text. This follows the UI language, not the document language.</summary>
    [Category(@"Spell Checking")]
    [Description(@"Menu text. This is independent of the document language.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonSpellCheckerStrings Strings => _strings;

    /// <summary>Gets languages the registered providers can actually check.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IReadOnlyList<SpellCheckLanguageInfo> AvailableLanguages
    {
        get
        {
            var list = new List<SpellCheckLanguageInfo>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (_useWindowsSpellChecker && !InDesigner)
            {
                AddLanguages(list, seen, WindowsProvider, null);
            }

            for (int i = 0; i < _spellingProviders.Count; i++)
            {
                AddLanguages(list, seen, _spellingProviders[i], null);
            }

            IGrammarCheckProvider? grammar = ResolveGrammar(discover: false);
            if (grammar != null && grammar.IsConfigured)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    SpellCheckLanguageInfo info = list[i];
                    if (grammar.SupportsLanguage(info.Culture))
                    {
                        list[i] = new SpellCheckLanguageInfo(info.Culture, info.Spelling, info.Suggestions, true, info.SpellingProviderId, grammar.Id);
                    }
                }
            }

            return list;
        }
    }

    /// <inheritdoc />
    public bool CanExtend(object extendee) =>
        extendee is Control control && (control is DataGridView || CreateAdapter(control) != null);

    /// <summary>Gets a value indicating that <paramref name="control"/> is registered for checking.</summary>
    /// <param name="control">The control.</param>
    /// <returns>True when checking is enabled.</returns>
    [ExtenderProvidedProperty]
    [Category(@"Spell Checking")]
    [Description(@"Enables spell checking for this control.")]
    [DefaultValue(false)]
    public bool GetSpellCheckEnabled(Control control) =>
        control != null && _bindings.TryGetValue(control, out SpellBinding? binding) && binding.Enabled;

    /// <summary>Enables or disables checking for <paramref name="control"/>.</summary>
    /// <param name="control">The control.</param>
    /// <param name="value">True to register the control.</param>
    public void SetSpellCheckEnabled(Control control, bool value)
    {
        ThrowHelper.ThrowIfNull(control);
        SpellBinding binding = BindingFor(control);
        binding.Enabled = value;
        if (value && !InDesigner)
        {
            Attach(binding);
        }
        else
        {
            DetachSurface(binding);
        }
    }

    /// <summary>Gets the continuous-checking override for <paramref name="control"/>.</summary>
    /// <param name="control">The control.</param>
    /// <returns>The override. <see cref="SpellCheckTriState.Inherit"/> uses <see cref="ContinuousChecking"/>.</returns>
    [ExtenderProvidedProperty]
    [Category(@"Spell Checking")]
    [Description(@"Continuous checking override for this control.")]
    [DefaultValue(SpellCheckTriState.Inherit)]
    public SpellCheckTriState GetContinuousChecking(Control control) =>
        control != null && _bindings.TryGetValue(control, out SpellBinding? binding) ? binding.Continuous : SpellCheckTriState.Inherit;

    /// <summary>Sets the continuous-checking override for <paramref name="control"/>.</summary>
    /// <param name="control">The control.</param>
    /// <param name="value">The override.</param>
    public void SetContinuousChecking(Control control, SpellCheckTriState value)
    {
        ThrowHelper.ThrowIfNull(control);
        BindingFor(control).Continuous = value;
    }

    /// <summary>Gets the on-demand override for <paramref name="control"/>.</summary>
    /// <param name="control">The control.</param>
    /// <returns>The override.</returns>
    [ExtenderProvidedProperty]
    [Category(@"Spell Checking")]
    [Description(@"On-demand checking override for this control.")]
    [DefaultValue(SpellCheckTriState.Inherit)]
    public SpellCheckTriState GetOnDemandChecking(Control control) =>
        control != null && _bindings.TryGetValue(control, out SpellBinding? binding) ? binding.OnDemand : SpellCheckTriState.Inherit;

    /// <summary>Sets the on-demand override for <paramref name="control"/>.</summary>
    /// <param name="control">The control.</param>
    /// <param name="value">The override.</param>
    public void SetOnDemandChecking(Control control, SpellCheckTriState value)
    {
        ThrowHelper.ThrowIfNull(control);
        BindingFor(control).OnDemand = value;
    }

    /// <summary>Gets the validation override for <paramref name="control"/>.</summary>
    /// <param name="control">The control.</param>
    /// <returns>The override.</returns>
    [ExtenderProvidedProperty]
    [Category(@"Spell Checking")]
    [Description(@"Validation checking override for this control.")]
    [DefaultValue(SpellCheckTriState.Inherit)]
    public SpellCheckTriState GetValidationChecking(Control control) =>
        control != null && _bindings.TryGetValue(control, out SpellBinding? binding) ? binding.Validation : SpellCheckTriState.Inherit;

    /// <summary>Sets the validation override for <paramref name="control"/>.</summary>
    /// <param name="control">The control.</param>
    /// <param name="value">The override.</param>
    public void SetValidationChecking(Control control, SpellCheckTriState value)
    {
        ThrowHelper.ThrowIfNull(control);
        BindingFor(control).Validation = value;
    }

    /// <summary>Gets the language override for <paramref name="control"/>. Empty inherits <see cref="Language"/>.</summary>
    /// <param name="control">The control.</param>
    /// <returns>The culture name, or empty.</returns>
    [ExtenderProvidedProperty]
    [Category(@"Spell Checking")]
    [Description(@"Language override. Empty inherits the component language.")]
    [DefaultValue("")]
    public string GetLanguage(Control control) =>
        control != null && _bindings.TryGetValue(control, out SpellBinding? binding) ? binding.Language : string.Empty;

    /// <summary>Sets the language override for <paramref name="control"/>.</summary>
    /// <param name="control">The control.</param>
    /// <param name="value">A culture name such as <c>en-US</c>, or empty to inherit.</param>
    public void SetLanguage(Control control, string? value)
    {
        ThrowHelper.ThrowIfNull(control);
        BindingFor(control).Language = value ?? string.Empty;
    }

    /// <summary>Gets the diagnostics currently shown on <paramref name="control"/>.</summary>
    /// <param name="control">The control.</param>
    /// <returns>The issues. Empty when the control is not registered. Validation does not fill this list.</returns>
    public IReadOnlyList<SpellCheckIssue> GetIssues(Control control)
    {
        ThrowHelper.ThrowIfNull(control);
        if (!_bindings.TryGetValue(control, out SpellBinding? binding))
        {
            return Array.Empty<SpellCheckIssue>();
        }

        return binding.Issues.ToArray();
    }

    /// <summary>Registers a spelling provider. The first provider that supports a language is used before the Windows provider.</summary>
    /// <param name="provider">The provider. The component does not dispose it.</param>
    public void RegisterSpellingProvider(ISpellCheckProvider provider)
    {
        ThrowHelper.ThrowIfNull(provider);
        _spellingProviders.Add(provider);
    }

    /// <summary>Registers the grammar provider. A missing provider never blocks spelling.</summary>
    /// <param name="provider">The provider. The component does not dispose it. Null clears a previously registered provider.</param>
    public void RegisterGrammarProvider(IGrammarCheckProvider? provider) => _grammarProvider = provider;

    /// <summary>
    /// Registers an adapter factory. The most recently registered factory is asked first.
    /// Return null to let another factory or a built-in adapter handle the control.
    /// </summary>
    /// <param name="factory">The factory.</param>
    public void RegisterAdapter(Func<Control, ISpellCheckerControlAdapter?> factory)
    {
        ThrowHelper.ThrowIfNull(factory);
        _adapterFactories.Add(factory);
    }

    /// <summary>Checks <paramref name="control"/> on demand and updates adornments. This does not change the text.</summary>
    /// <param name="control">A registered control.</param>
    /// <param name="cancellationToken">Cancels the check.</param>
    /// <returns>The result. <see cref="SpellCheckStatus.Disabled"/> when on-demand checking is off.</returns>
    public Task<SpellCheckResult> CheckAsync(Control control, CancellationToken cancellationToken = default) =>
        CheckAsync(control, null, cancellationToken);

    /// <summary>Checks <paramref name="control"/> on demand using <paramref name="request"/>.</summary>
    /// <param name="control">A registered control.</param>
    /// <param name="request">Optional language, spelling, grammar, range, and suggestion limit. This does not bypass a disabled mode.</param>
    /// <param name="cancellationToken">Cancels the check.</param>
    /// <returns>The result.</returns>
    public Task<SpellCheckResult> CheckAsync(Control control, SpellCheckRequest? request, CancellationToken cancellationToken = default) =>
        CheckControlAsync(control, request, SpellCheckEntry.OnDemand, apply: true, force: false, cancellationToken);

    /// <summary>Checks <paramref name="text"/> on demand.</summary>
    /// <param name="text">The text. Null is treated as empty.</param>
    /// <param name="language">The language. Null uses <see cref="Language"/>.</param>
    /// <param name="cancellationToken">Cancels the check.</param>
    /// <returns>The result.</returns>
    public Task<SpellCheckResult> CheckTextAsync(string? text, CultureInfo? language, CancellationToken cancellationToken = default) =>
        CheckTextAsync(text, language == null ? null : new SpellCheckRequest { Language = language }, cancellationToken);

    /// <summary>Checks <paramref name="text"/> on demand, including language spans when <paramref name="request"/> has them.</summary>
    /// <param name="text">The text. Null is treated as empty.</param>
    /// <param name="request">Optional options.</param>
    /// <param name="cancellationToken">Cancels the check.</param>
    /// <returns>The result.</returns>
    public Task<SpellCheckResult> CheckTextAsync(string? text, SpellCheckRequest? request, CancellationToken cancellationToken = default) =>
        CheckTextCoreAsync(text ?? string.Empty, request, SpellCheckEntry.OnDemand, cancellationToken);

    /// <summary>Checks the whole control for validation. The text and adornments are left unchanged.</summary>
    /// <param name="control">A registered control.</param>
    /// <param name="cancellationToken">Cancels the check.</param>
    /// <returns>The result. The caller decides whether validation succeeds.</returns>
    public Task<SpellCheckResult> ValidateAsync(Control control, CancellationToken cancellationToken = default) =>
        ValidateAsync(control, null, cancellationToken);

    /// <summary>Checks the whole control for validation using <paramref name="request"/>.</summary>
    /// <param name="control">A registered control.</param>
    /// <param name="request">Optional options.</param>
    /// <param name="cancellationToken">Cancels the check.</param>
    /// <returns>The result.</returns>
    public Task<SpellCheckResult> ValidateAsync(Control control, SpellCheckRequest? request, CancellationToken cancellationToken = default) =>
        CheckControlAsync(control, request, SpellCheckEntry.Validation, apply: false, force: true, cancellationToken);

    /// <summary>Checks the control again, ignoring the unchanged-text cache.</summary>
    /// <param name="control">A registered control.</param>
    /// <param name="cancellationToken">Cancels the check.</param>
    /// <returns>The result.</returns>
    public Task<SpellCheckResult> RecheckAsync(Control control, CancellationToken cancellationToken = default)
    {
        ThrowHelper.ThrowIfNull(control);
        if (_bindings.TryGetValue(control, out SpellBinding? binding))
        {
            binding.LastText = null;
        }

        return CheckControlAsync(control, null, SpellCheckEntry.OnDemand, apply: true, force: true, cancellationToken);
    }

    /// <summary>Replaces <paramref name="issue"/> with <paramref name="suggestion"/> and refreshes checking when a mode is on.</summary>
    /// <param name="control">The control.</param>
    /// <param name="issue">The diagnostic to replace.</param>
    /// <param name="suggestion">The suggestion to apply.</param>
    public void ApplySuggestion(Control control, SpellCheckIssue issue, SpellCheckSuggestion suggestion)
    {
        ThrowHelper.ThrowIfNull(control);
        ThrowHelper.ThrowIfNull(issue);
        ThrowHelper.ThrowIfNull(suggestion);
        if (!_bindings.TryGetValue(control, out SpellBinding? binding) || binding.Adapter == null)
        {
            ThrowHelper.ThrowInvalidOperationException("The control is not registered for spell checking.");
        }

        binding.LastText = null;
        binding.Adapter.Replace(issue.Start, issue.Length, suggestion.Replacement);
        if (!IsEnabled(binding.Continuous, _continuousChecking) && IsEnabled(binding.OnDemand, _onDemandChecking))
        {
            Observe(CheckControlAsync(control, null, SpellCheckEntry.OnDemand, apply: true, force: true, CancellationToken.None));
        }
        else if (!IsEnabled(binding.Continuous, _continuousChecking))
        {
            binding.Issues.Clear();
            binding.Adapter.ClearDiagnostics();
            DiagnosticsChanged?.Invoke(this, new SpellCheckDiagnosticsEventArgs(control, binding.Issues.ToArray()));
        }
    }

    /// <summary>
    /// Shows suggestion commands when <paramref name="screenPoint"/> is on a diagnostic.
    /// Returns false when the control has no diagnostic there, so the caller can keep its own menu.
    /// </summary>
    /// <param name="control">The control.</param>
    /// <param name="screenPoint">The menu location in screen coordinates.</param>
    /// <param name="keyboard">True when the menu was opened from the keyboard.</param>
    /// <returns>True when a suggestion menu was shown.</returns>
    public bool TryHandleContextMenu(Control control, Point screenPoint, bool keyboard)
    {
        ThrowHelper.ThrowIfNull(control);
        if (!_bindings.TryGetValue(control, out SpellBinding? binding) || binding.Adapter == null)
        {
            return false;
        }

        int index;
        if (keyboard)
        {
            binding.Adapter.GetSelection(out index, out _);
        }
        else
        {
            index = binding.Adapter.GetCharIndexFromClientPoint(control.PointToClient(screenPoint));
        }

        SpellCheckIssue? issue = IssueAt(binding, index);
        if (issue == null)
        {
            return false;
        }

        if (control is VisualControlBase visual && visual.KryptonContextMenu != null)
        {
            InjectSuggestions(visual.KryptonContextMenu, binding, issue);
            return false;
        }

        ShowSuggestionMenu(control, screenPoint, binding, issue);
        return true;
    }

    /// <summary>Adds <paramref name="word"/> to the personal dictionary for <paramref name="culture"/> only.</summary>
    /// <param name="word">The word.</param>
    /// <param name="culture">The language.</param>
    public void AddToPersonalDictionary(string word, CultureInfo culture) => ChangeList(_personal, word, culture, add: true);

    /// <summary>Removes <paramref name="word"/> from the personal dictionary for <paramref name="culture"/>.</summary>
    /// <param name="word">The word.</param>
    /// <param name="culture">The language.</param>
    public void RemoveFromPersonalDictionary(string word, CultureInfo culture) => ChangeList(_personal, word, culture, add: false);

    /// <summary>Returns true when the personal dictionary for <paramref name="culture"/> contains <paramref name="word"/>.</summary>
    /// <param name="word">The word.</param>
    /// <param name="culture">The language.</param>
    /// <returns>True when the word is present for that culture.</returns>
    public bool IsInPersonalDictionary(string word, CultureInfo culture) => _personal.Contains(word, culture);

    /// <summary>Loads a UTF-8 word list into the personal dictionary for <paramref name="culture"/>.</summary>
    /// <param name="path">The file path.</param>
    /// <param name="culture">The language the file belongs to.</param>
    public void LoadPersonalDictionary(string path, CultureInfo culture)
    {
        _personal.Load(path, culture);
        DictionaryChanged();
    }

    /// <summary>Saves the personal dictionary for <paramref name="culture"/>.</summary>
    /// <param name="path">The file path.</param>
    /// <param name="culture">The language to write.</param>
    public void SavePersonalDictionary(string path, CultureInfo culture) => _personal.Save(path, culture);

    /// <summary>Adds <paramref name="word"/> to the custom dictionary for <paramref name="culture"/> only.</summary>
    /// <param name="word">The word.</param>
    /// <param name="culture">The language.</param>
    public void AddToCustomDictionary(string word, CultureInfo culture)
    {
        ChangeList(_custom, word, culture, add: true);
        _userCustomWords.Add(WordKey(culture, word));
    }

    /// <summary>Removes <paramref name="word"/> from the custom dictionary for <paramref name="culture"/>.</summary>
    /// <param name="word">The word.</param>
    /// <param name="culture">The language.</param>
    public void RemoveFromCustomDictionary(string word, CultureInfo culture)
    {
        ChangeList(_custom, word, culture, add: false);
        _userCustomWords.Remove(WordKey(culture, word));
    }

    /// <summary>Returns true when the custom word list or a loaded Hunspell lexicon for <paramref name="culture"/> accepts <paramref name="word"/>.</summary>
    /// <param name="word">The word.</param>
    /// <param name="culture">The language.</param>
    /// <returns>True when the word is accepted for that culture.</returns>
    public bool IsInCustomDictionary(string word, CultureInfo culture) =>
        _custom.Contains(word, culture) || LexiconAccepts(word, culture);

    /// <summary>
    /// Loads a custom dictionary. <c>.kdic</c> is a Krypton word list. <c>.dic</c> is a Hunspell dictionary and needs a sibling <c>.aff</c> with the same base name.
    /// A <c># culture:</c> header wins over <paramref name="culture"/>. Hunspell words are not written by <see cref="SaveCustomDictionary"/>.
    /// </summary>
    /// <param name="path">The file path.</param>
    /// <param name="culture">The language used when a <c>.kdic</c> file has no header, and the language of a <c>.dic</c> file.</param>
    public void LoadCustomDictionary(string path, CultureInfo culture)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(path);
        ThrowHelper.ThrowIfNull(culture);
        if (IsHunspellDictionary(path))
        {
            LoadHunspell(path, culture);
            return;
        }

        LoadKdic(path, culture);
    }

    /// <summary>
    /// Loads a custom dictionary. A <c>.kdic</c> file must contain a <c># culture:</c> header.
    /// A <c>.dic</c> file uses a culture in its file name (<c>en_GB</c> or <c>en-GB</c>) when that name is a known culture.
    /// </summary>
    /// <param name="path">The file path.</param>
    public void LoadCustomDictionary(string path)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(path);
        if (IsHunspellDictionary(path))
        {
            if (!TryCultureFromFileName(path, out CultureInfo? named) || named == null)
            {
                ThrowHelper.ThrowInvalidOperationException("The Hunspell dictionary file name is not a known culture.");
            }

            LoadHunspell(path, named);
            return;
        }

        if (!SpellCheckWordList.TryReadCulture(path, out CultureInfo? culture) || culture == null)
        {
            ThrowHelper.ThrowInvalidOperationException("The Krypton dictionary has no culture header.");
        }

        LoadKdic(path, culture);
    }

    /// <summary>Drops a dictionary previously loaded from <paramref name="path"/>. Words added with <see cref="AddToCustomDictionary"/> stay.</summary>
    /// <param name="path">The file path passed to <see cref="LoadCustomDictionary(string)"/>.</param>
    public void UnloadCustomDictionary(string path)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(path);
        string full = Path.GetFullPath(path);
        bool changed = false;
        if (_lexicons.Remove(full))
        {
            changed = true;
        }

        if (_kdicFiles.TryGetValue(full, out LoadedKdic? loaded))
        {
            _kdicFiles.Remove(full);
            for (int i = 0; i < loaded.Words.Count; i++)
            {
                string word = loaded.Words[i];
                if (_userCustomWords.Contains(WordKey(loaded.Culture, word)) || KdicStillHas(loaded.Culture, word))
                {
                    continue;
                }

                _custom.Remove(word, loaded.Culture);
            }

            changed = true;
        }

        if (changed)
        {
            DictionaryChanged();
        }
    }

    /// <summary>Saves the custom word list for <paramref name="culture"/> as a Krypton dictionary. Loaded Hunspell files are not rewritten.</summary>
    /// <param name="path">The file path.</param>
    /// <param name="culture">The language to write.</param>
    public void SaveCustomDictionary(string path, CultureInfo culture) => _custom.Save(path, culture);

    /// <summary>Ignores <paramref name="word"/> for the rest of this component's lifetime, for <paramref name="culture"/> only.</summary>
    /// <param name="word">The word.</param>
    /// <param name="culture">The language.</param>
    public void IgnoreWord(string word, CultureInfo culture) => ChangeList(_sessionIgnored, word, culture, add: true);

    /// <summary>Ignores <paramref name="word"/> on <paramref name="control"/> only, for <paramref name="culture"/> only.</summary>
    /// <param name="control">The control.</param>
    /// <param name="word">The word.</param>
    /// <param name="culture">The language.</param>
    public void IgnoreWord(Control control, string word, CultureInfo culture)
    {
        ThrowHelper.ThrowIfNull(control);
        if (!_bindings.TryGetValue(control, out SpellBinding? binding))
        {
            ThrowHelper.ThrowInvalidOperationException("The control is not registered for spell checking.");
        }

        binding.ControlIgnored.Add(word, culture);
        DictionaryChanged();
    }

    /// <summary>Ignores one diagnostic until the text changes.</summary>
    /// <param name="control">The control.</param>
    /// <param name="issue">The occurrence to ignore.</param>
    public void IgnoreOnce(Control control, SpellCheckIssue issue)
    {
        ThrowHelper.ThrowIfNull(control);
        ThrowHelper.ThrowIfNull(issue);
        if (!_bindings.TryGetValue(control, out SpellBinding? binding))
        {
            ThrowHelper.ThrowInvalidOperationException("The control is not registered for spell checking.");
        }

        binding.IgnoredOnce.Add(issue);
        binding.LastText = null;
        if (IsEnabled(binding.Continuous, _continuousChecking) || IsEnabled(binding.OnDemand, _onDemandChecking))
        {
            Observe(CheckControlAsync(control, null, SpellCheckEntry.OnDemand, apply: true, force: true, CancellationToken.None));
        }
    }

    /// <summary>Clears session ignore words.</summary>
    public void ClearIgnoredWords()
    {
        _sessionIgnored.Clear();
        DictionaryChanged();
    }

    /// <summary>Clears ignore words and one-off ignores for <paramref name="control"/>.</summary>
    /// <param name="control">The control.</param>
    public void ClearIgnoredWords(Control control)
    {
        ThrowHelper.ThrowIfNull(control);
        if (_bindings.TryGetValue(control, out SpellBinding? binding))
        {
            binding.ControlIgnored.Clear();
            binding.IgnoredOnce.Clear();
            DictionaryChanged();
        }
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing && !_disposed)
        {
            _disposed = true;
            var controls = new List<Control>(_bindings.Keys);
            for (int i = 0; i < controls.Count; i++)
            {
                if (_bindings.TryGetValue(controls[i], out SpellBinding? binding))
                {
                    binding.Cancel?.Cancel();
                    DetachSurface(binding);
                }
            }

            _bindings.Clear();
            _windows?.Dispose();
            _windows = null;
            _ownedGrammar?.Dispose();
            _ownedGrammar = null;
        }

        base.Dispose(disposing);
    }

    private bool ShouldSerializeStrings() => !_strings.IsDefault;

    private void ResetStrings() => _strings.Reset();

    private WindowsSpellCheckProvider WindowsProvider => _windows ??= new WindowsSpellCheckProvider();

    private bool InDesigner => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private async Task<SpellCheckResult> CheckControlAsync(
        Control control,
        SpellCheckRequest? request,
        SpellCheckEntry entry,
        bool apply,
        bool force,
        CancellationToken cancellationToken)
    {
        ThrowHelper.ThrowIfNull(control);
        if (control.InvokeRequired)
        {
            var invoked = (Task<SpellCheckResult>)control.Invoke(
                new Func<Task<SpellCheckResult>>(() => CheckControlAsync(control, request, entry, apply, force, cancellationToken)));
            return await invoked.ConfigureAwait(true);
        }

        if (_disposed)
        {
            return SpellCheckResult.Create(SpellCheckStatus.Cancelled, null, null, false, false, null);
        }

        if (!_bindings.TryGetValue(control, out SpellBinding? binding) || !binding.Enabled)
        {
            return SpellCheckResult.Create(SpellCheckStatus.Disabled, null, null, false, false, null);
        }

        if (binding.IsGrid)
        {
            if (!IsEntryEnabled(binding, entry))
            {
                return Finish(control, binding, SpellCheckResult.Create(SpellCheckStatus.Disabled, null, null, false, false, null), entry, apply: false);
            }

            await CheckGridAsync(binding, cancellationToken).ConfigureAwait(true);
            return Finish(
                control,
                binding,
                SpellCheckResult.Create(SpellCheckStatus.Completed, null, null, _spellingEnabled, false, null),
                entry,
                apply: false);
        }

        if (binding.Adapter == null)
        {
            return SpellCheckResult.Create(SpellCheckStatus.Disabled, null, null, false, false, null);
        }

        if (!IsEntryEnabled(binding, entry))
        {
            return Finish(control, binding, SpellCheckResult.Create(SpellCheckStatus.Disabled, null, null, false, false, null), entry, apply: false);
        }

        if (!binding.Adapter.CanCheck)
        {
            if (apply)
            {
                ClearShownIssues(binding);
            }

            return Finish(control, binding, SpellCheckResult.Create(SpellCheckStatus.Disabled, null, null, false, false, null), entry, apply: false);
        }

        if (!TryResolveLanguage(binding.Language, out CultureInfo? controlLanguage, out bool invalid) || invalid)
        {
            if (request?.Language == null)
            {
                var unavailable = SpellCheckResult.Create(
                    SpellCheckStatus.Unavailable,
                    null,
                    new[] { SpellCheckWarning.LanguageUnavailable },
                    false,
                    false,
                    null);
                return Finish(control, binding, unavailable, entry, apply: false);
            }

            controlLanguage = null;
        }

        if (!TryResolveLanguage(_language, out CultureInfo? componentLanguage, out bool componentInvalid) || componentInvalid)
        {
            if (request?.Language == null && controlLanguage == null)
            {
                var unavailable = SpellCheckResult.Create(
                    SpellCheckStatus.Unavailable,
                    null,
                    new[] { SpellCheckWarning.LanguageUnavailable },
                    false,
                    false,
                    null);
                return Finish(control, binding, unavailable, entry, apply: false);
            }

            componentLanguage = null;
        }

        string text = binding.Adapter.GetText();
        CultureInfo? effective = request?.Language ?? controlLanguage ?? componentLanguage;
        bool spelling = request?.Spelling ?? _spellingEnabled;
        bool grammar = request?.Grammar ?? _grammarEnabled;
        int limit = request?.SuggestionLimit ?? _suggestionLimit;
        if (!force &&
            binding.LastResult != null &&
            string.Equals(binding.LastText, text, StringComparison.Ordinal) &&
            string.Equals(binding.LastCulture, effective?.Name, StringComparison.OrdinalIgnoreCase) &&
            binding.LastVersion == _dictionaryVersion &&
            binding.LastSpelling == spelling &&
            binding.LastGrammar == grammar &&
            binding.LastLimit == limit)
        {
            return binding.LastResult;
        }

        int generation = binding.Generation;
        binding.Cancel?.Cancel();
        binding.Cancel?.Dispose();
        binding.Cancel = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        SpellCheckResult result = await RunAsync(text, request, binding, controlLanguage, componentLanguage, binding.Cancel.Token).ConfigureAwait(true);
        if (_disposed || binding.Control.IsDisposed || binding.Generation != generation)
        {
            return SpellCheckResult.Create(SpellCheckStatus.Cancelled, null, result.Warnings, result.SpellingPerformed, result.GrammarPerformed, result.Language);
        }

        if (result.Status != SpellCheckStatus.Cancelled)
        {
            binding.LastText = text;
            binding.LastCulture = effective?.Name;
            binding.LastVersion = _dictionaryVersion;
            binding.LastSpelling = spelling;
            binding.LastGrammar = grammar;
            binding.LastLimit = limit;
            binding.LastResult = result;
        }

        return Finish(control, binding, result, entry, apply && result.Status != SpellCheckStatus.Cancelled);
    }

    private async Task<SpellCheckResult> CheckTextCoreAsync(string text, SpellCheckRequest? request, SpellCheckEntry entry, CancellationToken cancellationToken)
    {
        if (_disposed)
        {
            return SpellCheckResult.Create(SpellCheckStatus.Cancelled, null, null, false, false, null);
        }

        bool enabled = entry == SpellCheckEntry.Validation ? _validationChecking : _onDemandChecking;
        if (!enabled)
        {
            var disabled = SpellCheckResult.Create(SpellCheckStatus.Disabled, null, null, false, false, null);
            CheckCompleted?.Invoke(this, new SpellCheckCompletedEventArgs(null, disabled, entry));
            return disabled;
        }

        if (!TryResolveLanguage(_language, out CultureInfo? componentLanguage, out bool invalid) || invalid)
        {
            if (request?.Language == null)
            {
                var unavailable = SpellCheckResult.Create(SpellCheckStatus.Unavailable, null, new[] { SpellCheckWarning.LanguageUnavailable }, false, false, null);
                CheckCompleted?.Invoke(this, new SpellCheckCompletedEventArgs(null, unavailable, entry));
                return unavailable;
            }

            componentLanguage = null;
        }

        SpellCheckResult result = await RunAsync(text, request, binding: null, controlLanguage: null, componentLanguage, cancellationToken).ConfigureAwait(true);
        CheckCompleted?.Invoke(this, new SpellCheckCompletedEventArgs(null, result, entry));
        return result;
    }

    private Task<SpellCheckResult> RunAsync(
        string text,
        SpellCheckRequest? request,
        SpellBinding? binding,
        CultureInfo? controlLanguage,
        CultureInfo? componentLanguage,
        CancellationToken cancellationToken)
    {
        CultureInfo? effective = request?.Language ?? controlLanguage ?? componentLanguage;
        var run = new SpellCheckRun
        {
            Text = text,
            Request = request,
            EntryEnabled = true,
            SpellingEnabled = _spellingEnabled,
            GrammarEnabled = _grammarEnabled,
            ControlLanguage = controlLanguage,
            ComponentLanguage = componentLanguage,
            AutomaticLanguageDetection = _automaticLanguageDetection,
            SuggestionLimit = _suggestionLimit,
            SpellingProvider = effective == null ? ResolveAnySpelling() : ResolveSpelling(effective),
            GrammarProvider = ResolveGrammar(discover: true),
            Personal = _personal,
            Custom = _custom,
            CustomAccepts = LexiconAccepts,
            SessionIgnored = _sessionIgnored,
            ControlIgnored = binding?.ControlIgnored,
            IgnoredOnce = binding?.IgnoredOnce
        };

        return SpellCheckPipeline.RunAsync(run, cancellationToken);
    }

    private SpellCheckResult Finish(Control control, SpellBinding binding, SpellCheckResult result, SpellCheckEntry entry, bool apply)
    {
        if (apply && binding.Adapter != null)
        {
            binding.Issues.Clear();
            for (int i = 0; i < result.Issues.Count; i++)
            {
                binding.Issues.Add(result.Issues[i]);
            }

            binding.Adapter.ApplyDiagnostics(binding.Issues);
            DiagnosticsChanged?.Invoke(this, new SpellCheckDiagnosticsEventArgs(control, binding.Issues.ToArray()));
        }

        CheckCompleted?.Invoke(this, new SpellCheckCompletedEventArgs(control, result, entry));
        return result;
    }

    private void ClearShownIssues(SpellBinding binding)
    {
        if (binding.Issues.Count == 0)
        {
            return;
        }

        binding.Issues.Clear();
        binding.Adapter?.ClearDiagnostics();
        DiagnosticsChanged?.Invoke(this, new SpellCheckDiagnosticsEventArgs(binding.Control, Array.Empty<SpellCheckIssue>()));
    }

    private ISpellCheckProvider? ResolveSpelling(CultureInfo culture)
    {
        for (int i = 0; i < _spellingProviders.Count; i++)
        {
            ISpellCheckProvider provider = _spellingProviders[i];
            if (provider.IsAvailable && provider.SupportsLanguage(culture))
            {
                return provider;
            }
        }

        if (_useWindowsSpellChecker && !InDesigner)
        {
            WindowsSpellCheckProvider windows = WindowsProvider;
            if (windows.IsAvailable && windows.SupportsLanguage(culture))
            {
                return windows;
            }
        }

        return null;
    }

    private ISpellCheckProvider? ResolveAnySpelling()
    {
        if (_spellingProviders.Count > 0)
        {
            return _spellingProviders[0];
        }

        return _useWindowsSpellChecker && !InDesigner ? WindowsProvider : null;
    }

    private IGrammarCheckProvider? ResolveGrammar(bool discover)
    {
        if (_grammarProvider != null)
        {
            return _grammarProvider;
        }

        if (string.IsNullOrWhiteSpace(_grammarEndpoint) || InDesigner)
        {
            return null;
        }

        _ownedGrammar ??= new LanguageToolGrammarProvider();
        _ownedGrammar.Endpoint = _grammarEndpoint;
        if (discover)
        {
            return _ownedGrammar;
        }

        return _ownedGrammar;
    }

    private void AddLanguages(List<SpellCheckLanguageInfo> list, HashSet<string> seen, ISpellCheckProvider provider, IGrammarCheckProvider? grammar)
    {
        if (!provider.IsAvailable)
        {
            return;
        }

        IReadOnlyList<CultureInfo> cultures;
        try
        {
            cultures = provider.GetSupportedLanguages();
        }
        catch
        {
            ProviderError?.Invoke(this, new SpellCheckProviderErrorEventArgs("The spelling provider could not list languages.", provider.Id));
            return;
        }

        for (int i = 0; i < cultures.Count; i++)
        {
            CultureInfo culture = cultures[i];
            if (!seen.Add(culture.Name))
            {
                continue;
            }

            bool grammarSupported = grammar != null && grammar.SupportsLanguage(culture);
            list.Add(new SpellCheckLanguageInfo(culture, true, true, grammarSupported, provider.Id, grammarSupported ? grammar!.Id : string.Empty));
        }
    }

    private static bool TryResolveLanguage(string? name, out CultureInfo? culture, out bool invalid)
    {
        culture = null;
        invalid = false;
        if (string.IsNullOrWhiteSpace(name))
        {
            return true;
        }

        try
        {
            culture = CultureInfo.GetCultureInfo(name!.Trim());
        }
        catch (CultureNotFoundException)
        {
            invalid = true;
            return false;
        }

        if (!IsKnownCulture(culture))
        {
            culture = null;
            invalid = true;
            return false;
        }

        return true;
    }

    private static bool IsKnownCulture(CultureInfo culture)
    {
        if (culture == null || string.IsNullOrEmpty(culture.Name) || culture.Equals(CultureInfo.InvariantCulture))
        {
            return false;
        }

        CultureInfo[] known = CultureInfo.GetCultures(CultureTypes.SpecificCultures | CultureTypes.NeutralCultures);
        for (int i = 0; i < known.Length; i++)
        {
            if (string.Equals(known[i].Name, culture.Name, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsEnabled(SpellCheckTriState control, bool component) =>
        control == SpellCheckTriState.Enabled || (control == SpellCheckTriState.Inherit && component);

    private bool IsEntryEnabled(SpellBinding binding, SpellCheckEntry entry)
    {
        switch (entry)
        {
            case SpellCheckEntry.Continuous:
                return IsEnabled(binding.Continuous, _continuousChecking);
            case SpellCheckEntry.Validation:
                return IsEnabled(binding.Validation, _validationChecking);
            default:
                return IsEnabled(binding.OnDemand, _onDemandChecking);
        }
    }

    private SpellBinding BindingFor(Control control)
    {
        if (!_bindings.TryGetValue(control, out SpellBinding? binding))
        {
            binding = new SpellBinding(control);
            _bindings.Add(control, binding);
        }

        return binding;
    }

    private ISpellCheckerControlAdapter? CreateAdapter(Control control)
    {
        for (int i = _adapterFactories.Count - 1; i >= 0; i--)
        {
            ISpellCheckerControlAdapter? created = _adapterFactories[i](control);
            if (created != null)
            {
                return created;
            }
        }

        switch (control)
        {
            case KryptonRichTextBox rich:
                return new KryptonRichTextBoxSpellCheckAdapter(rich);
            case KryptonTextBox textBox:
                return new KryptonTextBoxSpellCheckAdapter(textBox);
            case KryptonComboBox combo:
                return new KryptonComboBoxSpellCheckAdapter(combo);
            case DataGridViewTextBoxEditingControl editor:
                return new TextBoxSpellCheckAdapter(editor);
            default:
                return null;
        }
    }

    private void Attach(SpellBinding binding)
    {
        if (binding.Attached || _disposed)
        {
            return;
        }

        if (binding.Control is DataGridView grid)
        {
            binding.IsGrid = true;
            binding.Grid = grid;
            grid.EditingControlShowing += OnEditingControlShowing;
            grid.CellEndEdit += OnCellEndEdit;
            grid.CellPainting += OnGridCellPainting;
            grid.Scroll += OnGridScroll;
            grid.CellValueChanged += OnGridCellValueChanged;
            binding.Attached = true;
            ScheduleGrid(binding);
            return;
        }

        ISpellCheckerControlAdapter? adapter = CreateAdapter(binding.Control);
        if (adapter == null)
        {
            return;
        }

        binding.Adapter = adapter;
        adapter.TextChanged += OnTextChanged;
        binding.Control.Disposed += OnControlDisposed;
        HookSurface(binding, attach: true);
        binding.Attached = true;
        if (IsEnabled(binding.Continuous, _continuousChecking) && adapter.CanCheck && adapter.GetText().Length > 0)
        {
            RestartDebounce(binding);
        }
    }

    private void DetachSurface(SpellBinding binding)
    {
        if (!binding.Attached)
        {
            return;
        }

        binding.Cancel?.Cancel();
        binding.Timer?.Stop();
        binding.Timer?.Dispose();
        binding.Timer = null;
        if (binding.Grid != null)
        {
            binding.Grid.EditingControlShowing -= OnEditingControlShowing;
            binding.Grid.CellEndEdit -= OnCellEndEdit;
            binding.Grid.CellPainting -= OnGridCellPainting;
            binding.Grid.Scroll -= OnGridScroll;
            binding.Grid.CellValueChanged -= OnGridCellValueChanged;
            if (binding.GridEditor != null && _bindings.TryGetValue(binding.GridEditor, out SpellBinding? editor))
            {
                editor.Enabled = false;
                DetachSurface(editor);
            }
        }

        if (binding.Adapter != null)
        {
            binding.Adapter.TextChanged -= OnTextChanged;
            binding.Adapter.ClearDiagnostics();
        }

        binding.Control.Disposed -= OnControlDisposed;
        HookSurface(binding, attach: false);
        binding.TextWindow?.Detach();
        binding.TextWindow = null;
        RemoveInjected(binding);
        binding.Adapter = null;
        binding.Attached = false;
        binding.Issues.Clear();
    }

    private void HookSurface(SpellBinding binding, bool attach)
    {
        Control control = binding.Control;
        if (control is KryptonRichTextBox rich)
        {
            if (attach)
            {
                rich.TextSurfacePaint += OnSurfacePaint;
                rich.TextContextMenuOpening += OnContextMenu;
            }
            else
            {
                rich.TextSurfacePaint -= OnSurfacePaint;
                rich.TextContextMenuOpening -= OnContextMenu;
            }
        }
        else if (control is KryptonTextBox textBox)
        {
            if (attach)
            {
                textBox.TextSurfacePaint += OnSurfacePaint;
                textBox.TextContextMenuOpening += OnContextMenu;
            }
            else
            {
                textBox.TextSurfacePaint -= OnSurfacePaint;
                textBox.TextContextMenuOpening -= OnContextMenu;
            }
        }
        else if (control is KryptonComboBox combo)
        {
            if (attach)
            {
                combo.TextSurfacePaint += OnSurfacePaint;
                combo.ClosedTextPaint += OnClosedTextPaint;
                combo.TextContextMenuOpening += OnContextMenu;
            }
            else
            {
                combo.TextSurfacePaint -= OnSurfacePaint;
                combo.ClosedTextPaint -= OnClosedTextPaint;
                combo.TextContextMenuOpening -= OnContextMenu;
            }
        }
        else if (control is TextBox)
        {
            if (attach)
            {
                binding.TextWindow = new SpellCheckTextWindow(this, control);
            }
            else
            {
                binding.TextWindow?.Detach();
                binding.TextWindow = null;
            }
        }
    }

    private void OnTextChanged(object? sender, EventArgs e)
    {
        if (_disposed || sender is not Control control || !_bindings.TryGetValue(control, out SpellBinding? binding) || !binding.Enabled)
        {
            return;
        }

        binding.Generation++;
        binding.IgnoredOnce.Clear();
        binding.Cancel?.Cancel();
        if (binding.Adapter == null || !binding.Adapter.CanCheck)
        {
            ClearShownIssues(binding);
            return;
        }

        if (IsEnabled(binding.Continuous, _continuousChecking))
        {
            RestartDebounce(binding);
        }
    }

    private void RestartDebounce(SpellBinding binding)
    {
        if (binding.Timer == null)
        {
            binding.Timer = new System.Windows.Forms.Timer { Tag = binding };
            binding.Timer.Tick += OnDebounceTick;
        }

        binding.Timer.Interval = Math.Max(1, _debounceInterval);
        binding.Timer.Stop();
        binding.Timer.Start();
    }

    private async void OnDebounceTick(object? sender, EventArgs e)
    {
        if (sender is not System.Windows.Forms.Timer timer || timer.Tag is not SpellBinding binding)
        {
            return;
        }

        timer.Stop();
        try
        {
            await CheckControlAsync(binding.Control, null, SpellCheckEntry.Continuous, apply: true, force: false, CancellationToken.None).ConfigureAwait(true);
        }
        catch (ObjectDisposedException)
        {
        }
    }

    private void OnControlDisposed(object? sender, EventArgs e)
    {
        if (sender is Control control && _bindings.TryGetValue(control, out SpellBinding? binding))
        {
            binding.Cancel?.Cancel();
            DetachSurface(binding);
            _bindings.Remove(control);
        }
    }

    private void OnEditingControlShowing(object? sender, DataGridViewEditingControlShowingEventArgs e)
    {
        if (sender is not DataGridView grid || !_bindings.TryGetValue(grid, out SpellBinding? gridBinding) || e.Control == null)
        {
            return;
        }

        gridBinding.GridEditor = e.Control;
        SetSpellCheckEnabled(e.Control, true);
        if (_bindings.TryGetValue(e.Control, out SpellBinding? editor))
        {
            editor.Language = gridBinding.Language;
            editor.Continuous = gridBinding.Continuous;
            editor.OnDemand = gridBinding.OnDemand;
            editor.Validation = gridBinding.Validation;
        }
    }

    private void OnCellEndEdit(object? sender, DataGridViewCellEventArgs e)
    {
        if (sender is DataGridView grid && _bindings.TryGetValue(grid, out SpellBinding? gridBinding) && gridBinding.GridEditor != null)
        {
            Control editor = gridBinding.GridEditor;
            gridBinding.GridEditor = null;
            SetSpellCheckEnabled(editor, false);
        }
    }

    private void ChangeList(SpellCheckWordList list, string word, CultureInfo culture, bool add)
    {
        if (add)
        {
            list.Add(word, culture);
        }
        else
        {
            list.Remove(word, culture);
        }

        DictionaryChanged();
    }

    private void LoadKdic(string path, CultureInfo fallback)
    {
        string full = Path.GetFullPath(path);
        UnloadCustomDictionary(full);
        CultureInfo culture = fallback;
        if (SpellCheckWordList.TryReadCulture(full, out CultureInfo? header) && header != null)
        {
            culture = header;
        }

        var words = new List<string>();
        foreach (string line in File.ReadLines(full))
        {
            string word = line.Trim();
            if (word.Length == 0 || word[0] == '#')
            {
                continue;
            }

            words.Add(word);
            _custom.Add(word, culture);
        }

        _kdicFiles[full] = new LoadedKdic(culture, words);
        DictionaryChanged();
    }

    private void LoadHunspell(string path, CultureInfo culture)
    {
        string full = Path.GetFullPath(path);
        string affix = Path.ChangeExtension(full, ".aff");
        _lexicons[full] = HunspellLexicon.Load(full, affix, culture);
        DictionaryChanged();
    }

    private bool LexiconAccepts(string word, CultureInfo culture)
    {
        if (string.IsNullOrWhiteSpace(word) || culture == null || string.IsNullOrEmpty(culture.Name))
        {
            return false;
        }

        foreach (KeyValuePair<string, HunspellLexicon> pair in _lexicons)
        {
            HunspellLexicon lexicon = pair.Value;
            if (string.Equals(lexicon.Culture.Name, culture.Name, StringComparison.OrdinalIgnoreCase) && lexicon.Accepts(word))
            {
                return true;
            }
        }

        return false;
    }

    private bool KdicStillHas(CultureInfo culture, string word)
    {
        foreach (KeyValuePair<string, LoadedKdic> pair in _kdicFiles)
        {
            LoadedKdic loaded = pair.Value;
            if (!string.Equals(loaded.Culture.Name, culture.Name, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            for (int i = 0; i < loaded.Words.Count; i++)
            {
                if (loaded.Culture.CompareInfo.Compare(loaded.Words[i], word.Trim(), CompareOptions.IgnoreCase) == 0)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static bool IsHunspellDictionary(string path) =>
        string.Equals(Path.GetExtension(path), ".dic", StringComparison.OrdinalIgnoreCase);

    private static bool TryCultureFromFileName(string path, out CultureInfo? culture)
    {
        culture = null;
        string stem = Path.GetFileNameWithoutExtension(path).Replace('_', '-');
        if (stem.Length == 0)
        {
            return false;
        }

        try
        {
            CultureInfo parsed = CultureInfo.GetCultureInfo(stem);
            if (!IsKnownCulture(parsed))
            {
                return false;
            }

            culture = parsed;
            return true;
        }
        catch (CultureNotFoundException)
        {
            return false;
        }
    }

    private static string WordKey(CultureInfo culture, string word) => culture.Name + "\n" + word.Trim();

    private void DictionaryChanged()
    {
        _dictionaryVersion++;
        if (_disposed)
        {
            return;
        }

        var controls = new List<Control>(_bindings.Keys);
        for (int i = 0; i < controls.Count; i++)
        {
            if (_bindings.TryGetValue(controls[i], out SpellBinding? binding) && binding.Attached)
            {
                if (binding.IsGrid)
                {
                    binding.CellIssues.Clear();
                    binding.TextIssues.Clear();
                    binding.GridVersion = -1;
                    ScheduleGrid(binding);
                    continue;
                }

                if (binding.Adapter != null)
                {
                    binding.LastText = null;
                    if (IsEnabled(binding.Continuous, _continuousChecking))
                    {
                        RestartDebounce(binding);
                    }
                }
            }
        }
    }

    private static void Observe(Task task)
    {
        task.ContinueWith(
            completed =>
            {
                if (completed.IsFaulted)
                {
                    _ = completed.Exception;
                }
            },
            CancellationToken.None,
            TaskContinuationOptions.ExecuteSynchronously,
            TaskScheduler.Default);
    }

    private sealed class SpellBinding
    {
        public SpellBinding(Control control) => Control = control;

        public Control Control { get; }

        public ISpellCheckerControlAdapter? Adapter { get; set; }

        public bool Enabled { get; set; }

        public bool Attached { get; set; }

        public bool IsGrid { get; set; }

        public SpellCheckTriState Continuous { get; set; } = SpellCheckTriState.Inherit;

        public SpellCheckTriState OnDemand { get; set; } = SpellCheckTriState.Inherit;

        public SpellCheckTriState Validation { get; set; } = SpellCheckTriState.Inherit;

        public string Language { get; set; } = string.Empty;

        public int Generation { get; set; }

        public string? LastText { get; set; }

        public string? LastCulture { get; set; }

        public int LastVersion { get; set; } = -1;

        public bool LastSpelling { get; set; }

        public bool LastGrammar { get; set; }

        public int LastLimit { get; set; }

        public SpellCheckResult? LastResult { get; set; }

        public List<SpellCheckIssue> Issues { get; } = new List<SpellCheckIssue>();

        public List<SpellCheckIssue> IgnoredOnce { get; } = new List<SpellCheckIssue>();

        public SpellCheckWordList ControlIgnored { get; } = new SpellCheckWordList();

        public System.Windows.Forms.Timer? Timer { get; set; }

        public CancellationTokenSource? Cancel { get; set; }

        public DataGridView? Grid { get; set; }

        public Control? GridEditor { get; set; }

        public SpellCheckTextWindow? TextWindow { get; set; }

        public Dictionary<long, List<SpellCheckIssue>> CellIssues { get; } = new Dictionary<long, List<SpellCheckIssue>>();

        public Dictionary<string, List<SpellCheckIssue>> TextIssues { get; } = new Dictionary<string, List<SpellCheckIssue>>(StringComparer.Ordinal);

        public int GridVersion { get; set; } = -1;

        public KryptonContextMenu? InjectedMenu { get; set; }

        public KryptonContextMenuItemBase? InjectedSuggestions { get; set; }

        public KryptonContextMenuItemBase? InjectedSeparator { get; set; }

        public KryptonContextMenuItemBase? InjectedActions { get; set; }
    }

    private sealed class LoadedKdic
    {
        public LoadedKdic(CultureInfo culture, List<string> words)
        {
            Culture = culture;
            Words = words;
        }

        public CultureInfo Culture { get; }

        public List<string> Words { get; }
    }
}
