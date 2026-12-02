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
/// Fixed dialog chrome becomes sizable, oversized windows clamp to the working area, and a long input prompt grows the client.
/// </summary>
[TestFixture]
[Category("Integration")]
public class DialogDpiLayoutTests
{
    private const BindingFlags StaticFlags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
    private const BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.NonPublic;

    [Test]
    public void ReleaseFixedChrome_AndClamp_KeepTheWindowInsideTheWorkingArea()
    {
        var layout = typeof(KryptonManager).Assembly.GetType("Krypton.Toolkit.KryptonDialogLayout", throwOnError: true);
        var release = layout!.GetMethod("ReleaseFixedChrome", StaticFlags);
        var clamp = layout.GetMethod("ClampToWorkingArea", StaticFlags);
        Assert.That(release, Is.Not.Null);
        Assert.That(clamp, Is.Not.Null);

        using (var fixedForm = new Form())
        {
            fixedForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            fixedForm.MaximumSize = new Size(400, 300);
            release!.Invoke(null, new object[] { fixedForm });
            Assert.That(fixedForm.FormBorderStyle, Is.EqualTo(FormBorderStyle.Sizable));
            Assert.That(fixedForm.MaximumSize.IsEmpty, Is.True);
        }

        using (var huge = new Form())
        {
            huge.StartPosition = FormStartPosition.Manual;
            huge.Location = new Point(40, 40);
            huge.ClientSize = new Size(8000, 6000);
            huge.Show();
            try
            {
                UiThread.Pump();
                var working = Screen.FromControl(huge).WorkingArea;
                clamp!.Invoke(null, new object?[] { huge, null, false });
                Assert.That(huge.Width, Is.LessThanOrEqualTo(working.Width));
                Assert.That(huge.Height, Is.LessThanOrEqualTo(working.Height));
                Assert.That(huge.Left, Is.GreaterThanOrEqualTo(working.Left));
                Assert.That(huge.Top, Is.GreaterThanOrEqualTo(working.Top));
            }
            finally
            {
                huge.Close();
            }
        }
    }

    [Test]
    public void LongInputPrompt_IsTaller_AndButtonsStayEvenlySpaced()
    {
        using var shortForm = ShowInput("Name");
        var longPrompt = string.Concat(Enumerable.Repeat("This prompt is long enough to wrap onto several lines. ", 12));
        using var longForm = ShowInput(longPrompt);
        try
        {
            var working = Screen.FromControl(longForm).WorkingArea;
            Assert.That(longForm.ClientSize.Height, Is.GreaterThan(shortForm.ClientSize.Height));
            Assert.That(longForm.Width, Is.LessThanOrEqualTo(working.Width));
            Assert.That(longForm.Height, Is.LessThanOrEqualTo(working.Height));

            var label = Field<Control>(longForm, "_labelPrompt");
            var labelWidth = Math.Max(1, label.ClientSize.Width);
            var needed = TextRenderer.MeasureText(
                label.Text,
                label.Font,
                new Size(labelWidth, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
            Assert.That(label.Height + 2, Is.GreaterThanOrEqualTo(needed.Height));

            var ok = Field<Control>(longForm, "_buttonOk");
            var cancel = Field<Control>(longForm, "_buttonCancel");
            var gap = cancel.Left - ok.Right;
            Assert.That(gap, Is.InRange(8, 12));
            Assert.That(Math.Abs(ok.Width - cancel.Width), Is.LessThanOrEqualTo(1));
        }
        finally
        {
            shortForm.Close();
            longForm.Close();
        }
    }

    private static VisualInputBoxForm ShowInput(string prompt)
    {
        var data = new KryptonInputBoxData
        {
            Caption = "Layout check",
            Prompt = prompt
        };
        var form = new VisualInputBoxForm(data)
        {
            StartPosition = FormStartPosition.Manual,
            Location = new Point(60, 60)
        };
        form.Show();
        UiThread.Pump();
        return form;
    }

    private static T Field<T>(object instance, string name)
    {
        var field = instance.GetType().GetField(name, InstanceFlags);
        Assert.That(field, Is.Not.Null, name);
        return (T)field!.GetValue(instance)!;
    }
}
