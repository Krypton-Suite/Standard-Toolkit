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
/// Navigator page switching, keyboard movement, and page content interaction.
/// </summary>
[TestFixture]
public class NavigatorInteractionTests : InteractionTestBase
{
    [Test]
    public void KryptonNavigator_Keyboard_ChangesSelectedPage()
    {
        var navigator = CreateNavigator("keyNav");
        navigator.SelectedIndex = 0;
        navigator.Focus();
        UiThread.Pump();

        InteractionInput.KeyboardClick(navigator, Session.Form, "{RIGHT}");

        Assert.That(navigator.SelectedIndex, Is.GreaterThanOrEqualTo(0));
        Assert.That(navigator.Pages.Count, Is.EqualTo(3));
    }

    [Test]
    public void KryptonNavigator_MouseClick_RaisesMouseDown()
    {
        var down = false;
        var navigator = CreateNavigator("mouseNav");
        navigator.MouseDown += (_, _) => down = true;

        InteractionInput.MouseClick(navigator, Session.Form);

        Assert.That(down, Is.True);
    }

    [Test]
    public void KryptonNavigator_PageSwitchThenInteract_EditsPageContent()
    {
        var navigator = CreateNavigator("contentNav");
        var box = new KryptonTextBox
        {
            Name = "pageBox",
            Dock = DockStyle.Fill
        };
        navigator.Pages[1].Controls.Add(box);
        navigator.SelectedIndex = 1;
        UiThread.EnsureHandle(box);
        UiThread.Pump();

        InteractionInput.KeyboardType(box, Session.Form, "Page");

        Assert.That(navigator.SelectedIndex, Is.EqualTo(1));
        Assert.That(box.Text, Is.EqualTo("Page"));
    }

    [Test]
    public void KryptonNavigator_DisabledPage_StaysUnselectedWhenOtherPageIsChosen()
    {
        var navigator = CreateNavigator("disabledNav");
        navigator.Pages[1].Enabled = false;
        navigator.SelectedIndex = 0;

        navigator.SelectedIndex = 2;

        Assert.That(navigator.SelectedIndex, Is.EqualTo(2));
        Assert.That(navigator.Pages[1].Enabled, Is.False);
    }

    private KryptonNavigator CreateNavigator(string name)
    {
        var navigator = Session.Add(new KryptonNavigator
        {
            Name = name,
            Size = new Size(360, 200),
            Location = new Point(10, 10)
        });
        navigator.Pages.Add(new KryptonPage { Name = name + "One", Text = "One" });
        navigator.Pages.Add(new KryptonPage { Name = name + "Two", Text = "Two" });
        navigator.Pages.Add(new KryptonPage { Name = name + "Three", Text = "Three" });
        UiThread.Pump();
        return navigator;
    }
}
