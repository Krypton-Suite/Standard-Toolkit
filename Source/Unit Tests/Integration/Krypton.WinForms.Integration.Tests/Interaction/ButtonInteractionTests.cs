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
/// Button activation through mouse, keyboard, command, and repeated input.
/// </summary>
[TestFixture]
public class ButtonInteractionTests : InteractionTestBase
{
    [Test]
    public void KryptonButton_Command_ExecutesOnKeyboardClick()
    {
        var executed = 0;
        using var command = new KryptonCommand();
        command.Execute += (_, _) => executed++;
        var button = Session.Add(new KryptonButton
        {
            Name = "commandButton",
            Text = "Command",
            KryptonCommand = command,
            Size = new Size(120, 32),
            Location = new Point(20, 20)
        });

        InteractionInput.KeyboardClick(button, Session.Form, "{SPACE}");

        Assert.That(executed, Is.EqualTo(1));
    }

    [Test]
    public void KryptonButton_MouseThenKeyboard_ActivatesAfterPointerFocus()
    {
        var clicked = 0;
        var button = Session.Add(new KryptonButton
        {
            Name = "comboActivate",
            Text = "Activate",
            Size = new Size(120, 32),
            Location = new Point(20, 20)
        });
        button.Click += (_, _) => clicked++;

        InteractionInput.MouseClick(button, Session.Form);
        InteractionInput.KeyboardClick(button, Session.Form, "{SPACE}");

        Assert.That(clicked, Is.GreaterThanOrEqualTo(1));
    }

    [Test]
    public void KryptonDropButton_KeyboardClick_RaisesClick()
    {
        var clicked = 0;
        var button = Session.Add(new KryptonDropButton
        {
            Name = "dropButton",
            Text = "Drop",
            Size = new Size(140, 32),
            Location = new Point(20, 20)
        });
        button.Click += (_, _) => clicked++;

        InteractionInput.KeyboardClick(button, Session.Form, "{SPACE}");

        Assert.That(clicked, Is.EqualTo(1));
    }
}
