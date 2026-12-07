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
/// A visible day cell in a month calendar, in the calendar's client coordinates.
/// </summary>
internal readonly struct KryptonMonthDayCell
{
    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonMonthDayCell"/> struct.
    /// </summary>
    /// <param name="date">Calendar day.</param>
    /// <param name="bounds">Cell bounds in the calendar client area.</param>
    public KryptonMonthDayCell(DateTime date, Rectangle bounds)
    {
        Date = date;
        Bounds = bounds;
    }

    /// <summary>Gets the calendar day.</summary>
    public DateTime Date { get; }

    /// <summary>Gets the cell bounds.</summary>
    public Rectangle Bounds { get; }
}
