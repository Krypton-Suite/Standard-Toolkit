#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Ribbon;
using Krypton.Test.Common;
using Krypton.Toolkit;

namespace Krypton.Ribbon.Tests;

/// <summary>
/// Ribbon caption chrome follows a global palette change without a resize.
/// </summary>
[TestFixture]
[Category("Unit")]
public class RibbonCaptionPaletteTests : KryptonTestFixture
{
    [Test]
    public void ShownRibbon_UpdatesShapeAndIcon_WhenTheGlobalPaletteChanges()
    {
        using var manager = new KryptonManager();
        var previous = manager.GlobalPaletteMode;
        using var form = new KryptonForm
        {
            Text = "Ribbon caption palette",
            Size = new Size(900, 420),
            StartPosition = FormStartPosition.Manual,
            Location = new Point(80, 80),
            ShowIcon = true
        };
        var ribbon = new KryptonRibbon
        {
            Dock = DockStyle.Top,
            QATLocation = QATLocation.Above
        };
        ribbon.RibbonFileAppButton.AppButtonVisible = true;
        ribbon.InsertStandardQATItems();

        var tab = new KryptonRibbonTab { Text = "Home" };
        var group = new KryptonRibbonGroup { TextLine1 = "Clipboard" };
        tab.Groups.Add(group);
        ribbon.RibbonTabs.Add(tab);
        form.Controls.Add(ribbon);

        try
        {
            form.Show();
            Pump();

            manager.GlobalPaletteMode = PaletteMode.Office2007Blue;
            Pump();
            Assert.That(ribbon.StateCommon.RibbonGeneral.GetRibbonShape(), Is.EqualTo(PaletteRibbonShape.Office2007), "Office 2007 Blue uses Office2007 ribbon shape");
            Assert.That(form.AllowIconDisplay, Is.False, "Office 2007 + File app button hides the form icon without a resize");

            manager.GlobalPaletteMode = PaletteMode.Microsoft365Blue;
            Pump();
            Assert.That(ribbon.StateCommon.RibbonGeneral.GetRibbonShape(), Is.EqualTo(PaletteRibbonShape.Microsoft365), "Microsoft 365 Blue uses Microsoft365 ribbon shape");
            Assert.That(form.AllowIconDisplay, Is.True, "Microsoft 365 shows the form icon after the palette change without a resize");
            Assert.That(ribbon.QATLocation, Is.EqualTo(QATLocation.Above), "QATLocation remains Above after the palette change");
        }
        finally
        {
            manager.GlobalPaletteMode = previous;
            if (!form.IsDisposed)
            {
                form.Close();
            }
        }
    }

    private static void Pump()
    {
        for (var i = 0; i < 8; i++)
        {
            Application.DoEvents();
        }
    }
}
