#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2027. All rights reserved.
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

    [TestCase(96f, 400)]
    [TestCase(144f, 600)]
    public void AmpereMeter_ScaleMarksStayInsetWithinFace(float dpi, int controlSize)
    {
        using var gauge = new KryptonAmpereMeterGauge
        {
            Size = new Size(controlSize, controlSize * 3 / 4)
        };
        gauge.StateCommon.Tick.Color1 = Color.Magenta;
        gauge.CreateControl();

        using var bitmap = new Bitmap(gauge.Width, gauge.Height);
        bitmap.SetResolution(dpi, dpi);
        gauge.DrawToBitmap(bitmap, new Rectangle(Point.Empty, gauge.Size));

        int outerInset = (int)Math.Ceiling(3f * (dpi / 96f));
        int faceSize = Math.Min(gauge.ClientSize.Width, gauge.ClientSize.Height) - (outerInset * 2);
        int inset = (int)Math.Ceiling(faceSize * 0.08d);
        var faceInterior = new Rectangle(
            (gauge.ClientSize.Width - faceSize) / 2 + inset,
            outerInset + inset,
            faceSize - (inset * 2),
            faceSize - (inset * 2));
        bool foundScaleMark = false;

        for (int y = 0; y < bitmap.Height; y++)
        {
            for (int x = 0; x < bitmap.Width; x++)
            {
                if (bitmap.GetPixel(x, y).ToArgb() != Color.Magenta.ToArgb())
                {
                    continue;
                }

                foundScaleMark = true;
                Assert.That(faceInterior.Contains(x, y), Is.True, $"Scale mark at ({x}, {y}) is outside the face inset.");
            }
        }

        Assert.That(foundScaleMark, Is.True, "The rendered scale should include the configured tick colour.");
    }

    [Test]
    public void AmpereMeter_NeedleDoesNotCoverScaleLabel()
    {
        using var gauge = new KryptonAmpereMeterGauge
        {
            Size = new Size(140, 140)
        };
        gauge.AmpereMeterValues.Animate = false;
        gauge.AmpereMeterValues.Value = 5d;
        gauge.StateCommon.Tick.Color1 = Color.Magenta;
        gauge.StateCommon.Needle.Color1 = Color.Lime;
        gauge.CreateControl();

        using var bitmap = new Bitmap(gauge.Width, gauge.Height);
        using var graphics = Graphics.FromImage(bitmap);
        using var labelFont = new Font(gauge.Font.FontFamily, Math.Max(6f, gauge.Font.Size * 0.7f), gauge.Font.Style);
        gauge.DrawToBitmap(bitmap, new Rectangle(Point.Empty, gauge.Size));

        const float dpiScale = 1f;
        const int outerInset = 3;
        int faceSize = Math.Min(gauge.ClientSize.Width, gauge.ClientSize.Height) - (outerInset * 2);
        float radius = faceSize * 0.42f;
        float centerX = ((gauge.ClientSize.Width - faceSize) / 2f) + (faceSize / 2f);
        float pivotY = outerInset + faceSize - (faceSize * 0.18f);
        float labelHeight = graphics.MeasureString("Mg", labelFont).Height;
        float labelInset = (12f * dpiScale) + (labelHeight / 2f);
        float labelRadius = radius - labelInset;
        float needleInset = labelInset + (labelHeight / 2f) + (8f * dpiScale);
        SizeF labelSize = graphics.MeasureString("5", labelFont);
        var labelBounds = new RectangleF(
            centerX - (labelSize.Width / 2f),
            pivotY - labelRadius - (labelSize.Height / 2f),
            labelSize.Width,
            labelSize.Height);
        bool foundLabelPixel = false;

        for (int y = (int)labelBounds.Top; y < labelBounds.Bottom; y++)
        {
            for (int x = (int)labelBounds.Left; x < labelBounds.Right; x++)
            {
                Color pixel = bitmap.GetPixel(x, y);
                foundLabelPixel |= pixel.ToArgb() == Color.Magenta.ToArgb();
                Assert.That(pixel.ToArgb(), Is.Not.EqualTo(Color.Lime.ToArgb()), "The needle should not paint over the center scale label.");
            }
        }

        Assert.That(foundLabelPixel, Is.True, "The center scale label should remain visible.");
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
