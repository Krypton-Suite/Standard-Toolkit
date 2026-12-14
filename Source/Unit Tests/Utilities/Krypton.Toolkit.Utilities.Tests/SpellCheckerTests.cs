#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using Krypton.Toolkit.Utilities;

namespace Krypton.Toolkit.Utilities.Tests;

/// <summary>
/// Spell-check modes, provider precedence, word lists, adapters, and the optional grammar client.
/// Windows proofing tests skip when the language pack is not installed.
/// </summary>
[TestFixture]
[Category("Unit")]
public class SpellCheckerTests
{
    private static readonly CultureInfo EnUs = new CultureInfo("en-US");
    private static readonly CultureInfo EnGb = new CultureInfo("en-GB");
    private static readonly CultureInfo EnAu = new CultureInfo("en-AU");

    [Test]
    public void FreshComponent_UsesDesignerDefaults()
    {
        using var checker = new KryptonSpellChecker();
        Assert.That(checker.Strings.IsDefault, Is.True);
        Assert.That(checker.Strings.ToString(), Is.EqualTo(string.Empty));
        Assert.That(checker.ContinuousChecking, Is.True);
        Assert.That(checker.OnDemandChecking, Is.True);
        Assert.That(checker.ValidationChecking, Is.True);
        Assert.That(checker.SpellingEnabled, Is.True);
        Assert.That(checker.GrammarEnabled, Is.False);
        Assert.That(checker.Language, Is.EqualTo(string.Empty));
        Assert.That(checker.GrammarEndpoint, Is.EqualTo(string.Empty));
        Assert.That(checker.DebounceInterval, Is.EqualTo(400));
        Assert.That(checker.SuggestionLimit, Is.EqualTo(8));
        Assert.That(checker.AutomaticLanguageDetection, Is.False);
        Assert.That(checker.UseWindowsSpellChecker, Is.True);
    }

    [Test]
    public void CheckText_UsesRegisteredProvider_AndRequestDoesNotBypassADisabledMode()
    {
        var spelling = new FakeSpelling();
        using var checker = Create(spelling);
        checker.OnDemandChecking = false;
        SpellCheckResult disabled = Wait(checker.CheckTextAsync("badword", EnUs));
        Assert.That(disabled.Status, Is.EqualTo(SpellCheckStatus.Disabled));
        Assert.That(spelling.Calls, Is.EqualTo(0));

        checker.OnDemandChecking = true;
        SpellCheckResult result = Wait(checker.CheckTextAsync("badword", new SpellCheckRequest
        {
            Language = EnUs,
            SuggestionLimit = 2
        }));
        Assert.That(result.Status, Is.EqualTo(SpellCheckStatus.Completed));
        Assert.That(result.SpellingPerformed, Is.True);
        Assert.That(result.GrammarPerformed, Is.False);
        Assert.That(result.Issues, Has.Count.EqualTo(1));
        Assert.That(result.Issues[0].Text, Is.EqualTo("badword"));
        Assert.That(result.Issues[0].Kind, Is.EqualTo(SpellCheckKind.Spelling));
        Assert.That(spelling.LastLimit, Is.EqualTo(2));
        Assert.That(result.Issues[0].Suggestions, Has.Count.EqualTo(2));
    }

    [Test]
    public void Modes_OnDemandValidationAndContinuous_AreIndependent()
    {
        var spelling = new FakeSpelling();
        using var host = new SpellHost();
        using var checker = Create(spelling);
        checker.ContinuousChecking = false;
        KryptonTextBox box = host.AddText("badword");
        checker.SetSpellCheckEnabled(box, true);

        checker.SetOnDemandChecking(box, SpellCheckTriState.Disabled);
        SpellCheckResult blocked = Wait(checker.CheckAsync(box));
        Assert.That(blocked.Status, Is.EqualTo(SpellCheckStatus.Disabled));

        checker.SetOnDemandChecking(box, SpellCheckTriState.Inherit);
        checker.OnDemandChecking = false;
        checker.SetOnDemandChecking(box, SpellCheckTriState.Enabled);
        SpellCheckResult enabled = Wait(checker.CheckAsync(box));
        Assert.That(enabled.Status, Is.EqualTo(SpellCheckStatus.Completed));
        Assert.That(checker.GetIssues(box), Has.Count.EqualTo(1));

        string text = box.Text;
        int diagnostics = 0;
        checker.DiagnosticsChanged += (_, __) => diagnostics++;
        SpellCheckResult validation = Wait(checker.ValidateAsync(box));
        Assert.That(validation.Status, Is.EqualTo(SpellCheckStatus.Completed));
        Assert.That(validation.HasSpellingIssues, Is.True);
        Assert.That(box.Text, Is.EqualTo(text));
        Assert.That(diagnostics, Is.EqualTo(0));

        checker.ContinuousChecking = false;
        checker.OnDemandChecking = false;
        checker.ValidationChecking = false;
        checker.SetOnDemandChecking(box, SpellCheckTriState.Inherit);
        checker.SetValidationChecking(box, SpellCheckTriState.Inherit);
        Assert.That(Wait(checker.CheckAsync(box)).Status, Is.EqualTo(SpellCheckStatus.Disabled));
        Assert.That(Wait(checker.ValidateAsync(box)).Status, Is.EqualTo(SpellCheckStatus.Disabled));
        Assert.That(Wait(checker.CheckTextAsync("badword", EnUs)).Status, Is.EqualTo(SpellCheckStatus.Disabled));
    }

    [Test]
    public void ContinuousChecking_DebouncesAndSkipsAnUnchangedRepeat()
    {
        var spelling = new FakeSpelling();
        using var host = new SpellHost();
        using var checker = Create(spelling);
        checker.ContinuousChecking = true;
        checker.DebounceInterval = 30;
        KryptonTextBox box = host.AddText(string.Empty);
        checker.SetSpellCheckEnabled(box, true);
        box.Text = "badword";
        PumpUntil(() => checker.GetIssues(box).Count == 1);
        int calls = spelling.Calls;
        SpellCheckResult repeat = Wait(checker.CheckAsync(box));
        Assert.That(repeat.Status, Is.EqualTo(SpellCheckStatus.Completed));
        Assert.That(spelling.Calls, Is.EqualTo(calls));
    }

    [Test]
    public void LanguagePrecedence_RequestThenControlThenComponent_AndInvalidDoesNotReplaceARequest()
    {
        var spelling = new FakeSpelling();
        using var host = new SpellHost();
        using var checker = Create(spelling);
        checker.Language = "en-US";
        KryptonTextBox box = host.AddText("badword");
        checker.SetSpellCheckEnabled(box, true);
        checker.SetLanguage(box, "en-GB");
        Wait(checker.CheckAsync(box));
        Assert.That(spelling.LastCulture!.Name, Is.EqualTo("en-GB"));

        Wait(checker.CheckAsync(box, new SpellCheckRequest { Language = EnAu }));
        Assert.That(spelling.LastCulture.Name, Is.EqualTo("en-AU"));

        checker.SetLanguage(box, "not-a-culture");
        SpellCheckResult invalid = Wait(checker.CheckAsync(box));
        Assert.That(invalid.Status, Is.EqualTo(SpellCheckStatus.Unavailable));
        Assert.That(invalid.Warnings, Does.Contain(SpellCheckWarning.LanguageUnavailable));

        SpellCheckResult requestWins = Wait(checker.CheckAsync(box, new SpellCheckRequest { Language = EnUs }));
        Assert.That(requestWins.Status, Is.EqualTo(SpellCheckStatus.Completed));
        Assert.That(spelling.LastCulture.Name, Is.EqualTo("en-US"));

        checker.Language = "en-GB";
        checker.SetLanguage(box, string.Empty);
        Wait(checker.RecheckAsync(box));
        Assert.That(spelling.LastCulture.Name, Is.EqualTo("en-GB"));
    }

    [Test]
    public void AutomaticDetection_WithoutALanguage_IsUnavailable()
    {
        var spelling = new FakeSpelling();
        using var checker = Create(spelling);
        checker.Language = string.Empty;
        checker.AutomaticLanguageDetection = true;
        SpellCheckResult result = Wait(checker.CheckTextAsync("badword", request: null));
        Assert.That(result.Status, Is.EqualTo(SpellCheckStatus.Unavailable));
        Assert.That(result.Warnings, Does.Contain(SpellCheckWarning.LanguageDetectionNotAvailable));
        Assert.That(result.Warnings, Does.Contain(SpellCheckWarning.LanguageUnavailable));
        Assert.That(spelling.Calls, Is.EqualTo(0));
    }

    [Test]
    public void SpellingOnly_GrammarOnly_AndCombined()
    {
        var spelling = new FakeSpelling();
        var grammar = new FakeGrammar();
        using var checker = Create(spelling);
        checker.RegisterGrammarProvider(grammar);
        checker.GrammarEnabled = false;
        SpellCheckResult spellingOnly = Wait(checker.CheckTextAsync("badword grammar", EnUs));
        Assert.That(spellingOnly.SpellingPerformed, Is.True);
        Assert.That(spellingOnly.GrammarPerformed, Is.False);
        Assert.That(spellingOnly.Issues.All(issue => issue.Kind == SpellCheckKind.Spelling), Is.True);

        checker.SpellingEnabled = false;
        checker.GrammarEnabled = true;
        SpellCheckResult grammarOnly = Wait(checker.CheckTextAsync("badword grammar", EnUs));
        Assert.That(grammarOnly.Status, Is.EqualTo(SpellCheckStatus.Completed));
        Assert.That(grammarOnly.SpellingPerformed, Is.False);
        Assert.That(grammarOnly.GrammarPerformed, Is.True);
        Assert.That(grammarOnly.Issues.Single().Kind, Is.EqualTo(SpellCheckKind.Grammar));

        checker.SpellingEnabled = true;
        SpellCheckResult combined = Wait(checker.CheckTextAsync("badword grammar", new SpellCheckRequest
        {
            Language = EnUs,
            Spelling = true,
            Grammar = true
        }));
        Assert.That(combined.Status, Is.EqualTo(SpellCheckStatus.Completed));
        Assert.That(combined.Issues.Any(issue => issue.Kind == SpellCheckKind.Spelling), Is.True);
        Assert.That(combined.Issues.Any(issue => issue.Kind == SpellCheckKind.Grammar), Is.True);
    }

    [Test]
    public void BothAnalysesOff_CompletesWithoutCallingProviders()
    {
        var spelling = new FakeSpelling();
        using var checker = Create(spelling);
        SpellCheckResult result = Wait(checker.CheckTextAsync("badword", new SpellCheckRequest
        {
            Language = EnUs,
            Spelling = false,
            Grammar = false
        }));
        Assert.That(result.Status, Is.EqualTo(SpellCheckStatus.Completed));
        Assert.That(result.Issues, Is.Empty);
        Assert.That(spelling.Calls, Is.EqualTo(0));
    }

    [Test]
    public void Cancel_StaleGeneration_AndDispose_DropTheResult()
    {
        var spelling = new FakeSpelling { Block = true };
        using var host = new SpellHost();
        using var checker = Create(spelling);
        KryptonTextBox box = host.AddText("badword");
        checker.SetSpellCheckEnabled(box, true);

        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        SpellCheckResult already = Wait(checker.CheckAsync(box, cancelled.Token));
        Assert.That(already.Status, Is.EqualTo(SpellCheckStatus.Cancelled));

        Task<SpellCheckResult> running = checker.CheckAsync(box);
        Assert.That(spelling.Entered.WaitOne(5000), Is.True);
        box.Text = "otherbad";
        spelling.Release.Set();
        SpellCheckResult stale = Wait(running);
        Assert.That(stale.Status, Is.EqualTo(SpellCheckStatus.Cancelled));
        Assert.That(checker.GetIssues(box), Is.Empty);

        spelling.Entered.Reset();
        spelling.Release.Reset();
        Task<SpellCheckResult> duringDispose = checker.CheckAsync(box);
        Assert.That(spelling.Entered.WaitOne(5000), Is.True);
        checker.Dispose();
        spelling.Release.Set();
        SpellCheckResult disposed = Wait(duringDispose);
        Assert.That(disposed.Status, Is.EqualTo(SpellCheckStatus.Cancelled));
    }

    [Test]
    public void DisposedControl_IgnoresALateResult()
    {
        var spelling = new FakeSpelling { Block = true };
        using var host = new SpellHost();
        using var checker = Create(spelling);
        KryptonTextBox box = host.AddText("badword");
        checker.SetSpellCheckEnabled(box, true);
        Task<SpellCheckResult> running = checker.CheckAsync(box);
        Assert.That(spelling.Entered.WaitOne(5000), Is.True);
        box.Dispose();
        spelling.Release.Set();
        SpellCheckResult result = Wait(running);
        Assert.That(result.Status, Is.EqualTo(SpellCheckStatus.Cancelled));
        Assert.That(checker.GetIssues(box), Is.Empty);
    }

    [Test]
    public void WordLists_AreCultureSpecific_AndRoundTripAsUtf8()
    {
        var spelling = new FakeSpelling();
        using var host = new SpellHost();
        using var checker = Create(spelling);
        KryptonTextBox british = host.AddText("colour");
        KryptonTextBox american = host.AddText("colour");
        checker.SetSpellCheckEnabled(british, true);
        checker.SetSpellCheckEnabled(american, true);
        checker.SetLanguage(british, "en-GB");
        checker.SetLanguage(american, "en-US");
        checker.AddToPersonalDictionary("colour", EnGb);
        Assert.That(Wait(checker.CheckAsync(british)).Issues, Is.Empty);
        Assert.That(Wait(checker.CheckAsync(american)).Issues, Has.Count.EqualTo(1));

        checker.RemoveFromPersonalDictionary("colour", EnGb);
        checker.AddToCustomDictionary("colour", EnGb);
        Assert.That(Wait(checker.RecheckAsync(british)).Issues, Is.Empty);
        Assert.That(checker.IsInCustomDictionary("colour", EnUs), Is.False);

        checker.RemoveFromCustomDictionary("colour", EnGb);
        checker.IgnoreWord(british, "colour", EnGb);
        Assert.That(Wait(checker.RecheckAsync(british)).Issues, Is.Empty);
        Assert.That(Wait(checker.RecheckAsync(american)).Issues, Has.Count.EqualTo(1));

        string path = Path.Combine(Path.GetTempPath(), "krypton-spell-" + Guid.NewGuid().ToString("N") + ".txt");
        try
        {
            checker.AddToPersonalDictionary("colour", EnGb);
            checker.SavePersonalDictionary(path, EnGb);
            using var loaded = Create(new FakeSpelling());
            loaded.LoadPersonalDictionary(path, EnGb);
            Assert.That(loaded.IsInPersonalDictionary("colour", EnGb), Is.True);
            Assert.That(loaded.IsInPersonalDictionary("colour", EnUs), Is.False);
            string file = File.ReadAllText(path);
            Assert.That(file, Does.Contain("colour"));
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    [Test]
    public void LanguageSpans_SurrogatePairs_AndCombiningMarks_KeepWholeCharacters()
    {
        var spelling = new FakeSpelling();
        using var checker = Create(spelling);
        spelling.Flag = (text, culture) =>
        {
            var issues = new List<SpellCheckIssue>();
            if (culture.Name == "en-GB")
            {
                int index = text.IndexOf("colour", StringComparison.Ordinal);
                if (index >= 0)
                {
                    issues.Add(Issue(index, 6, "colour", culture));
                }
            }

            return issues;
        };

        SpellCheckResult spans = Wait(checker.CheckTextAsync("hello colour", new SpellCheckRequest
        {
            Language = EnUs,
            LanguageSpans = new[]
            {
                new SpellCheckLanguageSpan(0, 6, EnUs),
                new SpellCheckLanguageSpan(6, 6, EnGb)
            }
        }));
        Assert.That(spans.Issues, Has.Count.EqualTo(1));
        Assert.That(spans.Issues[0].Start, Is.EqualTo(6));
        Assert.That(spans.Issues[0].Culture.Name, Is.EqualTo("en-GB"));

        string surrogate = "a\U0001F600b";
        spelling.Flag = (text, culture) => new List<SpellCheckIssue> { Issue(2, 1, "x", culture) };
        SpellCheckResult pair = Wait(checker.CheckTextAsync(surrogate, EnUs));
        Assert.That(pair.Issues[0].Start, Is.EqualTo(1));
        Assert.That(pair.Issues[0].Length, Is.EqualTo(2));

        spelling.Flag = (text, culture) => new List<SpellCheckIssue> { Issue(1, 1, "x", culture) };
        SpellCheckResult mark = Wait(checker.CheckTextAsync("e\u0301x", EnUs));
        Assert.That(mark.Issues[0].Start, Is.EqualTo(0));
        Assert.That(mark.Issues[0].Length, Is.EqualTo(2));

        spelling.Flag = (text, culture) => new List<SpellCheckIssue> { Issue(0, 1, "e", culture) };
        SpellCheckResult extended = Wait(checker.CheckTextAsync("e\u0301x", EnUs));
        Assert.That(extended.Issues[0].Start, Is.EqualTo(0));
        Assert.That(extended.Issues[0].Length, Is.EqualTo(2));
    }

    [Test]
    public void Replace_PreservesSurroundingRichText_AndCaret()
    {
        var spelling = new FakeSpelling();
        using var host = new SpellHost();
        using var checker = Create(spelling);
        KryptonRichTextBox rich = host.AddRich(@"{\rtf1\ansi\deff0{\b bold} badword}");
        checker.SetSpellCheckEnabled(rich, true);
        SpellCheckResult result = Wait(checker.CheckAsync(rich));
        SpellCheckIssue issue = result.Issues.Single(item => item.Text == "badword");
        rich.SelectionStart = rich.Text.Length;
        checker.ApplySuggestion(rich, issue, new SpellCheckSuggestion("good"));
        Assert.That(rich.Text, Does.Contain("bold"));
        Assert.That(rich.Text, Does.Contain("good"));
        Assert.That(rich.Text, Does.Not.Contain("badword"));
        Assert.That(rich.Rtf, Does.Contain(@"\b"));
        Assert.That(rich.SelectionStart, Is.EqualTo(rich.Text.Length));
    }

    [Test]
    public void ReadOnly_Password_AndDropDownList_AreSkipped()
    {
        var spelling = new FakeSpelling();
        using var host = new SpellHost();
        using var checker = Create(spelling);
        KryptonTextBox readOnly = host.AddText("badword");
        readOnly.ReadOnly = true;
        checker.SetSpellCheckEnabled(readOnly, true);
        Assert.That(Wait(checker.CheckAsync(readOnly)).Status, Is.EqualTo(SpellCheckStatus.Disabled));

        KryptonTextBox password = host.AddText("badword");
        password.UseSystemPasswordChar = true;
        checker.SetSpellCheckEnabled(password, true);
        Assert.That(Wait(checker.CheckAsync(password)).Status, Is.EqualTo(SpellCheckStatus.Disabled));

        KryptonComboBox list = host.AddCombo(ComboBoxStyle.DropDownList, "badword");
        checker.SetSpellCheckEnabled(list, true);
        Assert.That(Wait(checker.CheckAsync(list)).Status, Is.EqualTo(SpellCheckStatus.Disabled));
        Assert.That(spelling.Calls, Is.EqualTo(0));

        KryptonComboBox editable = host.AddCombo(ComboBoxStyle.DropDown, "badword");
        checker.SetSpellCheckEnabled(editable, true);
        Assert.That(Wait(checker.CheckAsync(editable)).Status, Is.EqualTo(SpellCheckStatus.Completed));
        Assert.That(checker.GetIssues(editable), Has.Count.EqualTo(1));
    }

    [Test]
    public void CustomAdapter_ChecksAPlainTextBox()
    {
        var spelling = new FakeSpelling();
        using var host = new SpellHost();
        using var checker = Create(spelling);
        var box = new TextBox { Text = "badword", Width = 180 };
        host.Form.Controls.Add(box);
        Assert.That(Wait(checker.CheckAsync(box)).Status, Is.EqualTo(SpellCheckStatus.Disabled));
        checker.RegisterAdapter(control => control is TextBox text ? new PlainTextAdapter(text) : null);
        checker.SetSpellCheckEnabled(box, true);
        SpellCheckResult result = Wait(checker.CheckAsync(box));
        Assert.That(result.Status, Is.EqualTo(SpellCheckStatus.Completed));
        Assert.That(result.Issues, Has.Count.EqualTo(1));
        checker.ApplySuggestion(box, result.Issues[0], result.Issues[0].Suggestions[0]);
        Assert.That(box.Text, Does.Contain("suggestion"));
    }

    [Test]
    public void ProviderFailure_DoesNotEchoDocumentText()
    {
        var spelling = new FakeSpelling { Throw = true };
        using var checker = Create(spelling);
        SpellCheckResult result = Wait(checker.CheckTextAsync("secret-sentence", EnUs));
        Assert.That(result.Status, Is.EqualTo(SpellCheckStatus.Failed));
        Assert.That(result.Warnings, Does.Contain(SpellCheckWarning.ProviderFailed));
        Assert.That(result.Issues, Is.Empty);
    }

    [Test]
    public void GrammarEndpoint_EmptySendsNothing_AndALocalEndpointChecksGrammar()
    {
        var spelling = new FakeSpelling();
        using var checker = Create(spelling);
        checker.GrammarEnabled = true;
        SpellCheckResult missing = Wait(checker.CheckTextAsync("badword", EnUs));
        Assert.That(missing.SpellingPerformed, Is.True);
        Assert.That(missing.Warnings, Does.Contain(SpellCheckWarning.GrammarUnavailable));
        Assert.That(missing.Status, Is.EqualTo(SpellCheckStatus.Partial));

        int port = FreePort();
        using var listener = new HttpListener();
        listener.Prefixes.Add("http://127.0.0.1:" + port + "/");
        listener.Start();
        string posted = string.Empty;
        var serve = Task.Run(() =>
        {
            while (listener.IsListening)
            {
                HttpListenerContext context;
                try
                {
                    context = listener.GetContext();
                }
                catch (HttpListenerException)
                {
                    break;
                }
                catch (ObjectDisposedException)
                {
                    break;
                }

                string path = context.Request.Url?.AbsolutePath ?? string.Empty;
                string body = path.IndexOf("languages", StringComparison.OrdinalIgnoreCase) >= 0
                    ? "[{\"code\":\"en\",\"longCode\":\"en-US\"}]"
                    : "{\"matches\":[{\"message\":\"Agreement\",\"offset\":0,\"length\":7,\"replacements\":[{\"value\":\"bad word\"}],\"rule\":{\"issueType\":\"grammar\",\"category\":{\"id\":\"GRAMMAR\"}}}]}";
                if (path.IndexOf("check", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    using var reader = new StreamReader(context.Request.InputStream, context.Request.ContentEncoding);
                    posted = reader.ReadToEnd();
                }

                byte[] bytes = Encoding.UTF8.GetBytes(body);
                context.Response.StatusCode = 200;
                context.Response.ContentType = "application/json";
                context.Response.ContentLength64 = bytes.Length;
                context.Response.OutputStream.Write(bytes, 0, bytes.Length);
                context.Response.OutputStream.Close();
                context.Response.Close();
            }
        });

        try
        {
            checker.SpellingEnabled = false;
            checker.GrammarEndpoint = "http://127.0.0.1:" + port;
            SpellCheckResult grammar = Wait(checker.CheckTextAsync("badword", EnUs));
            Assert.That(grammar.Status, Is.EqualTo(SpellCheckStatus.Completed));
            Assert.That(grammar.GrammarPerformed, Is.True);
            Assert.That(grammar.Issues.Single().Kind, Is.EqualTo(SpellCheckKind.Grammar));
            Assert.That(posted, Does.Contain("badword"));
        }
        finally
        {
            listener.Stop();
            serve.Wait(2000);
        }
    }

    [Test]
    [Category("Integration")]
    public void Windows_InstalledLanguage_FlagsANonsenseWord()
    {
        using var checker = new KryptonSpellChecker();
        SpellCheckLanguageInfo? language = null;
        foreach (SpellCheckLanguageInfo info in checker.AvailableLanguages)
        {
            if (info.Spelling)
            {
                language = info;
                break;
            }
        }

        if (language == null)
        {
            Assert.Ignore("No Windows proofing language is installed.");
        }

        SpellCheckResult result = Wait(checker.CheckTextAsync("This is mispeled.", language!.Culture));
        Assert.That(result.Status, Is.EqualTo(SpellCheckStatus.Completed), language.Culture.Name);
        Assert.That(result.SpellingPerformed, Is.True, language.Culture.Name);
        Assert.That(result.Issues.Count, Is.GreaterThan(0), language.Culture.Name);
    }

    [Test]
    [Category("Integration")]
    public void Windows_EnUs_WhenInstalled_FlagsAMisspelling()
    {
        using var checker = new KryptonSpellChecker { Language = "en-US" };
        if (!Supports(checker, "en-US"))
        {
            Assert.Ignore("en-US proofing tools are not installed.");
        }

        SpellCheckResult result = Wait(checker.CheckTextAsync("This is a mispeled word.", EnUs));
        Assert.That(result.Status, Is.EqualTo(SpellCheckStatus.Completed));
        Assert.That(result.SpellingPerformed, Is.True);
        Assert.That(result.Issues.Any(issue => issue.Text == "mispeled" && issue.ProviderId == "Windows"), Is.True);
    }

    [Test]
    [Category("Integration")]
    public void Windows_EnGbAndEnUs_DisagreeOnColour_WhenBothPacksAreInstalled()
    {
        using var checker = new KryptonSpellChecker();
        if (!Supports(checker, "en-US") || !Supports(checker, "en-GB"))
        {
            Assert.Ignore("Both en-US and en-GB proofing tools are required for this comparison.");
        }

        SpellCheckResult american = Wait(checker.CheckTextAsync("The color of the colour is fine.", EnUs));
        SpellCheckResult british = Wait(checker.CheckTextAsync("The color of the colour is fine.", EnGb));
        Assert.That(american.Issues.Any(issue => issue.Text == "colour"), Is.True);
        Assert.That(american.Issues.Any(issue => issue.Text == "color"), Is.False);
        Assert.That(british.Issues.Any(issue => issue.Text == "color"), Is.True);
        Assert.That(british.Issues.Any(issue => issue.Text == "colour"), Is.False);
    }

    [Test]
    [Category("Integration")]
    public void Windows_MissingLanguage_IsUnavailable()
    {
        using var checker = new KryptonSpellChecker();
        IReadOnlyList<SpellCheckLanguageInfo> languages = checker.AvailableLanguages;
        if (languages.Count == 0)
        {
            Assert.Ignore("The Windows spell checker is not available.");
        }

        var missing = new CultureInfo("zu-ZA");
        if (languages.Any(info => string.Equals(info.Culture.Name, missing.Name, StringComparison.OrdinalIgnoreCase)))
        {
            Assert.Ignore("zu-ZA proofing tools are installed, so a missing language cannot be asserted.");
        }

        SpellCheckResult result = Wait(checker.CheckTextAsync("word", missing));
        Assert.That(result.Status, Is.EqualTo(SpellCheckStatus.Unavailable));
        Assert.That(result.SpellingPerformed, Is.False);
    }

    private static bool Supports(KryptonSpellChecker checker, string name) =>
        checker.AvailableLanguages.Any(info => info.Spelling && string.Equals(info.Culture.Name, name, StringComparison.OrdinalIgnoreCase));

    [Test]
    public void Kdic_HeaderCulture_WinsAndStaysOnThatCulture()
    {
        using var folder = new TempFolder();
        string path = Path.Combine(folder.Path, "words.kdic");
        File.WriteAllText(path, "# Krypton spell check word list\r\n# culture: en-GB\r\ncolour\r\n", new UTF8Encoding(true));
        using var checker = new KryptonSpellChecker();
        checker.LoadCustomDictionary(path);
        Assert.That(checker.IsInCustomDictionary("colour", EnGb), Is.True);
        Assert.That(checker.IsInCustomDictionary("colour", EnUs), Is.False);

        checker.LoadCustomDictionary(path, EnUs);
        Assert.That(checker.IsInCustomDictionary("colour", EnUs), Is.False);
        Assert.That(checker.IsInCustomDictionary("colour", EnGb), Is.True);

        checker.AddToCustomDictionary("colour", EnGb);
        checker.UnloadCustomDictionary(path);
        Assert.That(checker.IsInCustomDictionary("colour", EnGb), Is.True);
    }

    [Test]
    public void Kdic_Unload_RemovesFileWordsAndKeepsAddedWords()
    {
        using var folder = new TempFolder();
        string path = Path.Combine(folder.Path, "words.kdic");
        File.WriteAllText(path, "# culture: en-US\r\nloaded\r\n", new UTF8Encoding(true));
        using var checker = new KryptonSpellChecker();
        checker.AddToCustomDictionary("kept", EnUs);
        checker.LoadCustomDictionary(path);
        Assert.That(checker.IsInCustomDictionary("loaded", EnUs), Is.True);
        checker.UnloadCustomDictionary(path);
        Assert.That(checker.IsInCustomDictionary("loaded", EnUs), Is.False);
        Assert.That(checker.IsInCustomDictionary("kept", EnUs), Is.True);
    }

    [Test]
    public void Hunspell_AcceptsInflectedForms_AndFiltersChecks()
    {
        using var folder = new TempFolder();
        WriteHunspell(folder.Path, "en-GB");
        var spelling = new FakeSpelling
        {
            Flag = (text, culture) => new List<SpellCheckIssue> { Issue(0, text.Length, text, culture) }
        };
        using var checker = Create(spelling);
        checker.LoadCustomDictionary(Path.Combine(folder.Path, "en-GB.dic"));
        Assert.That(checker.IsInCustomDictionary("make", EnGb), Is.True);
        Assert.That(checker.IsInCustomDictionary("makes", EnGb), Is.True);
        Assert.That(checker.IsInCustomDictionary("unmake", EnGb), Is.True);
        Assert.That(checker.IsInCustomDictionary("unmakes", EnGb), Is.True);
        Assert.That(checker.IsInCustomDictionary("cats", EnGb), Is.True);
        Assert.That(checker.IsInCustomDictionary("cats'", EnGb), Is.True);
        Assert.That(checker.IsInCustomDictionary("cat'", EnGb), Is.False);
        Assert.That(checker.IsInCustomDictionary("cities", EnGb), Is.True);
        Assert.That(checker.IsInCustomDictionary("run", EnGb), Is.False);
        Assert.That(checker.IsInCustomDictionary("runs", EnGb), Is.True);
        Assert.That(checker.IsInCustomDictionary("bad", EnGb), Is.False);
        Assert.That(checker.IsInCustomDictionary("Tuesday", EnGb), Is.True);
        Assert.That(checker.IsInCustomDictionary("tuesday", EnGb), Is.False);
        Assert.That(checker.IsInCustomDictionary("remake", EnGb), Is.False);
        Assert.That(checker.IsInCustomDictionary("makes", EnUs), Is.False);

        SpellCheckResult accepted = Wait(checker.CheckTextAsync("unmakes", EnGb));
        Assert.That(accepted.Issues, Is.Empty);
        SpellCheckResult rejected = Wait(checker.CheckTextAsync("remake", EnGb));
        Assert.That(rejected.Issues, Has.Count.EqualTo(1));

        string saved = Path.Combine(folder.Path, "saved.kdic");
        checker.SaveCustomDictionary(saved, EnGb);
        string body = File.ReadAllText(saved);
        Assert.That(body, Does.Contain("culture: en-GB"));
        Assert.That(body, Does.Not.Contain("unmakes"));
    }

    [Test]
    public void Hunspell_MissingAffixFile_FailsTheLoad()
    {
        using var folder = new TempFolder();
        File.WriteAllText(Path.Combine(folder.Path, "en-US.dic"), "1\r\nword\r\n");
        using var checker = new KryptonSpellChecker();
        Assert.That(
            () => checker.LoadCustomDictionary(Path.Combine(folder.Path, "en-US.dic"), EnUs),
            Throws.TypeOf<InvalidOperationException>());
    }

    [Test]
    public void Squiggles_TextBoxClosedComboAndGrid_PaintAWave()
    {
        var spelling = new FakeSpelling();
        using var host = new SpellHost();
        using var checker = Create(spelling);
        var text = new TextBox { Text = "badword", Width = 180, Location = new Point(8, 8) };
        host.Form.Controls.Add(text);
        checker.RegisterAdapter(control => control == text ? new PlainTextAdapter(text) : null);
        checker.SetSpellCheckEnabled(text, true);
        Wait(checker.CheckAsync(text));

        KryptonComboBox combo = host.AddCombo(ComboBoxStyle.DropDown, "badword");
        combo.Location = new Point(8, 40);
        checker.SetSpellCheckEnabled(combo, true);
        Wait(checker.CheckAsync(combo));

        var grid = new KryptonDataGridView { Location = new Point(8, 80), Size = new Size(240, 90) };
        grid.Columns.Add(new KryptonDataGridViewTextBoxColumn { Name = "Word", HeaderText = "Word", Width = 160 });
        grid.Rows.Add("badword");
        host.Form.Controls.Add(grid);
        grid.CreateControl();
        host.Form.PerformLayout();
        Application.DoEvents();
        checker.SetSpellCheckEnabled(grid, true);
        Wait(checker.CheckAsync(grid));
        grid.Invalidate(true);
        Application.DoEvents();

        Assert.That(HasWave(text), Is.True, "plain text box");
        Assert.That(HasWave(combo), Is.True, "closed combo");
        Assert.That(HasWave(grid), Is.True, "idle grid cell");
    }

    [Test]
    public void GlobalSpellChecking_AttachesOpenEditorsAndLaterChildren()
    {
        GlobalSpellCheckValues settings = GlobalSpellCheckValues.Default;
        bool previous = settings.Enabled;
        string previousLanguage = settings.Language;
        try
        {
            settings.Language = "en-GB";
            using var host = new SpellHost();
            KryptonTextBox first = host.AddText("badword");
            var label = new Label { Text = "Note", Location = new Point(8, 200) };
            host.Form.Controls.Add(label);
            settings.Enabled = true;

            Assert.That(KryptonSpellChecker.Global.Language, Is.EqualTo("en-GB"));
            Assert.That(KryptonSpellChecker.Global.GetSpellCheckEnabled(first), Is.True);
            Assert.That(KryptonSpellChecker.Global.GetSpellCheckEnabled(label), Is.False);

            KryptonTextBox second = host.AddText("later");
            Assert.That(KryptonSpellChecker.Global.GetSpellCheckEnabled(second), Is.True);

            settings.Enabled = false;
            Assert.That(KryptonSpellChecker.Global.GetSpellCheckEnabled(first), Is.False);
            Assert.That(KryptonSpellChecker.Global.GetSpellCheckEnabled(second), Is.False);
        }
        finally
        {
            settings.Enabled = previous;
            settings.Language = previousLanguage;
        }
    }

    [Test]
    public void PaletteSpellCheck_OverridesTheWaveColour()
    {
        using var palette = new KryptonCustomPaletteBase();
        Assert.That(palette.SpellCheck.IsDefault, Is.True);
        Assert.That(palette.GetSpellCheckSpellingColor().ToArgb(), Is.EqualTo(Color.FromArgb(196, 32, 32).ToArgb()));
        Assert.That(palette.GetSpellCheckGrammarColor().ToArgb(), Is.EqualTo(Color.FromArgb(30, 90, 180).ToArgb()));
        Assert.That(palette.GetSpellCheckContextualColor().ToArgb(), Is.EqualTo(Color.FromArgb(0, 64, 220).ToArgb()));

        palette.SpellCheck.Spelling = Color.FromArgb(0, 220, 0);
        Assert.That(palette.SpellCheck.IsDefault, Is.False);
        Assert.That(palette.GetSpellCheckSpellingColor().ToArgb(), Is.EqualTo(Color.FromArgb(0, 220, 0).ToArgb()));
        Assert.That(palette.GetSpellCheckGrammarColor().ToArgb(), Is.EqualTo(Color.FromArgb(30, 90, 180).ToArgb()));
        palette.SpellCheck.ResetSpelling();
        Assert.That(palette.SpellCheck.IsDefault, Is.True);

        palette.SpellCheck.Spelling = Color.FromArgb(0, 220, 0);
        var spelling = new FakeSpelling();
        using var host = new SpellHost();
        using var checker = Create(spelling);
        var panel = new KryptonPanel { Location = new Point(8, 8), Size = new Size(220, 40) };
        panel.Palette = palette;
        var text = new TextBox { Text = "badword", Width = 180, Location = new Point(4, 8) };
        panel.Controls.Add(text);
        host.Form.Controls.Add(panel);
        checker.RegisterAdapter(control => control == text ? new PlainTextAdapter(text) : null);
        checker.SetSpellCheckEnabled(text, true);
        Wait(checker.CheckAsync(text));
        Assert.That(HasGreen(text), Is.True);
    }

    [Test]
    public void Contextual_PaintsABlueWave_AndADictionaryDoesNotHideIt()
    {
        var spelling = new FakeSpelling
        {
            Flag = (text, culture) =>
            {
                int index = text.IndexOf("their", StringComparison.OrdinalIgnoreCase);
                if (index < 0)
                {
                    return new List<SpellCheckIssue>();
                }

                return new List<SpellCheckIssue>
                {
                    new SpellCheckIssue(SpellCheckKind.Contextual, index, 5, "their", culture, "Fake", new[] { new SpellCheckSuggestion("there") }, string.Empty)
                };
            }
        };
        using var host = new SpellHost();
        using var checker = Create(spelling);
        checker.AddToCustomDictionary("their", EnUs);
        var text = new TextBox { Text = "their", Width = 180, Location = new Point(8, 8) };
        host.Form.Controls.Add(text);
        checker.RegisterAdapter(control => control == text ? new PlainTextAdapter(text) : null);
        checker.SetSpellCheckEnabled(text, true);
        SpellCheckResult result = Wait(checker.CheckAsync(text));
        Assert.That(result.HasContextualIssues, Is.True);
        Assert.That(result.HasSpellingIssues, Is.False);
        Assert.That(result.HasGrammarIssues, Is.False);
        Assert.That(HasBlue(text), Is.True);
        Assert.That(HasWave(text), Is.False);
    }

    [Test]
    public void GlobalSpellCheck_ColourOverridesThePalette()
    {
        Color previousSpelling = GlobalSpellCheckValues.Default.Spelling;
        Color previousGrammar = GlobalSpellCheckValues.Default.Grammar;
        try
        {
            GlobalSpellCheckValues.Default.Spelling = Color.FromArgb(0, 0, 220);
            Assert.That(GlobalSpellCheckValues.Default.IsDefault, Is.False);

            var spelling = new FakeSpelling();
            using var host = new SpellHost();
            using var checker = Create(spelling);
            var text = new TextBox { Text = "badword", Width = 180, Location = new Point(8, 8) };
            host.Form.Controls.Add(text);
            checker.RegisterAdapter(control => control == text ? new PlainTextAdapter(text) : null);
            checker.SetSpellCheckEnabled(text, true);
            Wait(checker.CheckAsync(text));
            Assert.That(HasBlue(text), Is.True);
        }
        finally
        {
            GlobalSpellCheckValues.Default.Spelling = previousSpelling;
            GlobalSpellCheckValues.Default.Grammar = previousGrammar;
        }
    }

    private static void WriteHunspell(string folder, string culture)
    {
        File.WriteAllText(Path.Combine(folder, culture + ".aff"),
            "SET UTF-8\r\nNEEDAFFIX X\r\nFORBIDDENWORD Z\r\nKEEPCASE K\r\n" +
            "PFX U Y 1\r\nPFX U 0 un .\r\n" +
            "SFX S Y 1\r\nSFX S 0 s/P .\r\n" +
            "SFX P Y 1\r\nSFX P 0 ' .\r\n" +
            "SFX Y Y 1\r\nSFX Y y ies [^aeiou]y\r\n");
        File.WriteAllText(Path.Combine(folder, culture + ".dic"),
            "6\r\nmake/US\r\ncat/S\r\ncity/Y\r\nrun/XS\r\nbad/Z\r\nTuesday/K\r\n");
    }

    private static bool HasWave(Control control)
    {
        control.Refresh();
        Application.DoEvents();
        using var bitmap = new Bitmap(Math.Max(1, control.Width), Math.Max(1, control.Height));
        control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
        for (int y = 0; y < bitmap.Height; y++)
        {
            for (int x = 0; x < bitmap.Width; x++)
            {
                Color pixel = bitmap.GetPixel(x, y);
                if (pixel.R > 160 && pixel.G < 90 && pixel.B < 90)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static bool HasBlue(Control control)
    {
        control.Refresh();
        Application.DoEvents();
        using var bitmap = new Bitmap(Math.Max(1, control.Width), Math.Max(1, control.Height));
        control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
        for (int y = 0; y < bitmap.Height; y++)
        {
            for (int x = 0; x < bitmap.Width; x++)
            {
                Color pixel = bitmap.GetPixel(x, y);
                if (pixel.B > 160 && pixel.R < 80 && pixel.G < 80)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static bool HasGreen(Control control)
    {
        control.Refresh();
        Application.DoEvents();
        using var bitmap = new Bitmap(Math.Max(1, control.Width), Math.Max(1, control.Height));
        control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
        for (int y = 0; y < bitmap.Height; y++)
        {
            for (int x = 0; x < bitmap.Width; x++)
            {
                Color pixel = bitmap.GetPixel(x, y);
                if (pixel.G > 160 && pixel.R < 80 && pixel.B < 80)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private sealed class TempFolder : IDisposable
    {
        public TempFolder()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "krypton-spell-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path);
        }

        public string Path { get; }

        public void Dispose()
        {
            try
            {
                Directory.Delete(Path, true);
            }
            catch (IOException)
            {
            }
        }
    }

    private static KryptonSpellChecker Create(FakeSpelling spelling)
    {
        var checker = new KryptonSpellChecker
        {
            UseWindowsSpellChecker = false,
            Language = "en-US",
            ContinuousChecking = false
        };
        checker.RegisterSpellingProvider(spelling);
        return checker;
    }

    private static SpellCheckIssue Issue(int start, int length, string text, CultureInfo culture) =>
        new SpellCheckIssue(SpellCheckKind.Spelling, start, length, text, culture, "Fake", new[] { new SpellCheckSuggestion("suggestion") }, string.Empty);

    private static T Wait<T>(Task<T> task)
    {
        var watch = Stopwatch.StartNew();
        while (!task.IsCompleted)
        {
            if (watch.ElapsedMilliseconds > 8000)
            {
                throw new TimeoutException("The spell check did not finish.");
            }

            Application.DoEvents();
        }

        return task.GetAwaiter().GetResult();
    }

    private static void PumpUntil(Func<bool> done)
    {
        var watch = Stopwatch.StartNew();
        while (!done())
        {
            if (watch.ElapsedMilliseconds > 4000)
            {
                throw new TimeoutException("The continuous check did not finish.");
            }

            Application.DoEvents();
        }
    }

    private static int FreePort()
    {
        var listener = new System.Net.Sockets.TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    private sealed class SpellHost : IDisposable
    {
        public SpellHost()
        {
            Form = new Form
            {
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.Manual,
                Location = new Point(-32000, -32000),
                Size = new Size(480, 320)
            };
            Form.Show();
            Application.DoEvents();
        }

        public Form Form { get; }

        public KryptonTextBox AddText(string text)
        {
            var box = new KryptonTextBox { Text = text, Width = 200 };
            Form.Controls.Add(box);
            return box;
        }

        public KryptonRichTextBox AddRich(string rtf)
        {
            var box = new KryptonRichTextBox { Width = 220, Height = 80 };
            Form.Controls.Add(box);
            box.Rtf = rtf;
            return box;
        }

        public KryptonComboBox AddCombo(ComboBoxStyle style, string text)
        {
            var box = new KryptonComboBox { DropDownStyle = style, Width = 160 };
            Form.Controls.Add(box);
            box.Items.Add(text);
            box.Text = text;
            return box;
        }

        public void Dispose() => Form.Dispose();
    }

    private sealed class FakeSpelling : ISpellCheckProvider
    {
        public string Id => "Fake";

        public bool IsAvailable { get; set; } = true;

        public bool Throw { get; set; }

        public bool Block { get; set; }

        public int Calls { get; private set; }

        public int LastLimit { get; private set; }

        public CultureInfo? LastCulture { get; private set; }

        public ManualResetEvent Entered { get; } = new ManualResetEvent(false);

        public ManualResetEvent Release { get; } = new ManualResetEvent(false);

        public Func<string, CultureInfo, List<SpellCheckIssue>>? Flag { get; set; }

        public IReadOnlyList<CultureInfo> GetSupportedLanguages() => new[] { EnUs, EnGb, EnAu };

        public bool SupportsLanguage(CultureInfo culture) =>
            culture != null && (culture.Name == "en-US" || culture.Name == "en-GB" || culture.Name == "en-AU");

        public SpellCheckProviderResult Check(string text, CultureInfo culture, int suggestionLimit, CancellationToken cancellationToken)
        {
            Calls++;
            LastLimit = suggestionLimit;
            LastCulture = culture;
            Entered.Set();
            if (Block)
            {
                int signal = WaitHandle.WaitAny(new[] { Release, cancellationToken.WaitHandle });
                if (signal == 1 || cancellationToken.IsCancellationRequested)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                }
            }

            if (Throw)
            {
                throw new InvalidOperationException("provider failed");
            }

            if (!SupportsLanguage(culture))
            {
                return SpellCheckProviderResult.NotAvailable;
            }

            List<SpellCheckIssue> found = Flag != null ? Flag(text, culture) : FlagWords(text, culture, suggestionLimit);
            return new SpellCheckProviderResult(found, true, false);
        }

        private static List<SpellCheckIssue> FlagWords(string text, CultureInfo culture, int suggestionLimit)
        {
            var issues = new List<SpellCheckIssue>();
            int index = 0;
            while (index < text.Length)
            {
                while (index < text.Length && !char.IsLetter(text[index]))
                {
                    index++;
                }

                int start = index;
                while (index < text.Length && char.IsLetter(text[index]))
                {
                    index++;
                }

                if (start == index)
                {
                    break;
                }

                string word = text.Substring(start, index - start);
                if (word.Equals("badword", StringComparison.OrdinalIgnoreCase) ||
                    word.Equals("colour", StringComparison.OrdinalIgnoreCase) ||
                    word.Equals("otherbad", StringComparison.OrdinalIgnoreCase))
                {
                    var suggestions = new List<SpellCheckSuggestion>();
                    int count = Math.Max(0, suggestionLimit);
                    for (int i = 0; i < count && i < 4; i++)
                    {
                        suggestions.Add(new SpellCheckSuggestion("suggestion" + i));
                    }

                    issues.Add(new SpellCheckIssue(SpellCheckKind.Spelling, start, word.Length, word, culture, "Fake", suggestions, string.Empty));
                }
            }

            return issues;
        }
    }

    private sealed class FakeGrammar : IGrammarCheckProvider
    {
        public string Id => "FakeGrammar";

        public bool IsConfigured => true;

        public bool SupportsLanguage(CultureInfo culture) => culture != null && culture.Name.StartsWith("en", StringComparison.OrdinalIgnoreCase);

        public Task<SpellCheckProviderResult> CheckAsync(string text, CultureInfo culture, CancellationToken cancellationToken)
        {
            int index = text.IndexOf("grammar", StringComparison.OrdinalIgnoreCase);
            if (index < 0)
            {
                return Task.FromResult(SpellCheckProviderResult.Empty);
            }

            var issue = new SpellCheckIssue(SpellCheckKind.Grammar, index, 7, "grammar", culture, Id, new[] { new SpellCheckSuggestion("grammar") }, "Agreement");
            return Task.FromResult(new SpellCheckProviderResult(new[] { issue }, true, false));
        }
    }

    private sealed class PlainTextAdapter : ISpellCheckerControlAdapter
    {
        private readonly TextBox _box;

        public PlainTextAdapter(TextBox box) => _box = box;

        public Control Control => _box;

        public bool CanCheck => _box.Enabled && !_box.ReadOnly;

        public string GetText() => _box.Text ?? string.Empty;

        public void GetSelection(out int start, out int length)
        {
            start = _box.SelectionStart;
            length = _box.SelectionLength;
        }

        public void Replace(int start, int length, string replacement)
        {
            _box.Select(start, length);
            _box.SelectedText = replacement ?? string.Empty;
            _box.SelectionLength = 0;
        }

        public int GetCharIndexFromClientPoint(Point clientPoint) => 0;

        public Point GetPositionFromCharIndex(int index) => Point.Empty;

        public event EventHandler? TextChanged
        {
            add => _box.TextChanged += value;
            remove => _box.TextChanged -= value;
        }

        public void ApplyDiagnostics(IReadOnlyList<SpellCheckIssue> issues)
        {
        }

        public void ClearDiagnostics()
        {
        }
    }
}
