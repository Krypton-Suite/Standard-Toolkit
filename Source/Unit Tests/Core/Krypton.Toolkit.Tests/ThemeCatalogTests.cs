#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Test.Common;
using Krypton.Themes;
using Krypton.Toolkit;

namespace Krypton.Toolkit.Tests;

// Not ported from UnitTest-ThemeCatalog.ps1. Themes.dll is already a project reference, so the
// script's "hide the DLL" half cannot be reproduced without moving the shared Bin output:
// - MissingThemeFallback fires, reports VisualStudio2022Dark, and gives a non-empty reason when Themes is absent
// - The missing extra palette type is PaletteMicrosoft365Blue
// - Krypton.Themes.dll exists on disk in the bin folder
// - VisualStudio2022Dark becomes available through a dedicated ITypeResolutionService (DiscoverThemes() after the assembly is loaded is ported)
// - ThemeProviderSample.dll is built, copied beside the binaries, and loaded
[TestFixture]
[Category("Unit")]
public class ThemeCatalogTests : KryptonTestFixture
{
    [TearDown]
    public void ResetThemeAvailability() => KryptonThemeAvailability.Reset();

    [Test]
    public void Catalog_EnumOrderCoreFamiliesAndSparkleExtraOnly()
    {
        var modes = (PaletteMode[])Enum.GetValues(typeof(PaletteMode));
        Assert.That((int)PaletteMode.Global, Is.EqualTo(-1));
        Assert.That(modes.Max(mode => (int)mode), Is.EqualTo((int)PaletteMode.Custom));

        var map = PaletteModeStrings.SupportedThemesMap;
        Assert.That(map.Count, Is.EqualTo(modes.Length - 1));
        var mapValues = map.Values.ToList();
        Assert.That(mapValues[mapValues.Count - 1], Is.EqualTo(PaletteMode.Custom));
        var missingFromMap = modes.Where(mode => mode != PaletteMode.Global && !mapValues.Contains(mode)).ToArray();
        Assert.That(missingFromMap, Is.Empty);

        Assert.That(KryptonThemeCatalog.IsCoreMode(PaletteMode.SparkleBlue), Is.True);
        Assert.That(KryptonThemeCatalog.CorePaletteCount, Is.EqualTo(14));
        Assert.That(KryptonThemeCatalog.ShowMissingThemeWarningDialog, Is.True);
        Assert.That(KryptonManager.ShowMissingThemeWarningDialog, Is.True);
        Assert.That(
            KryptonManager.Strings.MiscellaneousThemeStrings.ThemeFallbackWarningTitle,
            Is.EqualTo("Theme Fallback Warning"));
        Assert.That(KryptonManager.Strings.MiscellaneousThemeStrings.ThemeFallbackWarningMessage.Length, Is.GreaterThan(0));

        // Themes is already referenced. Touch a public type so the assembly is loaded, then discover.
        _ = typeof(PaletteVisualStudio2022Dark).Assembly;
        KryptonThemeCatalog.DiscoverThemes();

        Assert.That(KryptonThemeCatalog.IsImplementationAvailable(PaletteMode.VisualStudio2022Dark), Is.True);
        Assert.That(KryptonThemeCatalog.IsCoreMode(PaletteMode.VisualStudio2022Dark), Is.False);

        var coreCount = KryptonThemeCatalog.GetDescriptors().Count(descriptor => descriptor.IsCore);
        Assert.That(coreCount, Is.EqualTo(KryptonThemeCatalog.CorePaletteCount));

        var families = KryptonThemeCatalog.GetFamilies();
        Assert.That(families.Length, Is.GreaterThanOrEqualTo(1));
        Assert.That(KryptonThemeCatalog.GetUnimplementedBuiltinModes(), Is.Empty);

        Assert.That(KryptonThemeCatalog.IsImplementationAvailable(PaletteMode.Office2007MaterializeBlue), Is.True);
        Assert.That(KryptonThemeCatalog.IsCoreMode(PaletteMode.Office2007MaterializeBlue), Is.False);
        Assert.That(families, Does.Contain(KryptonThemeFamilies.Materialize));
        Assert.That(KryptonThemeCatalog.TryGetDescriptor(PaletteMode.Office2007MaterializeBlue, out var materialize), Is.True);
        Assert.That(materialize!.Family, Is.EqualTo(KryptonThemeFamilies.Materialize));
        Assert.That(materialize.ChromeKind, Is.EqualTo(KryptonThemeChromeKind.Office2007));
        Assert.That(KryptonThemeChrome.GetChromeKind(PaletteMode.SparkleBlue), Is.EqualTo(KryptonThemeChromeKind.Sparkle));
        Assert.That(
            KryptonThemeChrome.GetChromeKind(PaletteMode.VisualStudio2010Render2007),
            Is.EqualTo(KryptonThemeChromeKind.Office2007));
        Assert.That(
            KryptonThemeChrome.GetShieldIconStyle(PaletteMode.VisualStudio2010Render2007),
            Is.EqualTo(KryptonThemeShieldIconStyle.Windows7));

        Assert.That(families, Does.Contain(KryptonThemeFamilies.Accessibility));
        Assert.That(KryptonThemeCatalog.TryGetDescriptor(PaletteMode.Deuteranopia, out var access), Is.True);
        Assert.That(access!.Family, Is.EqualTo(KryptonThemeFamilies.Accessibility));

        Assert.That(families, Does.Contain(KryptonThemeFamilies.LimeGreen));
        Assert.That(KryptonThemeCatalog.TryGetDescriptor(PaletteMode.Office2007LimeGreen, out var lime), Is.True);
        Assert.That(lime!.Family, Is.EqualTo(KryptonThemeFamilies.LimeGreen));

        var all = ThemeManager.GetThemesArray(true);
        var core = ThemeManager.GetThemesArray(false);
        Assert.That(all.Length, Is.GreaterThan(core.Length));

        KryptonThemeAvailability.Reset();
        Assert.That(KryptonThemeAvailability.IsSelectable(PaletteMode.SparkleBlueDarkMode), Is.True);
        KryptonThemeAvailability.SetFamilyEnabled(KryptonThemeFamilies.Sparkle, false, true);
        Assert.That(KryptonThemeAvailability.IsSelectable(PaletteMode.SparkleBlue), Is.True);
        Assert.That(KryptonThemeAvailability.IsSelectable(PaletteMode.SparkleBlueDarkMode), Is.False);

        var exported = KryptonThemeAvailability.Export();
        KryptonThemeAvailability.Reset();
        Assert.That(KryptonThemeAvailability.IsSelectable(PaletteMode.SparkleBlueDarkMode), Is.True);
        KryptonThemeAvailability.Import(exported);
        Assert.That(KryptonThemeAvailability.IsSelectable(PaletteMode.SparkleBlueDarkMode), Is.False);
        KryptonThemeAvailability.Reset();
    }
}
