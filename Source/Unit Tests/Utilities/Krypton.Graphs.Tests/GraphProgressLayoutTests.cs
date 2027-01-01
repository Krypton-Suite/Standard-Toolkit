#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2027. All rights reserved.
 */
#endregion

using Krypton.Graphs;
using Krypton.Test.Common;
using Krypton.Test.WinForms;
using Krypton.Toolkit;

namespace Krypton.Graphs.Tests;

[TestFixture]
[Category("Unit")]
public class GraphProgressLayoutTests : KryptonTestFixture
{
    [TestCase(0L, 100L, 0d)]
    [TestCase(1L, 100L, 1d)]
    [TestCase(25L, 100L, 25d)]
    [TestCase(50L, 100L, 50d)]
    [TestCase(75L, 100L, 75d)]
    [TestCase(99L, 100L, 99d)]
    [TestCase(100L, 100L, 100d)]
    [TestCase(0L, 200L, 0d)]
    [TestCase(50L, 200L, 25d)]
    [TestCase(100L, 200L, 50d)]
    [TestCase(150L, 200L, 75d)]
    [TestCase(200L, 200L, 100d)]
    [TestCase(1L, 3L, 100d / 3d)]
    public void SetProgress_KnownTotal_MapsToPercent(long received, long total, double expected)
    {
        using var panel = new KryptonTransferProgressPanel();
        panel.SetProgress(received, total);

        Assert.That(panel.ProgressGraph.Values.SampleDisplay, Is.EqualTo(TransferGraphSampleDisplay.Percent));
        Assert.That(panel.ProgressGraph.Peak, Is.EqualTo(expected).Within(0.0001d));
    }

    [Test]
    public void SetProgress_LargeTotal_KeepsFloatingPointPercent()
    {
        using var panel = new KryptonTransferProgressPanel();
        const long total = 10_000_000_000L;
        panel.SetProgress(5_000_000_000L, total);

        Assert.That(panel.ProgressGraph.Peak, Is.EqualTo(50d).Within(0.0001d));

        panel.Clear();
        panel.SetProgress(total, total);
        Assert.That(panel.ProgressGraph.Peak, Is.EqualTo(100d).Within(0.0001d));
    }

    [Test]
    public void SetProgress_ReceivedAboveTotal_ClampsToOneHundred()
    {
        using var panel = new KryptonTransferProgressPanel();
        panel.SetProgress(250, 200);

        Assert.That(panel.ProgressGraph.Peak, Is.EqualTo(100d));
    }

    [Test]
    public void SetProgress_UnknownTotal_DoesNotInventPercent()
    {
        using var panel = new KryptonTransferProgressPanel();
        panel.SetProgress(4096, null);

        Assert.That(panel.ProgressGraph.Values.SampleDisplay, Is.EqualTo(TransferGraphSampleDisplay.Bytes));
        Assert.That(panel.ProgressGraph.Peak, Is.EqualTo(4096d));
    }

    [Test]
    public void SetProgress_ZeroTotal_UsesBytes()
    {
        using var panel = new KryptonTransferProgressPanel();
        panel.SetProgress(0, 0);

        Assert.That(panel.ProgressGraph.Values.SampleDisplay, Is.EqualTo(TransferGraphSampleDisplay.Bytes));
        Assert.That(panel.ProgressGraph.Peak, Is.EqualTo(0d));
    }

    [Test]
    public void DualSeries_SetProgress_UsesIndependentProgressPeak()
    {
        using var panel = new KryptonTransferProgressPanel();
        panel.ChartLayout = TransferProgressChartLayout.DualSeries;
        panel.AddSample(50_000d);
        panel.SetProgress(100, 200);
        panel.AddSample(80_000d);
        panel.SetProgress(200, 200);

        Assert.That(panel.DualGraph.ProgressPeak, Is.EqualTo(100d));
        Assert.That(panel.DualGraph.SpeedPeak, Is.EqualTo(80_000d));
        Assert.That(panel.DualGraph.Values.ProgressSampleDisplay, Is.EqualTo(TransferGraphSampleDisplay.Percent));
    }

    [Test]
    public void ProgressGraph_OneHundredPercent_ReachesPlotTop()
    {
        ApplyPalette(PaletteMode.Microsoft365Blue);
        using var host = new ControlHost();
        var graph = CreateProgressGraph(host, 220, 96);
        SeedPercentRamp(graph, 100d, 40);

        using Bitmap bitmap = Paint(graph);
        SeriesExtent extent = MeasureSeries(bitmap);

        Assert.That(extent.HighestY, Is.LessThanOrEqualTo(6), "100% progress should reach the top of the plot.");
        Assert.That(extent.RightmostX, Is.GreaterThanOrEqualTo(graph.Width - 8), "A filling window should span the plot width.");
    }

    [Test]
    public void ProgressGraph_FiftyPercent_ReachesMidPlot()
    {
        ApplyPalette(PaletteMode.Microsoft365Blue);
        using var host = new ControlHost();
        var graph = CreateProgressGraph(host, 220, 96);
        SeedPercentRamp(graph, 50d, 40);

        using Bitmap bitmap = Paint(graph);
        SeriesExtent extent = MeasureSeries(bitmap);
        int mid = graph.Height / 2;

        Assert.That(extent.HighestY, Is.GreaterThan(mid - 12));
        Assert.That(extent.HighestY, Is.LessThan(mid + 12), "50% progress should crest near the middle of the plot.");
    }

    [Test]
    public void ProgressGraph_ZeroPercent_StaysAtPlotBottom()
    {
        ApplyPalette(PaletteMode.Microsoft365Blue);
        using var host = new ControlHost();
        var graph = CreateProgressGraph(host, 220, 96);
        for (int i = 0; i < 8; i++)
        {
            graph.AddSample(0d);
        }

        using Bitmap bitmap = Paint(graph);
        SeriesExtent extent = MeasureSeries(bitmap);

        Assert.That(extent.HighestY, Is.GreaterThanOrEqualTo(graph.Height - 8), "0% progress should stay on the plot baseline.");
    }

    [Test]
    public void DualGraph_ProgressOneHundred_IsIndependentOfSpeedPeak()
    {
        ApplyPalette(PaletteMode.Microsoft365Blue);
        using var host = new ControlHost();
        var graph = host.Add(new KryptonTransferDualGraph { Width = 320, Height = 110 }, dockFill: false);
        graph.Values.ShowGrid = false;
        graph.Values.ShowLabels = false;
        graph.Values.ShowProgressSeries = true;
        host.CreateHandle();
        UiThread.EnsureHandle(graph);

        graph.AddSpeedSample(1_000d);
        graph.AddProgressSample(0d);
        for (int i = 1; i < 40; i++)
        {
            graph.AddSpeedSample(1_000d + (i * 25d));
            graph.AddProgressSample(Math.Min(100d, i * 100d / 39d));
        }

        using Bitmap lowSpeed = Paint(graph);
        SeriesExtent lowExtent = MeasureSeries(lowSpeed);

        graph.Clear();
        graph.AddSpeedSample(5_000_000d);
        graph.AddProgressSample(0d);
        for (int i = 1; i < 40; i++)
        {
            graph.AddSpeedSample(5_000_000d + (i * 10_000d));
            graph.AddProgressSample(Math.Min(100d, i * 100d / 39d));
        }

        using Bitmap highSpeed = Paint(graph);
        SeriesExtent highExtent = MeasureSeries(highSpeed);

        Assert.That(graph.ProgressPeak, Is.EqualTo(100d).Within(0.0001d));
        Assert.That(lowExtent.HighestY, Is.LessThanOrEqualTo(8), "Progress at 100% should reach the top even when speed is low.");
        Assert.That(highExtent.HighestY, Is.LessThanOrEqualTo(8), "Progress at 100% should reach the top even when speed is high.");
        Assert.That(lowExtent.RightmostX, Is.GreaterThanOrEqualTo(graph.Width - 8));
        Assert.That(highExtent.RightmostX, Is.GreaterThanOrEqualTo(graph.Width - 8));
    }

    [Test]
    public void SpeedGraph_FillingWindow_SpansPlotWidth()
    {
        ApplyPalette(PaletteMode.Microsoft365Blue);
        using var host = new ControlHost();
        var graph = host.Add(new KryptonTransferSpeedGraph { Width = 320, Height = 96 }, dockFill: false);
        graph.Values.ShowGrid = false;
        graph.Values.ShowSpeedLabel = false;
        host.CreateHandle();
        UiThread.EnsureHandle(graph);

        for (int i = 0; i < 40; i++)
        {
            graph.AddSample(180_000d + (i * 2_000d));
        }

        using Bitmap bitmap = Paint(graph);
        SeriesExtent extent = MeasureSeries(bitmap);

        Assert.That(extent.RightmostX, Is.GreaterThanOrEqualTo(graph.Width - 8));
        Assert.That(extent.HighestY, Is.GreaterThan(graph.Height / 4), "Speed peak should keep headroom below the plot top.");
    }

    private static KryptonTransferProgressGraph CreateProgressGraph(ControlHost host, int width, int height)
    {
        var graph = host.Add(new KryptonTransferProgressGraph { Width = width, Height = height }, dockFill: false);
        graph.Values.SampleDisplay = TransferGraphSampleDisplay.Percent;
        graph.Values.ShowGrid = false;
        graph.Values.ShowSpeedLabel = false;
        host.CreateHandle();
        UiThread.EnsureHandle(graph);
        return graph;
    }

    private static void SeedPercentRamp(KryptonTransferProgressGraph graph, double finalPercent, int count)
    {
        graph.Clear();
        graph.Resume();
        for (int i = 0; i < count; i++)
        {
            double sample = count == 1 ? finalPercent : finalPercent * i / (count - 1);
            graph.AddSample(sample);
        }
    }

    private static void ApplyPalette(PaletteMode mode)
    {
        using var manager = new KryptonManager();
        manager.GlobalPaletteMode = mode;
    }

    private static Bitmap Paint(Control control)
    {
        var bitmap = new Bitmap(Math.Max(1, control.Width), Math.Max(1, control.Height));
        control.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
        return bitmap;
    }

    private static SeriesExtent MeasureSeries(Bitmap bitmap)
    {
        Color plot = bitmap.GetPixel(8, 8);
        int highestY = bitmap.Height;
        int rightmostX = 0;
        for (int y = 4; y < bitmap.Height - 4; y++)
        {
            for (int x = 4; x < bitmap.Width - 4; x++)
            {
                Color pixel = bitmap.GetPixel(x, y);
                int delta = Math.Abs(pixel.R - plot.R) + Math.Abs(pixel.G - plot.G) + Math.Abs(pixel.B - plot.B);
                if (delta <= 40)
                {
                    continue;
                }

                if (y < highestY)
                {
                    highestY = y;
                }

                if (x > rightmostX)
                {
                    rightmostX = x;
                }
            }
        }

        return new SeriesExtent(highestY, rightmostX);
    }

    private readonly struct SeriesExtent
    {
        public SeriesExtent(int highestY, int rightmostX)
        {
            HighestY = highestY;
            RightmostX = rightmostX;
        }

        public int HighestY { get; }

        public int RightmostX { get; }
    }
}
