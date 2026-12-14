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
/// Inputs for a date-range preset calculation.
/// </summary>
/// <remarks>
/// Built-in presets read <see cref="Today"/>, <see cref="FirstDayOfWeek"/>, and <see cref="IncludesTime"/>.
/// They do not clip the result to <see cref="Minimum"/> and <see cref="Maximum"/>.
/// A custom preset may use the limits when it wants to.
/// </remarks>
public sealed class KryptonDateRangePresetContext
{
    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonDateRangePresetContext"/> class.
    /// </summary>
    /// <param name="today">Clock date. The date part is the calendar day; <see cref="DateTime.Kind"/> is kept when the preset includes time.</param>
    /// <param name="firstDayOfWeek">First day of a calendar week.</param>
    /// <param name="includesTime"><see langword="true"/> to expand each preset to the start and end of its days.</param>
    /// <param name="minimum">Earliest permitted date.</param>
    /// <param name="maximum">Latest permitted date.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="minimum"/> is later than <paramref name="maximum"/>.</exception>
    /// <remarks>Month and year presets use the Gregorian calendar. Pass <see cref="Calendar"/> to use another calendar.</remarks>
    public KryptonDateRangePresetContext(DateTime today,
        DayOfWeek firstDayOfWeek,
        bool includesTime,
        DateTime minimum,
        DateTime maximum)
        : this(today, firstDayOfWeek, includesTime, minimum, maximum, new GregorianCalendar())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonDateRangePresetContext"/> class.
    /// </summary>
    /// <param name="today">Clock date.</param>
    /// <param name="firstDayOfWeek">First day of a calendar week.</param>
    /// <param name="includesTime"><see langword="true"/> to expand each preset to the start and end of its days.</param>
    /// <param name="minimum">Earliest permitted date.</param>
    /// <param name="maximum">Latest permitted date.</param>
    /// <param name="calendar">Calendar used for month and year presets.</param>
    /// <exception cref="ArgumentNullException"><paramref name="calendar"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="minimum"/> is later than <paramref name="maximum"/>.</exception>
    public KryptonDateRangePresetContext(DateTime today,
        DayOfWeek firstDayOfWeek,
        bool includesTime,
        DateTime minimum,
        DateTime maximum,
        Calendar calendar)
    {
        if (calendar == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(calendar));
        }

        if (minimum > maximum)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(minimum), @"The minimum date is later than the maximum date.");
        }

        Today = today;
        FirstDayOfWeek = firstDayOfWeek;
        IncludesTime = includesTime;
        Minimum = minimum;
        Maximum = maximum;
        Calendar = calendar;
    }

    /// <summary>Gets the clock date the preset is calculated against.</summary>
    public DateTime Today { get; }

    /// <summary>Gets the first day of the week.</summary>
    public DayOfWeek FirstDayOfWeek { get; }

    /// <summary>Gets a value indicating whether the preset should include times.</summary>
    public bool IncludesTime { get; }

    /// <summary>Gets the earliest permitted date.</summary>
    public DateTime Minimum { get; }

    /// <summary>Gets the latest permitted date.</summary>
    public DateTime Maximum { get; }

    /// <summary>Gets the calendar used for month and year presets.</summary>
    public Calendar Calendar { get; }
}
