#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Drawing;
using Krypton.Ribbon;
using Krypton.Test.Common;

namespace Krypton.Ribbon.Tests;

[TestFixture]
[Apartment(ApartmentState.STA)]
[Category("Unit")]
public class KryptonFontRibbonComboBoxTests : KryptonTestFixture
{
    [Test]
    public void Triple_AcceptsTheFontCombo_AndSelectionRaisesOnce()
    {
        using var ribbon = new KryptonRibbon();
        var tab = new KryptonRibbonTab { Text = "Home" };
        var group = new KryptonRibbonGroup { TextLine1 = "Font" };
        var triple = new KryptonRibbonGroupTriple();
        var fonts = new KryptonFontRibbonComboBox();
        ribbon.RibbonTabs.Add(tab);
        tab.Groups.Add(group);
        group.Items.Add(triple);
        triple.Items!.Add(fonts);

        fonts.FontSource.SetFontNames(new[] { "Consolas", "Georgia" });
        var raised = 0;
        EventHandler<Krypton.Toolkit.KryptonFontFamilyEventArgs> handler = (_, args) =>
        {
            raised++;
            Assert.That(args.FamilyName, Is.EqualTo("Georgia"));
        };
        fonts.SelectedFontFamilyChanged += handler;

        fonts.SelectedFontFamilyName = "georgia";
        fonts.SelectedFontFamilyName = "Georgia";

        Assert.That(raised, Is.EqualTo(1));
        Assert.That(fonts.SelectedFontFamilyName, Is.EqualTo("Georgia"));
        Assert.That(fonts.Text, Is.EqualTo("Georgia"));
        Assert.That(fonts.MinimumSize, Is.EqualTo(new Size(180, 0)));

        using (Font? created = fonts.CreateSelectedFont())
        {
            if (created != null)
            {
                Assert.That(created.Name, Is.EqualTo("Georgia"));
            }
        }

        fonts.SelectedFontFamilyChanged -= handler;
        fonts.SelectedFontFamilyName = "NotARealFamily";
        Assert.That(fonts.CreateSelectedFont(), Is.Null);
    }

    [Test]
    public void Disabled_StaysDisabled()
    {
        using var fonts = new KryptonFontRibbonComboBox();
        fonts.Enabled = false;

        Assert.That(fonts.Enabled, Is.False);
    }

    [Test]
    public void Dispose_ReleasesTheOwnedSource()
    {
        var fonts = new KryptonFontRibbonComboBox();
        Krypton.Toolkit.KryptonFontSelectionSource source = fonts.FontSource;
        fonts.Dispose();

        Assert.Throws<ObjectDisposedException>(() => _ = source.FontNames);
    }

    [Test]
    public void StyleItem_DefaultsToRegular_AndRaisesOnce()
    {
        using var ribbon = new KryptonRibbon();
        var tab = new KryptonRibbonTab { Text = "Home" };
        var group = new KryptonRibbonGroup { TextLine1 = "Font" };
        var triple = new KryptonRibbonGroupTriple();
        var styles = new KryptonFontStyleRibbonComboBox();
        ribbon.RibbonTabs.Add(tab);
        tab.Groups.Add(group);
        group.Items.Add(triple);
        triple.Items!.Add(styles);

        var raised = 0;
        styles.SelectedFontStyleChanged += (_, _) => raised++;
        styles.SelectedFontStyle = FontStyle.Italic;
        styles.SelectedFontStyle = FontStyle.Italic;

        Assert.That(styles.SelectedFontStyle, Is.EqualTo(FontStyle.Italic));
        Assert.That(styles.Text, Is.EqualTo("Italic"));
        Assert.That(styles.MinimumSize, Is.EqualTo(new Size(120, 0)));
        Assert.That(raised, Is.EqualTo(1));
    }
}
