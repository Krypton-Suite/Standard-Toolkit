#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace TestForm;

/// <summary>
/// Exercises <see cref="KryptonSpreadsheet"/> editing, formulas, formatting, sheets, and print preview (issue #4743).
/// </summary>
public partial class KryptonSpreadsheetDemo : KryptonForm
{
    private readonly KryptonManager _manager;

    public KryptonSpreadsheetDemo()
    {
        InitializeComponent();
        _manager = new KryptonManager();
        FormClosed += (sender, args) => _manager.Dispose();
    }

    private void KryptonSpreadsheetDemo_Load(object? sender, EventArgs e)
    {
        var sheet = spreadsheet.ActiveWorksheet;
        if (sheet != null)
        {
            sheet.SetValue(Cell("A1"), "Item");
            sheet.SetValue(Cell("B1"), "Qty");
            sheet.SetValue(Cell("C1"), "Price");
            sheet.SetValue(Cell("D1"), "Total");
            sheet.SetValue(Cell("A2"), "Bolts");
            sheet.SetValue(Cell("B2"), 12d);
            sheet.SetValue(Cell("C2"), 0.35d);
            sheet.SetFormula(Cell("D2"), "=B2*C2");
            sheet.SetValue(Cell("A3"), "Nuts");
            sheet.SetValue(Cell("B3"), 40d);
            sheet.SetValue(Cell("C3"), 0.12d);
            sheet.SetFormula(Cell("D3"), "=B3*C3");
            sheet.SetValue(Cell("A4"), "Washers");
            sheet.SetValue(Cell("B4"), 8d);
            sheet.SetValue(Cell("C4"), 0.08d);
            sheet.SetFormula(Cell("D4"), "=B4*C4");
            sheet.SetFormula(Cell("D5"), "=SUM(D2:D4)");
            var header = sheet.GetStyle(Cell("A1")).Clone();
            header.Bold = true;
            for (var column = 1; column <= 4; column++)
            {
                sheet.SetStyle(new KryptonSpreadsheetAddress(column, 1), header);
            }

            var money = sheet.GetStyle(Cell("C2")).Clone();
            money.NumberFormat = KryptonSpreadsheetNumberFormat.Currency(2);
            sheet.SetStyle(Cell("C2"), money);
            sheet.SetStyle(Cell("C3"), money);
            sheet.SetStyle(Cell("C4"), money);
            sheet.SetStyle(Cell("D2"), money);
            sheet.SetStyle(Cell("D3"), money);
            sheet.SetStyle(Cell("D4"), money);
            sheet.SetStyle(Cell("D5"), money);
            sheet.FreezePanes(1, 0);
        }

        spreadsheet.Workbook?.AddWorksheet("Notes").SetValue(Cell("A1"), "Switch sheets with the tabs.");
        spreadsheet.Workbook?.AcceptChanges();
    }

    private void buttonUndo_Click(object? sender, EventArgs e) => spreadsheet.Undo();

    private void buttonRedo_Click(object? sender, EventArgs e) => spreadsheet.Redo();

    private void buttonBold_Click(object? sender, EventArgs e)
    {
        var sheet = spreadsheet.ActiveWorksheet;
        var style = sheet?.GetStyle(spreadsheet.ActiveCell).Clone();
        style?.Bold = !style.Bold;
        sheet?.SetStyle(spreadsheet.ActiveCell, style);
    }

    private void buttonSort_Click(object? sender, EventArgs e) =>
        spreadsheet.SortSelection(KryptonSpreadsheetSortDirection.Ascending);

    private void buttonFilter_Click(object? sender, EventArgs e) => spreadsheet.FilterByActiveCell();

    private void buttonClearFilter_Click(object? sender, EventArgs e) => spreadsheet.ClearFilter();

    private void buttonSheet_Click(object? sender, EventArgs e) => spreadsheet.Workbook?.AddWorksheet();

    private void buttonLight_Click(object? sender, EventArgs e) =>
        _manager.GlobalPaletteMode = PaletteMode.Microsoft365Blue;

    private void buttonDark_Click(object? sender, EventArgs e) =>
        _manager.GlobalPaletteMode = PaletteMode.Microsoft365BlackDarkMode;

    private void buttonPreview_Click(object? sender, EventArgs e) => spreadsheet.ShowPrintPreview();

    private static KryptonSpreadsheetAddress Cell(string text) => KryptonSpreadsheetAddress.Parse(text);
}
