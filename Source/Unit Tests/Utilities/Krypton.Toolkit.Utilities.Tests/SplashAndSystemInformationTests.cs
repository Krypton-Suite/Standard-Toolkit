#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Toolkit.Utilities;

namespace Krypton.Toolkit.Utilities.Tests;

[TestFixture]
[Category("Unit")]
public class SplashScreenManagerTests
{
    [Test]
    public void Data_UsesTheDocumentedDefaults()
    {
        var data = new KryptonSplashScreenManagerData();
        Assert.That(data.FadeIn, Is.True);
        Assert.That(data.FadeOut, Is.True);
        Assert.That(data.ShowProgressBar, Is.True);
        Assert.That(data.ShowExceptionDialog, Is.True);
        Assert.That(data.Opacity, Is.EqualTo(1.0));
        Assert.That(data.Size, Is.EqualTo(new Size(520, 320)));
        Assert.That(data.MinimumDisplayMilliseconds, Is.EqualTo(750));
        Assert.That(data.BorderAnimation, Is.EqualTo(KryptonSplashBorderAnimation.None));
        Assert.That(data.BorderAnimationThickness, Is.EqualTo(3));
    }

    [Test]
    public void Show_SetStatus_AndClose_LogTheStatus()
    {
        var log = new List<string>();
        var data = QuietData();
        data.ExpectedStepCount = 2;
        data.LogCallback = message => log.Add(message);

        var splash = KryptonSplashScreenManager.Show(data);
        try
        {
            splash.SetStatus("Step A");
            splash.SetStatus("Step B");
            splash.SetProgress(100, 100);
            splash.Close();
        }
        finally
        {
            splash.Dispose();
        }

        Assert.That(log.Count, Is.GreaterThanOrEqualTo(2));
    }

    [Test]
    public void Run_ExecutesStepsInOrder_AndSwallowsAThrowingStep()
    {
        var ran = new List<string>();
        KryptonSplashScreenManager.Run(QuietData(),
            new KryptonSplashStep("One", () => ran.Add("one")),
            new KryptonSplashStep("Two", () => ran.Add("two")));
        Assert.That(ran, Is.EqualTo(new[] { "one", "two" }));

        Assert.That(() => KryptonSplashScreenManager.Run(QuietData(),
            new KryptonSplashStep("Before throw", () => { }),
            new KryptonSplashStep("Boom", () => throw new InvalidOperationException("unit-test-4180")),
            new KryptonSplashStep("Never", () => throw new InvalidOperationException("should-not-run"))),
            Throws.Nothing);
    }

    private static KryptonSplashScreenManagerData QuietData() => new KryptonSplashScreenManagerData
    {
        Title = "UnitTest-4180",
        FadeIn = false,
        FadeOut = false,
        ShowExceptionDialog = false,
        MinimumDisplayMilliseconds = 0
    };
}

[TestFixture]
[Category("Unit")]
public class SystemInformationApiTests
{
    [Test]
    public void CatalogId_AndStrings_ArePublic()
    {
        Assert.That(SystemInformationCategoryId.ComponentsNetworkConfiguration, Is.EqualTo("components-network-configuration"));
        Assert.That(KryptonSystemInformation.Strings, Is.Not.Null);
        Assert.That(typeof(KryptonSystemInformation).GetMethods().Any(method => method.Name == "Show"), Is.True);
    }
}
