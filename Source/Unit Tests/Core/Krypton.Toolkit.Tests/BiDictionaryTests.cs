#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Test.Common;
using Krypton.Toolkit;

namespace Krypton.Toolkit.Tests;

[TestFixture]
[Category("Unit")]
public class BiDictionaryTests : KryptonTestFixture
{
    [Test]
    public void Add_SupportsLookupInBothDirections()
    {
        var map = new BiDictionary<string, int>(new Dictionary<string, int>());
        map.Add("one", 1);
        map.Add("two", 2);

        Assert.That(map.GetByFirst("one"), Is.EqualTo(1));
        Assert.That(map.GetBySecond(2), Is.EqualTo("two"));
        Assert.That(map["one"], Is.EqualTo(1));
        Assert.That(map.GetAllFirsts(), Is.EquivalentTo(new[] { "one", "two" }));
    }

    [Test]
    public void Get_MissingKey_ReturnsNull()
    {
        var map = new BiDictionary<string, string>(new Dictionary<string, string>());

        Assert.That(map.GetByFirst("missing"), Is.Null);
        Assert.That(map.GetBySecond("missing"), Is.Null);
        Assert.That(map.FirstToSecond, Is.Empty);
    }

    [Test]
    public void Constructor_NullDictionary_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new BiDictionary<string, int>(null!));
    }

    [Test]
    public void Add_DuplicateFirstKey_Throws()
    {
        var map = new BiDictionary<string, int>(new Dictionary<string, int>());
        map.Add("one", 1);

        Assert.Throws<ArgumentException>(() => map.Add("one", 2));
    }

    [Test]
    public void Add_DuplicateSecondKey_Throws()
    {
        var map = new BiDictionary<string, int>(new Dictionary<string, int>());
        map.Add("one", 1);

        Assert.Throws<ArgumentException>(() => map.Add("two", 1));
    }

    [Test]
    public void Constructor_CopiesTheSeedDictionary()
    {
        var map = new BiDictionary<string, int>(new Dictionary<string, int>
        {
            ["a"] = 1
        });

        Assert.That(map.GetByFirst("a"), Is.EqualTo(1));
        Assert.That(map.GetBySecond(1), Is.EqualTo("a"));
    }
}
