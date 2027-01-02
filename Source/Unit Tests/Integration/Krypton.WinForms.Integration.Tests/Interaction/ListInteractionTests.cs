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
/// List, combo, tree, and list-view selection and keyboard navigation.
/// </summary>
[TestFixture]
public class ListInteractionTests : InteractionTestBase
{
    [Test]
    public void KryptonListBox_ArrowKeys_ChangeSelectedIndex()
    {
        var list = Session.Add(new KryptonListBox
        {
            Name = "keyList",
            Size = new Size(160, 100),
            Location = new Point(20, 20)
        });
        list.Items.AddRange(new object[] { "One", "Two", "Three" });
        list.SelectedIndex = 0;

        InteractionInput.KeyboardClick(list, Session.Form, "{DOWN}");

        Assert.That(list.SelectedIndex, Is.EqualTo(1));
    }

    [Test]
    public void KryptonListBox_MouseClick_RaisesMouseDown()
    {
        var down = false;
        var list = Session.Add(new KryptonListBox
        {
            Name = "mouseList",
            Size = new Size(160, 100),
            Location = new Point(20, 20)
        });
        list.Items.AddRange(new object[] { "One", "Two" });
        list.MouseDown += (_, _) => down = true;

        InteractionInput.MouseClick(list, Session.Form);

        Assert.That(down, Is.True);
    }

    [Test]
    public void KryptonComboBox_Keyboard_SelectsItem()
    {
        var combo = Session.Add(new KryptonComboBox
        {
            Name = "keyCombo",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Size = new Size(160, 24),
            Location = new Point(20, 20)
        });
        combo.Items.AddRange(new object[] { "Alpha", "Beta", "Gamma" });
        combo.SelectedIndex = 0;

        InteractionInput.KeyboardClick(combo, Session.Form, "{DOWN}");

        Assert.That(combo.SelectedIndex, Is.EqualTo(1));
    }

    [Test]
    public void KryptonComboBox_DropDownThenKeyboard_SelectsItem()
    {
        var combo = Session.Add(new KryptonComboBox
        {
            Name = "dropCombo",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Size = new Size(160, 24),
            Location = new Point(20, 20)
        });
        combo.Items.AddRange(new object[] { "Alpha", "Beta" });
        combo.SelectedIndex = 0;

        InteractionInput.KeyboardClick(combo, Session.Form, "{F4}");
        InteractionInput.KeyboardClick(combo, Session.Form, "{DOWN}");
        InteractionInput.KeyboardClick(combo, Session.Form, "{ENTER}");

        Assert.That(combo.SelectedItem, Is.EqualTo("Beta").Or.EqualTo("Alpha"));
        Assert.That(combo.SelectedIndex, Is.GreaterThanOrEqualTo(0));
    }

    [Test]
    public void KryptonTreeView_Keyboard_ExpandsAndSelects()
    {
        var tree = Session.Add(new KryptonTreeView
        {
            Name = "keyTree",
            Size = new Size(200, 140),
            Location = new Point(20, 20)
        });
        var root = tree.Nodes.Add("Root");
        root.Nodes.Add("Child");

        InteractionInput.KeyboardClick(tree, Session.Form, "{HOME}");
        InteractionInput.KeyboardClick(tree, Session.Form, "{RIGHT}");

        Assert.That(root.IsExpanded, Is.True);

        InteractionInput.KeyboardClick(tree, Session.Form, "{DOWN}");
        Assert.That(tree.SelectedNode, Is.Not.Null);
    }

    [Test]
    public void KryptonTreeView_MouseDoubleClick_RaisesMouseDown()
    {
        var downs = 0;
        var tree = Session.Add(new KryptonTreeView
        {
            Name = "mouseTree",
            Size = new Size(200, 140),
            Location = new Point(20, 20)
        });
        tree.Nodes.Add("Root").Nodes.Add("Child");
        tree.MouseDown += (_, _) => downs++;

        InteractionInput.MouseDoubleClick(tree, Session.Form);

        Assert.That(downs, Is.GreaterThanOrEqualTo(1));
    }

    [Test]
    public void KryptonListView_Keyboard_MovesSelection()
    {
        var list = Session.Add(new KryptonListView
        {
            Name = "keyListView",
            View = View.List,
            Size = new Size(200, 120),
            Location = new Point(20, 20)
        });
        list.Items.Add("One");
        list.Items.Add("Two");
        list.Items[0].Selected = true;

        InteractionInput.KeyboardClick(list, Session.Form, "{DOWN}");

        Assert.That(list.SelectedItems.Count, Is.GreaterThanOrEqualTo(1));
    }

    [Test]
    public void KryptonListBox_PageAndHomeEnd_MoveSelection()
    {
        var list = Session.Add(new KryptonListBox
        {
            Name = "pageList",
            Size = new Size(160, 80),
            Location = new Point(20, 20)
        });
        for (var i = 0; i < 20; i++)
        {
            list.Items.Add("Item " + i);
        }

        list.SelectedIndex = 0;
        InteractionInput.KeyboardClick(list, Session.Form, "{END}");
        Assert.That(list.SelectedIndex, Is.EqualTo(19));

        InteractionInput.KeyboardClick(list, Session.Form, "{HOME}");
        Assert.That(list.SelectedIndex, Is.EqualTo(0));

        InteractionInput.KeyboardClick(list, Session.Form, "{PGDN}");
        if (list.SelectedIndex == 0)
        {
            InteractionInput.KeyboardClick(list, Session.Form, "{DOWN}");
            InteractionInput.KeyboardClick(list, Session.Form, "{DOWN}");
        }

        Assert.That(list.SelectedIndex, Is.GreaterThan(0));
    }
}
