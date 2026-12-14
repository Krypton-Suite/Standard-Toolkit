#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms.Design;
using Krypton.Test.Common;
using Krypton.Toolkit;

namespace Krypton.Toolkit.Tests;

[TestFixture]
[Category("Unit")]
public class CollectionEditorTaskbarTests : KryptonTestFixture
{
    private const int WsExAppWindow = 0x00040000;

    [Test]
    public void EditorDialogs_StayOffTheTaskbar()
    {
        ProbeEditor();
        ProbeCheckButtonForm();
    }

    private static void ProbeEditor()
    {
        var editor = new KryptonDesignerButtonSpecAnyCollectionEditor();
        var service = new TaskbarEditorService();
        editor.EditValue(null, service, null);
        Assert.That(service.Captured, Is.True, "KryptonDesignerButtonSpecAnyCollectionEditor EditValue did not show a dialog.");
        Assert.That(service.ShowInTaskbar, Is.False);
        Assert.That(service.AppWindow, Is.False);
    }

    private static void ProbeCheckButtonForm()
    {
        var formType = typeof(KryptonManager).Assembly.GetType("Krypton.Toolkit.VisualCheckButtonCollectionForm", true);
        var form = (Form)Activator.CreateInstance(formType!, true)!;
        try
        {
            var exStyle = ReadExStyle(form.Handle);
            Assert.That(form.ShowInTaskbar, Is.False);
            Assert.That((exStyle & WsExAppWindow) != 0, Is.False);
        }
        finally
        {
            form.Dispose();
        }
    }

    private static int ReadExStyle(IntPtr handle)
    {
        const int gwlExStyle = -20;
        if (IntPtr.Size == 8)
        {
            return unchecked((int)GetWindowLongPtrW(handle, gwlExStyle).ToInt64());
        }

        return GetWindowLongW(handle, gwlExStyle);
    }

    [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
    private static extern int GetWindowLongW(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    private static extern IntPtr GetWindowLongPtrW(IntPtr hWnd, int nIndex);

    /// <summary>
    /// Same stand-in as the script: <see cref="ShowDialog"/> records styles and returns Cancel, so EditValue never blocks.
    /// </summary>
    private sealed class TaskbarEditorService : IWindowsFormsEditorService, IServiceProvider
    {
        public bool Captured { get; private set; }

        public bool ShowInTaskbar { get; private set; }

        public bool AppWindow { get; private set; }

        public void CloseDropDown()
        {
        }

        public void DropDownControl(Control control)
        {
        }

        public DialogResult ShowDialog(Form dialog)
        {
            var exStyle = ReadExStyle(dialog.Handle);
            Captured = true;
            ShowInTaskbar = dialog.ShowInTaskbar;
            AppWindow = (exStyle & WsExAppWindow) != 0;
            return DialogResult.Cancel;
        }

        public object? GetService(Type serviceType) =>
            serviceType == typeof(IWindowsFormsEditorService) ? this : null;
    }
}
