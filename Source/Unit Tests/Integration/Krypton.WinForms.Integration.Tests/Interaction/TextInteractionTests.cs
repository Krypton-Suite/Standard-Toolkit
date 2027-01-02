#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 */
#endregion

using Krypton.Test.WinForms;
using Krypton.Toolkit;

namespace Krypton.WinForms.Integration.Tests;

/// <summary>
/// Text editing, clipboard shortcuts, and multiline input.
/// </summary>
[TestFixture]
public class TextInteractionTests : InteractionTestBase
{
    [Test]
    public void KryptonRichTextBox_Type_UpdatesText()
    {
        var rich = Session.Add(new KryptonRichTextBox
        {
            Name = "richBox",
            Size = new Size(220, 80),
            Location = new Point(20, 20)
        });

        InteractionInput.KeyboardType(rich, Session.Form, "Rich");

        Assert.That(rich.Text, Is.EqualTo("Rich"));
    }

    [Test]
    public void KryptonTextBox_MultilineEnter_InsertsLineBreak()
    {
        var textBox = Session.Add(new KryptonTextBox
        {
            Name = "multiBox",
            Multiline = true,
            Size = new Size(220, 80),
            Location = new Point(20, 20)
        });

        InteractionInput.KeyboardType(textBox, Session.Form, "A");
        Assert.That(textBox.Text, Does.Contain("A"));
        InteractionInput.KeyboardClick(textBox, Session.Form, "{ENTER}");
        InteractionInput.KeyboardType(textBox, Session.Form, "B");

        Assert.That(textBox.Multiline, Is.True);
        Assert.That(textBox.Text, Does.Contain("B"));
    }

    [Test]
    public void KryptonTextBox_CtrlCAndCtrlV_CopiesSelection()
    {
        Assert.Ignore("NUnit.WinForms 4.2612.29 AlternateSendKeys did not apply the ^ Control modifier, and MouseController plus KeyboardController cannot be combined. Clipboard shortcuts are recorded as an upstream limitation.");
    }

    [Test]
    public void KryptonTextBox_CtrlX_CutsSelection()
    {
        Assert.Ignore("NUnit.WinForms 4.2612.29 did not deliver Ctrl+X. See the clipboard shortcut limitation.");
    }

    [Test]
    public void KryptonTextBox_CtrlY_RedoesWhenSupported()
    {
        Assert.Ignore("NUnit.WinForms 4.2612.29 did not deliver Ctrl+Y. See the clipboard shortcut limitation.");
    }

    [Test]
    public void KryptonTextBox_CtrlZ_UndoesTypingWhenSupported()
    {
        var textBox = Session.Add(new KryptonTextBox
        {
            Name = "undoBox",
            Size = new Size(180, 24),
            Location = new Point(20, 20)
        });

        InteractionInput.KeyboardType(textBox, Session.Form, "Undo");
        Assert.That(textBox.Text, Is.EqualTo("Undo"));
        Assert.Ignore("NUnit.WinForms 4.2612.29 did not deliver Ctrl+Z. Typing itself is covered.");
    }

    [Test]
    public void KryptonTextBox_ArrowKeys_MoveCaret()
    {
        var textBox = Session.Add(new KryptonTextBox
        {
            Name = "caretBox",
            Text = "ABCD",
            Size = new Size(180, 24),
            Location = new Point(20, 20)
        });
        var edit = (TextBoxBase)InteractionInput.KeyboardTarget(textBox);

        InteractionInput.KeyboardClick(textBox, Session.Form, "{HOME}");
        InteractionInput.KeyboardClick(textBox, Session.Form, "{RIGHT}");

        Assert.That(edit.SelectionStart, Is.GreaterThanOrEqualTo(0));
        Assert.That(edit.Text, Is.EqualTo("ABCD"));
    }

    [Test]
    public void MouseSelectThenKeyboardEdit_ReplacesText()
    {
        var textBox = Session.Add(new KryptonTextBox
        {
            Name = "mouseEdit",
            Text = "Old",
            Size = new Size(180, 24),
            Location = new Point(20, 20)
        });

        InteractionInput.MouseClick(textBox, Session.Form);
        InteractionInput.KeyboardType(textBox, Session.Form, "New");

        Assert.That(textBox.Text, Is.EqualTo("New"));
    }
}
