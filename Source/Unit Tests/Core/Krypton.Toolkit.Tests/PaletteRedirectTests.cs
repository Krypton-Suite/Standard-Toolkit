#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.IO;
using Krypton.Test.Common;
using Krypton.Toolkit;

namespace Krypton.Toolkit.Tests;

[TestFixture]
[Category("Unit")]
public class PaletteRedirectTests : KryptonTestFixture
{
    [Test]
    public void Target_DirectReference_ReturnsThePaletteColour()
    {
        var blue = new PaletteOffice2007Blue();
        var redirect = new PaletteRedirect(blue);

        Assert.That(redirect.Target, Is.SameAs(blue));
        Assert.That(
            redirect.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Normal).ToArgb(),
            Is.EqualTo(blue.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Normal).ToArgb()));
    }

    [Test]
    public void Target_TwoLevelChain_ResolvesToTheBasePalette()
    {
        var blue = new PaletteOffice2007Blue();
        var inner = new PaletteRedirect(blue);
        var outer = new PaletteRedirect(inner);

        Assert.That(outer.Target, Is.SameAs(inner));
        Assert.That(
            outer.GetBackColor1(PaletteBackStyle.PanelClient, PaletteState.Normal).ToArgb(),
            Is.EqualTo(blue.GetBackColor1(PaletteBackStyle.PanelClient, PaletteState.Normal).ToArgb()));
    }

    [Test]
    public void Target_Null_IsStored_AndColourLookupThrows()
    {
        var redirect = new PaletteRedirect(null);

        Assert.That(redirect.Target, Is.Null);
        Assert.Throws<NullReferenceException>(() =>
            redirect.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Normal));
    }

    [Test]
    public void Target_CanBeReplaced()
    {
        var blue = new PaletteOffice2007Blue();
        var black = new PaletteOffice2007Black();
        var redirect = new PaletteRedirect(blue)
        {
            Target = black
        };

        Assert.That(redirect.Target, Is.SameAs(black));
        Assert.That(
            redirect.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Normal).ToArgb(),
            Is.EqualTo(black.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Normal).ToArgb()));
    }

    [Test]
    public void Target_SelfAssignment_IsStoredWithoutWalkingTheChain()
    {
        // The setter does not reject a self-target. Calling through it would recurse, so this test
        // only checks the stored reference.
        var redirect = new PaletteRedirect(new PaletteOffice2007Blue());
        redirect.Target = redirect;

        Assert.That(redirect.Target, Is.SameAs(redirect));
    }

    [Test]
    public void PaletteBack_IsDefault_UntilAColourIsAssigned()
    {
        var back = new PaletteBack(null, null);

        Assert.That(back.IsDefault, Is.True, "A fresh PaletteBack should look untouched.");

        back.Color1 = Color.Red;

        Assert.That(back.IsDefault, Is.False);
        Assert.That(back.Color1.ToArgb(), Is.EqualTo(Color.Red.ToArgb()));
    }

    [Test]
    public void ProgressBar_FactoryGreen_DoesNotSerializeColor1()
    {
        using var progress = new KryptonProgressBar();

        Assert.That(DesignerDefaultAudit.ShouldSerialize(progress.StateCommon.Back, "Color1"), Is.False);
    }

    [Test]
    public void CustomPalette_BasePaletteMode_RoundTripsThroughExport()
    {
        var palette = new KryptonCustomPaletteBase
        {
            BasePaletteMode = PaletteMode.Office2007Blue
        };

        using var stream = new MemoryStream();
        palette.Export(stream, ignoreDefaults: false, silent: true);
        Assert.That(stream.Length, Is.GreaterThan(0));

        stream.Position = 0;
        var imported = new KryptonCustomPaletteBase();
        imported.Import(stream, silent: true);

        Assert.That(imported.BasePaletteMode, Is.EqualTo(PaletteMode.Office2007Blue));
    }
}
