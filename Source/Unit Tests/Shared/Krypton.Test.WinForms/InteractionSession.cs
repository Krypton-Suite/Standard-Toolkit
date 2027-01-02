#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 */
#endregion

using Krypton.Toolkit;
using NUnit.WinForms;
using NUnit.WinForms.Testers;

namespace Krypton.Test.WinForms;

/// <summary>
/// Owns a shown interaction host and disposes controllers and the form after each test.
/// </summary>
public sealed class InteractionSession : IDisposable
{
    private readonly List<IDisposable> _controllers = new List<IDisposable>();
    private bool _disposed;

    private InteractionSession(ControlHost host)
    {
        Host = host;
    }

    /// <summary>
    /// Gets the hosted form wrapper.
    /// </summary>
    public ControlHost Host { get; }

    /// <summary>
    /// Gets the shown host form.
    /// </summary>
    public KryptonForm Form => Host.Form;

    /// <summary>
    /// Creates a shown and activated host. Callers must dispose the session.
    /// </summary>
    public static InteractionSession CreateShown()
    {
        var host = new ControlHost();
        try
        {
            host.Form.Name = "InteractionHost";
            host.ShowAndActivate();
            return new InteractionSession(host);
        }
        catch
        {
            host.Dispose();
            throw;
        }
    }

    /// <summary>
    /// Adds a named control to the host form.
    /// </summary>
    public T Add<T>(T control, bool dockFill = false)
        where T : Control
    {
        if (control == null)
        {
            throw new ArgumentNullException(nameof(control));
        }

        if (string.IsNullOrWhiteSpace(control.Name))
        {
            throw new ArgumentException("Interaction controls must have a Name.", nameof(control));
        }

        if (dockFill)
        {
            control.Dock = DockStyle.Fill;
        }

        ContentHost().Controls.Add(control);
        UiThread.EnsureHandle(control);
        UiThread.WaitUntil(
            () => control.IsHandleCreated && control.Visible,
            failureMessage: control.Name + " did not become visible with a handle.");
        return control;
    }

    /// <summary>
    /// Returns the <c>KryptonForm</c> content panel when present, otherwise the form itself.
    /// </summary>
    /// <remarks>
    /// MouseController release walks child windows from the form. Controls parented on the form sit behind
    /// <c>InternalKryptonPanel</c>, so a release is delivered to the panel instead of the target.
    /// </remarks>
    public Control ContentHost()
    {
        var found = Form.Controls.Find("InternalKryptonPanel", false);
        return found.Length > 0 ? found[0] : Form;
    }

    /// <summary>
    /// Creates a mouse controller bound to <paramref name="control"/> and tracks it for disposal.
    /// </summary>
    public MouseController Mouse(Control control)
    {
        var mouse = new MouseController(InteractionInput.Tester(control, Form));
        _controllers.Add(mouse);
        return mouse;
    }

    /// <summary>
    /// Creates a keyboard controller bound to <paramref name="control"/> and tracks it for disposal.
    /// </summary>
    public KeyboardController Keyboard(Control control)
    {
        var target = InteractionInput.KeyboardTarget(control);
        var keyboard = new KeyboardController(new ControlTester(target.Name, Form));
        _controllers.Add(keyboard);
        return keyboard;
    }

    /// <summary>
    /// Creates a touch controller bound to <paramref name="control"/> and tracks it for disposal.
    /// </summary>
    public TouchController Touch(Control control)
    {
        var touch = new TouchController(control);
        _controllers.Add(touch);
        return touch;
    }

    /// <summary>
    /// Waits until <paramref name="condition"/> is true, including diagnostics on timeout.
    /// </summary>
    public void WaitUntil(Func<bool> condition, string action, Control? target = null)
    {
        try
        {
            UiThread.WaitUntil(condition, failureMessage: InteractionDiagnostics.Describe("wait", Form, target, action));
        }
        catch (TimeoutException ex)
        {
            throw new TimeoutException(ex.Message, ex);
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        for (var i = _controllers.Count - 1; i >= 0; i--)
        {
            try
            {
                _controllers[i].Dispose();
            }
            catch
            {
                // Keep disposing remaining controllers and the form.
            }
        }

        _controllers.Clear();
        Host.Dispose();
    }
}
