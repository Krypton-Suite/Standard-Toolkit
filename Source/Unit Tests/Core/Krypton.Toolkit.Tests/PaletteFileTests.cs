#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Krypton.Shared;
using Krypton.Test.Common;
using Krypton.Toolkit;
using Krypton.Toolkit.Utilities;
using Microsoft.Win32;

namespace Krypton.Toolkit.Tests;

/// <summary>
/// Custom palette `.kthemex` and `.ktheme` round-trip, convert, and collection helpers.
/// Interactive PromptLegacyXmlUpgrade (silent: false) is not asserted.
/// HKCU association writes that are denied do not fail the process.
/// </summary>
[TestFixture]
[Category("Unit")]
public class PaletteFileTests : KryptonTestFixture
{
    [Test]
    public void FormatDetection_AndExtensionHelpers()
    {
        Assert.That(KryptonPaletteFile.FormatFromPath("theme.kthemex"), Is.EqualTo(KryptonPaletteFileFormat.Xml), "FormatFromPath(.kthemex) is Xml");
        Assert.That(KryptonPaletteFile.FormatFromPath("theme.ktheme"), Is.EqualTo(KryptonPaletteFileFormat.PaletteBinary), "FormatFromPath(.ktheme) is PaletteBinary");
        Assert.That(KryptonPaletteFile.FormatFromPath("theme.xml"), Is.EqualTo(KryptonPaletteFileFormat.Xml), "FormatFromPath(.xml) is Xml");
        Assert.That(KryptonPaletteFile.IsLegacyXmlExtension("theme.xml"), Is.True, "IsLegacyXmlExtension(.xml)");
        Assert.That(KryptonPaletteFile.IsLegacyXmlExtension("xml"), Is.True, "IsLegacyXmlExtension(xml)");
        Assert.That(KryptonPaletteFile.IsLegacyXmlExtension("theme.kthemex"), Is.False, "IsLegacyXmlExtension(.kthemex) is false");
        Assert.That(KryptonPaletteFile.PromptLegacyXmlUpgrade("theme.kthemex", silent: true), Is.EqualTo("theme.kthemex"), "PromptLegacyXmlUpgrade silent leaves .kthemex unchanged");

        var themeStrings = KryptonManager.Strings.MiscellaneousThemeStrings;
        Assert.That(themeStrings.LegacyXmlUpgradeTitle.Length, Is.GreaterThan(0), "LegacyXmlUpgradeTitle has a default");
        Assert.That(themeStrings.LegacyXmlUpgradeMessage, Does.Contain("{0}"), "LegacyXmlUpgradeMessage includes the file-name placeholder");
        Assert.That(KryptonPaletteFile.DialogFilter, Does.StartWith("Krypton theme files (*.kthemex)"), "Dialog filter lists .kthemex first");
        Assert.That(KryptonPaletteFile.IsPaletteExtension("theme.kthemex"), Is.True, "IsPaletteExtension(.kthemex)");
        Assert.That(KryptonPaletteFile.IsPaletteExtension(".ktheme"), Is.True, "IsPaletteExtension(.ktheme)");
        Assert.That(KryptonPaletteFile.IsPaletteExtension("theme.xml"), Is.False, "IsPaletteExtension(.xml) is false");
        Assert.That(KryptonPaletteFile.IsPaletteExtension("theme.kpal"), Is.False, "IsPaletteExtension(.kpal) is false");
        Assert.That(KryptonPaletteFile.IsPaletteExtension("theme.kpalx"), Is.False, "IsPaletteExtension(.kpalx) is false");
        Assert.That(KryptonPaletteFile.BinaryExtension, Is.EqualTo("ktheme"), "BinaryExtension is ktheme");
        Assert.That(KryptonPaletteFile.DialogFilter, Does.Not.Contain(".kpal"), "Dialog filter does not list .kpal");
        Assert.That(KryptonPaletteFile.DialogFilter, Does.Not.Contain("kpalx"), "Dialog filter does not list .kpalx");
        Assert.That(KryptonPaletteFile.XmlProgId, Is.EqualTo("kthemexfile"), "XmlProgId is kthemexfile");
        Assert.That(KryptonPaletteFile.BinaryProgId, Is.EqualTo("kthemefile"), "BinaryProgId is kthemefile");

        using var shellIcon = KryptonPaletteFile.CreateShellIcon(false);
        Assert.That(shellIcon, Is.Not.Null, "CreateShellIcon returns the Stable Kr tile");
    }

    [Test]
    public void EnsureShellAssociations_WritesHkcuProgIds()
    {
        try
        {
            KryptonPaletteFile.EnsureShellAssociations();
        }
        catch (Exception ex) when (IsAccessDenied(ex))
        {
            Assert.Ignore("HKCU shell association write was denied: " + ex.GetBaseException().Message);
        }

        string? kthemexProgId;
        string? kthemeProgId;
        string? iconPath;
        try
        {
            using var kthemexClass = Registry.CurrentUser.OpenSubKey(@"Software\Classes\.kthemex");
            using var kthemeClass = Registry.CurrentUser.OpenSubKey(@"Software\Classes\.ktheme");
            using var xmlIcon = Registry.CurrentUser.OpenSubKey(@"Software\Classes\kthemexfile\DefaultIcon");
            kthemexProgId = kthemexClass?.GetValue(null) as string;
            kthemeProgId = kthemeClass?.GetValue(null) as string;
            iconPath = xmlIcon?.GetValue(null) as string;
        }
        catch (Exception ex) when (IsAccessDenied(ex))
        {
            Assert.Ignore("HKCU shell association read was denied: " + ex.GetBaseException().Message);
            return;
        }

        if (string.IsNullOrEmpty(kthemexProgId) || string.IsNullOrEmpty(kthemeProgId))
        {
            Assert.Ignore("HKCU palette ProgIDs were not written. The key write may have been denied.");
        }

        Assert.That(kthemexProgId, Is.EqualTo("kthemexfile"), "HKCU .kthemex default ProgID is kthemexfile");
        Assert.That(kthemeProgId, Is.EqualTo("kthemefile"), "HKCU .ktheme default ProgID is kthemefile");
        Assert.That(string.IsNullOrWhiteSpace(iconPath), Is.False, "kthemexfile DefaultIcon is set");
    }

    [Test]
    public void ExportImport_RoundTripsLime_AcrossXmlKthemexAndKtheme()
    {
        using var temp = new TempDirectory();
        using var source = CreateMarked("2117-roundtrip", Color.Lime);
        source.Common.StateCommon.Border.CornerRounding = new PaletteCornerRounding(2f, 3f, 4f, 5f);
        source.Ribbon.RibbonGeneral.TabMarker = PaletteRibbonTabMarker.Pill;

        var xmlPath = Path.Combine(temp.Path, "roundtrip.xml");
        var kthemexPath = Path.Combine(temp.Path, "roundtrip.kthemex");
        var compressedPath = Path.Combine(temp.Path, "roundtrip-xml.ktheme");
        var binaryPath = Path.Combine(temp.Path, "roundtrip.ktheme");
        var fullPath = Path.Combine(temp.Path, "full-defaults.kthemex");

        source.Export(xmlPath, true, true, KryptonPaletteFileFormat.Xml);
        source.Export(kthemexPath, true, true);
        source.Export(compressedPath, true, true, KryptonPaletteFileFormat.PaletteCompressedXml);
        source.Export(binaryPath, true, true);
        source.Export(fullPath, false, true);

        Assert.That(File.Exists(xmlPath), Is.True, "XML export created a file");
        Assert.That(File.Exists(kthemexPath), Is.True, "Path-based .kthemex export created a file");
        Assert.That(File.Exists(compressedPath), Is.True, "Compressed-XML .ktheme export created a file");
        Assert.That(File.Exists(binaryPath), Is.True, "Path-based native .ktheme export created a file");
        Assert.That(File.Exists(fullPath), Is.True, "Export with ignoreDefaults false succeeds (PaletteCornerRounding persist)");

        var xmlLen = new FileInfo(xmlPath).Length;
        var kthemexLen = new FileInfo(kthemexPath).Length;
        var compressedLen = new FileInfo(compressedPath).Length;
        var binaryLen = new FileInfo(binaryPath).Length;
        Assert.That(xmlLen, Is.GreaterThan(0), "XML file is not empty");
        Assert.That(kthemexLen, Is.GreaterThan(0), ".kthemex file is not empty");
        Assert.That(compressedLen, Is.GreaterThan(0), "Compressed-XML .ktheme is not empty");
        Assert.That(binaryLen, Is.GreaterThan(0), "Native .ktheme is not empty");
        Assert.That(compressedLen, Is.LessThan(xmlLen), "Compressed-XML .ktheme is smaller than XML");
        Assert.That(Magic(binaryPath), Is.EqualTo("KPLT"), "Native .ktheme starts with KPLT");
        Assert.That(Magic(compressedPath), Is.EqualTo("KPLT"), "Compressed-XML .ktheme starts with KPLT");
        Assert.That(Magic(xmlPath), Is.Not.EqualTo("KPLT"), "XML export is not a KPLT container");
        Assert.That(Magic(kthemexPath), Is.Not.EqualTo("KPLT"), ".kthemex export is XML, not a KPLT container");

        using var fromXml = new KryptonCustomPaletteBase();
        using var fromKthemex = new KryptonCustomPaletteBase();
        using var fromCompressed = new KryptonCustomPaletteBase();
        using var fromBinary = new KryptonCustomPaletteBase();
        fromXml.Import(xmlPath, true);
        fromKthemex.Import(kthemexPath, true);
        fromCompressed.Import(compressedPath, true);
        fromBinary.Import(binaryPath, true);

        AssertLime(fromXml, "XML import restores StatusStripGradientBegin");
        AssertLime(fromKthemex, ".kthemex import restores StatusStripGradientBegin");
        AssertLime(fromCompressed, "Compressed-XML .ktheme import restores StatusStripGradientBegin");
        AssertLime(fromBinary, "Native .ktheme import restores StatusStripGradientBegin");
        Assert.That(fromBinary.GetPaletteName(), Is.EqualTo("2117-roundtrip"), "Native container restores the palette name");
        Assert.That(fromXml.GetPaletteName(), Is.EqualTo("2117-roundtrip"), "XML import restores the palette name");
        Assert.That(fromKthemex.GetPaletteName(), Is.EqualTo("2117-roundtrip"), ".kthemex restores the palette name");

        var corners = fromKthemex.Common.StateCommon.Border.CornerRounding;
        Assert.That(corners.TopLeft, Is.EqualTo(2f), ".kthemex restores PaletteCornerRounding");
        Assert.That(corners.TopRight, Is.EqualTo(3f));
        Assert.That(corners.BottomRight, Is.EqualTo(4f));
        Assert.That(corners.BottomLeft, Is.EqualTo(5f));
        Assert.That(fromKthemex.Ribbon.RibbonGeneral.TabMarker, Is.EqualTo(PaletteRibbonTabMarker.Pill), ".kthemex restores TabMarker");
        Assert.That(PaletteXmlVersion(xmlPath), Is.EqualTo(SharedStaticConstants.CURRENT_SUPPORTED_PALETTE_VERSION), "Fresh XML export uses the current schema version");
    }

    [Test]
    public void ConvertAndUpgrade_RoundTripLime()
    {
        using var temp = new TempDirectory();
        var xmlPath = ExportMarkedXml(temp.Path, "roundtrip.xml");
        var convertedKthemex = Path.Combine(temp.Path, "converted.kthemex");
        var convertedKtheme = Path.Combine(temp.Path, "converted.ktheme");

        var convertedPath = KryptonPaletteFile.Convert(xmlPath, convertedKthemex);
        KryptonPaletteFile.Convert(xmlPath, convertedKtheme, KryptonPaletteFileFormat.PaletteBinary);
        Assert.That(File.Exists(convertedPath), Is.True, "Convert XML → .kthemex created a file");
        Assert.That(Magic(convertedKthemex), Is.Not.EqualTo("KPLT"), "Convert XML → .kthemex writes XML");
        Assert.That(Magic(convertedKtheme), Is.EqualTo("KPLT"), "Convert XML → .ktheme writes a KPLT container");

        using (var fromConverted = new KryptonCustomPaletteBase())
        {
            fromConverted.Import(convertedKthemex, true);
            AssertLime(fromConverted, "Convert XML → .kthemex restores StatusStripGradientBegin");
            Assert.That(fromConverted.GetPaletteName(), Is.EqualTo("2117-roundtrip"), "Convert XML → .kthemex restores the palette name");
        }

        var legacyXml = Path.Combine(temp.Path, "legacy-upgrade.xml");
        File.Copy(xmlPath, legacyXml);
        var upgradedPath = KryptonPaletteFile.UpgradeXmlToKthemex(legacyXml);
        Assert.That(File.Exists(upgradedPath), Is.True, "UpgradeXmlToKthemex created a .kthemex beside the source");
        Assert.That(upgradedPath, Does.EndWith(".kthemex"), "UpgradeXmlToKthemex destination uses .kthemex");
        Assert.That(File.Exists(legacyXml), Is.True, "UpgradeXmlToKthemex leaves the source .xml in place");
        Assert.That(KryptonPaletteFile.PromptLegacyXmlUpgrade(legacyXml, silent: true), Is.EqualTo(legacyXml), "PromptLegacyXmlUpgrade silent returns the .xml path without rewriting");
        Assert.That(Magic(upgradedPath), Is.Not.EqualTo("KPLT"), "UpgradeXmlToKthemex writes XML, not a KPLT container");

        using (var fromUpgraded = new KryptonCustomPaletteBase())
        {
            fromUpgraded.Import(upgradedPath, true);
            AssertLime(fromUpgraded, "UpgradeXmlToKthemex restores StatusStripGradientBegin");
            Assert.That(fromUpgraded.GetPaletteName(), Is.EqualTo("2117-roundtrip"), "UpgradeXmlToKthemex restores the palette name");
        }
    }

    [Test]
    public void SchemaUpgrade_RaisesOldXml_AndRestoresLime()
    {
        using var temp = new TempDirectory();
        var xmlPath = ExportMarkedXml(temp.Path, "roundtrip.xml");
        var current = SharedStaticConstants.CURRENT_SUPPORTED_PALETTE_VERSION;
        var schema21Xml = WriteDowngraded(xmlPath, temp.Path, "schema-21.xml", current, 21);
        Assert.That(PaletteXmlVersion(schema21Xml), Is.EqualTo(21), "Downgraded test file reports schema 21");

        var schema21ImportThrew = false;
        try
        {
            using var direct = new KryptonCustomPaletteBase();
            direct.Import(schema21Xml, true);
        }
        catch (Exception ex)
        {
            schema21ImportThrew = ex.GetBaseException().Message.IndexOf("number is incompatible", StringComparison.Ordinal) >= 0;
        }

        Assert.That(schema21ImportThrew, Is.True, "Silent Import of schema 21 throws without upgrading");

        var schema21Kthemex = KryptonPaletteFile.UpgradeXmlToKthemex(schema21Xml);
        Assert.That(PaletteXmlVersion(schema21Kthemex), Is.EqualTo(current), "UpgradeXmlToKthemex raises schema 21 to the current version");
        using (var fromSchema21 = new KryptonCustomPaletteBase())
        {
            fromSchema21.Import(schema21Kthemex, true);
            AssertLime(fromSchema21, "UpgradeXmlToKthemex of schema 21 restores StatusStripGradientBegin");
            Assert.That(fromSchema21.GetPaletteName(), Is.EqualTo("2117-roundtrip"), "UpgradeXmlToKthemex of schema 21 restores the palette name");
        }

        using (var schema21Stream = new KryptonCustomPaletteBase())
        using (var stream = File.OpenRead(schema21Xml))
        {
            schema21Stream.ImportWithUpgrade(stream);
            AssertLime(schema21Stream, "ImportWithUpgrade of schema 21 XML restores StatusStripGradientBegin");
        }

        var schema20Xml = WriteDowngraded(xmlPath, temp.Path, "schema-20.xml", current, 20);
        var schema20Kthemex = KryptonPaletteFile.Convert(schema20Xml, Path.Combine(temp.Path, "schema-20.kthemex"));
        Assert.That(PaletteXmlVersion(schema20Kthemex), Is.EqualTo(current), "Convert raises schema 20 to the current version");
        using var fromSchema20 = new KryptonCustomPaletteBase();
        fromSchema20.Import(schema20Kthemex, true);
        AssertLime(fromSchema20, "Convert of schema 20 restores StatusStripGradientBegin");
    }

    [Test]
    public void DirectoryUpgrade_ConvertsNestedXml_AndRejectsAMissingFolder()
    {
        using var temp = new TempDirectory();
        var xmlPath = ExportMarkedXml(temp.Path, "roundtrip.xml");
        var bulkRoot = Path.Combine(temp.Path, "bulk-xml");
        var bulkNested = Path.Combine(bulkRoot, "nested");
        Directory.CreateDirectory(bulkNested);
        File.Copy(xmlPath, Path.Combine(bulkRoot, "root.xml"));
        File.Copy(xmlPath, Path.Combine(bulkNested, "child.xml"));
        File.WriteAllText(Path.Combine(bulkRoot, "not-a-palette.xml"), "<root>not a palette</root>");

        var bulk = KryptonPaletteFile.UpgradeXmlToKthemexFromDirectory(bulkRoot);
        Assert.That(bulk.ConvertedCount, Is.EqualTo(2), "UpgradeXmlToKthemexFromDirectory converts two palettes including nested");
        Assert.That(bulk.SkippedCount, Is.EqualTo(1), "UpgradeXmlToKthemexFromDirectory skips non-palette XML");
        Assert.That(bulk.ErrorCount, Is.EqualTo(0), "UpgradeXmlToKthemexFromDirectory has no errors for valid palettes");
        Assert.That(File.Exists(Path.Combine(bulkRoot, "root.kthemex")), Is.True, "Bulk convert wrote root.kthemex beside the source");
        Assert.That(File.Exists(Path.Combine(bulkNested, "child.kthemex")), Is.True, "Bulk convert wrote nested child.kthemex");
        Assert.That(File.Exists(Path.Combine(bulkRoot, "root.xml")), Is.True, "Bulk convert leaves source XML in place");

        var topOnly = KryptonPaletteFile.UpgradeXmlToKthemexFromDirectory(bulkRoot, searchSubdirectories: false);
        Assert.That(topOnly.ConvertedCount, Is.EqualTo(1), "UpgradeXmlToKthemexFromDirectory without subdirs converts only the top folder");
        Assert.That(topOnly.SkippedCount, Is.EqualTo(1), "Top-only bulk still skips non-palette XML");
        AssertMessageContains(
            () => KryptonPaletteFile.UpgradeXmlToKthemexFromDirectory(Path.Combine(temp.Path, "does-not-exist")),
            "does not exist",
            "UpgradeXmlToKthemexFromDirectory throws when the folder is missing");

        using var instanceBulk = new KryptonCustomPaletteBase();
        var instanceResult = instanceBulk.UpgradeXmlToKthemexFromDirectory(bulkRoot, searchSubdirectories: true, silent: true);
        Assert.That(instanceResult.ConvertedCount, Is.EqualTo(2), "KryptonCustomPaletteBase.UpgradeXmlToKthemexFromDirectory converts the folder");
    }

    [Test]
    public void UpgradeAndConvert_RejectInvalidPaths_AndInstanceHelpersImportLime()
    {
        using var temp = new TempDirectory();
        var xmlPath = ExportMarkedXml(temp.Path, "roundtrip.xml");
        var kthemexPath = Path.Combine(temp.Path, "roundtrip.kthemex");
        var binaryPath = Path.Combine(temp.Path, "roundtrip.ktheme");
        using (var source = CreateMarked("2117-roundtrip", Color.Lime))
        {
            source.Export(kthemexPath, true, true);
            source.Export(binaryPath, true, true);
        }

        var legacyXml = Path.Combine(temp.Path, "legacy-upgrade.xml");
        File.Copy(xmlPath, legacyXml, overwrite: true);
        AssertMessageContains(
            () => KryptonPaletteFile.UpgradeXmlToKthemex(kthemexPath),
            "legacy",
            "UpgradeXmlToKthemex rejects a .kthemex source");
        AssertMessageContains(
            () => KryptonPaletteFile.UpgradeXmlToKthemex(legacyXml, binaryPath),
            ".kthemex",
            "UpgradeXmlToKthemex rejects a non-.kthemex destination");

        var legacyInstance = Path.Combine(temp.Path, "legacy-upgrade-instance.xml");
        File.Copy(xmlPath, legacyInstance);
        using (var instanceUpgrade = new KryptonCustomPaletteBase())
        {
            var instancePath = instanceUpgrade.UpgradeXmlToKthemex(legacyInstance);
            Assert.That(File.Exists(instancePath), Is.True, "KryptonCustomPaletteBase.UpgradeXmlToKthemex created a .kthemex");
            AssertLime(instanceUpgrade, "KryptonCustomPaletteBase.UpgradeXmlToKthemex imports StatusStripGradientBegin");
            Assert.That(instanceUpgrade.GetPaletteName(), Is.EqualTo("2117-roundtrip"), "KryptonCustomPaletteBase.UpgradeXmlToKthemex imports the palette name");
        }

        var convertedInstance = Path.Combine(temp.Path, "converted-instance.kthemex");
        using (var instanceConvert = new KryptonCustomPaletteBase())
        {
            instanceConvert.ConvertFile(xmlPath, convertedInstance);
            Assert.That(File.Exists(convertedInstance), Is.True, "KryptonCustomPaletteBase.ConvertFile created a .kthemex");
            AssertLime(instanceConvert, "KryptonCustomPaletteBase.ConvertFile imports StatusStripGradientBegin");
        }

        AssertMessageContains(
            () => KryptonPaletteFile.Convert(Path.Combine(temp.Path, "theme.json"), Path.Combine(temp.Path, "converted.kthemex")),
            "JSON",
            "Convert rejects JSON as a palette format");
    }

    [Test]
    public void Collection_AddRemovePromote_AndThumbnails()
    {
        using var temp = new TempDirectory();
        using var packLime = CreateMarked("Pack-Lime", Color.Lime);
        using var packOrange = CreateMarked("Pack-Orange", Color.Orange);
        var palettes = new List<KryptonCustomPaletteBase> { packLime, packOrange };
        var collectionPath = Path.Combine(temp.Path, "themes.ktheme");
        var singlePath = Path.Combine(temp.Path, "roundtrip.ktheme");
        using (var single = CreateMarked("2117-roundtrip", Color.Lime))
        {
            single.Export(singlePath, true, true);
        }

        KryptonPaletteFile.ExportCollection(collectionPath, palettes, ignoreDefaults: true, collectionName: "2117-pack");
        Assert.That(Magic(collectionPath), Is.EqualTo("KPLT"), "Pack .ktheme starts with KPLT");
        Assert.That(KryptonPaletteFile.IsCollection(collectionPath), Is.True, "IsCollection is true for a multi-theme .ktheme");
        Assert.That(KryptonPaletteFile.IsCollection(singlePath), Is.False, "IsCollection is false for a single-theme .ktheme");
        var names = KryptonPaletteFile.GetThemeNames(collectionPath);
        Assert.That(names, Has.Length.EqualTo(2), "GetThemeNames returns two collection themes");
        Assert.That(names[0], Is.EqualTo("Pack-Lime"));
        Assert.That(names[1], Is.EqualTo("Pack-Orange"), "GetThemeNames preserves pack order");

        using (var fromPack = new KryptonCustomPaletteBase())
        {
            fromPack.Import(collectionPath, "Pack-Orange", true);
            Assert.That(fromPack.ColorTable.StatusStripGradientBegin.ToArgb(), Is.EqualTo(Color.Orange.ToArgb()), "Import named collection theme restores Pack-Orange");
            Assert.That(fromPack.GetPaletteName(), Is.EqualTo("Pack-Orange"), "Import named collection theme sets the palette name");
            AssertMessageContains(
                () => fromPack.Import(collectionPath, true),
                "multiple themes",
                "Import without a name throws for a multi-theme .ktheme");
        }

        AssertMessageContains(
            () => KryptonPaletteFile.ExportCollection(Path.Combine(temp.Path, "themes.kthemex"), palettes),
            ".ktheme",
            "ExportCollection rejects a .kthemex destination");
        Assert.That(KryptonPaletteFile.GetCollectionName(collectionPath), Is.EqualTo("2117-pack"), "GetCollectionName returns the collection header name");
        Assert.That(KryptonPaletteFile.GetCollectionName(singlePath), Is.EqualTo(string.Empty), "GetCollectionName is empty for a single-theme .ktheme");
        KryptonPaletteFile.SetCollectionName(collectionPath, "2117-pack-renamed");
        Assert.That(KryptonPaletteFile.GetCollectionName(collectionPath), Is.EqualTo("2117-pack-renamed"), "SetCollectionName rewrites the collection header name");
        KryptonPaletteFile.SetCollectionName(collectionPath, "2117-pack");

        using var violet = CreateMarked("Pack-Violet", Color.BlueViolet);
        var violetPath = Path.Combine(temp.Path, "Pack-Violet.kthemex");
        violet.Export(violetPath, true, true);
        var editCollection = Path.Combine(temp.Path, "edit.ktheme");
        File.Copy(collectionPath, editCollection);
        KryptonPaletteFile.AddToCollection(editCollection, violetPath);
        var afterAdd = KryptonPaletteFile.GetThemeNames(editCollection);
        Assert.That(afterAdd, Has.Length.EqualTo(3), "AddToCollection adds a .kthemex theme");
        Assert.That(afterAdd, Does.Contain("Pack-Violet"), "AddToCollection stores Pack-Violet");
        using (var fromAdded = new KryptonCustomPaletteBase())
        {
            fromAdded.Import(editCollection, "Pack-Violet", true);
            Assert.That(fromAdded.ColorTable.StatusStripGradientBegin.ToArgb(), Is.EqualTo(Color.BlueViolet.ToArgb()), "AddToCollection .kthemex payload is restored");
        }

        AssertMessageContains(
            () => KryptonPaletteFile.AddToCollection(editCollection, violetPath),
            "Duplicate",
            "AddToCollection throws on duplicate name unless replaceExisting");
        KryptonPaletteFile.AddToCollection(editCollection, violet, replaceExisting: true);
        Assert.That(KryptonPaletteFile.GetThemeNames(editCollection), Has.Length.EqualTo(3), "AddToCollection replaceExisting keeps count");
        KryptonPaletteFile.RemoveFromCollection(editCollection, "Pack-Violet");
        Assert.That(KryptonPaletteFile.GetThemeNames(editCollection), Has.Length.EqualTo(2), "RemoveFromCollection drops Pack-Violet");
        KryptonPaletteFile.RemoveFromCollection(editCollection, "Pack-Lime");
        AssertMessageContains(
            () => KryptonPaletteFile.RemoveFromCollection(editCollection, "Pack-Orange"),
            "cannot be empty",
            "RemoveFromCollection throws when removing the last theme");
        Assert.That(KryptonPaletteFile.GetThemeNames(editCollection), Has.Length.EqualTo(1), "The last theme remains in the collection");
        Assert.That(File.Exists(editCollection), Is.True, "RemoveFromCollection does not delete the collection file");

        var promotePath = Path.Combine(temp.Path, "promote.ktheme");
        File.Copy(singlePath, promotePath);
        Assert.That(KryptonPaletteFile.IsCollection(promotePath), Is.False, "Copied single-theme .ktheme is not a collection");
        KryptonPaletteFile.AddToCollection(promotePath, violetPath);
        Assert.That(KryptonPaletteFile.IsCollection(promotePath), Is.True, "AddToCollection promotes a single-theme .ktheme to a collection");
        Assert.That(KryptonPaletteFile.GetThemeNames(promotePath), Has.Length.EqualTo(2), "Promoted pack has the original theme plus the added .kthemex");

        var bogusXml = Path.Combine(temp.Path, "notes.xml");
        File.WriteAllText(bogusXml, "<root>not a palette</root>");
        AssertMessageContains(
            () => KryptonPaletteFile.AddToCollection(collectionPath, bogusXml),
            null,
            "AddToCollection rejects non-palette XML");
        Assert.That(KryptonPaletteFile.GetThemeNames(collectionPath), Has.Length.EqualTo(2), "Failed AddToCollection leaves the original pack unchanged");

        var emptyThumbs = KryptonPaletteFile.GetThemeThumbnails(collectionPath);
        try
        {
            Assert.That(emptyThumbs, Has.Length.EqualTo(2), "GetThemeThumbnails matches GetThemeNames length when no catalog is present");
            Assert.That(emptyThumbs[0], Is.Null);
            Assert.That(emptyThumbs[1], Is.Null, "GetThemeThumbnails is empty when palettes have no Thumbnail");
        }
        finally
        {
            DisposeImages(emptyThumbs);
        }

        using var thumb = new Bitmap(8, 8);
        thumb.SetPixel(0, 0, Color.Red);
        packLime.Thumbnail = thumb;
        var thumbCollection = Path.Combine(temp.Path, "thumbs.ktheme");
        KryptonPaletteFile.ExportCollection(thumbCollection, palettes, ignoreDefaults: true, collectionName: "2117-thumbs");
        Assert.That(Magic(thumbCollection), Is.EqualTo("KPLT"), "Thumbnail pack still starts with KPLT");
        var thumbNames = KryptonPaletteFile.GetThemeNames(thumbCollection);
        Assert.That(thumbNames[0], Is.EqualTo("Pack-Lime"));
        Assert.That(thumbNames[1], Is.EqualTo("Pack-Orange"), "Thumbnail pack GetThemeNames is unchanged");
        var packThumbs = KryptonPaletteFile.GetThemeThumbnails(thumbCollection);
        try
        {
            Assert.That(packThumbs, Has.Length.EqualTo(2), "GetThemeThumbnails returns two slots for a two-theme collection");
            Assert.That(packThumbs[0], Is.Not.Null);
            Assert.That(packThumbs[0]!.Width, Is.EqualTo(8), "Pack catalog returns the Pack-Lime thumbnail");
            Assert.That(packThumbs[1], Is.Null, "Pack catalog has no image for a theme without Thumbnail");
        }
        finally
        {
            DisposeImages(packThumbs);
        }

        using (var fromThumb = new KryptonCustomPaletteBase())
        {
            fromThumb.Import(thumbCollection, "Pack-Lime", true);
            Assert.That(fromThumb.Thumbnail, Is.Not.Null);
            Assert.That(fromThumb.Thumbnail!.Width, Is.EqualTo(8), "Imported collection theme restores Thumbnail from persist");
        }

        var xmlThumbPath = Path.Combine(temp.Path, "thumb.kthemex");
        packLime.Export(xmlThumbPath, true, true);
        using (var fromXmlThumb = new KryptonCustomPaletteBase())
        {
            fromXmlThumb.Import(xmlThumbPath, true);
            Assert.That(fromXmlThumb.Thumbnail, Is.Not.Null);
            Assert.That(fromXmlThumb.Thumbnail!.Width, Is.EqualTo(8), ".kthemex import restores Thumbnail");
        }

        var iconSize = new Size(32, 32);
        using (var badgeIcon = KryptonPaletteFile.CreateThemeIcon(null, iconSize))
        using (var overlayIcon = KryptonPaletteFile.CreateThemeIcon(thumb, iconSize))
        {
            Assert.That(badgeIcon.Width, Is.EqualTo(32));
            Assert.That(badgeIcon.Height, Is.EqualTo(32), "CreateThemeIcon without thumbnail is 32x32");
            Assert.That(overlayIcon.Width, Is.EqualTo(32));
            Assert.That(overlayIcon.Height, Is.EqualTo(32), "CreateThemeIcon with thumbnail is 32x32");

            using var imageList = new ImageList
            {
                ColorDepth = ColorDepth.Depth32Bit,
                ImageSize = iconSize
            };
            var listCopy = new Bitmap(badgeIcon);
            imageList.Images.Add(listCopy);
            _ = imageList.Handle;
            listCopy.Dispose();
            Assert.That(imageList.Images.Count, Is.EqualTo(1), "ImageList keeps the theme icon after the source bitmap is disposed");
        }

        var xmlText = File.ReadAllText(xmlThumbPath);
        Assert.That(xmlText, Does.Contain("Thumbnail"), ".kthemex stores the Thumbnail property");
        Assert.That(xmlText, Does.Contain("<![CDATA["), ".kthemex encodes thumbnail images as base64 CDATA");
    }

    [Test]
    public void DirectoryCollection_AndFromDirectory_PreserveSlashPaths()
    {
        using var temp = new TempDirectory();
        var treeRoot = Path.Combine(temp.Path, "Palettes");
        var officeDir = Path.Combine(treeRoot, "Office Themes", "2013");
        var otherDir = Path.Combine(treeRoot, "Other");
        Directory.CreateDirectory(officeDir);
        Directory.CreateDirectory(otherDir);

        using (var access = CreateMarked("Access 2013", Color.Lime))
        {
            access.Export(Path.Combine(officeDir, "Access 2013.xml"), true, true);
        }

        using (var hazel = CreateMarked("Hazel", Color.Orange))
        {
            hazel.Export(Path.Combine(otherDir, "Hazel.xml"), true, true);
        }

        var dirCollection = Path.Combine(temp.Path, "palettes.ktheme");
        KryptonPaletteFile.ExportCollectionFromDirectory(dirCollection, treeRoot);
        Assert.That(KryptonPaletteFile.IsCollection(dirCollection), Is.True, "A multi-file directory archive is a collection");
        Assert.That(KryptonPaletteFile.TryGetContainerVersion(dirCollection, out var archiveVersion), Is.True, "A directory archive is a KPLT container");
        Assert.That(archiveVersion, Is.EqualTo(KryptonPaletteFile.DirectoryArchiveVersion), "ExportCollectionFromDirectory writes container version 2");
        Assert.That(KryptonPaletteFile.GetCollectionName(dirCollection), Is.EqualTo("Palettes"), "A multi-file archive collection name is the folder name");
        Assert.That(KryptonPaletteFile.IsCollectionThemePath("Office Themes/2013/Access 2013"), Is.True, "IsCollectionThemePath is true for a / path");
        var dirNames = KryptonPaletteFile.GetThemeNames(dirCollection);
        Assert.That(dirNames, Does.Contain("Office Themes/2013/Access 2013"), "Directory pack names include Office Themes/2013/Access 2013");
        Assert.That(dirNames, Does.Contain("Other/Hazel"), "Directory pack names include Other/Hazel");

        var folderNames = KryptonPaletteFile.GetThemeNames(treeRoot);
        Assert.That(folderNames, Is.EqualTo(dirNames), "GetThemeNames on the source folder matches the packed .ktheme");
        Assert.That(KryptonPaletteFile.IsCollection(treeRoot), Is.True, "A folder with more than one theme is a collection");
        Assert.That(KryptonPaletteFile.GetCollectionName(treeRoot), Is.EqualTo("Palettes"), "A multi-theme folder's collection name is the folder name");
        var folderThumbs = KryptonPaletteFile.GetThemeThumbnails(treeRoot);
        try
        {
            Assert.That(folderThumbs, Has.Length.EqualTo(folderNames.Length), "GetThemeThumbnails returns one image per folder theme");
        }
        finally
        {
            for (var i = 0; i < folderThumbs.Length; i++)
            {
                folderThumbs[i]?.Dispose();
            }
        }

        using (var fromFolder = new KryptonCustomPaletteBase())
        {
            fromFolder.Import(treeRoot, "Office Themes/2013/Access 2013", true);
            AssertLime(fromFolder, "Import of the folder plus the Access path restores the lime marker");
        }

        AssertMessageContains(
            () =>
            {
                using var many = new KryptonCustomPaletteBase();
                many.Import(treeRoot, true);
            },
            "multiple themes",
            "Import of a multi-theme folder without a name throws");

        var singleRoot = Path.Combine(temp.Path, "Single");
        Directory.CreateDirectory(singleRoot);
        File.Copy(Path.Combine(otherDir, "Hazel.xml"), Path.Combine(singleRoot, "Hazel.xml"));
        Assert.That(KryptonPaletteFile.IsCollection(singleRoot), Is.False, "A folder with one palette file is not a collection");
        Assert.That(KryptonPaletteFile.GetCollectionName(singleRoot), Is.Empty, "A single-theme folder has no collection name");

        using (var fromDirPack = new KryptonCustomPaletteBase())
        {
            fromDirPack.Import(dirCollection, "Office Themes/2013/Access 2013", true);
            AssertLime(fromDirPack, "Import path-named collection theme restores Access 2013");
            Assert.That(fromDirPack.GetPaletteName(), Is.EqualTo("Access 2013"), "Import of an archived file keeps the name stored in that file");
        }

        var archiveBefore = File.ReadAllBytes(dirCollection);
        Assert.That(KryptonPaletteFile.UpgradeContainer(dirCollection), Is.EqualTo(Path.GetFullPath(dirCollection)), "UpgradeContainer returns the archive path");
        Assert.That(File.ReadAllBytes(dirCollection).SequenceEqual(archiveBefore), Is.True, "UpgradeContainer leaves a directory archive unchanged");

        var scanned = KryptonPaletteFileThemeItem.FromDirectory(temp.Path);
        Assert.That(scanned.Length, Is.GreaterThanOrEqualTo(2), "FromDirectory finds palette files in the temp folder");
        Assert.That(scanned.Count(item => item.IsCollection), Is.GreaterThanOrEqualTo(2), "FromDirectory expands a .ktheme collection into named items");

        var scannedTree = KryptonPaletteFileThemeItem.FromDirectory(treeRoot, searchSubdirectories: true);
        Assert.That(scannedTree, Has.Length.EqualTo(2), "FromDirectory with SearchSubdirectories finds nested XML palettes");
        Assert.That(scannedTree.Count(item => item.TreePath == "Office Themes/2013/Access 2013"), Is.EqualTo(1), "FromDirectory TreePath preserves Office Themes/2013/Access 2013");

        var packOnly = Path.Combine(temp.Path, "pack-only");
        Directory.CreateDirectory(packOnly);
        File.Copy(dirCollection, Path.Combine(packOnly, "palettes.ktheme"));
        var fromPackScan = KryptonPaletteFileThemeItem.FromDirectory(packOnly);
        var packAccess = fromPackScan.Where(item => item.ThemeName == "Office Themes/2013/Access 2013").ToArray();
        Assert.That(packAccess, Has.Length.EqualTo(1), "FromDirectory rebuilds path-named collection themes");
        Assert.That(packAccess[0].TreePath, Is.EqualTo("Office Themes/2013/Access 2013"), "Pack theme TreePath matches the stored / path");

        var extracted = Path.Combine(temp.Path, "extracted");
        Directory.CreateDirectory(extracted);
        File.WriteAllText(Path.Combine(extracted, "keep.txt"), "stay");
        KryptonPaletteFile.ExportCollectionToDirectory(dirCollection, extracted);
        var extractedAccess = Path.Combine(extracted, "Office Themes", "2013", "Access 2013.xml");
        Assert.That(File.Exists(extractedAccess), Is.True, "Extract recreates Office Themes/2013/Access 2013.xml");
        Assert.That(File.Exists(Path.Combine(extracted, "Other", "Hazel.xml")), Is.True, "Extract recreates Other/Hazel.xml");
        Assert.That(File.ReadAllBytes(extractedAccess).SequenceEqual(File.ReadAllBytes(Path.Combine(officeDir, "Access 2013.xml"))), Is.True, "Extract restores the original Access file bytes");
        Assert.That(File.ReadAllText(Path.Combine(extracted, "keep.txt")), Is.EqualTo("stay"), "Extract leaves unrelated files in the destination");
        Assert.That(KryptonPaletteFile.GetThemeNames(extracted), Is.EqualTo(dirNames), "Extracted folder theme names match the packed .ktheme");

        using (var fromExtracted = new KryptonCustomPaletteBase())
        {
            fromExtracted.Import(extractedAccess, true);
            AssertLime(fromExtracted, "Import of the extracted Access file restores the lime marker");
        }

        var singleArchive = Path.Combine(temp.Path, "single.ktheme");
        KryptonPaletteFile.ExportCollectionFromDirectory(singleArchive, singleRoot);
        Assert.That(KryptonPaletteFile.TryGetContainerVersion(singleArchive, out var singleVersion), Is.True);
        Assert.That(singleVersion, Is.EqualTo(KryptonPaletteFile.DirectoryArchiveVersion), "A one-file folder is still a version 2 archive");
        Assert.That(KryptonPaletteFile.IsCollection(singleArchive), Is.False, "A one-file archive is not a collection");
        Assert.That(KryptonPaletteFile.GetCollectionName(singleArchive), Is.Empty, "A one-file archive has no collection name");

        AssertMessageContains(
            () => KryptonPaletteFile.ExportCollectionToDirectory(treeRoot, Path.Combine(temp.Path, "rejected")),
            "palette folder",
            "ExportCollectionToDirectory rejects a directory source");
    }

    [Test]
    public void DirectoryArchive_AddReplaceRemoveAndRename_KeepOtherFileBytes()
    {
        using var temp = new TempDirectory();
        var treeRoot = Path.Combine(temp.Path, "Palettes");
        var officeDir = Path.Combine(treeRoot, "Office Themes", "2013");
        Directory.CreateDirectory(officeDir);
        Directory.CreateDirectory(Path.Combine(treeRoot, "Other"));

        var accessPath = Path.Combine(officeDir, "Access 2013.xml");
        var hazelPath = Path.Combine(treeRoot, "Other", "Hazel.xml");
        using (var access = CreateMarked("Access 2013", Color.Lime))
        {
            access.Export(accessPath, true, true);
        }

        using (var hazel = CreateMarked("Hazel", Color.Orange))
        {
            hazel.Export(hazelPath, true, true);
        }

        var archive = Path.Combine(temp.Path, "palettes.ktheme");
        KryptonPaletteFile.ExportCollectionFromDirectory(archive, treeRoot);
        var hazelBytes = File.ReadAllBytes(hazelPath);
        Assert.That(KryptonPaletteFile.IsDirectoryArchive(archive), Is.True, "Folder pack is a directory archive");

        var extraPath = Path.Combine(temp.Path, "Third.xml");
        using (var extra = CreateMarked("Third", Color.Blue))
        {
            extra.Export(extraPath, true, true);
        }

        KryptonPaletteFile.AddToDirectoryArchive(archive, extraPath, @"Extra/Third.xml", replaceExisting: false);
        Assert.That(KryptonPaletteFile.GetDirectoryArchiveFiles(archive), Does.Contain(@"Extra/Third.xml"), "Add stores the relative path");
        AssertMessageContains(
            () => KryptonPaletteFile.AddToDirectoryArchive(archive, extraPath, @"Extra/Third.xml", replaceExisting: false),
            "Duplicate archive path",
            "Add rejects a duplicate archive path");

        var replacementPath = Path.Combine(temp.Path, "replacement.xml");
        using (var replacement = CreateMarked("Replaced", Color.Red))
        {
            replacement.Export(replacementPath, true, true);
        }

        KryptonPaletteFile.ReplaceDirectoryArchiveFile(archive, @"Office Themes/2013/Access 2013.xml", replacementPath);
        var extracted = Path.Combine(temp.Path, "extracted");
        KryptonPaletteFile.ExportCollectionToDirectory(archive, extracted);
        Assert.That(
            File.ReadAllBytes(Path.Combine(extracted, "Office Themes", "2013", "Access 2013.xml")).SequenceEqual(File.ReadAllBytes(replacementPath)),
            Is.True,
            "Replace writes the new file bytes");
        Assert.That(
            File.ReadAllBytes(Path.Combine(extracted, "Other", "Hazel.xml")).SequenceEqual(hazelBytes),
            Is.True,
            "Replace leaves the other stored file unchanged");

        Assert.That(
            KryptonPaletteFile.TryResolveDirectoryArchiveTheme(archive, "Other/Hazel", out var hazelRelative, out var hazelWhole),
            Is.True,
            "Resolve finds the Hazel theme");
        Assert.That(hazelRelative, Is.EqualTo(@"Other/Hazel.xml"), "Resolve returns the stored path");
        Assert.That(hazelWhole, Is.True, "A single-theme stored file is the whole file");

        KryptonPaletteFile.RemoveFromDirectoryArchive(archive, @"Extra/Third.xml");
        Assert.That(KryptonPaletteFile.GetDirectoryArchiveFiles(archive), Does.Not.Contain(@"Extra/Third.xml"), "Remove drops the stored file");
        KryptonPaletteFile.SetDirectoryArchiveName(archive, "Renamed");
        Assert.That(KryptonPaletteFile.GetCollectionName(archive), Is.EqualTo("Renamed"), "Rename changes the archive display name");

        KryptonPaletteFile.RemoveFromDirectoryArchive(archive, @"Office Themes/2013/Access 2013.xml");
        Assert.That(KryptonPaletteFile.IsCollection(archive), Is.False, "A one-file archive is not a collection");
        AssertMessageContains(
            () => KryptonPaletteFile.RemoveFromDirectoryArchive(archive, @"Other/Hazel.xml"),
            "last file",
            "Remove rejects the last stored file");
        KryptonPaletteFile.ExportCollectionToDirectory(archive, Path.Combine(temp.Path, "left"));
        Assert.That(
            File.ReadAllBytes(Path.Combine(temp.Path, "left", "Other", "Hazel.xml")).SequenceEqual(hazelBytes),
            Is.True,
            "The untouched file is still the original bytes");
    }

    [Test]
    public void Reorder_ArchiveKeepsBytes_AndKind2KeepsColours()
    {
        using var temp = new TempDirectory();
        var treeRoot = Path.Combine(temp.Path, "Palettes");
        var officeDir = Path.Combine(treeRoot, "Office Themes", "2013");
        Directory.CreateDirectory(officeDir);
        Directory.CreateDirectory(Path.Combine(treeRoot, "Other"));

        var accessPath = Path.Combine(officeDir, "Access 2013.xml");
        var hazelPath = Path.Combine(treeRoot, "Other", "Hazel.xml");
        using (var access = CreateMarked("Access 2013", Color.Lime))
        {
            access.Export(accessPath, true, true);
        }

        using (var hazel = CreateMarked("Hazel", Color.Orange))
        {
            hazel.Export(hazelPath, true, true);
        }

        var archive = Path.Combine(temp.Path, "palettes.ktheme");
        KryptonPaletteFile.ExportCollectionFromDirectory(archive, treeRoot);
        var accessBytes = File.ReadAllBytes(accessPath);
        var hazelBytes = File.ReadAllBytes(hazelPath);
        KryptonPaletteFile.ReorderDirectoryArchive(archive, new[]
        {
            @"Other/Hazel.xml",
            @"Office Themes/2013/Access 2013.xml"
        });
        Assert.That(KryptonPaletteFile.GetDirectoryArchiveFiles(archive), Is.EqualTo(new[]
        {
            @"Other/Hazel.xml",
            @"Office Themes/2013/Access 2013.xml"
        }), "Reorder writes the stored paths in the requested order");
        AssertMessageContains(
            () => KryptonPaletteFile.ReorderCollection(archive, new[] { "Hazel", "Access 2013" }),
            "directory archive",
            "ReorderCollection refuses a directory archive");

        var extracted = Path.Combine(temp.Path, "extracted");
        KryptonPaletteFile.ExportCollectionToDirectory(archive, extracted);
        Assert.That(File.ReadAllBytes(Path.Combine(extracted, "Other", "Hazel.xml")).SequenceEqual(hazelBytes), Is.True, "Reorder leaves Hazel bytes unchanged");
        Assert.That(File.ReadAllBytes(Path.Combine(extracted, "Office Themes", "2013", "Access 2013.xml")).SequenceEqual(accessBytes), Is.True, "Reorder leaves Access bytes unchanged");

        using var packLime = CreateMarked("Pack-Lime", Color.Lime);
        using var packOrange = CreateMarked("Pack-Orange", Color.Orange);
        var kind2 = Path.Combine(temp.Path, "kind2.ktheme");
        KryptonPaletteFile.ExportCollection(kind2, new[] { packLime, packOrange }, ignoreDefaults: true, collectionName: "kind2");
        KryptonPaletteFile.ReorderCollection(kind2, new[] { "Pack-Orange", "Pack-Lime" });
        Assert.That(KryptonPaletteFile.GetThemeNames(kind2), Is.EqualTo(new[] { "Pack-Orange", "Pack-Lime" }), "ReorderCollection writes theme names in the requested order");
        Assert.That(KryptonPaletteFile.GetCollectionName(kind2), Is.EqualTo("kind2"), "ReorderCollection keeps the header name");
        using (var imported = new KryptonCustomPaletteBase())
        {
            imported.Import(kind2, "Pack-Lime", silent: true);
            AssertLime(imported, "ReorderCollection still imports Pack-Lime");
        }
    }

    [Test]
    public void ExportDirectoryArchiveFile_WritesOneFileAndLeavesTheArchive()
    {
        using var temp = new TempDirectory();
        var treeRoot = Path.Combine(temp.Path, "Palettes");
        var officeDir = Path.Combine(treeRoot, "Office Themes", "2013");
        Directory.CreateDirectory(officeDir);
        Directory.CreateDirectory(Path.Combine(treeRoot, "Other"));

        var accessPath = Path.Combine(officeDir, "Access 2013.xml");
        var hazelPath = Path.Combine(treeRoot, "Other", "Hazel.xml");
        using (var access = CreateMarked("Access 2013", Color.Lime))
        {
            access.Export(accessPath, true, true);
        }

        using (var hazel = CreateMarked("Hazel", Color.Orange))
        {
            hazel.Export(hazelPath, true, true);
        }

        var archive = Path.Combine(temp.Path, "palettes.ktheme");
        KryptonPaletteFile.ExportCollectionFromDirectory(archive, treeRoot);
        var before = File.ReadAllBytes(archive);
        var destination = Path.Combine(temp.Path, "one");
        var written = KryptonPaletteFile.ExportDirectoryArchiveFile(archive, @"Office Themes/2013/Access 2013.xml", destination);
        Assert.That(written, Is.EqualTo(Path.Combine(destination, "Office Themes", "2013", "Access 2013.xml")), "Export writes the stored relative path");
        Assert.That(File.ReadAllBytes(written).SequenceEqual(File.ReadAllBytes(accessPath)), Is.True, "Export writes the original file bytes");
        Assert.That(File.Exists(Path.Combine(destination, "Other", "Hazel.xml")), Is.False, "Export does not write the other stored file");
        Assert.That(File.ReadAllBytes(archive).SequenceEqual(before), Is.True, "Export leaves the archive bytes unchanged");
        AssertMessageContains(
            () => KryptonPaletteFile.ExportDirectoryArchiveFile(archive, @"Missing.xml", destination),
            "was not found",
            "Export rejects a path that is not stored");
    }

    [Test]
    public void ExtraTheme_MacOsLight_RoundTripsLime()
    {
        Assert.That(KryptonThemeCatalog.IsImplementationAvailable(PaletteMode.MacOSLight), Is.True, "Krypton.Themes extra palette MacOSLight is catalogued");
        using var temp = new TempDirectory();
        using var extra = new KryptonCustomPaletteBase();
        extra.BasePaletteMode = PaletteMode.MacOSLight;
        extra.SetPaletteName("macos-extra");
        extra.ToolMenuStatus.StatusStrip.StatusStripGradientBegin = Color.Lime;
        var extraPath = Path.Combine(temp.Path, "macos-extra.kthemex");
        extra.Export(extraPath, true, true);
        Assert.That(Magic(extraPath), Is.Not.EqualTo("KPLT"), "Extra-theme .kthemex is XML, not a KPLT container");

        using var fromExtra = new KryptonCustomPaletteBase();
        fromExtra.Import(extraPath, true);
        AssertLime(fromExtra, "Themes extra-mode .kthemex import restores StatusStripGradientBegin");
    }

    [Test]
    public void ContainerVersion_Readout_UpgradeIsIdempotent_AndRejectsOutOfRange()
    {
        Assert.That(KryptonPaletteFile.ContainerVersion, Is.EqualTo(SharedStaticConstants.DEFAULT_THEME_PALETTE_CONTAINER_VERSION), "ContainerVersion is the shared constant");
        Assert.That(KryptonPaletteFile.ContainerVersion, Is.EqualTo(1), "Writers still emit container version 1");
        Assert.That(KryptonPaletteFile.DirectoryArchiveVersion, Is.EqualTo(SharedStaticConstants.DIRECTORY_ARCHIVE_CONTAINER_VERSION), "DirectoryArchiveVersion is the shared constant");
        Assert.That(KryptonPaletteFile.DirectoryArchiveVersion, Is.EqualTo(2), "Directory archives are container version 2");

        using var temp = new TempDirectory();
        var nativePath = Path.Combine(temp.Path, "native.ktheme");
        var compressedPath = Path.Combine(temp.Path, "compressed.ktheme");
        var collectionPath = Path.Combine(temp.Path, "themes.ktheme");
        var xmlPath = Path.Combine(temp.Path, "palette.kthemex");

        using (var native = CreateMarked("2117-roundtrip", Color.Lime))
        {
            native.Export(nativePath, true, true, KryptonPaletteFileFormat.PaletteBinary);
            native.Export(compressedPath, true, true, KryptonPaletteFileFormat.PaletteCompressedXml);
            native.Export(xmlPath, true, true, KryptonPaletteFileFormat.Xml);
        }

        using var packLime = CreateMarked("Pack-Lime", Color.Lime);
        using var packOrange = CreateMarked("Pack-Orange", Color.Orange);
        KryptonPaletteFile.ExportCollection(
            collectionPath,
            new[] { packLime, packOrange },
            ignoreDefaults: true,
            collectionName: "2117-pack");

        AssertCurrentContainer(nativePath);
        AssertCurrentContainer(compressedPath);
        AssertCurrentContainer(collectionPath);

        Assert.That(KryptonPaletteFile.TryGetContainerVersion(xmlPath, out var xmlVersion), Is.False, ".kthemex is not a KPLT container");
        Assert.That(xmlVersion, Is.EqualTo(0), "TryGetContainerVersion clears the version for non-containers");

        using (var imported = new KryptonCustomPaletteBase())
        using (var stream = File.OpenRead(nativePath))
        {
            imported.ImportWithUpgrade(stream);
            AssertLime(imported, "ImportWithUpgrade of a current native .ktheme restores StatusStripGradientBegin");
            Assert.That(imported.GetPaletteName(), Is.EqualTo("2117-roundtrip"), "ImportWithUpgrade of a current native .ktheme restores the palette name");
        }

        PatchContainerVersion(nativePath, 0);
        Assert.That(KryptonPaletteFile.TryGetContainerVersion(nativePath, out var zero), Is.True, "Version 0 is still a KPLT header");
        Assert.That(zero, Is.EqualTo(0));
        AssertMessageContains(
            () => KryptonPaletteFile.UpgradeContainer(nativePath),
            "is not supported",
            "UpgradeContainer rejects container version 0");

        PatchContainerVersion(nativePath, 3);
        Assert.That(KryptonPaletteFile.TryGetContainerVersion(nativePath, out var newer), Is.True, "Version 3 is still a KPLT header");
        Assert.That(newer, Is.EqualTo(3));
        AssertMessageContains(
            () => KryptonPaletteFile.UpgradeContainer(nativePath),
            "newer than this toolkit",
            "UpgradeContainer rejects container version 3");

        AssertMessageContains(
            () => KryptonPaletteFile.UpgradeContainer(xmlPath),
            ".ktheme",
            "UpgradeContainer rejects a .kthemex file");
    }

    private static void AssertCurrentContainer(string path)
    {
        Assert.That(Magic(path), Is.EqualTo("KPLT"), path + " starts with KPLT");
        Assert.That(KryptonPaletteFile.TryGetContainerVersion(path, out var version), Is.True, path + " reports a container version");
        Assert.That(version, Is.EqualTo(KryptonPaletteFile.ContainerVersion), path + " is the current container version");
        var before = File.ReadAllBytes(path);
        var upgraded = KryptonPaletteFile.UpgradeContainer(path);
        Assert.That(upgraded, Is.EqualTo(Path.GetFullPath(path)), "UpgradeContainer returns the same path");
        var after = File.ReadAllBytes(path);
        Assert.That(after.SequenceEqual(before), Is.True, "UpgradeContainer leaves a current container unchanged: " + path);
    }

    private static void PatchContainerVersion(string path, ushort version)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        stream.Position = 4;
        stream.WriteByte((byte)(version & 0xFF));
        stream.WriteByte((byte)(version >> 8));
    }

    private static KryptonCustomPaletteBase CreateMarked(string name, Color marker)
    {
        var palette = new KryptonCustomPaletteBase();
        palette.SetPaletteName(name);
        palette.ToolMenuStatus.StatusStrip.StatusStripGradientBegin = marker;
        return palette;
    }

    private static string ExportMarkedXml(string directory, string fileName)
    {
        var path = Path.Combine(directory, fileName);
        using var source = CreateMarked("2117-roundtrip", Color.Lime);
        source.Export(path, true, true, KryptonPaletteFileFormat.Xml);
        return path;
    }

    private static void AssertLime(KryptonCustomPaletteBase palette, string message) =>
        Assert.That(palette.ColorTable.StatusStripGradientBegin.ToArgb(), Is.EqualTo(Color.Lime.ToArgb()), message);

    private static string Magic(string path)
    {
        var bytes = File.ReadAllBytes(path);
        return bytes.Length < 4 ? string.Empty : Encoding.ASCII.GetString(bytes, 0, 4);
    }

    private static int PaletteXmlVersion(string path)
    {
        var text = File.ReadAllText(path);
        var match = Regex.Match(text, "KryptonPalette\\s+[^>]*Version=\"(\\d+)\"");
        if (!match.Success)
        {
            match = Regex.Match(text, "KryptonPalette\\s+[^>]*Version='(\\d+)'");
        }

        return match.Success ? int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture) : 0;
    }

    private static string WriteDowngraded(string xmlPath, string directory, string fileName, int current, int version)
    {
        var text = File.ReadAllText(xmlPath)
            .Replace("Version=\"" + current + "\"", "Version=\"" + version + "\"")
            .Replace("Version='" + current + "'", "Version='" + version + "'");
        var path = Path.Combine(directory, fileName);
        File.WriteAllText(path, text);
        return path;
    }

    private static void AssertMessageContains(Action action, string? fragment, string message)
    {
        try
        {
            action();
            Assert.Fail(message);
        }
        catch (AssertionException)
        {
            throw;
        }
        catch (Exception ex)
        {
            if (fragment != null)
            {
                Assert.That(ex.GetBaseException().Message, Does.Contain(fragment), message);
            }
        }
    }

    private static void DisposeImages(Image?[] images)
    {
        for (var i = 0; i < images.Length; i++)
        {
            images[i]?.Dispose();
        }
    }

    private static bool IsAccessDenied(Exception ex)
    {
        for (Exception? current = ex; current != null; current = current.InnerException)
        {
            if (current is UnauthorizedAccessException || current is System.Security.SecurityException)
            {
                return true;
            }
        }

        return false;
    }
}
