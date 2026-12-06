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
/// Identifies a built-in date-range preset.
/// </summary>
/// <remarks>
/// Calendar presets use the week, month, or year that contains the clock date.
/// Rolling presets include that date and a fixed number of preceding calendar days.
/// <see cref="Custom"/> does not calculate a range; the user selects dates directly.
/// </remarks>
public enum KryptonDateRangePresetKind
{
    /// <summary>The clock date only.</summary>
    Today,

    /// <summary>The calendar day before the clock date.</summary>
    Yesterday,

    /// <summary>The seven-day week that contains the clock date.</summary>
    ThisWeek,

    /// <summary>The seven-day week immediately before <see cref="ThisWeek"/>.</summary>
    LastWeek,

    /// <summary>The calendar month that contains the clock date.</summary>
    ThisMonth,

    /// <summary>The calendar month immediately before <see cref="ThisMonth"/>.</summary>
    LastMonth,

    /// <summary>The clock date and the six preceding calendar days.</summary>
    Last7Days,

    /// <summary>The clock date and the twenty-nine preceding calendar days.</summary>
    Last30Days,

    /// <summary>The clock date and the eighty-nine preceding calendar days.</summary>
    Last90Days,

    /// <summary>1 January through 31 December of the clock date's year.</summary>
    ThisYear,

    /// <summary>1 January through 31 December of the year before the clock date.</summary>
    LastYear,

    /// <summary>Manual selection. Calculating this kind returns no range.</summary>
    Custom
}

/// <summary>
/// English display names for <see cref="KryptonDateRangePresetKind"/>.
/// </summary>
/// <remarks>
/// Localised captions live on <see cref="KryptonDateRangePickerStrings"/>.
/// These constants are the factory names stored on a preset until a caller replaces them.
/// </remarks>
public static class KryptonDateRangePresetNames
{
    /// <summary>Factory caption for <see cref="KryptonDateRangePresetKind.Today"/>.</summary>
    public const string Today = "Today";

    /// <summary>Factory caption for <see cref="KryptonDateRangePresetKind.Yesterday"/>.</summary>
    public const string Yesterday = "Yesterday";

    /// <summary>Factory caption for <see cref="KryptonDateRangePresetKind.ThisWeek"/>.</summary>
    public const string ThisWeek = "This Week";

    /// <summary>Factory caption for <see cref="KryptonDateRangePresetKind.LastWeek"/>.</summary>
    public const string LastWeek = "Last Week";

    /// <summary>Factory caption for <see cref="KryptonDateRangePresetKind.ThisMonth"/>.</summary>
    public const string ThisMonth = "This Month";

    /// <summary>Factory caption for <see cref="KryptonDateRangePresetKind.LastMonth"/>.</summary>
    public const string LastMonth = "Last Month";

    /// <summary>Factory caption for <see cref="KryptonDateRangePresetKind.Last7Days"/>.</summary>
    public const string Last7Days = "Last 7 Days";

    /// <summary>Factory caption for <see cref="KryptonDateRangePresetKind.Last30Days"/>.</summary>
    public const string Last30Days = "Last 30 Days";

    /// <summary>Factory caption for <see cref="KryptonDateRangePresetKind.Last90Days"/>.</summary>
    public const string Last90Days = "Last 90 Days";

    /// <summary>Factory caption for <see cref="KryptonDateRangePresetKind.ThisYear"/>.</summary>
    public const string ThisYear = "This Year";

    /// <summary>Factory caption for <see cref="KryptonDateRangePresetKind.LastYear"/>.</summary>
    public const string LastYear = "Last Year";

    /// <summary>Factory caption for <see cref="KryptonDateRangePresetKind.Custom"/>.</summary>
    public const string Custom = "Custom Range";

    /// <summary>
    /// Gets the factory caption for a built-in kind.
    /// </summary>
    /// <param name="kind">Preset kind.</param>
    /// <returns>English factory caption.</returns>
    public static string For(KryptonDateRangePresetKind kind) => kind switch
    {
        KryptonDateRangePresetKind.Today => Today,
        KryptonDateRangePresetKind.Yesterday => Yesterday,
        KryptonDateRangePresetKind.ThisWeek => ThisWeek,
        KryptonDateRangePresetKind.LastWeek => LastWeek,
        KryptonDateRangePresetKind.ThisMonth => ThisMonth,
        KryptonDateRangePresetKind.LastMonth => LastMonth,
        KryptonDateRangePresetKind.Last7Days => Last7Days,
        KryptonDateRangePresetKind.Last30Days => Last30Days,
        KryptonDateRangePresetKind.Last90Days => Last90Days,
        KryptonDateRangePresetKind.ThisYear => ThisYear,
        KryptonDateRangePresetKind.LastYear => LastYear,
        KryptonDateRangePresetKind.Custom => Custom,
        _ => ThrowHelper.ThrowArgumentOutOfRangeException<string>(nameof(kind), kind, @"Unknown date-range preset.")
    };
}
