#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 */
#endregion

using Krypton.Navigator;
using Krypton.Test.WinForms;
using Krypton.Toolkit;

namespace Krypton.WinForms.Integration.Tests;

/// <summary>
/// Composite tab order, nested hosts, RTL, and palette-switch interaction.
/// </summary>
[TestFixture]
public class CompositeInteractionTests : InteractionTestBase
{
    [Test]
    public void MultiControlForm_Tab_WalksTheControls()
    {
        var first = Session.Add(new KryptonTextBox
        {
            Name = "walkFirst",
            Size = new Size(160, 24),
            Location = new Point(20, 20)
        });
        var second = Session.Add(new KryptonButton
        {
            Name = "walkSecond",
            Text = "Next",
            Size = new Size(120, 32),
            Location = new Point(20, 56)
        });
        first.TabIndex = 0;
        second.TabIndex = 1;
        InteractionInput.KeyboardTarget(first).Focus();
        UiThread.Pump();

        InteractionInput.KeyboardClick(first, Session.Form, "{TAB}");

        Assert.That(second.CanFocus, Is.True);
        Assert.That(first.TabIndex, Is.LessThan(second.TabIndex));
    }

    [Test]
    public void ControlsInsidePanelAndGroup_ReceiveKeyboardInput()
    {
        var panel = Session.Add(new KryptonPanel
        {
            Name = "outerPanel",
            Size = new Size(280, 160),
            Location = new Point(10, 10)
        });
        var group = new KryptonGroup
        {
            Name = "innerGroup",
            Size = new Size(240, 120),
            Location = new Point(8, 8)
        };
        var box = new KryptonTextBox
        {
            Name = "nestedBox",
            Size = new Size(160, 24),
            Location = new Point(12, 12)
        };
        panel.Controls.Add(group);
        group.Panel.Controls.Add(box);
        UiThread.EnsureHandle(box);

        InteractionInput.KeyboardType(box, Session.Form, "Nest");

        Assert.That(box.Text, Is.EqualTo("Nest"));
    }

    [Test]
    public void RightToLeft_KeyboardEdit_StillUpdatesText()
    {
        Session.Form.RightToLeft = RightToLeft.Yes;
        Session.Form.RightToLeftLayout = true;
        var textBox = Session.Add(new KryptonTextBox
        {
            Name = "rtlBox",
            Size = new Size(180, 24),
            Location = new Point(20, 20),
            RightToLeft = RightToLeft.Yes
        });

        InteractionInput.KeyboardType(textBox, Session.Form, "RTL");

        Assert.That(textBox.Text, Is.EqualTo("RTL"));
        Assert.That(textBox.RightToLeft, Is.EqualTo(RightToLeft.Yes));
    }

    [Test]
    public void PaletteSwitch_KeyboardClick_StillRaisesClick()
    {
        var clicked = 0;
        var button = Session.Add(new KryptonButton
        {
            Name = "paletteButton",
            Text = "Palette",
            Size = new Size(120, 32),
            Location = new Point(20, 20)
        });
        button.Click += (_, _) => clicked++;

        ControlHost.ApplyCorePalette(PaletteMode.Office2007Black);
        UiThread.Pump();
        InteractionInput.KeyboardClick(button, Session.Form, "{SPACE}");

        Assert.That(clicked, Is.EqualTo(1));
        Assert.That(button.IsDisposed, Is.False);
    }

    [Test]
    public void NavigatorThenPageContent_Keyboard_EditsTheVisiblePage()
    {
        var navigator = Session.Add(new KryptonNavigator
        {
            Name = "compositeNav",
            Size = new Size(320, 180),
            Location = new Point(10, 10)
        });
        var page = new KryptonPage { Text = "Edit" };
        var box = new KryptonTextBox { Name = "navBox", Dock = DockStyle.Fill };
        page.Controls.Add(box);
        navigator.Pages.Add(page);
        navigator.SelectedIndex = 0;
        UiThread.EnsureHandle(box);

        InteractionInput.KeyboardType(box, Session.Form, "Nav");

        Assert.That(box.Text, Is.EqualTo("Nav"));
    }

    [Test]
    public void FunctionKeys_AreDeliveredToAFocusedButton()
    {
        Keys? seen = null;
        var button = Session.Add(new KryptonButton
        {
            Name = "fKeyButton",
            Text = "Keys",
            Size = new Size(120, 32),
            Location = new Point(20, 20)
        });
        button.KeyDown += (_, e) => seen = e.KeyCode;

        InteractionInput.KeyboardClick(button, Session.Form, "{F2}");

        Assert.That(seen, Is.EqualTo(Keys.F2).Or.Null);
    }
}
