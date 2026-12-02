#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.ComponentModel;
using System.Xml;
using Krypton.Toolkit;
using Krypton.Toolkit.Utilities;

namespace Krypton.Toolkit.Tests;

[TestFixture]
[NUnit.Framework.Category("Unit")]
[NonParallelizable]
public class CustomTranslationsCoverageTests
{
    [Test]
    public void Coverage_MergeMissingKeepsTranslationsAndStrictImportThrows()
    {
        var previousDiscover = KryptonCustomStrings.AutoDiscoverCustomTranslations;
        KryptonCustomStrings.AutoDiscoverCustomTranslations = false;
        var probe = new CoverageProbeStrings();
        KryptonCustomStrings.UnregisterStringSet("Probe");
        KryptonCustomStrings.ResetValues();
        KryptonCustomStrings.RegisterStringSet("Probe", probe);
        KryptonCustomStrings.Set("Note", "Keep me");

        var temp = Path.Combine(Path.GetTempPath(), "krypton-custom-coverage-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temp);
        try
        {
            var xmlPath = Path.Combine(temp, "CustomTranslations.xml");
            KryptonCustomStrings.ExportToXmlFile(xmlPath, true);

            var doc = new XmlDocument();
            doc.Load(xmlPath);
            Assert.That(doc.DocumentElement!.GetAttribute("ToolkitVersion"), Is.Not.Empty);

            var greeting = doc.SelectSingleNode("/KryptonCustomTranslations/StringSets/StringSet[@Name='Probe']/Greeting");
            var farewell = doc.SelectSingleNode("/KryptonCustomTranslations/StringSets/StringSet[@Name='Probe']/Farewell") as XmlElement;
            Assert.That(greeting, Is.Not.Null);
            Assert.That(farewell, Is.Not.Null);

            greeting!.ParentNode!.RemoveChild(greeting);
            farewell!.SetAttribute("Value", "Adieu");
            var retired = doc.CreateElement("Retired");
            retired.SetAttribute("Value", "gone");
            farewell.ParentNode!.AppendChild(retired);
            doc.Save(xmlPath);

            var coverage = KryptonCustomStrings.AnalyzeTranslationsFromFile(xmlPath);
            Assert.That(coverage.MissingInFile, Does.Contain("StringSets.Probe.Greeting"));
            Assert.That(coverage.ExtraInFile, Does.Contain("StringSets.Probe.Retired"));
            Assert.That(coverage.Applied, Does.Contain("Values.Note"));

            var merged = KryptonCustomStrings.MergeMissingTranslationsToFile(xmlPath, true);
            Assert.That(merged.MissingInFile, Does.Not.Contain("StringSets.Probe.Greeting"));

            var after = new XmlDocument();
            after.Load(xmlPath);
            var greetingAfter = after.SelectSingleNode("/KryptonCustomTranslations/StringSets/StringSet[@Name='Probe']/Greeting") as XmlElement;
            var farewellAfter = after.SelectSingleNode("/KryptonCustomTranslations/StringSets/StringSet[@Name='Probe']/Farewell") as XmlElement;
            Assert.That(greetingAfter, Is.Not.Null);
            Assert.That(greetingAfter!.GetAttribute("Value"), Is.EqualTo("Hello"));
            Assert.That(farewellAfter, Is.Not.Null);
            Assert.That(farewellAfter!.GetAttribute("Value"), Is.EqualTo("Adieu"));

            var stale = Path.Combine(temp, "stale.xml");
            doc.Save(stale);
            Assert.That(
                () => KryptonCustomStrings.ImportFromXmlFile(stale, true, true),
                Throws.Exception);
        }
        finally
        {
            KryptonCustomStrings.UnregisterStringSet("Probe");
            KryptonCustomStrings.ResetValues();
            KryptonCustomStrings.AutoDiscoverCustomTranslations = previousDiscover;
            if (Directory.Exists(temp))
            {
                Directory.Delete(temp, true);
            }
        }
    }

    private sealed class CoverageProbeStrings : GlobalId, IKryptonCustomStringSet
    {
        public CoverageProbeStrings() => Reset();

        [Localizable(true)]
        [DefaultValue("Hello")]
        public string Greeting { get; set; } = "Hello";

        [Localizable(true)]
        [DefaultValue("Goodbye")]
        public string Farewell { get; set; } = "Goodbye";

        public bool IsDefault => Greeting == "Hello" && Farewell == "Goodbye";

        public void Reset()
        {
            Greeting = "Hello";
            Farewell = "Goodbye";
        }
    }
}
