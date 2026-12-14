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
/// Calls DWM and the legacy Acrylic accent policy. Failures are returned, not thrown.
/// </summary>
public sealed class DwmWindowCompositionNative : IWindowCompositionNative
{
    /// <inheritdoc />
    public WindowCompositionNativeResult SetSystemBackdrop(IntPtr hwnd, int backdropType)
    {
        try
        {
            int code = PI.Dwm.WindowSetAttributeCode(hwnd, PI.Dwm.DWMWINDOWATTRIBUTE.SystemBackdropType, backdropType);
            return new WindowCompositionNativeResult(code, code == 0);
        }
        catch (Exception ex) when (ex is DllNotFoundException || ex is EntryPointNotFoundException)
        {
            return new WindowCompositionNativeResult(ex.HResult, false);
        }
    }

    /// <inheritdoc />
    public WindowCompositionNativeResult SetImmersiveDarkTitleBar(IntPtr hwnd, bool dark)
    {
        try
        {
            int code = PI.Dwm.WindowSetAttributeCode(
                hwnd,
                PI.Dwm.DWMWINDOWATTRIBUTE.UseImmersiveDarkMode,
                dark ? 1 : 0);
            return new WindowCompositionNativeResult(code, code == 0);
        }
        catch (Exception ex) when (ex is DllNotFoundException || ex is EntryPointNotFoundException)
        {
            return new WindowCompositionNativeResult(ex.HResult, false);
        }
    }

    /// <inheritdoc />
    public WindowCompositionNativeResult SetLegacyAcrylic(IntPtr hwnd, bool enabled, int abgrTint)
    {
        try
        {
            int code = PI.Dwm.Windows10SetAcrylic(hwnd, enabled, abgrTint);
            // SetWindowCompositionAttribute returns BOOL. Nonzero means the call was accepted.
            return new WindowCompositionNativeResult(code, code != 0);
        }
        catch (Exception ex) when (ex is DllNotFoundException || ex is EntryPointNotFoundException)
        {
            return new WindowCompositionNativeResult(ex.HResult, false);
        }
    }
}

/// <summary>
/// Applies one window's backdrop through an <see cref="IWindowCompositionNative"/>.
/// Call it on the UI thread that owns the handle.
/// </summary>
public sealed class WindowCompositionController : IDisposable
{
    private readonly IWindowCompositionNative _native;
    private readonly WindowCompositionEnvironment _environment;
    private readonly WindowCompositionDiagnostics _diagnostics;
    private IntPtr _hwnd;
    private WindowCompositionBackend _appliedBackend;
    private bool _applied;
    private bool _disposed;

    /// <summary>Creates a controller for the current operating system.</summary>
    public WindowCompositionController(IWindowCompositionNative native)
        : this(native, WindowCompositionEnvironment.Current)
    {
    }

    /// <summary>Creates a controller that selects backends with <paramref name="environment"/>.</summary>
    public WindowCompositionController(IWindowCompositionNative native, WindowCompositionEnvironment environment)
    {
        if (native == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(native));
        }

        _native = native;
        _environment = environment;
        _diagnostics = new WindowCompositionDiagnostics();
    }

    /// <summary>Latest result. The same instance is updated in place.</summary>
    public WindowCompositionDiagnostics Diagnostics => _diagnostics;

    /// <summary><see langword="true"/> when the last apply was accepted by the native API.</summary>
    public bool IsBackdropApplied => _applied;

    /// <summary>Operating system snapshot used for backend selection.</summary>
    public WindowCompositionEnvironment Environment => _environment;

    /// <summary>
    /// Applies <paramref name="request"/> to <paramref name="hwnd"/>.
    /// A zero handle records <see cref="WindowCompositionFallback.NoWindowHandle"/> and does not call native code.
    /// </summary>
    /// <param name="hwnd">Window handle. <see cref="IntPtr.Zero"/> records that there is nothing to compose.</param>
    /// <param name="request">Material, tint, title-bar theme, and caption request.</param>
    /// <param name="paletteIsDark">Used only when <see cref="WindowBackdropRequest.TitleBarTheme"/> is <see cref="WindowTitleBarTheme.MatchPalette"/>.</param>
    public bool Apply(IntPtr hwnd, WindowBackdropRequest request, bool paletteIsDark)
    {
        if (_disposed)
        {
            ThrowHelper.ThrowObjectDisposedException(nameof(WindowCompositionController));
        }

        if (request == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(request));
        }

        _hwnd = hwnd;
        WindowCompositionDecision decision = WindowCompositionPolicy.Select(_environment, request.Backdrop);
        _diagnostics.Requested = request.Backdrop;
        _diagnostics.Backend = decision.Backend;
        _diagnostics.SupportsTintOpacity = decision.SupportsTintOpacity;
        _diagnostics.MacOsAccentOverridden = false;
        _diagnostics.Detail = decision.Reason;

        if (hwnd == IntPtr.Zero)
        {
            _applied = false;
            _appliedBackend = WindowCompositionBackend.None;
            _diagnostics.IsApplied = false;
            _diagnostics.Fallback = WindowCompositionFallback.NoWindowHandle;
            _diagnostics.NativeResult = 0;
            _diagnostics.Caption = CaptionComposition.NotRequested;
            _diagnostics.Detail = "The window has no handle. Composition was not applied.";
            return false;
        }

        if (request.Backdrop == WindowBackdropType.None || decision.Backend == WindowCompositionBackend.None)
        {
            ClearNative(hwnd);
            _applied = false;
            _appliedBackend = WindowCompositionBackend.None;
            _diagnostics.IsApplied = false;
            _diagnostics.Fallback = request.Backdrop == WindowBackdropType.None
                ? WindowCompositionFallback.None
                : decision.Fallback;
            _diagnostics.NativeResult = 0;
            _diagnostics.Caption = CaptionComposition.NotRequested;
            _diagnostics.Backend = WindowCompositionBackend.None;
            return request.Backdrop == WindowBackdropType.None;
        }

        WindowCompositionNativeResult result = InvokeBackend(hwnd, request, decision);
        _diagnostics.NativeResult = result.Code;
        _diagnostics.IsApplied = result.Succeeded;
        _diagnostics.Fallback = result.Succeeded
            ? WindowCompositionFallback.None
            : WindowCompositionFallback.NativeCallFailed;
        _applied = result.Succeeded;
        _appliedBackend = result.Succeeded ? decision.Backend : WindowCompositionBackend.None;
        if (!result.Succeeded)
        {
            _diagnostics.Detail = decision.Reason + " The native call failed with code " + result.Code + ".";
            _diagnostics.Caption = CaptionComposition.NotRequested;
            return false;
        }

        ApplyTitleBar(hwnd, request, paletteIsDark);
        _diagnostics.Caption = WindowCompositionPolicy.DecideCaption(
            request.ExtendIntoCaption,
            true,
            decision.Backend);
        return true;
    }

    /// <summary>
    /// Removes a backdrop previously applied to <paramref name="hwnd"/>.
    /// Does nothing when this controller has not applied a material.
    /// </summary>
    public void Clear(IntPtr hwnd)
    {
        if (_disposed)
        {
            return;
        }

        _hwnd = hwnd;
        ClearNative(hwnd);
        _applied = false;
        _appliedBackend = WindowCompositionBackend.None;
        _diagnostics.Requested = WindowBackdropType.None;
        _diagnostics.Backend = WindowCompositionBackend.None;
        _diagnostics.Fallback = hwnd == IntPtr.Zero && _diagnostics.Fallback == WindowCompositionFallback.None
            ? WindowCompositionFallback.NoWindowHandle
            : WindowCompositionFallback.None;
        _diagnostics.IsApplied = false;
        _diagnostics.SupportsTintOpacity = false;
        _diagnostics.Caption = CaptionComposition.NotRequested;
        _diagnostics.NativeResult = 0;
        _diagnostics.Detail = "No backdrop is requested. The window keeps its palette background.";
    }

    /// <summary>Forgets the handle after it has been destroyed. Does not call native code.</summary>
    public void HandleDestroyed()
    {
        _hwnd = IntPtr.Zero;
        _applied = false;
        _appliedBackend = WindowCompositionBackend.None;
        _diagnostics.IsApplied = false;
        if (_diagnostics.Requested != WindowBackdropType.None)
        {
            _diagnostics.Fallback = WindowCompositionFallback.NoWindowHandle;
            _diagnostics.Caption = CaptionComposition.NotRequested;
            _diagnostics.Detail = "The window handle was destroyed. Composition will be applied again when the handle is recreated.";
        }
    }

    /// <summary>Records that the transparent-caption blit could not be used.</summary>
    public void NoteCaptionOpaqueFallback() => _diagnostics.NoteCaptionOpaqueFallback();

    /// <summary>Clears a still-applied backdrop, then releases this controller.</summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        if (_hwnd != IntPtr.Zero)
        {
            ClearNative(_hwnd);
        }

        _applied = false;
        _appliedBackend = WindowCompositionBackend.None;
        _hwnd = IntPtr.Zero;
    }

    private void ClearNative(IntPtr hwnd)
    {
        if (hwnd == IntPtr.Zero || _appliedBackend == WindowCompositionBackend.None)
        {
            return;
        }

        if (_appliedBackend == WindowCompositionBackend.SystemBackdrop)
        {
            _native.SetSystemBackdrop(hwnd, WindowCompositionPolicy.ToSystemBackdropValue(WindowBackdropType.None));
        }
        else if (_appliedBackend == WindowCompositionBackend.LegacyAcrylic)
        {
            _native.SetLegacyAcrylic(hwnd, false, 0);
        }
    }

    private WindowCompositionNativeResult InvokeBackend(IntPtr hwnd, WindowBackdropRequest request, WindowCompositionDecision decision)
    {
        if (decision.Backend == WindowCompositionBackend.SystemBackdrop)
        {
            return _native.SetSystemBackdrop(hwnd, WindowCompositionPolicy.ToSystemBackdropValue(request.Backdrop));
        }

        int abgr = WindowCompositionPolicy.ToAbgr(request.TintColor, request.TintOpacityPercent);
        return _native.SetLegacyAcrylic(hwnd, true, abgr);
    }

    private void ApplyTitleBar(IntPtr hwnd, WindowBackdropRequest request, bool paletteIsDark)
    {
        if (request.TitleBarTheme == WindowTitleBarTheme.Unchanged)
        {
            return;
        }

        if (!WindowCompositionPolicy.SupportsImmersiveDarkTitleBar(_environment))
        {
            _diagnostics.Detail = _diagnostics.Detail + " Immersive dark title bar is not available before Windows 10 build 19041, so the title-bar attribute was left unchanged.";
            return;
        }

        bool dark;
        switch (request.TitleBarTheme)
        {
            case WindowTitleBarTheme.Dark:
                dark = true;
                break;
            case WindowTitleBarTheme.Light:
                dark = false;
                break;
            default:
                dark = paletteIsDark;
                break;
        }

        WindowCompositionNativeResult title = _native.SetImmersiveDarkTitleBar(hwnd, dark);
        if (!title.Succeeded)
        {
            _diagnostics.Detail = _diagnostics.Detail + " Immersive title bar returned code " + title.Code + ".";
        }
    }
}
