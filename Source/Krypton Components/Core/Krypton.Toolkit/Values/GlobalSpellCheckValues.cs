#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac & Ahmed Abdelhameed, tobitege et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Application-wide spell checking settings shown as one expandable group on <see cref="KryptonManager"/>.
/// </summary>
[TypeConverter(typeof(ExpandableObjectConverter))]
public class GlobalSpellCheckValues : GlobalId
{
    private bool _enabled;
    private string _language = string.Empty;
    private bool _controllerReady;
    private bool _controllerMissing;
    private Color _spelling = Color.Empty;
    private Color _grammar = Color.Empty;
    private Color _contextual = Color.Empty;

    /// <summary>
    /// Gets the single application-wide spell checking settings object.
    /// </summary>
    /// <remarks>The same object as <see cref="KryptonManager.GlobalSpellCheck"/>.</remarks>
    public static GlobalSpellCheckValues Default { get; } = new GlobalSpellCheckValues();

    /// <summary>
    /// Occurs when <see cref="Enabled"/> or <see cref="Language"/> changes.
    /// </summary>
    [Browsable(false)]
    public event EventHandler? Changed;

    /// <summary>
    /// Gets or sets a value indicating that editable Krypton text controls are spell-checked without a spell-checker component on each form.
    /// </summary>
    /// <remarks>
    /// The checker lives in <c>Krypton.Toolkit.Utilities</c>. Turning this on loads that assembly when it is deployed beside the application.
    /// Set <see cref="Language"/> as well. A form can still host its own spell-checker component.
    /// </remarks>
    [Category(@"Spell Checking")]
    [Description(@"Spell-check editable Krypton text controls from one application-wide checker.")]
    [DefaultValue(false)]
    public bool Enabled
    {
        get => _enabled;
        set
        {
            if (_enabled != value)
            {
                _enabled = value;
                OnChanged();
            }
        }
    }

    private bool ShouldSerializeEnabled() => Enabled;

    private void ResetEnabled() => Enabled = false;

    /// <summary>
    /// Gets or sets the proofing language, such as <c>en-GB</c>. Empty selects no language.
    /// </summary>
    [Category(@"Spell Checking")]
    [Description(@"Language name for global spell checking, such as en-GB. Empty selects no language.")]
    [DefaultValue("")]
    public string Language
    {
        get => _language;
        set
        {
            value ??= string.Empty;
            if (_language != value)
            {
                _language = value;
                OnChanged();
            }
        }
    }

    private bool ShouldSerializeLanguage() => Language.Length > 0;

    private void ResetLanguage() => Language = string.Empty;

    /// <summary>
    /// Gets or sets the spelling-wave colour. <see cref="Color.Empty"/> uses the palette colour.
    /// </summary>
    /// <remarks>High contrast still draws with <see cref="SystemColors.WindowFrame"/>.</remarks>
    [Category(@"Spell Checking")]
    [Description(@"Colour of the spelling wave. Empty uses the palette colour.")]
    [KryptonDefaultColor]
    public Color Spelling
    {
        get => _spelling;
        set => SetColor(ref _spelling, value);
    }

    private bool ShouldSerializeSpelling() => _spelling != Color.Empty;

    private void ResetSpelling() => Spelling = Color.Empty;

    /// <summary>
    /// Gets or sets the grammar-mark colour. <see cref="Color.Empty"/> uses the palette colour.
    /// </summary>
    /// <remarks>High contrast still draws with <see cref="SystemColors.WindowFrame"/>.</remarks>
    [Category(@"Spell Checking")]
    [Description(@"Colour of the grammar mark. Empty uses the palette colour.")]
    [KryptonDefaultColor]
    public Color Grammar
    {
        get => _grammar;
        set => SetColor(ref _grammar, value);
    }

    private bool ShouldSerializeGrammar() => _grammar != Color.Empty;

    private void ResetGrammar() => Grammar = Color.Empty;

    /// <summary>
    /// Gets or sets the contextual spelling-wave colour. <see cref="Color.Empty"/> uses the palette colour.
    /// </summary>
    /// <remarks>High contrast still draws with <see cref="SystemColors.WindowFrame"/>.</remarks>
    [Category(@"Spell Checking")]
    [Description(@"Colour of the contextual spelling wave. Empty uses the palette colour.")]
    [KryptonDefaultColor]
    public Color Contextual
    {
        get => _contextual;
        set => SetColor(ref _contextual, value);
    }

    private bool ShouldSerializeContextual() => _contextual != Color.Empty;

    private void ResetContextual() => Contextual = Color.Empty;

    /// <inheritdoc />
    public override string ToString() => !IsDefault ? @"Modified" : string.Empty;

    /// <summary>Gets a value indicating whether every setting is still at its default.</summary>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsDefault => !(ShouldSerializeEnabled() ||
                               ShouldSerializeLanguage() ||
                               ShouldSerializeSpelling() ||
                               ShouldSerializeGrammar() ||
                               ShouldSerializeContextual());

    /// <summary>Restores every setting to its default.</summary>
    public void Reset()
    {
        ResetEnabled();
        ResetLanguage();
        ResetSpelling();
        ResetGrammar();
        ResetContextual();
    }

    private void SetColor(ref Color field, Color value)
    {
        if (field == value)
        {
            return;
        }

        field = value;
        RefreshOpenForms();
    }

    private void OnChanged()
    {
        EnsureController();
        Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Loads the spell-check controller from Krypton.Toolkit.Utilities when checking is turned on.
    /// Toolkit does not reference that assembly.
    /// </summary>
    private void EnsureController()
    {
        if (!_enabled || _controllerReady || _controllerMissing)
        {
            return;
        }

        try
        {
            Assembly assembly = Assembly.Load("Krypton.Toolkit.Utilities");
            Type? type = assembly.GetType("Krypton.Toolkit.Utilities.KryptonSpellCheckGlobal");
            if (type == null)
            {
                _controllerMissing = true;
                return;
            }

            RuntimeHelpers.RunClassConstructor(type.TypeHandle);
            _controllerReady = true;
        }
        catch (Exception)
        {
            _controllerMissing = true;
        }
    }

    private static void RefreshOpenForms()
    {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            return;
        }

        var forms = new List<Form>();
        foreach (Form form in Application.OpenForms)
        {
            forms.Add(form);
        }

        for (int i = 0; i < forms.Count; i++)
        {
            if (!forms[i].IsDisposed)
            {
                forms[i].Invalidate(true);
            }
        }
    }
}
