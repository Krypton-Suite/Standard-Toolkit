#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 */
#endregion

using System.Diagnostics;
using NUnit.WinForms;

namespace Krypton.Test.WinForms;

/// <summary>
/// Detects whether the current process can host genuine mouse, keyboard, and touch input.
/// </summary>
public static class InteractiveDesktop
{
    /// <summary>
    /// Returns a skip reason when the process cannot use an interactive desktop, otherwise <see langword="null"/>.
    /// </summary>
    public static string? UnavailableReason()
    {
        if (!Environment.UserInteractive || !SystemInformation.UserInteractive)
        {
            return "The process is not running on an interactive Windows desktop.";
        }

        using var process = Process.GetCurrentProcess();
        if (process.SessionId == 0)
        {
            return "The process is running in Session 0, which cannot receive genuine desktop input.";
        }

        return null;
    }

    /// <summary>
    /// Returns a skip reason when touch injection is unavailable, otherwise <see langword="null"/>.
    /// </summary>
    public static string? TouchUnavailableReason()
    {
        var desktop = UnavailableReason();
        if (desktop != null)
        {
            return desktop;
        }

        if (!TouchController.TryInitialize(out var errorCode))
        {
            return "Windows touch injection is unavailable. Win32 error: " + errorCode + ".";
        }

        return null;
    }
}
