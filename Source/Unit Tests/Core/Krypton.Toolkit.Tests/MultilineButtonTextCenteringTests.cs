#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Test.Common;
using Krypton.Test.WinForms;
using Krypton.Toolkit;

namespace Krypton.Toolkit.Tests;

/// <summary>
/// Issue #4767: multi-line button text stays vertically centered as corner rounding grows.
/// </summary>
[TestFixture]
[Category("Unit")]
public class MultilineButtonTextCenteringTests : KryptonTestFixture
{
    private const int ButtonWidth = 160;
    private const int ButtonHeight = 42;

    [Test]
    public void MultilineText_StaysVerticallyCentered_AsRoundingGrows()
    {
        using var host = new Form
        {
            ShowInTaskbar = false,
            FormBorderStyle = FormBorderStyle.FixedToolWindow,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-3200, -3200),
            ClientSize = new Size(400, 220)
        };

        var singleNone = AddButton(host, @"Hours", 0f, 8);
        var multiNone = AddButton(host, "Work\r\nForms", 0f, 8 + ButtonHeight);
        var singleRounded = AddButton(host, @"Hours", 15f, 8);
        var multiRounded = AddButton(host, "Work\r\nForms", 15f, 8 + ButtonHeight);
        singleRounded.Left = ButtonWidth + 16;
        multiRounded.Left = ButtonWidth + 16;

        host.Show();
        UiThread.Pump();

        double mid = ButtonHeight / 2d;
        double singleNoneCenter = DarkInkCenterY(RenderCapture.Capture(singleNone));
        double multiNoneCenter = DarkInkCenterY(RenderCapture.Capture(multiNone));
        double singleRoundedCenter = DarkInkCenterY(RenderCapture.Capture(singleRounded));
        double multiRoundedCenter = DarkInkCenterY(RenderCapture.Capture(multiRounded));

        Assert.That(singleNoneCenter, Is.EqualTo(mid).Within(3d), "Single-line text at rounding 0");
        Assert.That(multiNoneCenter, Is.EqualTo(mid).Within(3d), "Multi-line text at rounding 0");
        Assert.That(singleRoundedCenter, Is.EqualTo(mid).Within(3d), "Single-line text at rounding 15");
        Assert.That(multiRoundedCenter, Is.EqualTo(mid).Within(3d), "Multi-line text at rounding 15");
        Assert.That(multiRoundedCenter, Is.EqualTo(multiNoneCenter).Within(2d),
            "Multi-line ink must not drop when rounding increases");
    }

    private static KryptonButton AddButton(Control parent, string text, float rounding, int top)
    {
        var button = new KryptonButton
        {
            Text = text,
            AutoSize = false,
            Size = new Size(ButtonWidth, ButtonHeight),
            Location = new Point(8, top)
        };

        button.StateCommon.Back.ColorStyle = PaletteColorStyle.Solid;
        button.StateCommon.Back.Color1 = Color.White;
        button.StateCommon.Back.Color2 = Color.White;
        button.StateCommon.Border.Draw = InheritBool.True;
        button.StateCommon.Border.Color1 = Color.White;
        button.StateCommon.Border.Color2 = Color.White;
        button.StateCommon.Border.Width = 1;
        button.StateCommon.Border.Rounding = rounding;
        button.StateCommon.Content.ShortText.Color1 = Color.Black;
        button.StateCommon.Content.ShortText.ColorStyle = PaletteColorStyle.Solid;
        button.StateCommon.Content.ShortText.MultiLine = InheritBool.True;
        button.StateCommon.Content.ShortText.TextH = PaletteRelativeAlign.Center;
        button.StateCommon.Content.ShortText.TextV = PaletteRelativeAlign.Center;
        button.StateCommon.Content.ShortText.Font = new Font(@"Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point);
        parent.Controls.Add(button);
        return button;
    }

    /// <summary>
    /// Average Y of near-black pixels, or -1 when the capture has no text ink.
    /// </summary>
    private static double DarkInkCenterY(Bitmap bitmap)
    {
        long sum = 0;
        var count = 0;
        for (var y = 0; y < bitmap.Height; y++)
        {
            for (var x = 0; x < bitmap.Width; x++)
            {
                Color pixel = bitmap.GetPixel(x, y);
                if (pixel.R < 140 && pixel.G < 140 && pixel.B < 140)
                {
                    sum += y;
                    count++;
                }
            }
        }

        return count == 0 ? -1d : sum / (double)count;
    }
}
