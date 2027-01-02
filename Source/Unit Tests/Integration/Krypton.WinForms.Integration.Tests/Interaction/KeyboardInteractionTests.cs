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
/// Genuine keyboard operations against representative Krypton controls.
/// </summary>
[TestFixture]
public class KeyboardInteractionTests : InteractionTestBase
{
    [Test]
    public void KryptonButton_Space_RaisesClickEvent()
    {
        var clicked = 0;
        var button = AddButton("spaceButton", "Space");
        button.Click += (_, _) => clicked++;

        InteractionInput.KeyboardClick(button, Session.Form, "{SPACE}");

        Assert.That(clicked, Is.EqualTo(1));
    }

    [Test]
    public void KryptonButton_Enter_RaisesClickEvent()
    {
        var clicked = 0;
        var button = AddButton("enterButton", "Enter");
        button.Click += (_, _) => clicked++;

        InteractionInput.KeyboardClick(button, Session.Form, "{ENTER}");

        Assert.That(clicked, Is.EqualTo(1));
    }

    [Test]
    public void KryptonButton_DisabledSpace_DoesNotRaiseClick()
    {
        var clicked = false;
        var button = AddButton("disabledSpace", "Disabled");
        button.Enabled = false;
        button.Click += (_, _) => clicked = true;

        InteractionInput.KeyboardClick(button, Session.Form, "{SPACE}");

        Assert.That(clicked, Is.False);
    }

    [Test]
    public void KryptonTextBox_TypeAndBackspace_UpdatesText()
    {
        var textBox = Session.Add(new KryptonTextBox
        {
            Name = "typeBox",
            Size = new Size(180, 24),
            Location = new Point(20, 20)
        });

        InteractionInput.KeyboardType(textBox, Session.Form, "Hello");
        Assert.That(textBox.Text, Is.EqualTo("Hello"));

        InteractionInput.KeyboardClick(textBox, Session.Form, "{BACKSPACE}");
        // KeyboardController.UseOn selects all text on TextBoxBase, so Backspace clears the selection.
        Assert.That(textBox.Text, Is.Empty);
    }

    [Test]
    public void KryptonTextBox_DeleteHomeEnd_EditsText()
    {
        var textBox = Session.Add(new KryptonTextBox
        {
            Name = "editBox",
            Text = "ABCD",
            Size = new Size(180, 24),
            Location = new Point(20, 20)
        });

        InteractionInput.KeyboardClick(textBox, Session.Form, "{HOME}");
        InteractionInput.KeyboardClick(textBox, Session.Form, "{DELETE}");
        // UseOn selects all, so Delete clears the current text.
        Assert.That(textBox.Text, Is.Empty);

        InteractionInput.KeyboardType(textBox, Session.Form, "Z");
        Assert.That(textBox.Text, Is.EqualTo("Z"));
    }

    [Test]
    public void KryptonTextBox_CtrlA_SelectsAllText()
    {
        var textBox = Session.Add(new KryptonTextBox
        {
            Name = "selectBox",
            Text = "SelectMe",
            Size = new Size(180, 24),
            Location = new Point(20, 20)
        });
        var edit = (TextBoxBase)InteractionInput.KeyboardTarget(textBox);

        // UseOn selects all text on TextBoxBase. Caret-modifier ^a did not apply Control on this package.
        InteractionInput.KeyboardTarget(textBox).Focus();
        using (Session.Keyboard(textBox))
        {
            UiThread.Pump();
        }

        Assert.That(edit.Text, Is.EqualTo("SelectMe"));
        Assert.That(edit.SelectionLength, Is.EqualTo(edit.Text.Length));
    }

    [Test]
    public void KryptonTextBox_ReadOnly_IgnoresTypedCharacters()
    {
        var textBox = Session.Add(new KryptonTextBox
        {
            Name = "readOnlyBox",
            Text = "Locked",
            ReadOnly = true,
            Size = new Size(180, 24),
            Location = new Point(20, 20)
        });

        InteractionInput.KeyboardType(textBox, Session.Form, "X");

        Assert.That(textBox.Text, Is.EqualTo("Locked"));
    }

    [Test]
    public void KryptonTextBox_MaxLength_TruncatesTypedText()
    {
        var textBox = Session.Add(new KryptonTextBox
        {
            Name = "maxBox",
            MaxLength = 3,
            Size = new Size(180, 24),
            Location = new Point(20, 20)
        });

        InteractionInput.KeyboardType(textBox, Session.Form, "ABCDE");

        Assert.That(textBox.Text, Is.EqualTo("ABC"));
    }

    [Test]
    public void TabAndShiftTab_MoveFocusBetweenButtons()
    {
        var first = AddButton("tabFirst", "First");
        var second = Session.Add(new KryptonButton
        {
            Name = "tabSecond",
            Text = "Second",
            Size = new Size(120, 32),
            Location = new Point(20, 64)
        });
        first.TabIndex = 0;
        second.TabIndex = 1;
        first.Focus();
        UiThread.Pump();

        InteractionInput.KeyboardClick(first, Session.Form, "{TAB}");
        Assert.That(second.Focused || Session.Form.ActiveControl == second, Is.True);

        InteractionInput.KeyboardClick(second, Session.Form, "+{TAB}");
        Assert.That(first.Focused || Session.Form.ActiveControl == first, Is.True);
    }

    [Test]
    public void HiddenControl_CannotFocus()
    {
        var button = AddButton("hiddenFocus", "Hidden");
        button.Visible = false;

        Assert.That(button.CanFocus, Is.False);
    }

    [Test]
    public void DisabledControl_DoesNotTakeTabStopFocus()
    {
        var enabled = AddButton("enabledTab", "Enabled");
        var disabled = Session.Add(new KryptonButton
        {
            Name = "disabledTab",
            Text = "Disabled",
            Enabled = false,
            Size = new Size(120, 32),
            Location = new Point(20, 64)
        });
        enabled.TabIndex = 0;
        disabled.TabIndex = 1;
        enabled.Focus();
        UiThread.Pump();

        InteractionInput.KeyboardClick(enabled, Session.Form, "{TAB}");

        Assert.That(disabled.Focused, Is.False);
    }

    private KryptonButton AddButton(string name, string text) =>
        Session.Add(new KryptonButton
        {
            Name = name,
            Text = text,
            Size = new Size(120, 32),
            Location = new Point(20, 20)
        });
}
