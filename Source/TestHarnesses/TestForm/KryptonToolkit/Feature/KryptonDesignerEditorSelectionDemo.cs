#region BSD License
/*
 * New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 * Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2027. All rights reserved.
 */
#endregion

namespace TestForm;

/// <summary>
/// Issue #4876: switch KryptonManager between Krypton and native WinForms design-time editors.
/// </summary>
public partial class KryptonDesignerEditorSelectionDemo : KryptonForm
{
    private readonly EditorSample _sample = new EditorSample();

    /// <summary>
    /// Initialize a new instance of the <see cref="KryptonDesignerEditorSelectionDemo"/> class.
    /// </summary>
    public KryptonDesignerEditorSelectionDemo()
    {
        InitializeComponent();
        kryptonManager.GlobalUseKryptonEditorStyle = DesignerEditorStyle.Krypton;
        kchkUseKryptonEditors.Checked = true;
        kpgSample.SelectedObject = _sample;
        UpdateModeLabel();
    }

    private void kchkUseKryptonEditors_CheckedChanged(object? sender, EventArgs e)
    {
        kryptonManager.GlobalUseKryptonEditorStyle = kchkUseKryptonEditors.Checked ? DesignerEditorStyle.Krypton : DesignerEditorStyle.Win32;
        kpgSample.SelectedObject = _sample;
        kpgSample.Refresh();
        UpdateModeLabel();
    }

    private void kbtnLightTheme_Click(object? sender, EventArgs e) =>
        kryptonManager.GlobalPaletteMode = PaletteMode.Microsoft365Blue;

    private void kbtnDarkTheme_Click(object? sender, EventArgs e) =>
        kryptonManager.GlobalPaletteMode = PaletteMode.Microsoft365BlackDarkMode;

    private void UpdateModeLabel()
    {
        klblMode.Text = KryptonManager.KryptonEditorStyle == DesignerEditorStyle.Krypton
            ? @"Editor mode: Krypton (default). Open Image, MultilineText, Lines, FolderPath, or Items."
            : @"Editor mode: native WinForms. Open the same properties to compare the stock dialogs.";
    }

    /// <summary>
    /// Sample object whose properties cover the switchable editor categories.
    /// </summary>
    private sealed class EditorSample
    {
        public EditorSample()
        {
            Items = new List<string> { @"Alpha", @"Beta" };
            Lines = new[] { @"First line", @"Second line" };
            MultilineText = "Line one\r\nLine two";
            FolderPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            ButtonSpecs = new ButtonSpecCollection<ButtonSpecAny>(this);
        }

        [Category(@"Sample")]
        [Description(@"Image picker. Krypton mode opens the Krypton resource dialog on .NET Framework.")]
        [Editor(typeof(KryptonDesignerImageEditor), typeof(System.Drawing.Design.UITypeEditor))]
        public Image? Image { get; set; }

        [Category(@"Sample")]
        [Description(@"Multiline text.")]
        [Editor(typeof(KryptonDesignerMultilineStringEditor), typeof(System.Drawing.Design.UITypeEditor))]
        public string MultilineText { get; set; }

        [Category(@"Sample")]
        [Description(@"String array edited as lines.")]
        [Editor(typeof(KryptonDesignerStringArrayEditor), typeof(System.Drawing.Design.UITypeEditor))]
        public string[] Lines { get; set; }

        [Category(@"Sample")]
        [Description(@"Folder path.")]
        [Editor(typeof(KryptonDesignerFolderNameEditor), typeof(System.Drawing.Design.UITypeEditor))]
        public string FolderPath { get; set; }

        [Category(@"Sample")]
        [Description(@"String list collection.")]
        [Editor(typeof(KryptonDesignerStringListCollectionEditor), typeof(System.Drawing.Design.UITypeEditor))]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public List<string> Items { get; }

        [Category(@"Sample")]
        [Description(@"ButtonSpec collection. Native mode opens the stock Collection Editor.")]
        [Editor(typeof(KryptonDesignerButtonSpecAnyCollectionEditor), typeof(System.Drawing.Design.UITypeEditor))]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ButtonSpecCollection<ButtonSpecAny> ButtonSpecs { get; }
    }
}
