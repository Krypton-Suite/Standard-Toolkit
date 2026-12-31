#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>
/// Copies a source rectangle into a larger destination.
/// A straight run of numbers, dates, or text with a trailing number continues as a series.
/// Any other source is tiled. Formulas are adjusted for the new cell.
/// </summary>
internal static class KryptonSpreadsheetFill
{
    internal const int MaxCells = 100000;

    public static void Apply(KryptonSpreadsheetWorksheet sheet, KryptonSpreadsheetRange source, KryptonSpreadsheetRange destination)
    {
        if (destination.Left > source.Left || destination.Top > source.Top || destination.Right < source.Right || destination.Bottom < source.Bottom)
        {
            ThrowHelper.ThrowArgumentException("The destination must contain the source range.", nameof(destination));
        }

        if (destination.CellCount > MaxCells)
        {
            ThrowHelper.ThrowArgumentException("The fill covers more than " + MaxCells.ToString(CultureInfo.InvariantCulture) + " cells.", nameof(destination));
        }

        if (destination.Left == source.Left && destination.Right == source.Right && destination.Top == source.Top && destination.Bottom == source.Bottom)
        {
            return;
        }

        var seriesDown = destination.Left == source.Left && destination.Right == source.Right;
        var seriesRight = destination.Top == source.Top && destination.Bottom == source.Bottom;
        sheet.Workbook.BeginUpdate();
        try
        {
            for (var row = destination.Top; row <= destination.Bottom; row++)
            {
                for (var column = destination.Left; column <= destination.Right; column++)
                {
                    var target = new KryptonSpreadsheetAddress(column, row);
                    if (source.Contains(target))
                    {
                        continue;
                    }

                    if (seriesDown && TrySeriesValue(sheet, source, column, row, true, out var downValue))
                    {
                        var styleRow = row < source.Top ? source.Top : source.Bottom;
                        WriteValue(sheet, target, downValue, new KryptonSpreadsheetAddress(column, styleRow));
                    }
                    else if (seriesRight && TrySeriesValue(sheet, source, column, row, false, out var rightValue))
                    {
                        var styleColumn = column < source.Left ? source.Left : source.Right;
                        WriteValue(sheet, target, rightValue, new KryptonSpreadsheetAddress(styleColumn, row));
                    }
                    else
                    {
                        CopyCell(sheet, SourceForTile(source, column, row), target);
                    }
                }
            }
        }
        finally
        {
            sheet.Workbook.EndUpdate();
        }
    }

    private static bool TrySeriesValue(KryptonSpreadsheetWorksheet sheet, KryptonSpreadsheetRange source, int column, int row, bool down, out KryptonSpreadsheetValue value)
    {
        value = KryptonSpreadsheetValue.Empty;
        var count = down ? source.RowCount : source.ColumnCount;
        var numbers = new double[count];
        var dates = new DateTime[count];
        var texts = new string[count];
        var kind = KryptonSpreadsheetValueKind.Empty;
        for (var i = 0; i < count; i++)
        {
            var address = down
                ? new KryptonSpreadsheetAddress(column, source.Top + i)
                : new KryptonSpreadsheetAddress(source.Left + i, row);
            if (!string.IsNullOrEmpty(sheet.GetFormula(address)))
            {
                return false;
            }

            var cell = sheet.GetValue(address);
            if (i == 0)
            {
                kind = cell.Kind;
            }
            else if (cell.Kind != kind)
            {
                return false;
            }

            switch (kind)
            {
                case KryptonSpreadsheetValueKind.Number:
                    numbers[i] = cell.Number;
                    break;
                case KryptonSpreadsheetValueKind.DateTime:
                    dates[i] = cell.DateTime;
                    break;
                case KryptonSpreadsheetValueKind.Text:
                    texts[i] = cell.Text;
                    break;
                default:
                    return false;
            }
        }

        var index = down ? row - source.Top : column - source.Left;
        if (kind == KryptonSpreadsheetValueKind.Number && TryStep(numbers, out var numberStep))
        {
            value = KryptonSpreadsheetValue.FromNumber(numbers[0] + (numberStep * index));
            return true;
        }

        if (kind == KryptonSpreadsheetValueKind.DateTime && TryDateStep(dates, out var tickStep))
        {
            try
            {
                value = KryptonSpreadsheetValue.FromDateTime(dates[0].AddTicks(tickStep * index));
                return true;
            }
            catch (ArgumentOutOfRangeException)
            {
                return false;
            }
        }

        if (kind == KryptonSpreadsheetValueKind.Text && TryTextSeries(texts, index, out var text))
        {
            value = KryptonSpreadsheetValue.FromText(text);
            return true;
        }

        return false;
    }

    private static bool TryStep(double[] values, out double step)
    {
        step = 0d;
        if (values.Length == 1)
        {
            return true;
        }

        step = values[1] - values[0];
        for (var i = 2; i < values.Length; i++)
        {
            var expected = values[0] + (step * i);
            var tolerance = 1e-9 * Math.Max(1d, Math.Abs(expected));
            if (Math.Abs(values[i] - expected) > tolerance)
            {
                return false;
            }
        }

        return true;
    }

    private static bool TryDateStep(DateTime[] values, out long step)
    {
        step = 0L;
        if (values.Length == 1)
        {
            return true;
        }

        step = values[1].Ticks - values[0].Ticks;
        for (var i = 2; i < values.Length; i++)
        {
            if (values[i].Ticks - values[0].Ticks != step * i)
            {
                return false;
            }
        }

        return true;
    }

    private static bool TryTextSeries(string[] values, int index, out string text)
    {
        text = string.Empty;
        string? prefix = null;
        var numbers = new long[values.Length];
        var width = 0;
        for (var i = 0; i < values.Length; i++)
        {
            if (!TrySplitTrailingNumber(values[i], out var currentPrefix, out var number, out var digits))
            {
                return false;
            }

            if (prefix == null)
            {
                prefix = currentPrefix;
                width = digits;
            }
            else if (!string.Equals(prefix, currentPrefix, StringComparison.Ordinal))
            {
                return false;
            }

            numbers[i] = number;
        }

        var step = 1L;
        if (numbers.Length > 1)
        {
            step = numbers[1] - numbers[0];
            for (var i = 2; i < numbers.Length; i++)
            {
                if (numbers[i] - numbers[0] != step * i)
                {
                    return false;
                }
            }
        }

        var next = numbers[0] + (step * index);
        var formatted = next.ToString(CultureInfo.InvariantCulture);
        if (next >= 0 && formatted.Length < width)
        {
            formatted = formatted.PadLeft(width, '0');
        }

        text = prefix + formatted;
        return true;
    }

    private static bool TrySplitTrailingNumber(string text, out string prefix, out long number, out int digits)
    {
        prefix = text;
        number = 0;
        digits = 0;
        if (string.IsNullOrEmpty(text))
        {
            return false;
        }

        var end = text.Length;
        while (end > 0 && char.IsDigit(text[end - 1]))
        {
            end--;
        }

        if (end == text.Length)
        {
            return false;
        }

        digits = text.Length - end;
        if (!long.TryParse(text.Substring(end), NumberStyles.None, CultureInfo.InvariantCulture, out number))
        {
            return false;
        }

        prefix = text.Substring(0, end);
        return true;
    }

    private static KryptonSpreadsheetAddress SourceForTile(KryptonSpreadsheetRange source, int column, int row)
    {
        var sourceColumn = source.Left + Mod(column - source.Left, source.ColumnCount);
        var sourceRow = source.Top + Mod(row - source.Top, source.RowCount);
        return new KryptonSpreadsheetAddress(sourceColumn, sourceRow);
    }

    private static int Mod(int value, int modulus)
    {
        var remainder = value % modulus;
        return remainder < 0 ? remainder + modulus : remainder;
    }

    private static void CopyCell(KryptonSpreadsheetWorksheet sheet, KryptonSpreadsheetAddress source, KryptonSpreadsheetAddress target)
    {
        var formula = sheet.GetFormula(source);
        if (!string.IsNullOrEmpty(formula))
        {
            var adjusted = SpreadsheetFormulaEngine.Adjust(formula, target.Column - source.Column, target.Row - source.Row);
            sheet.SetFormula(target, adjusted);
        }
        else
        {
            WriteValue(sheet, target, sheet.GetValue(source), source);
            return;
        }

        sheet.SetStyle(target, sheet.GetStyle(source).Clone());
    }

    private static void WriteValue(KryptonSpreadsheetWorksheet sheet, KryptonSpreadsheetAddress target, KryptonSpreadsheetValue value, KryptonSpreadsheetAddress styleSource)
    {
        sheet.SetValue(target, value);
        sheet.SetStyle(target, sheet.GetStyle(styleSource).Clone());
    }
}
