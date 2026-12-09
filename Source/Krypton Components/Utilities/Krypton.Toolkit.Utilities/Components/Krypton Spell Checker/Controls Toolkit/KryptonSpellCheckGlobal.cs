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
/// Attaches <see cref="KryptonSpellChecker.Global"/> when <see cref="GlobalSpellCheckValues.Default"/> is enabled.
/// KryptonManager loads this type by name. Toolkit does not reference this assembly.
/// </summary>
internal static class KryptonSpellCheckGlobal
{
    private static readonly HashSet<Control> _watched = new HashSet<Control>();
    private static readonly List<Control> _enabled = new List<Control>();
    private static bool _idleHooked;

    static KryptonSpellCheckGlobal()
    {
        GlobalSpellCheckValues.Default.Changed += OnChanged;
        Apply();
    }

    /// <summary>Gets the single checker owned by the global switch.</summary>
    internal static KryptonSpellChecker Checker { get; } = new KryptonSpellChecker();

    private static void OnChanged(object? sender, EventArgs e) => Apply();

    private static void Apply()
    {
        Checker.Language = GlobalSpellCheckValues.Default.Language;
        if (!GlobalSpellCheckValues.Default.Enabled || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            Release();
            return;
        }

        if (!_idleHooked)
        {
            Application.Idle += OnIdle;
            _idleHooked = true;
        }

        ScanForms();
    }

    private static void OnIdle(object? sender, EventArgs e) => ScanForms();

    private static void ScanForms()
    {
        if (!GlobalSpellCheckValues.Default.Enabled)
        {
            return;
        }

        // OpenForms can change while a form closes. Copy first.
        var forms = new List<Form>();
        foreach (Form form in Application.OpenForms)
        {
            forms.Add(form);
        }

        for (int i = 0; i < forms.Count; i++)
        {
            Watch(forms[i]);
        }
    }

    private static void Watch(Control control)
    {
        if (control.IsDisposed || !_watched.Add(control))
        {
            return;
        }

        control.ControlAdded += OnControlAdded;
        control.Disposed += OnWatchedDisposed;
        if (Checker.TryEnableForGlobal(control))
        {
            _enabled.Add(control);
        }

        // Walk the children that already exist. ControlAdded covers controls added later.
        int count = control.Controls.Count;
        for (int i = 0; i < count && i < control.Controls.Count; i++)
        {
            Watch(control.Controls[i]);
        }
    }

    private static void OnControlAdded(object? sender, ControlEventArgs e)
    {
        if (e.Control != null && GlobalSpellCheckValues.Default.Enabled)
        {
            Watch(e.Control);
        }
    }

    private static void OnWatchedDisposed(object? sender, EventArgs e)
    {
        if (sender is Control control)
        {
            _watched.Remove(control);
            _enabled.Remove(control);
        }
    }

    private static void Release()
    {
        if (_idleHooked)
        {
            Application.Idle -= OnIdle;
            _idleHooked = false;
        }

        foreach (Control control in _watched)
        {
            control.ControlAdded -= OnControlAdded;
            control.Disposed -= OnWatchedDisposed;
        }

        _watched.Clear();
        for (int i = 0; i < _enabled.Count; i++)
        {
            Control control = _enabled[i];
            if (!control.IsDisposed)
            {
                Checker.SetSpellCheckEnabled(control, false);
            }
        }

        _enabled.Clear();
    }
}
