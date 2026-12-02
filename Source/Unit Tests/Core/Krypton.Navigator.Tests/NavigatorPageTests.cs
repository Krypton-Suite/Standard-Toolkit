#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Navigator;
using Krypton.Test.Common;

namespace Krypton.Navigator.Tests;

[TestFixture]
[Category("Unit")]
public class NavigatorPageTests : KryptonTestFixture
{
    [Test]
    public void EmptyNavigator_HasNoSelection()
    {
        using var navigator = new KryptonNavigator();

        Assert.That(navigator.Pages, Is.Empty);
        Assert.That(navigator.SelectedPage, Is.Null);
        Assert.That(navigator.SelectedIndex, Is.EqualTo(-1));
    }

    [Test]
    public void Add_SelectsTheFirstVisiblePage_AndPreservesOrder()
    {
        using var navigator = new KryptonNavigator();
        var first = Page("One");
        var second = Page("Two");
        var third = Page("Three");

        navigator.Pages.Add(first);
        navigator.Pages.Add(second);
        navigator.Pages.Insert(0, third);

        Assert.That(navigator.Pages.Cast<KryptonPage>().Select(page => page.Text), Is.EqualTo(new[] { "Three", "One", "Two" }));
        Assert.That(navigator.SelectedPage, Is.SameAs(first));
        Assert.That(navigator.SelectedIndex, Is.EqualTo(1));
    }

    [Test]
    public void SelectedIndex_ChangesTheSelectedPage()
    {
        using var navigator = new KryptonNavigator();
        navigator.Pages.Add(Page("One"));
        navigator.Pages.Add(Page("Two"));

        var raised = 0;
        navigator.SelectedPageChanged += (_, _) => raised++;
        navigator.SelectedIndex = 1;

        Assert.That(navigator.SelectedPage!.Text, Is.EqualTo("Two"));
        Assert.That(raised, Is.EqualTo(1));

        navigator.SelectedIndex = 1;
        Assert.That(raised, Is.EqualTo(1), "Setting the same index must not raise again.");
    }

    [Test]
    public void SelectedIndex_OutOfRange_Throws()
    {
        using var navigator = new KryptonNavigator();
        navigator.Pages.Add(Page("One"));

        Assert.Throws<ArgumentOutOfRangeException>(() => navigator.SelectedIndex = 4);
        Assert.Throws<ArgumentOutOfRangeException>(() => navigator.SelectedIndex = -1);
    }

    [Test]
    public void SelectedPage_Null_Throws()
    {
        using var navigator = new KryptonNavigator();
        navigator.Pages.Add(Page("One"));

        Assert.Throws<ArgumentOutOfRangeException>(() => navigator.SelectedPage = null);
    }

    [Test]
    public void SelectedPage_NotInCollection_LeavesTheSelection()
    {
        using var navigator = new KryptonNavigator();
        var first = Page("One");
        navigator.Pages.Add(first);

        navigator.SelectedPage = Page("Missing");

        Assert.That(navigator.SelectedPage, Is.SameAs(first));
    }

    [Test]
    public void Remove_SelectedPage_SelectsAnotherRemainingPage()
    {
        using var navigator = new KryptonNavigator();
        var first = Page("One");
        var second = Page("Two");
        navigator.Pages.Add(first);
        navigator.Pages.Add(second);
        navigator.SelectedPage = second;

        navigator.Pages.Remove(second);

        Assert.That(navigator.Pages, Has.Count.EqualTo(1));
        Assert.That(navigator.SelectedPage, Is.SameAs(first));
    }

    [Test]
    public void Remove_LastPage_ClearsTheSelection()
    {
        using var navigator = new KryptonNavigator();
        var only = Page("Only");
        navigator.Pages.Add(only);

        navigator.Pages.Remove(only);

        Assert.That(navigator.Pages, Is.Empty);
        Assert.That(navigator.SelectedPage, Is.Null);
        Assert.That(navigator.SelectedIndex, Is.EqualTo(-1));
    }

    [Test]
    public void AllowTabSelect_False_RejectsSelectionChanges()
    {
        using var navigator = new KryptonNavigator
        {
            AllowTabSelect = false
        };
        navigator.Pages.Add(Page("One"));
        navigator.Pages.Add(Page("Two"));

        Assert.Throws<System.Reflection.TargetException>(() => navigator.SelectedIndex = 1);
    }

    [Test]
    public void PageCollection_Lookup_PrefersUniqueName()
    {
        var pages = new KryptonPageCollection();
        var page = Page("Caption");
        page.UniqueName = "Unique";
        page.Name = "DesignName";
        pages.Add(page);

        Assert.That(pages["Unique"], Is.SameAs(page));
        Assert.That(pages["DesignName"], Is.SameAs(page));
        Assert.That(pages["Caption"], Is.SameAs(page));
        Assert.That(pages["missing"], Is.Null);
    }

    private static KryptonPage Page(string text) => new KryptonPage { Text = text };
}
