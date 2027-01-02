#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 */
#endregion

using Krypton.Test.WinForms;

namespace Krypton.WinForms.Integration.Tests;

/// <summary>
/// Shared lifecycle for genuine <see cref="NUnit.WinForms.TouchController"/> tests.
/// </summary>
[Category("Touch")]
public abstract class TouchInteractionTestBase : InteractionTestBase
{
    /// <summary>
    /// Skips when touch injection cannot be initialized.
    /// </summary>
    [SetUp]
    public void RequireTouchInjection()
    {
        if (Session == null)
        {
            return;
        }

        var reason = InteractiveDesktop.TouchUnavailableReason();
        if (reason != null)
        {
            Assert.Ignore(reason);
        }
    }
}
