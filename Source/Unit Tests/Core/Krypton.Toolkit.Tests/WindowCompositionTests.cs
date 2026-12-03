#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

using System.Drawing;
using Krypton.Toolkit;

namespace Krypton.Toolkit.Tests;

public sealed class WindowCompositionTests
{
    [Test]
    public void Policy_SelectsLegacyAcrylicFromWindows10_1803()
    {
        WindowCompositionDecision early = Select(10, 0, 17133, WindowBackdropType.Acrylic);
        WindowCompositionDecision acrylic = Select(10, 0, 17134, WindowBackdropType.Acrylic);
        WindowCompositionDecision windows10 = Select(10, 0, 19045, WindowBackdropType.Acrylic);

        Assert.That(early.IsSupported, Is.False);
        Assert.That(early.Fallback, Is.EqualTo(WindowCompositionFallback.UnsupportedBuild));
        Assert.That(acrylic.Backend, Is.EqualTo(WindowCompositionBackend.LegacyAcrylic));
        Assert.That(acrylic.SupportsTintOpacity, Is.True);
        Assert.That(windows10.Backend, Is.EqualTo(WindowCompositionBackend.LegacyAcrylic));
    }

    [Test]
    public void Policy_SelectsSystemBackdropOnlyFromWindows11_22H2()
    {
        WindowCompositionDecision windows10 = Select(10, 0, 19045, WindowBackdropType.Mica);
        WindowCompositionDecision windows11_21H2 = Select(10, 0, 22000, WindowBackdropType.Mica);
        WindowCompositionDecision justBefore = Select(10, 0, 22620, WindowBackdropType.DesktopAcrylic);
        WindowCompositionDecision mica = Select(10, 0, 22621, WindowBackdropType.Mica);
        WindowCompositionDecision micaAlt = Select(10, 0, 22621, WindowBackdropType.MicaAlt);
        WindowCompositionDecision desktop = Select(10, 0, 26200, WindowBackdropType.DesktopAcrylic);

        Assert.That(windows10.Fallback, Is.EqualTo(WindowCompositionFallback.UnsupportedBuild));
        Assert.That(windows11_21H2.Backend, Is.EqualTo(WindowCompositionBackend.None));
        Assert.That(windows11_21H2.Reason, Does.Contain("21H2"));
        Assert.That(justBefore.IsSupported, Is.False);
        Assert.That(mica.Backend, Is.EqualTo(WindowCompositionBackend.SystemBackdrop));
        Assert.That(mica.SupportsTintOpacity, Is.False);
        Assert.That(micaAlt.Backend, Is.EqualTo(WindowCompositionBackend.SystemBackdrop));
        Assert.That(desktop.Backend, Is.EqualTo(WindowCompositionBackend.SystemBackdrop));
        Assert.That(Select(10, 0, 22621, WindowBackdropType.Acrylic).Backend, Is.EqualTo(WindowCompositionBackend.LegacyAcrylic));
    }

    [Test]
    public void Policy_OldWindowsDoesNotClaimAcrylicOrMica()
    {
        WindowCompositionDecision windows7 = Select(6, 1, 7601, WindowBackdropType.Mica);
        WindowCompositionDecision windows8 = Select(6, 2, 9200, WindowBackdropType.Acrylic);

        Assert.That(windows7.Fallback, Is.EqualTo(WindowCompositionFallback.UnsupportedOperatingSystem));
        Assert.That(windows7.Backend, Is.EqualTo(WindowCompositionBackend.None));
        Assert.That(windows7.Reason, Does.Not.Contain("Mica is a Windows 11"));
        Assert.That(windows8.Fallback, Is.EqualTo(WindowCompositionFallback.UnsupportedOperatingSystem));
    }

    [Test]
    public void Policy_NoneIsSupportedWithoutABackend()
    {
        WindowCompositionDecision decision = Select(6, 1, 7601, WindowBackdropType.None);

        Assert.That(decision.IsSupported, Is.True);
        Assert.That(decision.Backend, Is.EqualTo(WindowCompositionBackend.None));
        Assert.That(decision.SupportsTintOpacity, Is.False);
    }

    [Test]
    public void Policy_ToAbgrUsesOpacityPercentNotColourAlpha()
    {
        int opaqueWhite = WindowCompositionPolicy.ToAbgr(Color.White, 100);
        int clearWhite = WindowCompositionPolicy.ToAbgr(Color.Transparent, 0);
        int red = WindowCompositionPolicy.ToAbgr(Color.FromArgb(10, Color.Red), 100);

        Assert.That(opaqueWhite, Is.EqualTo(unchecked((int)0xFFFFFFFF)));
        Assert.That(clearWhite, Is.EqualTo(0x00FFFFFF));
        Assert.That(red, Is.EqualTo(unchecked((int)0xFF0000FF)));
        Assert.Throws<ArgumentOutOfRangeException>(() => WindowCompositionPolicy.ToAbgr(Color.White, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => WindowCompositionPolicy.ToAbgr(Color.White, 101));
    }

    [Test]
    public void Policy_SystemBackdropValuesMatchDwmConstants()
    {
        Assert.That(WindowCompositionPolicy.ToSystemBackdropValue(WindowBackdropType.Mica), Is.EqualTo(2));
        Assert.That(WindowCompositionPolicy.ToSystemBackdropValue(WindowBackdropType.DesktopAcrylic), Is.EqualTo(3));
        Assert.That(WindowCompositionPolicy.ToSystemBackdropValue(WindowBackdropType.MicaAlt), Is.EqualTo(4));
        Assert.That(WindowCompositionPolicy.ToSystemBackdropValue(WindowBackdropType.None), Is.EqualTo(1));
    }

    [Test]
    public void Caption_IsRequestedOnlyWhenABackdropIsApplied()
    {
        Assert.That(
            WindowCompositionPolicy.DecideCaption(true, false, WindowCompositionBackend.None),
            Is.EqualTo(CaptionComposition.NotRequested));
        Assert.That(
            WindowCompositionPolicy.DecideCaption(false, true, WindowCompositionBackend.SystemBackdrop),
            Is.EqualTo(CaptionComposition.NotRequested));
        Assert.That(
            WindowCompositionPolicy.DecideCaption(true, true, WindowCompositionBackend.SystemBackdrop),
            Is.EqualTo(CaptionComposition.BackdropCaption));
    }

    [Test]
    public void AcrylicValues_DefaultsResetAndRejectBadPercents()
    {
        var values = new AcrylicValues();

        Assert.That(values.IsDefault, Is.True);
        Assert.That(values.EnableAcrylic, Is.False);
        Assert.That(values.AcrylicColor.ToArgb(), Is.EqualTo(Color.Transparent.ToArgb()));
        Assert.That(values.TintOpacityPercent, Is.EqualTo(60));

        values.EnableAcrylic = true;
        values.AcrylicColor = Color.Navy;
        values.TintOpacityPercent = 0;
        values.TintOpacityPercent = 100;
        Assert.That(values.IsDefault, Is.False);

        Assert.Throws<ArgumentOutOfRangeException>(() => values.TintOpacityPercent = -1);
        Assert.Throws<ArgumentOutOfRangeException>(() => values.TintOpacityPercent = 101);
        Assert.That(values.TintOpacityPercent, Is.EqualTo(100));

        values.Reset();
        Assert.That(values.IsDefault, Is.True);
    }

    [Test]
    public void Controller_AppliesEachSystemBackdropAndClearsIt()
    {
        var native = new FakeNative();
        using var controller = Controller(native, 10, 0, 22621);

        Assert.That(controller.Apply(new IntPtr(10), Request(WindowBackdropType.Mica), false), Is.True);
        Assert.That(native.SystemBackdrops, Is.EqualTo(new[] { 2 }));
        Assert.That(native.LegacyCalls, Is.Empty);
        Assert.That(controller.Diagnostics.Caption, Is.EqualTo(CaptionComposition.NotRequested));
        Assert.That(controller.Diagnostics.SupportsTintOpacity, Is.False);

        Assert.That(controller.Apply(new IntPtr(10), Request(WindowBackdropType.MicaAlt, extend: true), false), Is.True);
        Assert.That(controller.Apply(new IntPtr(10), Request(WindowBackdropType.DesktopAcrylic), false), Is.True);
        Assert.That(native.SystemBackdrops, Is.EqualTo(new[] { 2, 4, 3 }));
        Assert.That(controller.Diagnostics.Caption, Is.EqualTo(CaptionComposition.NotRequested));

        controller.Clear(new IntPtr(10));
        Assert.That(native.SystemBackdrops.Last(), Is.EqualTo(1));
        Assert.That(controller.IsBackdropApplied, Is.False);
    }

    [Test]
    public void Controller_UsesLegacyAcrylicAndTintOnWindows10AndWindows11_21H2()
    {
        var windows10 = new FakeNative();
        using (var controller = Controller(windows10, 10, 0, 19045))
        {
            var request = Request(WindowBackdropType.Acrylic);
            request.TintColor = Color.Red;
            request.TintOpacityPercent = 100;
            request.ExtendIntoCaption = true;
            Assert.That(controller.Apply(new IntPtr(4), request, false), Is.True);
            Assert.That(windows10.LegacyEnabled, Is.EqualTo(new[] { true }));
            Assert.That(windows10.LegacyColours, Is.EqualTo(new[] { unchecked((int)0xFF0000FF) }));
            Assert.That(controller.Diagnostics.Caption, Is.EqualTo(CaptionComposition.BackdropCaption));
        }

        var windows11 = new FakeNative();
        using (var controller = Controller(windows11, 10, 0, 22000))
        {
            Assert.That(controller.Apply(new IntPtr(4), Request(WindowBackdropType.Acrylic), false), Is.True);
            Assert.That(controller.Apply(new IntPtr(4), Request(WindowBackdropType.Mica), false), Is.False);
            Assert.That(windows11.SystemBackdrops, Is.Empty);
            Assert.That(controller.Diagnostics.Fallback, Is.EqualTo(WindowCompositionFallback.UnsupportedBuild));
            Assert.That(controller.Diagnostics.Caption, Is.EqualTo(CaptionComposition.NotRequested));
        }
    }

    [Test]
    public void Controller_DoesNotCallNativeWhenUnsupportedOrHandleIsMissing()
    {
        var native = new FakeNative();
        using var controller = Controller(native, 6, 1, 7601);

        Assert.That(controller.Apply(new IntPtr(8), Request(WindowBackdropType.Mica, extend: true), false), Is.False);
        Assert.That(controller.Apply(IntPtr.Zero, Request(WindowBackdropType.Acrylic), false), Is.False);
        Assert.That(native.SystemBackdrops, Is.Empty);
        Assert.That(native.LegacyCalls, Is.Empty);
        Assert.That(native.DarkCalls, Is.Empty);
        Assert.That(controller.Diagnostics.Fallback, Is.EqualTo(WindowCompositionFallback.NoWindowHandle));
        Assert.That(controller.Diagnostics.Caption, Is.EqualTo(CaptionComposition.NotRequested));
    }

    [Test]
    public void Controller_RecordsNativeFailureAndKeepsTheMaterialUnapplied()
    {
        var native = new FakeNative { SystemSucceeded = false, SystemCode = -2147467259 };
        using var controller = Controller(native, 10, 0, 22621);

        Assert.That(controller.Apply(new IntPtr(3), Request(WindowBackdropType.Mica), false), Is.False);
        Assert.That(controller.IsBackdropApplied, Is.False);
        Assert.That(controller.Diagnostics.Fallback, Is.EqualTo(WindowCompositionFallback.NativeCallFailed));
        Assert.That(controller.Diagnostics.NativeResult, Is.EqualTo(-2147467259));
        Assert.That(controller.Diagnostics.Caption, Is.EqualTo(CaptionComposition.NotRequested));
    }

    [Test]
    public void Controller_TitleBarThemeIsIndependentOfTheBackdrop()
    {
        var unchanged = new FakeNative();
        using (var controller = Controller(unchanged, 10, 0, 22621))
        {
            Assert.That(controller.Apply(new IntPtr(1), Request(WindowBackdropType.Mica), true), Is.True);
            Assert.That(unchanged.DarkCalls, Is.Empty);
        }

        var dark = new FakeNative();
        using (var controller = Controller(dark, 10, 0, 22621))
        {
            var request = Request(WindowBackdropType.Mica);
            request.TitleBarTheme = WindowTitleBarTheme.MatchPalette;
            Assert.That(controller.Apply(new IntPtr(1), request, true), Is.True);
            Assert.That(dark.DarkCalls, Is.EqualTo(new[] { true }));
        }

        var oldBuild = new FakeNative();
        using (var controller = Controller(oldBuild, 10, 0, 17134))
        {
            var request = Request(WindowBackdropType.Acrylic);
            request.TitleBarTheme = WindowTitleBarTheme.Dark;
            Assert.That(controller.Apply(new IntPtr(1), request, false), Is.True);
            Assert.That(oldBuild.DarkCalls, Is.Empty);
            Assert.That(oldBuild.LegacyEnabled, Is.EqualTo(new[] { true }));
            Assert.That(controller.Diagnostics.Detail, Does.Contain("19041"));
        }
    }

    [Test]
    public void Controller_DisposeClearsAndTwoControllersStayIndependent()
    {
        var first = new FakeNative();
        var second = new FakeNative();
        var left = Controller(first, 10, 0, 22621);
        var right = Controller(second, 10, 0, 19045);

        left.Apply(new IntPtr(11), Request(WindowBackdropType.Mica), false);
        right.Apply(new IntPtr(12), Request(WindowBackdropType.Acrylic), false);
        left.Dispose();

        Assert.That(first.SystemBackdrops, Is.EqualTo(new[] { 2, 1 }));
        Assert.That(second.SystemBackdrops, Is.Empty);
        Assert.That(second.LegacyEnabled, Is.EqualTo(new[] { true }));
        Assert.Throws<ObjectDisposedException>(() => left.Apply(new IntPtr(11), Request(WindowBackdropType.Mica), false));
        right.Dispose();
        Assert.That(second.LegacyEnabled, Is.EqualTo(new[] { true, false }));
    }

    [Test]
    public void Surface_BlendFollowsPaletteLuminanceAndPercents()
    {
        Color dark = AcrylicSurfaceMath.DefaultTint(Color.FromArgb(255, 20, 20, 20));
        Color light = AcrylicSurfaceMath.DefaultTint(Color.FromArgb(255, 240, 240, 240));
        Color surface = Color.FromArgb(255, 10, 20, 30);
        Color tint = Color.FromArgb(255, 200, 0, 0);

        Color none = AcrylicSurfaceMath.Blend(surface, tint, 0, 50);
        Color full = AcrylicSurfaceMath.Blend(surface, tint, 100, 100);

        Assert.That(dark.ToArgb(), Is.EqualTo(Color.FromArgb(255, 32, 32, 32).ToArgb()));
        Assert.That(light.ToArgb(), Is.EqualTo(Color.White.ToArgb()));
        Assert.That(none.R, Is.EqualTo(10));
        Assert.That(none.G, Is.EqualTo(20));
        Assert.That(none.B, Is.EqualTo(30));
        Assert.That(none.A, Is.EqualTo(128));
        Assert.That(full.ToArgb(), Is.EqualTo(Color.FromArgb(255, 200, 0, 0).ToArgb()));
        Assert.Throws<ArgumentOutOfRangeException>(() => AcrylicSurfaceMath.Blend(surface, tint, -1, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => AcrylicSurfaceMath.Blend(surface, tint, 10, 101));
    }

    [Test]
    public void Hover_EnterLeavePressAndDisabledDoNotAnimateWhenDisabled()
    {
        var hover = new AcrylicHoverController
        {
            EffectEnabled = true,
            RestPercent = 70,
            HoverPercent = 90
        };

        hover.SetDisabled(true);
        hover.Enter();
        hover.Press();
        Assert.That(hover.IsHovered, Is.False);
        Assert.That(hover.IsPressed, Is.False);
        Assert.That(hover.Tick(), Is.False);
        Assert.That(hover.CurrentPercent, Is.EqualTo(70));

        hover.SetDisabled(false);
        hover.Enter();
        Assert.That(hover.Tick(), Is.True);
        Assert.That(hover.CurrentPercent, Is.EqualTo(78));

        hover.Press();
        while (hover.Tick())
        {
        }

        Assert.That(hover.CurrentPercent, Is.EqualTo(95));
        hover.Leave();
        while (hover.Tick())
        {
        }

        Assert.That(hover.CurrentPercent, Is.EqualTo(70));
        hover.EffectEnabled = false;
        hover.Enter();
        Assert.That(hover.Tick(), Is.False);
        Assert.That(hover.CurrentPercent, Is.EqualTo(70));
        Assert.Throws<ArgumentOutOfRangeException>(() => hover.RestPercent = 101);
    }

    [Test]
    [Apartment(ApartmentState.STA)]
    public void AcrylicPanel_UsesSimulatedDefaultsAndRejectsBadPercents()
    {
        using var panel = new KryptonAcrylicPanel();

        Assert.That(panel.TintPercent, Is.EqualTo(70));
        Assert.That(panel.SurfaceOpacityPercent, Is.EqualTo(85));
        Assert.That(panel.HoverTintPercent, Is.EqualTo(90));
        Assert.That(panel.ShowNoise, Is.True);
        Assert.That(panel.EnableHoverEffect, Is.False);
        Assert.That(panel.TintColor, Is.EqualTo(Color.Empty));
        Assert.Throws<ArgumentOutOfRangeException>(() => panel.SurfaceOpacityPercent = -1);
        panel.Enabled = false;
        Assert.That(panel.Enabled, Is.False);
    }

    private static WindowCompositionDecision Select(int major, int minor, int build, WindowBackdropType backdrop) =>
        WindowCompositionPolicy.Select(new WindowCompositionEnvironment(major, minor, build), backdrop);

    private static WindowCompositionController Controller(FakeNative native, int major, int minor, int build) =>
        new WindowCompositionController(native, new WindowCompositionEnvironment(major, minor, build));

    private static WindowBackdropRequest Request(WindowBackdropType backdrop, bool extend = false) =>
        new WindowBackdropRequest
        {
            Backdrop = backdrop,
            TintOpacityPercent = 60,
            ExtendIntoCaption = extend
        };

    private sealed class FakeNative : IWindowCompositionNative
    {
        public List<int> SystemBackdrops { get; } = new List<int>();

        public List<bool> DarkCalls { get; } = new List<bool>();

        public List<bool> LegacyEnabled { get; } = new List<bool>();

        public List<int> LegacyColours { get; } = new List<int>();

        public List<string> LegacyCalls => LegacyEnabled.ConvertAll(value => value ? "on" : "off");

        public bool SystemSucceeded { get; set; } = true;

        public int SystemCode { get; set; }

        public WindowCompositionNativeResult SetSystemBackdrop(IntPtr hwnd, int backdropType)
        {
            SystemBackdrops.Add(backdropType);
            return new WindowCompositionNativeResult(SystemCode, SystemSucceeded);
        }

        public WindowCompositionNativeResult SetImmersiveDarkTitleBar(IntPtr hwnd, bool dark)
        {
            DarkCalls.Add(dark);
            return new WindowCompositionNativeResult(0, true);
        }

        public WindowCompositionNativeResult SetLegacyAcrylic(IntPtr hwnd, bool enabled, int abgrTint)
        {
            LegacyEnabled.Add(enabled);
            LegacyColours.Add(abgrTint);
            return new WindowCompositionNativeResult(1, true);
        }
    }
}
