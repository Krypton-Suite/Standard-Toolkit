#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Test.Common;
using WinFormAnimation;

namespace Krypton.Toolkit.Utilities.Tests;

[TestFixture]
[Category("Unit")]
public class AnimationFunctionTests : KryptonTestFixture
{
    [Test]
    public void Linear_Start_IsTheBeginValue()
    {
        Assert.That(AnimationFunctions.Linear(0f, 10f, 40f, 4f), Is.EqualTo(10f).Within(0.001f));
    }

    [Test]
    public void Linear_End_IsBeginPlusChange()
    {
        Assert.That(AnimationFunctions.Linear(4f, 10f, 40f, 4f), Is.EqualTo(50f).Within(0.001f));
    }

    [Test]
    public void Linear_Midpoint_IsHalfway()
    {
        Assert.That(AnimationFunctions.Linear(2f, 0f, 10f, 4f), Is.EqualTo(5f).Within(0.001f));
    }

    [Test]
    public void CubicEaseIn_AtZero_StaysAtTheBeginValue()
    {
        Assert.That(AnimationFunctions.CubicEaseIn(0f, 8f, 20f, 10f), Is.EqualTo(8f).Within(0.001f));
    }
}
