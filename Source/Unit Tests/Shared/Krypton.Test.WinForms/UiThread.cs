#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2027. All rights reserved.
 */
#endregion

using System.Diagnostics;

namespace Krypton.Test.WinForms;

/// <summary>
/// Creates control handles on the test thread without an arbitrary sleep.
/// </summary>
public static class UiThread
{
    /// <summary>
    /// Forces <paramref name="control"/> to create its handle, pumping messages a bounded number of times.
    /// </summary>
    public static void EnsureHandle(Control control)
    {
        if (control == null)
        {
            throw new ArgumentNullException(nameof(control));
        }

        if (control.IsDisposed)
        {
            throw new ObjectDisposedException(control.GetType().Name);
        }

        if (!control.IsHandleCreated)
        {
            _ = control.Handle;
        }

        var remaining = 8;
        while (!control.IsHandleCreated && remaining-- > 0)
        {
            Application.DoEvents();
        }

        if (!control.IsHandleCreated)
        {
            throw new InvalidOperationException(control.GetType().Name + " did not create a window handle.");
        }
    }

    /// <summary>
    /// Pumps the message queue a fixed number of times so layout can finish.
    /// </summary>
    public static void Pump(int iterations = 4)
    {
        for (var i = 0; i < iterations; i++)
        {
            Application.DoEvents();
        }
    }

    /// <summary>
    /// Pumps messages until <paramref name="condition"/> is true or <paramref name="timeout"/> elapses.
    /// </summary>
    /// <param name="condition">The readiness or state check.</param>
    /// <param name="timeout">The maximum wait. The default is five seconds.</param>
    /// <param name="failureMessage">The timeout message when the condition stays false.</param>
    public static void WaitUntil(Func<bool> condition, TimeSpan? timeout = null, string? failureMessage = null)
    {
        if (condition == null)
        {
            throw new ArgumentNullException(nameof(condition));
        }

        var limit = timeout ?? TimeSpan.FromSeconds(5);
        var watch = Stopwatch.StartNew();
        while (!condition())
        {
            if (watch.Elapsed >= limit)
            {
                throw new TimeoutException(failureMessage ?? "The UI condition was not reached before the timeout.");
            }

            Application.DoEvents();
        }
    }
}
