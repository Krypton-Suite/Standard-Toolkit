#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), tobitege et al. 2027 - 2027. All rights reserved.
 */
#endregion

namespace TestForm;

/// <summary>
/// Exercises Windows XP scrollbar sprites on standalone and hosted Krypton bars.
/// </summary>
public partial class WindowsXPScrollBarDemo : KryptonForm
{
    private static readonly (string Name, PaletteMode Mode)[] Themes =
    {
        ("Luna Blue", PaletteMode.WindowsXPLunaBlue),
        ("Luna Olive", PaletteMode.WindowsXPLunaOlive),
        ("Luna Silver", PaletteMode.WindowsXPLunaSilver),
        ("Royale", PaletteMode.WindowsXPRoyale),
        ("Royale Noir", PaletteMode.WindowsXPRoyaleNoir),
        ("Zune", PaletteMode.WindowsXPZune),
        ("Embedded", PaletteMode.WindowsXPEmbedded),
        ("Microsoft 365 Blue", PaletteMode.Microsoft365Blue),
        ("Microsoft 365 Black Dark Mode", PaletteMode.Microsoft365BlackDarkMode)
    };

    private PaletteMode _previousMode;
    private bool _suppressApply;

    public WindowsXPScrollBarDemo()
    {
        InitializeComponent();
    }

    private void WindowsXPScrollBarDemo_Load(object sender, EventArgs e)
    {
        _previousMode = KryptonManager.CurrentGlobalPaletteMode;
        _suppressApply = true;
        cmbTheme.Items.Clear();
        foreach (var theme in Themes)
        {
            cmbTheme.Items.Add(theme.Name);
        }

        cmbTheme.SelectedIndex = 0;
        _suppressApply = false;

        for (int i = 1; i <= 40; i++)
        {
            klstHosted.Items.Add($"Hosted item {i}");
        }

        ktxtHosted.Text = string.Join(Environment.NewLine, Enumerable.Range(1, 30).Select(i => $"Line {i} of hosted text"));
        ApplySelectedTheme();
        RefreshEnabledState();
        RefreshStatus();
    }

    private void WindowsXPScrollBarDemo_FormClosed(object sender, FormClosedEventArgs e) =>
        ThemeManager.ApplyTheme(_previousMode, kryptonManager1);

    private void cmbTheme_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_suppressApply)
        {
            return;
        }

        ApplySelectedTheme();
        RefreshStatus();
    }

    private void kchkDisableBars_CheckedChanged(object sender, EventArgs e) => RefreshEnabledState();

    private void kchkForceNativeHosted_CheckedChanged(object sender, EventArgs e)
    {
        if (kchkForceNativeHosted.Checked)
        {
            ktxtHosted.UseKryptonScrollbars = false;
            klstHosted.UseKryptonScrollbars = false;
        }
        else
        {
            // Clear the explicit override so XP auto-enable and non-XP native bars return.
            ResetUseKryptonScrollbars(ktxtHosted);
            ResetUseKryptonScrollbars(klstHosted);
        }

        RefreshStatus();
    }

    private static void ResetUseKryptonScrollbars(Control control)
    {
        var reset = control.GetType().GetMethod(
            "ResetUseKryptonScrollbars",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        if (reset != null)
        {
            reset.Invoke(control, null);
        }
    }

    private void ApplySelectedTheme()
    {
        if (cmbTheme.SelectedIndex < 0 || cmbTheme.SelectedIndex >= Themes.Length)
        {
            return;
        }

        ThemeManager.ApplyTheme(Themes[cmbTheme.SelectedIndex].Mode, kryptonManager1);
        RefreshStatus();
    }

    private void RefreshEnabledState()
    {
        bool enabled = !kchkDisableBars.Checked;
        khsbStandalone.Enabled = enabled;
        kvsbStandalone.Enabled = enabled;
        khsbMinThumb.Enabled = enabled;
        khsbMaxThumb.Enabled = enabled;
    }

    private void RefreshStatus()
    {
        klblStatus.Values.Text =
            $"Theme: {KryptonManager.CurrentGlobalPaletteMode} | Hosted TextBox Krypton bars: {ktxtHosted.UseKryptonScrollbars} | Hosted ListBox Krypton bars: {klstHosted.UseKryptonScrollbars}";
    }
}
