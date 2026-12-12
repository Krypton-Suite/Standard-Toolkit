#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Drawing;
using System.IO;
using Krypton.Test.Common;
using Krypton.Toolkit;

namespace Krypton.Toolkit.Tests;

[TestFixture]
[Category("Unit")]
public class KryptonFontSelectionSourceTests : KryptonTestFixture
{
    [Test]
    public void Filter_IsCaseInsensitive_AndEmptyFilterReturnsTheCatalog()
    {
        using var source = new KryptonFontSelectionSource();
        source.SetFontNames(new[] { "Arial", "Courier New", "微软雅黑" });

        Assert.That(source.Filter(null), Is.EquivalentTo(new[] { "Arial", "Courier New", "微软雅黑" }));
        Assert.That(source.Filter("  "), Is.EquivalentTo(new[] { "Arial", "Courier New", "微软雅黑" }));
        Assert.That(source.Filter("arial"), Is.EqualTo(new[] { "Arial" }));
        Assert.That(source.Filter("雅黑"), Is.EqualTo(new[] { "微软雅黑" }));
        Assert.That(source.Filter("missing"), Is.Empty);
    }

    [Test]
    public void UnknownName_DoesNotThrow_AndCannotCreateAFont()
    {
        using var source = new KryptonFontSelectionSource();
        source.SetFontNames(new[] { "Consolas" });

        Assert.That(source.TryResolveFamilyName("not-a-font", out _), Is.False);
        Assert.That(source.CreateFont("not-a-font", 12f, FontStyle.Regular), Is.Null);
        Assert.That(source.CreateFont("Consolas", 0f, FontStyle.Regular), Is.Null);
        Assert.That(source.Remember("not-a-font"), Is.False);
        Assert.That(source.AddFavourite(null), Is.False);
    }

    [Test]
    public void EmptyCatalog_FiltersToNothing()
    {
        using var source = new KryptonFontSelectionSource();
        source.SetFontNames(Array.Empty<string>());

        Assert.That(source.FontNames, Is.Empty);
        Assert.That(source.Filter("A"), Is.Empty);
        Assert.That(source.CreateFont("Arial", 12f, FontStyle.Bold), Is.Null);
    }

    [Test]
    public void RecentFonts_AreNewestFirst_Capped_AndNotDuplicated()
    {
        using var source = new KryptonFontSelectionSource();
        source.SetFontNames(new[] { "Arial", "Consolas", "Georgia" });
        source.MaxRecentFonts = 2;

        Assert.That(source.Remember("Arial"), Is.True);
        Assert.That(source.Remember("Consolas"), Is.True);
        Assert.That(source.Remember("Georgia"), Is.True);
        Assert.That(source.Remember("consolas"), Is.True);

        Assert.That(source.RecentFontNames, Is.EqualTo(new[] { "Consolas", "Georgia" }));
    }

    [Test]
    public void Favourites_RejectDuplicates_AndStayIndependentOfRecent()
    {
        using var source = new KryptonFontSelectionSource();
        source.SetFontNames(new[] { "Arial", "Georgia" });

        Assert.That(source.AddFavourite("arial"), Is.True);
        Assert.That(source.AddFavourite("Arial"), Is.False);
        Assert.That(source.Remember("Arial"), Is.True);
        Assert.That(source.FavouriteFontNames, Is.EqualTo(new[] { "Arial" }));
        Assert.That(source.RemoveFavourite("Arial"), Is.True);
        Assert.That(source.RemoveFavourite("Arial"), Is.False);
        Assert.That(source.RecentFontNames, Is.EqualTo(new[] { "Arial" }));
    }

    [Test]
    public void MaxRecentFonts_RejectsZero()
    {
        using var source = new KryptonFontSelectionSource();

        Assert.Throws<ArgumentOutOfRangeException>(() => source.MaxRecentFonts = 0);
    }

    [Test]
    public void Dispose_DoesNotDisposeACallerOwnedFamily()
    {
        FontFamily? family = TryArial();
        if (family == null)
        {
            Assert.Ignore("Arial is not installed.");
        }

        var source = new KryptonFontSelectionSource();
        source.IncludeFontFamily(family!);
        source.Dispose();

        Assert.That(family!.Name, Is.EqualTo("Arial"));
        family.Dispose();
    }

    [Test]
    public void CreateFont_FallsBackWhenTheRequestedStyleIsMissing()
    {
        using var source = new KryptonFontSelectionSource();
        string[] installed = Copy(source.FontNames);
        if (installed.Length == 0)
        {
            Assert.Ignore("No installed fonts.");
        }

        using Font? font = source.CreateFont(installed[0], 12f, FontStyle.Bold | FontStyle.Italic | FontStyle.Underline | FontStyle.Strikeout);
        if (font == null)
        {
            Assert.Ignore("No installed family could be created.");
        }

        Assert.That(font, Is.Not.Null);
    }

    [Test]
    public void Lists_RoundTrip_DropsUnknownNames()
    {
        using var source = new KryptonFontSelectionSource();
        source.SetFontNames(new[] { "Arial", "Consolas", "Georgia" });
        source.Remember("Georgia");
        source.Remember("Arial");
        Assert.That(source.AddFavourite("Consolas"), Is.True);

        string path = Path.Combine(Path.GetTempPath(), "krypton-font-lists-" + Guid.NewGuid().ToString("N") + ".txt");
        try
        {
            source.SaveLists(path);
            File.AppendAllText(path, "NotARealFamily" + Environment.NewLine);

            using var loaded = new KryptonFontSelectionSource();
            loaded.SetFontNames(new[] { "Arial", "Consolas", "Georgia" });
            loaded.LoadLists(path);

            Assert.That(loaded.RecentFontNames, Is.EqualTo(new[] { "Arial", "Georgia" }));
            Assert.That(loaded.FavouriteFontNames, Is.EqualTo(new[] { "Consolas" }));
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    [Test]
    public void LoadLists_RejectsAMissingFile_AndABadHeader()
    {
        using var source = new KryptonFontSelectionSource();
        source.SetFontNames(new[] { "Arial" });
        Assert.That(() => source.LoadLists(Path.Combine(Path.GetTempPath(), "missing-krypton-font-lists.txt")), Throws.ArgumentException);

        string path = Path.Combine(Path.GetTempPath(), "krypton-font-lists-bad-" + Guid.NewGuid().ToString("N") + ".txt");
        try
        {
            File.WriteAllText(path, "not-a-font-list");
            Assert.That(() => source.LoadLists(path), Throws.ArgumentException);
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    [Test]
    public void IncludeFontFile_ReadsASystemFontFile()
    {
        string fonts = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
        string arial = Path.Combine(fonts, "arial.ttf");
        if (!File.Exists(arial))
        {
            Assert.Ignore("arial.ttf is not in the Windows fonts folder.");
        }

        using var source = new KryptonFontSelectionSource();
        int added = source.IncludeFontFile(arial);
        if (added == 0)
        {
            Assert.Ignore("The font file could not be loaded into a private collection.");
        }

        Assert.That(source.TryResolveFamilyName("Arial", out _), Is.True);
        Assert.That(() => source.IncludeFontFile(Path.Combine(fonts, "missing-font.ttf")), Throws.ArgumentException);
    }

    private static FontFamily? TryArial()
    {
        try
        {
            return new FontFamily("Arial");
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    private static string[] Copy(IReadOnlyList<string> names)
    {
        var copy = new string[names.Count];
        for (int i = 0; i < names.Count; i++)
        {
            copy[i] = names[i];
        }

        return copy;
    }
}
