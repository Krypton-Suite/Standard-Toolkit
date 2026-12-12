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
public class KryptonDateRangeEngineTests : KryptonTestFixture
{
    [Test]
    public void TryCreate_RejectsEndBeforeStart()
    {
        bool created = KryptonDateRange.TryCreate(new DateTime(2026, 11, 7), new DateTime(2026, 11, 1), false, out KryptonDateRange? range);

        Assert.That(created, Is.False);
        Assert.That(range, Is.Null);
    }

    [Test]
    public void Create_ThrowsWhenEndIsBeforeStart()
    {
        Assert.That(
            () => KryptonDateRange.Create(new DateTime(2026, 11, 7), new DateTime(2026, 11, 1), true),
            Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [Test]
    public void SingleDay_IsInclusiveAndOneDayLong()
    {
        var day = new DateTime(2026, 11, 1, 15, 0, 0, DateTimeKind.Utc);
        KryptonDateRange range = KryptonDateRange.Create(day, day, false);

        Assert.That(range.InclusiveDayCount, Is.EqualTo(1));
        Assert.That(range.Start, Is.EqualTo(new DateTime(2026, 11, 1)));
        Assert.That(range.Start.Kind, Is.EqualTo(DateTimeKind.Unspecified));
        Assert.That(range.IncludesTime, Is.False);
    }

    [Test]
    public void DateOnly_IncludesBothEnds()
    {
        KryptonDateRange range = KryptonDateRange.Create(new DateTime(2026, 11, 1, 22, 0, 0), new DateTime(2026, 11, 7, 1, 0, 0), false);

        Assert.That(range.InclusiveDayCount, Is.EqualTo(7));
        Assert.That(range.Start, Is.EqualTo(new DateTime(2026, 11, 1)));
        Assert.That(range.End, Is.EqualTo(new DateTime(2026, 11, 7)));
        Assert.That(range.ExclusiveUpperBound, Is.EqualTo(new DateTime(2026, 11, 8)));
        Assert.That(range.Start.Kind, Is.EqualTo(DateTimeKind.Unspecified));
        Assert.That(range.End.Kind, Is.EqualTo(DateTimeKind.Unspecified));
    }

    [Test]
    public void DateTime_KeepsExactEndAndKind()
    {
        var start = new DateTime(2026, 11, 1, 9, 0, 0, DateTimeKind.Utc);
        var end = new DateTime(2026, 11, 7, 17, 30, 0, DateTimeKind.Local);
        KryptonDateRange range = KryptonDateRange.Create(start, end, true);

        Assert.That(range.Start, Is.EqualTo(start));
        Assert.That(range.End, Is.EqualTo(end));
        Assert.That(range.Start.Kind, Is.EqualTo(DateTimeKind.Utc));
        Assert.That(range.End.Kind, Is.EqualTo(DateTimeKind.Local));
        Assert.That(range.ExclusiveUpperBound, Is.EqualTo(end));
        Assert.That(range.InclusiveDayCount, Is.EqualTo(7));
    }

    [Test]
    public void Equals_DistinguishesKind()
    {
        var utc = new DateTime(2026, 11, 1, 9, 0, 0, DateTimeKind.Utc);
        var unspecified = new DateTime(2026, 11, 1, 9, 0, 0, DateTimeKind.Unspecified);
        var end = new DateTime(2026, 11, 1, 10, 0, 0, DateTimeKind.Utc);

        KryptonDateRange left = KryptonDateRange.Create(utc, end, true);
        KryptonDateRange right = KryptonDateRange.Create(unspecified, end, true);

        Assert.That(left.Equals(KryptonDateRange.Create(utc, end, true)), Is.True);
        Assert.That(left.Equals(right), Is.False);
    }

    [Test]
    public void ToDateTime_UsesStartOfDayAndLastTick()
    {
        KryptonDateRange dates = KryptonDateRange.Create(new DateTime(2026, 11, 1), new DateTime(2026, 11, 7), false);
        KryptonDateRange timed = dates.ToDateTime();

        Assert.That(timed.IncludesTime, Is.True);
        Assert.That(timed.Start, Is.EqualTo(new DateTime(2026, 11, 1)));
        Assert.That(timed.End, Is.EqualTo(new DateTime(2026, 11, 8).AddTicks(-1)));
        Assert.That(timed.Start.Kind, Is.EqualTo(DateTimeKind.Unspecified));
    }

    [Test]
    public void TryClamp_ClampsOverlappingDateOnlyRange()
    {
        KryptonDateRange range = KryptonDateRange.Create(new DateTime(2026, 11, 1), new DateTime(2026, 11, 10), false);

        bool clamped = KryptonDateRange.TryClamp(range, new DateTime(2026, 11, 5, 18, 0, 0), new DateTime(2026, 11, 8, 6, 0, 0), out KryptonDateRange? result);

        Assert.That(clamped, Is.True);
        Assert.That(result!.Start, Is.EqualTo(new DateTime(2026, 11, 5)));
        Assert.That(result.End, Is.EqualTo(new DateTime(2026, 11, 8)));
    }

    [Test]
    public void TryClamp_RejectsARangeThatMissesTheWindow()
    {
        KryptonDateRange range = KryptonDateRange.Create(new DateTime(2026, 11, 1), new DateTime(2026, 11, 10), false);

        bool clamped = KryptonDateRange.TryClamp(range, new DateTime(2026, 12, 1), new DateTime(2026, 12, 31), out KryptonDateRange? result);

        Assert.That(clamped, Is.False);
        Assert.That(result, Is.Null);
        Assert.That(KryptonDateRange.IsEntirelyOutside(range, new DateTime(2026, 12, 1), new DateTime(2026, 12, 31)), Is.True);
    }

    [Test]
    public void TryClamp_ClampsDateTimeToTheExactLimits()
    {
        var start = new DateTime(2026, 11, 1, 8, 0, 0, DateTimeKind.Local);
        var end = new DateTime(2026, 11, 1, 18, 0, 0, DateTimeKind.Local);
        KryptonDateRange range = KryptonDateRange.Create(start, end, true);
        var minimum = new DateTime(2026, 11, 1, 9, 0, 0, DateTimeKind.Local);
        var maximum = new DateTime(2026, 11, 1, 17, 0, 0, DateTimeKind.Local);

        bool clamped = KryptonDateRange.TryClamp(range, minimum, maximum, out KryptonDateRange? result);

        Assert.That(clamped, Is.True);
        Assert.That(result!.Start, Is.EqualTo(minimum));
        Assert.That(result.End, Is.EqualTo(maximum));
        Assert.That(result.Start.Kind, Is.EqualTo(DateTimeKind.Local));
    }

    [Test]
    public void IsInsideBounds_DateTimeRequiresTheExactInstants()
    {
        KryptonDateRange range = KryptonDateRange.Create(
            new DateTime(2026, 11, 1, 0, 0, 0),
            new DateTime(2026, 11, 1, 12, 0, 0),
            true);

        Assert.That(KryptonDateRange.IsInsideBounds(range, new DateTime(2026, 11, 1, 13, 0, 0), new DateTime(2026, 11, 2)), Is.False);
        Assert.That(KryptonDateRange.IsEntirelyOutside(range, new DateTime(2026, 11, 1, 13, 0, 0), new DateTime(2026, 11, 2)), Is.True);
    }

    [Test]
    public void Order_KeepsEachValueWithItsOwnTime()
    {
        var later = new DateTime(2026, 11, 7, 9, 0, 0, DateTimeKind.Utc);
        var earlier = new DateTime(2026, 11, 1, 17, 30, 0, DateTimeKind.Utc);

        KryptonDateRange.Order(later, earlier, true, out DateTime start, out DateTime end);

        Assert.That(start, Is.EqualTo(earlier));
        Assert.That(end, Is.EqualTo(later));
    }

    [Test]
    public void ReplaceDate_PreservesTimeAndKind()
    {
        var time = new DateTime(2020, 1, 1, 17, 30, 15, DateTimeKind.Utc);
        DateTime combined = KryptonDateRange.ReplaceDate(time, new DateTime(2026, 11, 7));

        Assert.That(combined, Is.EqualTo(new DateTime(2026, 11, 7, 17, 30, 15, DateTimeKind.Utc)));
        Assert.That(combined.Kind, Is.EqualTo(DateTimeKind.Utc));
    }

    [Test]
    public void ToDisplayString_OmitsTimeUnlessRequested()
    {
        KryptonDateRange dates = KryptonDateRange.Create(new DateTime(2026, 11, 1), new DateTime(2026, 11, 7), false);
        KryptonDateRange timed = KryptonDateRange.Create(new DateTime(2026, 11, 1, 9, 0, 0), new DateTime(2026, 11, 7, 17, 30, 0), true);

        Assert.That(dates.ToDisplayString("yyyy-MM-dd", "HH:mm", CultureInfo.InvariantCulture), Is.EqualTo("2026-11-01 - 2026-11-07"));
        Assert.That(timed.ToDisplayString("yyyy-MM-dd", "HH:mm", CultureInfo.InvariantCulture), Is.EqualTo("2026-11-01 09:00 - 2026-11-07 17:30"));
    }

    [Test]
    public void TryParse_RoundTripsTheDisplayTextAndRejectsAnInvertedRange()
    {
        var culture = CultureInfo.InvariantCulture;
        KryptonDateRange original = KryptonDateRange.Create(new DateTime(2026, 11, 1, 9, 0, 0), new DateTime(2026, 11, 7, 17, 30, 0), true);
        string text = original.ToDisplayString("yyyy-MM-dd", "HH:mm", culture);

        bool parsed = KryptonDateRange.TryParse(text, true, "yyyy-MM-dd", "HH:mm", culture, out KryptonDateRange? range);
        bool empty = KryptonDateRange.TryParse("  ", false, null, null, culture, out KryptonDateRange? blank);
        bool inverted = KryptonDateRange.TryParse("2026-11-07 - 2026-11-01", false, "yyyy-MM-dd", null, culture, out KryptonDateRange? backwards);

        Assert.That(parsed, Is.True);
        Assert.That(range, Is.EqualTo(original));
        Assert.That(empty, Is.True);
        Assert.That(blank, Is.Null);
        Assert.That(inverted, Is.False);
        Assert.That(backwards, Is.Null);
    }

    [Test]
    public void CalendarMath_LaysOutAHijriMonth()
    {
        var hijri = new HijriCalendar();
        var today = new DateTime(2026, 12, 5);
        DateTime start = KryptonCalendarMath.MonthStart(hijri, today);
        DateTime end = KryptonCalendarMath.MonthEnd(hijri, today);

        Assert.That(KryptonCalendarMath.MonthStart(null, today), Is.EqualTo(new DateTime(2026, 12, 1)));
        Assert.That(hijri.GetDayOfMonth(start), Is.EqualTo(1));
        Assert.That(hijri.GetMonth(start), Is.EqualTo(hijri.GetMonth(today)));
        Assert.That(hijri.GetDayOfMonth(end), Is.EqualTo(hijri.GetDaysInMonth(hijri.GetYear(today), hijri.GetMonth(today))));
        Assert.That(KryptonCalendarMath.DayText(hijri, today), Is.EqualTo(hijri.GetDayOfMonth(today).ToString(CultureInfo.CurrentCulture)));
        Assert.That(KryptonCalendarMath.SameMonth(hijri, start, end), Is.True);
    }
}
