#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Reflection;
using System.Runtime.InteropServices;
using Krypton.Navigator;
using Krypton.Ribbon;
using Krypton.Test.Common;
using Krypton.Test.WinForms;
using Krypton.Toolkit;
using Krypton.Workspace;

namespace Krypton.Rtl.Tests;

[TestFixture]
[Category("RightToLeft")]
public class DirectionTests : KryptonTestFixture
{
    [TestCase(RightToLeft.No, RightToLeft.No)]
    [TestCase(RightToLeft.Yes, RightToLeft.Yes)]
    [TestCase(RightToLeft.Inherit, RightToLeft.No)]
    public void ChildInherit_ResolvesThroughTheParent(RightToLeft parentDirection, RightToLeft expected)
    {
        using var parent = DirectionHierarchy.Create(parentDirection, RightToLeft.Inherit);
        var child = DirectionHierarchy.Child(parent);

        // WinForms returns the resolved direction. An unparented Inherit parent resolves to No.
        Assert.That(child.RightToLeft, Is.EqualTo(expected));
        parent.RightToLeft = RightToLeft.Yes;
        Assert.That(child.RightToLeft, Is.EqualTo(RightToLeft.Yes));
    }

    [Test]
    public void ExplicitChild_OverridesTheParent()
    {
        using var parent = DirectionHierarchy.Create(RightToLeft.Yes, RightToLeft.No);
        var child = DirectionHierarchy.Child(parent);

        Assert.That(parent.RightToLeft, Is.EqualTo(RightToLeft.Yes));
        Assert.That(child.RightToLeft, Is.EqualTo(RightToLeft.No));
    }

    [Test]
    public void RuntimeSwitch_CanReturnToInherit()
    {
        using var parent = new KryptonPanel { RightToLeft = RightToLeft.No };
        var button = new KryptonButton { Text = "Direction", RightToLeft = RightToLeft.No };
        parent.Controls.Add(button);

        button.RightToLeft = RightToLeft.Yes;
        Assert.That(button.RightToLeft, Is.EqualTo(RightToLeft.Yes));

        button.RightToLeft = RightToLeft.Inherit;
        Assert.That(button.RightToLeft, Is.EqualTo(RightToLeft.No));
        parent.Dispose();
    }

    [Test]
    public void RtlHelpers_MatchTheButtonWidth()
    {
        using var button = new KryptonButton { Text = "Go", Size = new Size(100, 24) };
        var ltr = CommonHelper.GetRtlAwareXPosition(button.Width, 20, 4, false);
        var rtl = CommonHelper.GetRtlAwareXPosition(button.Width, 20, 4, true);

        Assert.That(ltr, Is.EqualTo(4));
        Assert.That(rtl, Is.EqualTo(76));
    }

    [Test]
    public void ButtonAndLabel_DrawAtTheirClientSize()
    {
        using var host = new ControlHost();
        var button = new KryptonButton { Text = "Render", Size = new Size(120, 32) };
        var label = new KryptonLabel { Text = "Label", Size = new Size(120, 24) };
        host.Form.Controls.Add(button);
        host.Form.Controls.Add(label);
        host.CreateHandle();

        using var buttonImage = RenderCapture.Capture(button);
        using var labelImage = RenderCapture.Capture(label);

        Assert.That(buttonImage.Width, Is.EqualTo(button.ClientSize.Width));
        Assert.That(buttonImage.Height, Is.EqualTo(button.ClientSize.Height));
        Assert.That(labelImage.Width, Is.EqualTo(label.ClientSize.Width));
        Assert.That(labelImage.Height, Is.EqualTo(label.ClientSize.Height));
    }

    [Test]
    public void ProgressBar_AcceptsBothDirections()
    {
        using var bar = new KryptonProgressBar { Value = 40, Size = new Size(160, 24) };
        bar.RightToLeft = RightToLeft.No;
        Assert.That(bar.RightToLeft, Is.EqualTo(RightToLeft.No));
        bar.RightToLeft = RightToLeft.Yes;
        Assert.That(bar.RightToLeft, Is.EqualTo(RightToLeft.Yes));
        Assert.That(bar.Value, Is.EqualTo(40));
    }

    [Test]
    public void DataGridView_DisplayIndex_StaysInInsertionOrder()
    {
        using var grid = new KryptonDataGridView { Size = new Size(300, 120) };
        grid.Columns.Add("Left", "Left");
        grid.Columns.Add("Right", "Right");
        grid.RightToLeft = RightToLeft.Yes;

        Assert.That(grid.Columns[0].DisplayIndex, Is.EqualTo(0));
        Assert.That(grid.Columns[1].DisplayIndex, Is.EqualTo(1));
        Assert.That(grid.RightToLeft, Is.EqualTo(RightToLeft.Yes));
    }

    [Test]
    public void NavigatorPages_KeepLogicalOrderWhenDirectionChanges()
    {
        using var navigator = new KryptonNavigator { Size = new Size(320, 180) };
        navigator.Pages.Add(new KryptonPage { Text = "First" });
        navigator.Pages.Add(new KryptonPage { Text = "Second" });
        navigator.RightToLeft = RightToLeft.Yes;
        navigator.RightToLeftLayout = true;

        Assert.That(navigator.Pages.Cast<KryptonPage>().Select(page => page.Text), Is.EqualTo(new[] { "First", "Second" }));
        Assert.That(navigator.SelectedPage!.Text, Is.EqualTo("First"));
        navigator.RightToLeft = RightToLeft.No;
        navigator.RightToLeftLayout = false;
        Assert.That(navigator.SelectedPage.Text, Is.EqualTo("First"));
    }

    [Test]
    public void RibbonTabs_KeepLogicalOrderWhenDirectionChanges()
    {
        using var ribbon = new KryptonRibbon { Size = new Size(480, 120) };
        ribbon.RibbonTabs.Add(new KryptonRibbonTab { Text = "Home" });
        ribbon.RibbonTabs.Add(new KryptonRibbonTab { Text = "View" });
        ribbon.RightToLeft = RightToLeft.Yes;

        Assert.That(ribbon.RibbonTabs.Cast<KryptonRibbonTab>().Select(tab => tab.Text), Is.EqualTo(new[] { "Home", "View" }));
        Assert.That(ribbon.SelectedTab!.Text, Is.EqualTo("Home"));
    }

    [Test]
    public void Workspace_LogicalRtl_PacksHorizontalCellsFromTheRight()
    {
        using var host = new ControlHost();
        var workspace = host.Add(new KryptonWorkspace());
        var cellA = Cell("RtlCellA", "A");
        var top = Cell("RtlCellTop", "Top");
        var bottom = Cell("RtlCellBottom", "Bottom");
        var cellC = Cell("RtlCellC", "C");
        var stacked = new KryptonWorkspaceSequence(Orientation.Vertical);
        stacked.Children!.Add(top);
        stacked.Children.Add(bottom);
        workspace.Root.Orientation = Orientation.Horizontal;
        workspace.Root.Children!.Add(cellA);
        workspace.Root.Children.Add(stacked);
        workspace.Root.Children.Add(cellC);
        host.Show();
        workspace.PerformLayout();
        UiThread.Pump();

        Assert.That(Names(workspace), Is.EqualTo("RtlCellA,[RtlCellTop,RtlCellBottom],RtlCellC"));
        Assert.That(cellA.Left, Is.LessThan(cellC.Left));
        Assert.That(top.Top, Is.LessThan(bottom.Top));
        AssertCloseButtonSide(cellA, expectOnRight: true);

        host.Form.RightToLeft = RightToLeft.Yes;
        host.Form.RightToLeftLayout = true;
        UiThread.Pump();
        workspace.PerformLayout();
        UiThread.Pump();

        Assert.That(workspace.RightToLeftLayout, Is.True);
        Assert.That(cellA.RightToLeftLayout, Is.True);
        Assert.That(cellA.Left, Is.GreaterThan(cellC.Left), "RTL packs the first cell from the right.");
        Assert.That(top.Top, Is.LessThan(bottom.Top), "A vertical sequence stays top-to-bottom.");
        AssertCloseButtonSide(cellA, expectOnRight: false);
        Assert.That(Names(workspace), Is.EqualTo("RtlCellA,[RtlCellTop,RtlCellBottom],RtlCellC"));

        var saved = workspace.SaveLayoutToArray();
        host.Form.RightToLeftLayout = false;
        UiThread.Pump();
        workspace.PerformLayout();
        Assert.That(cellA.Left, Is.LessThan(cellC.Left), "RightToLeft without RightToLeftLayout does not reverse columns.");

        host.Form.RightToLeftLayout = true;
        workspace.LoadLayoutFromArray(saved);
        workspace.PerformLayout();
        UiThread.Pump();
        Assert.That(Names(workspace), Is.EqualTo("RtlCellA,[RtlCellTop,RtlCellBottom],RtlCellC"));
    }

    [Test]
    public void KryptonForm_CloseButton_FollowsRightToLeftLayout()
    {
        AssertCloseSide(rtlLayout: false);
        AssertCloseSide(rtlLayout: true);
    }

    private static void AssertCloseSide(bool rtlLayout)
    {
        using var form = new KryptonForm
        {
            Text = "Caption Test ABC",
            ControlBox = true,
            MinimizeBox = true,
            MaximizeBox = true,
            FormBorderStyle = FormBorderStyle.Sizable,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(80, 80),
            Size = new Size(480, 280),
            RightToLeft = rtlLayout ? RightToLeft.Yes : RightToLeft.No,
            RightToLeftLayout = rtlLayout
        };

        form.Show();
        UiThread.Pump(6);

        var screenToWindow = typeof(VisualForm).GetMethod("ScreenToWindow", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.That(screenToWindow, Is.Not.Null);
        var windowPoint = (Point)screenToWindow!.Invoke(form, new object[] { new Point(form.Left + 2, form.Top + 40) })!;
        Assert.That(windowPoint.X, Is.LessThan(40), "ScreenToWindow keeps the physical left origin.");

        var hits = new List<int>();
        for (var y = 8; y <= 36; y += 4)
        {
            for (var x = 0; x < form.Width; x += 4)
            {
                if (form.HitTestCloseButton(new Point(x, y)))
                {
                    hits.Add(x);
                }
            }
        }

        Assert.That(hits, Is.Not.Empty, "The close button has a hit area.");
        var average = hits.Average();
        if (rtlLayout)
        {
            Assert.That(average, Is.LessThan(form.Width / 2d), "RTL layout places Close on the physical left.");
        }
        else
        {
            Assert.That(average, Is.GreaterThan(form.Width / 2d), "LTR places Close on the physical right.");
        }

        var region = CreateRectRgn(0, 0, 0, 0);
        try
        {
            var regionType = GetWindowRgn(form.Handle, region);
            var leftChrome = regionType == 0 || PtInRegion(region, 0, 12);
            var rightChrome = regionType == 0 || PtInRegion(region, form.Width - 1, 12);
            Assert.That(leftChrome, Is.True, "The window region includes the physical left chrome.");
            Assert.That(rightChrome, Is.True, "The window region includes the physical right chrome.");
        }
        finally
        {
            if (region != IntPtr.Zero)
            {
                DeleteObject(region);
            }
        }

        form.Close();
    }

    [DllImport("user32.dll")]
    private static extern int GetWindowRgn(IntPtr hWnd, IntPtr hRgn);

    [DllImport("gdi32.dll")]
    private static extern IntPtr CreateRectRgn(int left, int top, int right, int bottom);

    [DllImport("gdi32.dll")]
    private static extern bool DeleteObject(IntPtr hObject);

    [DllImport("gdi32.dll")]
    private static extern bool PtInRegion(IntPtr region, int x, int y);

    private static void AssertCloseButtonSide(KryptonWorkspaceCell cell, bool expectOnRight)
    {
        cell.PerformLayout();
        UiThread.Pump();
        var rect = ButtonRectangle(cell, cell.Button.CloseButton);
        Assert.That(rect.Width, Is.GreaterThan(0), "The cell close button has a layout rectangle.");
        var centre = rect.X + (rect.Width / 2);
        if (expectOnRight)
        {
            Assert.That(centre, Is.GreaterThan(cell.Width / 2), "LTR places the cell close button on the right.");
        }
        else
        {
            Assert.That(centre, Is.LessThan(cell.Width / 2), "RTL places the cell close button on the left.");
        }
    }

    private static Rectangle ButtonRectangle(KryptonNavigator navigator, object spec)
    {
        var builder = typeof(KryptonNavigator).GetProperty("ViewBuilder", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(navigator);
        if (builder == null)
        {
            return Rectangle.Empty;
        }

        object? manager = null;
        for (var type = builder.GetType(); type != null; type = type.BaseType)
        {
            var field = type.GetField("_buttonManager", BindingFlags.Instance | BindingFlags.NonPublic);
            if (field != null)
            {
                manager = field.GetValue(builder);
                break;
            }
        }

        var method = manager?.GetType().GetMethod("GetButtonRectangle");
        return method == null ? Rectangle.Empty : (Rectangle)method.Invoke(manager, new[] { spec })!;
    }

    private static KryptonWorkspaceCell Cell(string name, string title)
    {
        var cell = new KryptonWorkspaceCell
        {
            UniqueName = name,
            StarSize = "50*,50*"
        };
        cell.Pages.Add(new KryptonPage
        {
            Text = title,
            UniqueName = name + "Page"
        });
        return cell;
    }

    private static string Names(KryptonWorkspace workspace)
    {
        var names = new List<string>();
        foreach (System.ComponentModel.Component child in workspace.Root.Children!)
        {
            if (child is KryptonWorkspaceCell cell)
            {
                names.Add(cell.UniqueName);
            }
            else if (child is KryptonWorkspaceSequence sequence)
            {
                var nested = sequence.Children!.OfType<KryptonWorkspaceCell>().Select(item => item.UniqueName);
                names.Add("[" + string.Join(",", nested) + "]");
            }
        }

        return string.Join(",", names);
    }
}
