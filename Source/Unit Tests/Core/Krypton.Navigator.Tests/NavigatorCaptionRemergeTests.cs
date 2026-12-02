#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Reflection;
using Krypton.Navigator;
using Krypton.Navigator.Utilities;
using Krypton.Toolkit;

namespace Krypton.Navigator.Tests;

/// <summary>
/// In-process caption-tab tear-out and remerge.
/// Mouse synthesis is not used.
/// </summary>
[TestFixture]
[Category("Unit")]
public class NavigatorCaptionRemergeTests
{
    private const BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    [Test]
    public void TearOut_IsRejectedWhenDisabled_AndRemergeClosesTheEmptyWindow()
    {
        KryptonForm? form = null;
        KryptonNavigatorFormIntegrator? integrator = null;
        try
        {
            form = new KryptonForm
            {
                Text = "UnitTest-925-CaptionTabRemerge",
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.Manual,
                Location = new Point(-32000, -32000),
                Size = new Size(900, 600)
            };
            var navigator = new KryptonNavigator
            {
                Dock = DockStyle.Fill,
                AllowPageDrag = true
            };
            form.Controls.Add(navigator);
            navigator.Pages.Add(Page("Home", "page-home"));
            navigator.Pages.Add(Page("Docs", "page-docs"));
            var settings = Page("Settings", "page-settings");
            navigator.Pages.Add(settings);

            integrator = new KryptonNavigatorFormIntegrator
            {
                Form = form,
                Navigator = navigator,
                Mode = NavigatorFormIntegrationMode.CaptionIntegrated,
                AllowTearOut = true,
                CloseEmptySourceWindowAfterLastTabMoved = true,
                Enabled = true
            };

            form.Show();
            Pump(3);

            Assert.That(integrator.IsIntegrated, Is.True, "CaptionIntegrated integrator applied");
            Assert.That(navigator.Pages, Has.Count.EqualTo(3), "Source navigator starts with three pages");

            var tryTearOut = Method(integrator, "TryTearOutPages", typeof(KryptonNavigator), typeof(KryptonPageCollection), typeof(Point));
            var containsDrop = Method(integrator, "ContainsDropTarget", typeof(Point));
            var getRegistered = Method(integrator, "GetRegisteredIntegrators");
            Assert.That(tryTearOut, Is.Not.Null, "TryTearOutPages is available via reflection");
            Assert.That(containsDrop, Is.Not.Null, "ContainsDropTarget is available via reflection");
            Assert.That(getRegistered, Is.Not.Null, "GetRegisteredIntegrators is available via reflection");
            Assert.That(navigator.Pages["page-settings"], Is.SameAs(settings), "Settings page resolved by UniqueName");
            navigator.SelectedPage = settings;

            integrator.AllowTearOut = false;
            var blockedPages = new KryptonPageCollection();
            blockedPages.Add(settings);
            var blocked = (bool)tryTearOut!.Invoke(integrator, new object[] { navigator, blockedPages, new Point(400, 300) })!;
            Assert.That(blocked, Is.False, "TryTearOutPages returns false when AllowTearOut is false");
            Assert.That(navigator.Pages, Has.Count.EqualTo(3), "AllowTearOut=false does not move pages");
            Assert.That(OpenKryptonForms(), Has.Count.EqualTo(1), "AllowTearOut=false does not create a second window");
            integrator.AllowTearOut = true;

            var dragPages = new KryptonPageCollection();
            dragPages.Add(settings);
            var torn = (bool)tryTearOut.Invoke(integrator, new object[] { navigator, dragPages, new Point(400, 300) })!;
            Assert.That(torn, Is.True, "TryTearOutPages returns true for Settings");
            if (navigator.Pages.Contains(settings))
            {
                navigator.Pages.Remove(settings);
            }

            Pump(3);
            Assert.That(navigator.Pages, Has.Count.EqualTo(2), "Source navigator has two pages after tear-out");
            Assert.That(navigator.Pages.Contains(settings), Is.False, "Settings is no longer on the source navigator");

            var openAfterTear = OpenKryptonForms();
            Assert.That(openAfterTear, Has.Count.EqualTo(2), "Tear-out created a second KryptonForm");
            var tornForm = openAfterTear.First(candidate => !ReferenceEquals(candidate, form));
            Assert.That(tornForm, Is.Not.Null, "Torn KryptonForm resolved");

            KryptonNavigatorFormIntegrator? tornIntegrator = null;
            KryptonNavigator? tornNavigator = null;
            foreach (var item in (System.Collections.IEnumerable)getRegistered!.Invoke(integrator, null)!)
            {
                if (item is KryptonNavigatorFormIntegrator registered
                    && registered.Navigator != null
                    && !ReferenceEquals(registered.Navigator, navigator))
                {
                    tornIntegrator = registered;
                    tornNavigator = registered.Navigator;
                    break;
                }
            }

            Assert.That(tornIntegrator, Is.Not.Null, "Torn integrator is registered");
            Assert.That(tornNavigator, Is.Not.Null, "Torn navigator resolved");
            Assert.That(tornNavigator!.Pages, Has.Count.EqualTo(1), "Torn navigator hosts the Settings page");
            Assert.That(tornNavigator.Pages[0].UniqueName, Is.EqualTo("page-settings"), "Torn page UniqueName is Settings");

            var notify = tornIntegrator!.GetType().GetField("_captionDragNotify", InstanceFlags)?.GetValue(tornIntegrator);
            Assert.That(notify, Is.Not.Null, "Torn CaptionIntegrated host has NavigatorCaptionDragPageNotify");
            var notifyType = notify!.GetType();
            var remergePages = new KryptonPageCollection();
            remergePages.Add(tornNavigator.Pages[0]);
            notifyType.GetField("_sourceNavigator", InstanceFlags)!.SetValue(notify, tornNavigator);
            notifyType.GetField("_draggingPages", InstanceFlags)!.SetValue(notify, remergePages);
            notifyType.GetField("_sourceForm", InstanceFlags)!.SetValue(notify, tornForm);

            var clientCenter = new Point(form.ClientSize.Width / 2, form.ClientSize.Height / 2);
            var dropPoint = form.PointToScreen(clientCenter);
            if (!(bool)containsDrop!.Invoke(integrator, new object[] { dropPoint })!)
            {
                dropPoint = new Point(form.Bounds.X + 80, form.Bounds.Y + 40);
            }

            Assert.That((bool)containsDrop.Invoke(integrator, new object[] { dropPoint })!, Is.True, "Source integrator drop rect contains the remerge point");
            var dropped = (bool)notifyType.GetMethod("PageDragEnd")!.Invoke(notify, new object[] { tornNavigator, new PointEventArgs(dropPoint) })!;
            Assert.That(dropped, Is.True, "PageDragEnd remerges Settings onto the source window");
            foreach (KryptonPage page in remergePages)
            {
                if (tornNavigator.Pages.Contains(page))
                {
                    tornNavigator.Pages.Remove(page);
                }
            }

            Pump(8);
            Assert.That(navigator.Pages, Has.Count.EqualTo(3), "Source navigator has three pages after remerge");
            Assert.That(navigator.Pages.Contains(settings), Is.True, "Settings is back on the source navigator");
            Assert.That(tornForm.IsDisposed || !tornForm.Visible, Is.True, "Empty torn window closed after last tab moved");
            Assert.That(OpenKryptonForms(), Has.Count.EqualTo(1), "Remerge leaves a single KryptonForm");
        }
        finally
        {
            integrator?.Dispose();

            CloseOpenForms();
        }
    }

    private static KryptonPage Page(string text, string uniqueName) =>
        new KryptonPage
        {
            Text = text,
            UniqueName = uniqueName
        };

    private static MethodInfo? Method(object target, string name, params Type[] types) =>
        types.Length == 0
            ? target.GetType().GetMethod(name, InstanceFlags)
            : target.GetType().GetMethod(name, InstanceFlags, null, types, null);

    private static List<KryptonForm> OpenKryptonForms()
    {
        var list = new List<KryptonForm>();
        foreach (Form open in Application.OpenForms)
        {
            if (open is KryptonForm form && !form.IsDisposed)
            {
                list.Add(form);
            }
        }

        return list;
    }

    private static void CloseOpenForms()
    {
        var open = new List<Form>();
        foreach (Form form in Application.OpenForms)
        {
            open.Add(form);
        }

        foreach (var form in open)
        {
            if (!form.IsDisposed)
            {
                try
                {
                    form.Close();
                    form.Dispose();
                }
                catch (Exception)
                {
                    // A form that is already closing should not hide an earlier assertion.
                }
            }
        }
    }

    private static void Pump(int times)
    {
        for (var i = 0; i < times; i++)
        {
            Application.DoEvents();
        }
    }
}
