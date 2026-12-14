#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Reflection;
using Krypton.Test.WinForms;
using Krypton.Toolkit;

namespace Krypton.WinForms.Integration.Tests;

/// <summary>
/// Ports Scripts/UnitTests/UnitTest-ShowDialogFormChrome.ps1.
/// Skipped: TestForm.Bug4584KryptonFormShowDialogFlickerDemo host visibility. This project does not reference TestForm.
/// ShowDialog is closed from the Shown handler, the same completion path the script uses.
/// </summary>
[TestFixture]
[Category("Integration")]
public class ShowDialogFormChromeTests
{
    private const BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.NonPublic;

    [TestCase(FormBorderStyle.Sizable, "Sizable")]
    [TestCase(FormBorderStyle.FixedDialog, "FixedDialog")]
    public void BorderedForm_EnablesCustomChrome_BeforeShowDialog(FormBorderStyle borderStyle, string label)
    {
        using var form = new KryptonForm
        {
            FormBorderStyle = borderStyle,
            Text = "Early chrome " + label,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(40, 40),
            Size = new Size(360, 200),
            ShowInTaskbar = false
        };
        try
        {
            var handle = form.Handle;
            Assert.That(handle, Is.Not.EqualTo(IntPtr.Zero), label + " handle created");
            Assert.That(form.Visible, Is.False, label + " not visible before Show");
            Assert.That(ChromeEnabled(form), Is.True, label + " VisualForm custom chrome enabled before first paint");

            using var owner = new Form
            {
                StartPosition = FormStartPosition.Manual,
                Location = new Point(20, 20),
                Size = new Size(200, 120)
            };
            try
            {
                owner.Show();
                UiThread.Pump();
                form.Shown += (_, _) =>
                {
                    form.DialogResult = DialogResult.OK;
                    form.Close();
                };

                var result = form.ShowDialog(owner);
                Assert.That(result, Is.EqualTo(DialogResult.OK), label + " ShowDialog completed");
                Assert.That(ChromeEnabled(form), Is.True, label + " custom chrome still enabled after ShowDialog");
            }
            finally
            {
                if (!owner.IsDisposed)
                {
                    owner.Close();
                }
            }
        }
        finally
        {
            if (!form.IsDisposed)
            {
                form.Close();
            }
        }
    }

    private static bool ChromeEnabled(Form form)
    {
        var type = form.GetType();
        while (type != null && type.Name != "VisualForm")
        {
            type = type.BaseType;
        }

        Assert.That(type, Is.Not.Null, "VisualForm base type not found.");
        var field = type!.GetField("_useThemeFormChromeBorderWidth", InstanceFlags);
        Assert.That(field, Is.Not.Null, "_useThemeFormChromeBorderWidth field not found on VisualForm.");
        return (bool)field!.GetValue(form)!;
    }
}
