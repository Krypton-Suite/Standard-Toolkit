#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Drawing;

namespace Krypton.Drawing.Tests;

[TestFixture]
[Category("Unit")]
public class ScreenColorPickerStringTests
{
    [Test]
    public void FreshStrings_AreDefault()
    {
        var strings = new KryptonScreenColorPickerStrings();

        Assert.That(strings.IsDefault, Is.True);
        Assert.That(strings.ToString(), Is.EqualTo(string.Empty));
        Assert.That(strings.OverlayTitle, Is.EqualTo("Screen colour picker"));
    }

    [Test]
    public void ChangingAString_MarksTheStorageModified()
    {
        var strings = new KryptonScreenColorPickerStrings
        {
            OverlayTitle = @"Pick"
        };

        Assert.That(strings.IsDefault, Is.False);
        Assert.That(strings.ToString(), Is.EqualTo("Modified"));
    }

    [Test]
    public void HexValueFormat_UsesTheFactoryPattern()
    {
        var strings = new KryptonScreenColorPickerStrings();

        Assert.That(strings.HexValueFormat, Is.EqualTo("#{0:X2}{1:X2}{2:X2}"));
        Assert.That(string.Format(strings.HexValueFormat, (byte)1, (byte)2, (byte)3), Is.EqualTo("#010203"));
    }
}
