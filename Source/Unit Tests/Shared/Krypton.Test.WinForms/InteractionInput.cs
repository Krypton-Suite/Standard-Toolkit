#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 */
#endregion

using NUnit.WinForms;
using NUnit.WinForms.Testers;

namespace Krypton.Test.WinForms;

/// <summary>
/// Thin wrappers around NUnit.WinForms mouse, keyboard, and touch controllers.
/// </summary>
public static class InteractionInput
{
    /// <summary>
    /// Creates a tester for <paramref name="control"/> on <paramref name="form"/>.
    /// </summary>
    public static KryptonNamedTester<TControl> Tester<TControl>(TControl control, Form form)
        where TControl : Control
    {
        if (control == null)
        {
            throw new ArgumentNullException(nameof(control));
        }

        if (form == null)
        {
            throw new ArgumentNullException(nameof(form));
        }

        if (string.IsNullOrWhiteSpace(control.Name))
        {
            throw new ArgumentException("Interaction controls must have a Name.", nameof(control));
        }

        return new KryptonNamedTester<TControl>(control.Name, form);
    }

    /// <summary>
    /// Returns the client-area centre of <paramref name="control"/>.
    /// </summary>
    public static Point ClientCenter(Control control)
    {
        if (control == null)
        {
            throw new ArgumentNullException(nameof(control));
        }

        return new Point(Math.Max(1, control.ClientSize.Width / 2), Math.Max(1, control.ClientSize.Height / 2));
    }

    /// <summary>
    /// Returns the inner edit control when <paramref name="control"/> hosts a <see cref="TextBoxBase"/>.
    /// </summary>
    /// <remarks>
    /// <see cref="KeyboardController"/> binds to a named handle. Composite Krypton editors keep the caret on an inner
    /// <see cref="TextBoxBase"/>, so typing must target that child.
    /// </remarks>
    public static Control KeyboardTarget(Control control)
    {
        if (control == null)
        {
            throw new ArgumentNullException(nameof(control));
        }

        if (IsKeyboardLeaf(control))
        {
            EnsureNamed(control, control.Name);
            return control;
        }

        var edit = FindKeyboardLeaf(control);
        if (edit != null)
        {
            EnsureNamed(edit, string.IsNullOrWhiteSpace(control.Name) ? "innerEdit" : control.Name + "Edit");
            return edit;
        }

        return control;
    }

    /// <summary>
    /// Clicks <paramref name="control"/> with <see cref="MouseController"/>.
    /// </summary>
    public static void MouseClick(Control control, Form form, MouseButtons button = MouseButtons.Left)
    {
        using var mouse = new MouseController(Tester(control, form));
        var center = ClientCenter(control);
        mouse.Click(center.X, center.Y, button);
        UiThread.Pump();
    }

    /// <summary>
    /// Double-clicks <paramref name="control"/> with <see cref="MouseController"/>.
    /// </summary>
    public static void MouseDoubleClick(Control control, Form form)
    {
        using var mouse = new MouseController(Tester(control, form));
        var center = ClientCenter(control);
        mouse.DoubleClick(center.X, center.Y, MouseButtons.Left);
        UiThread.Pump();
    }

    /// <summary>
    /// Moves the pointer over <paramref name="control"/>.
    /// </summary>
    public static void MouseHover(Control control, Form form)
    {
        using var mouse = new MouseController(Tester(control, form));
        var center = ClientCenter(control);
        mouse.Hover(center.X, center.Y);
        UiThread.Pump();
    }

    /// <summary>
    /// Moves the pointer off <paramref name="control"/> onto the host form.
    /// </summary>
    public static void MouseLeave(Control control, Form form)
    {
        using var mouse = new MouseController(Tester(form, form));
        mouse.Hover(4, 4);
        UiThread.Pump();
    }

    /// <summary>
    /// Presses and releases a mouse button on <paramref name="control"/>.
    /// </summary>
    public static void MousePressRelease(Control control, Form form, MouseButtons button)
    {
        using var mouse = new MouseController(Tester(control, form));
        var center = ClientCenter(control);
        mouse.Press(button, center.X, center.Y);
        mouse.Release(button, center.X, center.Y);
        UiThread.Pump();
    }

    /// <summary>
    /// Drags from the centre of <paramref name="control"/> by the given client offsets.
    /// </summary>
    public static void MouseDrag(Control control, Form form, int deltaX, int deltaY)
    {
        using var mouse = new MouseController(Tester(control, form));
        var start = ClientCenter(control);
        mouse.Drag(new PointF(start.X, start.Y), new PointF(start.X + deltaX, start.Y + deltaY));
        UiThread.Pump();
    }

    /// <summary>
    /// Sends a SendKeys sequence to <paramref name="control"/> through <see cref="KeyboardController"/>.
    /// </summary>
    public static void KeyboardType(Control control, Form form, string keys)
    {
        var target = KeyboardTarget(control);
        target.Focus();
        UiThread.Pump();
        using var keyboard = new KeyboardController(new ControlTester(target.Name, form));
        keyboard.Type(keys);
        UiThread.Pump();
    }

    /// <summary>
    /// Clicks a key on <paramref name="control"/> through <see cref="KeyboardController"/>.
    /// </summary>
    public static void KeyboardClick(Control control, Form form, string key)
    {
        var target = KeyboardTarget(control);
        target.Focus();
        UiThread.Pump();
        using var keyboard = new KeyboardController(new ControlTester(target.Name, form));
        keyboard.Click(key);
        UiThread.Pump();
    }

    /// <summary>
    /// Holds Control and types <paramref name="key"/> through the upstream controllers.
    /// </summary>
    public static void KeyboardCtrl(Control control, Form form, string key)
    {
        var target = KeyboardTarget(control);
        target.Focus();
        UiThread.Pump();
        using var mouse = new MouseController(Tester(target, form));
        using var keyboard = new KeyboardController(new ControlTester(target.Name, form));
        mouse.Press(Keys.Control);
        keyboard.Type(key);
        mouse.Release(Keys.Control);
        UiThread.Pump();
    }

    /// <summary>
    /// Taps the centre of <paramref name="control"/> through <see cref="TouchController"/>.
    /// </summary>
    public static void TouchTap(Control control)
    {
        using var touch = new TouchController(control);
        touch.Tap(ClientCenter(control));
        UiThread.Pump();
    }

    private static Control? FindKeyboardLeaf(Control root)
    {
        foreach (Control child in root.Controls)
        {
            if (IsKeyboardLeaf(child))
            {
                return child;
            }

            var nested = FindKeyboardLeaf(child);
            if (nested != null)
            {
                return nested;
            }
        }

        return null;
    }

    private static bool IsKeyboardLeaf(Control control) =>
        control is TextBoxBase or ListBox or TreeView or ListView or ComboBox or UpDownBase;

    private static void EnsureNamed(Control control, string fallback)
    {
        if (string.IsNullOrWhiteSpace(control.Name))
        {
            control.Name = fallback;
        }
    }
}
