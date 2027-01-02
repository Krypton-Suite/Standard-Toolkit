#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 */
#endregion

using Krypton.Test.WinForms;
using Krypton.Toolkit;

namespace Krypton.WinForms.Integration.Tests;

/// <summary>
/// Genuine touch injection against representative Krypton controls.
/// </summary>
[TestFixture]
public class TouchInteractionTests : TouchInteractionTestBase
{
    [Test]
    public void KryptonButton_TouchTap_RaisesClickEvent()
    {
        var clicked = 0;
        var button = AddButton("tapButton", "Tap");
        button.Click += (_, _) => clicked++;

        var touch = Session.Touch(button);
        touch.Tap(InteractionInput.ClientCenter(button));
        UiThread.Pump();

        Assert.That(clicked, Is.EqualTo(1));
    }

    [Test]
    public void KryptonButton_TouchDoubleTap_RaisesClick()
    {
        var clicked = 0;
        var button = AddButton("doubleTapButton", "DoubleTap");
        button.Click += (_, _) => clicked++;

        var touch = Session.Touch(button);
        touch.DoubleTap(InteractionInput.ClientCenter(button));
        UiThread.Pump();

        Assert.That(clicked, Is.GreaterThanOrEqualTo(1));
    }

    [Test]
    public void KryptonButton_TouchHold_RaisesMouseDownOrClick()
    {
        var down = false;
        var clicked = false;
        var button = AddButton("holdButton", "Hold");
        button.MouseDown += (_, _) => down = true;
        button.Click += (_, _) => clicked = true;

        var touch = Session.Touch(button);
        touch.Hold(InteractionInput.ClientCenter(button), TimeSpan.FromMilliseconds(80));
        UiThread.Pump();

        Assert.That(down || clicked, Is.True);
    }

    [Test]
    public void KryptonButton_TouchSwipe_RaisesMouseMoveOrLeave()
    {
        var moved = false;
        var button = AddButton("swipeButton", "Swipe");
        button.MouseMove += (_, _) => moved = true;
        button.MouseLeave += (_, _) => moved = true;

        var start = InteractionInput.ClientCenter(button);
        var touch = Session.Touch(button);
        touch.Swipe(start, new Point(start.X + 40, start.Y));
        UiThread.Pump();

        Assert.That(moved, Is.True);
    }

    [Test]
    public void KryptonCheckBox_TouchTap_TogglesChecked()
    {
        var check = Session.Add(new KryptonCheckBox
        {
            Name = "touchCheck",
            Text = "Check",
            Size = new Size(140, 24),
            Location = new Point(20, 20)
        });

        var touch = Session.Touch(check);
        touch.Tap(InteractionInput.ClientCenter(check));
        UiThread.Pump();

        Assert.That(check.Checked, Is.True);
    }

    [Test]
    public void TouchController_MultiContactDownMoveUp_DoesNotThrow()
    {
        var button = AddButton("multiButton", "Multi");
        button.Size = new Size(200, 80);
        var touch = Session.Touch(button);
        var first = touch.Down(new Point(30, 30));
        var second = touch.Down(new Point(90, 30));
        touch.Move(first, new Point(40, 40));
        touch.Move(second, new Point(100, 40));
        touch.Up(first);
        touch.Up(second);
        UiThread.Pump();

        Assert.That(first, Is.GreaterThanOrEqualTo(0));
        Assert.That(second, Is.GreaterThanOrEqualTo(0));
    }

    [Test]
    public void TouchController_PinchAndRotate_AreAcceptedWhenInjectionIsAvailable()
    {
        var panel = Session.Add(new KryptonPanel
        {
            Name = "gesturePanel",
            Size = new Size(240, 180),
            Location = new Point(20, 20)
        });
        var touch = Session.Touch(panel);
        var center = InteractionInput.ClientCenter(panel);

        try
        {
            touch.Pinch(center, 80, 30, 200);
            touch.Rotate(center, 60, 0, 45, 200);
            UiThread.Pump();
        }
        catch (System.ComponentModel.Win32Exception ex)
        {
            Assert.Ignore("TouchController pinch/rotate was rejected by Windows. Win32 error: " + ex.NativeErrorCode + ".");
        }

        Assert.That(panel.IsHandleCreated, Is.True);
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
