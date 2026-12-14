#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.IO;
using System.Text;
using System.Xml;
using Krypton.Docking;
using Krypton.Navigator;
using Krypton.Test.Common;
using Krypton.Test.WinForms;

namespace Krypton.Docking.Tests;

[TestFixture]
[Category("Unit")]
public class DockingPersistenceTests : KryptonTestFixture
{
    [Test]
    public void EmptyManager_RoundTripsTheRootElement()
    {
        using var manager = new KryptonDockingManager("Main");
        var bytes = manager.SaveConfigToArray(Encoding.Unicode);
        var xml = Encoding.Unicode.GetString(bytes);

        Assert.That(xml, Does.Contain("KD"));
        Assert.That(xml, Does.Contain("Main"));

        using var restored = new KryptonDockingManager("Main");
        restored.LoadConfigFromArray(bytes);

        Assert.That(restored.Name, Is.EqualTo("Main"));
        Assert.That(restored.Count, Is.EqualTo(0));
    }

    [Test]
    public void Load_NameMismatch_Throws()
    {
        using var manager = new KryptonDockingManager("Main");
        var bytes = manager.SaveConfigToArray(Encoding.Unicode);

        using var restored = new KryptonDockingManager("Other");
        Assert.Throws<ArgumentException>(() => restored.LoadConfigFromArray(bytes));
    }

    [Test]
    public void ManagedWorkspace_SurvivesSaveAndLoad()
    {
        using var host = new ControlHost();
        var workspace = host.Add(new KryptonDockableWorkspace());
        var page = new KryptonPage
        {
            Text = "Document",
            UniqueName = "Page-1"
        };
        workspace.Root.Children!.Add(new Krypton.Workspace.KryptonWorkspaceCell());
        ((Krypton.Workspace.KryptonWorkspaceCell)workspace.Root.Children[0]).Pages.Add(page);

        using var manager = new KryptonDockingManager("Main");
        var element = manager.ManageWorkspace("Primary", "Store", workspace);
        host.CreateHandle();

        Assert.That(element.Name, Is.EqualTo("Primary"));
        Assert.That(manager.ResolvePath("Primary"), Is.SameAs(element));
        Assert.That(manager.Count, Is.EqualTo(1));

        var bytes = manager.SaveConfigToArray(Encoding.Unicode);
        var xml = Encoding.Unicode.GetString(bytes);
        Assert.That(xml, Does.Contain("Primary"));
        Assert.That(xml, Does.Contain("Page-1").Or.Contain("Document"));

        using var secondHost = new ControlHost();
        var secondWorkspace = secondHost.Add(new KryptonDockableWorkspace());
        using var second = new KryptonDockingManager("Main");
        second.ManageWorkspace("Primary", "Store", secondWorkspace);
        second.LoadConfigFromArray(bytes);

        Assert.That(second.ResolvePath("Primary"), Is.Not.Null);
        Assert.That(second.Name, Is.EqualTo("Main"));
    }

    [Test]
    public void Load_WrongRoot_Throws()
    {
        using var manager = new KryptonDockingManager();
        using var reader = XmlReader.Create(new StringReader("<Nope />"));
        reader.MoveToContent();

        Assert.Throws<ArgumentException>(() => manager.LoadConfigFromXml(reader));
    }

    [Test]
    public void Load_TruncatedDocument_Throws()
    {
        using var manager = new KryptonDockingManager();
        var bytes = Encoding.Unicode.GetBytes("<KD V=\"1\">");

        Assert.Throws<XmlException>(() => manager.LoadConfigFromArray(bytes));
    }

    [Test]
    public void ManageWorkspace_Remove_DropsTheElement()
    {
        using var workspace = new KryptonDockableWorkspace();
        using var manager = new KryptonDockingManager("Main");
        var element = manager.ManageWorkspace("Primary", workspace);

        Assert.That(manager.Contains(element), Is.True);

        manager.Remove(element);

        Assert.That(manager.Count, Is.EqualTo(0));
        Assert.That(manager.ResolvePath("Primary"), Is.Null);
    }
}
