#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

using System.Globalization;
using Krypton.Translations;

namespace Krypton.Translations.Tests;

[TestFixture]
[Category("Unit")]
[NonParallelizable]
public class TranslationEngineTests
{
    private string _temp = null!;

    [SetUp]
    public void SetUp()
    {
        _temp = Path.Combine(Path.GetTempPath(), "krypton-translations-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_temp);
        KryptonTranslationManager.RootDirectory = _temp;
        KryptonTranslationManager.AutoDiscover = true;
    }

    [TearDown]
    public void TearDown()
    {
        foreach (ITranslationCatalog catalog in KryptonTranslationManager.GetCatalogs())
        {
            KryptonTranslationManager.UnregisterCatalog(catalog.Id);
        }

        KryptonTranslationManager.RootDirectory = null;
        if (Directory.Exists(_temp))
        {
            Directory.Delete(_temp, true);
        }
    }

    [Test]
    public void RegisterLoadSaveAndCulture_DoNotChangeThreadUiCulture()
    {
        CultureInfo previous = CultureInfo.CurrentUICulture;
        var catalog = new DictionaryTranslationCatalog("App.Sample", new Dictionary<string, string>
        {
            ["Greeting"] = "Hello",
            ["Farewell"] = "Goodbye"
        })
        {
            LegacyBaseName = "SampleTranslations"
        };
        KryptonTranslationManager.RegisterCatalog(catalog);

        string xml = Path.Combine(_temp, "App.Sample.de.xml");
        File.WriteAllText(xml,
            "<?xml version=\"1.0\" encoding=\"utf-8\"?>" +
            "<TranslationCatalog schemaVersion=\"1\" id=\"App.Sample\" culture=\"de\">" +
            "<Translation key=\"Greeting\" value=\"Hallo\" />" +
            "</TranslationCatalog>");

        Assert.That(KryptonTranslationManager.SetCulture("App.Sample", "de", _temp), Is.True);
        Assert.That(catalog.GetString("Greeting"), Is.EqualTo("Hallo"));
        Assert.That(catalog.GetString("Farewell"), Is.EqualTo("Goodbye"));
        Assert.That(CultureInfo.CurrentUICulture, Is.EqualTo(previous));

        string json = Path.Combine(_temp, "roundtrip.json");
        KryptonTranslationManager.SaveCatalog("App.Sample", json);
        catalog.Reset();
        KryptonTranslationManager.ImportCatalog("App.Sample", json);
        Assert.That(catalog.GetString("Greeting"), Is.EqualTo("Hallo"));
    }

    [Test]
    public void XmlAndJson_AreEquivalentAndRejectDtd()
    {
        var document = new TranslationDocument
        {
            CatalogId = "App.Sample",
            Culture = "fr"
        };
        document.Translations["Greeting"] = "Bonjour";

        string xmlPath = Path.Combine(_temp, "catalog.xml");
        string jsonPath = Path.Combine(_temp, "catalog.json");
        TranslationSerializer.SaveFile(xmlPath, document);
        TranslationSerializer.SaveFile(jsonPath, document);

        TranslationDocument xml = TranslationSerializer.LoadFile(xmlPath);
        TranslationDocument json = TranslationSerializer.LoadFile(jsonPath);
        Assert.That(xml.Translations["Greeting"], Is.EqualTo("Bonjour"));
        Assert.That(json.Translations["Greeting"], Is.EqualTo("Bonjour"));

        string dtdPath = Path.Combine(_temp, "dtd.xml");
        File.WriteAllText(dtdPath,
            "<!DOCTYPE foo [<!ENTITY xxe SYSTEM \"file:///c:/windows/win.ini\">]>" +
            "<TranslationCatalog schemaVersion=\"1\" id=\"App.Sample\" culture=\"en\">" +
            "<Translation key=\"Greeting\" value=\"&xxe;\" />" +
            "</TranslationCatalog>");
        Assert.That(() => TranslationSerializer.LoadFile(dtdPath), Throws.Exception);
    }

    [Test]
    public void MergeValidateAndPathTraversal()
    {
        var source = new TranslationDocument { CatalogId = "App.Sample", Culture = "en" };
        source.Translations["Greeting"] = "Hello";
        source.Translations["Farewell"] = "Goodbye";
        var existing = new TranslationDocument { CatalogId = "App.Sample", Culture = "de" };
        existing.Translations["Greeting"] = "Hallo";
        existing.Translations["Obsolete"] = "Alt";

        TranslationMergeResult preview = TranslationMerger.Merge(source, existing, new TranslationMergePolicy { PreviewOnly = true });
        Assert.That(preview.Added, Does.Contain("Farewell"));
        Assert.That(preview.Preserved, Does.Contain("Greeting"));
        Assert.That(preview.Removed, Does.Contain("Obsolete"));

        var catalog = new DictionaryTranslationCatalog("App.Sample", source.Translations);
        TranslationValidationResult validation = TranslationValidator.ValidateDocument(catalog, existing);
        Assert.That(validation.Issues.Exists(issue => issue.Key == "Farewell" && issue.Code == "key.missing"), Is.True);
        Assert.That(validation.Issues.Exists(issue => issue.Key == "Obsolete" && issue.Code == "key.obsolete"), Is.True);

        var store = new TranslationFileStore(_temp);
        Assert.That(() => store.ResolveSafePath("..\\secret.xml"), Throws.ArgumentException);
        Assert.That(() => TranslationIdentifier.ValidateCatalogId("bad id"), Throws.ArgumentException);
    }

    [Test]
    public void IndependentCatalogs_DoNotRequireEachOther()
    {
        var first = new DictionaryTranslationCatalog("Lib.One", new Dictionary<string, string> { ["A"] = "One" });
        var second = new DictionaryTranslationCatalog("Lib.Two", new Dictionary<string, string> { ["A"] = "Two" });
        KryptonTranslationManager.RegisterCatalog(first);
        KryptonTranslationManager.RegisterCatalog(second);

        first.SetString("A", "Uno");
        Assert.That(second.GetString("A"), Is.EqualTo("Two"));
        Assert.That(KryptonTranslationManager.GetString("Lib.One", "A"), Is.EqualTo("Uno"));
    }

    [Test]
    public void ConcurrentReadsAndWrites_StayConsistent()
    {
        var catalog = new DictionaryTranslationCatalog("App.Concurrent", new Dictionary<string, string>
        {
            ["Greeting"] = "Hello"
        });

        Exception? failure = null;
        var threads = new Thread[4];
        for (int i = 0; i < threads.Length; i++)
        {
            int index = i;
            threads[i] = new Thread(() =>
            {
                try
                {
                    for (int n = 0; n < 200; n++)
                    {
                        if ((index & 1) == 0)
                        {
                            catalog.SetString("Greeting", "Hello-" + n);
                        }

                        string value = catalog.GetString("Greeting");
                        Assert.That(value, Does.StartWith("Hello"));
                    }
                }
                catch (Exception ex)
                {
                    failure = ex;
                }
            });
            threads[i].Start();
        }

        for (int i = 0; i < threads.Length; i++)
        {
            threads[i].Join();
        }

        Assert.That(failure, Is.Null);
        Assert.That(catalog.GetString("Greeting"), Does.StartWith("Hello"));
    }
}
