#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Runtime.InteropServices;
using Krypton.Test.WinForms;
using Krypton.Toolkit;

namespace Krypton.WinForms.Integration.Tests;

/// <summary>
/// Borderless top-level and MDI `Dock.Fill` children have no `WS_CAPTION` after `Show`.
/// This fixture hosts the MDI parent itself
/// and opens the dock-fill child with the same sequence, so TestForm is not required.
/// </summary>
[TestFixture]
[Category("Integration")]
public class BorderlessFormCaptionTests
{
    [Test]
    public void TopLevelNone_ClearsTheSystemCaption()
    {
        using var top = new KryptonForm
        {
            FormBorderStyle = FormBorderStyle.None,
            Text = "Borderless top-level #2922",
            StartPosition = FormStartPosition.Manual,
            Location = new Point(40, 40),
            Size = new Size(400, 200)
        };
        try
        {
            top.Show();
            UiThread.Pump();
            AssertNoSystemCaption(top, "Top-level");
        }
        finally
        {
            top.Close();
        }
    }

    [Test]
    public void MdiDockFillChild_ClearsTheSystemCaption_AndActivates()
    {
        using var host = new KryptonForm
        {
            Text = "Borderless MDI host",
            IsMdiContainer = true,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(40, 40),
            Size = new Size(800, 600)
        };
        var activateCount = 0;
        host.MdiChildActivate += (_, _) => activateCount++;
        try
        {
            host.Show();
            host.Activate();
            UiThread.Pump();

            var mdiClient = FindMdiClient(host);
            Assert.That(mdiClient, Is.Not.Null, "Host has an MdiClient");
            var before = Native.GetExStyle(mdiClient!.Handle);
            Assert.That(before & Native.WsExClientEdge, Is.EqualTo(0u), "MdiClient WS_EX_CLIENTEDGE stripped before child create");

            using var child = OpenDockFillChild(host);
            UiThread.Pump(8);
            Assert.That(child.IsMdiChild, Is.True, "Dock.Fill child IsMdiChild");
            Assert.That(child.Dock, Is.EqualTo(DockStyle.Fill), "Child Dock is Fill");
            AssertNoSystemCaption(child, "MDI Dock.Fill child");
            Assert.That(activateCount, Is.GreaterThanOrEqualTo(1), "MdiChildActivate fired");

            mdiClient = FindMdiClient(host);
            Assert.That(mdiClient, Is.Not.Null, "Host has an MdiClient");
            var after = Native.GetExStyle(mdiClient!.Handle);
            Assert.That(after & Native.WsExClientEdge, Is.EqualTo(0u), "MdiClient WS_EX_CLIENTEDGE stripped while Dock.Fill None child is visible");
        }
        finally
        {
            host.Close();
        }
    }

    private static KryptonForm OpenDockFillChild(KryptonForm host)
    {
        var child = new KryptonForm
        {
            FormBorderStyle = FormBorderStyle.None,
            Text = "Borderless MDI child",
            ShowIcon = false,
            ShowInTaskbar = false,
            MdiParent = host,
            Dock = DockStyle.Fill
        };
        var caption = new KryptonLabel
        {
            Dock = DockStyle.Top,
            LabelStyle = LabelStyle.TitleControl
        };
        caption.Values.Text = child.Text + "  (custom title bar — no system caption)";
        var body = new KryptonWrapLabel
        {
            Dock = DockStyle.Fill,
            Text = "Borderless dock-fill child."
        };
        var panel = new KryptonPanel { Dock = DockStyle.Fill };
        panel.Controls.Add(body);
        panel.Controls.Add(caption);
        child.Controls.Add(panel);
        child.Show();
        return child;
    }

    private static void AssertNoSystemCaption(KryptonForm form, string label)
    {
        var style = Native.GetStyle(form.Handle);
        Assert.That(style & Native.WsCaption, Is.EqualTo(0u), label + " WS_CAPTION is clear");
        Assert.That(form.FormBorderStyle, Is.EqualTo(FormBorderStyle.None), label + " FormBorderStyle is None");
        Assert.That(form.Height, Is.EqualTo(form.ClientSize.Height), label + " window height equals client height");
        var ex = Native.GetExStyle(form.Handle);
        Assert.That(ex & Native.WsExClientEdge, Is.EqualTo(0u), label + " WS_EX_CLIENTEDGE is clear");
        var borders = form.RealWindowBorders;
        Assert.That(borders.Left, Is.EqualTo(0));
        Assert.That(borders.Top, Is.EqualTo(0));
        Assert.That(borders.Right, Is.EqualTo(0));
        Assert.That(borders.Bottom, Is.EqualTo(0), label + " RealWindowBorders is empty");
    }

    private static MdiClient? FindMdiClient(Form host)
    {
        foreach (Control control in host.Controls)
        {
            if (control is MdiClient client)
            {
                return client;
            }
        }

        return null;
    }

    private static class Native
    {
        public const int GwlStyle = -16;
        public const int GwlExStyle = -20;
        public const uint WsCaption = 0x00C00000;
        public const uint WsExClientEdge = 0x00000200;

        public static uint GetStyle(IntPtr handle) => GetLong(handle, GwlStyle);

        public static uint GetExStyle(IntPtr handle) => GetLong(handle, GwlExStyle);

        private static uint GetLong(IntPtr handle, int index) =>
            IntPtr.Size == 8
                ? unchecked((uint)GetWindowLongPtr64(handle, index).ToInt64())
                : unchecked((uint)GetWindowLong32(handle, index));

        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
        private static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
        private static extern int GetWindowLong32(IntPtr hWnd, int nIndex);
    }
}
