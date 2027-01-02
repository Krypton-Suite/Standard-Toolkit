#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

using System.Globalization;
using Krypton.Docking;
using Krypton.Navigator;
using Krypton.Toolkit;
using Krypton.Translations;
using Krypton.Workspace;

namespace Krypton.Toolkit.Tests;

[TestFixture]
[Category("Unit")]
[NonParallelizable]
public class LibraryTranslationCatalogTests
{
    [Test]
    public void ToolkitCatalog_PreservesToolkitTranslationsAndDoesNotSwitchUiCulture()
    {
        var previousDiscover = KryptonManager.AutoDiscoverTranslations;
        CultureInfo previousUi = CultureInfo.CurrentUICulture;
        KryptonManager.AutoDiscoverTranslations = false;
        string temp = Path.Combine(Path.GetTempPath(), "krypton-lib-catalog-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temp);
        try
        {
            ToolkitTranslationCatalog.Ensure();
            ITranslationCatalog? catalog = KryptonTranslationManager.GetCatalog(ToolkitTranslationCatalog.CatalogId);
            Assert.That(catalog, Is.Not.Null);

            string originalOk = KryptonManager.Strings.GeneralStrings.OK;
            string path = Path.Combine(temp, "ToolkitTranslations.xml");
            KryptonManager.Strings.ExportToXmlFile(path, true);
            KryptonManager.LoadTranslationsFromFile(path);
            Assert.That(KryptonManager.Strings.GeneralStrings.OK, Is.EqualTo(originalOk));

            catalog!.SetString("GeneralStrings.OK", "CatalogOK");
            Assert.That(KryptonManager.Strings.GeneralStrings.OK, Is.EqualTo("CatalogOK"));
            Assert.That(CultureInfo.CurrentUICulture, Is.EqualTo(previousUi));
        }
        finally
        {
            KryptonManager.Strings.Reset();
            KryptonManager.AutoDiscoverTranslations = previousDiscover;
        }
    }

    [Test]
    public void DockingAndWorkspaceCatalogs_AreIndependent()
    {
        DockingTranslationCatalog.Ensure();
        WorkspaceTranslationCatalog.Ensure();
        NavigatorTranslationCatalog.Ensure();

        try
        {
            DockingTranslationCatalog.Strings.TextClose = "DockClose";
            Assert.That(WorkspaceTranslationCatalog.Strings.TextClose, Is.EqualTo("&Close"));
            Assert.That(NavigatorTranslationCatalog.Strings.TextMoreButtons, Is.EqualTo("Show &More Buttons"));

            using var manager = new KryptonDockingManager();
            Assert.That(manager.Strings.TextClose, Is.EqualTo("DockClose"));
        }
        finally
        {
            DockingTranslationCatalog.Strings.Reset();
            WorkspaceTranslationCatalog.Strings.Reset();
            NavigatorTranslationCatalog.Strings.Reset();
        }
    }
}
