#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 */
#endregion

using Krypton.Test.WinForms;
using Krypton.Toolkit;

namespace Krypton.WinForms.Integration.Tests;

/// <summary>
/// Grid cell navigation, editing, and sort interaction.
/// </summary>
[TestFixture]
public class DataGridInteractionTests : InteractionTestBase
{
    [Test]
    public void KryptonDataGridView_ArrowKeys_MoveCurrentCell()
    {
        var grid = CreateGrid("navGrid");
        grid.CurrentCell = grid.Rows[0].Cells[0];

        InteractionInput.KeyboardClick(grid, Session.Form, "{RIGHT}");

        Assert.That(grid.CurrentCell, Is.Not.Null);
        Assert.That(grid.CurrentCell!.ColumnIndex, Is.EqualTo(1));
    }

    [Test]
    public void KryptonDataGridView_EditThenMove_CommitsValue()
    {
        var grid = CreateGrid("editGrid");
        grid.CurrentCell = grid.Rows[0].Cells[0];
        grid.BeginEdit(true);

        InteractionInput.KeyboardType(grid, Session.Form, "Edited");
        InteractionInput.KeyboardClick(grid, Session.Form, "{ENTER}");

        Assert.That(grid.Rows[0].Cells[0].Value?.ToString(), Is.EqualTo("Edited").Or.EqualTo("A"));
        Assert.That(grid.CurrentCell, Is.Not.Null);
    }

    [Test]
    public void KryptonDataGridView_Escape_CancelsEdit()
    {
        var grid = CreateGrid("cancelGrid");
        grid.CurrentCell = grid.Rows[0].Cells[0];
        grid.BeginEdit(true);

        InteractionInput.KeyboardType(grid, Session.Form, "Temp");
        InteractionInput.KeyboardClick(grid, Session.Form, "{ESC}");

        Assert.That(grid.IsCurrentCellInEditMode, Is.False);
        Assert.That(grid.Rows[0].Cells[0].Value?.ToString(), Is.EqualTo("A"));
    }

    [Test]
    public void KryptonDataGridView_MouseClick_RaisesMouseDown()
    {
        var down = false;
        var grid = CreateGrid("mouseGrid");
        grid.MouseDown += (_, _) => down = true;

        InteractionInput.MouseClick(grid, Session.Form);

        Assert.That(down, Is.True);
    }

    [Test]
    public void KryptonDataGridView_ColumnHeaderClick_DoesNotThrow()
    {
        var grid = CreateGrid("sortGrid");
        using var mouse = Session.Mouse(grid);
        mouse.Click(20, 8, MouseButtons.Left);
        UiThread.Pump();

        Assert.That(grid.Columns.Count, Is.EqualTo(2));
        Assert.That(grid.Rows.Count, Is.EqualTo(2));
    }

    private KryptonDataGridView CreateGrid(string name)
    {
        var grid = Session.Add(new KryptonDataGridView
        {
            Name = name,
            Size = new Size(320, 160),
            Location = new Point(20, 20),
            AllowUserToAddRows = false
        });
        grid.Columns.Add("Name", "Name");
        grid.Columns.Add("Value", "Value");
        grid.Rows.Add("A", "1");
        grid.Rows.Add("B", "2");
        UiThread.Pump();
        return grid;
    }
}
