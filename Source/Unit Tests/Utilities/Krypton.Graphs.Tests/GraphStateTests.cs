#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Graphs;
using Krypton.Test.Common;
using Krypton.Test.WinForms;
using Krypton.Toolkit;

namespace Krypton.Graphs.Tests;

[TestFixture]
[Category("Unit")]
public class GraphStateTests : KryptonTestFixture
{
    [Test]
    public void PauseCancelAndError_UpdateStatusAndFreezeSamples()
    {
        using var graph = new KryptonTransferSpeedGraph();
        graph.AddSample(10d);

        graph.Pause();
        Assert.That(graph.Status, Is.EqualTo(TransferGraphStatus.Paused));
        Assert.That(graph.Values.Paused, Is.True);
        graph.AddSample(20d);
        Assert.That(graph.Peak, Is.EqualTo(10d));

        graph.Resume();
        Assert.That(graph.Status, Is.EqualTo(TransferGraphStatus.Normal));
        Assert.That(graph.Values.Paused, Is.False);

        graph.Cancel();
        Assert.That(graph.Status, Is.EqualTo(TransferGraphStatus.Cancelled));
        graph.Resume();
        Assert.That(graph.Status, Is.EqualTo(TransferGraphStatus.Cancelled));

        graph.SetError();
        Assert.That(graph.Status, Is.EqualTo(TransferGraphStatus.Error));
        graph.ClearError();
        Assert.That(graph.Status, Is.EqualTo(TransferGraphStatus.Normal));

        graph.Cancel();
        graph.Clear();
        Assert.That(graph.Status, Is.EqualTo(TransferGraphStatus.Normal));
        Assert.That(graph.Values.Paused, Is.False);
        Assert.That(graph.Peak, Is.EqualTo(0d));
    }

    [Test]
    public void Panel_FansStatusApisOutToChildGraphs()
    {
        using var panel = new KryptonTransferProgressPanel();
        panel.Pause();
        Assert.That(panel.Status, Is.EqualTo(TransferGraphStatus.Paused));
        Assert.That(panel.Graph.Status, Is.EqualTo(TransferGraphStatus.Paused));
        Assert.That(panel.ProgressGraph.Status, Is.EqualTo(TransferGraphStatus.Paused));
        Assert.That(panel.DualGraph.Status, Is.EqualTo(TransferGraphStatus.Paused));

        panel.Cancel();
        Assert.That(panel.Status, Is.EqualTo(TransferGraphStatus.Cancelled));

        panel.SetError();
        Assert.That(panel.DualGraph.Status, Is.EqualTo(TransferGraphStatus.Error));
        panel.ClearError();
        Assert.That(panel.Status, Is.EqualTo(TransferGraphStatus.Normal));
    }

    [Test]
    public void ErrorStateSeriesOverride_IsPainted()
    {
        ApplyPalette(PaletteMode.Microsoft365Blue);
        using var host = new ControlHost();
        var graph = host.Add(new KryptonTransferSpeedGraph { Width = 320, Height = 96 }, dockFill: false);
        Color overrideSeries = Color.FromArgb(255, 0, 180);
        graph.StateError.Series.Color1 = overrideSeries;
        host.CreateHandle();
        UiThread.EnsureHandle(graph);
        SeedSpeed(graph);
        graph.SetError();

        using Bitmap bitmap = Paint(graph);
        Assert.That(
            SeriesBandLooksLike(bitmap, overrideSeries),
            Is.True,
            "Explicit StateError.Series.Color1 should tint the painted series.");
    }

    [Test]
    public void EmptyPausedSeriesSlot_FallsBackToNormalSeries()
    {
        ApplyPalette(PaletteMode.Microsoft365Blue);
        PaletteBase palette = KryptonManager.CurrentGlobalPalette;
        Color original = palette.GetSchemeColor(SchemeBaseColors.TransferSpeedGraphPausedSeries);
        Color normal = palette.GetElementColor2(PaletteElement.TransferSpeedGraph, PaletteState.Normal);
        try
        {
            palette.SetSchemeColor(SchemeBaseColors.TransferSpeedGraphPausedSeries, Color.Empty);
            Color paused = palette.GetElementColor2(PaletteElement.TransferSpeedGraphPaused, PaletteState.Normal);
            Assert.That(paused, Is.EqualTo(normal));
        }
        finally
        {
            palette.SetSchemeColor(SchemeBaseColors.TransferSpeedGraphPausedSeries, original);
        }
    }

    [Test]
    public void BuiltinErrorSeries_IsAuthoredAndDistinctFromNormal()
    {
        ApplyPalette(PaletteMode.Microsoft365Blue);
        PaletteBase palette = KryptonManager.CurrentGlobalPalette;
        Color normal = palette.GetElementColor2(PaletteElement.TransferSpeedGraph, PaletteState.Normal);
        Color error = palette.GetElementColor2(PaletteElement.TransferSpeedGraphError, PaletteState.Normal);
        Assert.That(error.IsEmpty, Is.False);
        Assert.That(error, Is.Not.EqualTo(normal));
    }

    private static void ApplyPalette(PaletteMode mode)
    {
        using var manager = new KryptonManager();
        manager.GlobalPaletteMode = mode;
    }

    private static void SeedSpeed(KryptonTransferSpeedGraph graph)
    {
        graph.Clear();
        for (int i = 0; i < 24; i++)
        {
            graph.AddSample(180000 + (i * 3500));
        }
    }

    private static Bitmap Paint(Control control)
    {
        var bitmap = new Bitmap(Math.Max(1, control.Width), Math.Max(1, control.Height));
        control.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
        return bitmap;
    }

    private static bool SeriesBandLooksLike(Bitmap bitmap, Color expected)
    {
        int top = bitmap.Height / 2;
        int bottom = bitmap.Height - 6;
        int left = 8;
        int right = bitmap.Width / 2;
        int matches = 0;
        for (int y = top; y < bottom; y++)
        {
            for (int x = left; x < right; x++)
            {
                Color pixel = bitmap.GetPixel(x, y);
                if (Math.Abs(pixel.R - expected.R) <= 40 &&
                    Math.Abs(pixel.G - expected.G) <= 40 &&
                    Math.Abs(pixel.B - expected.B) <= 40)
                {
                    matches++;
                    if (matches >= 8)
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }
}
