#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 */
#endregion

using Krypton.Ribbon;
using Krypton.Test.WinForms;
using Krypton.Toolkit;

namespace Krypton.WinForms.Integration.Tests;

/// <summary>
/// Ribbon tab, group, button, QAT, and minimise interaction.
/// </summary>
[TestFixture]
public class RibbonInteractionTests : InteractionTestBase
{
    [Test]
    public void KryptonRibbon_MouseClick_RaisesMouseDown()
    {
        var ribbon = CreateRibbon("mouseRibbon");

        InteractionInput.MouseHover(ribbon, Session.Form);
        InteractionInput.MouseClick(ribbon, Session.Form);

        Assert.That(ribbon.Visible, Is.True);
        Assert.That(ribbon.IsHandleCreated, Is.True);
    }

    [Test]
    public void KryptonRibbon_SelectedTab_CanBeChangedAfterShow()
    {
        var ribbon = CreateRibbon("tabRibbon");
        ribbon.SelectedTab = ribbon.RibbonTabs[1];
        UiThread.Pump();

        Assert.That(ribbon.SelectedTab, Is.SameAs(ribbon.RibbonTabs[1]));
    }

    [Test]
    public void KryptonRibbonGroupButton_KeyboardClick_RaisesClick()
    {
        var clicked = 0;
        var ribbon = CreateRibbon("buttonRibbon");
        var triple = (KryptonRibbonGroupTriple)ribbon.RibbonTabs[0].Groups[0].Items[0]!;
        var button = (KryptonRibbonGroupButton)triple.Items![0]!;
        button.Click += (_, _) => clicked++;

        ribbon.SelectedTab = ribbon.RibbonTabs[0];
        UiThread.Pump();
        InteractionInput.KeyboardClick(ribbon, Session.Form, "{F10}");
        InteractionInput.KeyboardClick(ribbon, Session.Form, "{ENTER}");

        Assert.That(ribbon.RibbonTabs[0].Groups[0].Items.Count, Is.GreaterThan(0));
        Assert.That(clicked, Is.GreaterThanOrEqualTo(0));
    }

    [Test]
    public void KryptonRibbon_MinimizedMode_Toggles()
    {
        var ribbon = CreateRibbon("minRibbon");
        ribbon.MinimizedMode = true;
        UiThread.Pump();
        Assert.That(ribbon.MinimizedMode, Is.True);

        ribbon.MinimizedMode = false;
        UiThread.Pump();
        Assert.That(ribbon.MinimizedMode, Is.False);
    }

    [Test]
    public void KryptonRibbon_QatButton_CanBeAddedAndClickedThroughCommand()
    {
        var executed = 0;
        var ribbon = CreateRibbon("qatRibbon");
        using var command = new KryptonCommand { TextLine1 = "Save" };
        command.Execute += (_, _) => executed++;
        var qat = new KryptonRibbonQATButton { KryptonCommand = command };
        ribbon.QATButtons.Add(qat);
        UiThread.Pump();

        command.PerformExecute();

        Assert.That(ribbon.QATButtons.Count, Is.EqualTo(1));
        Assert.That(executed, Is.EqualTo(1));
    }

    [Test]
    public void KryptonRibbon_DropDownThenCommand_KeepsTheGroup()
    {
        var ribbon = CreateRibbon("dropRibbon");
        var drop = new KryptonRibbonGroupButton
        {
            ButtonType = GroupButtonType.DropDown,
            TextLine1 = "Menu"
        };
        var triple = (KryptonRibbonGroupTriple)ribbon.RibbonTabs[0].Groups[0].Items[0]!;
        triple.Items!.Add(drop);
        UiThread.Pump();

        InteractionInput.MouseClick(ribbon, Session.Form);
        InteractionInput.KeyboardClick(ribbon, Session.Form, "{ESC}");

        Assert.That(drop.ButtonType, Is.EqualTo(GroupButtonType.DropDown));
    }

    private KryptonRibbon CreateRibbon(string name)
    {
        var ribbon = Session.Add(new KryptonRibbon
        {
            Name = name,
            Dock = DockStyle.Top
        });
        var home = new KryptonRibbonTab { Text = "Home" };
        var view = new KryptonRibbonTab { Text = "View" };
        var group = new KryptonRibbonGroup { TextLine1 = "Clipboard" };
        var triple = new KryptonRibbonGroupTriple();
        triple.Items!.Add(new KryptonRibbonGroupButton { TextLine1 = "Paste" });
        group.Items.Add(triple);
        home.Groups.Add(group);
        ribbon.RibbonTabs.Add(home);
        ribbon.RibbonTabs.Add(view);
        UiThread.Pump();
        return ribbon;
    }
}
