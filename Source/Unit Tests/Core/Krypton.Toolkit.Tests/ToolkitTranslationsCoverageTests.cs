#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Globalization;
using System.Xml;
using Krypton.Toolkit;

namespace Krypton.Toolkit.Tests;

[TestFixture]
[Category("Unit")]
[NonParallelizable]
public class ToolkitTranslationsCoverageTests
{
    [Test]
    public void Coverage_MergeMissingTolerantStrictAndAutoTranslate()
    {
        var previousDiscover = KryptonManager.AutoDiscoverTranslations;
        var previousAuto = KryptonStringTranslation.AutoTranslateMissingStrings;
        var previousTranslator = KryptonStringTranslation.Translator;
        KryptonManager.AutoDiscoverTranslations = false;

        var temp = Path.Combine(Path.GetTempPath(), "krypton-coverage-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temp);
        try
        {
            var xmlPath = Path.Combine(temp, "ToolkitTranslations.xml");
            KryptonManager.Strings.ExportToXmlFile(xmlPath, true);

            var doc = new XmlDocument();
            doc.Load(xmlPath);
            var ok = doc.SelectSingleNode("/KryptonTranslations/CommonStrings/General/OK");
            var cancel = doc.SelectSingleNode("/KryptonTranslations/CommonStrings/General/Cancel");
            Assert.That(ok, Is.Not.Null);
            Assert.That(cancel, Is.Not.Null);

            ok!.ParentNode!.RemoveChild(ok);
            ((XmlElement)cancel!).SetAttribute("Value", "Abbrechen");
            var retired = doc.CreateElement("RetiredCatalogKey");
            retired.SetAttribute("Value", "gone");
            doc.DocumentElement!.AppendChild(retired);
            doc.Save(xmlPath);

            var staleCopy = Path.Combine(temp, "ToolkitTranslations-stale.xml");
            File.Copy(xmlPath, staleCopy);

            var coverage = KryptonManager.AnalyzeTranslationsFromFile(xmlPath);
            Assert.That(coverage.MissingInFile, Does.Contain("CommonStrings.General.OK"));
            Assert.That(coverage.ExtraInFile, Does.Contain("RetiredCatalogKey"));

            var report = Path.Combine(temp, "coverage.csv");
            coverage.ExportReport(report);
            var csv = File.ReadAllText(report);
            Assert.That(csv, Does.Contain("Missing,CommonStrings,CommonStrings.General.OK"));

            var merged = KryptonManager.MergeMissingTranslationsToFile(xmlPath, true);
            Assert.That(merged.HasMissing, Is.False);

            var after = new XmlDocument();
            after.Load(xmlPath);
            var okAfter = after.SelectSingleNode("/KryptonTranslations/CommonStrings/General/OK");
            var cancelAfter = after.SelectSingleNode("/KryptonTranslations/CommonStrings/General/Cancel") as XmlElement;
            Assert.That(okAfter, Is.Not.Null);
            Assert.That(cancelAfter, Is.Not.Null);
            Assert.That(cancelAfter!.GetAttribute("Value"), Is.EqualTo("Abbrechen"));

            Assert.That(
                () => KryptonManager.Strings.ImportFromXmlFile(staleCopy, true, false, true, false),
                Throws.Nothing);
            Assert.That(
                () => KryptonManager.Strings.ImportFromXmlFile(staleCopy, true, false, true, true),
                Throws.Exception);

            var jsonPath = Path.Combine(temp, "ToolkitTranslations.json");
            KryptonManager.Strings.ExportToJsonFile(jsonPath, true);
            var jsonCoverage = KryptonManager.AnalyzeTranslationsFromFile(jsonPath);
            Assert.That(jsonCoverage.HasMissing, Is.False);

            var autoPath = Path.Combine(temp, "ToolkitTranslations-auto.xml");
            File.Copy(xmlPath, autoPath);
            var autoDoc = new XmlDocument();
            autoDoc.Load(autoPath);
            autoDoc.DocumentElement!.SetAttribute("Culture", "de-DE");
            var autoOk = autoDoc.SelectSingleNode("/KryptonTranslations/CommonStrings/General/OK") as XmlElement;
            Assert.That(autoOk, Is.Not.Null);
            var englishOk = autoOk!.GetAttribute("Value");
            autoOk.ParentNode!.RemoveChild(autoOk);
            autoDoc.Save(autoPath);

            KryptonStringTranslation.AutoTranslateMissingStrings = true;
            KryptonStringTranslation.Translator = new PrefixTranslator();
            KryptonManager.MergeMissingTranslationsToFile(autoPath, true);

            var autoAfter = new XmlDocument();
            autoAfter.Load(autoPath);
            var translatedOk = autoAfter.SelectSingleNode("/KryptonTranslations/CommonStrings/General/OK") as XmlElement;
            var keptCancel = autoAfter.SelectSingleNode("/KryptonTranslations/CommonStrings/General/Cancel") as XmlElement;
            Assert.That(translatedOk, Is.Not.Null);
            Assert.That(translatedOk!.GetAttribute("Value"), Is.EqualTo("DE:" + englishOk));
            Assert.That(keptCancel, Is.Not.Null);
            Assert.That(keptCancel!.GetAttribute("Value"), Is.EqualTo("Abbrechen"));
        }
        finally
        {
            KryptonStringTranslation.AutoTranslateMissingStrings = previousAuto;
            KryptonStringTranslation.Translator = previousTranslator;
            KryptonManager.AutoDiscoverTranslations = previousDiscover;
            KryptonManager.Strings.Reset();
            if (Directory.Exists(temp))
            {
                Directory.Delete(temp, true);
            }
        }
    }

    private sealed class PrefixTranslator : IKryptonStringTranslator
    {
        public string? Translate(string text, CultureInfo sourceCulture, CultureInfo targetCulture, string keyPath) =>
            "DE:" + text;
    }
}
