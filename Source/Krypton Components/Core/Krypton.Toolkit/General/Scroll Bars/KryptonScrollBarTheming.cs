#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), tobitege et al. 2027 - 2027. All rights reserved.
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Resolves whether a hosted control should use Krypton scrollbars, including the
/// Windows XP theme default that native OS bars cannot reproduce.
/// </summary>
internal static class KryptonScrollBarTheming
{
    /// <summary>
    /// Resolves the effective <c>UseKryptonScrollbars</c> value for a hosted control.
    /// An explicit local override wins. Otherwise the global flag is used, and an
    /// unset value on a Windows XP palette enables Krypton bars so the XP sprites can paint.
    /// </summary>
    /// <param name="localOverride">Per-control override, or <see langword="null"/> to inherit.</param>
    /// <param name="control">Control whose resolved palette should be inspected.</param>
    /// <returns><see langword="true"/> when Krypton scrollbars should be attached.</returns>
    internal static bool ResolveUseKryptonScrollbars(bool? localOverride, Control? control)
    {
        if (localOverride.HasValue)
        {
            return localOverride.Value;
        }

        if (KryptonManager.UseKryptonScrollbars)
        {
            return true;
        }

        return WindowsXPScrollBarArt.TryGetTheme(control, out _);
    }

    /// <summary>Returns whether <paramref name="control"/> should paint Windows XP scrollbar sprites.</summary>
    internal static bool IsWindowsXPScrollBar(Control? control) =>
        WindowsXPScrollBarArt.TryGetTheme(control, out _);
}
