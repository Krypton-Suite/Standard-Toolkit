#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Graphs;

/// <summary>
/// Dual-graph progress series appearance for one paused, cancelled, or error state.
/// Unset colours inherit from the matching progress-graph palette element.
/// </summary>
public class PaletteTransferProgressSeriesStates : Storage
{
    /// <summary>
    /// Initialize a new instance of the <see cref="PaletteTransferProgressSeriesStates"/> class.
    /// </summary>
    /// <param name="redirect">Progress-state appearance to inherit.</param>
    /// <param name="needPaint">Delegate for notifying paint requests.</param>
    public PaletteTransferProgressSeriesStates(PaletteTransferSpeedGraphRedirect redirect, NeedPaintHandler needPaint)
    {
        NeedPaint = needPaint;
        Series = new PaletteElementColor(redirect.Series, needPaint);
        Label = new PaletteElementColor(redirect.Label, needPaint);
        Crest = new PaletteElementColor(redirect.Crest, needPaint);
    }

    /// <inheritdoc />
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override bool IsDefault =>
        Series.IsDefault &&
        Label.IsDefault &&
        Crest.IsDefault;

    /// <summary>
    /// Gets the progress series fill colour.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Progress series fill.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteElementColor Series { get; }

    private bool ShouldSerializeSeries() => !Series.IsDefault;

    /// <summary>
    /// Gets the progress-label text colour.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Progress label text.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteElementColor Label { get; }

    private bool ShouldSerializeLabel() => !Label.IsDefault;

    /// <summary>
    /// Gets the progress series crest stroke colour.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Progress series crest stroke.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteElementColor Crest { get; }

    private bool ShouldSerializeCrest() => !Crest.IsDefault;
}
