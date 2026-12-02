#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Test.Common;
using Krypton.Toolkit;
using Krypton.Toolkit.Utilities;

namespace Krypton.Toolkit.Tests;

[TestFixture]
[Category("Unit")]
public class InteractiveToolTipsTests : KryptonTestFixture
{
    [Test]
    public void InteractiveToolTipSurface_IsPresent()
    {
        using var tip = new KryptonToolTip();
        using var button = new Button();
        tip.SetLinkToolTip(button, "Title", "Docs", "https://example.com");
        Assert.That(tip.GetKryptonToolTipContent(button), Is.Not.Null);

        tip.LinkClicked += (_, _) => { };
        Assert.That(tip.EnableInteractiveKeyboard, Is.False);
        tip.UseCloseTimerForInteractive = true;
        Assert.That(tip.UseCloseTimerForInteractive, Is.True);
        tip.DismissInteractiveOnTargetMouseDown = true;
        Assert.That(tip.DismissInteractiveOnTargetMouseDown, Is.True);

        using var hosted = new Panel();
        tip.ToolTipValues.HostedContent = hosted;
        Assert.That(tip.ToolTipValues.HostedContent, Is.SameAs(hosted));

        using var notify = new KryptonNotifyIcon();
        Assert.That(notify.KryptonContextMenu, Is.Null);
        Action<Control, string?> showPopupTip = notify.ShowPopupTip;
        Assert.That(showPopupTip, Is.Not.Null);

        using var html = KryptonHtmlToolTipContent.Create("Hello <a href=\"https://example.com\">link</a>");
        Assert.That(html, Is.Not.Null);
        Assert.That(html.Controls.Count, Is.GreaterThanOrEqualTo(2));
    }
}
