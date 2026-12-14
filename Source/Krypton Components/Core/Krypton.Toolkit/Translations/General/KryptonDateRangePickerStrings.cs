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
/// Localised captions for <see cref="KryptonDateRangePicker"/>.
/// </summary>
[TypeConverter(typeof(ExpandableObjectConverter))]
public class KryptonDateRangePickerStrings : GlobalId
{
    #region Instance Fields

    private const string DEFAULT_TODAY = @"Today";
    private const string DEFAULT_YESTERDAY = @"Yesterday";
    private const string DEFAULT_THIS_WEEK = @"This Week";
    private const string DEFAULT_LAST_WEEK = @"Last Week";
    private const string DEFAULT_THIS_MONTH = @"This Month";
    private const string DEFAULT_LAST_MONTH = @"Last Month";
    private const string DEFAULT_LAST_7 = @"Last 7 Days";
    private const string DEFAULT_LAST_30 = @"Last 30 Days";
    private const string DEFAULT_LAST_90 = @"Last 90 Days";
    private const string DEFAULT_THIS_YEAR = @"This Year";
    private const string DEFAULT_LAST_YEAR = @"Last Year";
    private const string DEFAULT_CUSTOM = @"Custom Range";
    private const string DEFAULT_CLEAR = @"&Clear";
    private const string DEFAULT_START_TIME = @"Start time";
    private const string DEFAULT_END_TIME = @"End time";
    private const string DEFAULT_DROP_DOWN = @"Drop down";
    private const string DEFAULT_NO_SELECTION = @"No dates selected";
    private const string DEFAULT_OUTSIDE = @"The range is outside the allowed dates.";
    private const string DEFAULT_ACCESSIBLE_EMPTY = @"No date range selected";

    #endregion

    #region Identity

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonDateRangePickerStrings"/> class.
    /// </summary>
    public KryptonDateRangePickerStrings() => Reset();

    /// <summary>Returns a string that represents the current strings.</summary>
    public override string ToString() => IsDefault ? string.Empty : @"Modified";

    /// <summary>Gets a value indicating whether every caption is the factory text.</summary>
    [Browsable(false)]
    public bool IsDefault =>
        Today.Equals(DEFAULT_TODAY)
        && Yesterday.Equals(DEFAULT_YESTERDAY)
        && ThisWeek.Equals(DEFAULT_THIS_WEEK)
        && LastWeek.Equals(DEFAULT_LAST_WEEK)
        && ThisMonth.Equals(DEFAULT_THIS_MONTH)
        && LastMonth.Equals(DEFAULT_LAST_MONTH)
        && Last7Days.Equals(DEFAULT_LAST_7)
        && Last30Days.Equals(DEFAULT_LAST_30)
        && Last90Days.Equals(DEFAULT_LAST_90)
        && ThisYear.Equals(DEFAULT_THIS_YEAR)
        && LastYear.Equals(DEFAULT_LAST_YEAR)
        && CustomRange.Equals(DEFAULT_CUSTOM)
        && Clear.Equals(DEFAULT_CLEAR)
        && StartTime.Equals(DEFAULT_START_TIME)
        && EndTime.Equals(DEFAULT_END_TIME)
        && DropDownButton.Equals(DEFAULT_DROP_DOWN)
        && NoSelection.Equals(DEFAULT_NO_SELECTION)
        && RangeOutsideLimits.Equals(DEFAULT_OUTSIDE)
        && AccessibleValueEmpty.Equals(DEFAULT_ACCESSIBLE_EMPTY);

    /// <summary>Restores every caption to the factory text.</summary>
    public void Reset()
    {
        Today = DEFAULT_TODAY;
        Yesterday = DEFAULT_YESTERDAY;
        ThisWeek = DEFAULT_THIS_WEEK;
        LastWeek = DEFAULT_LAST_WEEK;
        ThisMonth = DEFAULT_THIS_MONTH;
        LastMonth = DEFAULT_LAST_MONTH;
        Last7Days = DEFAULT_LAST_7;
        Last30Days = DEFAULT_LAST_30;
        Last90Days = DEFAULT_LAST_90;
        ThisYear = DEFAULT_THIS_YEAR;
        LastYear = DEFAULT_LAST_YEAR;
        CustomRange = DEFAULT_CUSTOM;
        Clear = DEFAULT_CLEAR;
        StartTime = DEFAULT_START_TIME;
        EndTime = DEFAULT_END_TIME;
        DropDownButton = DEFAULT_DROP_DOWN;
        NoSelection = DEFAULT_NO_SELECTION;
        RangeOutsideLimits = DEFAULT_OUTSIDE;
        AccessibleValueEmpty = DEFAULT_ACCESSIBLE_EMPTY;
    }

    #endregion

    #region Public

    /// <summary>Caption for <see cref="KryptonDateRangePresetKind.Today"/>.</summary>
    [Localizable(true)]
    public string Today { get; set; }

    /// <summary>Caption for <see cref="KryptonDateRangePresetKind.Yesterday"/>.</summary>
    [Localizable(true)]
    public string Yesterday { get; set; }

    /// <summary>Caption for <see cref="KryptonDateRangePresetKind.ThisWeek"/>.</summary>
    [Localizable(true)]
    public string ThisWeek { get; set; }

    /// <summary>Caption for <see cref="KryptonDateRangePresetKind.LastWeek"/>.</summary>
    [Localizable(true)]
    public string LastWeek { get; set; }

    /// <summary>Caption for <see cref="KryptonDateRangePresetKind.ThisMonth"/>.</summary>
    [Localizable(true)]
    public string ThisMonth { get; set; }

    /// <summary>Caption for <see cref="KryptonDateRangePresetKind.LastMonth"/>.</summary>
    [Localizable(true)]
    public string LastMonth { get; set; }

    /// <summary>Caption for <see cref="KryptonDateRangePresetKind.Last7Days"/>.</summary>
    [Localizable(true)]
    public string Last7Days { get; set; }

    /// <summary>Caption for <see cref="KryptonDateRangePresetKind.Last30Days"/>.</summary>
    [Localizable(true)]
    public string Last30Days { get; set; }

    /// <summary>Caption for <see cref="KryptonDateRangePresetKind.Last90Days"/>.</summary>
    [Localizable(true)]
    public string Last90Days { get; set; }

    /// <summary>Caption for <see cref="KryptonDateRangePresetKind.ThisYear"/>.</summary>
    [Localizable(true)]
    public string ThisYear { get; set; }

    /// <summary>Caption for <see cref="KryptonDateRangePresetKind.LastYear"/>.</summary>
    [Localizable(true)]
    public string LastYear { get; set; }

    /// <summary>Caption for <see cref="KryptonDateRangePresetKind.Custom"/>.</summary>
    [Localizable(true)]
    public string CustomRange { get; set; }

    /// <summary>Caption for the button that clears the draft.</summary>
    [Localizable(true)]
    public string Clear { get; set; }

    /// <summary>Caption for the start time editor.</summary>
    [Localizable(true)]
    public string StartTime { get; set; }

    /// <summary>Caption for the end time editor.</summary>
    [Localizable(true)]
    public string EndTime { get; set; }

    /// <summary>Accessible name of the drop-down button.</summary>
    [Localizable(true)]
    public string DropDownButton { get; set; }

    /// <summary>Status text when the draft has no dates.</summary>
    [Localizable(true)]
    public string NoSelection { get; set; }

    /// <summary>Status text when the draft is outside the minimum and maximum.</summary>
    [Localizable(true)]
    public string RangeOutsideLimits { get; set; }

    /// <summary>Accessible value when no range is committed.</summary>
    [Localizable(true)]
    public string AccessibleValueEmpty { get; set; }

    /// <summary>
    /// Gets the localised caption for a built-in preset.
    /// </summary>
    /// <param name="kind">Preset kind.</param>
    /// <returns>Caption shown in the preset list.</returns>
    public string GetName(KryptonDateRangePresetKind kind) => kind switch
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
        KryptonDateRangePresetKind.Custom => CustomRange,
        _ => KryptonDateRangePresetNames.For(kind)
    };

    #endregion
}
