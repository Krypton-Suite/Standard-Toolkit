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
/// Days treated as a weekend when a calendar emphasises them.
/// </summary>
[Flags]
public enum KryptonWeekendDays
{
    /// <summary>No weekend days.</summary>
    None = 0,

    /// <summary>Sunday.</summary>
    Sunday = 1,

    /// <summary>Monday.</summary>
    Monday = 2,

    /// <summary>Tuesday.</summary>
    Tuesday = 4,

    /// <summary>Wednesday.</summary>
    Wednesday = 8,

    /// <summary>Thursday.</summary>
    Thursday = 16,

    /// <summary>Friday.</summary>
    Friday = 32,

    /// <summary>Saturday.</summary>
    Saturday = 64
}

/// <summary>
/// Helpers for <see cref="KryptonWeekendDays"/>.
/// </summary>
public static class KryptonWeekendDaysExtensions
{
    /// <summary>Tests whether <paramref name="day"/> is included.</summary>
    /// <param name="days">Weekend set.</param>
    /// <param name="day">Day to test.</param>
    /// <returns><see langword="true"/> when the flag for <paramref name="day"/> is set.</returns>
    public static bool Includes(this KryptonWeekendDays days, DayOfWeek day)
    {
        int shift = (int)day;
        if (shift < 0 || shift > 6)
        {
            return false;
        }

        return (days & (KryptonWeekendDays)(1 << shift)) != 0;
    }
}
