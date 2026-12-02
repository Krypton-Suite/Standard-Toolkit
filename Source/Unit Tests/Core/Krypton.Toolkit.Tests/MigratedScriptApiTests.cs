#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Reflection;
using Krypton.Test.Common;
using Krypton.Themes;
using Krypton.Toolkit;

namespace Krypton.Toolkit.Tests;

[TestFixture]
[Category("Unit")]
public class CommandLinkArrowTests
{
    [Test]
    public void DefaultArrow_Is32By32AndOpaque()
    {
        var image = CommandLinkArrowHelper.GetDefaultArrowImage();
        Assert.That(image.Width, Is.EqualTo(32));
        Assert.That(image.Height, Is.EqualTo(32));
        Assert.That(HasOpaquePixel(image), Is.True);
    }

    [Test]
    public void ResourcesArrow_Is32By32AndOpaque()
    {
        var resources = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(assembly => assembly.GetName().Name == "Krypton.Resources")
                        ?? Assembly.Load("Krypton.Resources");
        var type = resources.GetType("Krypton.Toolkit.ResourceFiles.CommandLink.CommandLinkImageResources");
        var property = type!.GetProperty("Windows_7_CommandLink_Arrow", BindingFlags.Static | BindingFlags.NonPublic);
        var image = (Bitmap)property!.GetValue(null)!;
        Assert.That(image.Width, Is.EqualTo(32));
        Assert.That(image.Height, Is.EqualTo(32));
        Assert.That(HasOpaquePixel(image), Is.True);
    }

    private static bool HasOpaquePixel(Image image)
    {
        var bitmap = image as Bitmap ?? new Bitmap(image);
        try
        {
            for (var y = 0; y < bitmap.Height; y++)
            {
                for (var x = 0; x < bitmap.Width; x++)
                {
                    if (bitmap.GetPixel(x, y).A == 255)
                    {
                        return true;
                    }
                }
            }
        }
        finally
        {
            if (!ReferenceEquals(bitmap, image))
            {
                bitmap.Dispose();
            }
        }

        return false;
    }
}

[TestFixture]
[Category("Unit")]
public class DisabledCaptionGlyphTests : KryptonTestFixture
{
    [Test]
    public void DisabledCaptionText_UsesTheThemeGrey()
    {
        AssertDisabled(new PaletteOffice2010Blue(), Color.FromArgb(205, 205, 205));
        AssertDisabled(new PaletteOffice2010Black(), Color.FromArgb(196, 196, 196));
        AssertDisabled(new PaletteOffice2013White(), Color.FromArgb(205, 205, 205));
        AssertDisabled(new PaletteOffice2013DarkGray(), Color.FromArgb(196, 196, 196));
        AssertDisabled(new PaletteMicrosoft365Blue(), Color.FromArgb(205, 205, 205));
        AssertDisabled(new PaletteMicrosoft365Black(), Color.GhostWhite);
    }

    [Test]
    public void DisabledAndNormalCloseFill_StayEmpty()
    {
        foreach (PaletteBase palette in new PaletteBase[]
                 {
                     new PaletteOffice2010Blue(),
                     new PaletteOffice2010Black(),
                     new PaletteOffice2013White(),
                     new PaletteOffice2013DarkGray(),
                     new PaletteMicrosoft365Blue(),
                     new PaletteMicrosoft365Black()
                 })
        {
            Assert.That(palette.GetBackColor1(PaletteBackStyle.ButtonFormClose, PaletteState.Disabled), Is.EqualTo(Color.Empty));
            Assert.That(palette.GetBackColor1(PaletteBackStyle.ButtonFormClose, PaletteState.Normal), Is.EqualTo(Color.Empty));
        }
    }

    private static void AssertDisabled(PaletteBase palette, Color expected)
    {
        Assert.That(palette.GetContentShortTextColor1(PaletteContentStyle.ButtonFormClose, PaletteState.Disabled), Is.EqualTo(expected));
        Assert.That(palette.GetContentShortTextColor1(PaletteContentStyle.ButtonForm, PaletteState.Disabled), Is.EqualTo(expected));
        Assert.That(palette.GetContentLongTextColor1(PaletteContentStyle.ButtonFormClose, PaletteState.Disabled), Is.EqualTo(expected));
        Assert.That(palette.GetContentLongTextColor1(PaletteContentStyle.ButtonForm, PaletteState.Disabled), Is.EqualTo(expected));
    }
}

[TestFixture]
[Category("Unit")]
public class ContextMenuSubMenuImageTests
{
    [Test]
    public void EveryConcreteTheme_ReturnsASubMenuImage()
    {
        KryptonThemeCatalog.DiscoverThemes();
        foreach (PaletteMode mode in Enum.GetValues(typeof(PaletteMode)))
        {
            if (mode == PaletteMode.Global || mode == PaletteMode.Custom)
            {
                continue;
            }

            var palette = KryptonManager.GetPaletteForMode(mode);
            var image = palette.GetContextMenuSubMenuImage();
            Assert.That(image, Is.Not.Null, mode.ToString());
        }
    }
}

[TestFixture]
[Category("Unit")]
public class RibbonOverflowGlyphTests
{
    [Test]
    public void OfficeOverflowGlyph_GrowsWithDpi()
    {
        AssertGrows(new PaletteOffice2007Blue());
        AssertGrows(new PaletteOffice2010Blue());
    }

    private static void AssertGrows(PaletteBase palette)
    {
        var redirect = new PaletteRedirect(palette);
        var general = new PaletteRibbonGeneralInheritRedirect(redirect);
        var renderer = KryptonManager.RenderStandard;
        var low = OpaqueWidth(renderer, general, PaletteRibbonShape.Office2007, 96);
        var high = OpaqueWidth(renderer, general, PaletteRibbonShape.Office2007, 192);
        Assert.That(high, Is.GreaterThan(low), palette.GetType().Name);
        Assert.That(OpaqueWidth(renderer, general, PaletteRibbonShape.Office2010, 192),
            Is.GreaterThan(OpaqueWidth(renderer, general, PaletteRibbonShape.Office2010, 96)));
    }

    private static int OpaqueWidth(IRenderer renderer, IPaletteRibbonGeneral general, PaletteRibbonShape shape, int dpi)
    {
        using var form = new Form();
        using var bitmap = new Bitmap(64, 32, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        bitmap.SetResolution(dpi, dpi);
        using var graphics = Graphics.FromImage(bitmap);
        var rect = new Rectangle(4, 8, 24, 16);
        using (var context = new RenderContext(form, graphics, rect, renderer))
        {
            renderer.RenderGlyph.DrawRibbonOverflow(shape, context, rect, general, PaletteState.Normal);
        }
        var min = bitmap.Width;
        var max = -1;
        for (var x = 0; x < bitmap.Width; x++)
        {
            for (var y = 0; y < bitmap.Height; y++)
            {
                if (bitmap.GetPixel(x, y).A <= 0)
                {
                    continue;
                }

                if (x < min)
                {
                    min = x;
                }

                if (x > max)
                {
                    max = x;
                }
            }
        }

        return max < min ? 0 : max - min + 1;
    }
}

[TestFixture]
[Category("Unit")]
public class SplitButtonTests
{
    [Test]
    public void SplitButton_IsADropButtonWithAFixedSplitter()
    {
        using var button = new KryptonSplitButton();
        Assert.That(button, Is.InstanceOf<KryptonDropButton>());
        Assert.That(button, Is.Not.InstanceOf<KryptonButton>());
        Assert.That(button.Splitter, Is.True);
        button.Splitter = false;
        Assert.That(button.Splitter, Is.True);
        Assert.That(button.Values.IsDefault, Is.True);
        var mnemonic = typeof(KryptonSplitButton).GetProperty("MnemonicPerformsDropDown", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.That(mnemonic!.GetValue(button), Is.False);
        var accessible = (AccessibleObject)typeof(KryptonSplitButton)
            .GetMethod("CreateAccessibilityInstance", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(button, null)!;
        Assert.That(accessible.Role, Is.EqualTo(AccessibleRole.SplitButton));

        var position = typeof(KryptonDropButton).GetMethod("GetPositionH", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.That(position, Is.Not.Null);
        Assert.That(position!.Invoke(button, null)!.ToString(), Is.EqualTo("Right"));
        using (var drop = new KryptonDropButton())
        {
            Assert.That(position.Invoke(drop, null)!.ToString(), Is.EqualTo("Right"));
        }

        var buttonPosition = typeof(KryptonButton).GetMethod("GetPositionH", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        using (var push = new KryptonButton())
        {
            push.ShowSplitOption = true;
            Assert.That(buttonPosition!.Invoke(push, null)!.ToString(), Is.EqualTo("Right"));
        }
    }
}

[TestFixture]
[Category("Unit")]
public class ButtonSpaceKeyTests
{
    [Test]
    public void Space_ClicksWhenTheViewIsNotHovered()
    {
        using var form = new KryptonForm
        {
            ShowInTaskbar = false,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-32000, -32000),
            Size = new Size(320, 160)
        };
        var clicks = 0;
        var button = new KryptonButton
        {
            Text = "Space target",
            Dock = DockStyle.Top,
            Height = 40
        };
        button.Click += (_, _) => clicks++;
        form.Controls.Add(button);
        form.Show();
        button.Focus();
        Application.DoEvents();

        var manager = button.ViewManager;
        Assert.That(manager, Is.Not.Null);
        Assert.That(manager!.Root, Is.Not.Null);
        Assert.That(manager.Root!.KeyController, Is.Not.Null);

        clicks = 0;
        PressSpace(manager, withActiveView: false);
        Assert.That(clicks, Is.EqualTo(1));

        clicks = 0;
        PressSpace(manager, withActiveView: true);
        Assert.That(clicks, Is.EqualTo(1));
        form.Close();
    }

    private static void PressSpace(ViewManager manager, bool withActiveView)
    {
        manager.ActiveView = withActiveView ? manager.Root : null;
        var args = new KeyEventArgs(Keys.Space);
        manager.KeyDown(args);
        manager.KeyUp(args);
    }
}

[TestFixture]
[Category("Unit")]
public class AsyncFormApiTests
{
    [Test]
    public void Net472_ExposesShowAsyncAndShowDialogAsync()
    {
        AssertHas(typeof(KryptonMessageBox), "ShowAsync");
        AssertHas(typeof(KryptonTaskDialog), "ShowDialogAsync");
        AssertHas(typeof(KryptonThemeBrowser), "ShowAsync");
        AssertHas(typeof(KryptonStringCollectionEditor), "ShowAsync");
        AssertHas(typeof(KryptonInputBox), "ShowAsync");
        AssertHas(typeof(KryptonPoweredByButton), "ShowBinaryInformationAsync");
        AssertHas(typeof(KryptonGitHubIssueReportDialog), "ShowAsync");
        AssertHas(typeof(ShellDialogWrapper), "ShowDialogAsync");
        AssertHas(typeof(KryptonColorDialog), "ShowDialogAsync");
        AssertHas(typeof(KryptonFontDialog), "ShowDialogAsync");
        AssertHas(typeof(KryptonPrintDialog), "ShowDialogAsync");
        AssertHas(typeof(Krypton.Toolkit.Utilities.KryptonExceptionDialog), "ShowAsync");
        AssertHas(typeof(Krypton.Toolkit.Utilities.KryptonComputeFileCheckSum), "ShowAsync");
        AssertHas(typeof(Krypton.Toolkit.Utilities.KryptonVerifyFileCheckSum), "ShowAsync");
        AssertHas(typeof(Krypton.Toolkit.Utilities.KryptonMessageBoxExtended), "ShowAsync");
        AssertHas(typeof(Krypton.Toolkit.Utilities.KryptonGitHubIssueReportDialog), "ShowAsync");
        AssertHas(typeof(Krypton.Toolkit.Utilities.KryptonToast), "ShowBasicNotificationWithBooleanReturnValueAsync", "ShowNotificationAsync", "ShowNotificationWithProgressBarAsync");
    }

    private static void AssertHas(Type type, params string[] names)
    {
        var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance).Select(method => method.Name).ToArray();
        foreach (var name in names)
        {
            Assert.That(methods, Does.Contain(name), type.Name);
        }
    }
}
