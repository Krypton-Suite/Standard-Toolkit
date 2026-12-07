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
/// A preset that runs from a day offset before or after today through another offset.
/// </summary>
/// <remarks>
/// The designer can store this preset. A <see cref="KryptonDelegateDateRangePreset"/> callback cannot be written
/// into <c>InitializeComponent</c>, so a rolling custom range uses this type instead.
/// Offsets are whole days. <c>-13</c> through <c>0</c> is the fourteen days ending today.
/// </remarks>
[ToolboxItem(false)]
public sealed class KryptonOffsetDateRangePreset : KryptonDateRangePreset
{
    private int _startOffsetDays;
    private int _endOffsetDays;

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonOffsetDateRangePreset"/> class for a single day.
    /// </summary>
    public KryptonOffsetDateRangePreset()
        : this(@"Custom range", 0, 0)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonOffsetDateRangePreset"/> class.
    /// </summary>
    /// <param name="name">Display name.</param>
    /// <param name="startOffsetDays">Days to add to today for the start. Negative reaches backward.</param>
    /// <param name="endOffsetDays">Days to add to today for the end.</param>
    public KryptonOffsetDateRangePreset(string name, int startOffsetDays, int endOffsetDays)
        : base(name, "offset")
    {
        _startOffsetDays = startOffsetDays;
        _endOffsetDays = endOffsetDays;
        Id = "offset:" + startOffsetDays.ToString(CultureInfo.InvariantCulture) + ":" + endOffsetDays.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>Gets or sets the day offset of the start. Negative reaches before today.</summary>
    [Category(@"Behavior")]
    [Description(@"Days added to today for the start of the range. Negative reaches backward.")]
    [DefaultValue(0)]
    public int StartOffsetDays
    {
        get => _startOffsetDays;
        set
        {
            _startOffsetDays = value;
            RefreshId();
        }
    }

    /// <summary>Gets or sets the day offset of the end. Negative reaches before today.</summary>
    [Category(@"Behavior")]
    [Description(@"Days added to today for the end of the range.")]
    [DefaultValue(0)]
    public int EndOffsetDays
    {
        get => _endOffsetDays;
        set
        {
            _endOffsetDays = value;
            RefreshId();
        }
    }

    /// <inheritdoc />
    public override KryptonDateRange? Calculate(KryptonDateRangePresetContext context)
    {
        if (context == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(context));
        }

        if (_startOffsetDays > _endOffsetDays)
        {
            return null;
        }

        DateTime today = context.Today.Date;
        if (!TryShift(today, _startOffsetDays, out DateTime start) || !TryShift(today, _endOffsetDays, out DateTime end))
        {
            return null;
        }

        DateTimeKind kind = context.Today.Kind;
        KryptonDateRange dateOnly = KryptonDateRange.Create(DateTime.SpecifyKind(start, kind), DateTime.SpecifyKind(end, kind), false);
        return context.IncludesTime ? dateOnly.ToDateTime() : dateOnly;
    }

    private void RefreshId() =>
        Id = "offset:" + _startOffsetDays.ToString(CultureInfo.InvariantCulture) + ":" + _endOffsetDays.ToString(CultureInfo.InvariantCulture);

    private static bool TryShift(DateTime today, int days, out DateTime result)
    {
        try
        {
            result = today.AddDays(days);
            return true;
        }
        catch (ArgumentOutOfRangeException)
        {
            result = default;
            return false;
        }
    }
}
