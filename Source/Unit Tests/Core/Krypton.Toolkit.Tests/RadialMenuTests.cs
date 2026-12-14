#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.Reflection;
using Krypton.Test.Common;
using Krypton.Toolkit;
using Krypton.Toolkit.Utilities;

namespace Krypton.Toolkit.Tests;

// RadialMenuMetrics, RadialLayoutEngine.HitTest, and KryptonRadialMenu.RaiseItemClick are internal.
// Those three checks use reflection.
// Animated open/close is pumped with Application.DoEvents.
[TestFixture]
[Category("Unit")]
[NonParallelizable]
public class RadialMenuTests : KryptonTestFixture
{
    [Test]
    public void Defaults_MatchFactoryValues()
    {
        using var menu = new KryptonRadialMenu();
        var values = menu.Values;
        Assert.That(values.AnimationStyle, Is.EqualTo(KryptonRadialMenuAnimationStyle.Sweep));
        Assert.That(values.AnimationDuration, Is.EqualTo(220));
        Assert.That(values.ItemImageSize, Is.EqualTo(24));
        Assert.That(values.ShowShadow, Is.True);
        Assert.That(values.ShowOuterRingOnLeaves, Is.True);
        Assert.That(values.ShowCheckedGlyph, Is.True);
        Assert.That(values.DisplayStyle, Is.EqualTo(KryptonRadialMenuDisplayStyle.ImageAboveText));
        Assert.That(values.StartAngle, Is.EqualTo(-90f).Within(0.0001f));
        Assert.That(values.MaxVisibleItems, Is.EqualTo(0));
        Assert.That(values.HitPadding, Is.EqualTo(4f).Within(0.0001f));
        Assert.That(menu.StateCommon, Is.Not.Null);
        Assert.That(menu.StateNormal, Is.Not.Null);
        Assert.That(menu.StateTracking, Is.Not.Null);
        Assert.That(menu.StatePressed, Is.Not.Null);
        Assert.That(menu.StateDisabled, Is.Not.Null);
        Assert.That(menu.StateShadowCommon, Is.Not.Null);
        Assert.That(menu.StateShadowNormal, Is.Not.Null);
        Assert.That(menu.StateShadowTracking, Is.Not.Null);
        Assert.That(menu.StateShadowPressed, Is.Not.Null);
        Assert.That(menu.StateShadowDisabled, Is.Not.Null);
        Assert.That(values.ShadowOpacity, Is.EqualTo(0.18f).Within(0.0001f));
        Assert.That(values.Scale, Is.EqualTo(1f).Within(0.0001f));

        values.MaxVisibleItems = 4;
        Assert.That(values.MaxVisibleItems, Is.EqualTo(4));
        values.StartAngle = 0;
        Assert.That(values.StartAngle, Is.EqualTo(0f).Within(0.0001f));
    }

    [Test]
    public void Metrics_DiameterAndViewportClamp()
    {
        var metricsType = typeof(KryptonRadialMenu).Assembly.GetType("Krypton.Toolkit.Utilities.RadialMenuMetrics");
        Assert.That(metricsType, Is.Not.Null);
        var diameter = metricsType!.GetMethod("DiameterFromRadius", BindingFlags.Public | BindingFlags.Static);
        Assert.That(diameter!.Invoke(null, new object[] { 140 }), Is.EqualTo(288));

        using var menu = new KryptonRadialMenu();
        var from = metricsType.GetMethod("From", BindingFlags.Public | BindingFlags.Static);
        var fit = from!.Invoke(null, new object[] { menu.Values, 4f, new Size(400, 400) });
        var fitOuter = (int)metricsType.GetProperty("MenuRadius")!.GetValue(fit)!;
        Assert.That(fitOuter, Is.LessThanOrEqualTo(196));

        var roomy = from.Invoke(null, new object[] { menu.Values, 1f, new Size(2000, 2000) });
        var roomyOuter = (int)metricsType.GetProperty("MenuRadius")!.GetValue(roomy)!;
        Assert.That(roomyOuter, Is.EqualTo(140));
    }

    [Test]
    public void HostedControl_DefaultsHubAndItems()
    {
        using var form = CreateOffScreenForm();
        using var hosted = new KryptonRadialMenuControl();
        var values = hosted.Values;
        Assert.That(values.MenuRadius, Is.EqualTo(140));
        Assert.That(values.InnerRadius, Is.EqualTo(42));
        Assert.That(values.OuterRingThickness, Is.EqualTo(10f).Within(0.0001f));
        Assert.That(values.Scale, Is.EqualTo(1f).Within(0.0001f));
        Assert.That(values.DisplayStyle, Is.EqualTo(KryptonRadialMenuDisplayStyle.ImageAboveText));
        Assert.That(hosted.StateCommon, Is.Not.Null);
        Assert.That(values.Items, Is.Not.Null);
        Assert.That(values.HubText, Is.EqualTo("\u2630"));
        values.HubText = "Menu";
        Assert.That(values.HubText, Is.EqualTo("Menu"));
        Assert.That(values.Glyph, Is.Null);
        Assert.That(hosted.AllowMove, Is.False);
        Assert.That(hosted.IsFloating, Is.False);
        hosted.AllowMove = true;
        Assert.That(hosted.AllowMove, Is.True);
        Assert.That(hosted.Float(), Is.False);
        Assert.That(hosted.UseHub, Is.False);
        Assert.That(hosted.Expanded, Is.True);
        hosted.UseHub = true;
        Assert.That(hosted.Expanded, Is.False);
        hosted.Expand();
        Assert.That(hosted.Expanded, Is.True);
        hosted.Collapse();
        Assert.That(hosted.Expanded, Is.False);
        hosted.UseHub = false;
        Assert.That(hosted.Expanded, Is.True);
        values.Items.Add(new KryptonRadialMenuItem("HostedLeaf"));
        Assert.That(values.Items.Count, Is.EqualTo(1));
        hosted.ResetNavigation();
        form.Controls.Add(hosted);
        Application.DoEvents();
        Assert.That(hosted.Width, Is.GreaterThan(0));
        form.Controls.Remove(hosted);
    }

    [Test]
    public void HitTest_DistinguishesOuterRingFromSector()
    {
        var assembly = typeof(KryptonRadialMenu).Assembly;
        var engineType = assembly.GetType("Krypton.Toolkit.Utilities.RadialLayoutEngine");
        var sectorType = assembly.GetType("Krypton.Toolkit.Utilities.RadialSectorInfo");
        Assert.That(engineType, Is.Not.Null);
        Assert.That(sectorType, Is.Not.Null);

        var ctor = sectorType!.GetConstructor(
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
            null,
            new[] { typeof(int), typeof(float), typeof(float), typeof(float), typeof(float) },
            null);
        var sectors = Array.CreateInstance(sectorType, 2);
        sectors.SetValue(ctor!.Invoke(new object[] { 0, -90f, 180f, 140f, 42f }), 0);
        sectors.SetValue(ctor.Invoke(new object[] { 1, 90f, 180f, 140f, 42f }), 1);

        var hit = engineType!.GetMethod("HitTest", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        var center = new PointF(150, 150);
        var ring = hit!.Invoke(null, new object[]
        {
            new Point(150, 150 - 138), center, 140f, 42f, sectors, false, 0, -90f, 4f, 4f
        });
        var body = hit.Invoke(null, new object[]
        {
            new Point(150, 150 - 90), center, 140f, 42f, sectors, false, 0, -90f, 4f, 4f
        });
        Assert.That(ring!.GetType().GetProperty("Kind")!.GetValue(ring)!.ToString(), Is.EqualTo("OuterRing"));
        Assert.That(body!.GetType().GetProperty("Kind")!.GetValue(body)!.ToString(), Is.EqualTo("Sector"));
    }

    [Test]
    public void ItemClick_ChecksAndResolvesCommandImage()
    {
        using var menu = new KryptonRadialMenu();
        var itemClicks = 0;
        var leafClicks = 0;
        menu.ItemClick += (_, _) => itemClicks++;
        var leaf = new KryptonRadialMenuItem("Leaf") { CheckOnClick = true };
        leaf.Click += (_, _) => leafClicks++;
        menu.Values.Items.Add(leaf);

        var raise = typeof(KryptonRadialMenu).GetMethod(
            "RaiseItemClick",
            BindingFlags.Instance | BindingFlags.NonPublic,
            null,
            new[] { typeof(KryptonRadialMenuItemBase) },
            null);
        Assert.That(raise, Is.Not.Null);
        raise!.Invoke(menu, new object[] { leaf });
        leaf.PerformClick();
        Assert.That(itemClicks, Is.EqualTo(1));
        Assert.That(leafClicks, Is.EqualTo(1));
        Assert.That(leaf.Checked, Is.True);

        using var bmp = new Bitmap(16, 16);
        leaf.Image = bmp;
        Assert.That(leaf.ResolveImage, Is.Not.Null);

        using var command = new KryptonCommand();
        command.Text = "Cmd";
        using var commandBmp = new Bitmap(12, 12);
        command.ImageSmall = commandBmp;
        var cmdItem = new KryptonRadialMenuItem("Bound") { KryptonCommand = command };
        Assert.That(cmdItem.ResolveImage, Is.Not.Null);
        Assert.That(cmdItem.ResolveText, Is.EqualTo("Cmd"));
    }

    [Test]
    public void SliderTextAndCalendar_RoundTrip()
    {
        var slider = new KryptonRadialMenuSliderItem
        {
            Minimum = 0,
            Maximum = 100,
            Value = 10
        };
        var changes = 0;
        slider.ValueChanged += (_, _) => changes++;
        slider.SetNormalizedValue(0.5f);
        Assert.That((int)slider.Value, Is.EqualTo(50));
        Assert.That(changes, Is.GreaterThanOrEqualTo(1));

        var textItem = new KryptonRadialMenuTextItem
        {
            Label = "Note",
            Text = "Draft"
        };
        Assert.That(textItem.Label, Is.EqualTo("Note"));
        Assert.That(textItem.Text, Is.EqualTo("Draft"));

        var calendarItem = new KryptonRadialMenuCalendarItem
        {
            SelectedDate = new DateTime(2026, 8, 9)
        };
        Assert.That(calendarItem.SelectedDate.Date, Is.EqualTo(new DateTime(2026, 8, 9)));
    }

    [Test]
    public void ImportFrom_ProjectsSupportedContextMenuItems()
    {
        using var ctx = new KryptonContextMenu();
        var group = new KryptonContextMenuItems();
        group.Items.Add(new KryptonContextMenuItem("Open"));
        group.Items.Add(new KryptonContextMenuLinkLabel("Docs"));
        group.Items.Add(new KryptonContextMenuSeparator());
        group.Items.Add(new KryptonContextMenuHeading("Section"));
        group.Items.Add(new KryptonContextMenuTextBox { Text = "Hello radial" });
        var combo = new KryptonContextMenuComboBox();
        combo.Items.Add("Alpha");
        combo.Items.Add("Beta");
        group.Items.Add(combo);
        group.Items.Add(new KryptonContextMenuProgressBar { Minimum = 0, Maximum = 100, Value = 42 });
        group.Items.Add(new KryptonContextMenuMonthCalendar());
        group.Items.Add(new KryptonContextMenuColorColumns(ColorScheme.Basic16));
        ctx.Items.Add(group);

        using var imported = KryptonRadialMenu.FromContextMenu(ctx);
        var items = imported.Values.Items.Cast<KryptonRadialMenuItemBase>().ToList();
        var typeNames = items.Select(item => item.GetType().Name).ToList();
        Assert.That(typeNames, Does.Contain("KryptonRadialMenuItem"));
        Assert.That(typeNames, Does.Contain("KryptonRadialMenuColorPaletteItem"));
        Assert.That(typeNames, Does.Contain("KryptonRadialMenuTextItem"));
        Assert.That(typeNames, Does.Contain("KryptonRadialMenuCalendarItem"));
        Assert.That(items.Count, Is.EqualTo(7));

        var texts = new List<string?>();
        string? importedText = null;
        foreach (var entry in items)
        {
            switch (entry)
            {
                case KryptonRadialMenuItem item:
                    texts.Add(item.Text);
                    break;
                case KryptonRadialMenuColorPaletteItem palette:
                    texts.Add(palette.Text);
                    break;
                case KryptonRadialMenuTextItem text:
                    importedText = text.Text;
                    texts.Add(text.Label);
                    break;
                case KryptonRadialMenuCalendarItem calendar:
                    texts.Add(calendar.Text);
                    break;
            }
        }

        Assert.That(texts, Does.Contain("Open"));
        Assert.That(texts, Does.Contain("Docs"));
        Assert.That(importedText, Is.EqualTo("Hello radial"));
        Assert.That(texts.Any(text => text == "Combo" || text == "Alpha" || text == "Beta" || (text != null && text.StartsWith("Alpha", StringComparison.Ordinal))), Is.True);
        Assert.That(texts, Does.Contain("42/100"));
        Assert.That(texts, Does.Contain("Colors"));
        Assert.That(texts, Does.Contain("Date"));

        var comboRadial = items.OfType<KryptonRadialMenuItem>()
            .FirstOrDefault(item => item.Items.Count > 0 && item.Text != "Open" && item.Items[0] is KryptonRadialMenuItem child && child.Text == "Alpha");
        Assert.That(comboRadial, Is.Not.Null);
        Assert.That(comboRadial!.Items.Count, Is.EqualTo(2));
    }

    [Test]
    public void LiveSync_FollowsCollectionAndTextChanges()
    {
        using var live = new KryptonRadialMenu();
        using var liveCtx = new KryptonContextMenu();
        live.ImportFrom(liveCtx, true);
        Assert.That(live.Values.Items.Count, Is.EqualTo(0));

        var syncedSource = new KryptonContextMenuItem("Synced");
        liveCtx.Items.Add(syncedSource);
        Assert.That(live.Values.Items.Count, Is.EqualTo(1));
        var synced = (KryptonRadialMenuItem)live.Values.Items[0];
        Assert.That(synced.Text, Is.EqualTo("Synced"));

        syncedSource.Text = "Synced-Updated";
        Application.DoEvents();
        Assert.That(synced.Text, Is.EqualTo("Synced-Updated"));
    }

    [Test]
    public void PreferRadial_RegistersHookAndCachesProjection()
    {
        var previous = KryptonRadialMenuPresenter.PreferRadialContextMenus;
        try
        {
            KryptonRadialMenuPresenter.PreferRadialContextMenus = false;
            Assert.That(KryptonContextMenu.AlternativeShow, Is.Null);
            KryptonRadialMenuPresenter.PreferRadialContextMenus = true;
            Assert.That(KryptonContextMenu.AlternativeShow, Is.Not.Null);
            KryptonRadialMenuPresenter.PreferRadialContextMenus = false;
            Assert.That(KryptonContextMenu.AlternativeShow, Is.Null);

            using var menu = new KryptonContextMenu();
            menu.Items.Add(new KryptonContextMenuItem("P"));
            var first = KryptonRadialMenuPresenter.GetOrCreateProjection(menu);
            var second = KryptonRadialMenuPresenter.GetOrCreateProjection(menu);
            Assert.That(ReferenceEquals(first, second), Is.True);
            Assert.That(first.Values.Items.Count, Is.EqualTo(1));
        }
        finally
        {
            KryptonRadialMenuPresenter.PreferRadialContextMenus = previous;
        }
    }

    [Test]
    public void ShowPopup_ClosesIncludingAnimatedStyles()
    {
        using var form = CreateOffScreenForm();
        var screenPt = new Point(-31000, -31000);

        using (var popup = new KryptonRadialMenu())
        {
            popup.Values.AnimationStyle = KryptonRadialMenuAnimationStyle.None;
            popup.Values.Items.Add(new KryptonRadialMenuItem("PopupLeaf"));
            Assert.That(popup.ShowPopup(form, screenPt, false), Is.True);
            Assert.That(popup.Visible, Is.True);
            Application.DoEvents();
            popup.Close();
            Application.DoEvents();
            PumpUntil(() => !popup.Visible, 1000);
            Assert.That(popup.Visible, Is.False);
        }

        using (var animated = new KryptonRadialMenu())
        {
            animated.Values.AnimationStyle = KryptonRadialMenuAnimationStyle.FadeScale;
            animated.Values.AnimationDuration = 80;
            animated.Values.Items.Add(new KryptonRadialMenuItem("AnimLeaf"));
            Assert.That(animated.ShowPopup(form, screenPt, false), Is.True);
            Application.DoEvents();
            Assert.That(() =>
            {
                animated.Close();
                Application.DoEvents();
                PumpUntil(() => !animated.Visible, 1000);
            }, Throws.Nothing);
            Assert.That(animated.Visible, Is.False);
        }

        using var pop = new KryptonRadialMenu();
        pop.Values.AnimationStyle = KryptonRadialMenuAnimationStyle.Pop;
        pop.Values.AnimationDuration = 120;
        pop.Values.Items.Add(new KryptonRadialMenuItem("PopLeaf"));
        Assert.That(() =>
        {
            Assert.That(pop.ShowPopup(form, screenPt, true), Is.True);
            Application.DoEvents();
            PumpUntil(() => false, 50);
            pop.Close();
            Application.DoEvents();
            PumpUntil(() => !pop.Visible, 1000);
        }, Throws.Nothing);
    }

    private static Form CreateOffScreenForm()
    {
        var form = new Form
        {
            Text = "UnitTest-4172-RadialMenu",
            ShowInTaskbar = false,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-32000, -32000),
            Size = new Size(400, 300)
        };
        form.Show();
        Application.DoEvents();
        return form;
    }

    private static void PumpUntil(Func<bool> done, int timeoutMs)
    {
        var started = Environment.TickCount;
        while (!done())
        {
            if (unchecked(Environment.TickCount - started) > timeoutMs)
            {
                return;
            }

            Application.DoEvents();
        }
    }
}
