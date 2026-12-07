#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Text;
using Krypton.Docking;
using Krypton.Navigator;
using Krypton.Ribbon;
using Krypton.Test.Common;
using Krypton.Test.WinForms;
using Krypton.Toolkit;
using Krypton.Workspace;

namespace Krypton.WinForms.Integration.Tests;

[TestFixture]
[Category("Integration")]
public class WinFormsIntegrationTests : KryptonTestFixture
{
    [Test]
    public void PaletteChange_DoesNotDisposeTheControls()
    {
        using var host = new ControlHost();
        var button = host.Add(new KryptonButton { Text = "Palette" }, dockFill: false);
        var label = new KryptonLabel { Text = "Label" };
        var panel = new KryptonPanel();
        host.Form.Controls.Add(label);
        host.Form.Controls.Add(panel);
        host.CreateHandle();

        ControlHost.ApplyCorePalette(PaletteMode.Office2007Blue);
        UiThread.Pump();
        Assert.That(button.IsDisposed, Is.False);
        Assert.That(label.Text, Is.EqualTo("Label"));

        ControlHost.ApplyCorePalette(PaletteMode.Office2007Black);
        UiThread.Pump();
        Assert.That(panel.IsHandleCreated || !panel.IsDisposed, Is.True);
        Assert.That(button.Enabled, Is.True);
    }

    [Test]
    public void DataGridView_ColumnsRowsAndScrollBars_Update()
    {
        using var host = new ControlHost();
        var grid = host.Add(new KryptonDataGridView());
        grid.AllowUserToAddRows = false;
        grid.Columns.Add("Name", "Name");
        grid.Columns.Add("Value", "Value");
        grid.Rows.Add("A", "1");
        grid.Rows.Add("B", "2");
        grid.ScrollBars = ScrollBars.Both;
        grid.StateNormal.Border.Rounding = 8f;
        host.CreateHandle();
        UiThread.EnsureHandle(grid);

        Assert.That(grid.Columns[0].DisplayIndex, Is.EqualTo(0));
        Assert.That(grid.Rows.Count, Is.EqualTo(2));
        Assert.That(grid.ScrollBars, Is.EqualTo(ScrollBars.Both));

        var detached = grid.Controls.OfType<KryptonVScrollBar>().FirstOrDefault();
        if (grid.StateNormal.Border.Rounding > 0f)
        {
            Assert.That(detached, Is.Not.Null, "Corner rounding should host a detached vertical scrollbar.");
        }
    }

    [Test]
    [Category("InteractiveDesktop")]
    public void DataGridView_DetachedScrollbarDrag_IsExcludedFromTheDefaultRun()
    {
        Assert.Ignore("Dragging a detached scrollbar needs an interactive pointer. The layout test covers creation and state.");
    }

    [Test]
    public void Docking_SaveAndLoad_KeepsTheWorkspaceName()
    {
        using var firstHost = new ControlHost();
        var workspace = firstHost.Add(new KryptonDockableWorkspace());
        using var manager = new KryptonDockingManager("Main");
        manager.ManageWorkspace("Primary", "Store", workspace);
        var bytes = manager.SaveConfigToArray(Encoding.Unicode);

        using var secondHost = new ControlHost();
        var secondWorkspace = secondHost.Add(new KryptonDockableWorkspace());
        using var restored = new KryptonDockingManager("Main");
        restored.ManageWorkspace("Primary", "Store", secondWorkspace);
        restored.LoadConfigFromArray(bytes);

        Assert.That(restored.Name, Is.EqualTo("Main"));
        Assert.That(restored.ResolvePath("Primary"), Is.Not.Null);
        Assert.That(secondWorkspace.IsDisposed, Is.False);
    }

    [Test]
    [Category("InteractiveDesktop")]
    public void Docking_DragAndDrop_IsExcludedFromTheDefaultRun()
    {
        Assert.Ignore("Docking drag-and-drop needs pointer input. Persistence is covered without a drag gesture.");
    }

    [Test]
    public void Navigator_SwitchInsertAndRemovePages()
    {
        using var host = new ControlHost();
        var navigator = host.Add(new KryptonNavigator());
        navigator.Pages.Add(new KryptonPage { Text = "One" });
        navigator.Pages.Add(new KryptonPage { Text = "Two" });
        navigator.Pages.Add(new KryptonPage { Text = "Three" });
        host.CreateHandle();

        navigator.SelectedIndex = 2;
        Assert.That(navigator.SelectedPage!.Text, Is.EqualTo("Three"));

        var inserted = new KryptonPage { Text = "Inserted" };
        navigator.Pages.Insert(1, inserted);
        Assert.That(navigator.Pages[1], Is.SameAs(inserted));

        navigator.Pages.Remove(navigator.SelectedPage!);
        Assert.That(navigator.SelectedPage, Is.Not.Null);
        Assert.That(navigator.Pages.Cast<KryptonPage>().Any(page => page.Text == "Three"), Is.False);
    }

    [Test]
    public void Ribbon_TabSelectionAndGroupVisibility()
    {
        using var host = new ControlHost();
        var ribbon = host.Add(new KryptonRibbon());
        var home = new KryptonRibbonTab { Text = "Home" };
        var view = new KryptonRibbonTab { Text = "View" };
        var group = new KryptonRibbonGroup { TextLine1 = "Clipboard" };
        home.Groups.Add(group);
        ribbon.RibbonTabs.Add(home);
        ribbon.RibbonTabs.Add(view);
        host.CreateHandle();

        ribbon.SelectedTab = view;
        Assert.That(ribbon.SelectedTab, Is.SameAs(view));

        group.Visible = false;
        Assert.That(group.Visible, Is.False);
        Assert.That(ribbon.IsDisposed, Is.False);
    }

    [Test]
    public void Workspace_Restore_KeepsTheCells()
    {
        using var host = new ControlHost();
        var workspace = host.Add(new KryptonWorkspace());
        workspace.Root.Orientation = Orientation.Horizontal;
        var left = new KryptonWorkspaceCell { UniqueName = "Left" };
        left.Pages.Add(new KryptonPage { Text = "Left", UniqueName = "LeftPage" });
        var right = new KryptonWorkspaceCell { UniqueName = "Right" };
        right.Pages.Add(new KryptonPage { Text = "Right", UniqueName = "RightPage" });
        workspace.Root.Children!.Add(left);
        workspace.Root.Children.Add(right);
        var bytes = workspace.SaveLayoutToArray();

        workspace.LoadLayoutFromArray(bytes);

        Assert.That(workspace.Root.Children!.OfType<KryptonWorkspaceCell>().Select(cell => cell.UniqueName), Is.EqualTo(new[] { "Left", "Right" }));
        Assert.That(workspace.Root.Orientation, Is.EqualTo(Orientation.Horizontal));
    }

    [Test]
    public void ParentDispose_DisposesTheChild()
    {
        var parent = new KryptonPanel { RightToLeft = RightToLeft.Yes };
        var child = new KryptonButton { RightToLeft = RightToLeft.Inherit, Text = "Child" };
        parent.Controls.Add(child);

        Assert.That(child.RightToLeft, Is.EqualTo(RightToLeft.Yes));
        parent.Dispose();

        Assert.That(child.IsDisposed, Is.True);
        Assert.That(parent.IsDisposed, Is.True);
    }

    [Test]
    public void KryptonButton_NUnitWinFormsClick_RaisesClick()
    {
        using var host = new ControlHost();
        var clicked = false;
        var button = host.Add(new KryptonButton
        {
            Name = "hostedButton",
            Text = "Click",
            Size = new Size(120, 32)
        }, dockFill: false);
        button.Click += (sender, args) => clicked = true;
        host.Form.Name = "KryptonButtonHost";
        host.Show();

        var tester = new KryptonButtonTester("hostedButton", host.Form);
        tester.Click();

        Assert.That(clicked, Is.True);
    }
}
