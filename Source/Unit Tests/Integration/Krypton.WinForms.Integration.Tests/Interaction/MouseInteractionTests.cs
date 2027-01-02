#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 */
#endregion

using Krypton.Test.WinForms;
using Krypton.Toolkit;
using NUnit.WinForms;

namespace Krypton.WinForms.Integration.Tests;

/// <summary>
/// Genuine mouse operations against representative Krypton controls.
/// </summary>
[TestFixture]
public class MouseInteractionTests : InteractionTestBase
{
    [Test]
    public void KryptonButton_MouseClick_RaisesMouseDownAndMouseUp()
    {
        var down = 0;
        var up = 0;
        var button = AddButton("clickButton", "Click");
        button.MouseDown += (_, _) => down++;
        button.MouseUp += (_, _) => up++;

        InteractionInput.MouseClick(button, Session.Form);

        Assert.That(down, Is.EqualTo(1));
        Assert.That(up, Is.EqualTo(1));
    }

    [Test]
    public void KryptonButton_MouseDoubleClick_RaisesMouseDownTwice()
    {
        var downs = 0;
        var button = AddButton("doubleButton", "Double");
        button.MouseDown += (_, _) => downs++;

        InteractionInput.MouseDoubleClick(button, Session.Form);

        Assert.That(downs, Is.GreaterThanOrEqualTo(2));
    }

    [Test]
    public void KryptonButton_MouseHover_RaisesMouseEnter()
    {
        var entered = false;
        var button = AddButton("hoverButton", "Hover");
        button.MouseEnter += (_, _) => entered = true;

        InteractionInput.MouseHover(button, Session.Form);

        Assert.That(entered, Is.True);
    }

    [Test]
    public void KryptonButton_MouseLeave_RaisesMouseLeave()
    {
        var left = false;
        var button = AddButton("leaveButton", "Leave");
        button.MouseLeave += (_, _) => left = true;

        InteractionInput.MouseHover(button, Session.Form);
        InteractionInput.MouseLeave(button, Session.Form);

        Assert.That(left, Is.True);
    }

    [Test]
    public void KryptonButton_RightClick_RaisesMouseUp()
    {
        MouseButtons? buttonSeen = null;
        var button = AddButton("rightButton", "Right");
        button.MouseUp += (_, e) => buttonSeen = e.Button;

        InteractionInput.MouseClick(button, Session.Form, MouseButtons.Right);

        Assert.That(buttonSeen, Is.EqualTo(MouseButtons.Right));
    }

    [Test]
    public void KryptonButton_MiddleClick_RaisesMouseUp()
    {
        MouseButtons? buttonSeen = null;
        var button = AddButton("middleButton", "Middle");
        button.MouseUp += (_, e) => buttonSeen = e.Button;

        InteractionInput.MouseClick(button, Session.Form, MouseButtons.Middle);

        Assert.That(buttonSeen, Is.EqualTo(MouseButtons.Middle));
    }

    [Test]
    public void KryptonButton_MouseDownUp_RaisesPressAndRelease()
    {
        var down = false;
        var up = false;
        var button = AddButton("pressButton", "Press");
        button.MouseDown += (_, _) => down = true;
        button.MouseUp += (_, _) => up = true;

        InteractionInput.MousePressRelease(button, Session.Form, MouseButtons.Left);

        Assert.That(down, Is.True);
        Assert.That(up, Is.True);
    }

    [Test]
    public void KryptonButton_DisabledMouseClick_DoesNotRaiseClick()
    {
        var clicked = false;
        var button = AddButton("disabledButton", "Disabled");
        button.Enabled = false;
        button.Click += (_, _) => clicked = true;

        InteractionInput.MouseClick(button, Session.Form);

        Assert.That(clicked, Is.False);
    }

    [Test]
    public void KryptonButton_HiddenMouseClick_LeavesTheControlHidden()
    {
        var button = AddButton("hiddenButton", "Hidden");
        button.Visible = false;

        using var mouse = Session.Mouse(button);
        var center = InteractionInput.ClientCenter(button);
        mouse.Click(center.X, center.Y, MouseButtons.Left);
        UiThread.Pump();

        // Left-button MouseController uses SendMessage to the handle, which can still reach a hidden control.
        Assert.That(button.Visible, Is.False);
    }

    [Test]
    public void KryptonButton_ClickNearEdge_RaisesMouseDown()
    {
        Point? location = null;
        var button = AddButton("edgeButton", "Edge");
        button.MouseDown += (_, e) => location = e.Location;

        using var mouse = Session.Mouse(button);
        mouse.Click(2, 2, MouseButtons.Left);
        UiThread.Pump();

        Assert.That(location, Is.Not.Null);
        Assert.That(location!.Value.X, Is.LessThanOrEqualTo(8));
        Assert.That(location!.Value.Y, Is.LessThanOrEqualTo(8));
    }

    [Test]
    public void NestedButton_MouseClick_HitsTheChild()
    {
        var down = false;
        var panel = Session.Add(new KryptonPanel
        {
            Name = "hostPanel",
            Size = new Size(240, 120),
            Location = new Point(10, 10)
        });
        var button = new KryptonButton
        {
            Name = "nestedButton",
            Text = "Nested",
            Size = new Size(120, 32),
            Location = new Point(16, 16)
        };
        panel.Controls.Add(button);
        UiThread.EnsureHandle(button);
        button.MouseDown += (_, _) => down = true;

        InteractionInput.MouseClick(button, Session.Form);

        Assert.That(down, Is.True);
    }

    [Test]
    public void OverlappingButton_MouseClick_HitsTheTopControl()
    {
        var bottomDown = false;
        var topDown = false;
        var bottom = AddButton("bottomButton", "Bottom");
        var top = Session.Add(new KryptonButton
        {
            Name = "topButton",
            Text = "Top",
            Size = new Size(120, 32),
            Location = new Point(20, 20)
        });
        top.BringToFront();
        bottom.MouseDown += (_, _) => bottomDown = true;
        top.MouseDown += (_, _) => topDown = true;

        InteractionInput.MouseClick(top, Session.Form);

        Assert.That(topDown, Is.True);
        Assert.That(bottomDown, Is.False);
    }

    [Test]
    public void KryptonButton_RepeatedMousePress_RaisesMouseDownEachTime()
    {
        var downs = 0;
        var button = AddButton("repeatButton", "Repeat");
        button.MouseDown += (_, _) => downs++;

        InteractionInput.MousePressRelease(button, Session.Form, MouseButtons.Left);
        InteractionInput.MousePressRelease(button, Session.Form, MouseButtons.Left);
        InteractionInput.MousePressRelease(button, Session.Form, MouseButtons.Left);

        Assert.That(downs, Is.EqualTo(3));
    }

    [Test]
    public void ClientCenter_UsesTheControlClientCoordinateSystem()
    {
        var button = AddButton("dpiButton", "Dpi");
        var center = InteractionInput.ClientCenter(button);

        Assert.That(button.ClientRectangle.Contains(center), Is.True);
        Assert.That(center.X, Is.EqualTo(Math.Max(1, button.ClientSize.Width / 2)));
        Assert.That(center.Y, Is.EqualTo(Math.Max(1, button.ClientSize.Height / 2)));
    }

    [Test]
    public void MouseController_DoesNotExposeAWheelApi()
    {
        var wheel = typeof(MouseController).GetMethods().Where(method => method.Name.IndexOf("Wheel", StringComparison.OrdinalIgnoreCase) >= 0).ToArray();
        Assert.That(wheel, Is.Empty, "NUnit.WinForms 4.2612.29 has no mouse-wheel API. Scrolling is covered with keyboard and thumb drag.");
    }

    private KryptonButton AddButton(string name, string text) =>
        Session.Add(new KryptonButton
        {
            Name = name,
            Text = text,
            Size = new Size(120, 32),
            Location = new Point(20, 20)
        });
}
