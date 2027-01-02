#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 */
#endregion

using System.Diagnostics;
using System.Text;

namespace Krypton.Test.WinForms;

/// <summary>
/// Builds interaction-test diagnostics and optional failure screenshots of the test window.
/// </summary>
public static class InteractionDiagnostics
{
    /// <summary>
    /// Environment variable that enables HWND screenshots after a failed interaction test.
    /// </summary>
    public const string ScreenshotEnvironmentVariable = "KRYPTON_INTERACTION_SCREENSHOTS";

    /// <summary>
    /// Describes the current desktop, form, focus, and optional target control.
    /// </summary>
    public static string Describe(string testName, Form? form, Control? target, string? action)
    {
        var builder = new StringBuilder();
        builder.Append("Test=").Append(testName);
        builder.Append("; Action=").Append(action ?? "(none)");
        builder.Append("; Desktop=").Append(InteractiveDesktop.UnavailableReason() ?? "interactive");
        builder.Append("; Touch=").Append(InteractiveDesktop.TouchUnavailableReason() ?? "available");

        if (form == null)
        {
            builder.Append("; Form=(none)");
        }
        else
        {
            builder.Append("; FormVisible=").Append(form.Visible);
            builder.Append("; FormHandle=").Append(form.IsHandleCreated);
            builder.Append("; ActiveControl=").Append(form.ActiveControl?.Name ?? "(none)");
        }

        if (target != null)
        {
            builder.Append("; Control=").Append(target.GetType().Name);
            builder.Append("; Name=").Append(target.Name);
            builder.Append("; Visible=").Append(target.Visible);
            builder.Append("; Enabled=").Append(target.Enabled);
            builder.Append("; Focused=").Append(target.Focused);
            builder.Append("; Handle=").Append(target.IsHandleCreated);
            builder.Append("; Bounds=").Append(target.Bounds);
        }

        using var process = Process.GetCurrentProcess();
        builder.Append("; Session=").Append(process.SessionId);
        return builder.ToString();
    }

    /// <summary>
    /// Writes a DrawToBitmap capture of <paramref name="form"/> when screenshot collection is enabled.
    /// </summary>
    public static string? TryCaptureFailure(Form form, string testName)
    {
        if (!string.Equals(Environment.GetEnvironmentVariable(ScreenshotEnvironmentVariable), "1", StringComparison.Ordinal))
        {
            return null;
        }

        if (form == null || form.IsDisposed || !form.IsHandleCreated)
        {
            return null;
        }

        var directory = Path.Combine(TestContextDirectory(), "InteractionScreenshots");
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, Sanitize(testName) + ".png");
        using var bitmap = RenderCapture.Capture(form);
        bitmap.Save(path);
        return path;
    }

    private static string TestContextDirectory()
    {
        var configured = Environment.GetEnvironmentVariable("KRYPTON_INTERACTION_SCREENSHOT_DIR");
        return string.IsNullOrWhiteSpace(configured)
            ? Path.Combine(Path.GetTempPath(), "KryptonInteractionTests")
            : configured;
    }

    private static string Sanitize(string testName)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var chars = testName.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray();
        return new string(chars);
    }
}
