#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac & Ahmed Abdelhameed, tobitege et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using Krypton.Toolkit.Utilities;

namespace TestForm;

/// <summary>
/// Exercises <see cref="KryptonSpellChecker"/>: three modes, installed and missing languages,
/// personal and custom word lists, grammar with no endpoint, and a plain <see cref="TextBox"/> adapter.
/// </summary>
public partial class KryptonSpellCheckerDemo : KryptonForm
{
    private readonly KryptonSpellChecker _checker = new KryptonSpellChecker();

    public KryptonSpellCheckerDemo()
    {
        InitializeComponent();
        _checker.ContinuousChecking = false;
        _checker.RegisterAdapter(control => control == txtPlain ? new PlainTextSpellAdapter(txtPlain) : null);
        _checker.SetSpellCheckEnabled(ktxtBody, true);
        _checker.SetSpellCheckEnabled(krichBody, true);
        _checker.SetSpellCheckEnabled(kcmbBody, true);
        _checker.SetSpellCheckEnabled(txtPlain, true);
        _checker.SetSpellCheckEnabled(gridWords, true);
        gridWords.Rows.Add("mispeled");
        _checker.CheckCompleted += OnCheckCompleted;
        _checker.ProviderError += (_, e) => AppendStatus("Provider: " + e.Message);
        FormClosed += (_, __) => _checker.Dispose();
        Load += OnLoad;
    }

    private void OnLoad(object? sender, EventArgs e)
    {
        chkContinuous.CheckedChanged -= OnModeChanged;
        chkOnDemand.CheckedChanged -= OnModeChanged;
        chkValidation.CheckedChanged -= OnModeChanged;
        chkSpelling.CheckedChanged -= OnModeChanged;
        chkGrammar.CheckedChanged -= OnModeChanged;
        chkContinuous.Checked = _checker.ContinuousChecking;
        chkOnDemand.Checked = _checker.OnDemandChecking;
        chkValidation.Checked = _checker.ValidationChecking;
        chkSpelling.Checked = _checker.SpellingEnabled;
        chkGrammar.Checked = _checker.GrammarEnabled;
        chkContinuous.CheckedChanged += OnModeChanged;
        chkOnDemand.CheckedChanged += OnModeChanged;
        chkValidation.CheckedChanged += OnModeChanged;
        chkSpelling.CheckedChanged += OnModeChanged;
        chkGrammar.CheckedChanged += OnModeChanged;
        cmbLanguage.Items.Clear();
        string? first = null;
        string? marking = null;
        foreach (SpellCheckLanguageInfo info in _checker.AvailableLanguages)
        {
            if (!info.Spelling)
            {
                continue;
            }

            cmbLanguage.Items.Add(info.Culture.Name);
            first ??= info.Culture.Name;
            if (marking == null && ProbeMarks(info.Culture))
            {
                marking = info.Culture.Name;
            }
        }

        cmbLanguage.Items.Add("zu-ZA");
        cmbLanguage.Items.Add("not-a-culture");
        string? selected = marking ?? first;
        if (selected != null)
        {
            cmbLanguage.SelectedItem = selected;
            _checker.Language = selected;
            _checker.ContinuousChecking = true;
            chkContinuous.Checked = true;
        }
        else
        {
            cmbLanguage.SelectedItem = "zu-ZA";
            _checker.Language = "zu-ZA";
            AppendStatus("No Windows proofing language is installed. Checks report Unavailable.");
        }

        krichBody.Text = "Bold stays bold. This sentence is mispeled.";
        krichBody.Select(0, 4);
        krichBody.SelectionFont = new Font(krichBody.Font, FontStyle.Bold);
        krichBody.Select(krichBody.TextLength, 0);
        AppendStatus("Grammar is off until an endpoint is set. Nothing is sent off this machine.");
        _ = CheckAllAsync(false);
    }

    private bool ProbeMarks(CultureInfo culture)
    {
        Task<SpellCheckResult> probe = _checker.CheckTextAsync("mispeled", culture);
        while (!probe.IsCompleted)
        {
            Application.DoEvents();
        }

        return probe.Result.Issues.Count > 0;
    }

    private void OnLanguageChanged(object? sender, EventArgs e)
    {
        if (cmbLanguage.SelectedItem is string name)
        {
            _checker.Language = name;
            AppendStatus("Language " + name);
        }
    }

    private void OnModeChanged(object? sender, EventArgs e)
    {
        _checker.ContinuousChecking = chkContinuous.Checked;
        _checker.OnDemandChecking = chkOnDemand.Checked;
        _checker.ValidationChecking = chkValidation.Checked;
        _checker.SpellingEnabled = chkSpelling.Checked;
        _checker.GrammarEnabled = chkGrammar.Checked;
    }

    private async void OnCheckNow(object? sender, EventArgs e)
    {
        await CheckAllAsync(validate: false);
    }

    private async void OnValidate(object? sender, EventArgs e)
    {
        string before = ktxtBody.Text;
        int shown = _checker.GetIssues(ktxtBody).Count;
        SpellCheckResult result = await _checker.ValidateAsync(ktxtBody);
        AppendStatus("Validate " + result.Status + " issues " + result.IssueCount +
                     ". Text unchanged: " + (ktxtBody.Text == before) +
                     ". Shown issues still " + shown + " (now " + _checker.GetIssues(ktxtBody).Count + ").");
    }

    private void OnAddPersonal(object? sender, EventArgs e) => AddWord(personal: true);

    private void OnAddCustom(object? sender, EventArgs e) => AddWord(personal: false);

    private async void OnRecheck(object? sender, EventArgs e)
    {
        await _checker.RecheckAsync(ktxtBody);
        await _checker.RecheckAsync(krichBody);
        await _checker.RecheckAsync(kcmbBody);
        await _checker.RecheckAsync(txtPlain);
        await _checker.RecheckAsync(gridWords);
    }

    private void OnLoadKdic(object? sender, EventArgs e) => LoadDictionary("Krypton dictionary (*.kdic)|*.kdic");

    private void OnLoadDic(object? sender, EventArgs e) => LoadDictionary("Hunspell dictionary (*.dic)|*.dic");

    private void LoadDictionary(string filter)
    {
        using var dialog = new OpenFileDialog { Filter = filter, Title = "Custom dictionary" };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _checker.LoadCustomDictionary(dialog.FileName);
            AppendStatus("Loaded " + dialog.FileName);
        }
        catch (InvalidOperationException ex)
        {
            AppendStatus(ex.Message);
        }
        catch (IOException ex)
        {
            AppendStatus(ex.Message);
        }
    }

    private async Task CheckAllAsync(bool validate)
    {
        await _checker.CheckAsync(ktxtBody);
        await _checker.CheckAsync(krichBody);
        await _checker.CheckAsync(kcmbBody);
        await _checker.CheckAsync(txtPlain);
        await _checker.CheckAsync(gridWords);
        if (validate)
        {
            await _checker.ValidateAsync(ktxtBody);
        }
    }

    private void AddWord(bool personal)
    {
        string word = txtWord.Text.Trim();
        if (word.Length == 0 || !TryLanguage(out CultureInfo? culture) || culture == null)
        {
            AppendStatus("Type a word and choose a real language before adding it.");
            return;
        }

        if (personal)
        {
            _checker.AddToPersonalDictionary(word, culture);
            AppendStatus("Personal (" + culture.Name + "): " + word);
        }
        else
        {
            _checker.AddToCustomDictionary(word, culture);
            AppendStatus("Custom (" + culture.Name + "): " + word);
        }
    }

    private bool TryLanguage(out CultureInfo? culture)
    {
        culture = null;
        if (cmbLanguage.SelectedItem is not string name || name == "not-a-culture")
        {
            return false;
        }

        try
        {
            culture = CultureInfo.GetCultureInfo(name);
            return true;
        }
        catch (CultureNotFoundException)
        {
            return false;
        }
    }

    private void OnCheckCompleted(object? sender, SpellCheckCompletedEventArgs e)
    {
        string issues = e.Result.IssueCount == 0
            ? "none"
            : string.Join(", ", e.Result.Issues.Select(issue => issue.Kind + ":" + issue.Text));
        string warnings = e.Result.Warnings.Count == 0
            ? string.Empty
            : " [" + string.Join(", ", e.Result.Warnings) + "]";
        AppendStatus(e.Entry + " " + e.Result.Status + " " + issues + warnings);
    }

    private void AppendStatus(string line)
    {
        if (txtStatus.TextLength > 0)
        {
            txtStatus.AppendText(Environment.NewLine);
        }

        txtStatus.AppendText(line);
    }

    private sealed class PlainTextSpellAdapter : ISpellCheckerControlAdapter
    {
        private readonly TextBox _box;

        public PlainTextSpellAdapter(TextBox box) => _box = box;

        public Control Control => _box;

        public bool CanCheck => _box.Enabled && !_box.ReadOnly && _box.PasswordChar == '\0';

        public string GetText() => _box.Text ?? string.Empty;

        public void GetSelection(out int start, out int length)
        {
            start = _box.SelectionStart;
            length = _box.SelectionLength;
        }

        public void Replace(int start, int length, string replacement)
        {
            int caret = _box.SelectionStart;
            _box.Select(start, length);
            _box.SelectedText = replacement ?? string.Empty;
            int delta = (replacement?.Length ?? 0) - length;
            _box.SelectionStart = caret >= start + length ? Math.Max(0, caret + delta) : caret;
            _box.SelectionLength = 0;
        }

        public int GetCharIndexFromClientPoint(Point clientPoint) => _box.GetCharIndexFromPosition(clientPoint);

        public Point GetPositionFromCharIndex(int index) => _box.GetPositionFromCharIndex(Math.Max(0, index));

        public event EventHandler? TextChanged
        {
            add => _box.TextChanged += value;
            remove => _box.TextChanged -= value;
        }

        public void ApplyDiagnostics(IReadOnlyList<SpellCheckIssue> issues) => _box.Invalidate();

        public void ClearDiagnostics() => _box.Invalidate();
    }
}
