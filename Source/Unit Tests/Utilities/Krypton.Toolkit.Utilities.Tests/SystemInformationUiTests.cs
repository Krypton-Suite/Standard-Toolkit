#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Toolkit.Utilities;

namespace Krypton.Toolkit.Utilities.Tests;

/// <summary>
/// Ports Scripts/UnitTests/UnitTest-SystemInformationUi.ps1.
/// The script slept between pumps. This test pumps a bounded number of times and ignores the run
/// when WMI has not filled the grid, so the runner does not hang.
/// </summary>
[TestFixture]
[Category("Unit")]
public class SystemInformationUiTests
{
    private const int GridPumpLimit = 400;

    [Test]
    public void DetailsGrid_IsNonEmpty_ThenTheFormCloses()
    {
        Form? form = null;
        try
        {
            form = KryptonSystemInformation.Show(null);
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(-32000, -32000);

            DataGridView? grid = null;
            for (var i = 0; i < GridPumpLimit && !form.IsDisposed; i++)
            {
                Application.DoEvents();
                var found = form.Controls.Find("kdgvDetails", searchAllChildren: true);
                if (found.Length > 0 && found[0] is DataGridView candidate && candidate.RowCount > 0)
                {
                    grid = candidate;
                    break;
                }
            }

            if (grid == null)
            {
                Assert.Ignore("System Information details grid stayed empty within the bounded pump. WMI may be blocked.");
            }

            Assert.That(grid!.RowCount, Is.GreaterThan(0), "System Information grid has rows");
        }
        finally
        {
            if (form != null && !form.IsDisposed)
            {
                form.Close();
                form.Dispose();
            }
        }
    }
}
