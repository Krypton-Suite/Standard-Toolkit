#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 */
#endregion

using Krypton.Test.Common;
using Krypton.Test.WinForms;

namespace Krypton.WinForms.Integration.Tests;

/// <summary>
/// Shared lifecycle for genuine mouse and keyboard interaction tests.
/// </summary>
[Category("Integration")]
[Category("InteractiveDesktop")]
public abstract class InteractionTestBase : KryptonTestFixture
{
    /// <summary>
    /// Gets the shown host for the current test.
    /// </summary>
    protected InteractionSession Session { get; private set; } = null!;

    /// <summary>
    /// Skips when the desktop cannot receive genuine input, then shows the host form.
    /// </summary>
    [SetUp]
    public void StartInteractionSession()
    {
        var reason = InteractiveDesktop.UnavailableReason();
        if (reason != null)
        {
            Assert.Ignore(reason);
        }

        Session = InteractionSession.CreateShown();
    }

    /// <summary>
    /// Captures optional diagnostics and disposes the host after success or failure.
    /// </summary>
    [TearDown]
    public void StopInteractionSession()
    {
        if (Session == null)
        {
            return;
        }

        try
        {
            if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                InteractionDiagnostics.TryCaptureFailure(Session.Form, TestContext.CurrentContext.Test.Name);
                TestContext.Out.WriteLine(InteractionDiagnostics.Describe(
                    TestContext.CurrentContext.Test.Name,
                    Session.Form,
                    Session.Form.ActiveControl,
                    "teardown"));
            }
        }
        finally
        {
            Session.Dispose();
            Session = null!;
        }
    }
}
