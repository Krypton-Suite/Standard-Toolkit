#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Ribbon;
using Krypton.Test.Common;

namespace Krypton.Ribbon.Tests;

[TestFixture]
[Category("Unit")]
public class RibbonCollectionTests : KryptonTestFixture
{
    [Test]
    public void FreshRibbon_HasNoTabs()
    {
        using var ribbon = new KryptonRibbon();

        Assert.That(ribbon.RibbonTabs, Is.Empty);
        Assert.That(ribbon.SelectedTab, Is.Null);
    }

    [Test]
    public void FreshTab_UsesTheFactoryText_AndIsVisible()
    {
        var tab = new KryptonRibbonTab();

        Assert.That(tab.Text, Is.EqualTo("Tab"));
        Assert.That(tab.Visible, Is.True);
        Assert.That(tab.Groups, Is.Empty);
    }

    [Test]
    public void Tabs_PreserveOrder_AndSelectTheFirstVisibleTab()
    {
        using var ribbon = new KryptonRibbon();
        var home = new KryptonRibbonTab { Text = "Home" };
        var view = new KryptonRibbonTab { Text = "View" };

        ribbon.RibbonTabs.Add(home);
        ribbon.RibbonTabs.Add(view);

        Assert.That(ribbon.RibbonTabs.Cast<KryptonRibbonTab>().Select(tab => tab.Text), Is.EqualTo(new[] { "Home", "View" }));
        Assert.That(ribbon.SelectedTab, Is.SameAs(home));
    }

    [Test]
    public void SelectedTab_CanMove_AndIgnoresATabThatIsNotInTheCollection()
    {
        using var ribbon = new KryptonRibbon();
        var home = new KryptonRibbonTab { Text = "Home" };
        var view = new KryptonRibbonTab { Text = "View" };
        ribbon.RibbonTabs.Add(home);
        ribbon.RibbonTabs.Add(view);

        var raised = 0;
        ribbon.SelectedTabChanged += (_, _) => raised++;
        ribbon.SelectedTab = view;

        Assert.That(ribbon.SelectedTab, Is.SameAs(view));
        Assert.That(raised, Is.EqualTo(1));

        ribbon.SelectedTab = new KryptonRibbonTab { Text = "Missing" };

        Assert.That(ribbon.SelectedTab, Is.SameAs(view));
        Assert.That(raised, Is.EqualTo(1));
    }

    [Test]
    public void RemovingTheSelectedTab_SelectsTheNextVisibleTab()
    {
        using var ribbon = new KryptonRibbon();
        var home = new KryptonRibbonTab { Text = "Home" };
        var view = new KryptonRibbonTab { Text = "View" };
        ribbon.RibbonTabs.Add(home);
        ribbon.RibbonTabs.Add(view);
        ribbon.SelectedTab = view;

        ribbon.RibbonTabs.Remove(view);

        Assert.That(ribbon.RibbonTabs, Has.Count.EqualTo(1));
        Assert.That(ribbon.SelectedTab, Is.SameAs(home));
    }

    [Test]
    public void HiddenTab_IsNotSelected()
    {
        using var ribbon = new KryptonRibbon();
        var hidden = new KryptonRibbonTab { Text = "Hidden", Visible = false };
        var visible = new KryptonRibbonTab { Text = "Visible" };
        ribbon.RibbonTabs.Add(hidden);
        ribbon.RibbonTabs.Add(visible);

        Assert.That(ribbon.SelectedTab, Is.SameAs(visible));

        ribbon.SelectedTab = hidden;
        Assert.That(ribbon.SelectedTab, Is.SameAs(visible));
    }

    [Test]
    public void Group_VisibilityAndButtonEnabled_CanChange()
    {
        var tab = new KryptonRibbonTab();
        var group = new KryptonRibbonGroup { TextLine1 = "Clipboard" };
        var button = new KryptonRibbonGroupButton { TextLine1 = "Paste" };
        var triple = new KryptonRibbonGroupTriple();

        Assert.That(group.Visible, Is.True);
        Assert.That(button.Enabled, Is.True);

        tab.Groups.Add(group);
        group.Items.Add(triple);
        triple.Items!.Add(button);
        group.Visible = false;
        button.Enabled = false;

        Assert.That(tab.Groups, Has.Count.EqualTo(1));
        Assert.That(group.Visible, Is.False);
        Assert.That(button.Enabled, Is.False);

        group.Show();
        Assert.That(group.Visible, Is.True);
    }
}
