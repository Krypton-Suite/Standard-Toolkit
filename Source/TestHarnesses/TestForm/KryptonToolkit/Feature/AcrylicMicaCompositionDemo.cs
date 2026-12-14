#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace TestForm;

/// <summary>
/// Exercises window backdrops, simulated Acrylic surfaces, caption composition, and diagnostics.
/// </summary>
public partial class AcrylicMicaCompositionDemo : KryptonForm
{
    private readonly KryptonManager _manager = new KryptonManager();
    private readonly PaletteMode _originalPalette;
    private bool _suppress;
    private KryptonForm? _desktopWindow;
    private Form? _plainForm;

    public AcrylicMicaCompositionDemo()
    {
        _originalPalette = KryptonManager.CurrentGlobalPaletteMode;
        InitializeComponent();
        FillChoices();
        UpdateSupport();
        RefreshDiagnostics();
        FormClosed += OnFormClosed;
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        RefreshDiagnostics();
    }

    private void OnFormClosed(object? sender, FormClosedEventArgs e)
    {
        if (_desktopWindow != null)
        {
            _desktopWindow.Dispose();
        }

        if (_plainForm != null)
        {
            _plainForm.Dispose();
        }

        if (KryptonManager.CurrentGlobalPaletteMode != _originalPalette)
        {
            _manager.GlobalPaletteMode = _originalPalette;
        }

        _manager.Dispose();
    }

    private void FillChoices()
    {
        _suppress = true;
        cmbBackdrop.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbBackdrop.Items.Clear();
        foreach (WindowBackdropType backdrop in Enum.GetValues(typeof(WindowBackdropType)))
        {
            cmbBackdrop.Items.Add(backdrop.ToString());
        }

        cmbBackdrop.SelectedIndex = 0;

        cmbTitleBar.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTitleBar.Items.Clear();
        foreach (WindowTitleBarTheme theme in Enum.GetValues(typeof(WindowTitleBarTheme)))
        {
            cmbTitleBar.Items.Add(theme.ToString());
        }

        cmbTitleBar.SelectedIndex = 0;

        cmbPalette.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPalette.Items.Clear();
        cmbPalette.Items.Add(PaletteMode.Microsoft365Blue.ToString());
        cmbPalette.Items.Add(PaletteMode.Microsoft365BlackDarkMode.ToString());
        cmbPalette.SelectedIndex = KryptonManager.CurrentGlobalPaletteMode == PaletteMode.Microsoft365BlackDarkMode ? 1 : 0;
        _suppress = false;

        if (KryptonWindowComposition.GetSupport(WindowBackdropType.Mica).IsSupported)
        {
            cmbBackdrop.SelectedIndex = (int)WindowBackdropType.Mica;
        }
    }

    private void OnBackdropChanged(object? sender, EventArgs e)
    {
        if (_suppress || cmbBackdrop.SelectedIndex < 0)
        {
            return;
        }

        Backdrop = (WindowBackdropType)cmbBackdrop.SelectedIndex;
        UpdateSupport();
        RefreshDiagnostics();
    }

    private void OnTintChanged(object? sender, EventArgs e)
    {
        if (_suppress)
        {
            return;
        }

        AcrylicValues.TintOpacityPercent = (int)numTint.Value;
        RefreshDiagnostics();
    }

    private void OnTintColourClick(object? sender, EventArgs e)
    {
        using (var dialog = new ColorDialog())
        {
            dialog.Color = AcrylicValues.AcrylicColor.ToArgb() == Color.Transparent.ToArgb()
                ? Color.White
                : AcrylicValues.AcrylicColor;
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                AcrylicValues.AcrylicColor = dialog.Color;
                RefreshDiagnostics();
            }
        }
    }

    private void OnExtendCaptionChanged(object? sender, EventArgs e)
    {
        if (_suppress)
        {
            return;
        }

        ExtendBackdropIntoCaption = chkExtendCaption.Checked;
        RefreshDiagnostics();
    }

    private void OnTitleBarChanged(object? sender, EventArgs e)
    {
        if (_suppress || cmbTitleBar.SelectedIndex < 0)
        {
            return;
        }

        TitleBarTheme = (WindowTitleBarTheme)cmbTitleBar.SelectedIndex;
        RefreshDiagnostics();
    }

    private void OnPaletteChanged(object? sender, EventArgs e)
    {
        if (_suppress || cmbPalette.SelectedIndex < 0)
        {
            return;
        }

        _manager.GlobalPaletteMode = cmbPalette.SelectedIndex == 1
            ? PaletteMode.Microsoft365BlackDarkMode
            : PaletteMode.Microsoft365Blue;
        RefreshDiagnostics();
    }

    private void OnTransientClick(object? sender, EventArgs e)
    {
        transientPanel.Visible = !transientPanel.Visible;
        btnTransient.Values.Text = transientPanel.Visible ? "Hide transient panel" : "Show transient panel";
    }

    private void OnDesktopWindowClick(object? sender, EventArgs e)
    {
        if (_desktopWindow != null && !_desktopWindow.IsDisposed)
        {
            _desktopWindow.Activate();
            return;
        }

        _desktopWindow = new KryptonForm
        {
            Text = "Transient Desktop Acrylic",
            StartPosition = FormStartPosition.CenterParent,
            ClientSize = new Size(420, 180),
            Backdrop = WindowBackdropType.DesktopAcrylic,
            TitleBarTheme = WindowTitleBarTheme.MatchPalette
        };
        var note = new KryptonLabel
        {
            Location = new Point(16, 16),
            Size = new Size(380, 60)
        };
        note.Values.Text = "This window requests Desktop Acrylic. On builds before 22621 the diagnostics on the main form explain why a system backdrop is unavailable.";
        _desktopWindow.Controls.Add(note);
        _desktopWindow.Show(this);
    }

    private void OnPlainFormClick(object? sender, EventArgs e)
    {
        if (_plainForm != null && !_plainForm.IsDisposed)
        {
            _plainForm.Activate();
            return;
        }

        _plainForm = new Form
        {
            Text = "Ordinary WinForms Form",
            StartPosition = FormStartPosition.CenterParent,
            ClientSize = new Size(420, 180)
        };
        _plainForm.Controls.Add(new Label
        {
            AutoSize = true,
            Location = new Point(16, 16),
            MaximumSize = new Size(380, 0),
            Text = "KryptonWindowComposition.TryApply on a standard Form. This window has no Krypton caption buttons. Background erase is swallowed while the backdrop is applied."
        });
        KryptonWindowComposition.TryApply(_plainForm, new WindowBackdropRequest
        {
            Backdrop = WindowBackdropType.Mica,
            TitleBarTheme = WindowTitleBarTheme.MatchPalette
        });
        _plainForm.Show(this);
    }

    private void UpdateSupport()
    {
        WindowBackdropType selected = cmbBackdrop.SelectedIndex < 0
            ? WindowBackdropType.None
            : (WindowBackdropType)cmbBackdrop.SelectedIndex;
        WindowCompositionDecision decision = KryptonWindowComposition.GetSupport(selected);
        lblSupport.Values.Text = decision.IsSupported ? decision.Reason : decision.Reason;
        bool tint = decision.SupportsTintOpacity;
        numTint.Enabled = tint;
        btnTint.Enabled = tint;
        lblTint.Enabled = tint;
    }

    private void RefreshDiagnostics() => txtDiagnostics.Text = KryptonWindowComposition.Describe(this);
}
