#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Test.Common;
using Krypton.Toolkit;

namespace Krypton.Toolkit.Tests;

[TestFixture]
[Category("Unit")]
public class ThemePreviewTests : KryptonTestFixture
{
    [Test]
    public void Preview_CreateAssignAndKthemexRoundTrip()
    {
        var palette = KryptonManager.GetPaletteForMode(PaletteMode.Microsoft365Blue);
        using (var preview = KryptonThemePreview.Create(palette, 64))
        {
            Assert.That(preview.Width, Is.EqualTo(64));
            Assert.That(preview.Height, Is.EqualTo(64));
        }

        using var custom = new KryptonCustomPaletteBase();
        custom.BasePaletteMode = PaletteMode.Microsoft365Blue;
        custom.SetPaletteName("3870-test");
        KryptonThemePreview.AssignGeneratedThumbnail(custom);
        Assert.That(custom.Thumbnail, Is.Not.Null);
        Assert.That(custom.Thumbnail!.Width, Is.EqualTo(64));
        Assert.That(custom.Thumbnail.Height, Is.EqualTo(64));

        var temp = Path.Combine(Path.GetTempPath(), "krypton-3870-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temp);
        try
        {
            var path = Path.Combine(temp, "preview.kthemex");
            custom.Export(path, true, true);
            using var imported = new KryptonCustomPaletteBase();
            imported.Import(path, true);
            Assert.That(imported.Thumbnail, Is.Not.Null);
            Assert.That(imported.Thumbnail!.Width, Is.EqualTo(64));
            Assert.That(imported.Thumbnail.Height, Is.EqualTo(64));
            using var icon = KryptonPaletteFile.CreateThemeIcon(imported.Thumbnail, 32);
            Assert.That(icon.Width, Is.EqualTo(32));
            Assert.That(icon.Height, Is.EqualTo(32));
        }
        finally
        {
            if (Directory.Exists(temp))
            {
                Directory.Delete(temp, true);
            }
        }

        var none = KryptonThemePreview.Resolve("Microsoft 365 - Blue", null, false);
        Assert.That(none, Is.Null);

        using var generated = KryptonThemePreview.Resolve("Microsoft 365 - Blue", null, true);
        Assert.That(generated, Is.Not.Null);
    }
}
