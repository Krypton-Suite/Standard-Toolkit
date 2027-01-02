#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2027. All rights reserved.
 */
#endregion

using Krypton.Toolkit;

namespace Krypton.Test.WinForms;

/// <summary>
/// Hosts controls on a hidden form and disposes the tree.
/// </summary>
public sealed class ControlHost : IDisposable
{
    private readonly List<IDisposable> _owned = new List<IDisposable>();

    /// <summary>
    /// Initializes a new instance of the <see cref="ControlHost"/> class.
    /// </summary>
    public ControlHost()
    {
        Form = new KryptonForm
        {
            ShowInTaskbar = false,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(80, 80),
            Size = new Size(900, 600),
            Text = "Krypton test host"
        };
    }

    /// <summary>
    /// Gets the host form.
    /// </summary>
    public KryptonForm Form { get; }

    /// <summary>
    /// Adds <paramref name="control"/> and remembers it for disposal if the form does not own it.
    /// </summary>
    public T Add<T>(T control, bool dockFill = true) where T : Control
    {
        if (control == null)
        {
            throw new ArgumentNullException(nameof(control));
        }

        if (dockFill)
        {
            control.Dock = DockStyle.Fill;
        }

        Form.Controls.Add(control);
        return control;
    }

    /// <summary>
    /// Creates the form handle without showing a window on the interactive desktop.
    /// </summary>
    public void CreateHandle() => UiThread.EnsureHandle(Form);

    /// <summary>
    /// Shows the form. Tests that call this need a session that can realize a top-level window.
    /// </summary>
    public void Show()
    {
        Form.Show();
        UiThread.Pump();
    }

    /// <summary>
    /// Shows, activates, and brings the host form to the foreground for pointer and keyboard input.
    /// </summary>
    public void ShowAndActivate()
    {
        Form.TopMost = true;
        Form.Show();
        Form.Activate();
        Form.BringToFront();
        UiThread.Pump();
        UiThread.WaitUntil(
            () => Form.Visible && Form.IsHandleCreated && Form.CanFocus,
            failureMessage: "The interaction host form did not become visible and ready.");
    }

    /// <summary>
    /// Applies a core palette. Microsoft 365 Black lives in Krypton.Themes and is not required here.
    /// </summary>
    public static void ApplyCorePalette(PaletteMode mode)
    {
        using var manager = new KryptonManager();
        manager.GlobalPaletteMode = mode;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        foreach (var owned in _owned)
        {
            owned.Dispose();
        }

        _owned.Clear();

        if (!Form.IsDisposed)
        {
            Form.Close();
            Form.Dispose();
        }
    }
}
