#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Toolkit;
using Krypton.Toolkit.JumpList;

namespace Krypton.Toolkit.JumpList.Tests;

[TestFixture]
[Category("Unit")]
public class JumpListTests
{
    [Test]
    public void FreshValues_AreDefault()
    {
        var values = new JumpListValues((_, _) => { });

        Assert.That(values.IsDefault, Is.True);
        Assert.That(values.ShowFrequentCategory, Is.False);
        Assert.That(values.ShowRecentCategory, Is.False);
    }

    [Test]
    public void ShowFrequentCategory_ClearsIsDefault()
    {
        var values = new JumpListValues((_, _) => { })
        {
            ShowFrequentCategory = true
        };

        Assert.That(values.IsDefault, Is.False);
        Assert.That(values.ToString(), Is.EqualTo("Modified"));
    }

    [Test]
    public void Sync_Null_ReturnsFalseWithoutTouchingWpf()
    {
        Assert.That(WpfJumpListBridge.Sync(null), Is.False);
    }
}
