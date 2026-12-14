#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Gauges;

namespace Krypton.Gauges.Tests;

[TestFixture]
[Category("Unit")]
public class GaugeRangeTests
{
    [Test]
    public void FreshRange_IsDefault()
    {
        var range = new GaugeRange();

        Assert.That(range.IsDefault, Is.True);
        Assert.That(range.Start, Is.EqualTo(0d));
        Assert.That(range.End, Is.EqualTo(100d));
        Assert.That(range.Severity, Is.EqualTo(GaugeRangeSeverity.Normal));
        Assert.That(range.Color.IsEmpty, Is.True);
        Assert.That(range.ToString(), Is.EqualTo(string.Empty));
    }

    [Test]
    public void Constructor_StoresTheBand()
    {
        var range = new GaugeRange(10d, 20d, GaugeRangeSeverity.Warning);

        Assert.That(range.IsDefault, Is.False);
        Assert.That(range.Start, Is.EqualTo(10d));
        Assert.That(range.End, Is.EqualTo(20d));
        Assert.That(range.Severity, Is.EqualTo(GaugeRangeSeverity.Warning));
        Assert.That(range.ToString(), Is.EqualTo("Modified"));
    }

    [Test]
    public void Name_Null_BecomesEmpty_AndIsShownWhenSet()
    {
        var range = new GaugeRange
        {
            Name = null!
        };

        Assert.That(range.Name, Is.EqualTo(string.Empty));

        range.Name = "Hot";
        Assert.That(range.ToString(), Is.EqualTo("Hot"));
    }

    [Test]
    public void RepeatedAssignment_OfTheSameValue_StaysStable()
    {
        var range = new GaugeRange
        {
            Start = 0d,
            End = 100d
        };

        Assert.That(range.IsDefault, Is.True);
    }

    [Test]
    public void AmpereMeter_DefaultScaleUsesPanelMeterArc()
    {
        using var gauge = new KryptonAmpereMeterGauge();

        Assert.That(gauge.AmpereMeterValues.Maximum, Is.EqualTo(10d));
        Assert.That(gauge.AmpereMeterValues.Units, Is.EqualTo("A"));
        Assert.That(gauge.AmpereMeterValues.StartAngle, Is.EqualTo(200f));
        Assert.That(gauge.AmpereMeterValues.SweepAngle, Is.EqualTo(140f));
    }

    [Test]
    public void Thermometer_CaptionAndOrientationRemainConfigurable()
    {
        using var gauge = new KryptonThermometerGauge();

        gauge.ThermometerValues.Caption = "Temp";
        gauge.ThermometerValues.Orientation = Orientation.Vertical;

        Assert.That(gauge.ThermometerValues.Caption, Is.EqualTo("Temp"));
        Assert.That(gauge.ThermometerValues.Orientation, Is.EqualTo(Orientation.Vertical));
    }
}
