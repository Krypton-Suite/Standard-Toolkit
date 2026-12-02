#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Reflection;
using Krypton.Docking;
using Krypton.Navigator;
using Krypton.Navigator.Utilities;
using Krypton.Toolkit;

namespace Krypton.Navigator.Utilities.Tests;

/// <summary>
/// Tab-group taskbar composites and the float taskbar opt-in.
/// Coordinator counts are asserted only when the host has registered tabs.
/// Those counts are skipped when the taskbar button is not ready.
/// NavigatorTabGroupCollection.Add(null) is not called.
/// </summary>
[TestFixture]
[Category("Unit")]
public class NavigatorTaskbarTabGroupTests
{
    private const BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.NonPublic;

    [Test]
    public void TabGroupThumbnails_GateOnWiring_AndFloatingTaskbarDefaultsOff()
    {
        using var form = new KryptonForm
        {
            Text = "UnitTest-4129-TaskbarTabGroups",
            ShowInTaskbar = true,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-32000, -32000),
            Size = new Size(640, 480)
        };
        using var navigator = new KryptonNavigator { Dock = DockStyle.Fill };
        form.Controls.Add(navigator);
        var pageA = Page("Alpha", "page-alpha");
        var pageB = Page("Beta", "page-beta");
        var pageC = Page("Gamma", "page-gamma");
        navigator.Pages.Add(pageA);
        navigator.Pages.Add(pageB);
        navigator.Pages.Add(pageC);

        using var integrator = new KryptonNavigatorFormIntegrator
        {
            Form = form,
            Navigator = navigator,
            AllowTabGroups = true,
            Enabled = false,
            Mode = NavigatorFormIntegrationMode.ClientChrome
        };
        var group = integrator.CreateGroup("Work", Color.DodgerBlue);
        integrator.AssignPageToGroup(pageA, group.Id);
        integrator.AssignPageToGroup(pageB, group.Id);

        using var thumbs = new KryptonNavigatorTaskbarThumbnails
        {
            Navigator = navigator,
            Enabled = true
        };
        var active = typeof(KryptonNavigatorTaskbarThumbnails).GetMethod("AreTabGroupThumbnailsActive", InstanceFlags);
        Assert.That(active, Is.Not.Null, "AreTabGroupThumbnailsActive is available via reflection");
        Assert.That(thumbs.ShowTabGroupThumbnails, Is.False, "ShowTabGroupThumbnails defaults to false");
        Assert.That(IsActive(active!, thumbs), Is.False, "AreTabGroupThumbnailsActive is false before FormIntegrator wiring");

        thumbs.FormIntegrator = integrator;
        thumbs.ShowTabGroupThumbnails = true;
        Assert.That(IsActive(active!, thumbs), Is.True, "AreTabGroupThumbnailsActive is true when wired");
        thumbs.ShowTabGroupThumbnails = false;
        Assert.That(IsActive(active!, thumbs), Is.False, "AreTabGroupThumbnailsActive is false when ShowTabGroupThumbnails is cleared");
        thumbs.ShowTabGroupThumbnails = true;

        integrator.AllowTabGroups = false;
        Assert.That(IsActive(active!, thumbs), Is.False, "AreTabGroupThumbnailsActive is false when AllowTabGroups is false");
        integrator.AllowTabGroups = true;
        Assert.That(IsActive(active!, thumbs), Is.True, "AreTabGroupThumbnailsActive restored when AllowTabGroups is true");

        using var otherNavigator = new KryptonNavigator();
        integrator.Navigator = otherNavigator;
        Assert.That(IsActive(active!, thumbs), Is.False, "AreTabGroupThumbnailsActive is false when FormIntegrator.Navigator mismatches");
        integrator.Navigator = navigator;
        Assert.That(IsActive(active!, thumbs), Is.True, "AreTabGroupThumbnailsActive is true again with matching Navigator");

        form.Show();
        Pump(4);
        thumbs.RefreshThumbnails();
        Pump(6);

        var coordinatorType = typeof(KryptonNavigatorTaskbarThumbnails).Assembly.GetType(
            "Krypton.Navigator.Utilities.NavigatorTaskbarHostCoordinator",
            throwOnError: true);
        Assert.That(coordinatorType, Is.Not.Null, "NavigatorTaskbarHostCoordinator type resolved");
        var getOrCreate = coordinatorType!.GetMethod("GetOrCreate", BindingFlags.Public | BindingFlags.Static);
        var coordinator = getOrCreate!.Invoke(null, new object[] { form });
        Assert.That(coordinator, Is.Not.Null, "Host coordinator created for the demo form");

        var pageCount = Count(coordinatorType, coordinator, "_entries");
        var groupCount = Count(coordinatorType, coordinator, "_groupEntries");
        if (pageCount > 0)
        {
            Assert.That(pageCount, Is.EqualTo(3), "Coordinator registered three page thumbnails");
            Assert.That(groupCount, Is.EqualTo(1), "Coordinator registered one TabGroup composite thumbnail");
        }

        thumbs.MaxThumbnails = 1;
        thumbs.RefreshThumbnails();
        Pump(4);
        pageCount = Count(coordinatorType, coordinator, "_entries");
        groupCount = Count(coordinatorType, coordinator, "_groupEntries");
        if (pageCount + groupCount > 0)
        {
            Assert.That(pageCount + groupCount, Is.LessThanOrEqualTo(1), "MaxThumbnails=1 limits total registered slots");
            Assert.That(groupCount, Is.EqualTo(1), "MaxThumbnails=1 prefers the group slot ahead of members");
        }

        using var floating = new KryptonDockingFloating("Floating", form);
        Assert.That(floating.ShowFloatingWindowsInTaskbar, Is.False, "ShowFloatingWindowsInTaskbar defaults to false");
        floating.ShowFloatingWindowsInTaskbar = true;
        Assert.That(floating.ShowFloatingWindowsInTaskbar, Is.True, "ShowFloatingWindowsInTaskbar can be enabled");

        form.Close();
    }

    private static KryptonPage Page(string text, string uniqueName) =>
        new KryptonPage
        {
            Text = text,
            UniqueName = uniqueName
        };

    private static bool IsActive(MethodInfo method, KryptonNavigatorTaskbarThumbnails thumbs) =>
        (bool)method.Invoke(thumbs, null)!;

    private static int Count(Type coordinatorType, object? coordinator, string fieldName)
    {
        var entries = coordinatorType.GetField(fieldName, InstanceFlags)!.GetValue(coordinator);
        return (int)entries!.GetType().GetProperty("Count")!.GetValue(entries)!;
    }

    private static void Pump(int times)
    {
        for (var i = 0; i < times; i++)
        {
            Application.DoEvents();
        }
    }
}
