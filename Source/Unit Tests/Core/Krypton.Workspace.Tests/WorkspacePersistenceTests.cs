#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.IO;
using System.Text;
using System.Xml;
using Krypton.Navigator;
using Krypton.Test.Common;
using Krypton.Workspace;

namespace Krypton.Workspace.Tests;

[TestFixture]
[Category("Unit")]
public class WorkspacePersistenceTests : KryptonTestFixture
{
    [Test]
    public void FreshWorkspace_HasAnEmptyRoot()
    {
        using var workspace = new KryptonWorkspace();

        Assert.That(workspace.Root, Is.Not.Null);
        Assert.That(workspace.Root.Children, Is.Empty);
        Assert.That(workspace.ActiveCell, Is.Null);
    }

    [Test]
    public void HorizontalCells_RoundTrip_AndKeepChildOrder()
    {
        using var workspace = CreateTwoCellWorkspace();
        var bytes = workspace.SaveLayoutToArray();
        var xml = Encoding.Unicode.GetString(bytes);

        Assert.That(xml, Does.Contain("KW"));
        Assert.That(xml, Does.Contain("Left"));
        Assert.That(xml, Does.Contain("Right"));

        workspace.LoadLayoutFromArray(bytes);

        Assert.That(workspace.Root.Orientation, Is.EqualTo(Orientation.Horizontal));
        Assert.That(CellNames(workspace), Is.EqualTo(new[] { "Left", "Right" }));
        Assert.That(workspace.FirstCell()!.Pages[0].Text, Is.EqualTo("Left page"));
    }

    [Test]
    public void EmptyWorkspace_LoadKeepsAVisibleCell()
    {
        using var workspace = new KryptonWorkspace();
        Assert.That(workspace.Root.Children, Is.Empty);
        var bytes = workspace.SaveLayoutToArray();

        workspace.LoadLayoutFromArray(bytes);

        // Load compacts the hierarchy so a workspace always has one visible cell afterwards.
        Assert.That(workspace.Root.Children!.OfType<KryptonWorkspaceCell>().Count(), Is.EqualTo(1));
    }

    [Test]
    public void Load_WrongRoot_Throws()
    {
        using var workspace = new KryptonWorkspace();
        using var reader = XmlReader.Create(new StringReader("<Nope />"));
        reader.MoveToContent();

        Assert.Throws<ArgumentException>(() => workspace.LoadLayoutFromXml(reader));
    }

    [Test]
    public void Load_TruncatedDocument_Throws()
    {
        using var workspace = new KryptonWorkspace();

        Assert.Throws<XmlException>(() => workspace.LoadLayoutFromArray(Encoding.Unicode.GetBytes("<KW V=\"1\">")));
    }

    [Test]
    public void RemovingACell_UpdatesTheHierarchy()
    {
        using var workspace = CreateTwoCellWorkspace();
        var right = (KryptonWorkspaceCell)workspace.Root.Children![1];

        workspace.Root.Children.Remove(right);

        Assert.That(CellNames(workspace), Is.EqualTo(new[] { "Left" }));
    }

    private static KryptonWorkspace CreateTwoCellWorkspace()
    {
        var workspace = new KryptonWorkspace();
        workspace.Root.Orientation = Orientation.Horizontal;
        workspace.Root.Children!.Add(Cell("Left", "Left page"));
        workspace.Root.Children.Add(Cell("Right", "Right page"));
        return workspace;
    }

    private static KryptonWorkspaceCell Cell(string name, string pageText)
    {
        var cell = new KryptonWorkspaceCell
        {
            UniqueName = name
        };
        cell.Pages.Add(new KryptonPage
        {
            Text = pageText,
            UniqueName = name + "-page"
        });
        return cell;
    }

    private static string[] CellNames(KryptonWorkspace workspace)
    {
        return workspace.Root.Children!
            .OfType<KryptonWorkspaceCell>()
            .Select(cell => cell.UniqueName)
            .ToArray();
    }
}
