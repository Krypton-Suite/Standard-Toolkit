#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 */
#endregion

using System.Data;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Text;

namespace Krypton.Toolkit.Utilities.Tests;

/// <summary>Workbook model, formulas, files, editing, and printing for KryptonSpreadsheet.</summary>
[TestFixture]
[Category("Unit")]
public class KryptonSpreadsheetTests
{
    [Test]
    public void Address_ParsesThroughTheGridLimit()
    {
        Assert.That(KryptonSpreadsheetAddress.TryParse("XFD1048576", out var address), Is.True);
        Assert.That(address.Column, Is.EqualTo(KryptonSpreadsheetLimits.MaxColumn));
        Assert.That(address.Row, Is.EqualTo(KryptonSpreadsheetLimits.MaxRow));
        Assert.That(address.ToString(), Is.EqualTo("XFD1048576"));
        Assert.That(KryptonSpreadsheetAddress.TryParse("$B$3", out var absolute), Is.True);
        Assert.That(absolute.ColumnAbsolute, Is.True);
        Assert.That(absolute.RowAbsolute, Is.True);
        Assert.That(KryptonSpreadsheetAddress.TryParse("XFE1", out _), Is.False);
        Assert.That(KryptonSpreadsheetRange.TryParse("A1:B2", out var range), Is.True);
        Assert.That(range.CellCount, Is.EqualTo(4));
    }

    [Test]
    public void Workbook_ManagesSheetsAndSparseCells()
    {
        var book = new KryptonSpreadsheetWorkbook();
        var sheet = book.ActiveWorksheet;
        Assert.That(sheet.Name, Is.EqualTo("Sheet1"));
        Assert.That(book.IsModified, Is.False);

        sheet.SetValue(new KryptonSpreadsheetAddress(1, 1), 42);
        sheet.SetValue(new KryptonSpreadsheetAddress(2, 1), 1.5m);
        Assert.That(sheet.GetValue(new KryptonSpreadsheetAddress(1, 1)).Number, Is.EqualTo(42d));
        Assert.That(sheet.GetValue(new KryptonSpreadsheetAddress(2, 1)).Number, Is.EqualTo(1.5d).Within(1e-9));
        Assert.That(sheet.PopulatedCellCount, Is.EqualTo(2));
        Assert.That(book.IsModified, Is.True);

        var second = book.AddWorksheet("Costs");
        book.ActiveWorksheet = second;
        Assert.That(book.ActiveWorksheet.Name, Is.EqualTo("Costs"));
        book.RenameWorksheet(second, "Budget");
        book.MoveWorksheet(second, 0);
        Assert.That(book.Worksheets[0].Name, Is.EqualTo("Budget"));

        Assert.Throws<ArgumentException>(() => book.AddWorksheet("History"));
        Assert.Throws<ArgumentException>(() => book.AddWorksheet("Bad:Name"));
        Assert.Throws<ArgumentException>(() => book.AddWorksheet(new string('A', 32)));
        book.DeleteWorksheet(book.Worksheets[1]);
        Assert.Throws<InvalidOperationException>(() => book.DeleteWorksheet(book.Worksheets[0]));
        Assert.That(book.Worksheets.Count, Is.EqualTo(1));
    }

    [Test]
    public void SparseFill_DoesNotAllocateTheWholeGrid()
    {
        var book = new KryptonSpreadsheetWorkbook();
        var sheet = book.ActiveWorksheet;
        for (var i = 0; i < 100000; i++)
        {
            sheet.SetValue(new KryptonSpreadsheetAddress((i % 100) + 1, (i / 100) + 1), i);
        }

        Assert.That(sheet.PopulatedCellCount, Is.EqualTo(100000));
        Assert.That(sheet.GetValue(new KryptonSpreadsheetAddress(101, 1)).IsEmpty, Is.True);
        Assert.That(sheet.TryGetUsedRange(out var used), Is.True);
        Assert.That(used.Bottom, Is.EqualTo(1000));
    }

    [Test]
    public void Formulas_FollowPrecedenceAndFunctions()
    {
        var book = new KryptonSpreadsheetWorkbook();
        var sheet = book.ActiveWorksheet;
        SetFormula(sheet, "A1", "=1+2*3");
        SetFormula(sheet, "A2", "=-2^2");
        SetFormula(sheet, "A3", "=SUM(1,2,3)");
        SetFormula(sheet, "A4", "=ROUND(1.25,1)");
        SetFormula(sheet, "A5", "=IF(TRUE,1,1/0)");
        SetFormula(sheet, "A6", "=CONCAT(\"a\",\"b\")");
        sheet.SetValue(Parse("B1"), 10d);
        sheet.SetValue(Parse("B2"), 20d);
        sheet.SetValue(Parse("C1"), "x");
        sheet.SetValue(Parse("C2"), "y");
        SetFormula(sheet, "D1", "=VLOOKUP(20,B1:C2,2,FALSE)");
        SetFormula(sheet, "D2", "=B1/0");

        Assert.That(Number(sheet, "A1"), Is.EqualTo(7d));
        Assert.That(Number(sheet, "A2"), Is.EqualTo(4d));
        Assert.That(Number(sheet, "A3"), Is.EqualTo(6d));
        Assert.That(Number(sheet, "A4"), Is.EqualTo(1.3d).Within(1e-9));
        Assert.That(Number(sheet, "A5"), Is.EqualTo(1d));
        Assert.That(sheet.GetValue(Parse("A6")).Text, Is.EqualTo("ab"));
        Assert.That(sheet.GetValue(Parse("D1")).Text, Is.EqualTo("y"));
        Assert.That(sheet.GetValue(Parse("D2")).Error, Is.EqualTo(KryptonSpreadsheetErrorKind.DivisionByZero));
    }

    [Test]
    public void Formulas_RecalculateAndDetectCycles()
    {
        var book = new KryptonSpreadsheetWorkbook();
        var sheet = book.ActiveWorksheet;
        sheet.SetValue(Parse("A1"), 2d);
        SetFormula(sheet, "B1", "=A1+1");
        Assert.That(Number(sheet, "B1"), Is.EqualTo(3d));

        book.CalculationMode = KryptonSpreadsheetCalculationMode.Manual;
        sheet.SetValue(Parse("A1"), 4d);
        Assert.That(sheet.GetValue(Parse("B1")).IsEmpty || Math.Abs(sheet.GetValue(Parse("B1")).Number - 3d) < 1e-9, Is.True);
        book.Calculate();
        Assert.That(Number(sheet, "B1"), Is.EqualTo(5d));

        book.CalculationMode = KryptonSpreadsheetCalculationMode.Automatic;
        SetFormula(sheet, "C1", "=D1");
        SetFormula(sheet, "D1", "=C1");
        Assert.That(sheet.GetValue(Parse("C1")).Error, Is.EqualTo(KryptonSpreadsheetErrorKind.Circular));
    }

    [Test]
    public void CustomFunction_IsCalledFromAFormula()
    {
        var book = new KryptonSpreadsheetWorkbook();
        book.Functions.Register("DOUBLE", args =>
        {
            var value = args.GetValue(0);
            return value.TryGetNumber(out var number, out var error)
                ? error == KryptonSpreadsheetErrorKind.None
                    ? KryptonSpreadsheetValue.FromNumber(number * 2d)
                    : KryptonSpreadsheetValue.FromError(error)
                : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        });
        SetFormula(book.ActiveWorksheet, "A1", "=DOUBLE(4)");
        Assert.That(Number(book.ActiveWorksheet, "A1"), Is.EqualTo(8d));
    }

    [Test]
    public void Files_RoundTripXlsxAndDelimitedText()
    {
        var directory = Path.Combine(Path.GetTempPath(), "krypton-sheet-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var book = new KryptonSpreadsheetWorkbook();
            var sheet = book.ActiveWorksheet;
            sheet.SetValue(Parse("A1"), "Hello");
            sheet.SetValue(Parse("B1"), 12.5d);
            SetFormula(sheet, "C1", "=B1*2");
            book.AddWorksheet("Second").SetValue(Parse("A1"), "Other");
            var xlsx = Path.Combine(directory, "book.xlsx");
            book.Save(xlsx);
            var loaded = KryptonSpreadsheetWorkbook.Load(xlsx);
            Assert.That(loaded.Worksheets.Count, Is.EqualTo(2));
            Assert.That(loaded.Worksheets[0].GetValue(Parse("A1")).Text, Is.EqualTo("Hello"));
            Assert.That(loaded.Worksheets[0].GetValue(Parse("C1")).Number, Is.EqualTo(25d).Within(1e-9));
            Assert.That(loaded.Worksheets[1].GetValue(Parse("A1")).Text, Is.EqualTo("Other"));

            var csv = Path.Combine(directory, "book.csv");
            book.Save(csv);
            var csvBook = KryptonSpreadsheetWorkbook.Load(csv);
            Assert.That(csvBook.ActiveWorksheet.GetValue(Parse("A1")).Text, Is.EqualTo("Hello"));
            var quoted = Path.Combine(directory, "quoted.csv");
            File.WriteAllText(quoted, "\"a,b\",c\r\n1,2\r\n", new UTF8Encoding(true));
            var quotedBook = KryptonSpreadsheetWorkbook.Load(quoted);
            Assert.That(quotedBook.ActiveWorksheet.GetValue(Parse("A1")).Text, Is.EqualTo("a,b"));
            Assert.That(quotedBook.ActiveWorksheet.GetValue(Parse("B2")).Number, Is.EqualTo(2d));

            var broken = Path.Combine(directory, "broken.xlsx");
            File.WriteAllText(broken, "this is not a package");
            Assert.Throws<KryptonSpreadsheetFileException>(() => KryptonSpreadsheetWorkbook.Load(broken));
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    [Test]
    public void Editing_UndoSortFilterAndClipboard()
    {
        var book = new KryptonSpreadsheetWorkbook();
        var sheet = book.ActiveWorksheet;
        sheet.SetValue(Parse("A1"), 3d);
        sheet.SetValue(Parse("A2"), 1d);
        sheet.SetValue(Parse("A3"), 2d);
        book.History.Undo();
        Assert.That(sheet.GetValue(Parse("A3")).IsEmpty, Is.True);
        book.History.Redo();
        Assert.That(Number(sheet, "A3"), Is.EqualTo(2d));

        sheet.Sort(new KryptonSpreadsheetRange(Parse("A1"), Parse("A3")), 1, KryptonSpreadsheetSortDirection.Ascending);
        Assert.That(Number(sheet, "A1"), Is.EqualTo(1d));
        Assert.That(Number(sheet, "A3"), Is.EqualTo(3d));

        sheet.SetValue(Parse("B1"), "Keep");
        sheet.SetValue(Parse("B2"), "Hide");
        sheet.ApplyFilter(new KryptonSpreadsheetColumnFilter(1, KryptonSpreadsheetFilterOperator.Equals, "1"));
        Assert.That(sheet.IsRowHidden(3), Is.True);
        sheet.ClearFilter();
        Assert.That(sheet.IsRowHidden(3), Is.False);

        using (var grid = new KryptonSpreadsheet { Workbook = book })
        {
            grid.SelectedRange = new KryptonSpreadsheetRange(Parse("A1"), Parse("A2"));
            var payload = grid.Copy();
            grid.ActiveCell = Parse("C1");
            grid.PasteText(payload, KryptonSpreadsheetPasteMode.Values);
            Assert.That(Number(sheet, "C1"), Is.EqualTo(1d));
            Assert.That(Number(sheet, "C2"), Is.EqualTo(2d));
        }
    }

    [Test]
    public void DataAndPrint_CopyTablesAndPaginate()
    {
        var book = new KryptonSpreadsheetWorkbook();
        var sheet = book.ActiveWorksheet;
        var table = new DataTable();
        table.Columns.Add("Name");
        table.Columns.Add("Qty", typeof(int));
        table.Rows.Add("A", 2);
        table.Rows.Add("B", 3);
        KryptonSpreadsheetData.ImportDataTable(sheet, table, Parse("A1"), true);
        Assert.That(sheet.GetValue(Parse("A2")).Text, Is.EqualTo("A"));
        var exported = KryptonSpreadsheetData.ExportDataTable(sheet, new KryptonSpreadsheetRange(Parse("A1"), Parse("B3")), true);
        Assert.That(exported.Rows.Count, Is.EqualTo(2));

        using (var document = new KryptonSpreadsheetPrintDocument { Worksheet = sheet, PrintGridLines = true, ShowPageNumbers = true })
        {
            document.PrintController = new PreviewPrintController();
            try
            {
                document.Print();
            }
            catch (InvalidPrinterException)
            {
                Assert.Ignore("No printer is installed.");
            }

            Assert.That(document.PageCount, Is.GreaterThan(0));
        }
    }

    [Test]
    public void Editing_BatchesUndoAndResizes()
    {
        var book = new KryptonSpreadsheetWorkbook();
        var sheet = book.ActiveWorksheet;
        book.BeginUpdate();
        sheet.SetValue(Parse("A1"), 1d);
        sheet.SetValue(Parse("A2"), 2d);
        SetFormula(sheet, "A3", "=A1+A2");
        book.EndUpdate();
        Assert.That(Number(sheet, "A3"), Is.EqualTo(3d));
        Assert.That(book.History.UndoName, Is.EqualTo("Edit cells"));
        book.History.Undo();
        Assert.That(sheet.GetValue(Parse("A1")).IsEmpty, Is.True);
        Assert.That(sheet.GetValue(Parse("A2")).IsEmpty, Is.True);
        Assert.That(sheet.GetFormula(Parse("A3")), Is.Empty);
        book.History.Redo();
        Assert.That(Number(sheet, "A3"), Is.EqualTo(3d));

        var height = sheet.GetRowHeight(1);
        sheet.SetRowHeight(1, height + 12);
        Assert.That(sheet.GetRowHeight(1), Is.EqualTo(height + 12));
        Assert.That(book.History.UndoName, Is.EqualTo("Resize row"));
        book.History.Undo();
        Assert.That(sheet.GetRowHeight(1), Is.EqualTo(height));
        book.History.Redo();
        Assert.That(sheet.GetRowHeight(1), Is.EqualTo(height + 12));

        var width = sheet.GetColumnWidth(1);
        sheet.SetColumnWidth(1, width + 16);
        book.History.Undo();
        Assert.That(sheet.GetColumnWidth(1), Is.EqualTo(width));
    }

    [Test]
    public void Files_RoundTripStyles()
    {
        var directory = Path.Combine(Path.GetTempPath(), "krypton-sheet-style-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var book = new KryptonSpreadsheetWorkbook();
            var sheet = book.ActiveWorksheet;
            sheet.SetValue(Parse("A1"), 12.5d);
            var style = sheet.GetStyle(Parse("A1")).Clone();
            style.Bold = true;
            style.HorizontalAlignment = KryptonSpreadsheetHorizontalAlignment.Center;
            style.VerticalAlignment = KryptonSpreadsheetVerticalAlignment.Center;
            style.WrapText = true;
            style.NumberFormat = KryptonSpreadsheetNumberFormat.Currency(2);
            style.Borders.Bottom = new KryptonSpreadsheetBorderEdge
            {
                Style = KryptonSpreadsheetBorderLineStyle.Thin,
                Color = Color.FromArgb(255, 192, 0, 0)
            };
            sheet.SetStyle(Parse("A1"), style);

            sheet.SetValue(Parse("B1"), 3d);
            var accounting = sheet.GetStyle(Parse("B1")).Clone();
            accounting.NumberFormat = KryptonSpreadsheetNumberFormat.Accounting(2);
            sheet.SetStyle(Parse("B1"), accounting);

            sheet.SetValue(Parse("C1"), 4d);
            var custom = sheet.GetStyle(Parse("C1")).Clone();
            custom.NumberFormat = KryptonSpreadsheetNumberFormat.Custom("#,##0.000");
            sheet.SetStyle(Parse("C1"), custom);

            sheet.SetValue(Parse("D1"), 5d);
            var number = sheet.GetStyle(Parse("D1")).Clone();
            number.NumberFormat = KryptonSpreadsheetNumberFormat.Number(3);
            sheet.SetStyle(Parse("D1"), number);

            var path = Path.Combine(directory, "styles.xlsx");
            book.Save(path);
            var loaded = KryptonSpreadsheetWorkbook.Load(path).ActiveWorksheet;
            var restored = loaded.GetStyle(Parse("A1"));
            Assert.That(restored.Bold, Is.True);
            Assert.That(restored.HorizontalAlignment, Is.EqualTo(KryptonSpreadsheetHorizontalAlignment.Center));
            Assert.That(restored.VerticalAlignment, Is.EqualTo(KryptonSpreadsheetVerticalAlignment.Center));
            Assert.That(restored.WrapText, Is.True);
            Assert.That(restored.NumberFormat.Kind, Is.EqualTo(KryptonSpreadsheetNumberFormatKind.Currency));
            Assert.That(restored.NumberFormat.DecimalPlaces, Is.EqualTo(2));
            Assert.That(restored.Borders.Bottom.Style, Is.EqualTo(KryptonSpreadsheetBorderLineStyle.Thin));
            Assert.That(restored.Borders.Bottom.Color.ToArgb(), Is.EqualTo(Color.FromArgb(255, 192, 0, 0).ToArgb()));
            Assert.That(loaded.GetStyle(Parse("B1")).NumberFormat.Kind, Is.EqualTo(KryptonSpreadsheetNumberFormatKind.Accounting));
            Assert.That(loaded.GetStyle(Parse("C1")).NumberFormat.Kind, Is.EqualTo(KryptonSpreadsheetNumberFormatKind.Custom));
            Assert.That(loaded.GetStyle(Parse("C1")).NumberFormat.Format, Is.EqualTo("#,##0.000"));
            Assert.That(loaded.GetStyle(Parse("D1")).NumberFormat.Kind, Is.EqualTo(KryptonSpreadsheetNumberFormatKind.Number));
            Assert.That(loaded.GetStyle(Parse("D1")).NumberFormat.DecimalPlaces, Is.EqualTo(3));
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    [Test]
    [Explicit]
    public void Performance_FillsAndRecalculates()
    {
        var report = new StringBuilder();
        TimeFill(1000, report);
        TimeFill(10000, report);
        TimeFill(100000, report);
        Assert.Pass(report.ToString());
    }

    private static void TimeFill(int count, StringBuilder report)
    {
        var book = new KryptonSpreadsheetWorkbook();
        var sheet = book.ActiveWorksheet;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        book.BeginUpdate();
        try
        {
            for (var i = 1; i <= count; i++)
            {
                sheet.SetValue(new KryptonSpreadsheetAddress(1, i), i);
            }

            SetFormula(sheet, "B1", "=SUM(A1:A" + count.ToString(CultureInfo.InvariantCulture) + ")");
        }
        finally
        {
            book.EndUpdate();
        }

        watch.Stop();
        Assert.That(Number(sheet, "B1"), Is.EqualTo(count * (count + 1d) / 2d));
        report.Append(count.ToString(CultureInfo.InvariantCulture));
        report.Append(" cells and SUM in ");
        report.Append(watch.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
        report.Append(" ms. ");
    }

    private static void SetFormula(KryptonSpreadsheetWorksheet sheet, string address, string formula) =>
        sheet.SetFormula(Parse(address), formula);

    private static double Number(KryptonSpreadsheetWorksheet sheet, string address) =>
        sheet.GetValue(Parse(address)).Number;

    private static KryptonSpreadsheetAddress Parse(string text) => KryptonSpreadsheetAddress.Parse(text);
}
