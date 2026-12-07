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
/// An immutable inclusive date range.
/// </summary>
/// <remarks>
/// <para>
/// The start and end are both included. A range from 1 November through 7 November covers seven calendar days.
/// The end date is not an exclusive bound.
/// </para>
/// <para>
/// When <see cref="IncludesTime"/> is <see langword="false"/>, both endpoints are the Gregorian date at midnight
/// with <see cref="DateTimeKind.Unspecified"/>. Filter a date-only range with
/// <c>value &gt;= range.Start &amp;&amp; value &lt; range.ExclusiveUpperBound</c>.
/// <see cref="ExclusiveUpperBound"/> is then the start of the day after <see cref="End"/>.
/// </para>
/// <para>
/// When <see cref="IncludesTime"/> is <see langword="true"/>, both endpoints are exact values and
/// <see cref="DateTime.Kind"/> is preserved. Filter with <c>value &gt;= range.Start &amp;&amp; value &lt;= range.End</c>.
/// <see cref="ExclusiveUpperBound"/> is <see cref="End"/> in that mode. This type does not convert between
/// local, UTC, and unspecified values.
/// </para>
/// </remarks>
[TypeConverter(typeof(KryptonDateRangeConverter))]
public sealed class KryptonDateRange : IEquatable<KryptonDateRange>
{
    private KryptonDateRange(DateTime start, DateTime end, bool includesTime)
    {
        Start = start;
        End = end;
        IncludesTime = includesTime;
        InclusiveDayCount = (end.Date - start.Date).Days + 1;
    }

    /// <summary>Gets the first included instant.</summary>
    public DateTime Start { get; }

    /// <summary>Gets the last included instant.</summary>
    public DateTime End { get; }

    /// <summary>Gets a value indicating whether the endpoints carry a time of day.</summary>
    public bool IncludesTime { get; }

    /// <summary>Gets the number of calendar days from <see cref="Start"/> through <see cref="End"/>, including both.</summary>
    public int InclusiveDayCount { get; }

    /// <summary>
    /// Gets the exclusive upper bound for a date-only filter, or <see cref="End"/> when the range includes time.
    /// </summary>
    public DateTime ExclusiveUpperBound
    {
        get
        {
            if (IncludesTime)
            {
                return End;
            }

            if (End.Date >= DateTime.MaxValue.Date)
            {
                return DateTime.SpecifyKind(DateTime.MaxValue, DateTimeKind.Unspecified);
            }

            return DateTime.SpecifyKind(End.Date.AddDays(1), DateTimeKind.Unspecified);
        }
    }

    /// <summary>
    /// Creates a range when <paramref name="start"/> is not later than <paramref name="end"/>.
    /// </summary>
    /// <param name="start">Range start.</param>
    /// <param name="end">Range end.</param>
    /// <param name="includesTime"><see langword="false"/> stores each endpoint as unspecified midnight.</param>
    /// <param name="range">The range, or <see langword="null"/> when the end is earlier than the start.</param>
    /// <returns><see langword="true"/> when the range was created.</returns>
    public static bool TryCreate(DateTime start, DateTime end, bool includesTime, out KryptonDateRange? range)
    {
        DateTime normalizedStart = includesTime ? start : ToDateOnly(start);
        DateTime normalizedEnd = includesTime ? end : ToDateOnly(end);
        if (normalizedStart > normalizedEnd)
        {
            range = null;
            return false;
        }

        range = new KryptonDateRange(normalizedStart, normalizedEnd, includesTime);
        return true;
    }

    /// <summary>
    /// Creates a range.
    /// </summary>
    /// <param name="start">Range start.</param>
    /// <param name="end">Range end.</param>
    /// <param name="includesTime"><see langword="false"/> stores each endpoint as unspecified midnight.</param>
    /// <returns>The range.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The end is earlier than the start.</exception>
    public static KryptonDateRange Create(DateTime start, DateTime end, bool includesTime)
    {
        if (!TryCreate(start, end, includesTime, out KryptonDateRange? range))
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(end), @"The end of the range is earlier than the start.");
        }

        return range!;
    }

    /// <summary>
    /// Returns this range as whole calendar days at unspecified midnight.
    /// </summary>
    /// <returns>A date-only range covering the same calendar days.</returns>
    public KryptonDateRange ToDateOnly() => Create(Start, End, false);

    /// <summary>
    /// Returns this range with a start of day and an end of day.
    /// </summary>
    /// <returns>A date-time range. Each endpoint keeps the <see cref="DateTime.Kind"/> it already had.</returns>
    /// <remarks>The end value is the last tick of <see cref="End"/>'s calendar day.</remarks>
    public KryptonDateRange ToDateTime()
    {
        DateTime start = DateTime.SpecifyKind(Start.Date, Start.Kind);
        DateTime end = KryptonDateRangeEngine.EndOfDay(End, End.Kind);
        return Create(start, end, true);
    }

    /// <summary>
    /// Clamps a range into an inclusive window.
    /// </summary>
    /// <param name="range">Range to clamp.</param>
    /// <param name="minimum">Earliest permitted instant.</param>
    /// <param name="maximum">Latest permitted instant.</param>
    /// <param name="clamped">The clamped range, or <see langword="null"/> when the range misses the window.</param>
    /// <returns><see langword="false"/> when <paramref name="minimum"/> is after <paramref name="maximum"/> or the range does not overlap the window.</returns>
    public static bool TryClamp(KryptonDateRange range, DateTime minimum, DateTime maximum, out KryptonDateRange? clamped)
    {
        if (range == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(range));
        }

        return KryptonDateRangeEngine.TryClamp(range, minimum, maximum, out clamped);
    }

    /// <summary>
    /// Tests whether both endpoints lie inside an inclusive window.
    /// </summary>
    /// <param name="range">Range to test.</param>
    /// <param name="minimum">Earliest permitted instant.</param>
    /// <param name="maximum">Latest permitted instant.</param>
    /// <returns><see langword="true"/> when the whole range is inside the window.</returns>
    public static bool IsInsideBounds(KryptonDateRange range, DateTime minimum, DateTime maximum)
    {
        if (range == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(range));
        }

        return KryptonDateRangeEngine.IsInsideBounds(range, minimum, maximum);
    }

    /// <summary>
    /// Tests whether a range shares no instant with an inclusive window.
    /// </summary>
    /// <param name="range">Range to test.</param>
    /// <param name="minimum">Earliest permitted instant.</param>
    /// <param name="maximum">Latest permitted instant.</param>
    /// <returns><see langword="true"/> when the range is completely outside the window.</returns>
    public static bool IsEntirelyOutside(KryptonDateRange range, DateTime minimum, DateTime maximum)
    {
        if (range == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(range));
        }

        return KryptonDateRangeEngine.IsEntirelyOutside(range, minimum, maximum);
    }

    /// <summary>
    /// Keeps the time and <see cref="DateTime.Kind"/> of <paramref name="time"/> and the calendar date of <paramref name="date"/>.
    /// </summary>
    /// <param name="time">Source of the time of day and kind.</param>
    /// <param name="date">Source of the calendar date.</param>
    /// <returns>The combined value.</returns>
    public static DateTime ReplaceDate(DateTime time, DateTime date) =>
        new DateTime(date.Year, date.Month, date.Day, time.Hour, time.Minute, time.Second, time.Millisecond, time.Kind);

    /// <summary>
    /// Orders two values so the earlier one is the start.
    /// </summary>
    /// <param name="first">First value.</param>
    /// <param name="second">Second value.</param>
    /// <param name="includesTime"><see langword="false"/> compares and stores calendar dates only.</param>
    /// <param name="start">The earlier value.</param>
    /// <param name="end">The later value.</param>
    /// <remarks>
    /// Each value keeps the time it already carries. Ordering does not swap times independently of their dates.
    /// </remarks>
    public static void Order(DateTime first, DateTime second, bool includesTime, out DateTime start, out DateTime end)
    {
        if (!includesTime)
        {
            DateTime earlier = first.Date <= second.Date ? first : second;
            DateTime later = first.Date <= second.Date ? second : first;
            start = ToDateOnly(earlier);
            end = ToDateOnly(later);
            return;
        }

        if (first <= second)
        {
            start = first;
            end = second;
            return;
        }

        start = second;
        end = first;
    }

    /// <summary>
    /// Parses a closed-editor range. An empty string is an empty selection.
    /// </summary>
    /// <param name="text">Text such as the value produced by <see cref="ToDisplayString"/>.</param>
    /// <param name="includesTime"><see langword="true"/> when each side includes a time.</param>
    /// <param name="dateFormat">Date pattern. Empty uses the culture short date.</param>
    /// <param name="timeFormat">Time pattern. Empty uses the culture short time. Ignored when <paramref name="includesTime"/> is false.</param>
    /// <param name="provider">Format provider. Null uses the current culture.</param>
    /// <param name="range">The range, or <see langword="null"/> for an empty selection.</param>
    /// <returns><see langword="false"/> when the text is not a range or the end is earlier than the start.</returns>
    public static bool TryParse(string? text,
        bool includesTime,
        string? dateFormat,
        string? timeFormat,
        IFormatProvider? provider,
        out KryptonDateRange? range)
    {
        range = null;
        if (text == null)
        {
            return true;
        }

        string trimmed = text.Trim();
        if (trimmed.Length == 0)
        {
            return true;
        }

        IFormatProvider formatProvider = provider ?? CultureInfo.CurrentCulture;
        const string separator = " - ";
        int split = trimmed.IndexOf(separator, StringComparison.Ordinal);
        if (split < 0)
        {
            if (!TryParseEndpoint(trimmed, includesTime, dateFormat, timeFormat, formatProvider, out DateTime only))
            {
                return false;
            }

            return TryCreate(only, only, includesTime, out range);
        }

        string left = trimmed.Substring(0, split).Trim();
        string right = trimmed.Substring(split + separator.Length).Trim();
        if (!TryParseEndpoint(left, includesTime, dateFormat, timeFormat, formatProvider, out DateTime start)
            || !TryParseEndpoint(right, includesTime, dateFormat, timeFormat, formatProvider, out DateTime end))
        {
            return false;
        }

        return TryCreate(start, end, includesTime, out range);
    }

    /// <summary>
    /// Formats the range as <c>start - end</c>.
    /// </summary>
    /// <param name="dateFormat">Custom date format. Empty uses <c>d</c>.</param>
    /// <param name="timeFormat">Custom time format. Empty uses <c>t</c>. Ignored when <see cref="IncludesTime"/> is <see langword="false"/>.</param>
    /// <param name="provider">Format provider. <see langword="null"/> uses <see cref="CultureInfo.CurrentCulture"/>.</param>
    /// <returns>The display text.</returns>
    public string ToDisplayString(string? dateFormat, string? timeFormat, IFormatProvider? provider)
    {
        IFormatProvider formatProvider = provider ?? CultureInfo.CurrentCulture;
        string startText = FormatEndpoint(Start, dateFormat, timeFormat, formatProvider);
        string endText = FormatEndpoint(End, dateFormat, timeFormat, formatProvider);
        return startText + " - " + endText;
    }

    /// <inheritdoc />
    public bool Equals(KryptonDateRange? other)
    {
        if (other is null)
        {
            return false;
        }

        return IncludesTime == other.IncludesTime
               && Start == other.Start
               && End == other.End
               && Start.Kind == other.Start.Kind
               && End.Kind == other.End.Kind;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => Equals(obj as KryptonDateRange);

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            int hash = Start.GetHashCode();
            hash = (hash * 397) ^ End.GetHashCode();
            hash = (hash * 397) ^ IncludesTime.GetHashCode();
            hash = (hash * 397) ^ (int)Start.Kind;
            hash = (hash * 397) ^ (int)End.Kind;
            return hash;
        }
    }

    /// <summary>Compares two ranges by value.</summary>
    public static bool operator ==(KryptonDateRange? left, KryptonDateRange? right) =>
        left is null ? right is null : left.Equals(right);

    /// <summary>Compares two ranges by value.</summary>
    public static bool operator !=(KryptonDateRange? left, KryptonDateRange? right) => !(left == right);

    /// <inheritdoc />
    public override string ToString() => ToDisplayString(null, null, CultureInfo.InvariantCulture);

    private string FormatEndpoint(DateTime value, string? dateFormat, string? timeFormat, IFormatProvider provider)
    {
        string datePattern = string.IsNullOrEmpty(dateFormat) ? "d" : dateFormat!;
        if (!IncludesTime)
        {
            return value.ToString(datePattern, provider);
        }

        string timePattern = string.IsNullOrEmpty(timeFormat) ? "t" : timeFormat!;
        return value.ToString(datePattern, provider) + " " + value.ToString(timePattern, provider);
    }

    private static DateTime ToDateOnly(DateTime value) =>
        DateTime.SpecifyKind(value.Date, DateTimeKind.Unspecified);

    private static bool TryParseEndpoint(string text,
        bool includesTime,
        string? dateFormat,
        string? timeFormat,
        IFormatProvider provider,
        out DateTime result)
    {
        string datePattern = string.IsNullOrEmpty(dateFormat) ? "d" : dateFormat!;
        if (!includesTime)
        {
            if (DateTime.TryParseExact(text, datePattern, provider, DateTimeStyles.AllowWhiteSpaces, out result))
            {
                return true;
            }

            return DateTime.TryParse(text, provider, DateTimeStyles.AllowWhiteSpaces, out result);
        }

        string timePattern = string.IsNullOrEmpty(timeFormat) ? "t" : timeFormat!;
        string combined = datePattern + " " + timePattern;
        if (DateTime.TryParseExact(text, combined, provider, DateTimeStyles.AllowWhiteSpaces, out result))
        {
            return true;
        }

        return DateTime.TryParse(text, provider, DateTimeStyles.AllowWhiteSpaces, out result);
    }
}
