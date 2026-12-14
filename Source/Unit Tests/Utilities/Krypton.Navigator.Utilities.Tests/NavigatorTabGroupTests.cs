#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Xml;
using Krypton.Navigator.Utilities;
using Krypton.Test.Common;

namespace Krypton.Navigator.Utilities.Tests;

[TestFixture]
[Category("Unit")]
public class NavigatorTabGroupTests : KryptonTestFixture
{
    [Test]
    public void Constructor_EmptyColour_UsesDodgerBlue()
    {
        var group = new NavigatorTabGroup("id", null!, Color.Empty);

        Assert.That(group.Id, Is.EqualTo("id"));
        Assert.That(group.Title, Is.EqualTo(string.Empty));
        Assert.That(group.Color.ToArgb(), Is.EqualTo(Color.DodgerBlue.ToArgb()));
        Assert.That(group.Collapsed, Is.False);
    }

    [Test]
    public void Collection_PreservesOrder_AndRejectsNull()
    {
        var groups = new NavigatorTabGroupCollection();
        var first = new NavigatorTabGroup("a", "Alpha", Color.Red);
        var second = new NavigatorTabGroup("b", "Beta", Color.Blue);
        groups.Add(first);
        groups.Insert(0, second);

        Assert.That(groups[0].Id, Is.EqualTo("b"));
        Assert.That(groups[1].Id, Is.EqualTo("a"));
    }

    [Test]
    public void WriteGroups_NullWriter_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => NavigatorTabGroupLayoutSerializer.WriteGroups(null!, new NavigatorTabGroupCollection()));
    }

    [Test]
    public void Groups_RoundTripThroughXml()
    {
        var groups = new NavigatorTabGroupCollection
        {
            new NavigatorTabGroup("docs", "Documents", Color.FromArgb(1, 2, 3))
            {
                Collapsed = true
            }
        };

        var xml = XmlRoundTrip.Capture(writer => NavigatorTabGroupLayoutSerializer.WriteGroups(writer, groups));
        var restored = new NavigatorTabGroupCollection();
        using (var reader = XmlRoundTrip.Open(xml))
        {
            NavigatorTabGroupLayoutSerializer.ReadGroups(reader, restored);
        }

        Assert.That(restored, Has.Count.EqualTo(1));
        Assert.That(restored[0].Id, Is.EqualTo("docs"));
        Assert.That(restored[0].Title, Is.EqualTo("Documents"));
        Assert.That(restored[0].Collapsed, Is.True);
        Assert.That(restored[0].Color.ToArgb(), Is.EqualTo(Color.FromArgb(1, 2, 3).ToArgb()));
    }

    [Test]
    public void ReadGroups_WrongElement_Throws()
    {
        using var reader = XmlReader.Create(new StringReader("<Nope />"));
        reader.MoveToContent();

        Assert.Throws<ArgumentException>(() => NavigatorTabGroupLayoutSerializer.ReadGroups(reader, new NavigatorTabGroupCollection()));
    }
}
