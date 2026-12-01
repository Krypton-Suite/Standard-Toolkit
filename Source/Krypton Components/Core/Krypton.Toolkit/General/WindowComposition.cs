#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Windows version used to choose a composition backend. Tests supply their own values.
/// </summary>
public readonly struct WindowCompositionEnvironment
{
    /// <summary>Windows 10 1803, the first build with the legacy Acrylic accent policy.</summary>
    public const int LegacyAcrylicMinimumBuild = 17134;

    /// <summary>Windows 11 21H2. System backdrop is not available on this release.</summary>
    public const int Windows11MinimumBuild = 22000;

    /// <summary>Windows 11 22H2, the first build with <c>DWMWA_SYSTEMBACKDROP_TYPE</c>.</summary>
    public const int SystemBackdropMinimumBuild = 22621;

    /// <summary>Windows 10 2004, the first build where immersive dark mode is attribute 20.</summary>
    public const int ImmersiveDarkTitleBarMinimumBuild = 19041;

    /// <summary>Creates an environment snapshot.</summary>
    public WindowCompositionEnvironment(int major, int minor, int build)
    {
        Major = major;
        Minor = minor;
        Build = build;
    }

    /// <summary>Windows major version from <c>RtlGetVersion</c>.</summary>
    public int Major { get; }

    /// <summary>Windows minor version from <c>RtlGetVersion</c>.</summary>
    public int Minor { get; }

    /// <summary>Windows build number from <c>RtlGetVersion</c>.</summary>
    public int Build { get; }

    /// <summary>The operating system this process is running on.</summary>
    public static WindowCompositionEnvironment Current =>
        new WindowCompositionEnvironment(
            OSUtilities.OsVersionInfo.MajorVersion,
            OSUtilities.OsVersionInfo.MinorVersion,
            OSUtilities.OsVersionInfo.BuildNumber);
}

/// <summary>
/// Result of choosing a backend for one backdrop on one operating system.
/// </summary>
public sealed class WindowCompositionDecision
{
    internal WindowCompositionDecision(
        WindowBackdropType requested,
        WindowCompositionBackend backend,
        WindowCompositionFallback fallback,
        bool supportsTintOpacity,
        string reason)
    {
        Requested = requested;
        Backend = backend;
        Fallback = fallback;
        SupportsTintOpacity = supportsTintOpacity;
        Reason = reason ?? string.Empty;
    }

    /// <summary>The material that was evaluated.</summary>
    public WindowBackdropType Requested { get; }

    /// <summary>The native backend to call. <see cref="WindowCompositionBackend.None"/> when the material cannot be applied.</summary>
    public WindowCompositionBackend Backend { get; }

    /// <summary>Why the material cannot be applied, or <see cref="WindowCompositionFallback.None"/>.</summary>
    public WindowCompositionFallback Fallback { get; }

    /// <summary><see langword="true"/> when <see cref="Backend"/> is not <see cref="WindowCompositionBackend.None"/>.</summary>
    public bool IsSupported => Backend != WindowCompositionBackend.None || Requested == WindowBackdropType.None;

    /// <summary>
    /// <see langword="true"/> only for legacy Acrylic.
    /// Mica, Mica Alt, and Desktop Acrylic do not accept an opacity.
    /// </summary>
    public bool SupportsTintOpacity { get; }

    /// <summary>Short explanation suitable for a diagnostics pane.</summary>
    public string Reason { get; }
}

/// <summary>
/// Last composition result for one window. A successful native code does not guarantee the material is visible.
/// </summary>
public sealed class WindowCompositionDiagnostics
{
    /// <summary>Material last requested.</summary>
    public WindowBackdropType Requested { get; internal set; }

    /// <summary>Backend last selected.</summary>
    public WindowCompositionBackend Backend { get; internal set; }

    /// <summary>Fallback in force, if any.</summary>
    public WindowCompositionFallback Fallback { get; internal set; }

    /// <summary><see langword="true"/> when the native call was accepted.</summary>
    public bool IsApplied { get; internal set; }

    /// <summary>Raw native code from the last backdrop call. Zero is success for DWM. For legacy Acrylic, nonzero is success and is stored as returned.</summary>
    public int NativeResult { get; internal set; }

    /// <summary><see langword="true"/> when the active backend honours tint opacity.</summary>
    public bool SupportsTintOpacity { get; internal set; }

    /// <summary>Caption strategy for the current request.</summary>
    public CaptionComposition Caption { get; internal set; }

    /// <summary><see langword="true"/> when a backdrop replaced the macOS palette accent blur on this window.</summary>
    public bool MacOsAccentOverridden { get; internal set; }

    /// <summary>Extra detail: design mode, dark-title-bar skip, HRESULT text, or the policy reason.</summary>
    public string Detail { get; internal set; } = string.Empty;

    /// <summary>Marks that macOS accent blur was cleared so this backdrop could own the accent policy.</summary>
    public void NoteMacOsAccentOverridden() => MacOsAccentOverridden = true;

    internal void NoteCaptionOpaqueFallback()
    {
        Caption = CaptionComposition.OpaqueChrome;
        Detail = "The caption could not be left transparent, so Krypton chrome stayed opaque.";
    }

    /// <summary>Multi-line text for a diagnostics surface.</summary>
    public override string ToString() =>
        "Requested: " + Requested + Environment.NewLine
        + "Backend: " + Backend + Environment.NewLine
        + "Applied: " + IsApplied + Environment.NewLine
        + "Fallback: " + Fallback + Environment.NewLine
        + "Tint opacity honoured: " + SupportsTintOpacity + Environment.NewLine
        + "Caption: " + Caption + Environment.NewLine
        + "Native result: " + NativeResult + Environment.NewLine
        + "macOS accent overridden: " + MacOsAccentOverridden + Environment.NewLine
        + Detail;
}

/// <summary>
/// Values passed to <see cref="WindowCompositionController.Apply"/> and <see cref="KryptonWindowComposition.TryApply"/>.
/// </summary>
public sealed class WindowBackdropRequest
{
    /// <summary>Creates a request for no backdrop and an unchanged title bar.</summary>
    public WindowBackdropRequest()
    {
        TintOpacityPercent = AcrylicValues.DefaultTintOpacityPercent;
    }

    /// <summary>Material to apply.</summary>
    public WindowBackdropType Backdrop { get; set; }

    /// <summary>Legacy Acrylic tint. Ignored by system backdrops. <see cref="Color.Transparent"/> uses white RGB.</summary>
    public Color TintColor { get; set; }

    /// <summary>Legacy Acrylic alpha, 0 to 100. Ignored by system backdrops.</summary>
    public int TintOpacityPercent { get; set; }

    /// <summary>Immersive title-bar request. Not implied by <see cref="Backdrop"/>.</summary>
    public WindowTitleBarTheme TitleBarTheme { get; set; }

    /// <summary>Ask custom chrome to leave the caption band unpainted when a backdrop is applied.</summary>
    public bool ExtendIntoCaption { get; set; }

    /// <summary>Returns a copy so a later property change does not alter a stored request.</summary>
    public WindowBackdropRequest Copy()
    {
        return new WindowBackdropRequest
        {
            Backdrop = Backdrop,
            TintColor = TintColor,
            TintOpacityPercent = TintOpacityPercent,
            TitleBarTheme = TitleBarTheme,
            ExtendIntoCaption = ExtendIntoCaption
        };
    }
}

/// <summary>
/// One native composition call, normalised so <see cref="Succeeded"/> is the only success test.
/// </summary>
public readonly struct WindowCompositionNativeResult
{
    /// <summary>Creates a result.</summary>
    public WindowCompositionNativeResult(int code, bool succeeded)
    {
        Code = code;
        Succeeded = succeeded;
    }

    /// <summary>Raw native code.</summary>
    public int Code { get; }

    /// <summary><see langword="true"/> when the API accepted the call.</summary>
    public bool Succeeded { get; }
}

/// <summary>
/// Native composition operations. Unit tests supply a fake. Production uses <see cref="DwmWindowCompositionNative"/>.
/// </summary>
public interface IWindowCompositionNative
{
    /// <summary>Sets <c>DWMWA_SYSTEMBACKDROP_TYPE</c>. <paramref name="backdropType"/> is a <c>DWMSBT_*</c> value.</summary>
    WindowCompositionNativeResult SetSystemBackdrop(IntPtr hwnd, int backdropType);

    /// <summary>Sets <c>DWMWA_USE_IMMERSIVE_DARK_MODE</c>.</summary>
    WindowCompositionNativeResult SetImmersiveDarkTitleBar(IntPtr hwnd, bool dark);

    /// <summary>Applies or clears the legacy Acrylic accent policy. <paramref name="abgrTint"/> is ignored when <paramref name="enabled"/> is false.</summary>
    WindowCompositionNativeResult SetLegacyAcrylic(IntPtr hwnd, bool enabled, int abgrTint);
}

/// <summary>
/// Chooses a composition backend from a Windows build and a requested material.
/// </summary>
public static class WindowCompositionPolicy
{
    /// <summary>
    /// Selects the backend for <paramref name="backdrop"/> on <paramref name="environment"/>.
    /// </summary>
    public static WindowCompositionDecision Select(WindowCompositionEnvironment environment, WindowBackdropType backdrop)
    {
        if (backdrop == WindowBackdropType.None)
        {
            return new WindowCompositionDecision(
                backdrop,
                WindowCompositionBackend.None,
                WindowCompositionFallback.None,
                false,
                "No backdrop is requested. The window keeps its palette background.");
        }

        if (!Enum.IsDefined(typeof(WindowBackdropType), backdrop))
        {
            return new WindowCompositionDecision(
                backdrop,
                WindowCompositionBackend.None,
                WindowCompositionFallback.UnsupportedBuild,
                false,
                "The backdrop value is not a known material.");
        }

        if (environment.Major < 10)
        {
            return new WindowCompositionDecision(
                backdrop,
                WindowCompositionBackend.None,
                WindowCompositionFallback.UnsupportedOperatingSystem,
                false,
                "Windows 7, Windows 8, and Windows 8.1 have no Acrylic or Mica composition. The window keeps its palette background.");
        }

        if (backdrop == WindowBackdropType.Acrylic)
        {
            if (environment.Build >= WindowCompositionEnvironment.LegacyAcrylicMinimumBuild)
            {
                return new WindowCompositionDecision(
                    backdrop,
                    WindowCompositionBackend.LegacyAcrylic,
                    WindowCompositionFallback.None,
                    true,
                    "Legacy Acrylic uses the Windows 10 accent policy. Tint colour and tint opacity percent are applied. This is not Windows 11 Desktop Acrylic.");
            }

            return new WindowCompositionDecision(
                backdrop,
                WindowCompositionBackend.None,
                WindowCompositionFallback.UnsupportedBuild,
                false,
                "Legacy Acrylic requires Windows 10 version 1803 (build 17134) or later.");
        }

        if (environment.Build >= WindowCompositionEnvironment.SystemBackdropMinimumBuild)
        {
            return new WindowCompositionDecision(
                backdrop,
                WindowCompositionBackend.SystemBackdrop,
                WindowCompositionFallback.None,
                false,
                SystemBackdropReason(backdrop));
        }

        if (environment.Build >= WindowCompositionEnvironment.Windows11MinimumBuild)
        {
            return new WindowCompositionDecision(
                backdrop,
                WindowCompositionBackend.None,
                WindowCompositionFallback.UnsupportedBuild,
                false,
                "Windows 11 21H2 (builds 22000 through 22620) has no system backdrop. Mica, Mica Alt, and Desktop Acrylic are unavailable. Legacy Acrylic is available.");
        }

        return new WindowCompositionDecision(
            backdrop,
            WindowCompositionBackend.None,
            WindowCompositionFallback.UnsupportedBuild,
            false,
            "Mica, Mica Alt, and Desktop Acrylic require Windows 11 22H2 (build 22621) or later.");
    }

    /// <summary>
    /// Caption strategy. An unapplied backdrop does not request a transparent caption.
    /// </summary>
    public static CaptionComposition DecideCaption(bool extendIntoCaption, bool applied, WindowCompositionBackend backend)
    {
        if (!extendIntoCaption || !applied || backend == WindowCompositionBackend.None)
        {
            return CaptionComposition.NotRequested;
        }

        return CaptionComposition.BackdropCaption;
    }

    /// <summary>
    /// <see langword="true"/> when <c>DWMWA_USE_IMMERSIVE_DARK_MODE</c> (attribute 20) exists.
    /// </summary>
    public static bool SupportsImmersiveDarkTitleBar(WindowCompositionEnvironment environment) =>
        environment.Major >= 10 && environment.Build >= WindowCompositionEnvironment.ImmersiveDarkTitleBarMinimumBuild;

    /// <summary>
    /// <see langword="true"/> when the surface should be treated as dark. Matches the toolkit luminance test.
    /// </summary>
    public static bool PaletteIsDark(Color surface) => !surface.IsEmpty && surface.GetBrightness() < 0.5f;

    /// <summary>
    /// Builds the ABGR tint used by the legacy Acrylic accent policy.
    /// <paramref name="opacityPercent"/> is the alpha. The colour's own alpha is not used.
    /// <see cref="Color.Empty"/> and <see cref="Color.Transparent"/> use white RGB.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The percent is outside 0 to 100.</exception>
    public static int ToAbgr(Color color, int opacityPercent)
    {
        if (opacityPercent < 0 || opacityPercent > 100)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(opacityPercent), opacityPercent, "Tint opacity percent must be between 0 and 100.");
        }

        int alpha = (int)Math.Round(opacityPercent * 255.0 / 100.0);
        Color rgb = color.IsEmpty || color.ToArgb() == Color.Transparent.ToArgb()
            ? Color.White
            : Color.FromArgb(255, color);
        return (alpha << 24) | (rgb.B << 16) | (rgb.G << 8) | rgb.R;
    }

    /// <summary><c>DWMSBT_*</c> value for a system material, or 1 (<c>DWMSBT_NONE</c>) for anything else.</summary>
    public static int ToSystemBackdropValue(WindowBackdropType backdrop)
    {
        switch (backdrop)
        {
            case WindowBackdropType.Mica:
                return (int)PI.Dwm.DWMSYSTEMBACKDROPTYPE.DWMSBT_MAINWINDOW;
            case WindowBackdropType.DesktopAcrylic:
                return (int)PI.Dwm.DWMSYSTEMBACKDROPTYPE.DWMSBT_TRANSIENTWINDOW;
            case WindowBackdropType.MicaAlt:
                return (int)PI.Dwm.DWMSYSTEMBACKDROPTYPE.DWMSBT_TABBEDWINDOW;
            default:
                return (int)PI.Dwm.DWMSYSTEMBACKDROPTYPE.DWMSBT_NONE;
        }
    }

    private static string SystemBackdropReason(WindowBackdropType backdrop)
    {
        switch (backdrop)
        {
            case WindowBackdropType.Mica:
                return "Mica is a Windows 11 system backdrop. Windows paints the material. Tint and opacity are not applied.";
            case WindowBackdropType.MicaAlt:
                return "Mica Alt is a Windows 11 system backdrop. Windows paints the material. Tint and opacity are not applied.";
            case WindowBackdropType.DesktopAcrylic:
                return "Desktop Acrylic is a Windows 11 system backdrop. Windows paints the material. Tint and opacity are not applied.";
            default:
                return "The system backdrop is not available for this material.";
        }
    }
}
