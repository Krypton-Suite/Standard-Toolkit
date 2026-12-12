#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit.Utilities;

namespace Krypton.Rtl.Tests;

/// <summary>
/// Direction contract for the Utilities font combo. The shared inventory does not discover Utilities controls.
/// </summary>
[TestFixture]
[Apartment(ApartmentState.STA)]
[Category("RightToLeft")]
public class FontComboDirectionTests
{
    [Test]
    public void FontCombo_InheritFollowsTheParent_AndPaintsItsClient()
    {
        using var host = new Form
        {
            ShowInTaskbar = false,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-32000, -32000),
            Size = new Size(640, 480)
        };
        host.Show();
        using var combo = new KryptonFontComboBox { Size = new Size(180, 28) };
        using var styles = new KryptonFontStyleComboBox { Size = new Size(120, 24) };

        AssertHosted(host, combo);
        AssertHosted(host, styles);
    }

    private static void AssertHosted(Form host, Control control)
    {
        control.RightToLeft = RightToLeft.Inherit;
        Assert.That(control.RightToLeft, Is.EqualTo(RightToLeft.No));
        host.Controls.Add(control);
        try
        {
            host.RightToLeft = RightToLeft.Yes;
            control.RightToLeft = RightToLeft.Inherit;
            Assert.That(control.RightToLeft, Is.EqualTo(RightToLeft.Yes));
            control.PerformLayout();
            if (!control.IsHandleCreated)
            {
                _ = control.Handle;
            }

            var client = control.ClientSize;
            Assert.That(client.Width, Is.GreaterThan(0));
            using var bitmap = new Bitmap(client.Width, client.Height);
            control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, client));
            Assert.That(bitmap.Size, Is.EqualTo(client));
        }
        finally
        {
            host.Controls.Remove(control);
            host.RightToLeft = RightToLeft.No;
        }
    }
}
