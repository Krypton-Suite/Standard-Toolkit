#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// A preset whose range is produced by a caller-supplied callback.
/// </summary>
/// <remarks>
/// The callback is not stored by the Windows Forms designer. Use <see cref="KryptonOffsetDateRangePreset"/> for a custom range the designer can save, or construct this preset in code.
/// Return <see langword="null"/> to leave the draft unchanged, the same as <see cref="KryptonDateRangePresetKind.Custom"/>.
/// </remarks>
[ToolboxItem(false)]
public sealed class KryptonDelegateDateRangePreset : KryptonDateRangePreset
{
    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonDelegateDateRangePreset"/> class.
    /// </summary>
    /// <param name="name">Display name.</param>
    /// <param name="calculate">Callback invoked with the current clock context. May be <see langword="null"/> until assigned.</param>
    public KryptonDelegateDateRangePreset(string name, Func<KryptonDateRangePresetContext, KryptonDateRange?>? calculate)
        : this(name, Guid.NewGuid().ToString("N"), calculate)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonDelegateDateRangePreset"/> class.
    /// </summary>
    /// <param name="name">Display name.</param>
    /// <param name="id">Stable identifier.</param>
    /// <param name="calculate">Callback invoked with the current clock context.</param>
    public KryptonDelegateDateRangePreset(string name, string id, Func<KryptonDateRangePresetContext, KryptonDateRange?>? calculate)
        : base(name, id)
    {
        CalculateCallback = calculate;
    }

    /// <summary>Gets or sets the callback that produces the range.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<KryptonDateRangePresetContext, KryptonDateRange?>? CalculateCallback { get; set; }

    /// <inheritdoc />
    public override KryptonDateRange? Calculate(KryptonDateRangePresetContext context)
    {
        if (context == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(context));
        }

        return CalculateCallback?.Invoke(context);
    }
}
