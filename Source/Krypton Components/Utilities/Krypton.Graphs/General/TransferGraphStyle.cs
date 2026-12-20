#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac & Ahmed Abdelhameed, tobitege et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Graphs;

/// <summary>
/// Resolved plot chrome for one transfer graph paint.
/// </summary>
internal readonly struct TransferGraphChrome
{
    /// <summary>
    /// Initialize a new instance of the <see cref="TransferGraphChrome"/> struct.
    /// </summary>
    /// <param name="plot">Plot background.</param>
    /// <param name="grid">Grid lines.</param>
    /// <param name="border">Chart frame.</param>
    public TransferGraphChrome(Color plot, Color grid, Color border)
    {
        Plot = plot;
        Grid = grid;
        Border = border;
    }

    /// <summary>Gets the plot background.</summary>
    public Color Plot { get; }

    /// <summary>Gets the grid-line colour.</summary>
    public Color Grid { get; }

    /// <summary>Gets the chart frame colour.</summary>
    public Color Border { get; }
}

/// <summary>
/// Resolved series fill, crest, and label colours for one transfer graph series.
/// </summary>
internal readonly struct TransferGraphSeriesStyle
{
    /// <summary>
    /// Initialize a new instance of the <see cref="TransferGraphSeriesStyle"/> struct.
    /// </summary>
    /// <param name="fill">Series fill.</param>
    /// <param name="edge">Crest stroke.</param>
    /// <param name="label">Sample label text.</param>
    public TransferGraphSeriesStyle(Color fill, Color edge, Color label)
    {
        Fill = fill;
        Edge = edge;
        Label = label;
    }

    /// <summary>Gets the series fill colour.</summary>
    public Color Fill { get; }

    /// <summary>Gets the crest stroke colour.</summary>
    public Color Edge { get; }

    /// <summary>Gets the sample label colour.</summary>
    public Color Label { get; }
}

/// <summary>
/// Resolves transfer-graph colours from palette storage and corrects inherited contrast.
/// </summary>
/// <remarks>
/// Explicit <c>Color1</c> overrides are painted unchanged. Inherited palette colours are kept
/// when they already contrast with the plot; otherwise they are blended toward the plot's
/// contrasting black or white. A black plot keeps the authored grid and border so Black themes
/// can use their original mesh and frame. An empty crest slot derives the stroke from the series fill.
/// Colours are resolved on each paint so a palette change cannot leave a stale cache.
/// </remarks>
internal static class TransferGraphStyle
{
    /// <summary>Minimum label contrast against the plot (WCAG AA text reference).</summary>
    internal const double LabelMinimumContrast = 4.5d;

    /// <summary>Minimum series and border contrast against the plot.</summary>
    internal const double SeriesMinimumContrast = 3.0d;

    /// <summary>Minimum grid contrast against the plot. Kept below series so the mesh stays quiet.</summary>
    internal const double GridMinimumContrast = 2.0d;

    private const int BlendSteps = 16;
    private const double BlendAmount = 0.18d;

    /// <summary>
    /// True when <paramref name="stateColor"/> or <paramref name="commonColor"/> stores an explicit colour.
    /// </summary>
    /// <param name="stateColor">State storage, or <c>null</c> when the series has no state object.</param>
    /// <param name="commonColor">Common storage that the state inherits.</param>
    /// <returns><c>true</c> when painting must honour the stored override.</returns>
    internal static bool IsExplicitOverride(PaletteElementColor? stateColor, PaletteElementColor? commonColor) =>
        IsStoredOverride(stateColor) || IsStoredOverride(commonColor);

    /// <summary>
    /// Resolves plot, grid, and border colours for the current state.
    /// </summary>
    /// <param name="state">Normal or disabled state storage.</param>
    /// <param name="common">Common storage inherited by <paramref name="state"/>.</param>
    /// <param name="paletteState">Palette state used to read inherited colours.</param>
    /// <returns>Chrome colours ready to paint.</returns>
    internal static TransferGraphChrome ResolveChrome(
        PaletteTransferSpeedGraphStates state,
        PaletteTransferSpeedGraphRedirect common,
        PaletteState paletteState)
    {
        Color plot = ResolvePlot(
            state.Plot.GetElementColor1(paletteState),
            IsExplicitOverride(state.Plot, common.Plot));
        Color labelHint = ResolveLabel(
            state.Label.GetElementColor1(paletteState),
            plot,
            IsExplicitOverride(state.Label, common.Label));
        Color border = ResolveBorder(
            state.Border.GetElementColor1(paletteState),
            plot,
            labelHint,
            IsExplicitOverride(state.Border, common.Border));
        Color grid = ResolveGrid(
            state.Grid.GetElementColor1(paletteState),
            plot,
            labelHint,
            IsExplicitOverride(state.Grid, common.Grid));
        return new TransferGraphChrome(plot, grid, border);
    }

    /// <summary>
    /// Resolves series fill, crest, and label colours against <paramref name="plot"/>.
    /// </summary>
    /// <param name="seriesState">State series storage, or the dual-graph progress series storage.</param>
    /// <param name="seriesCommon">Common series storage, or <c>null</c> when <paramref name="seriesState"/> is the only override.</param>
    /// <param name="labelState">State label storage, or the dual-graph progress label storage.</param>
    /// <param name="labelCommon">Common label storage, or <c>null</c> when <paramref name="labelState"/> is the only override.</param>
    /// <param name="paletteState">Palette state used to read inherited colours.</param>
    /// <param name="plot">Resolved plot background.</param>
    /// <param name="seriesFallback">Fallback fill when the palette colour is empty.</param>
    /// <param name="crestState">State crest storage, or the dual-graph progress crest storage.</param>
    /// <param name="crestCommon">Common crest storage, or <c>null</c> when <paramref name="crestState"/> is the only override.</param>
    /// <returns>Series colours ready to paint.</returns>
    internal static TransferGraphSeriesStyle ResolveSeries(
        PaletteElementColor seriesState,
        PaletteElementColor? seriesCommon,
        PaletteElementColor labelState,
        PaletteElementColor? labelCommon,
        PaletteState paletteState,
        Color plot,
        Color seriesFallback,
        PaletteElementColor? crestState = null,
        PaletteElementColor? crestCommon = null)
    {
        Color fill = ResolveSeriesFill(
            seriesState.GetElementColor1(paletteState),
            plot,
            seriesFallback,
            IsExplicitOverride(seriesState, seriesCommon));
        Color label = ResolveLabel(
            labelState.GetElementColor1(paletteState),
            plot,
            IsExplicitOverride(labelState, labelCommon));
        Color edge = ResolveCrest(crestState, crestCommon, paletteState, fill, label, plot);
        return new TransferGraphSeriesStyle(fill, edge, label);
    }

    /// <summary>
    /// DPI scale for the control, or 1 when the handle is not created.
    /// </summary>
    /// <param name="control">Graph being painted.</param>
    /// <returns><c>DeviceDpi / 96</c>.</returns>
    internal static float DpiScale(Control control) =>
        control.IsHandleCreated && control.DeviceDpi > 0 ? control.DeviceDpi / 96f : 1f;

    /// <summary>
    /// Scales a 96-DPI pen width, keeping a minimum of one pixel.
    /// </summary>
    /// <param name="control">Graph being painted.</param>
    /// <param name="logicalWidth">Width at 96 DPI.</param>
    /// <returns>Scaled pen width.</returns>
    internal static float PenWidth(Control control, float logicalWidth) =>
        Math.Max(1f, logicalWidth * DpiScale(control));

    private static bool IsStoredOverride(PaletteElementColor? color) =>
        color != null && !color.Color1.IsEmpty;

    private static Color ResolvePlot(Color plot, bool explicitOverride)
    {
        Color resolved = plot.IsEmpty ? SystemColors.Window : plot;
        return explicitOverride ? resolved : Opaque(resolved);
    }

    private static Color ResolveLabel(Color label, Color plot, bool explicitOverride)
    {
        Color resolved = label.IsEmpty ? SystemColors.WindowText : label;
        return explicitOverride ? resolved : EnsureContrast(resolved, plot, LabelMinimumContrast);
    }

    private static Color ResolveSeriesFill(Color fill, Color plot, Color fallback, bool explicitOverride)
    {
        Color resolved = fill.IsEmpty ? fallback : fill;
        return explicitOverride ? resolved : EnsureContrast(resolved, plot, SeriesMinimumContrast);
    }

    private static Color ResolveBorder(Color border, Color plot, Color labelHint, bool explicitOverride)
    {
        Color resolved = border.IsEmpty ? SystemColors.ControlDark : border;
        if (explicitOverride)
        {
            return resolved;
        }

        if (CommonHelper.ColorContrastRatio(resolved, plot) >= SeriesMinimumContrast)
        {
            return Opaque(resolved);
        }

        // Black plots keep the authored border, including the original dark-gray Black-theme frame.
        if (plot.R == 0 && plot.G == 0 && plot.B == 0)
        {
            return Opaque(resolved);
        }

        return BlendTowardContrast(resolved, plot, labelHint, SeriesMinimumContrast);
    }

    private static Color ResolveGrid(Color grid, Color plot, Color labelHint, bool explicitOverride)
    {
        Color resolved = grid.IsEmpty ? labelHint : grid;
        if (explicitOverride)
        {
            return resolved;
        }

        if (CommonHelper.ColorContrastRatio(resolved, plot) >= GridMinimumContrast)
        {
            return Opaque(resolved);
        }

        // Black plots keep the authored grid, including the original dark-gray Black-theme mesh.
        if (plot.R == 0 && plot.G == 0 && plot.B == 0)
        {
            return Opaque(resolved);
        }

        return BlendTowardContrast(resolved, plot, labelHint, GridMinimumContrast);
    }

    private static Color ResolveCrest(
        PaletteElementColor? crestState,
        PaletteElementColor? crestCommon,
        PaletteState paletteState,
        Color fill,
        Color label,
        Color plot)
    {
        if (crestState == null)
        {
            return ResolveEdge(fill, label, plot);
        }

        Color crest = crestState.GetElementColor1(paletteState);
        if (crest.IsEmpty)
        {
            return ResolveEdge(fill, label, plot);
        }

        bool explicitOverride = IsExplicitOverride(crestState, crestCommon);
        return explicitOverride ? crest : EnsureContrast(crest, plot, SeriesMinimumContrast);
    }

    private static Color ResolveEdge(Color fill, Color label, Color plot)
    {
        Color edge = ControlPaint.Dark(fill, 0.15f);
        if (CommonHelper.ColorContrastRatio(edge, plot) >= GridMinimumContrast)
        {
            return Opaque(edge);
        }

        Color contrasting = EnsureContrast(edge, plot, SeriesMinimumContrast);
        if (CommonHelper.ColorContrastRatio(contrasting, plot) >= GridMinimumContrast)
        {
            return contrasting;
        }

        return Color.FromArgb(220, label);
    }

    private static Color EnsureContrast(Color foreground, Color background, double minimumRatio)
    {
        Color current = Opaque(foreground);
        Color back = Opaque(background);
        if (CommonHelper.HasReadableContrast(current, back, minimumRatio))
        {
            return current;
        }

        Color target = CommonHelper.ContrastingBlackOrWhite(back);
        return BlendTowardContrast(current, back, target, minimumRatio);
    }

    private static Color BlendTowardContrast(Color start, Color background, Color target, double minimumRatio)
    {
        Color current = Opaque(start);
        Color back = Opaque(background);
        Color toward = Opaque(target);
        for (int i = 0; i < BlendSteps && CommonHelper.ColorContrastRatio(current, back) < minimumRatio; i++)
        {
            current = Blend(current, toward, BlendAmount);
        }

        return CommonHelper.ColorContrastRatio(current, back) >= minimumRatio ? current : toward;
    }

    private static Color Blend(Color from, Color to, double amount)
    {
        double t = amount < 0d ? 0d : (amount > 1d ? 1d : amount);
        return Color.FromArgb(
            255,
            (int)Math.Round(from.R + ((to.R - from.R) * t)),
            (int)Math.Round(from.G + ((to.G - from.G) * t)),
            (int)Math.Round(from.B + ((to.B - from.B) * t)));
    }

    private static Color Opaque(Color color) =>
        Color.FromArgb(255, color.R, color.G, color.B);
}
