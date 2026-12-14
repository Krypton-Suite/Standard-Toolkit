#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Globalization;
using Krypton.Test.Common;
using Krypton.Toolkit;

namespace Krypton.Toolkit.Tests;

[TestFixture]
[Category("Unit")]
public class KryptonDateRangePresetTests : KryptonTestFixture
{
    private static readonly DateTime OpenMinimum = new DateTime(1753, 1, 1);
    private static readonly DateTime OpenMaximum = new DateTime(9998, 12, 31);

    [Test]
    public void FactoryCollection_MatchesTheBuiltInOrder()
    {
        var presets = new KryptonDateRangePresetCollection();
        presets.ResetToDefaults();

        Assert.That(presets.MatchesFactoryDefaults(), Is.True);
        Assert.That(presets.Select(preset => ((KryptonStandardDateRangePreset)preset).Kind).ToArray(), Is.EqualTo(new[]
        {
            KryptonDateRangePresetKind.Today,
            KryptonDateRangePresetKind.Yesterday,
            KryptonDateRangePresetKind.ThisWeek,
            KryptonDateRangePresetKind.LastWeek,
            KryptonDateRangePresetKind.ThisMonth,
            KryptonDateRangePresetKind.LastMonth,
            KryptonDateRangePresetKind.Last7Days,
            KryptonDateRangePresetKind.Last30Days,
            KryptonDateRangePresetKind.Last90Days,
            KryptonDateRangePresetKind.ThisYear,
            KryptonDateRangePresetKind.LastYear,
            KryptonDateRangePresetKind.Custom
        }));
    }

    [Test]
    public void TodayAndYesterday_FollowTheClockDate()
    {
        var first = new DateTime(2026, 11, 1);
        var next = new DateTime(2026, 11, 2);

        KryptonDateRange today = Calculate(KryptonDateRangePresetKind.Today, first, DayOfWeek.Monday, false)!;
        KryptonDateRange yesterday = Calculate(KryptonDateRangePresetKind.Yesterday, next, DayOfWeek.Monday, false)!;

        Assert.That(today.Start, Is.EqualTo(first));
        Assert.That(today.End, Is.EqualTo(first));
        Assert.That(yesterday.Start, Is.EqualTo(first));
        Assert.That(yesterday.InclusiveDayCount, Is.EqualTo(1));
    }

    [Test]
    public void ThisWeek_UsesMondayAndSunday()
    {
        // 1 January 2025 is a Wednesday.
        var today = new DateTime(2025, 1, 1);

        KryptonDateRange monday = Calculate(KryptonDateRangePresetKind.ThisWeek, today, DayOfWeek.Monday, false)!;
        KryptonDateRange sunday = Calculate(KryptonDateRangePresetKind.ThisWeek, today, DayOfWeek.Sunday, false)!;

        Assert.That(monday.Start, Is.EqualTo(new DateTime(2024, 12, 30)));
        Assert.That(monday.End, Is.EqualTo(new DateTime(2025, 1, 5)));
        Assert.That(monday.InclusiveDayCount, Is.EqualTo(7));
        Assert.That(sunday.Start, Is.EqualTo(new DateTime(2024, 12, 29)));
        Assert.That(sunday.End, Is.EqualTo(new DateTime(2025, 1, 4)));
    }

    [Test]
    public void LastWeek_IsThePreviousCompleteWeek()
    {
        var today = new DateTime(2025, 1, 1);
        KryptonDateRange last = Calculate(KryptonDateRangePresetKind.LastWeek, today, DayOfWeek.Monday, false)!;

        Assert.That(last.Start, Is.EqualTo(new DateTime(2024, 12, 23)));
        Assert.That(last.End, Is.EqualTo(new DateTime(2024, 12, 29)));
        Assert.That(last.InclusiveDayCount, Is.EqualTo(7));
    }

    [Test]
    public void ThisMonthAndLastMonth_CrossJanuaryAndLeapFebruary()
    {
        KryptonDateRange january = Calculate(KryptonDateRangePresetKind.LastMonth, new DateTime(2024, 1, 15), DayOfWeek.Monday, false)!;
        KryptonDateRange leap = Calculate(KryptonDateRangePresetKind.LastMonth, new DateTime(2024, 3, 1), DayOfWeek.Monday, false)!;
        KryptonDateRange common = Calculate(KryptonDateRangePresetKind.ThisMonth, new DateTime(2023, 2, 10), DayOfWeek.Monday, false)!;

        Assert.That(january.Start, Is.EqualTo(new DateTime(2023, 12, 1)));
        Assert.That(january.End, Is.EqualTo(new DateTime(2023, 12, 31)));
        Assert.That(leap.Start, Is.EqualTo(new DateTime(2024, 2, 1)));
        Assert.That(leap.End, Is.EqualTo(new DateTime(2024, 2, 29)));
        Assert.That(leap.InclusiveDayCount, Is.EqualTo(29));
        Assert.That(common.InclusiveDayCount, Is.EqualTo(28));
    }

    [Test]
    public void Years_IncludeLeapDayOnlyInALeapYear()
    {
        KryptonDateRange leap = Calculate(KryptonDateRangePresetKind.ThisYear, new DateTime(2024, 6, 1), DayOfWeek.Monday, false)!;
        KryptonDateRange common = Calculate(KryptonDateRangePresetKind.LastYear, new DateTime(2024, 6, 1), DayOfWeek.Monday, false)!;
        KryptonDateRange previousLeap = Calculate(KryptonDateRangePresetKind.LastYear, new DateTime(2025, 1, 1), DayOfWeek.Monday, false)!;

        Assert.That(leap.Start, Is.EqualTo(new DateTime(2024, 1, 1)));
        Assert.That(leap.End, Is.EqualTo(new DateTime(2024, 12, 31)));
        Assert.That(leap.InclusiveDayCount, Is.EqualTo(366));
        Assert.That(common.InclusiveDayCount, Is.EqualTo(365));
        Assert.That(previousLeap.Start, Is.EqualTo(new DateTime(2024, 1, 1)));
        Assert.That(previousLeap.InclusiveDayCount, Is.EqualTo(366));
    }

    [Test]
    public void RollingRanges_IncludeTodayAndThePrecedingDays()
    {
        var today = new DateTime(2024, 3, 1);
        KryptonDateRange week = Calculate(KryptonDateRangePresetKind.Last7Days, today, DayOfWeek.Sunday, false)!;
        KryptonDateRange month = Calculate(KryptonDateRangePresetKind.Last30Days, today, DayOfWeek.Sunday, false)!;
        KryptonDateRange quarter = Calculate(KryptonDateRangePresetKind.Last90Days, new DateTime(2024, 5, 1), DayOfWeek.Sunday, false)!;

        Assert.That(week.End, Is.EqualTo(today));
        Assert.That(week.Start, Is.EqualTo(today.AddDays(-6)));
        Assert.That(week.InclusiveDayCount, Is.EqualTo(7));
        Assert.That(month.InclusiveDayCount, Is.EqualTo(30));
        Assert.That(month.Start, Is.EqualTo(today.AddDays(-29)));
        Assert.That(quarter.InclusiveDayCount, Is.EqualTo(90));
        Assert.That(quarter.Start <= new DateTime(2024, 2, 29) && quarter.End >= new DateTime(2024, 2, 29), Is.True);
    }

    [Test]
    public void Custom_DoesNotCalculateARange()
    {
        KryptonDateRange? range = Calculate(KryptonDateRangePresetKind.Custom, new DateTime(2026, 11, 1), DayOfWeek.Monday, false);

        Assert.That(range, Is.Null);
        Assert.That(new KryptonStandardDateRangePreset(KryptonDateRangePresetKind.Custom).IsCustom, Is.True);
    }

    [Test]
    public void DateTimePreset_CoversTheWholeEndDay()
    {
        var today = new DateTime(2026, 11, 1, 15, 45, 0, DateTimeKind.Local);
        KryptonDateRange range = Calculate(KryptonDateRangePresetKind.Today, today, DayOfWeek.Monday, true)!;

        Assert.That(range.IncludesTime, Is.True);
        Assert.That(range.Start, Is.EqualTo(new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Local)));
        Assert.That(range.End, Is.EqualTo(new DateTime(2026, 11, 2, 0, 0, 0, DateTimeKind.Local).AddTicks(-1)));
        Assert.That(range.Start.Kind, Is.EqualTo(DateTimeKind.Local));
    }

    [Test]
    public void DelegatePreset_UsesTheClockDateItIsGiven()
    {
        var preset = new KryptonDelegateDateRangePreset("Next three", (context) =>
            KryptonDateRange.Create(context.Today.Date, context.Today.Date.AddDays(2), false));

        KryptonDateRange first = preset.Calculate(Context(new DateTime(2026, 1, 1), DayOfWeek.Monday, false))!;
        KryptonDateRange second = preset.Calculate(Context(new DateTime(2026, 2, 1), DayOfWeek.Monday, false))!;

        Assert.That(first.Start, Is.EqualTo(new DateTime(2026, 1, 1)));
        Assert.That(first.InclusiveDayCount, Is.EqualTo(3));
        Assert.That(second.Start, Is.EqualTo(new DateTime(2026, 2, 1)));
    }

    [Test]
    public void PresetOutsideTheWindow_IsReportedSeparatelyFromAPartialOverlap()
    {
        KryptonDateRange november = Calculate(KryptonDateRangePresetKind.ThisMonth, new DateTime(2026, 11, 10), DayOfWeek.Monday, false)!;
        var minimum = new DateTime(2026, 11, 20);
        var maximum = new DateTime(2026, 11, 25);

        Assert.That(KryptonDateRange.IsEntirelyOutside(november, minimum, maximum), Is.False);
        Assert.That(KryptonDateRange.IsInsideBounds(november, minimum, maximum), Is.False);
        Assert.That(KryptonDateRange.IsEntirelyOutside(november, new DateTime(2026, 12, 1), new DateTime(2026, 12, 31)), Is.True);
    }

    [Test]
    public void CustomisedName_SurvivesAKindChangeUntilReset()
    {
        var preset = new KryptonStandardDateRangePreset(KryptonDateRangePresetKind.Today)
        {
            Name = "Right now"
        };
        preset.Kind = KryptonDateRangePresetKind.Yesterday;

        Assert.That(preset.Name, Is.EqualTo("Right now"));
        Assert.That(preset.IsNameCustomized, Is.True);
        preset.ResetName();
        Assert.That(preset.Name, Is.EqualTo(KryptonDateRangePresetNames.Yesterday));
    }

    [Test]
    public void OffsetPreset_IsTheFourteenDaysEndingToday()
    {
        var preset = new KryptonOffsetDateRangePreset("Last 14 Days", -13, 0);
        KryptonDateRange range = preset.Calculate(Context(new DateTime(2026, 12, 5), DayOfWeek.Monday, false))!;

        Assert.That(range.Start, Is.EqualTo(new DateTime(2026, 11, 22)));
        Assert.That(range.End, Is.EqualTo(new DateTime(2026, 12, 5)));
        Assert.That(range.InclusiveDayCount, Is.EqualTo(14));
    }

    [Test]
    public void ThisMonth_UsesTheSuppliedCalendar()
    {
        var hijri = new HijriCalendar();
        var today = new DateTime(2026, 12, 5);
        var context = new KryptonDateRangePresetContext(today, DayOfWeek.Monday, false, OpenMinimum, OpenMaximum, hijri);
        KryptonDateRange range = new KryptonStandardDateRangePreset(KryptonDateRangePresetKind.ThisMonth).Calculate(context)!;

        Assert.That(hijri.GetDayOfMonth(range.Start), Is.EqualTo(1));
        Assert.That(hijri.GetMonth(range.Start), Is.EqualTo(hijri.GetMonth(today)));
        Assert.That(hijri.GetYear(range.Start), Is.EqualTo(hijri.GetYear(today)));
        Assert.That(hijri.GetDayOfMonth(range.End), Is.EqualTo(hijri.GetDaysInMonth(hijri.GetYear(today), hijri.GetMonth(today))));
    }

    private static KryptonDateRange? Calculate(KryptonDateRangePresetKind kind, DateTime today, DayOfWeek firstDay, bool includesTime) =>
        new KryptonStandardDateRangePreset(kind).Calculate(Context(today, firstDay, includesTime));

    private static KryptonDateRangePresetContext Context(DateTime today, DayOfWeek firstDay, bool includesTime) =>
        new KryptonDateRangePresetContext(today, firstDay, includesTime, OpenMinimum, OpenMaximum);
}
