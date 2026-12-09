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
/// Issue #4837: ButtonSpec text stays fully visible when Custom1 corner rounding is positive.
/// </summary>
[TestFixture]
[Category("Unit")]
public class ButtonSpecTextEllipsisTests : KryptonTestFixture
{
    private const string Label = @"FeedBack Import";

    [Test]
    public void Custom1Rounding_DoesNotShrinkButtonSpecText()
    {
        using var squarePalette = CreatePalette(0f);
        using var roundedPalette = CreatePalette(15f);
        using var host = new Form
        {
            ShowInTaskbar = false,
            FormBorderStyle = FormBorderStyle.FixedToolWindow,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-3200, -3200),
            ClientSize = new Size(480, 120)
        };

        KryptonTextBox squareBox = AddTextBox(host, squarePalette, 8);
        KryptonTextBox roundedBox = AddTextBox(host, roundedPalette, 56);
        ButtonSpec squareSpec = squareBox.ButtonSpecs[0];
        ButtonSpec roundedSpec = roundedBox.ButtonSpecs[0];

        host.Show();
        UiThread.Pump();

        Rectangle square = ViewRectangle(squareSpec);
        Rectangle rounded = ViewRectangle(roundedSpec);
        int squareContent = ContentWidth(squareBox, squarePalette, square);
        int roundedContent = ContentWidth(roundedBox, roundedPalette, rounded);

        Assert.That(rounded.Width, Is.GreaterThan(square.Width), "Rounding must widen the button spec");
        Assert.That(roundedContent, Is.GreaterThanOrEqualTo(squareContent - 1),
            "Rounding must not steal the text width");
    }

    private static KryptonCustomPaletteBase CreatePalette(float rounding)
    {
        var palette = new KryptonCustomPaletteBase();
        PaletteBorder border = palette.ButtonStyles.ButtonCustom1.StateCommon.Border;
        border.Draw = InheritBool.True;
        border.Width = 1;
        border.Rounding = rounding;
        return palette;
    }

    private static KryptonTextBox AddTextBox(Form host, KryptonCustomPaletteBase palette, int top)
    {
        var textBox = new KryptonTextBox
        {
            Text = @"Host",
            Location = new Point(8, top),
            Width = 440,
            Anchor = AnchorStyles.Left | AnchorStyles.Top
        };
        textBox.PaletteMode = PaletteMode.Custom;
        textBox.LocalCustomPalette = palette;
        textBox.ButtonSpecs.Add(new ButtonSpecAny
        {
            Text = Label,
            Style = PaletteButtonStyle.Custom1,
            Edge = PaletteRelativeEdgeAlign.Far
        });
        host.Controls.Add(textBox);
        return textBox;
    }

    private static Rectangle ViewRectangle(ButtonSpec spec)
    {
        var view = spec.GetView() as ViewDrawButton;
        Assert.That(view, Is.Not.Null, "ButtonSpec view was not created");
        Assert.That(view!.ClientRectangle.Width, Is.GreaterThan(0));
        return view.ClientRectangle;
    }

    private static int ContentWidth(KryptonTextBox textBox, KryptonCustomPaletteBase palette, Rectangle buttonBounds)
    {
        Padding padding = textBox.Renderer.RenderStandardBorder.GetBorderDisplayPadding(
            palette.ButtonStyles.ButtonCustom1.StateCommon.Border,
            PaletteState.Normal,
            VisualOrientation.Top,
            buttonBounds.Size);
        return buttonBounds.Width - padding.Horizontal;
    }
}
