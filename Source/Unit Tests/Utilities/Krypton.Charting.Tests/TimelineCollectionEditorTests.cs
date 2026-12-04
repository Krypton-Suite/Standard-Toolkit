#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.ComponentModel.Design;
using System.Windows.Forms.Design;
using Krypton.Charting;
using Krypton.Toolkit;

namespace Krypton.Charting.Tests;

/// <summary>
/// Issue #4746: timeline item collection editors host <c>VisualStandardCollectionForm</c>.
/// </summary>
[TestFixture]
[Category("Unit")]
public class TimelineCollectionEditorTests
{
    [Test]
    public void DateTimelineEditor_UsesKryptonCollectionForm()
    {
        using var timeline = new KryptonDateTimeline();
        timeline.Items.Add(new KryptonDateTimelineItem
        {
            Caption = "Design review",
            Start = new DateTime(2026, 11, 2),
            Finish = new DateTime(2026, 11, 20)
        });

        Probe(new KryptonDateTimelineItemCollectionEditor(typeof(KryptonDateTimelineItemCollection)), timeline.Items);
    }

    [Test]
    public void TimelineEditor_UsesKryptonCollectionForm()
    {
        using var timeline = new KryptonTimeline();
        timeline.Items.Add(new KryptonTimelineItem { StartText = "Start", EndText = "End" });

        Probe(new KryptonTimelineItemCollectionEditor(typeof(KryptonTimelineItemCollection)), timeline.Items);
    }

    private static void Probe(CollectionEditor editor, object collection)
    {
        var service = new EditorService();
        editor.EditValue(null, service, collection);

        Assert.That(service.Captured, Is.True, "EditValue did not show a dialog.");
        Assert.That(service.IsKryptonForm, Is.True);
        Assert.That(service.FormTypeName, Is.EqualTo("VisualStandardCollectionForm"));
        Assert.That(service.ShowInTaskbar, Is.False);
    }

    /// <summary>
    /// Records the dialog and returns Cancel so <see cref="CollectionEditor.EditValue"/> does not block.
    /// </summary>
    private sealed class EditorService : IWindowsFormsEditorService, IServiceProvider
    {
        public bool Captured { get; private set; }

        public bool IsKryptonForm { get; private set; }

        public string FormTypeName { get; private set; } = string.Empty;

        public bool ShowInTaskbar { get; private set; }

        public void CloseDropDown()
        {
        }

        public void DropDownControl(Control control)
        {
        }

        public DialogResult ShowDialog(Form dialog)
        {
            Captured = true;
            IsKryptonForm = dialog is KryptonForm;
            FormTypeName = dialog.GetType().Name;
            ShowInTaskbar = dialog.ShowInTaskbar;
            return DialogResult.Cancel;
        }

        public object? GetService(Type serviceType) =>
            serviceType == typeof(IWindowsFormsEditorService) ? this : null;
    }
}
