#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

using System.Threading;
using System.Windows.Forms;
using Krypton.Test.Common;
using Krypton.Toolkit;

namespace Krypton.Toolkit.Tests;

[TestFixture]
[Category("Unit")]
[Apartment(ApartmentState.STA)]
public class KryptonLinkWrapLabelAccessibilityTests : KryptonTestFixture
{
    [Test]
    public void DefaultRole_IsLink()
    {
        using var label = new KryptonLinkWrapLabel();

        Assert.That(label.AccessibilityObject.Role, Is.EqualTo(AccessibleRole.Link));
    }
}
