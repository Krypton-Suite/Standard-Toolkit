#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Drawing;
using System.IO;
using Krypton.Test.Common;
using Krypton.Toolkit.Utilities;

namespace Krypton.Toolkit.Utilities.Tests;

[TestFixture]
[Apartment(ApartmentState.STA)]
[Category("Unit")]
public class KryptonFontComboBoxTests : KryptonTestFixture
{
    [Test]
    public void FreshControl_DoesNotSelectAFamily()
    {
        using var combo = new KryptonFontComboBox();

        Assert.That(combo.SelectedFontFamilyName, Is.Empty);
        Assert.That(combo.ShowFontPreview, Is.True);
        Assert.That(combo.FilterEnabled, Is.True);
        Assert.That(combo.ShowRecentFonts, Is.True);
        Assert.That(combo.ShowFavouriteFonts, Is.False);
        Assert.That(combo.CreateSelectedFont(), Is.Null);
    }

    [Test]
    public void SelectingAKnownName_RaisesOnce()
    {
        using var combo = new KryptonFontComboBox();
        combo.FontSource.SetFontNames(new[] { "Courier New", "Georgia" });
        var raised = 0;
        combo.SelectedFontFamilyChanged += (_, args) =>
        {
            raised++;
            Assert.That(args.FamilyName, Is.EqualTo("Georgia"));
            Assert.That(args.FontStyle, Is.EqualTo(FontStyle.Regular));
        };

        combo.SelectedFontFamilyName = "georgia";
        combo.SelectedFontFamilyName = "Georgia";

        Assert.That(raised, Is.EqualTo(1));
        Assert.That(combo.Text, Is.EqualTo("Georgia"));
    }

    [Test]
    public void UnknownName_IsKept()
    {
        using var combo = new KryptonFontComboBox();
        combo.FontSource.SetFontNames(new[] { "Consolas" });

        combo.SelectedFontFamilyName = "NotARealFamily";

        Assert.That(combo.SelectedFontFamilyName, Is.EqualTo("NotARealFamily"));
        Assert.That(combo.Text, Is.EqualTo("NotARealFamily"));
        Assert.That(combo.CreateSelectedFont(), Is.Null);
    }

    [Test]
    public void StyleChange_DoesNotChangeTheFamily()
    {
        using var combo = new KryptonFontComboBox();
        combo.FontSource.SetFontNames(new[] { "Tahoma" });
        combo.SelectedFontFamilyName = "Tahoma";
        combo.SelectedFontStyle = FontStyle.Italic;

        Assert.That(combo.SelectedFontFamilyName, Is.EqualTo("Tahoma"));
        Assert.That(combo.SelectedFontStyle, Is.EqualTo(FontStyle.Italic));
    }

    [Test]
    public void Disabled_StaysDisabled()
    {
        using var combo = new KryptonFontComboBox();
        combo.Enabled = false;

        Assert.That(combo.Enabled, Is.False);
    }

    [Test]
    public void Favourites_RejectASecondAdd()
    {
        using var combo = new KryptonFontComboBox();
        combo.FontSource.SetFontNames(new[] { "Verdana" });

        Assert.That(combo.AddFavourite("Verdana"), Is.True);
        Assert.That(combo.AddFavourite("Verdana"), Is.False);
        Assert.That(combo.RemoveFavourite("Verdana"), Is.True);
    }

    [Test]
    public void Dispose_CanRunTwice()
    {
        var combo = new KryptonFontComboBox();
        combo.Dispose();
        Assert.DoesNotThrow(() => combo.Dispose());
    }

    [Test]
    public void StyleCombo_DefaultsToRegular_AndRaisesOnce()
    {
        using var styles = new KryptonFontStyleComboBox();
        var raised = 0;
        styles.SelectedFontStyleChanged += (_, _) => raised++;

        Assert.That(styles.SelectedFontStyle, Is.EqualTo(FontStyle.Regular));
        styles.SelectedFontStyle = FontStyle.Bold;
        styles.SelectedFontStyle = FontStyle.Bold;

        Assert.That(raised, Is.EqualTo(1));
        Assert.That(styles.Text, Is.EqualTo("Bold"));
    }

    [Test]
    public void ListsPath_ReloadsRecentNames()
    {
        string path = Path.Combine(Path.GetTempPath(), "krypton-font-combo-" + Guid.NewGuid().ToString("N") + ".txt");
        try
        {
            using (var combo = new KryptonFontComboBox())
            {
                combo.FontSource.SetFontNames(new[] { "Georgia", "Verdana" });
                combo.ListsPath = path;
                combo.SelectedFontFamilyName = "Georgia";
            }

            using var again = new KryptonFontComboBox();
            again.FontSource.SetFontNames(new[] { "Georgia", "Verdana" });
            again.ListsPath = path;
            Assert.That(again.FontSource.RecentFontNames, Does.Contain("Georgia"));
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
    public void RadialFontList_MatchesTheFullCatalog()
    {
        var item = new KryptonRadialMenuFontListItem();
        using var source = new KryptonFontSelectionSource();
        Assert.That(item.FontFamilies, Is.EqualTo(source.FontNames.ToArray()));
    }
}
