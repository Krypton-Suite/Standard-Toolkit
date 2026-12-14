#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Reflection;
using Krypton.Navigator;
using Krypton.Toolkit;

namespace Krypton.Docking.Tests;

/// <summary>
/// Escape cancels a drag target, and the first solid match wins.
/// DragFeedback.Start is not called.
/// </summary>
[TestFixture]
[Category("Unit")]
public class DockingDragTargetTests
{
    private const BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    [Test]
    public void EscapeCancelsADrag_AndFindTargetUsesTheFirstMatch()
    {
        using var form = new Form
        {
            Text = "UnitTest-3858-DockingDragTargetHeuristics",
            ShowInTaskbar = false,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-32000, -32000),
            Size = new Size(400, 300)
        };
        form.Show();
        Application.DoEvents();

        var button = new KryptonButton
        {
            Text = "Drag target",
            Dock = DockStyle.Top,
            Height = 40
        };
        form.Controls.Add(button);
        Application.DoEvents();

        var root = button.ViewManager?.Root;
        Assert.That(root, Is.Not.Null, "KryptonButton view root is available");
        Assert.That(root!.OwningControl, Is.Not.Null, "View root OwningControl is set");

        var ctor = typeof(DragViewController).GetConstructor(new[] { typeof(ViewBase) });
        Assert.That(ctor, Is.Not.Null, "DragViewController(ViewBase) constructor is available");
        var controller = (DragViewController)ctor!.Invoke(new object[] { root });
        var dragQuitCount = 0;
        controller.DragQuit += (_, _) => dragQuitCount++;
        controller.DragStart += (_, e) => e.Cancel = false;

        var host = root.OwningControl!;
        controller.MouseDown(host, new Point(10, 10), MouseButtons.Left);
        var dragSize = SystemInformation.DragSize;
        controller.MouseMove(host, new Point(10 + dragSize.Width + 8, 10 + dragSize.Height + 8));
        Application.DoEvents();

        var escapeResult = controller.KeyUp(host, new KeyEventArgs(Keys.Escape));
        Assert.That(escapeResult, Is.False, "Escape KeyUp returns false after releasing capture (not ClientRectangle.Contains)");
        Assert.That(dragQuitCount, Is.EqualTo(1), "Escape during drag raises DragQuit once");

        var controller2 = (DragViewController)ctor.Invoke(new object[] { root });
        controller2.AllowDragging = false;
        controller2.MouseDown(host, new Point(5, 5), MouseButtons.Left);
        Assert.DoesNotThrow(() => controller2.LostFocus(host), "LostFocus while captured (not dragging) does not throw");

        var pages = new KryptonPageCollection();
        Assert.That(pages, Is.Not.Null, "KryptonPageCollection constructed");
        var pageCtor = typeof(PageDragEndData).GetConstructor(new[] { typeof(object), typeof(KryptonPageCollection) });
        Assert.That(pageCtor, Is.Not.Null, "PageDragEndData(object, KryptonPageCollection) constructor is available");
        var dragData = (PageDragEndData)pageCtor!.Invoke(new object[] { "unit-test-3858", pages });
        Assert.That(dragData, Is.Not.Null, "PageDragEndData constructed");

        var edgeRect = new Rectangle(100, 100, 200, 200);
        var cellRect = new Rectangle(150, 150, 80, 80);
        var overlap = new Point(160, 160);
        var edgeTarget = new TaggedDragTarget("edge", edgeRect, DragTargetHint.EdgeLeft);
        var cellTarget = new TaggedDragTarget("cell", cellRect, DragTargetHint.Transfer);
        Assert.That(edgeTarget, Is.Not.Null, "Edge UnitTest3858DragTarget constructed");
        Assert.That(cellTarget, Is.Not.Null, "Cell UnitTest3858DragTarget constructed");

        var targets = new DragTargetList { edgeTarget, cellTarget };
        Assert.That(targets, Has.Count.EqualTo(2), "DragTargetList contains two overlapping targets");

        using var solid = new ProbeSolid();
        Assert.That(solid, Is.Not.Null, "DragFeedbackSolid constructed");
        var dragTargets = typeof(DragFeedback).GetProperty("DragTargets", InstanceFlags);
        var pageData = typeof(DragFeedback).GetProperty("PageDragEndData", InstanceFlags);
        Assert.That(dragTargets, Is.Not.Null, "DragFeedback.DragTargets property is available");
        Assert.That(pageData, Is.Not.Null, "DragFeedback.PageDragEndData property is available");
        dragTargets!.GetSetMethod(nonPublic: true)!.Invoke(solid, new object[] { targets });
        pageData!.GetSetMethod(nonPublic: true)!.Invoke(solid, new object[] { dragData });

        var findTarget = typeof(DragFeedbackSolid).GetMethod("FindTarget", InstanceFlags);
        Assert.That(findTarget, Is.Not.Null, "DragFeedbackSolid.FindTarget is available");
        var matched = solid.Match(overlap, dragData);
        Assert.That(matched, Is.Not.Null, "DragFeedbackSolid.FindTarget returns a match for overlapping hot rects");
        Assert.That(((TaggedDragTarget)matched!).Tag, Is.EqualTo("edge"), "DragFeedbackSolid prefers first target (control-edge before nested cell)");

        var reversed = new DragTargetList { cellTarget, edgeTarget };
        dragTargets.GetSetMethod(nonPublic: true)!.Invoke(solid, new object[] { reversed });
        var matchedReversed = solid.Match(overlap, dragData);
        Assert.That(matchedReversed, Is.Not.Null, "DragFeedbackSolid.FindTarget returns a match for reversed list");
        Assert.That(((TaggedDragTarget)matchedReversed!).Tag, Is.EqualTo("cell"), "DragFeedbackSolid first-match follows list order (not last/nested)");

        var declaredFind = typeof(DragFeedbackDocking).GetMethod(
            "FindTarget",
            InstanceFlags | BindingFlags.DeclaredOnly);
        Assert.That(declaredFind, Is.Null, "DragFeedbackDocking no longer declares unused FindTarget");
        var feedback = typeof(DragFeedbackDocking).GetMethod("Feedback", new[] { typeof(Point), typeof(DragTarget) });
        Assert.That(feedback, Is.Not.Null, "DragFeedbackDocking.Feedback(Point, DragTarget) is present");

        using var docking = new DragFeedbackDocking(PaletteDragFeedback.Square);
        Assert.That(docking, Is.Not.Null, "DragFeedbackDocking constructs for Square feedback");

        form.Close();
    }

    private sealed class ProbeSolid : DragFeedbackSolid
    {
        public DragTarget? Match(Point point, PageDragEndData data) => FindTarget(point, data);
    }

    private sealed class TaggedDragTarget : DragTarget
    {
        public TaggedDragTarget(string tag, Rectangle rect, DragTargetHint hint)
            : base(rect, rect, rect, hint, KryptonPageFlags.All)
        {
            Tag = tag;
        }

        public string Tag { get; }

        public override bool PerformDrop(Point screenPt, PageDragEndData? dragEndData) => false;
    }
}
