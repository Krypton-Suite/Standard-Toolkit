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
/// Check box and radio button selection through keyboard and pointer events.
/// </summary>
[TestFixture]
public class SelectionInteractionTests : InteractionTestBase
{
    [Test]
    public void KryptonCheckBox_Space_TogglesChecked()
    {
        var check = Session.Add(new KryptonCheckBox
        {
            Name = "spaceCheck",
            Text = "Check",
            Size = new Size(140, 24),
            Location = new Point(20, 20)
        });

        InteractionInput.KeyboardClick(check, Session.Form, "{SPACE}");
        Assert.That(check.Checked, Is.True);

        InteractionInput.KeyboardClick(check, Session.Form, "{SPACE}");
        Assert.That(check.Checked, Is.False);
    }

    [Test]
    public void KryptonCheckBox_MouseClick_RaisesMouseDown()
    {
        var down = false;
        var check = Session.Add(new KryptonCheckBox
        {
            Name = "mouseCheck",
            Text = "Check",
            Size = new Size(140, 24),
            Location = new Point(20, 20)
        });
        check.MouseDown += (_, _) => down = true;

        InteractionInput.MouseClick(check, Session.Form);

        Assert.That(down, Is.True);
    }

    [Test]
    public void KryptonRadioButton_Space_SelectsAndClearsSibling()
    {
        var first = Session.Add(new KryptonRadioButton
        {
            Name = "radioOne",
            Text = "One",
            Size = new Size(140, 24),
            Location = new Point(20, 20)
        });
        var second = Session.Add(new KryptonRadioButton
        {
            Name = "radioTwo",
            Text = "Two",
            Size = new Size(140, 24),
            Location = new Point(20, 52)
        });

        InteractionInput.KeyboardClick(first, Session.Form, "{SPACE}");
        Assert.That(first.Checked, Is.True);

        InteractionInput.KeyboardClick(second, Session.Form, "{SPACE}");
        Assert.That(second.Checked, Is.True);
        Assert.That(first.Checked, Is.False);
    }

    [Test]
    public void KryptonRadioButton_MouseClick_RaisesMouseDown()
    {
        var down = false;
        var radio = Session.Add(new KryptonRadioButton
        {
            Name = "mouseRadio",
            Text = "Radio",
            Size = new Size(140, 24),
            Location = new Point(20, 20)
        });
        radio.MouseDown += (_, _) => down = true;

        InteractionInput.MouseClick(radio, Session.Form);

        Assert.That(down, Is.True);
    }
}
