#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Test.Common;
using Krypton.Themes;
using Krypton.Toolkit;

namespace Krypton.Toolkit.Tests;

[TestFixture]
[Category("Unit")]
public class ToolStripTextContrastTests : KryptonTestFixture
{
    [Test]
    public void EveryCatalogTheme_MeetsToolStripTextContrast()
    {
        _ = typeof(PaletteVisualStudio2022Dark).Assembly;
        KryptonThemeCatalog.DiscoverThemes();

        var minimum = CommonHelper.ReadableContrastRatio;
        foreach (PaletteMode mode in Enum.GetValues(typeof(PaletteMode)))
        {
            if (mode == PaletteMode.Global || mode == PaletteMode.Custom)
            {
                continue;
            }

            var palette = KryptonManager.GetPaletteForMode(mode);
            if (palette?.ColorTable == null)
            {
                Assert.Fail($"No ColorTable for {mode}");
                return;
            }

            var text = palette.ColorTable.ToolStripText;
            var back = palette.ColorTable.ToolStripGradientBegin;
            var ratio = CommonHelper.ColorContrastRatio(text, back);
            Assert.That(
                CommonHelper.HasReadableContrast(text, back),
                Is.True,
                $"{mode} ToolStripText={Format(text)} on Begin={Format(back)} contrast={ratio:0.00}:1");
        }

        var reported = new[]
        {
            PaletteMode.Office2010White,
            PaletteMode.Office2013White,
            PaletteMode.Office2007Black,
            PaletteMode.Office2010Black,
            PaletteMode.VisualStudio2010Render2010,
            PaletteMode.VisualStudio2010Render2013,
            PaletteMode.VisualStudio2010Render365
        };

        foreach (var mode in reported)
        {
            var palette = KryptonManager.GetPaletteForMode(mode);
            var ratio = CommonHelper.ColorContrastRatio(palette.ColorTable.ToolStripText, palette.ColorTable.ToolStripGradientBegin);
            Assert.That(ratio, Is.GreaterThanOrEqualTo(minimum), $"Reported theme {mode} remains at or above {minimum}:1 ({ratio:0.00}:1)");
        }

        var white = KryptonManager.GetPaletteForMode(PaletteMode.Office2010White);
        Assert.That(white.ColorTable.ToolStripText.R, Is.LessThan(200));

        var black = KryptonManager.GetPaletteForMode(PaletteMode.Office2007Black);
        Assert.That(CommonHelper.ColorRelativeLuminance(black.ColorTable.ToolStripText), Is.GreaterThan(0.5));
    }

    private static string Format(Color color) =>
        color.IsEmpty ? "(empty)" : $"#{color.R:X2}{color.G:X2}{color.B:X2}";
}
