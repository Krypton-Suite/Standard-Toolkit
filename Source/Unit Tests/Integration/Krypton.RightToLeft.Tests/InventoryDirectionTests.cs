#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Reflection;
using Krypton.Docking;
using Krypton.Navigator;
using Krypton.Ribbon;
using Krypton.Toolkit;
using Krypton.Workspace;

namespace Krypton.Rtl.Tests;

/// <summary>
/// Shared directional contract for every public control that can be constructed and parented.
/// A pass here means resolved <see cref="RightToLeft"/>, layout, and a bitmap the size of the client.
/// It does not claim that chrome is mirrored.
/// </summary>
[TestFixture]
[Category("RightToLeft")]
public class InventoryDirectionTests
{
    [Test]
    public void ParameterlessControls_ResolveDirectionAndPaintTheirClient()
    {
        var failures = new List<string>();
        using var host = new Form
        {
            ShowInTaskbar = false,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-32000, -32000),
            Size = new Size(640, 480)
        };
        host.Show();

        foreach (var type in Discover())
        {
            if (!CanHost(type))
            {
                continue;
            }

            Control? control = null;
            try
            {
                control = (Control)Activator.CreateInstance(type)!;
                control.Size = new Size(120, 40);
                if (control is Label || control.GetType().Name.IndexOf("Label", StringComparison.Ordinal) >= 0)
                {
                    control.Text = "Sample";
                }
                control.RightToLeft = RightToLeft.Inherit;
                AssertDirection(control, RightToLeft.No, failures);
                host.Controls.Add(control);

                host.RightToLeft = RightToLeft.No;
                control.RightToLeft = RightToLeft.No;
                AssertDirection(control, RightToLeft.No, failures);

                control.RightToLeft = RightToLeft.Yes;
                AssertDirection(control, RightToLeft.Yes, failures);

                host.RightToLeft = RightToLeft.Yes;
                control.RightToLeft = RightToLeft.Inherit;
                AssertDirection(control, RightToLeft.Yes, failures);

                control.PerformLayout();
                if (!control.IsHandleCreated)
                {
                    _ = control.Handle;
                }

                var client = control.ClientSize;
                if (client.Width > 0 && client.Height > 0)
                {
                    using var bitmap = new Bitmap(client.Width, client.Height);
                    control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, client));
                    if (bitmap.Size != client)
                    {
                        failures.Add(type.Name + " bitmap " + bitmap.Size + " client " + client);
                    }
                }
            }
            catch (Exception exception)
            {
                failures.Add(type.Name + " " + exception.GetType().Name + ": " + exception.Message);
            }
            finally
            {
                if (control != null)
                {
                    try
                    {
                        host.Controls.Remove(control);
                        control.Dispose();
                    }
                    catch (Exception)
                    {
                        // Some composite controls reject child removal during dispose. That is not a direction result.
                    }
                }
            }
        }

        Assert.That(failures, Is.Empty, string.Join(Environment.NewLine, failures));
    }

    private static void AssertDirection(Control control, RightToLeft expected, List<string> failures)
    {
        if (control.RightToLeft != expected)
        {
            failures.Add(control.GetType().Name + " resolved " + control.RightToLeft + " expected " + expected);
        }
    }

    internal static bool CanHost(Type type)
    {
        if (type.IsAbstract || !typeof(Control).IsAssignableFrom(type))
        {
            return false;
        }

        if (typeof(Form).IsAssignableFrom(type))
        {
            return false;
        }

        if (type.Name.IndexOf("EditingControl", StringComparison.Ordinal) >= 0
            || type.Name.EndsWith("Skin", StringComparison.Ordinal)
            || type.Name == "KryptonWebBrowser")
        {
            return false;
        }

        return type.GetConstructor(Type.EmptyTypes) != null;
    }

    internal static IEnumerable<Type> Discover()
    {
        var assemblies = new[]
        {
            typeof(KryptonButton).Assembly,
            typeof(KryptonRibbon).Assembly,
            typeof(KryptonNavigator).Assembly,
            typeof(KryptonWorkspace).Assembly,
            typeof(KryptonDockingManager).Assembly
        };

        return assemblies
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => type.IsPublic && !type.IsAbstract && typeof(Control).IsAssignableFrom(type))
            .OrderBy(type => type.Name, StringComparer.Ordinal);
    }
}
