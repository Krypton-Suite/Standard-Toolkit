#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

using System.Windows.Forms.Design;

namespace TestForm;

/// <summary>
/// Opens the Krypton date-timeline item collection editor (issue #4746).
/// </summary>
public partial class Bug4746DateTimelineCollectionEditorDemo : KryptonForm
{
    private readonly KryptonDateTimeline _timeline;

    public Bug4746DateTimelineCollectionEditorDemo()
    {
        InitializeComponent();
        _timeline = new KryptonDateTimeline();
        _timeline.Items.Add(new KryptonDateTimelineItem
        {
            Caption = "Design review",
            Details = "Krypton collection editor",
            Start = new DateTime(2026, 11, 2),
            Finish = new DateTime(2026, 11, 20)
        });
    }

    /// <summary>
    /// Opens the item collection editor for the sample date timeline.
    /// </summary>
    public void OpenCollectionEditor()
    {
        var editor = new KryptonDateTimelineItemCollectionEditor(typeof(KryptonDateTimelineItemCollection));
        var service = new EditorService(this);
        editor.EditValue(null, service, _timeline.Items);
        klblStatus.Text = service.StatusText;
    }

    private void kbtnOpen_Click(object sender, EventArgs e) => OpenCollectionEditor();

    private sealed class EditorService : IWindowsFormsEditorService, IServiceProvider
    {
        private readonly Bug4746DateTimelineCollectionEditorDemo _owner;

        public EditorService(Bug4746DateTimelineCollectionEditorDemo owner) => _owner = owner;

        public string StatusText { get; private set; } = @"Status: editor did not open.";

        public void CloseDropDown()
        {
        }

        public void DropDownControl(Control? control)
        {
        }

        public DialogResult ShowDialog(Form dialog)
        {
            var krypton = dialog is KryptonForm;
            StatusText = (krypton && !dialog.ShowInTaskbar ? @"PASS: " : @"FAIL: ") +
                         $@"{dialog.GetType().Name}, ShowInTaskbar = {dialog.ShowInTaskbar}.";
            return dialog.ShowDialog(_owner);
        }

        public object? GetService(Type serviceType) =>
            serviceType == typeof(IWindowsFormsEditorService) ? this : null;
    }
}
