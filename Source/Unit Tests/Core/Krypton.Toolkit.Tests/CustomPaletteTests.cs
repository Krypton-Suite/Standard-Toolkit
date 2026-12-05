#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.IO;
using System.Reflection;
using Krypton.Test.Common;
using Krypton.Toolkit;

namespace Krypton.Toolkit.Tests;

[TestFixture]
[Category("Unit")]
public class CustomPaletteTests : KryptonTestFixture
{
    [Test]
    public void BasePaletteMode_UpdatesTheColourTable()
    {
        using var palette = new KryptonCustomPaletteBase();
        var blue = KryptonManager.GetPaletteForMode(PaletteMode.Microsoft365Blue);
        var silver = KryptonManager.GetPaletteForMode(PaletteMode.Office2010Silver);
        var office2010Blue = KryptonManager.GetPaletteForMode(PaletteMode.Office2010Blue);

        Assert.That(palette.BasePaletteMode, Is.EqualTo(PaletteMode.Microsoft365Blue));
        Assert.That(palette.ColorTable.ToolStripGradientBegin.ToArgb(), Is.EqualTo(blue.ColorTable.ToolStripGradientBegin.ToArgb()));

        palette.BasePaletteMode = PaletteMode.Office2010Silver;

        Assert.That(palette.BasePaletteMode, Is.EqualTo(PaletteMode.Office2010Silver));
        Assert.That(palette.BasePalette?.GetType(), Is.EqualTo(silver.GetType()));
        Assert.That(palette.ColorTable.ToolStripGradientBegin.ToArgb(), Is.EqualTo(silver.ColorTable.ToolStripGradientBegin.ToArgb()));
        Assert.That(palette.ColorTable.StatusStripGradientBegin.ToArgb(), Is.EqualTo(silver.ColorTable.StatusStripGradientBegin.ToArgb()));
        Assert.That(palette.ColorTable.ToolStripGradientBegin.ToArgb(), Is.Not.EqualTo(blue.ColorTable.ToolStripGradientBegin.ToArgb()));

        palette.ToolMenuStatus.StatusStrip.StatusStripGradientBegin = Color.Lime;
        Assert.That(palette.ColorTable.StatusStripGradientBegin.ToArgb(), Is.EqualTo(Color.Lime.ToArgb()));

        palette.ToolMenuStatus.StatusStrip.ResetStatusStripGradientBegin();
        Assert.That(palette.ColorTable.StatusStripGradientBegin.ToArgb(), Is.EqualTo(silver.ColorTable.StatusStripGradientBegin.ToArgb()));

        palette.BasePalette = office2010Blue;
        Assert.That(palette.BasePaletteMode, Is.EqualTo(PaletteMode.Office2010Blue));
        Assert.That(palette.ColorTable.ToolStripGradientBegin.ToArgb(), Is.EqualTo(office2010Blue.ColorTable.ToolStripGradientBegin.ToArgb()));

        using var other = new KryptonCustomPaletteBase();
        palette.BasePalette = other;
        Assert.That(palette.BasePaletteMode, Is.EqualTo(PaletteMode.Custom));
    }

    [Test]
    public void ExportImport_RoundTripsTheBasePaletteMode()
    {
        using var palette = new KryptonCustomPaletteBase();
        palette.BasePaletteMode = PaletteMode.Office2010Silver;
        var expected = palette.ColorTable.ToolStripGradientBegin;

        using var stream = new MemoryStream();
        palette.Export(stream, false, true);
        stream.Position = 0;

        using var restored = new KryptonCustomPaletteBase();
        restored.Import(stream, true);

        Assert.That(restored.BasePaletteMode, Is.EqualTo(PaletteMode.Office2010Silver));
        Assert.That(restored.ColorTable.ToolStripGradientBegin.ToArgb(), Is.EqualTo(expected.ToArgb()));
    }

    [Test]
    public void ShouldSerializeBasePalette_IsFalseForABuiltinAndTrueAfterACustomBase()
    {
        using var palette = new KryptonCustomPaletteBase();
        palette.BasePaletteMode = PaletteMode.Office2010Blue;
        Assert.That(ShouldSerialize(palette), Is.False);

        using var other = new KryptonCustomPaletteBase();
        palette.BasePalette = other;
        Assert.That(palette.BasePaletteMode, Is.EqualTo(PaletteMode.Custom));
        Assert.That(ShouldSerialize(palette), Is.True);
    }

    private static bool ShouldSerialize(KryptonCustomPaletteBase palette)
    {
        var method = typeof(KryptonCustomPaletteBase).GetMethod("ShouldSerializeBasePalette", BindingFlags.Instance | BindingFlags.NonPublic);
        return (bool)method!.Invoke(palette, null)!;
    }
}
