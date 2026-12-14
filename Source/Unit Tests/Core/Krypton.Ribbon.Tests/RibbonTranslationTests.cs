#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Globalization;
using Krypton.Ribbon;
using Krypton.Test.Common;

namespace Krypton.Ribbon.Tests;

/// <summary>
/// RibbonTranslations XML and JSON round-trip, plus auto-discovery of a sibling culture file.
/// </summary>
[TestFixture]
[Category("Unit")]
public class RibbonTranslationTests : KryptonTestFixture
{
    [Test]
    public void XmlJsonAndAutoDiscover_RestoreCaptions()
    {
        var previous = KryptonRibbon.AutoDiscoverTranslations;
        KryptonRibbon.AutoDiscoverTranslations = false;
        try
        {
            using var temp = new Krypton.Test.Common.TempDirectory();
            var fixture = NewRibbon();
            var xmlPath = Path.Combine(temp.Path, "RibbonTranslations.xml");
            var exportOptions = new RibbonTranslationOptions { IncludeDefaults = true };
            fixture.Ribbon.ExportTranslationsToXmlFile(xmlPath, exportOptions);
            Assert.That(File.Exists(xmlPath), Is.True, "XML export created a file");

            var xml = File.ReadAllText(xmlPath);
            Assert.That(xml, Does.Contain("KryptonRibbonTranslations"), "XML root is KryptonRibbonTranslations");
            Assert.That(xml, Does.Contain("TranslationId=\"home\""), "XML contains tab TranslationId");

            fixture.Tab.Text = "MUTATED";
            fixture.Group.TextLine1 = "MUTATED";
            fixture.Button.TextLine1 = "MUTATED";
            var importOptions = new RibbonTranslationOptions { ResetFirst = true };
            fixture.Ribbon.ImportTranslationsFromXmlFile(xmlPath, importOptions);
            Assert.That(fixture.Tab.Text, Is.EqualTo("Home"), "XML import restored tab Text");
            Assert.That(fixture.Group.TextLine1, Is.EqualTo("Clipboard"), "XML import restored group TextLine1");
            Assert.That(fixture.Button.TextLine1, Is.EqualTo("Paste"), "XML import restored button TextLine1");

            var jsonPath = Path.Combine(temp.Path, "RibbonTranslations.json");
            fixture.Ribbon.ExportTranslationsToJsonFile(jsonPath, exportOptions);
            fixture.Tab.Text = "JSON-MUTATED";
            fixture.Ribbon.ImportTranslationsFromJsonFile(jsonPath, importOptions);
            Assert.That(fixture.Tab.Text, Is.EqualTo("Home"), "JSON import restored tab Text");

            var coverage = fixture.Ribbon.AnalyzeTranslationsFromFile(xmlPath, exportOptions);
            Assert.That(coverage.Applied, Is.Not.Empty, "Analyze reports applied keys");

            var discoverDir = Path.Combine(temp.Path, "discover");
            Directory.CreateDirectory(discoverDir);
            var german = NewRibbon();
            german.Ribbon.RibbonTabs[0].Text = "Start";
            german.Ribbon.RibbonTabs[0].Groups[0].TextLine1 = "Zwischenablage";
            var germanPath = Path.Combine(discoverDir, "RibbonTranslations.de.xml");
            german.Ribbon.ExportTranslationsToXmlFile(germanPath, exportOptions);

            var probe = NewRibbon();
            probe.Ribbon.TranslationsSearchPath = discoverDir;
            var loaded = probe.Ribbon.TryAutoDiscoverTranslations(discoverDir, new CultureInfo("de"));
            Assert.That(loaded, Is.True, "Auto Discover found RibbonTranslations.de.xml");
            Assert.That(probe.Tab.Text, Is.EqualTo("Start"), "Auto Discover applied German tab caption");
            Assert.That(probe.Group.TextLine1, Is.EqualTo("Zwischenablage"), "Auto Discover applied German group caption");

            german.Ribbon.Dispose();
            probe.Ribbon.Dispose();
            fixture.Ribbon.Dispose();
        }
        finally
        {
            KryptonRibbon.AutoDiscoverTranslations = previous;
        }
    }

    private static RibbonFixture NewRibbon()
    {
        var ribbon = new KryptonRibbon
        {
            EnableAutoDiscoverTranslations = false,
            TranslationId = "demoRibbon"
        };
        var tab = new KryptonRibbonTab
        {
            Text = "Home",
            TranslationId = "home"
        };
        var group = new KryptonRibbonGroup
        {
            TextLine1 = "Clipboard",
            TranslationId = "clipboard"
        };
        var button = new KryptonRibbonGroupButton
        {
            TextLine1 = "Paste",
            TranslationId = "paste"
        };
        var triple = new KryptonRibbonGroupTriple();
        triple.Items!.Add(button);
        group.Items.Add(triple);
        tab.Groups.Add(group);
        ribbon.RibbonTabs.Add(tab);
        return new RibbonFixture(ribbon, tab, group, button);
    }

    private sealed class RibbonFixture
    {
        public RibbonFixture(KryptonRibbon ribbon, KryptonRibbonTab tab, KryptonRibbonGroup group, KryptonRibbonGroupButton button)
        {
            Ribbon = ribbon;
            Tab = tab;
            Group = group;
            Button = button;
        }

        public KryptonRibbon Ribbon { get; }

        public KryptonRibbonTab Tab { get; }

        public KryptonRibbonGroup Group { get; }

        public KryptonRibbonGroupButton Button { get; }
    }
}
