#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Charting;

namespace Krypton.Charting.Tests;

[TestFixture]
[Category("Unit")]
public class TimelineItemTests
{
    [Test]
    public void FreshItem_HasEmptyText()
    {
        var item = new KryptonTimelineItem();

        Assert.That(item.StartText, Is.EqualTo(string.Empty));
        Assert.That(item.EndText, Is.EqualTo(string.Empty));
        Assert.That(item.ToString(), Is.EqualTo(nameof(KryptonTimelineItem)));
    }

    [Test]
    public void Collection_AddRemove_AndRejectsNull()
    {
        using var timeline = new KryptonTimeline();
        var first = new KryptonTimelineItem { StartText = "Start", EndText = "End" };
        var second = new KryptonTimelineItem { StartText = "Next" };

        Assert.That(timeline.Items, Is.Empty);

        timeline.Items.Add(first);
        timeline.Items.Insert(0, second);

        Assert.That(timeline.Items.Select(item => item.StartText), Is.EqualTo(["Next", "Start"]));
        Assert.That(first.ToString(), Is.EqualTo("Start"));

        timeline.Items.Remove(second);
        Assert.That(timeline.Items, Has.Count.EqualTo(1));
        Assert.Throws<ArgumentNullException>(() =>
        {
            timeline?.Items.Add(null!);
        });
    }

    [Test]
    public void NullText_BecomesEmpty()
    {
        var item = new KryptonTimelineItem
        {
            StartText = null!,
            EndText = null!
        };

        Assert.That(item.StartText, Is.EqualTo(string.Empty));
        Assert.That(item.EndText, Is.EqualTo(string.Empty));
    }
}
