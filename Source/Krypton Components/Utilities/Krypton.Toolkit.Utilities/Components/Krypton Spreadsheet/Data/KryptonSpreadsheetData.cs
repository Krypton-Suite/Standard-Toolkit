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
/// Describes how object properties become columns when a list is copied into a worksheet.
/// </summary>
public sealed class KryptonSpreadsheetColumnMap
{
    /// <summary>Creates a map from a property name to a column header.</summary>
    public KryptonSpreadsheetColumnMap(string propertyName, string header)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(propertyName);
        PropertyName = propertyName;
        Header = string.IsNullOrEmpty(header) ? propertyName : header;
    }

    /// <summary>Gets the property or column name to read.</summary>
    public string PropertyName { get; }

    /// <summary>Gets the header written on the first row when headers are requested.</summary>
    public string Header { get; }
}

/// <summary>
/// Copies tabular data into a worksheet and back out. This is a copy, not a live binding.
/// </summary>
public static class KryptonSpreadsheetData
{
    /// <summary>Writes a data table at <paramref name="origin"/>.</summary>
    public static void ImportDataTable(KryptonSpreadsheetWorksheet worksheet, DataTable table, KryptonSpreadsheetAddress origin, bool headers)
    {
        ThrowHelper.ThrowIfNull(worksheet);
        ThrowHelper.ThrowIfNull(table);
        worksheet.Workbook.BeginUpdate();
        try
        {
            var row = origin.Row;
            if (headers)
            {
                for (var column = 0; column < table.Columns.Count; column++)
                {
                    worksheet.SetValue(new KryptonSpreadsheetAddress(origin.Column + column, row), table.Columns[column].ColumnName);
                }

                row++;
            }

            for (var record = 0; record < table.Rows.Count; record++)
            {
                for (var column = 0; column < table.Columns.Count; column++)
                {
                    worksheet.SetValue(new KryptonSpreadsheetAddress(origin.Column + column, row), KryptonSpreadsheetValue.FromObject(table.Rows[record][column]));
                }

                row++;
            }
        }
        finally
        {
            worksheet.Workbook.EndUpdate();
        }
    }

    /// <summary>Writes a data view at <paramref name="origin"/>.</summary>
    public static void ImportDataView(KryptonSpreadsheetWorksheet worksheet, DataView view, KryptonSpreadsheetAddress origin, bool headers)
    {
        ThrowHelper.ThrowIfNull(view);
        ImportDataTable(worksheet, view.ToTable(), origin, headers);
    }

    /// <summary>Writes a list at <paramref name="origin"/>. Properties are public instance properties. <paramref name="columns"/> selects and orders them.</summary>
    public static void ImportList<T>(KryptonSpreadsheetWorksheet worksheet, IEnumerable<T> items, KryptonSpreadsheetAddress origin, bool headers, IList<KryptonSpreadsheetColumnMap> columns)
    {
        ThrowHelper.ThrowIfNull(worksheet);
        ThrowHelper.ThrowIfNull(items);
        var maps = columns;
        if (maps == null || maps.Count == 0)
        {
            var properties = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public);
            maps = new List<KryptonSpreadsheetColumnMap>();
            foreach (var t in properties)
            {
                if (t.GetIndexParameters().Length == 0 && t.CanRead)
                {
                    maps.Add(new KryptonSpreadsheetColumnMap(t.Name, t.Name));
                }
            }
        }

        worksheet.Workbook.BeginUpdate();
        try
        {
            var row = origin.Row;
            if (headers)
            {
                for (var column = 0; column < maps.Count; column++)
                {
                    worksheet.SetValue(new KryptonSpreadsheetAddress(origin.Column + column, row), maps[column].Header);
                }

                row++;
            }

            foreach (var item in items)
            {
                for (var column = 0; column < maps.Count; column++)
                {
                    var property = item == null ? null : item.GetType().GetProperty(maps[column].PropertyName);
                    var value = property == null || item == null ? null : property.GetValue(item, null);
                    worksheet.SetValue(new KryptonSpreadsheetAddress(origin.Column + column, row), KryptonSpreadsheetValue.FromObject(value));
                }

                row++;
            }
        }
        finally
        {
            worksheet.Workbook.EndUpdate();
        }
    }

    /// <summary>Writes a rectangular array. Rank 2 uses rows and columns. Rank 1 is a single column.</summary>
    public static void ImportArray(KryptonSpreadsheetWorksheet worksheet, Array values, KryptonSpreadsheetAddress origin)
    {
        ThrowHelper.ThrowIfNull(worksheet);
        ThrowHelper.ThrowIfNull(values);
        if (values.Rank != 1 && values.Rank != 2)
        {
            ThrowHelper.ThrowArgumentException("Only one- and two-dimensional arrays can be imported.", nameof(values));
        }

        worksheet.Workbook.BeginUpdate();
        try
        {
            if (values.Rank == 1)
            {
                for (var row = 0; row < values.Length; row++)
                {
                    worksheet.SetValue(new KryptonSpreadsheetAddress(origin.Column, origin.Row + row), KryptonSpreadsheetValue.FromObject(values.GetValue(row)));
                }

                return;
            }

            var rows = values.GetLength(0);
            var columns = values.GetLength(1);
            for (var row = 0; row < rows; row++)
            {
                for (var column = 0; column < columns; column++)
                {
                    worksheet.SetValue(new KryptonSpreadsheetAddress(origin.Column + column, origin.Row + row), KryptonSpreadsheetValue.FromObject(values.GetValue(row, column)));
                }
            }
        }
        finally
        {
            worksheet.Workbook.EndUpdate();
        }
    }

    /// <summary>Copies a range into a new data table. The first row is headers when <paramref name="headers"/> is true.</summary>
    public static DataTable ExportDataTable(KryptonSpreadsheetWorksheet worksheet, KryptonSpreadsheetRange range, bool headers)
    {
        ThrowHelper.ThrowIfNull(worksheet);
        var table = new DataTable();
        for (var column = range.Left; column <= range.Right; column++)
        {
            var name = headers
                ? worksheet.GetDisplayText(new KryptonSpreadsheetAddress(column, range.Top))
                : KryptonSpreadsheetAddress.ColumnName(column);
            if (string.IsNullOrEmpty(name))
            {
                name = KryptonSpreadsheetAddress.ColumnName(column);
            }

            var unique = name;
            var suffix = 2;
            while (table.Columns.Contains(unique))
            {
                unique = name + suffix.ToString(CultureInfo.InvariantCulture);
                suffix++;
            }

            table.Columns.Add(unique);
        }

        var start = headers ? range.Top + 1 : range.Top;
        for (var row = start; row <= range.Bottom; row++)
        {
            var record = table.NewRow();
            for (var column = range.Left; column <= range.Right; column++)
            {
                var value = worksheet.GetValue(new KryptonSpreadsheetAddress(column, row));
                record[column - range.Left] = ToObject(value);
            }

            table.Rows.Add(record);
        }

        return table;
    }

    private static object ToObject(KryptonSpreadsheetValue value)
    {
        switch (value.Kind)
        {
            case KryptonSpreadsheetValueKind.Number:
                return value.Number;
            case KryptonSpreadsheetValueKind.Text:
                return value.Text;
            case KryptonSpreadsheetValueKind.Boolean:
                return value.Boolean;
            case KryptonSpreadsheetValueKind.DateTime:
                return value.DateTime;
            case KryptonSpreadsheetValueKind.Error:
                return KryptonSpreadsheetValue.ErrorDisplay(value.Error);
            default:
                return DBNull.Value;
        }
    }
}
