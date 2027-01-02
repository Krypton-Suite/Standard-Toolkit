#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 */
#endregion

using System.Drawing.Imaging;
using System.Reflection;
using System.Runtime.InteropServices;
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
        AssertSheet("Krypton.Toolkit.ResourceFiles.WindowsXPEmbedded.WindowsXPEmbeddedImageResources", "COMBOBUTTONBmp", 15, 64);
        AssertSheet("Krypton.Toolkit.ResourceFiles.WindowsXPEmbedded.WindowsXPEmbeddedImageResources", "COMBOBUTTONGLYPHBmp", 10, 28);
        AssertSheet("Krypton.Toolkit.ResourceFiles.WindowsXPLuna.WindowsXPLunaImageResources", "Button", 20, 115);
        AssertSheet("Krypton.Toolkit.ResourceFiles.WindowsXPZune.WindowsXPZuneImageResources", "Button", 20, 115);
        AssertSheet("Krypton.Toolkit.ResourceFiles.WindowsXPEmbedded.WindowsXPEmbeddedImageResources", "Button", 20, 115);
        AssertSheet("Krypton.Toolkit.ResourceFiles.WindowsXPRoyale.WindowsXPRoyaleImageResources", "Button", 20, 115);
        AssertSheet("Krypton.Toolkit.ResourceFiles.WindowsXPLuna.WindowsXPLunaImageResources", "COMBOBUTTONBmp", 15, 64);
        AssertSheet("Krypton.Toolkit.ResourceFiles.WindowsXPZune.WindowsXPZuneImageResources", "Combobutton", 15, 64);
        AssertSheet("Krypton.Toolkit.ResourceFiles.WindowsXPEmbedded.WindowsXPEmbeddedImageResources", "FRAMELEFTBmp", 4, 62);
        AssertSheet("Krypton.Toolkit.ResourceFiles.WindowsXPLuna.WindowsXPLunaImageResources", "RadioButton25", 25, 200);
        AssertSheet("Krypton.Toolkit.ResourceFiles.WindowsXPZune.WindowsXPZuneImageResources", "RADIOBUTTON25", 25, 200);
        AssertSheet("Krypton.Toolkit.ResourceFiles.WindowsXPEmbedded.WindowsXPEmbeddedImageResources", "RadioButton25", 25, 200);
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
    public void XpProgressBars_PaintThemeChunksTrackAndGaps()
    {
        foreach (PaletteMode mode in XpModes)
        {
            ApplyMode(mode);
            using Bitmap horizontal = PaintProgress(vertical: false);
            using Bitmap vertical = PaintProgress(vertical: true);
            AssertProgressChrome(horizontal, ProgressChunkColor(mode, vertical: false), vertical: false, mode.ToString());
            AssertProgressChrome(vertical, ProgressChunkColor(mode, vertical: true), vertical: true, mode.ToString());
        }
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
    public void Embedded_ComboDropDownPaintsGrayButtonAndChevron()
    {
        ApplyMode(PaletteMode.WindowsXPEmbedded);
        using Bitmap embedded = PaintCombo();

        // Sample the button face above the chevron. The midpoint sits on the glyph.
        Color face = embedded.GetPixel(embedded.Width - 8, 4);
        Assert.That(Math.Abs(face.R - face.G), Is.LessThan(8), "Embedded combo button should be gray.");
        Assert.That(Math.Abs(face.B - face.R), Is.LessThan(8), "Embedded combo button should not use Luna Blue chrome.");
        Assert.That(face.R, Is.GreaterThanOrEqualTo(220), "Embedded combo button should use the light-gray msstyles sheet.");

        bool sawChevron = false;
        for (int y = 2; y < embedded.Height - 2; y++)
        {
            for (int x = embedded.Width - 16; x < embedded.Width - 2; x++)
            {
                Color sample = embedded.GetPixel(x, y);
                if (sample.R >= 40 && sample.R <= 60
                    && sample.G >= 40 && sample.G <= 60
                    && sample.B >= 40 && sample.B <= 60)
                {
                    sawChevron = true;
                }
            }
        }

        Assert.That(sawChevron, Is.True, "Embedded combo drop-down should paint the dark msstyles chevron.");
    }

    [Test]
    public void Embedded_ComboDropDownDiffersFromLunaBlue()
    {
        ApplyMode(PaletteMode.WindowsXPLunaBlue);
        using Bitmap luna = PaintCombo();
        ApplyMode(PaletteMode.WindowsXPEmbedded);
        using Bitmap embedded = PaintCombo();
        Assert.That(BitmapsEqual(luna, embedded), Is.False);
    }

    [Test]
    public void Embedded_ButtonPaintsGrayFaceAndDiffersFromLunaBlue()
    {
        ApplyMode(PaletteMode.WindowsXPLunaBlue);
        using Bitmap luna = PaintButton();
        ApplyMode(PaletteMode.WindowsXPEmbedded);
        using Bitmap embedded = PaintButton();

        // Sample the left face so the caption does not cover the sprite.
        Color lunaFace = luna.GetPixel(8, luna.Height / 2);
        Color embeddedFace = embedded.GetPixel(8, embedded.Height / 2);
        Assert.That(Math.Abs(embeddedFace.R - embeddedFace.G), Is.LessThan(8), "Embedded button should be gray.");
        Assert.That(Math.Abs(embeddedFace.B - embeddedFace.R), Is.LessThan(8), "Embedded button should not use Luna Blue chrome.");
        Assert.That(BitmapsEqual(luna, embedded), Is.False);
        Assert.That(lunaFace, Is.Not.EqualTo(embeddedFace));
    }

    [Test]
    public void XpButtons_PaintMsstylesBorderForEachTheme()
    {
        ApplyMode(PaletteMode.WindowsXPLunaBlue);
        using Bitmap luna = PaintButton();
        Assert.That(FindPixelNear(luna, Color.FromArgb(0x00, 0x3C, 0x74), 8), Is.True,
            "Luna Blue button should paint the msstyles 003C74 border.");

        foreach (PaletteMode mode in XpModes)
        {
            ApplyMode(mode);
            using Bitmap painted = PaintButton();
            Color border = ButtonBorderColor(mode);
            Color defaultBorder = ButtonDefaultBorderColor(mode);
            Assert.That(FindPixelNear(painted, border, 10) || FindPixelNear(painted, defaultBorder, 10), Is.True,
                mode + " button should paint the msstyles border.");
            if (mode != PaletteMode.WindowsXPLunaBlue)
            {
                Assert.That(BitmapsEqual(luna, painted), Is.False,
                    mode + " button should differ from Luna Blue where the sheets differ.");
            }
        }
    }

    [Test]
    public void Zune_ComboDropDownDiffersFromLunaBlue()
    {
        ApplyMode(PaletteMode.WindowsXPLunaBlue);
        using Bitmap luna = PaintCombo();
        ApplyMode(PaletteMode.WindowsXPZune);
        using Bitmap zune = PaintCombo();
        Assert.That(BitmapsEqual(luna, zune), Is.False);
    }

    [Test]
    public void LunaBlue_CheckBoxPaintsMsstylesBorderAndFace()
    {
        ApplyMode(PaletteMode.WindowsXPLunaBlue);
        using Bitmap luna = PaintCheckBox();
        AssertCheckBoxChrome(luna, Color.FromArgb(28, 81, 128), Color.FromArgb(220, 220, 215), "Luna Blue");
    }

    [Test]
    public void Zune_CheckBoxPaintsMsstylesBorderAndFace()
    {
        ApplyMode(PaletteMode.WindowsXPZune);
        using Bitmap zune = PaintCheckBox();
        AssertCheckBoxChrome(zune, Color.FromArgb(78, 78, 78), Color.FromArgb(217, 217, 217), "Zune");
    }

    [Test]
    public void Zune_CheckBoxDiffersFromLunaBlue()
    {
        ApplyMode(PaletteMode.WindowsXPLunaBlue);
        using Bitmap luna = PaintCheckBox();
        ApplyMode(PaletteMode.WindowsXPZune);
        using Bitmap zune = PaintCheckBox();
        Assert.That(BitmapsEqual(luna, zune), Is.False);
    }

    [Test]
    public void LunaBlue_RadioPaintsMsstylesFace()
    {
        ApplyMode(PaletteMode.WindowsXPLunaBlue);
        using Bitmap luna = PaintRadio();
        AssertRadioChrome(luna, Color.FromArgb(28, 81, 128), "Luna Blue");
    }

    [Test]
    public void Zune_RadioPaintsMsstylesFaceAndDiffersFromLunaBlue()
    {
        ApplyMode(PaletteMode.WindowsXPLunaBlue);
        using Bitmap luna = PaintRadio();
        ApplyMode(PaletteMode.WindowsXPZune);
        using Bitmap zune = PaintRadio();
        AssertRadioChrome(zune, Color.FromArgb(33, 81, 123), "Zune");
        Assert.That(BitmapsEqual(luna, zune), Is.False);
    }

    [Test]
    public void LunaBlue_DisabledRadioKeepsWhiteFace()
    {
        ApplyMode(PaletteMode.WindowsXPLunaBlue);
        using Bitmap painted = PaintRadio(enabled: false);
        Assert.That(FindPixelNear(painted, Color.White, 8), Is.True,
            "Disabled radio should keep the white msstyles face.");
        Assert.That(FindPixelNear(painted, Color.FromArgb(202, 200, 187), 12), Is.True,
            "Disabled radio should paint the msstyles CAC8BB ring.");
    }

    [Test]
    public void LunaBlue_CloseButtonPaintsMsstylesFaceAndWhiteGlyph()
    {
        ApplyMode(PaletteMode.WindowsXPLunaBlue);
        using Bitmap luna = PaintForm();
        AssertCloseButton(luna, Color.FromArgb(229, 87, 44), "Luna Blue");
    }

    [Test]
    public void Zune_CloseButtonPaintsMsstylesFaceAndDiffersFromLunaBlue()
    {
        ApplyMode(PaletteMode.WindowsXPLunaBlue);
        using Bitmap luna = PaintForm();
        ApplyMode(PaletteMode.WindowsXPZune);
        using Bitmap zune = PaintForm();
        AssertCloseButton(zune, Color.FromArgb(222, 53, 24), "Zune");
        Assert.That(BitmapsEqual(luna, zune), Is.False);
    }

    [Test]
    public void LunaBlue_HelpButtonPaintsMsstylesFaceAndWhiteGlyph()
    {
        ApplyMode(PaletteMode.WindowsXPLunaBlue);
        using Bitmap luna = PaintHelpForm();
        AssertHelpButton(luna, "Luna Blue");
    }

    [Test]
    public void Zune_HelpButtonPaintsMsstylesFaceAndDiffersFromLunaBlue()
    {
        ApplyMode(PaletteMode.WindowsXPLunaBlue);
        using Bitmap luna = PaintHelpForm();
        ApplyMode(PaletteMode.WindowsXPZune);
        using Bitmap zune = PaintHelpForm();
        AssertHelpButton(zune, "Zune");
        Assert.That(BitmapsEqual(luna, zune), Is.False);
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

    private static Bitmap PaintCheckBox()
    {
        using var checkBox = new KryptonCheckBox
        {
            Width = 140,
            Height = 20,
            Text = "Check"
        };
        var bitmap = new Bitmap(checkBox.Width, checkBox.Height, PixelFormat.Format32bppArgb);
        checkBox.DrawToBitmap(bitmap, new Rectangle(0, 0, checkBox.Width, checkBox.Height));
        return bitmap;
    }

    private static Bitmap PaintRadio(bool enabled = true)
    {
        using var radio = new KryptonRadioButton
        {
            Width = 140,
            Height = 20,
            Text = "Radio",
            Enabled = enabled
        };
        using var form = new Form
        {
            StartPosition = FormStartPosition.Manual,
            Location = new Point(80, 80),
            ShowInTaskbar = false,
            BackColor = Color.FromArgb(236, 233, 216),
            ClientSize = new Size(radio.Width + 8, radio.Height + 8)
        };
        form.Controls.Add(radio);
        form.Show();
        Application.DoEvents();
        var bitmap = new Bitmap(radio.Width, radio.Height, PixelFormat.Format32bppArgb);
        radio.DrawToBitmap(bitmap, new Rectangle(0, 0, radio.Width, radio.Height));
        form.Controls.Remove(radio);
        form.Close();
        return bitmap;
    }

    private static Bitmap PaintForm()
    {
        using var form = new KryptonForm
        {
            Width = 320,
            Height = 180,
            Text = "XP caption",
            StartPosition = FormStartPosition.Manual,
            Location = new Point(80, 80)
        };
        form.Show();
        Application.DoEvents();
        // DrawToBitmap on KryptonForm paints the client area only. Caption chrome
        // lives in the non-client region, so PrintWindow is required for close-button samples.
        var bitmap = new Bitmap(form.Width, form.Height, PixelFormat.Format32bppArgb);
        using (Graphics graphics = Graphics.FromImage(bitmap))
        {
            IntPtr hdc = graphics.GetHdc();
            try
            {
                PrintWindow(form.Handle, hdc, 2);
            }
            finally
            {
                graphics.ReleaseHdc(hdc);
            }
        }

        form.Hide();
        return bitmap;
    }

    private static Bitmap PaintHelpForm()
    {
        using var form = new KryptonForm
        {
            Width = 320,
            Height = 180,
            Text = "XP help",
            HelpButton = true,
            MinimizeBox = false,
            MaximizeBox = false,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(80, 80)
        };
        form.Show();
        Application.DoEvents();
        var bitmap = new Bitmap(form.Width, form.Height, PixelFormat.Format32bppArgb);
        using (Graphics graphics = Graphics.FromImage(bitmap))
        {
            IntPtr hdc = graphics.GetHdc();
            try
            {
                PrintWindow(form.Handle, hdc, 2);
            }
            finally
            {
                graphics.ReleaseHdc(hdc);
            }
        }

        form.Hide();
        return bitmap;
    }

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool PrintWindow(IntPtr hwnd, IntPtr hdcBlt, uint nFlags);

    private static void AssertCheckBoxChrome(Bitmap bitmap, Color border, Color face, string theme)
    {
        Assert.That(FindPixelNear(bitmap, border, 8), Is.True, theme + " checkbox should paint the msstyles border.");
        Assert.That(FindPixelNear(bitmap, face, 8), Is.True, theme + " checkbox should paint the msstyles face.");
    }

    private static Color ProgressChunkColor(PaletteMode mode, bool vertical)
    {
        switch (mode)
        {
            case PaletteMode.WindowsXPLunaOlive:
                return Color.FromArgb(0xE3, 0x80, 0x40);
            case PaletteMode.WindowsXPLunaSilver:
                return Color.FromArgb(0x83, 0xAE, 0x76);
            case PaletteMode.WindowsXPZune:
                return Color.FromArgb(0xB9, 0x4C, 0x09);
            case PaletteMode.WindowsXPRoyale:
            case PaletteMode.WindowsXPRoyaleNoir:
                // Royale.msstyles vertical chunks reuse the Metallic green fill.
                return vertical
                    ? Color.FromArgb(0x83, 0xAE, 0x76)
                    : Color.FromArgb(0x18, 0xD9, 0x27);
            case PaletteMode.WindowsXPEmbedded:
                return Color.FromArgb(0x18, 0xD9, 0x27);
            default:
                return Color.FromArgb(0x2E, 0xD3, 0x31);
        }
    }

    private static void AssertProgressChrome(Bitmap bitmap, Color chunk, bool vertical, string theme)
    {
        Assert.That(FindPixelNear(bitmap, Color.FromArgb(0x68, 0x68, 0x68), 8), Is.True,
            theme + " progress track should paint the msstyles #686868 border.");
        Assert.That(FindPixelNear(bitmap, chunk, 18), Is.True,
            theme + " progress bar should paint the theme chunk colour.");

        bool sawChunk = false;
        bool sawGap = false;
        if (vertical)
        {
            int x = bitmap.Width / 2;
            for (int y = bitmap.Height - 5; y >= 4; y--)
            {
                Color sample = bitmap.GetPixel(x, y);
                if (IsProgressChunkPixel(sample))
                {
                    if (sawGap)
                    {
                        break;
                    }

                    sawChunk = true;
                }
                else if (sawChunk && IsProgressTrackInterior(sample))
                {
                    sawGap = true;
                }
            }
        }
        else
        {
            int y = bitmap.Height / 2;
            for (int x = 4; x < bitmap.Width - 4; x++)
            {
                Color sample = bitmap.GetPixel(x, y);
                if (IsProgressChunkPixel(sample))
                {
                    if (sawGap)
                    {
                        break;
                    }

                    sawChunk = true;
                }
                else if (sawChunk && IsProgressTrackInterior(sample))
                {
                    sawGap = true;
                }
            }
        }

        Assert.That(sawChunk, Is.True, theme + " progress fill should contain chunk pixels.");
        Assert.That(sawGap, Is.True, theme + " progress fill should leave a gap between chunks.");
    }

    private static bool IsProgressTrackInterior(Color sample) =>
        sample.R >= 220 && sample.G >= 220 && sample.B >= 220;

    private static bool IsProgressChunkPixel(Color sample)
    {
        int max = Math.Max(sample.R, Math.Max(sample.G, sample.B));
        int min = Math.Min(sample.R, Math.Min(sample.G, sample.B));
        return max - min >= 24;
    }

    private static Bitmap PaintProgress(bool vertical)
    {
        using var bar = new KryptonProgressBar
        {
            Width = vertical ? 23 : 200,
            Height = vertical ? 160 : 23,
            Minimum = 0,
            Maximum = 100,
            Value = 55,
            Orientation = vertical ? VisualOrientation.Left : VisualOrientation.Top
        };
        using var form = new Form
        {
            StartPosition = FormStartPosition.Manual,
            Location = new Point(80, 80),
            ShowInTaskbar = false,
            ClientSize = new Size(bar.Width + 8, bar.Height + 8)
        };
        form.Controls.Add(bar);
        form.Show();
        Application.DoEvents();
        var bitmap = new Bitmap(bar.Width, bar.Height, PixelFormat.Format32bppArgb);
        bar.DrawToBitmap(bitmap, new Rectangle(0, 0, bar.Width, bar.Height));
        form.Controls.Remove(bar);
        form.Close();
        return bitmap;
    }

    private static void AssertRadioChrome(Bitmap bitmap, Color ring, string theme) =>
        // The 25×25 sheet is scaled to 13×13, so the ring blends a little from 1C5180 / 21517B.
        Assert.That(FindPixelNear(bitmap, ring, 36), Is.True, theme + " radio should paint the msstyles ring.");

    private static void AssertCloseButton(Bitmap bitmap, Color face, string theme)
    {
        Assert.That(FindPixelNear(bitmap, face, 12), Is.True, theme + " close button should paint the msstyles face.");
        bool sawWhiteGlyph = false;
        for (int y = 2; y < 28 && y < bitmap.Height; y++)
        {
            for (int x = Math.Max(0, bitmap.Width - 40); x < bitmap.Width - 2; x++)
            {
                Color sample = bitmap.GetPixel(x, y);
                if (sample.R >= 250 && sample.G >= 250 && sample.B >= 250)
                {
                    sawWhiteGlyph = true;
                }
            }
        }

        Assert.That(sawWhiteGlyph, Is.True, theme + " close button should paint the extracted white glyph.");

        bool sawBlendedEdge = false;
        for (int y = 2; y < 28 && y < bitmap.Height; y++)
        {
            for (int x = Math.Max(0, bitmap.Width - 40); x < bitmap.Width - 2; x++)
            {
                Color sample = bitmap.GetPixel(x, y);
                // Face highlights stay orange (G well below R). A blended white fringe lifts G and B.
                if (sample.R >= 240 && sample.G >= 190 && sample.B >= 170
                    && (sample.G < 250 || sample.B < 250))
                {
                    sawBlendedEdge = true;
                }
            }
        }

        Assert.That(sawBlendedEdge, Is.True, theme + " close glyph should keep the extracted anti-aliased edge.");
    }

    private static void AssertHelpButton(Bitmap bitmap, string theme)
    {
        int whiteGlyphPixels = 0;
        bool sawBlendedEdge = false;
        // Help sits immediately left of close when min/max are hidden.
        for (int y = 2; y < 28 && y < bitmap.Height; y++)
        {
            for (int x = Math.Max(0, bitmap.Width - 70); x < bitmap.Width - 24; x++)
            {
                Color sample = bitmap.GetPixel(x, y);
                if (sample.R >= 240 && sample.G >= 240 && sample.B >= 240)
                {
                    whiteGlyphPixels++;
                }

                // Blue caption faces keep B well above R. A blended white fringe lifts R and G.
                if (sample.R >= 180 && sample.G >= 200 && sample.B >= 230
                    && (sample.R < 250 || sample.G < 250))
                {
                    sawBlendedEdge = true;
                }
            }
        }

        Assert.That(whiteGlyphPixels, Is.GreaterThanOrEqualTo(8), theme + " help button should paint the extracted white glyph.");
        Assert.That(sawBlendedEdge, Is.True, theme + " help glyph should keep the extracted anti-aliased edge.");
    }

    private static bool FindPixelNear(Bitmap bitmap, Color expected, int tolerance)
    {
        for (int y = 0; y < bitmap.Height; y++)
        {
            for (int x = 0; x < bitmap.Width; x++)
            {
                Color sample = bitmap.GetPixel(x, y);
                if (Math.Abs(sample.R - expected.R) <= tolerance
                    && Math.Abs(sample.G - expected.G) <= tolerance
                    && Math.Abs(sample.B - expected.B) <= tolerance)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static Color ButtonBorderColor(PaletteMode mode)
    {
        switch (mode)
        {
            case PaletteMode.WindowsXPLunaOlive:
                return Color.FromArgb(0x37, 0x62, 0x06);
            case PaletteMode.WindowsXPRoyale:
            case PaletteMode.WindowsXPRoyaleNoir:
                return Color.FromArgb(0x2D, 0x50, 0x82);
            case PaletteMode.WindowsXPZune:
            case PaletteMode.WindowsXPEmbedded:
                return Color.FromArgb(0x57, 0x57, 0x57);
            default:
                return Color.FromArgb(0x00, 0x3C, 0x74);
        }
    }

    private static Color ButtonDefaultBorderColor(PaletteMode mode) =>
        mode is PaletteMode.WindowsXPRoyale or PaletteMode.WindowsXPRoyaleNoir
            ? Color.FromArgb(0x2D, 0x56, 0xB0)
            : ButtonBorderColor(mode);

    private static Bitmap PaintButton()
    {
        using var button = new KryptonButton
        {
            Width = 90,
            Height = 23,
            Text = "OK"
        };
        using var form = new Form
        {
            StartPosition = FormStartPosition.Manual,
            Location = new Point(80, 80),
            ShowInTaskbar = false,
            ClientSize = new Size(button.Width + 8, button.Height + 8)
        };
        form.Controls.Add(button);
        form.Show();
        Application.DoEvents();
        var bitmap = new Bitmap(button.Width, button.Height, PixelFormat.Format32bppArgb);
        button.DrawToBitmap(bitmap, new Rectangle(0, 0, button.Width, button.Height));
        form.Controls.Remove(button);
        form.Close();
        return bitmap;
    }

    private static Bitmap PaintCombo()
    {
        using var combo = new KryptonComboBox
        {
            Width = 140,
            Height = 21,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        combo.Items.Add("Embedded");
        combo.SelectedIndex = 0;
        var bitmap = new Bitmap(combo.Width, combo.Height, PixelFormat.Format32bppArgb);
        combo.DrawToBitmap(bitmap, new Rectangle(0, 0, combo.Width, combo.Height));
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
