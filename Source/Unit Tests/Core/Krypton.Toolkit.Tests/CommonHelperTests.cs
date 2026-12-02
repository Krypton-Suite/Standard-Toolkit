#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Test.Common;
using Krypton.Toolkit;

namespace Krypton.Toolkit.Tests;

[TestFixture]
[Category("Unit")]
public class CommonHelperTests : KryptonTestFixture
{
    [Test]
    public void ApplyPadding_Horizontal_AddsHorizontalToWidth()
    {
        var size = CommonHelper.ApplyPadding(Orientation.Horizontal, new Size(10, 10), new Padding(1, 2, 3, 4));

        Assert.That(size.Width, Is.EqualTo(14));
        Assert.That(size.Height, Is.EqualTo(16));
    }

    [Test]
    public void ApplyPadding_InheritPadding_LeavesSizeUnchanged()
    {
        var size = CommonHelper.ApplyPadding(Orientation.Horizontal, new Size(10, 20), CommonHelper.InheritPadding);

        Assert.That(size, Is.EqualTo(new Size(10, 20)));
    }

    [Test]
    public void ApplyPadding_VerticalRectangle_SwapsTheAxes()
    {
        var rect = CommonHelper.ApplyPadding(Orientation.Vertical, new Rectangle(0, 0, 40, 30), new Padding(1, 2, 3, 4));

        Assert.That(rect.X, Is.EqualTo(2));
        Assert.That(rect.Width, Is.EqualTo(40 - 6));
        Assert.That(rect.Y, Is.EqualTo(3));
        Assert.That(rect.Height, Is.EqualTo(30 - 4));
    }

    [Test]
    public void OrientatePadding_Bottom_RotatesEdges()
    {
        var padding = CommonHelper.OrientatePadding(VisualOrientation.Bottom, new Padding(1, 2, 3, 4));

        Assert.That(padding, Is.EqualTo(new Padding(3, 4, 1, 2)));
    }

    [Test]
    public void OrientatePadding_Top_IsIdentity()
    {
        var padding = new Padding(1, 2, 3, 4);

        Assert.That(CommonHelper.OrientatePadding(VisualOrientation.Top, padding), Is.EqualTo(padding));
    }

    [Test]
    public void SwapRectangleSizes_ExchangesWidthAndHeight()
    {
        var rect = new Rectangle(5, 6, 10, 20);

        CommonHelper.SwapRectangleSizes(ref rect);

        Assert.That(rect.Width, Is.EqualTo(20));
        Assert.That(rect.Height, Is.EqualTo(10));
        Assert.That(rect.X, Is.EqualTo(5));
    }

    [Test]
    public void OrientateDrawBorders_TopAndAll_AreUnchanged()
    {
        Assert.That(
            CommonHelper.OrientateDrawBorders(PaletteDrawBorders.Left, VisualOrientation.Top),
            Is.EqualTo(PaletteDrawBorders.Left));
        Assert.That(
            CommonHelper.OrientateDrawBorders(PaletteDrawBorders.All, VisualOrientation.Bottom),
            Is.EqualTo(PaletteDrawBorders.All));
    }

    [Test]
    public void OrientateDrawBorders_Bottom_MovesTopToBottom()
    {
        Assert.That(
            CommonHelper.OrientateDrawBorders(PaletteDrawBorders.Top, VisualOrientation.Bottom),
            Is.EqualTo(PaletteDrawBorders.Bottom));
    }

    [Test]
    public void BorderQueries_MatchTheFlags()
    {
        Assert.That(CommonHelper.HasNoBorders(PaletteDrawBorders.None), Is.True);
        Assert.That(CommonHelper.HasAllBorders(PaletteDrawBorders.All), Is.True);
        Assert.That(CommonHelper.HasLeftBorder(PaletteDrawBorders.Left), Is.True);
        Assert.That(CommonHelper.HasRightBorder(PaletteDrawBorders.Left), Is.False);
        Assert.That(CommonHelper.HasOneBorder(PaletteDrawBorders.Top | PaletteDrawBorders.Bottom), Is.False);
        Assert.That(CommonHelper.HasOneBorder(PaletteDrawBorders.Right), Is.True);
    }

    [Test]
    public void ColorToBlackAndWhite_UsesPerceptualWeights()
    {
        Assert.That(CommonHelper.ColorToBlackAndWhite(Color.Black).ToArgb(), Is.EqualTo(Color.FromArgb(0, 0, 0).ToArgb()));
        Assert.That(CommonHelper.ColorToBlackAndWhite(Color.White).ToArgb(), Is.EqualTo(Color.White.ToArgb()));

        var red = CommonHelper.ColorToBlackAndWhite(Color.Red);
        Assert.That(red.R, Is.EqualTo(red.G));
        Assert.That(red.B, Is.EqualTo(red.R));
        Assert.That(red.R, Is.EqualTo((int)(255 * 0.3f)));
    }

    [Test]
    public void ColorContrast_BlackOnWhite_IsReadable()
    {
        Assert.That(CommonHelper.ColorContrastRatio(Color.Empty, Color.White), Is.EqualTo(1d));
        Assert.That(CommonHelper.ColorContrastRatio(Color.Black, Color.White), Is.GreaterThan(20d));
        Assert.That(CommonHelper.HasReadableContrast(Color.Black, Color.White), Is.True);
        Assert.That(CommonHelper.ContrastingBlackOrWhite(Color.Black).ToArgb(), Is.EqualTo(Color.White.ToArgb()));
        Assert.That(CommonHelper.ContrastingBlackOrWhite(Color.White).ToArgb(), Is.EqualTo(Color.Black.ToArgb()));
        Assert.That(CommonHelper.ContrastingBlackOrWhite(Color.Empty).ToArgb(), Is.EqualTo(SystemColors.MenuText.ToArgb()));
    }

    [Test]
    public void ColorToString_RoundTrips()
    {
        var text = CommonHelper.ColorToString(Color.FromArgb(10, 20, 30));

        Assert.That(text, Is.Not.Null.And.Not.Empty);
        Assert.That(CommonHelper.StringToColor(text!).ToArgb(), Is.EqualTo(Color.FromArgb(10, 20, 30).ToArgb()));
    }

    [Test]
    public void NormalizeLineBreaks_Empty_IsEmpty()
    {
        Assert.That(CommonHelper.NormalizeLineBreaks(string.Empty), Is.EqualTo(string.Empty));
    }

    [Test]
    public void NormalizeLineBreaks_LoneLineFeed_BecomesEnvironmentNewLine()
    {
        Assert.That(CommonHelper.NormalizeLineBreaks("a\nb"), Is.EqualTo("a" + Environment.NewLine + "b"));
    }

    [Test]
    public void NormalizeLineBreaks_Null_Throws()
    {
        Assert.Throws<NullReferenceException>(() => CommonHelper.NormalizeLineBreaks(null!));
    }

    [Test]
    public void RtlHelpers_FlipTheHorizontalOrigin()
    {
        Assert.That(CommonHelper.GetRtlAwareXPosition(100, 20, 5, false), Is.EqualTo(5));
        Assert.That(CommonHelper.GetRtlAwareXPosition(100, 20, 5, true), Is.EqualTo(75));
        Assert.That(CommonHelper.GetRtlAwareStep(4, false), Is.EqualTo(4));
        Assert.That(CommonHelper.GetRtlAwareStep(4, true), Is.EqualTo(-4));
        Assert.That(CommonHelper.GetRtlAwareIndex(0, 3, false), Is.EqualTo(0));
        Assert.That(CommonHelper.GetRtlAwareIndex(0, 3, true), Is.EqualTo(2));
        Assert.That(CommonHelper.GetRtlAwareIndex(0, 0, true), Is.EqualTo(-1));
        Assert.That(CommonHelper.GetRightToLeftLayout(null), Is.False);
        Assert.That(CommonHelper.IsRightToLeftLayout(null), Is.False);
    }

    [Test]
    public void UniqueString_IsNotEmpty_AndDiffersAcrossCalls()
    {
        var first = CommonHelper.UniqueString;
        var second = CommonHelper.UniqueString;

        Assert.That(first, Has.Length.EqualTo(32));
        Assert.That(second, Is.Not.EqualTo(first));
    }
}
