#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2027. All rights reserved.
 */
#endregion

using System.Collections;
using System.Drawing;
using System.Reflection;
using Krypton.Test.Common;
using Krypton.Toolkit;

namespace Krypton.Toolkit.Tests;

[TestFixture]
[Category("Unit")]
public class PaletteModeDropdownTests : KryptonTestFixture
{
    [TearDown]
    public void ResetThemeAvailability() => KryptonThemeAvailability.Reset();

    [Test]
    public void GetStandardValues_ListsCoreAndExtraModes_AndStaysDeterministic()
    {
        var converter = new PaletteModeConverter();
        var first = ReadModes(converter.GetStandardValues(null));
        var second = ReadModes(converter.GetStandardValues(null));

        Assert.That(first, Does.Contain(PaletteMode.Global));
        Assert.That(first, Does.Contain(PaletteMode.Microsoft365Blue));
        Assert.That(first, Does.Contain(PaletteMode.SparkleBlue));
        Assert.That(first, Does.Contain(PaletteMode.VisualStudio2022Dark));
        Assert.That(first, Does.Contain(PaletteMode.Custom));
        Assert.That(second, Is.EqualTo(first));
        Assert.That(first.Distinct().Count(), Is.EqualTo(first.Count));
    }

    [Test]
    public void GetStandardValues_CanBeCalledRepeatedlyWithoutDroppingExtraThemes()
    {
        var converter = new PaletteModeConverter();
        IList<PaletteMode>? previous = null;
        for (var i = 0; i < 8; i++)
        {
            var current = ReadModes(converter.GetStandardValues(null));
            Assert.That(current, Does.Contain(PaletteMode.Office2007BlueDarkMode));
            if (previous != null)
            {
                Assert.That(current, Is.EqualTo(previous));
            }

            previous = current;
        }
    }

    [Test]
    public void GetStandardValues_DoesNotInstantiateExtraPalettes()
    {
        var converter = new PaletteModeConverter();
        KryptonThemeCatalog.DiscoverThemes();
        var before = SnapshotCachedPaletteModes();

        _ = converter.GetStandardValues(null);

        var after = SnapshotCachedPaletteModes();
        var newlyCreated = after.Except(before).Where(mode => !KryptonThemeCatalog.IsCoreMode(mode)).ToArray();
        Assert.That(newlyCreated, Is.Empty);
        Assert.That(after.Contains(PaletteMode.VisualStudio2022Dark), Is.EqualTo(before.Contains(PaletteMode.VisualStudio2022Dark)));
        Assert.That(after.Contains(PaletteMode.Deuteranopia), Is.EqualTo(before.Contains(PaletteMode.Deuteranopia)));
        Assert.That(KryptonThemeCatalog.IsImplementationAvailable(PaletteMode.Deuteranopia), Is.True);
    }

    [Test]
    public void ColorConverter_RoundTripsEmptyNamedArgbAndSystemColours()
    {
        var converter = System.ComponentModel.TypeDescriptor.GetConverter(typeof(Color));

        var emptyText = converter.ConvertToString(Color.Empty);
        Assert.That(emptyText, Is.Not.Null);
        var emptyRestored = string.IsNullOrEmpty(emptyText)
            ? Color.Empty
            : (Color)converter.ConvertFromString(emptyText!)!;
        Assert.That(emptyRestored.IsEmpty, Is.True);
        AssertColorRoundTrip(converter, Color.Red);
        AssertColorRoundTrip(converter, Color.FromArgb(255, 12, 34, 56));
        AssertColorRoundTrip(converter, SystemColors.Control);

        var named = converter.ConvertFromString("Red");
        Assert.That(named, Is.EqualTo(Color.Red));
        var argb = converter.ConvertFromString("12, 34, 56");
        Assert.That(argb, Is.EqualTo(Color.FromArgb(12, 34, 56)));
    }

    [Test]
    public void ColorConversion_DoesNotDependOnThemeDiscovery()
    {
        var converter = System.ComponentModel.TypeDescriptor.GetConverter(typeof(Color));
        var modes = ReadModes(new PaletteModeConverter().GetStandardValues(null));

        Assert.That(modes, Does.Contain(PaletteMode.Microsoft365Blue));
        Assert.That(modes, Does.Contain(PaletteMode.ProfessionalSystem));
        AssertColorRoundTrip(converter, Color.Blue);
        Assert.That(converter.ConvertToString(Color.Empty), Is.Not.Null);
        Assert.That(Color.Empty.IsEmpty, Is.True);
    }

    private static void AssertColorRoundTrip(System.ComponentModel.TypeConverter converter, Color color)
    {
        var text = converter.ConvertToString(color);
        Assert.That(text, Is.Not.Null.And.Not.Empty);
        var restored = converter.ConvertFromString(text!);
        Assert.That(restored, Is.EqualTo(color));
    }

    private static List<PaletteMode> ReadModes(System.ComponentModel.TypeConverter.StandardValuesCollection? values)
    {
        Assert.That(values, Is.Not.Null);
        var modes = new List<PaletteMode>();
        foreach (var value in values!)
        {
            Assert.That(value, Is.InstanceOf<PaletteMode>());
            modes.Add((PaletteMode)value!);
        }

        return modes;
    }

    private static HashSet<PaletteMode> SnapshotCachedPaletteModes()
    {
        var field = typeof(KryptonThemeCatalog).GetField("_instances", BindingFlags.NonPublic | BindingFlags.Static);
        Assert.That(field, Is.Not.Null);
        var instances = field!.GetValue(null) as IDictionary;
        Assert.That(instances, Is.Not.Null);

        var modes = new HashSet<PaletteMode>();
        foreach (var key in instances!.Keys)
        {
            modes.Add((PaletteMode)key!);
        }

        return modes;
    }
}
