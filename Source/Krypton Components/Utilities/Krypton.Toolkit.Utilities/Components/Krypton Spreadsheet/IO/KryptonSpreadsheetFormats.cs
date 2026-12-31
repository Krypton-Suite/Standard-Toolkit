#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>Options for loading a workbook.</summary>
public sealed class KryptonSpreadsheetLoadOptions
{
    /// <summary>Gets or sets the maximum uncompressed size of one package part.</summary>
    public long MaxEntryBytes { get; set; } = KryptonSpreadsheetLimits.MaxPackageEntryBytes;

    /// <summary>Gets or sets the maximum number of package parts.</summary>
    public int MaxEntries { get; set; } = KryptonSpreadsheetLimits.MaxPackageEntries;

    /// <summary>Gets or sets the text encoding used for CSV and TSV when the stream has no byte-order mark.</summary>
    public Encoding Encoding { get; set; } = new UTF8Encoding(false);

    /// <summary>Gets or sets the field delimiter used for delimited text.</summary>
    public char Delimiter { get; set; } = ',';

    /// <summary>Gets or sets the culture used to parse numbers and dates.</summary>
    public CultureInfo Culture { get; set; } = CultureInfo.CurrentCulture;
}

/// <summary>Options for saving a workbook.</summary>
public sealed class KryptonSpreadsheetSaveOptions
{
    /// <summary>Gets or sets the text encoding used for CSV and TSV.</summary>
    public Encoding Encoding { get; set; } = new UTF8Encoding(true);

    /// <summary>Gets or sets a value indicating that a UTF-8 byte-order mark is written. Ignored when <see cref="Encoding"/> is not UTF-8.</summary>
    public bool WriteByteOrderMark { get; set; } = true;

    /// <summary>Gets or sets the field delimiter used for delimited text.</summary>
    public char Delimiter { get; set; } = ',';

    /// <summary>Gets or sets the culture used to format numbers.</summary>
    public CultureInfo Culture { get; set; } = CultureInfo.CurrentCulture;
}

/// <summary>Reads a workbook from a stream.</summary>
public interface IKryptonSpreadsheetImporter
{
    /// <summary>Reads a workbook. The stream is not closed.</summary>
    KryptonSpreadsheetWorkbook Import(Stream stream, KryptonSpreadsheetLoadOptions options, CancellationToken cancellation);
}

/// <summary>Writes a workbook to a stream.</summary>
public interface IKryptonSpreadsheetExporter
{
    /// <summary>Writes a workbook. The stream is not closed.</summary>
    void Export(KryptonSpreadsheetWorkbook workbook, Stream stream, KryptonSpreadsheetSaveOptions options, CancellationToken cancellation);
}

/// <summary>Reads and writes one workbook format.</summary>
public interface IKryptonSpreadsheetFormatProvider : IKryptonSpreadsheetImporter, IKryptonSpreadsheetExporter
{
    /// <summary>Gets the format this provider reads and writes.</summary>
    KryptonSpreadsheetFileFormat Format { get; }
}

/// <summary>Built-in format providers and file helpers.</summary>
public static class KryptonSpreadsheetFormats
{
    private static readonly List<IKryptonSpreadsheetFormatProvider> Providers = new List<IKryptonSpreadsheetFormatProvider>
    {
        new XlsxSpreadsheetFormat(),
        new DelimitedSpreadsheetFormat(KryptonSpreadsheetFileFormat.Csv, ','),
        new DelimitedSpreadsheetFormat(KryptonSpreadsheetFileFormat.Tsv, '\t')
    };

    /// <summary>Registers a provider. A provider for the same format replaces the previous one.</summary>
    public static void Register(IKryptonSpreadsheetFormatProvider provider)
    {
        ThrowHelper.ThrowIfNull(provider);
        for (var i = 0; i < Providers.Count; i++)
        {
            if (Providers[i].Format == provider.Format)
            {
                Providers[i] = provider;
                return;
            }
        }

        Providers.Add(provider);
    }

    /// <summary>Loads a file. The extension selects the format.</summary>
    public static KryptonSpreadsheetWorkbook Load(string path, KryptonSpreadsheetLoadOptions? options, CancellationToken cancellation)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(path);
        var format = FormatFromPath(path);
        using (var stream = File.OpenRead(path))
        {
            return Load(stream, format, options, cancellation);
        }
    }

    /// <summary>Loads a stream.</summary>
    public static KryptonSpreadsheetWorkbook Load(Stream stream, KryptonSpreadsheetFileFormat format, KryptonSpreadsheetLoadOptions? options, CancellationToken cancellation)
    {
        ThrowHelper.ThrowIfNull(stream);
        return Find(format).Import(stream, options ?? new KryptonSpreadsheetLoadOptions(), cancellation);
    }

    /// <summary>Saves a file. The extension selects the format.</summary>
    public static void Save(KryptonSpreadsheetWorkbook workbook, string path, KryptonSpreadsheetSaveOptions? options, CancellationToken cancellation)
    {
        ThrowHelper.ThrowIfNull(workbook);
        ThrowHelper.ThrowIfNullOrWhiteSpace(path);
        var format = FormatFromPath(path);
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using (var stream = File.Create(path))
        {
            Save(workbook, stream, format, options, cancellation);
        }
    }

    /// <summary>Saves a stream.</summary>
    public static void Save(KryptonSpreadsheetWorkbook workbook, Stream stream, KryptonSpreadsheetFileFormat format, KryptonSpreadsheetSaveOptions? options, CancellationToken cancellation)
    {
        ThrowHelper.ThrowIfNull(workbook);
        ThrowHelper.ThrowIfNull(stream);
        var save = options ?? new KryptonSpreadsheetSaveOptions();
        if (format == KryptonSpreadsheetFileFormat.Tsv)
        {
            save.Delimiter = '\t';
        }

        Find(format).Export(workbook, stream, save, cancellation);
    }

    /// <summary>Maps a file extension to a format.</summary>
    public static KryptonSpreadsheetFileFormat FormatFromPath(string path)
    {
        var extension = Path.GetExtension(path) ?? string.Empty;
        if (extension.Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
        {
            return KryptonSpreadsheetFileFormat.Xlsx;
        }

        if (extension.Equals(".tsv", StringComparison.OrdinalIgnoreCase) || extension.Equals(".txt", StringComparison.OrdinalIgnoreCase))
        {
            return KryptonSpreadsheetFileFormat.Tsv;
        }

        if (extension.Equals(".csv", StringComparison.OrdinalIgnoreCase))
        {
            return KryptonSpreadsheetFileFormat.Csv;
        }

        throw new KryptonSpreadsheetFileException("The file extension is not a supported workbook format.");
    }

    private static IKryptonSpreadsheetFormatProvider Find(KryptonSpreadsheetFileFormat format)
    {
        for (var i = 0; i < Providers.Count; i++)
        {
            if (Providers[i].Format == format)
            {
                return Providers[i];
            }
        }

        throw new KryptonSpreadsheetFileException("No provider is registered for this format.");
    }
}

internal sealed class DelimitedSpreadsheetFormat : IKryptonSpreadsheetFormatProvider
{
    private readonly char _delimiter;

    public DelimitedSpreadsheetFormat(KryptonSpreadsheetFileFormat format, char delimiter)
    {
        Format = format;
        _delimiter = delimiter;
    }

    public KryptonSpreadsheetFileFormat Format { get; }

    public KryptonSpreadsheetWorkbook Import(Stream stream, KryptonSpreadsheetLoadOptions options, CancellationToken cancellation)
    {
        options = options ?? new KryptonSpreadsheetLoadOptions();
        var delimiter = options.Delimiter == ',' && Format == KryptonSpreadsheetFileFormat.Tsv ? _delimiter : options.Delimiter;
        if (Format == KryptonSpreadsheetFileFormat.Tsv)
        {
            delimiter = '\t';
        }

        var encoding = options.Encoding ?? new UTF8Encoding(false);
        using (var reader = new StreamReader(stream, encoding, detectEncodingFromByteOrderMarks: true, bufferSize: 4096, leaveOpen: true))
        {
            var workbook = new KryptonSpreadsheetWorkbook();
            var sheet = workbook.ActiveWorksheet;
            var row = 1;
            string? line;
            while ((line = ReadRecord(reader)) != null)
            {
                cancellation.ThrowIfCancellationRequested();
                var fields = ParseRecord(line, delimiter);
                for (var column = 0; column < fields.Count; column++)
                {
                    if (column + 1 > KryptonSpreadsheetLimits.MaxColumn || row > KryptonSpreadsheetLimits.MaxRow)
                    {
                        throw new KryptonSpreadsheetFileException("The delimited file is larger than the spreadsheet grid.");
                    }

                    var field = fields[column];
                    if (field.Length == 0)
                    {
                        continue;
                    }

                    var address = new KryptonSpreadsheetAddress(column + 1, row);
                    if (field.StartsWith("=", StringComparison.Ordinal))
                    {
                        sheet.SetFormula(address, field);
                    }
                    else
                    {
                        sheet.SetValue(address, KryptonSpreadsheetValue.ParseInput(field, options.Culture));
                    }
                }

                row++;
            }

            workbook.AcceptChanges();
            workbook.History.Clear();
            return workbook;
        }
    }

    public void Export(KryptonSpreadsheetWorkbook workbook, Stream stream, KryptonSpreadsheetSaveOptions options, CancellationToken cancellation)
    {
        options = options ?? new KryptonSpreadsheetSaveOptions();
        var delimiter = Format == KryptonSpreadsheetFileFormat.Tsv ? '\t' : options.Delimiter;
        var encoding = options.Encoding ?? new UTF8Encoding(false);
        if (options.WriteByteOrderMark && encoding.WebName.Equals("utf-8", StringComparison.OrdinalIgnoreCase))
        {
            encoding = new UTF8Encoding(true);
        }

        using (var writer = new StreamWriter(stream, encoding, 4096, leaveOpen: true))
        {
            var sheet = workbook.ActiveWorksheet;
            if (!sheet.TryGetUsedRange(out var used))
            {
                writer.Flush();
                return;
            }

            for (var row = used.Top; row <= used.Bottom; row++)
            {
                cancellation.ThrowIfCancellationRequested();
                for (var column = used.Left; column <= used.Right; column++)
                {
                    if (column > used.Left)
                    {
                        writer.Write(delimiter);
                    }

                    var data = sheet.TryGet(new KryptonSpreadsheetAddress(column, row));
                    var text = string.Empty;
                    if (data != null && !string.IsNullOrEmpty(data.Formula))
                    {
                        text = "=" + data.Formula;
                    }
                    else if (data != null)
                    {
                        text = data.Value.Kind == KryptonSpreadsheetValueKind.Number
                            ? data.Value.Number.ToString("G15", options.Culture ?? CultureInfo.CurrentCulture)
                            : data.Value.ToGeneralString(options.Culture ?? CultureInfo.CurrentCulture);
                    }

                    writer.Write(Escape(text, delimiter));
                }

                writer.Write("\r\n");
            }

            writer.Flush();
        }
    }

    internal static string? ReadRecord(StreamReader reader)
    {
        if (reader.EndOfStream)
        {
            return null;
        }

        var builder = new StringBuilder();
        var quoted = false;
        while (true)
        {
            var next = reader.Read();
            if (next < 0)
            {
                break;
            }

            var ch = (char)next;
            if (ch == '"')
            {
                quoted = !quoted;
                builder.Append(ch);
                continue;
            }

            if (!quoted && (ch == '\n' || ch == '\r'))
            {
                if (ch == '\r' && reader.Peek() == '\n')
                {
                    reader.Read();
                }

                break;
            }

            builder.Append(ch);
        }

        return builder.ToString();
    }

    internal static List<string> ParseRecord(string record, char delimiter)
    {
        var fields = new List<string>();
        var builder = new StringBuilder();
        var quoted = false;
        for (var i = 0; i < record.Length; i++)
        {
            var ch = record[i];
            if (quoted)
            {
                if (ch == '"')
                {
                    if (i + 1 < record.Length && record[i + 1] == '"')
                    {
                        builder.Append('"');
                        i++;
                    }
                    else
                    {
                        quoted = false;
                    }
                }
                else
                {
                    builder.Append(ch);
                }

                continue;
            }

            if (ch == '"')
            {
                quoted = true;
                continue;
            }

            if (ch == delimiter)
            {
                fields.Add(builder.ToString());
                builder.Clear();
                continue;
            }

            builder.Append(ch);
        }

        fields.Add(builder.ToString());
        return fields;
    }

    internal static string Escape(string text, char delimiter)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        var mustQuote = text.IndexOf(delimiter) >= 0 || text.IndexOf('"') >= 0 || text.IndexOf('\n') >= 0 || text.IndexOf('\r') >= 0;
        if (!mustQuote)
        {
            return text;
        }

        return "\"" + text.Replace("\"", "\"\"") + "\"";
    }
}
