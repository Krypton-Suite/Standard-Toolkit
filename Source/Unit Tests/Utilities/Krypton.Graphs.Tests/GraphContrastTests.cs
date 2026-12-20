#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Graphs;
using Krypton.Test.Common;
using Krypton.Test.WinForms;
using Krypton.Themes;
using Krypton.Toolkit;

namespace Krypton.Graphs.Tests;

[TestFixture]
[Category("Unit")]
public class GraphContrastTests : KryptonTestFixture
{
    [OneTimeSetUp]
    public void DiscoverExtraThemes()
    {
        _ = typeof(PaletteMicrosoft365BlackDarkMode).Assembly;
        KryptonThemeCatalog.DiscoverThemes();
    }

    [TestCase(PaletteMode.Microsoft365Blue)]
    [TestCase(PaletteMode.Microsoft365Black)]
    [TestCase(PaletteMode.Microsoft365BlackDarkMode)]
    public void BuiltinSchemeSlots_AlreadyContrast(PaletteMode mode)
    {
        ApplyPalette(mode);
        PaletteBase palette = KryptonManager.CurrentGlobalPalette;
        AssertGraphSlotsContrast(palette, PaletteElement.TransferSpeedGraph, PaletteElement.TransferSpeedGraphCrest, mode);
        AssertGraphSlotsContrast(palette, PaletteElement.TransferProgressGraph, PaletteElement.TransferProgressGraphCrest, mode);
    }

    [TestCase(PaletteMode.Microsoft365Blue)]
    [TestCase(PaletteMode.Microsoft365Black)]
    [TestCase(PaletteMode.Microsoft365BlackDarkMode)]
    public void SpeedGraph_LabelContrastsWithPlot(PaletteMode mode)
    {
        ApplyPalette(mode);
        using var host = new ControlHost();
        var graph = host.Add(new KryptonTransferSpeedGraph { Width = 320, Height = 96 }, dockFill: false);
        host.CreateHandle();
        UiThread.EnsureHandle(graph);
        SeedSpeed(graph);

        using Bitmap bitmap = Paint(graph);
        Color plot = SamplePlot(bitmap);
        Assert.That(
            LabelBandHasContrast(bitmap, plot, 3.0),
            Is.True,
            $"{mode} speed label should contrast with plot {Format(plot)}.");
    }

    [TestCase(PaletteMode.Microsoft365Blue)]
    [TestCase(PaletteMode.Microsoft365Black)]
    [TestCase(PaletteMode.Microsoft365BlackDarkMode)]
    public void DualGraph_SeriesAndLabelsContrastWithPlot(PaletteMode mode)
    {
        ApplyPalette(mode);
        using var host = new ControlHost();
        var graph = host.Add(new KryptonTransferDualGraph { Width = 360, Height = 110 }, dockFill: false);
        host.CreateHandle();
        UiThread.EnsureHandle(graph);
        SeedDual(graph);

        using Bitmap bitmap = Paint(graph);
        Color plot = SamplePlot(bitmap);
        Assert.That(
            LabelBandHasContrast(bitmap, plot, 3.0),
            Is.True,
            $"{mode} dual-graph labels should contrast with plot {Format(plot)}.");
        Assert.That(
            SeriesBandDiffersFromPlot(bitmap, plot),
            Is.True,
            $"{mode} dual-graph series should remain distinguishable from the plot.");
    }

    [Test]
    public void ExplicitOverrides_ArePaintedUnchanged()
    {
        ApplyPalette(PaletteMode.Microsoft365Black);
        using var host = new ControlHost();
        var graph = host.Add(new KryptonTransferSpeedGraph { Width = 320, Height = 96 }, dockFill: false);
        graph.StateCommon.Plot.Color1 = Color.FromArgb(12, 80, 160);
        graph.StateCommon.Label.Color1 = Color.FromArgb(255, 220, 40);
        host.CreateHandle();
        UiThread.EnsureHandle(graph);

        using Bitmap bitmap = Paint(graph);
        Color plot = SamplePlot(bitmap);
        Assert.That(ColorsClose(plot, Color.FromArgb(12, 80, 160)), Is.True, $"Override plot painted as {Format(plot)}.");
        Assert.That(
            LabelBandContains(bitmap, Color.FromArgb(255, 220, 40)),
            Is.True,
            "Explicit label override should be painted without contrast rewriting.");
    }

    [Test]
    public void ExplicitCrestOverride_IsPainted()
    {
        ApplyPalette(PaletteMode.Microsoft365Black);
        using var host = new ControlHost();
        var graph = host.Add(new KryptonTransferSpeedGraph { Width = 320, Height = 96 }, dockFill: false);
        Color crest = Color.FromArgb(255, 0, 180);
        graph.StateCommon.Crest.Color1 = crest;
        host.CreateHandle();
        UiThread.EnsureHandle(graph);
        SeedSpeed(graph);

        using Bitmap bitmap = Paint(graph);
        Assert.That(
            BitmapContains(bitmap, crest),
            Is.True,
            "Explicit crest override should be painted without contrast rewriting.");
    }

    [Test]
    public void PaletteSwitch_RepaintsWithoutLosingSamples()
    {
        ApplyPalette(PaletteMode.Microsoft365Blue);
        using var host = new ControlHost();
        var graph = host.Add(new KryptonTransferSpeedGraph { Width = 320, Height = 96 }, dockFill: false);
        host.CreateHandle();
        UiThread.EnsureHandle(graph);
        SeedSpeed(graph);
        double peak = graph.Peak;

        using Bitmap light = Paint(graph);
        Color lightPlot = SamplePlot(light);

        ApplyPalette(PaletteMode.Microsoft365BlackDarkMode);
        graph.Invalidate();
        using Bitmap dark = Paint(graph);
        Color darkPlot = SamplePlot(dark);

        Assert.That(graph.Peak, Is.EqualTo(peak));
        Assert.That(ColorsClose(lightPlot, darkPlot), Is.False, "Plot colour should follow the active palette.");
        Assert.That(LabelBandHasContrast(dark, darkPlot, 3.0), Is.True);
    }

    private static void AssertGraphSlotsContrast(
        PaletteBase palette,
        PaletteElement graphElement,
        PaletteElement crestElement,
        PaletteMode mode)
    {
        Color plot = palette.GetElementColor1(graphElement, PaletteState.Normal);
        Color series = palette.GetElementColor2(graphElement, PaletteState.Normal);
        Color grid = palette.GetElementColor3(graphElement, PaletteState.Normal);
        Color border = palette.GetElementColor4(graphElement, PaletteState.Normal);
        Color label = palette.GetElementColor5(graphElement, PaletteState.Normal);
        Color crest = palette.GetElementColor1(crestElement, PaletteState.Normal);

        Assert.That(CommonHelper.ColorContrastRatio(label, plot), Is.GreaterThanOrEqualTo(4.5d), $"{mode} {graphElement} label {Format(label)} vs plot {Format(plot)}.");
        Assert.That(CommonHelper.ColorContrastRatio(series, plot), Is.GreaterThanOrEqualTo(3.0d), $"{mode} {graphElement} series {Format(series)} vs plot {Format(plot)}.");
        if (plot.R != 0 || plot.G != 0 || plot.B != 0)
        {
            Assert.That(CommonHelper.ColorContrastRatio(border, plot), Is.GreaterThanOrEqualTo(3.0d), $"{mode} {graphElement} border {Format(border)} vs plot {Format(plot)}.");
            Assert.That(CommonHelper.ColorContrastRatio(grid, plot), Is.GreaterThanOrEqualTo(2.0d), $"{mode} {graphElement} grid {Format(grid)} vs plot {Format(plot)}.");
        }
        Assert.That(crest.IsEmpty, Is.False, $"{mode} {crestElement} should be authored.");
        Assert.That(CommonHelper.ColorContrastRatio(crest, plot), Is.GreaterThanOrEqualTo(3.0d), $"{mode} {crestElement} crest {Format(crest)} vs plot {Format(plot)}.");
    }

    [TestCase(PaletteMode.Microsoft365Black)]
    [TestCase(PaletteMode.Microsoft365BlackDarkMode)]
    [TestCase(PaletteMode.Office2007Black)]
    [TestCase(PaletteMode.Office2010Black)]
    public void BlackThemeSpeedSlots_MatchWindowsCopyDialog(PaletteMode mode)
    {
        ApplyPalette(mode);
        PaletteBase palette = KryptonManager.CurrentGlobalPalette;
        Color plot = palette.GetElementColor1(PaletteElement.TransferSpeedGraph, PaletteState.Normal);
        Color series = palette.GetElementColor2(PaletteElement.TransferSpeedGraph, PaletteState.Normal);
        Color label = palette.GetElementColor5(PaletteElement.TransferSpeedGraph, PaletteState.Normal);

        Color grid = palette.GetElementColor3(PaletteElement.TransferSpeedGraph, PaletteState.Normal);
        Color border = palette.GetElementColor4(PaletteElement.TransferSpeedGraph, PaletteState.Normal);
        Color expectedChrome = mode == PaletteMode.Office2007Black
            ? Color.FromArgb(30, 30, 30)
            : mode == PaletteMode.Microsoft365BlackDarkMode
                ? Color.FromArgb(80, 80, 80)
                : Color.FromArgb(46, 46, 46);

        Assert.That(plot, Is.EqualTo(Color.Black), $"{mode} plot should be black.");
        Assert.That(series, Is.EqualTo(Color.FromArgb(96, 205, 255)), $"{mode} series should use the Windows copy-dialog cyan.");
        Assert.That(label, Is.EqualTo(Color.White), $"{mode} label should be white on the black plot.");
        Assert.That(grid, Is.EqualTo(expectedChrome), $"{mode} grid should keep the original Black-theme colour.");
        Assert.That(border, Is.EqualTo(expectedChrome), $"{mode} border should keep the original Black-theme colour.");
    }

    private static void ApplyPalette(PaletteMode mode)
    {
        using var manager = new KryptonManager();
        manager.GlobalPaletteMode = mode;
    }

    private static void SeedSpeed(KryptonTransferSpeedGraph graph)
    {
        graph.Clear();
        graph.Resume();
        for (int i = 0; i < 24; i++)
        {
            graph.AddSample(180000 + (i * 3500));
        }
    }

    private static void SeedDual(KryptonTransferDualGraph graph)
    {
        graph.Clear();
        graph.Resume();
        for (int i = 0; i < 24; i++)
        {
            graph.AddSpeedSample(180000 + (i * 3500));
            graph.AddProgressSample(Math.Min(100d, 8d + (i * 3.5d)));
        }
    }

    private static Color SamplePlot(Bitmap bitmap)
    {
        // The crest stays near two-thirds of the plot, so the top-left band is usually empty plot.
        var counts = new Dictionary<int, int>();
        Color best = bitmap.GetPixel(8, 8);
        int bestCount = 0;
        int right = Math.Min(bitmap.Width / 3, 48);
        int bottom = Math.Min(bitmap.Height / 3, 28);
        for (int y = 6; y < bottom; y++)
        {
            for (int x = 6; x < right; x++)
            {
                Color pixel = bitmap.GetPixel(x, y);
                int key = pixel.ToArgb();
                counts.TryGetValue(key, out int count);
                count++;
                counts[key] = count;
                if (count > bestCount)
                {
                    bestCount = count;
                    best = pixel;
                }
            }
        }

        return best;
    }

    private static Bitmap Paint(Control control)
    {
        var bitmap = new Bitmap(Math.Max(1, control.Width), Math.Max(1, control.Height));
        control.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
        return bitmap;
    }

    private static bool LabelBandHasContrast(Bitmap bitmap, Color plot, double minimum)
    {
        int top = 4;
        int bottom = Math.Min(bitmap.Height - 2, 32);
        int left = bitmap.Width / 2;
        int right = bitmap.Width - 4;
        for (int y = top; y < bottom; y++)
        {
            for (int x = left; x < right; x++)
            {
                if (CommonHelper.ColorContrastRatio(bitmap.GetPixel(x, y), plot) >= minimum)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static bool LabelBandContains(Bitmap bitmap, Color expected)
    {
        int top = 4;
        int bottom = Math.Min(bitmap.Height - 2, 32);
        int left = bitmap.Width / 2;
        int right = bitmap.Width - 4;
        for (int y = top; y < bottom; y++)
        {
            for (int x = left; x < right; x++)
            {
                if (ColorsClose(bitmap.GetPixel(x, y), expected))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static bool SeriesBandDiffersFromPlot(Bitmap bitmap, Color plot)
    {
        int top = bitmap.Height / 2;
        int bottom = bitmap.Height - 6;
        int left = 8;
        int right = bitmap.Width / 2;
        int different = 0;
        for (int y = top; y < bottom; y++)
        {
            for (int x = left; x < right; x++)
            {
                if (!ColorsClose(bitmap.GetPixel(x, y), plot))
                {
                    different++;
                    if (different >= 12)
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    private static bool BitmapContains(Bitmap bitmap, Color expected)
    {
        for (int y = 0; y < bitmap.Height; y++)
        {
            for (int x = 0; x < bitmap.Width; x++)
            {
                if (ColorsClose(bitmap.GetPixel(x, y), expected))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static bool ColorsClose(Color first, Color second) =>
        Math.Abs(first.R - second.R) <= 12 &&
        Math.Abs(first.G - second.G) <= 12 &&
        Math.Abs(first.B - second.B) <= 12;

    private static string Format(Color color) =>
        $"#{color.R:X2}{color.G:X2}{color.B:X2}";
}
