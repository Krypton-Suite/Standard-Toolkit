#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac & Ahmed Abdelhameed, tobitege et al. 2026 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Graphs;

/// <summary>
/// Shared Y-scale and X-step math for transfer speed, progress, and dual-series charts.
/// </summary>
/// <remarks>
/// Percent samples use a fixed 0-100 range so a completed transfer reaches the top of the plot.
/// Rate and byte samples keep peak-based scaling with headroom so a flat series is not a full-height slab.
/// While the sample window is still filling, two or more samples span the usable plot width.
/// </remarks>
internal static class TransferGraphLayout
{
    /// <summary>Percent axis maximum. A sample of 100 maps to the top of the plot.</summary>
    internal const double PercentMaximum = 100d;

    /// <summary>
    /// Headroom divisor for rate and byte series. The window peak maps to this fraction of the plot height.
    /// </summary>
    internal const double PeakHeadroom = 0.65d;

    /// <summary>
    /// Returns the Y-axis maximum for <paramref name="display"/>.
    /// </summary>
    /// <param name="display">Percent uses <see cref="PercentMaximum"/>; rate and bytes use the window peak.</param>
    /// <param name="peak">Highest sample in the current window.</param>
    /// <returns>Positive scale maximum used by <see cref="YFor"/>.</returns>
    internal static double ScaleMaximum(TransferGraphSampleDisplay display, double peak)
    {
        if (display == TransferGraphSampleDisplay.Percent)
        {
            return PercentMaximum;
        }

        return peak <= 0d ? 1d : peak / PeakHeadroom;
    }

    /// <summary>
    /// Horizontal step between successive samples.
    /// </summary>
    /// <param name="chartWidth">Usable plot width in pixels.</param>
    /// <param name="count">Samples currently stored in the series.</param>
    /// <param name="capacity">Window capacity, used only for the single-sample column.</param>
    /// <returns>Pixel step. Two or more samples span <paramref name="chartWidth"/>.</returns>
    internal static float SampleStep(int chartWidth, int count, int capacity)
    {
        // A lone sample keeps the previous capacity-based column width so it does not stretch across the plot.
        int slots = count < 2 ? Math.Max(capacity, 2) : count;
        return chartWidth / (float)(slots - 1);
    }

    /// <summary>
    /// Maps <paramref name="sample"/> onto the plot Y axis.
    /// </summary>
    /// <param name="sample">Series value.</param>
    /// <param name="max">Scale maximum from <see cref="ScaleMaximum"/>.</param>
    /// <param name="chart">Usable plot rectangle.</param>
    /// <returns>Y coordinate. The maximum maps to <paramref name="chart"/> top; zero maps to the bottom.</returns>
    internal static float YFor(double sample, double max, Rectangle chart)
    {
        if (double.IsNaN(sample) || double.IsInfinity(sample))
        {
            sample = 0d;
        }

        double ratio = max <= 0d ? 0d : sample / max;
        if (ratio < 0d)
        {
            ratio = 0d;
        }

        if (ratio > 1d)
        {
            ratio = 1d;
        }

        return (float)(chart.Bottom - (ratio * chart.Height));
    }
}
