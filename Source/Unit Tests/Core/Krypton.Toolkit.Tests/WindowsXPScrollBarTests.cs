#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 */
#endregion

using System.Drawing.Imaging;
using System.Reflection;
using Krypton.Test.Common;
using Krypton.Themes;
using Krypton.Toolkit;

namespace Krypton.Toolkit.Tests;

[TestFixture]
[Category("Unit")]
public class WindowsXPScrollBarTests : KryptonTestFixture
{
    private static readonly PaletteMode[] XpModes =
    {
        PaletteMode.WindowsXPLunaBlue,
        PaletteMode.WindowsXPLunaOlive,
        PaletteMode.WindowsXPLunaSilver,
        PaletteMode.WindowsXPRoyale,
        PaletteMode.WindowsXPRoyaleNoir,
        PaletteMode.WindowsXPZune,
        PaletteMode.WindowsXPEmbedded
    };

    [OneTimeSetUp]
    public void DiscoverXpThemes()
    {
        _ = typeof(PaletteVisualStudio2022Dark).Assembly;
        KryptonThemeCatalog.DiscoverThemes();
    }

    [Test]
    public void XpModes_AreRegisteredAndAvailable()
    {
        foreach (PaletteMode mode in XpModes)
        {
            Assert.That(KryptonThemeCatalog.IsImplementationAvailable(mode), Is.True, mode.ToString());
            Assert.That(KryptonThemeChrome.GetChromeKind(mode), Is.EqualTo(KryptonThemeChromeKind.WindowsXP), mode.ToString());
        }
    }

    [Test]
    public void ResourceSheets_LoadForSpriteThemes()
    {
        AssertSheet("Krypton.Toolkit.ResourceFiles.WindowsXPLuna.WindowsXPLunaImageResources", "ScrollArrows", 17, 272);
        AssertSheet("Krypton.Toolkit.ResourceFiles.WindowsXPLuna.WindowsXPLunaImageResources", "HOMESTEADSCROLLARROWSBmp", 17, 272);
        AssertSheet("Krypton.Toolkit.ResourceFiles.WindowsXPLuna.WindowsXPLunaImageResources", "METALLICSCROLLARROWSBmp", 17, 272);
        AssertSheet("Krypton.Toolkit.ResourceFiles.WindowsXPRoyaleNoir.WindowsXPRoyaleNoirImageResources", "ROYALESCROLLARROWSBmp", 17, 272);
        AssertSheet("Krypton.Toolkit.ResourceFiles.WindowsXPRoyaleNoir.WindowsXPRoyaleNoirImageResources", "DARKROYALESCROLLARROWSBmp", 17, 272);
        AssertSheet("Krypton.Toolkit.ResourceFiles.WindowsXPZune.WindowsXPZuneImageResources", "Scrollarrows", 17, 272);
        AssertSheet("Krypton.Toolkit.ResourceFiles.WindowsXPEmbedded.WindowsXPEmbeddedImageResources", "ScrollArrows", 17, 272);
        AssertSheet("Krypton.Toolkit.ResourceFiles.WindowsXPLuna.WindowsXPLunaImageResources", "ScrollThumbVertical", 15, 88);
        AssertSheet("Krypton.Toolkit.ResourceFiles.WindowsXPZune.WindowsXPZuneImageResources", "Scrollshaftvertical", 17, 68);
        AssertSheet("Krypton.Toolkit.ResourceFiles.WindowsXPEmbedded.WindowsXPEmbeddedImageResources", "SCROLLSHAFTVERTICALBmp", 17, 68);
    }

    [Test]
    public void DrawToBitmap_SucceedsForEachXpThemeAndOrientation()
    {
        foreach (PaletteMode mode in XpModes)
        {
            ApplyMode(mode);
            using Bitmap horizontal = PaintHorizontal();
            using Bitmap vertical = PaintVertical();
            Assert.That(horizontal.Width, Is.GreaterThan(0), mode.ToString());
            Assert.That(vertical.Height, Is.GreaterThan(0), mode.ToString());
            Assert.That(HasDrawnPixel(horizontal), Is.True, mode.ToString());
            Assert.That(HasDrawnPixel(vertical), Is.True, mode.ToString());
        }
    }

    [Test]
    public void XpPaint_DiffersFromMicrosoft365()
    {
        ApplyMode(PaletteMode.Microsoft365Blue);
        using Bitmap office = PaintHorizontal();
        ApplyMode(PaletteMode.WindowsXPLunaBlue);
        using Bitmap luna = PaintHorizontal();
        Assert.That(BitmapsEqual(office, luna), Is.False);
    }

    [Test]
    public void LunaBlue_PaintsBlueThumbOnPaleShaft()
    {
        ApplyMode(PaletteMode.WindowsXPLunaBlue);
        using Bitmap vertical = PaintVertical();

        bool sawPaleShaft = false;
        bool sawBlueThumb = false;
        for (int y = 20; y < vertical.Height - 20; y++)
        {
            Color sample = vertical.GetPixel(vertical.Width / 2, y);
            if (sample.R >= 230 && sample.G >= 230 && sample.B >= 220 && sample.B - sample.R < 20)
            {
                sawPaleShaft = true;
            }

            if (sample.B > sample.R + 20 && sample.B > 180)
            {
                sawBlueThumb = true;
            }
        }

        Assert.That(sawPaleShaft, Is.True, "Luna Blue shaft should be the near-white msstyles cylinder.");
        Assert.That(sawBlueThumb, Is.True, "Luna Blue thumb should use the light-blue msstyles sheet.");
    }

    [Test]
    public void LunaBlue_NativeThicknessPaintsMsstylesShaftAndSquareArrows()
    {
        ApplyMode(PaletteMode.WindowsXPLunaBlue);
        using var bar = new KryptonVScrollBar
        {
            Width = 17,
            Height = 180,
            Minimum = 0,
            Maximum = 100,
            LargeChange = 10,
            Value = 40
        };
        using var bitmap = new Bitmap(bar.Width, bar.Height, PixelFormat.Format32bppArgb);
        bar.DrawToBitmap(bitmap, new Rectangle(0, 0, bar.Width, bar.Height));

        Assert.That(bitmap.Width, Is.EqualTo(17));
        // Arrow buttons are 17×17; the shaft starts immediately below the up button.
        Color arrowFace = bitmap.GetPixel(8, 8);
        Assert.That(arrowFace.B, Is.GreaterThan(arrowFace.R + 20), "Luna Blue up button should be light blue.");
        Color shaftEdge = bitmap.GetPixel(0, 40);
        Color shaftFace = bitmap.GetPixel(8, 40);
        Assert.That(shaftEdge.R, Is.EqualTo(238).Within(2));
        Assert.That(shaftFace.R, Is.GreaterThanOrEqualTo(245), "Luna Blue shaft should be the near-white cylinder.");
        Assert.That(shaftFace.B - shaftFace.R, Is.LessThan(12));
    }

    [Test]
    public void Zune_PaintsGrayThumbOnPaleShaft()
    {
        ApplyMode(PaletteMode.WindowsXPZune);
        using var bar = new KryptonVScrollBar
        {
            Width = 17,
            Height = 180,
            Minimum = 0,
            Maximum = 100,
            LargeChange = 10,
            Value = 40
        };
        using var bitmap = new Bitmap(bar.Width, bar.Height, PixelFormat.Format32bppArgb);
        bar.DrawToBitmap(bitmap, new Rectangle(0, 0, bar.Width, bar.Height));

        Color arrowFace = bitmap.GetPixel(8, 8);
        Assert.That(Math.Abs(arrowFace.R - arrowFace.G), Is.LessThan(8), "Zune up button should be gray.");
        Assert.That(Math.Abs(arrowFace.B - arrowFace.R), Is.LessThan(8), "Zune up button should not use Luna Blue chrome.");
        Assert.That(arrowFace.R, Is.InRange(200, 230));

        bool sawPaleShaft = false;
        bool sawGrayThumb = false;
        for (int y = 20; y < bitmap.Height - 20; y++)
        {
            Color sample = bitmap.GetPixel(bitmap.Width / 2, y);
            if (sample.R >= 240 && sample.G >= 240 && sample.B >= 240)
            {
                sawPaleShaft = true;
            }

            if (sample.R >= 210 && sample.R <= 235
                && Math.Abs(sample.R - sample.G) < 8
                && Math.Abs(sample.B - sample.R) < 8)
            {
                sawGrayThumb = true;
            }
        }

        Assert.That(sawPaleShaft, Is.True, "Zune shaft should be the pale gray msstyles cylinder.");
        Assert.That(sawGrayThumb, Is.True, "Zune thumb should use the light-gray msstyles sheet.");
    }

    [Test]
    public void Zune_PaintDiffersFromLunaBlue()
    {
        ApplyMode(PaletteMode.WindowsXPLunaBlue);
        using Bitmap luna = PaintVertical();
        ApplyMode(PaletteMode.WindowsXPZune);
        using Bitmap zune = PaintVertical();
        Assert.That(BitmapsEqual(luna, zune), Is.False);
    }

    [Test]
    public void Embedded_PaintsGrayThumbOnPaleShaft()
    {
        ApplyMode(PaletteMode.WindowsXPEmbedded);
        using var bar = new KryptonVScrollBar
        {
            Width = 17,
            Height = 180,
            Minimum = 0,
            Maximum = 100,
            LargeChange = 10,
            Value = 40
        };
        using var bitmap = new Bitmap(bar.Width, bar.Height, PixelFormat.Format32bppArgb);
        bar.DrawToBitmap(bitmap, new Rectangle(0, 0, bar.Width, bar.Height));

        Color arrowFace = bitmap.GetPixel(8, 8);
        Assert.That(Math.Abs(arrowFace.R - arrowFace.G), Is.LessThan(8), "Embedded up button should be gray.");
        Assert.That(Math.Abs(arrowFace.B - arrowFace.R), Is.LessThan(8), "Embedded up button should not use Luna Blue chrome.");
        Assert.That(arrowFace.R, Is.InRange(200, 230));

        bool sawPaleShaft = false;
        bool sawGrayThumb = false;
        for (int y = 20; y < bitmap.Height - 20; y++)
        {
            Color sample = bitmap.GetPixel(bitmap.Width / 2, y);
            if (sample.R >= 240 && sample.G >= 240 && sample.B >= 240)
            {
                sawPaleShaft = true;
            }

            if (sample.R >= 210 && sample.R <= 235
                && Math.Abs(sample.R - sample.G) < 8
                && Math.Abs(sample.B - sample.R) < 8)
            {
                sawGrayThumb = true;
            }
        }

        Assert.That(sawPaleShaft, Is.True, "Embedded shaft should be the pale gray msstyles cylinder.");
        Assert.That(sawGrayThumb, Is.True, "Embedded thumb should use the light-gray msstyles sheet.");
    }

    [Test]
    public void Embedded_PaintDiffersFromLunaBlue()
    {
        ApplyMode(PaletteMode.WindowsXPLunaBlue);
        using Bitmap luna = PaintVertical();
        ApplyMode(PaletteMode.WindowsXPEmbedded);
        using Bitmap embedded = PaintVertical();
        Assert.That(BitmapsEqual(luna, embedded), Is.False);
    }

    [Test]
    public void Royale_PaintsBlueThumbOnPaleShaft()
    {
        ApplyMode(PaletteMode.WindowsXPRoyale);
        using var bar = new KryptonVScrollBar
        {
            Width = 17,
            Height = 180,
            Minimum = 0,
            Maximum = 100,
            LargeChange = 10,
            Value = 40
        };
        using var bitmap = new Bitmap(bar.Width, bar.Height, PixelFormat.Format32bppArgb);
        bar.DrawToBitmap(bitmap, new Rectangle(0, 0, bar.Width, bar.Height));

        Color arrowFace = bitmap.GetPixel(8, 8);
        Assert.That(arrowFace.R, Is.EqualTo(194).Within(2), "Royale up button should use the msstyles face colour.");
        Assert.That(arrowFace.G, Is.EqualTo(214).Within(2));
        Assert.That(arrowFace.B, Is.EqualTo(238).Within(2));

        bool sawPaleShaft = false;
        bool sawBlueThumb = false;
        for (int y = 20; y < bitmap.Height - 20; y++)
        {
            Color sample = bitmap.GetPixel(bitmap.Width / 2, y);
            if (sample.R >= 235 && sample.G >= 240 && sample.B >= 250)
            {
                sawPaleShaft = true;
            }

            if (sample.B > sample.R + 15 && sample.B >= 230 && sample.R >= 190 && sample.R <= 230)
            {
                sawBlueThumb = true;
            }
        }

        Assert.That(sawPaleShaft, Is.True, "Royale shaft should be the pale blue-white msstyles cylinder.");
        Assert.That(sawBlueThumb, Is.True, "Royale thumb should use the light-blue msstyles sheet.");
    }

    [Test]
    public void Royale_PaintDiffersFromLunaBlue()
    {
        ApplyMode(PaletteMode.WindowsXPLunaBlue);
        using Bitmap luna = PaintVertical();
        ApplyMode(PaletteMode.WindowsXPRoyale);
        using Bitmap royale = PaintVertical();
        Assert.That(BitmapsEqual(luna, royale), Is.False);
    }

    [Test]
    public void HostedTextBox_ShowsKryptonBarWhenXpThemeOverflows()
    {
        ApplyMode(PaletteMode.WindowsXPRoyale);
        using var form = new Form
        {
            ShowInTaskbar = false,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(40, 40),
            ClientSize = new Size(220, 220)
        };
        using var textBox = new KryptonTextBox
        {
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Location = new Point(8, 8),
            Size = new Size(150, 180),
            Text = string.Join(Environment.NewLine, Enumerable.Range(1, 30).Select(i => $"Line {i} of hosted text"))
        };
        form.Controls.Add(textBox);
        form.Show();
        Application.DoEvents();

        KryptonVScrollBar? vertical = null;
        KryptonHScrollBar? horizontal = null;
        foreach (Control child in textBox.Controls)
        {
            if (child is KryptonVScrollBar scrollBar)
            {
                vertical = scrollBar;
            }
            else if (child is KryptonHScrollBar horizontalBar)
            {
                horizontal = horizontalBar;
            }
        }

        Assert.That(textBox.UseKryptonScrollbars, Is.True);
        Assert.That(textBox.ScrollBars, Is.EqualTo(ScrollBars.Vertical), "Hosted Krypton bars must keep the TextBox ScrollBars value so overflow can be measured.");
        Assert.That(vertical, Is.Not.Null, "Overflowing hosted TextBox should create a Krypton vertical bar.");
        Assert.That(vertical!.Visible, Is.True);
        Assert.That(vertical.Width, Is.EqualTo(17).Within(2));
        Assert.That(horizontal == null || !horizontal.Visible, Is.True, "A vertical-only TextBox should not show a horizontal Krypton bar.");
        form.Close();
    }

    [Test]
    public void DisabledXpBar_StillPaintsThumbAndArrows()
    {
        ApplyMode(PaletteMode.WindowsXPLunaBlue);
        using Bitmap enabled = PaintHorizontal(enabled: true);
        using Bitmap disabled = PaintHorizontal(enabled: false);
        Assert.That(HasDrawnPixel(disabled), Is.True);
        Assert.That(BitmapsEqual(enabled, disabled), Is.False);
    }

    [Test]
    public void PaletteSwitch_XpToMicrosoft365ToXp_DoesNotKeepStalePaint()
    {
        ApplyMode(PaletteMode.WindowsXPLunaBlue);
        using Bitmap firstXp = PaintHorizontal();
        ApplyMode(PaletteMode.Microsoft365Blue);
        using Bitmap office = PaintHorizontal();
        ApplyMode(PaletteMode.WindowsXPLunaBlue);
        using Bitmap secondXp = PaintHorizontal();

        Assert.That(BitmapsEqual(firstXp, office), Is.False);
        Assert.That(BitmapsEqual(firstXp, secondXp), Is.True);
    }

    [Test]
    public void HostedUseKryptonScrollbars_FollowsXpDefaultUnlessExplicitFalse()
    {
        Assert.That(KryptonManager.UseKryptonScrollbars, Is.False);

        using var textBox = new KryptonTextBox();
        ApplyMode(PaletteMode.Microsoft365Blue);
        Assert.That(textBox.UseKryptonScrollbars, Is.False);

        ApplyMode(PaletteMode.WindowsXPLunaBlue);
        Assert.That(textBox.UseKryptonScrollbars, Is.True);

        textBox.UseKryptonScrollbars = false;
        Assert.That(textBox.UseKryptonScrollbars, Is.False);

        ApplyMode(PaletteMode.WindowsXPEmbedded);
        Assert.That(textBox.UseKryptonScrollbars, Is.False);

        textBox.UseKryptonScrollbars = true;
        ApplyMode(PaletteMode.Microsoft365Blue);
        Assert.That(textBox.UseKryptonScrollbars, Is.True);
    }

    [Test]
    public void NonXpMode_DoesNotEnableHostedKryptonScrollbarsByDefault()
    {
        ApplyMode(PaletteMode.Microsoft365BlackDarkMode);
        using var listBox = new KryptonListBox();
        Assert.That(listBox.UseKryptonScrollbars, Is.False);
    }

    [Test]
    public void DpiScaledBar_KeepsPositiveClientSize()
    {
        ApplyMode(PaletteMode.WindowsXPLunaSilver);
        using var bar = new KryptonHScrollBar
        {
            Width = 200,
            Height = 19,
            Maximum = 100,
            LargeChange = 10
        };
        float dpi = bar.DeviceDpi / 96f;
        Assert.That(dpi, Is.GreaterThan(0f));
        Assert.That(bar.Height, Is.GreaterThanOrEqualTo((int)Math.Round(17 * dpi) - 2));
        using var bitmap = new Bitmap(bar.Width, bar.Height);
        bar.DrawToBitmap(bitmap, new Rectangle(0, 0, bar.Width, bar.Height));
        Assert.That(HasDrawnPixel(bitmap), Is.True);
    }

    private static void ApplyMode(PaletteMode mode)
    {
        using var manager = new KryptonManager();
        manager.GlobalPaletteMode = mode;
    }

    private static Bitmap PaintHorizontal(bool enabled = true)
    {
        using var bar = new KryptonHScrollBar
        {
            Width = 180,
            Height = 19,
            Minimum = 0,
            Maximum = 100,
            LargeChange = 10,
            Value = 40,
            Enabled = enabled
        };
        var bitmap = new Bitmap(bar.Width, bar.Height, PixelFormat.Format32bppArgb);
        bar.DrawToBitmap(bitmap, new Rectangle(0, 0, bar.Width, bar.Height));
        return bitmap;
    }

    private static Bitmap PaintVertical()
    {
        using var bar = new KryptonVScrollBar
        {
            Width = 19,
            Height = 180,
            Minimum = 0,
            Maximum = 100,
            LargeChange = 10,
            Value = 40
        };
        var bitmap = new Bitmap(bar.Width, bar.Height, PixelFormat.Format32bppArgb);
        bar.DrawToBitmap(bitmap, new Rectangle(0, 0, bar.Width, bar.Height));
        return bitmap;
    }

    private static void AssertSheet(string typeName, string propertyName, int width, int height)
    {
        Assembly resources = LoadResources();
        Type? type = resources.GetType(typeName, throwOnError: true);
        Bitmap? bitmap = (Bitmap?)type!
            .GetProperty(propertyName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)!
            .GetValue(null);
        Assert.That(bitmap, Is.Not.Null, propertyName);
        Assert.That(bitmap!.Width, Is.EqualTo(width), propertyName);
        Assert.That(bitmap.Height, Is.EqualTo(height), propertyName);
    }

    private static Assembly LoadResources()
    {
        Assembly? resources = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(assembly => assembly.GetName().Name == "Krypton.Resources");
        return resources ?? Assembly.Load("Krypton.Resources");
    }

    private static bool HasDrawnPixel(Bitmap bitmap)
    {
        for (int y = 0; y < bitmap.Height; y++)
        {
            for (int x = 0; x < bitmap.Width; x++)
            {
                if (bitmap.GetPixel(x, y).A > 0)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static bool BitmapsEqual(Bitmap left, Bitmap right)
    {
        if (left.Width != right.Width || left.Height != right.Height)
        {
            return false;
        }

        for (int y = 0; y < left.Height; y++)
        {
            for (int x = 0; x < left.Width; x++)
            {
                if (left.GetPixel(x, y) != right.GetPixel(x, y))
                {
                    return false;
                }
            }
        }

        return true;
    }
}
