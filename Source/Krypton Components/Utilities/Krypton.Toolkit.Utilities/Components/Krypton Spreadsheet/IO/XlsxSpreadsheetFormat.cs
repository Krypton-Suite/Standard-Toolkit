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
/// Reads and writes the Office Open XML spreadsheet subset this component supports.
/// Unsupported package parts are copied back when a loaded workbook is saved.
/// <c>xl/calcChain.xml</c> is dropped because Excel rebuilds it. Macros are not executed.
/// </summary>
internal sealed class XlsxSpreadsheetFormat : IKryptonSpreadsheetFormatProvider
{
    private const string SpreadsheetNs = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    private const string RelationshipNs = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
    private const string PackageRelationshipNs = "http://schemas.openxmlformats.org/package/2006/relationships";
    private const string ContentTypesNs = "http://schemas.openxmlformats.org/package/2006/content-types";
    private const string CoreNs = "http://schemas.openxmlformats.org/package/2006/metadata/core-properties";
    private const string DcNs = "http://purl.org/dc/elements/1.1/";
    private const string DcTermsNs = "http://purl.org/dc/terms/";
    private const string XsiNs = "http://www.w3.org/2001/XMLSchema-instance";

    public KryptonSpreadsheetFileFormat Format => KryptonSpreadsheetFileFormat.Xlsx;

    public KryptonSpreadsheetWorkbook Import(Stream stream, KryptonSpreadsheetLoadOptions options, CancellationToken cancellation)
    {
        options = options ?? new KryptonSpreadsheetLoadOptions();
        Dictionary<string, byte[]> parts;
        try
        {
            parts = ReadParts(stream, options, cancellation);
        }
        catch (InvalidDataException exception)
        {
            throw new KryptonSpreadsheetFileException("The workbook package is not a valid ZIP archive.", exception);
        }
        catch (XmlException exception)
        {
            throw new KryptonSpreadsheetFileException("The workbook contains malformed XML.", exception);
        }

        if (!parts.ContainsKey("xl/workbook.xml"))
        {
            throw new KryptonSpreadsheetFileException("The package does not contain xl/workbook.xml.");
        }

        var warnings = new List<string>();
        var preserved = new List<string>();
        var workbook = new KryptonSpreadsheetWorkbook();
        workbook.SuspendCalculation = true;
        workbook.SuppressHistory = true;
        try
        {
            while (workbook.Worksheets.Count is > 0 and > 1)
            {
                workbook.DeleteWorksheet(workbook.Worksheets[workbook.Worksheets.Count - 1]);
            }

            var strings = ReadSharedStrings(parts);
            var styles = ReadStyles(parts);
            var workbookRels = ReadRelationships(parts, "xl/_rels/workbook.xml.rels");
            var sheets = ReadSheetList(parts["xl/workbook.xml"]);
            if (sheets.Count == 0)
            {
                throw new KryptonSpreadsheetFileException("The workbook does not contain a worksheet.");
            }

            ReadCore(parts, workbook);
            var first = true;
            for (var i = 0; i < sheets.Count; i++)
            {
                cancellation.ThrowIfCancellationRequested();
                var info = sheets[i];
                if (!workbookRels.TryGetValue(info.RelationshipId, out var target))
                {
                    warnings.Add("Worksheet '" + info.Name + "' has no package relationship.");
                    continue;
                }

                var partName = Normalize("xl/", target);
                if (!parts.TryGetValue(partName, out var sheetBytes))
                {
                    warnings.Add("Missing worksheet part " + partName + ".");
                    continue;
                }

                var sheet = first ? workbook.ActiveWorksheet : workbook.AddWorksheet(info.Name);
                first = false;
                if (!string.Equals(sheet.Name, info.Name, StringComparison.Ordinal))
                {
                    sheet.Name = info.Name;
                }

                sheet.Hidden = info.Hidden;
                ReadWorksheet(sheet, sheetBytes, strings, styles, parts, partName, warnings);
                ReadTables(sheet, parts, partName, warnings);
            }

            if (parts.ContainsKey("xl/calcChain.xml"))
            {
                warnings.Add("xl/calcChain.xml was not preserved. Excel rebuilds the calculation chain.");
            }
        }
        finally
        {
            workbook.SuspendCalculation = false;
            workbook.SuppressHistory = false;
        }

        foreach (var name in parts.Keys)
        {
            if (!IsRewrittenPart(name) && !name.Equals("xl/calcChain.xml", StringComparison.OrdinalIgnoreCase))
            {
                preserved.Add(name);
            }
        }

        workbook.Calculate();
        workbook.ReplacePackage(parts, preserved, warnings);
        workbook.AcceptChanges();
        workbook.History.Clear();
        return workbook;
    }

    public void Export(KryptonSpreadsheetWorkbook workbook, Stream stream, KryptonSpreadsheetSaveOptions options, CancellationToken cancellation)
    {
        var rewritten = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "[Content_Types].xml",
            "_rels/.rels",
            "docProps/core.xml",
            "xl/workbook.xml",
            "xl/_rels/workbook.xml.rels",
            "xl/sharedStrings.xml",
            "xl/styles.xml"
        };

        var shared = new List<string>();
        var sharedIndex = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var i = 0; i < workbook.Worksheets.Count; i++)
        {
            rewritten.Add("xl/worksheets/sheet" + (i + 1).ToString(CultureInfo.InvariantCulture) + ".xml");
            rewritten.Add("xl/worksheets/_rels/sheet" + (i + 1).ToString(CultureInfo.InvariantCulture) + ".xml.rels");
            foreach (var pair in workbook.Worksheets[i].EnumerateCells())
            {
                if (pair.Value.IsSpillCell)
                {
                    continue;
                }

                if (pair.Value.Value.Kind == KryptonSpreadsheetValueKind.Text && string.IsNullOrEmpty(pair.Value.Formula))
                {
                    if (!sharedIndex.ContainsKey(pair.Value.Value.Text))
                    {
                        sharedIndex.Add(pair.Value.Value.Text, shared.Count);
                        shared.Add(pair.Value.Value.Text);
                    }
                }
            }
        }

        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var pair in workbook.PreservedPackage)
            {
                cancellation.ThrowIfCancellationRequested();
                if (rewritten.Contains(pair.Key) || pair.Key.Equals("xl/calcChain.xml", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (pair.Key.StartsWith("xl/worksheets/sheet", StringComparison.OrdinalIgnoreCase)
                    || pair.Key.StartsWith("xl/tables/", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                WriteBytes(archive, pair.Key, pair.Value);
            }

            WriteBytes(archive, "[Content_Types].xml", ContentTypes(workbook));
            WriteBytes(archive, "_rels/.rels", PackageRels());
            WriteBytes(archive, "docProps/core.xml", CoreProperties(workbook));
            WriteBytes(archive, "xl/workbook.xml", WorkbookXml(workbook));
            WriteBytes(archive, "xl/_rels/workbook.xml.rels", WorkbookRels(workbook));
            WriteBytes(archive, "xl/sharedStrings.xml", SharedStringsXml(shared));
            WriteBytes(archive, "xl/styles.xml", StylesXml(workbook));
            var tableIndex = 1;
            for (var i = 0; i < workbook.Worksheets.Count; i++)
            {
                cancellation.ThrowIfCancellationRequested();
                var name = "xl/worksheets/sheet" + (i + 1).ToString(CultureInfo.InvariantCulture) + ".xml";
                WriteBytes(archive, name, WorksheetXml(workbook.Worksheets[i], sharedIndex, tableIndex));
                var rels = SheetRels(workbook.Worksheets[i], tableIndex);
                if (rels != null)
                {
                    WriteBytes(archive, "xl/worksheets/_rels/sheet" + (i + 1).ToString(CultureInfo.InvariantCulture) + ".xml.rels", rels);
                }

                foreach (var table in workbook.Worksheets[i].Tables)
                {
                    WriteBytes(archive, "xl/tables/table" + tableIndex.ToString(CultureInfo.InvariantCulture) + ".xml", TableXml(table, tableIndex));
                    tableIndex++;
                }
            }
        }
    }

    private static Dictionary<string, byte[]> ReadParts(Stream stream, KryptonSpreadsheetLoadOptions options, CancellationToken cancellation)
    {
        var parts = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true))
        {
            if (archive.Entries.Count > options.MaxEntries)
            {
                throw new KryptonSpreadsheetFileException("The workbook contains too many package parts.");
            }

            for (var i = 0; i < archive.Entries.Count; i++)
            {
                cancellation.ThrowIfCancellationRequested();
                var entry = archive.Entries[i];
                if (string.IsNullOrEmpty(entry.Name))
                {
                    continue;
                }

                if (entry.Length > options.MaxEntryBytes)
                {
                    throw new KryptonSpreadsheetFileException("A workbook part is larger than the allowed size.");
                }

                parts[entry.FullName.Replace('\\', '/')] = ReadEntry(entry, options.MaxEntryBytes);
            }
        }

        return parts;
    }

    private static byte[] ReadEntry(ZipArchiveEntry entry, long max)
    {
        using (var input = entry.Open())
        using (var memory = new MemoryStream())
        {
            var buffer = new byte[8192];
            long total = 0;
            int read;
            while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
            {
                total += read;
                if (total > max)
                {
                    throw new KryptonSpreadsheetFileException("A workbook part is larger than the allowed size.");
                }

                memory.Write(buffer, 0, read);
            }

            return memory.ToArray();
        }
    }

    private static List<string> ReadSharedStrings(Dictionary<string, byte[]> parts)
    {
        var list = new List<string>();
        if (!parts.TryGetValue("xl/sharedStrings.xml", out var bytes))
        {
            return list;
        }

        using (var reader = Open(bytes))
        {
            while (reader.Read())
            {
                if (reader is { NodeType: XmlNodeType.Element, LocalName: "si" })
                {
                    list.Add(ReadSharedStringItem(reader));
                }
            }
        }

        return list;
    }

    private static string ReadSharedStringItem(XmlReader reader)
    {
        var builder = new StringBuilder();
        if (reader.IsEmptyElement)
        {
            return string.Empty;
        }

        var depth = reader.Depth;
        while (reader.Read() && reader.Depth > depth)
        {
            if (reader is { NodeType: XmlNodeType.Element, LocalName: "t" })
            {
                // Stay on the end element so the next shared-string item is not skipped.
                builder.Append(reader.IsEmptyElement ? string.Empty : reader.ReadString());
            }
        }

        return builder.ToString();
    }

    private static List<KryptonSpreadsheetStyle> ReadStyles(Dictionary<string, byte[]> parts)
    {
        var styles = new List<KryptonSpreadsheetStyle> { new KryptonSpreadsheetStyle() };
        if (!parts.TryGetValue("xl/styles.xml", out var bytes))
        {
            return styles;
        }

        var fonts = new List<KryptonSpreadsheetStyle>();
        var fills = new List<Color>();
        var borders = new List<KryptonSpreadsheetBorders>();
        var numberFormats = new Dictionary<int, string>();
        using (var reader = Open(bytes))
        {
            while (reader.Read())
            {
                if (reader.NodeType != XmlNodeType.Element)
                {
                    continue;
                }

                if (reader.LocalName == "numFmt")
                {
                    var idText = reader.GetAttribute("numFmtId");
                    var code = reader.GetAttribute("formatCode");
                    if (int.TryParse(idText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id) && code != null)
                    {
                        numberFormats[id] = code;
                    }
                }
                else if (reader is { LocalName: "font", Depth: > 1 })
                {
                    fonts.Add(ReadFont(reader));
                }
                else if (reader.LocalName == "fill")
                {
                    fills.Add(ReadFill(reader));
                }
                else if (reader is { LocalName: "border", Depth: > 1 })
                {
                    borders.Add(ReadBorder(reader));
                }
            }
        }

        if (borders.Count == 0)
        {
            borders.Add(new KryptonSpreadsheetBorders());
        }

        styles.Clear();
        using (var reader = Open(bytes))
        {
            var inCellXfs = false;
            while (reader.Read())
            {
                if (reader is { NodeType: XmlNodeType.Element, LocalName: "cellXfs" })
                {
                    inCellXfs = true;
                }
                else if (reader is { NodeType: XmlNodeType.EndElement, LocalName: "cellXfs" })
                {
                    inCellXfs = false;
                }
                else if (inCellXfs && reader is { NodeType: XmlNodeType.Element, LocalName: "xf" })
                {
                    styles.Add(ReadCellXf(reader, fonts, fills, borders, numberFormats));
                }
            }
        }

        if (styles.Count == 0)
        {
            styles.Add(new KryptonSpreadsheetStyle());
        }

        return styles;
    }

    private static KryptonSpreadsheetStyle ReadFont(XmlReader reader)
    {
        var style = new KryptonSpreadsheetStyle();
        if (reader.IsEmptyElement)
        {
            return style;
        }

        var depth = reader.Depth;
        while (reader.Read() && !(reader.NodeType == XmlNodeType.EndElement && reader.Depth == depth))
        {
            if (reader.NodeType != XmlNodeType.Element)
            {
                continue;
            }

            switch (reader.LocalName)
            {
                case "b":
                    style.Bold = true;
                    break;
                case "i":
                    style.Italic = true;
                    break;
                case "u":
                    style.Underline = true;
                    break;
                case "strike":
                    style.Strikethrough = true;
                    break;
                case "name":
                    style.FontName = reader.GetAttribute("val") ?? style.FontName;
                    break;
                case "sz" when float.TryParse(reader.GetAttribute("val"), NumberStyles.Float, CultureInfo.InvariantCulture, out var size):
                    style.FontSize = size;
                    break;
                case "color":
                    style.FontColor = ReadColor(reader.GetAttribute("rgb")) ?? style.FontColor;
                    break;
            }
        }

        return style;
    }

    private static Color ReadFill(XmlReader reader)
    {
        if (reader.IsEmptyElement)
        {
            return Color.Empty;
        }

        var depth = reader.Depth;
        var color = Color.Empty;
        while (reader.Read() && !(reader.NodeType == XmlNodeType.EndElement && reader.Depth == depth))
        {
            if (reader is { NodeType: XmlNodeType.Element, LocalName: "fgColor" })
            {
                color = ReadColor(reader.GetAttribute("rgb")) ?? Color.Empty;
            }
        }

        return color;
    }

    private static KryptonSpreadsheetBorders ReadBorder(XmlReader reader)
    {
        var borders = new KryptonSpreadsheetBorders();
        if (reader.IsEmptyElement)
        {
            return borders;
        }

        var depth = reader.Depth;
        while (reader.Read() && !(reader.NodeType == XmlNodeType.EndElement && reader.Depth == depth))
        {
            if (reader.NodeType != XmlNodeType.Element)
            {
                continue;
            }

            var edge = ReadBorderEdge(reader);
            switch (reader.LocalName)
            {
                case "left":
                    borders.Left = edge;
                    break;
                case "right":
                    borders.Right = edge;
                    break;
                case "top":
                    borders.Top = edge;
                    break;
                case "bottom":
                    borders.Bottom = edge;
                    break;
            }
        }

        return borders;
    }

    private static KryptonSpreadsheetBorderEdge ReadBorderEdge(XmlReader reader)
    {
        var edge = new KryptonSpreadsheetBorderEdge { Style = BorderStyleFromName(reader.GetAttribute("style")) };
        if (reader.IsEmptyElement || edge.Style == KryptonSpreadsheetBorderLineStyle.None)
        {
            return edge;
        }

        var depth = reader.Depth;
        while (reader.Read() && !(reader.NodeType == XmlNodeType.EndElement && reader.Depth == depth))
        {
            if (reader is { NodeType: XmlNodeType.Element, LocalName: "color" })
            {
                edge.Color = ReadColor(reader.GetAttribute("rgb")) ?? Color.Empty;
            }
        }

        return edge;
    }

    private static KryptonSpreadsheetBorderLineStyle BorderStyleFromName(string? name)
    {
        switch (name)
        {
            case "thin":
            case "hair":
                return KryptonSpreadsheetBorderLineStyle.Thin;
            case "medium":
            case "mediumDashed":
            case "mediumDashDot":
            case "mediumDashDotDot":
                return KryptonSpreadsheetBorderLineStyle.Medium;
            case "thick":
                return KryptonSpreadsheetBorderLineStyle.Thick;
            case "dashed":
            case "dashDot":
            case "dashDotDot":
                return KryptonSpreadsheetBorderLineStyle.Dashed;
            case "dotted":
                return KryptonSpreadsheetBorderLineStyle.Dotted;
            case "double":
                return KryptonSpreadsheetBorderLineStyle.Double;
            default:
                return KryptonSpreadsheetBorderLineStyle.None;
        }
    }

    private static string BorderStyleName(KryptonSpreadsheetBorderLineStyle style)
    {
        switch (style)
        {
            case KryptonSpreadsheetBorderLineStyle.Thin: return "thin";
            case KryptonSpreadsheetBorderLineStyle.Medium: return "medium";
            case KryptonSpreadsheetBorderLineStyle.Thick: return "thick";
            case KryptonSpreadsheetBorderLineStyle.Dashed: return "dashed";
            case KryptonSpreadsheetBorderLineStyle.Dotted: return "dotted";
            case KryptonSpreadsheetBorderLineStyle.Double: return "double";
            default: return string.Empty;
        }
    }

    private static KryptonSpreadsheetStyle ReadCellXf(XmlReader reader, List<KryptonSpreadsheetStyle> fonts, List<Color> fills, List<KryptonSpreadsheetBorders> borders, Dictionary<int, string> numberFormats)
    {
        var style = new KryptonSpreadsheetStyle();
        if (int.TryParse(reader.GetAttribute("fontId"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var fontId)
            && fontId >= 0 && fontId < fonts.Count)
        {
            var font = fonts[fontId];
            style.FontName = font.FontName;
            style.FontSize = font.FontSize;
            style.Bold = font.Bold;
            style.Italic = font.Italic;
            style.Underline = font.Underline;
            style.Strikethrough = font.Strikethrough;
            style.FontColor = font.FontColor;
        }

        if (int.TryParse(reader.GetAttribute("fillId"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var fillId)
            && fillId >= 0 && fillId < fills.Count)
        {
            style.FillColor = fills[fillId];
        }

        if (int.TryParse(reader.GetAttribute("borderId"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var borderId)
            && borderId >= 0 && borderId < borders.Count)
        {
            style.Borders = borders[borderId].Clone();
        }

        if (int.TryParse(reader.GetAttribute("numFmtId"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var formatId))
        {
            style.NumberFormat = NumberFormatFromId(formatId, numberFormats);
        }

        ApplyAlignment(style, reader.GetAttribute("horizontal"), reader.GetAttribute("vertical"), reader.GetAttribute("wrapText"));
        if (!reader.IsEmptyElement)
        {
            var depth = reader.Depth;
            while (reader.Read() && !(reader.NodeType == XmlNodeType.EndElement && reader.Depth == depth))
            {
                if (reader is { NodeType: XmlNodeType.Element, LocalName: "alignment" })
                {
                    ApplyAlignment(style, reader.GetAttribute("horizontal"), reader.GetAttribute("vertical"), reader.GetAttribute("wrapText"));
                }
            }
        }

        return style;
    }

    private static void ApplyAlignment(KryptonSpreadsheetStyle style, string? horizontal, string? vertical, string? wrap)
    {
        if (horizontal == "left")
        {
            style.HorizontalAlignment = KryptonSpreadsheetHorizontalAlignment.Left;
        }
        else if (horizontal == "center")
        {
            style.HorizontalAlignment = KryptonSpreadsheetHorizontalAlignment.Center;
        }
        else if (horizontal == "right")
        {
            style.HorizontalAlignment = KryptonSpreadsheetHorizontalAlignment.Right;
        }

        if (vertical == "top")
        {
            style.VerticalAlignment = KryptonSpreadsheetVerticalAlignment.Top;
        }
        else if (vertical == "center")
        {
            style.VerticalAlignment = KryptonSpreadsheetVerticalAlignment.Center;
        }
        else if (vertical == "bottom")
        {
            style.VerticalAlignment = KryptonSpreadsheetVerticalAlignment.Bottom;
        }

        if (wrap == "1" || string.Equals(wrap, "true", StringComparison.OrdinalIgnoreCase))
        {
            style.WrapText = true;
        }
    }

    private static KryptonSpreadsheetNumberFormat NumberFormatFromId(int id, Dictionary<int, string> custom)
    {
        switch (id)
        {
            case 0: return KryptonSpreadsheetNumberFormat.General;
            case 1:
            case 3: return KryptonSpreadsheetNumberFormat.Number(0);
            case 2:
            case 4: return KryptonSpreadsheetNumberFormat.Number(2);
            case 5:
            case 6:
            case 7:
            case 8: return KryptonSpreadsheetNumberFormat.Currency(2);
            case 9:
            case 10: return KryptonSpreadsheetNumberFormat.Percentage(id == 10 ? 2 : 0);
            case 11: return KryptonSpreadsheetNumberFormat.Scientific(2);
            case 14: return KryptonSpreadsheetNumberFormat.Date();
            case 20:
            case 21: return KryptonSpreadsheetNumberFormat.Time();
            case 37:
            case 38:
            case 39:
            case 40: return KryptonSpreadsheetNumberFormat.Accounting(2);
            case 49: return KryptonSpreadsheetNumberFormat.Text();
            default:
                return custom.TryGetValue(id, out var code)
                    ? NumberFormatFromCode(code)
                    : KryptonSpreadsheetNumberFormat.General;
        }
    }

    private static KryptonSpreadsheetNumberFormat NumberFormatFromCode(string code)
    {
        if (code.StartsWith("_($#,##0", StringComparison.Ordinal))
        {
            return KryptonSpreadsheetNumberFormat.Accounting(DecimalPlacesIn(code));
        }

        if (code.StartsWith("$#,##0", StringComparison.Ordinal))
        {
            return KryptonSpreadsheetNumberFormat.Currency(DecimalPlacesIn(code));
        }

        if (code.Length > 0 && code[0] == '0')
        {
            var percent = code.EndsWith("%", StringComparison.Ordinal);
            var body = percent ? code.Substring(0, code.Length - 1) : code;
            if (body == "0" || (body.StartsWith("0.", StringComparison.Ordinal) && AllZeros(body, 2)))
            {
                var places = body.Length == 1 ? 0 : body.Length - 2;
                return percent
                    ? KryptonSpreadsheetNumberFormat.Percentage(places)
                    : KryptonSpreadsheetNumberFormat.Number(places);
            }
        }

        return KryptonSpreadsheetNumberFormat.Custom(code);
    }

    private static int DecimalPlacesIn(string code)
    {
        var dot = code.IndexOf('.');
        if (dot < 0)
        {
            return 0;
        }

        var places = 0;
        for (var i = dot + 1; i < code.Length && code[i] == '0'; i++)
        {
            places++;
        }

        return places;
    }

    private static bool AllZeros(string text, int start)
    {
        if (start >= text.Length)
        {
            return false;
        }

        for (var i = start; i < text.Length; i++)
        {
            if (text[i] != '0')
            {
                return false;
            }
        }

        return true;
    }

    private static List<SheetInfo> ReadSheetList(byte[] workbookXml)
    {
        var list = new List<SheetInfo>();
        using (var reader = Open(workbookXml))
        {
            while (reader.Read())
            {
                if (reader is { NodeType: XmlNodeType.Element, LocalName: "sheet" })
                {
                    var state = reader.GetAttribute("state");
                    list.Add(new SheetInfo
                    {
                        Name = reader.GetAttribute("name") ?? "Sheet",
                        RelationshipId = reader.GetAttribute("id", RelationshipNs) ?? reader.GetAttribute("id") ?? string.Empty,
                        Hidden = string.Equals(state, "hidden", StringComparison.OrdinalIgnoreCase)
                                 || string.Equals(state, "veryHidden", StringComparison.OrdinalIgnoreCase)
                    });
                }
            }
        }

        return list;
    }

    private static Dictionary<string, string> ReadRelationships(Dictionary<string, byte[]> parts, string name)
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (!parts.TryGetValue(name, out var bytes))
        {
            return map;
        }

        using (var reader = Open(bytes))
        {
            while (reader.Read())
            {
                if (reader is { NodeType: XmlNodeType.Element, LocalName: "Relationship" })
                {
                    var id = reader.GetAttribute("Id");
                    var target = reader.GetAttribute("Target");
                    if (!string.IsNullOrEmpty(id) && target != null)
                    {
                        map[id] = target;
                    }
                }
            }
        }

        return map;
    }

    private static void ReadCore(Dictionary<string, byte[]> parts, KryptonSpreadsheetWorkbook workbook)
    {
        if (!parts.TryGetValue("docProps/core.xml", out var bytes))
        {
            return;
        }

        using (var reader = Open(bytes))
        {
            while (reader.Read())
            {
                if (reader.NodeType != XmlNodeType.Element)
                {
                    continue;
                }

                if (reader.LocalName == "title")
                {
                    workbook.Title = reader.ReadElementContentAsString();
                }
                else if (reader.LocalName == "creator")
                {
                    workbook.Creator = reader.ReadElementContentAsString();
                }
                else if (reader.LocalName == "subject")
                {
                    workbook.Subject = reader.ReadElementContentAsString();
                }
            }
        }
    }

    private static void ReadWorksheet(KryptonSpreadsheetWorksheet sheet, byte[] bytes, List<string> strings, List<KryptonSpreadsheetStyle> styles, Dictionary<string, byte[]> parts, string partName, List<string> warnings)
    {
        var sharedMasters = new Dictionary<string, SharedFormula>();
        using (var reader = Open(bytes))
        {
            string? currentRow = null;
            while (reader.Read())
            {
                if (reader.NodeType != XmlNodeType.Element)
                {
                    continue;
                }

                if (reader.LocalName == "pane")
                {
                    int.TryParse(reader.GetAttribute("ySplit"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var rows);
                    int.TryParse(reader.GetAttribute("xSplit"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var columns);
                    sheet.FreezePanes(rows, columns);
                }
                else if (reader.LocalName == "col")
                {
                    ReadColumns(sheet, reader);
                }
                else if (reader.LocalName == "row")
                {
                currentRow = reader.GetAttribute("r");
                    if (int.TryParse(currentRow, NumberStyles.Integer, CultureInfo.InvariantCulture, out var rowNumber))
                    {
                        if (string.Equals(reader.GetAttribute("hidden"), "1", StringComparison.Ordinal))
                        {
                            sheet.SetRowHidden(rowNumber, true);
                        }

                        if (double.TryParse(reader.GetAttribute("ht"), NumberStyles.Float, CultureInfo.InvariantCulture, out var points))
                        {
                            sheet.SetRowHeight(rowNumber, PointsToPixels(points));
                        }
                    }
                }
                else if (reader.LocalName == "c")
                {
                    ReadCell(sheet, reader, strings, styles, sharedMasters, warnings);
                }
                else if (reader.LocalName == "mergeCell")
                {
                    var reference = reader.GetAttribute("ref");
                    if (KryptonSpreadsheetRange.TryParse(reference, out var range))
                    {
                        sheet.Merge(range);
                    }
                }
                else if (reader.LocalName == "sheetProtection")
                {
                    sheet.IsProtected = true;
                }
            }
        }

        var relName = Path.GetDirectoryName(partName)?.Replace('\\', '/') + "/_rels/" + Path.GetFileName(partName) + ".rels";
        if (parts.TryGetValue(relName, out var relBytes))
        {
            using (var reader = Open(relBytes))
            {
                while (reader.Read())
                {
                    if (reader is { NodeType: XmlNodeType.Element, LocalName: "Relationship" })
                    {
                        var id = reader.GetAttribute("Id");
                        var type = reader.GetAttribute("Type");
                        var target = reader.GetAttribute("Target");
                        if (!string.IsNullOrEmpty(id) && type != null && target != null
                            && type.IndexOf("/table", StringComparison.OrdinalIgnoreCase) < 0)
                        {
                            sheet.ExtraRelationships.Add((id, type, target));
                            warnings.Add("Preserved worksheet relationship " + type + ".");
                        }
                    }
                }
            }
        }
    }

    private static void ReadTables(KryptonSpreadsheetWorksheet sheet, Dictionary<string, byte[]> parts, string partName, List<string> warnings)
    {
        var relName = Path.GetDirectoryName(partName)?.Replace('\\', '/') + "/_rels/" + Path.GetFileName(partName) + ".rels";
        if (!parts.TryGetValue(relName, out var relBytes))
        {
            return;
        }

        using (var reader = Open(relBytes))
        {
            while (reader.Read())
            {
                if (reader is { NodeType: XmlNodeType.Element, LocalName: "Relationship" })
                {
                    var type = reader.GetAttribute("Type");
                    var target = reader.GetAttribute("Target");
                    if (type == null || target == null || type.IndexOf("/table", StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        continue;
                    }

                    var tablePart = Normalize("xl/", target.Replace("../", string.Empty));
                    if (!tablePart.StartsWith("xl/tables/", StringComparison.OrdinalIgnoreCase))
                    {
                        tablePart = "xl/tables/" + Path.GetFileName(target);
                    }

                    if (!parts.TryGetValue(tablePart, out var tableBytes))
                    {
                        warnings.Add("Missing table part " + tablePart + ".");
                        continue;
                    }

                    ReadTable(sheet, tableBytes);
                }
            }
        }
    }

    private static void ReadTable(KryptonSpreadsheetWorksheet sheet, byte[] bytes)
    {
        using (var reader = Open(bytes))
        {
            string? name = null;
            string? reference = null;
            var header = true;
            var totals = false;
            while (reader.Read())
            {
                if (reader.NodeType != XmlNodeType.Element || reader.LocalName != "table")
                {
                    continue;
                }

                name = reader.GetAttribute("displayName") ?? reader.GetAttribute("name");
                reference = reader.GetAttribute("ref");
                header = !string.Equals(reader.GetAttribute("headerRowCount"), "0", StringComparison.Ordinal);
                totals = string.Equals(reader.GetAttribute("totalsRowCount"), "1", StringComparison.Ordinal);
                break;
            }

            if (string.IsNullOrEmpty(name) || !KryptonSpreadsheetRange.TryParse(reference, out var range))
            {
                return;
            }

            sheet.AddTable(name!, range, header, totals);
        }
    }

    private static byte[] TableXml(KryptonSpreadsheetTable table, int id)
    {
        var settings = WriterSettings();
        using (var memory = new MemoryStream())
        using (var writer = XmlWriter.Create(memory, settings))
        {
            writer.WriteStartElement("table", SpreadsheetNs);
            writer.WriteAttributeString("id", id.ToString(CultureInfo.InvariantCulture));
            writer.WriteAttributeString("name", table.Name);
            writer.WriteAttributeString("displayName", table.Name);
            writer.WriteAttributeString("ref", table.Range.TopLeft + ":" + new KryptonSpreadsheetAddress(table.Range.Right, table.Range.Bottom));
            writer.WriteAttributeString("headerRowCount", table.HasHeaders ? "1" : "0");
            if (table.HasTotals)
            {
                writer.WriteAttributeString("totalsRowCount", "1");
            }

            writer.WriteStartElement("tableColumns");
            writer.WriteAttributeString("count", table.ColumnNames.Count.ToString(CultureInfo.InvariantCulture));
            for (var i = 0; i < table.ColumnNames.Count; i++)
            {
                writer.WriteStartElement("tableColumn");
                writer.WriteAttributeString("id", (i + 1).ToString(CultureInfo.InvariantCulture));
                writer.WriteAttributeString("name", table.ColumnNames[i]);
                writer.WriteEndElement();
            }

            writer.WriteEndElement();
            writer.WriteEndElement();
            writer.Flush();
            return memory.ToArray();
        }
    }

    private static void ReadColumns(KryptonSpreadsheetWorksheet sheet, XmlReader reader)
    {
        if (!int.TryParse(reader.GetAttribute("min"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var min)
            || !int.TryParse(reader.GetAttribute("max"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var max))
        {
            return;
        }

        var hidden = string.Equals(reader.GetAttribute("hidden"), "1", StringComparison.Ordinal);
        var hasWidth = double.TryParse(reader.GetAttribute("width"), NumberStyles.Float, CultureInfo.InvariantCulture, out var width);
        max = Math.Min(max, min + 256);
        for (var column = min; column <= max; column++)
        {
            if (hidden)
            {
                sheet.SetColumnHidden(column, true);
            }

            if (hasWidth)
            {
                sheet.SetColumnWidth(column, Math.Max(1, (int)Math.Round(width * 8d)));
            }
        }
    }

    private static void ReadCell(KryptonSpreadsheetWorksheet sheet, XmlReader reader, List<string> strings, List<KryptonSpreadsheetStyle> styles, Dictionary<string, SharedFormula> masters, List<string> warnings)
    {
        var reference = reader.GetAttribute("r");
        if (!KryptonSpreadsheetAddress.TryParse(reference, out var address))
        {
            return;
        }

        var type = reader.GetAttribute("t") ?? "n";
        var styleIndex = 0;
        if (int.TryParse(reader.GetAttribute("s"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var style) && style >= 0 && style < styles.Count)
        {
            styleIndex = style;
        }

        string? formula = null;
        string? value = null;
        string? inline = null;
        if (!reader.IsEmptyElement)
        {
            var depth = reader.Depth;
            while (reader.Read() && reader.Depth > depth)
            {
                if (reader.NodeType != XmlNodeType.Element)
                {
                    continue;
                }

                if (reader.LocalName == "f")
                {
                    var shared = reader.GetAttribute("t");
                    var si = reader.GetAttribute("si");
                    // ReadString stops on the end element. ReadElementContentAsString would move onto the next cell and the outer loop would skip it.
                    var text = reader.IsEmptyElement ? string.Empty : reader.ReadString();
                    if (string.Equals(shared, "shared", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(si))
                    {
                        if (!string.IsNullOrEmpty(text))
                        {
                            masters[si] = new SharedFormula { Origin = address, Text = text };
                            formula = text;
                        }
                        else if (masters.TryGetValue(si, out var master))
                        {
                            formula = Strip(SpreadsheetFormulaEngine.Adjust(master.Text, address.Column - master.Origin.Column, address.Row - master.Origin.Row));
                        }
                    }
                    else if (string.Equals(shared, "array", StringComparison.OrdinalIgnoreCase))
                    {
                        formula = text;
                        warnings.Add("Array formula at " + address + " is stored but not spilled.");
                    }
                    else
                    {
                        formula = text;
                    }
                }
                else if (reader.LocalName == "v")
                {
                    value = reader.IsEmptyElement ? string.Empty : reader.ReadString();
                }
                else if (reader.LocalName == "is")
                {
                    inline = ReadSharedStringItem(reader);
                }
            }
        }

        if (!string.IsNullOrEmpty(formula))
        {
            sheet.SetFormula(address, formula);
        }
        else if (type == "s" && int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var stringIndex) && stringIndex >= 0 && stringIndex < strings.Count)
        {
            sheet.SetValue(address, KryptonSpreadsheetValue.FromText(strings[stringIndex]));
        }
        else if (type == "inlineStr" || type == "str")
        {
            sheet.SetValue(address, KryptonSpreadsheetValue.FromText(inline ?? value ?? string.Empty));
        }
        else if (type == "b")
        {
            sheet.SetValue(address, KryptonSpreadsheetValue.FromBoolean(value == "1"));
        }
        else if (type == "e")
        {
            var error = KryptonSpreadsheetValue.ErrorFromDisplay(value);
            sheet.SetValue(address, KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : error));
        }
        else if (type == "d" && DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var date))
        {
            sheet.SetValue(address, KryptonSpreadsheetValue.FromDateTime(date));
        }
        else if (!string.IsNullOrEmpty(value) && double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
        {
            var format = styles[Math.Min(styleIndex, styles.Count - 1)].NumberFormat;
            if (format != null && (format.Kind == KryptonSpreadsheetNumberFormatKind.Date || format.Kind == KryptonSpreadsheetNumberFormatKind.Time))
            {
                try
                {
                    sheet.SetValue(address, KryptonSpreadsheetValue.FromDateTime(DateTime.FromOADate(number)));
                }
                catch (ArgumentException)
                {
                    sheet.SetValue(address, KryptonSpreadsheetValue.FromNumber(number));
                }
            }
            else
            {
                sheet.SetValue(address, KryptonSpreadsheetValue.FromNumber(number));
            }
        }

        if (styleIndex > 0)
        {
            sheet.SetStyle(address, styles[styleIndex]);
        }
    }

    private static byte[] ContentTypes(KryptonSpreadsheetWorkbook workbook)
    {
        var settings = WriterSettings();
        using (var memory = new MemoryStream())
        using (var writer = XmlWriter.Create(memory, settings))
        {
            writer.WriteStartElement("Types", ContentTypesNs);
            WriteDefault(writer, "rels", "application/vnd.openxmlformats-package.relationships+xml");
            WriteDefault(writer, "xml", "application/xml");
            WriteOverride(writer, "/xl/workbook.xml", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml");
            WriteOverride(writer, "/xl/styles.xml", "application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml");
            WriteOverride(writer, "/xl/sharedStrings.xml", "application/vnd.openxmlformats-officedocument.spreadsheetml.sharedStrings+xml");
            WriteOverride(writer, "/docProps/core.xml", "application/vnd.openxmlformats-package.core-properties+xml");
            for (var i = 0; i < workbook.Worksheets.Count; i++)
            {
                WriteOverride(writer, "/xl/worksheets/sheet" + (i + 1).ToString(CultureInfo.InvariantCulture) + ".xml", "application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml");
            }

            var tableIndex = 1;
            for (var i = 0; i < workbook.Worksheets.Count; i++)
            {
                foreach (var table in workbook.Worksheets[i].Tables)
                {
                    WriteOverride(writer, "/xl/tables/table" + tableIndex.ToString(CultureInfo.InvariantCulture) + ".xml", "application/vnd.openxmlformats-officedocument.spreadsheetml.table+xml");
                    tableIndex++;
                }
            }

            writer.WriteEndElement();
            writer.Flush();
            return memory.ToArray();
        }
    }

    private static byte[] PackageRels()
    {
        return Relationships(
            ("rId1", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument", "xl/workbook.xml"),
            ("rId2", "http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties", "docProps/core.xml"));
    }

    private static byte[] WorkbookRels(KryptonSpreadsheetWorkbook workbook)
    {
        var items = new List<(string, string, string)>
        {
            ("rIdStyles", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles", "styles.xml"),
            ("rIdStrings", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/sharedStrings", "sharedStrings.xml")
        };
        for (var i = 0; i < workbook.Worksheets.Count; i++)
        {
            items.Add(("rId" + (i + 1).ToString(CultureInfo.InvariantCulture), "http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet", "worksheets/sheet" + (i + 1).ToString(CultureInfo.InvariantCulture) + ".xml"));
        }

        return Relationships(items.ToArray());
    }

    private static byte[]? SheetRels(KryptonSpreadsheetWorksheet sheet, int tableIndex)
    {
        var items = new List<(string, string, string)>();
        for (var i = 0; i < sheet.ExtraRelationships.Count; i++)
        {
            var item = sheet.ExtraRelationships[i];
            items.Add((item.Id, item.Type, item.Target));
        }

        for (var i = 0; i < sheet.Tables.Count; i++)
        {
            items.Add(("rIdTable" + (i + 1).ToString(CultureInfo.InvariantCulture), "http://schemas.openxmlformats.org/officeDocument/2006/relationships/table", "../tables/table" + tableIndex.ToString(CultureInfo.InvariantCulture) + ".xml"));
            tableIndex++;
        }

        return items.Count == 0 ? null : Relationships(items.ToArray());
    }

    private static byte[] Relationships(params (string Id, string Type, string Target)[] items)
    {
        var settings = WriterSettings();
        using (var memory = new MemoryStream())
        using (var writer = XmlWriter.Create(memory, settings))
        {
            writer.WriteStartElement("Relationships", PackageRelationshipNs);
            for (var i = 0; i < items.Length; i++)
            {
                writer.WriteStartElement("Relationship");
                writer.WriteAttributeString("Id", items[i].Id);
                writer.WriteAttributeString("Type", items[i].Type);
                writer.WriteAttributeString("Target", items[i].Target);
                writer.WriteEndElement();
            }

            writer.WriteEndElement();
            writer.Flush();
            return memory.ToArray();
        }
    }

    private static byte[] CoreProperties(KryptonSpreadsheetWorkbook workbook)
    {
        var settings = WriterSettings();
        using (var memory = new MemoryStream())
        using (var writer = XmlWriter.Create(memory, settings))
        {
            writer.WriteStartElement("cp", "coreProperties", CoreNs);
            writer.WriteAttributeString("xmlns", "dc", null, DcNs);
            writer.WriteAttributeString("xmlns", "dcterms", null, DcTermsNs);
            writer.WriteAttributeString("xmlns", "xsi", null, XsiNs);
            writer.WriteElementString("dc", "title", DcNs, workbook.Title ?? string.Empty);
            writer.WriteElementString("dc", "subject", DcNs, workbook.Subject ?? string.Empty);
            writer.WriteElementString("dc", "creator", DcNs, workbook.Creator ?? string.Empty);
            writer.WriteEndElement();
            writer.Flush();
            return memory.ToArray();
        }
    }

    private static byte[] WorkbookXml(KryptonSpreadsheetWorkbook workbook)
    {
        var settings = WriterSettings();
        using (var memory = new MemoryStream())
        using (var writer = XmlWriter.Create(memory, settings))
        {
            writer.WriteStartElement("workbook", SpreadsheetNs);
            writer.WriteAttributeString("xmlns", "r", null, RelationshipNs);
            writer.WriteStartElement("sheets");
            for (var i = 0; i < workbook.Worksheets.Count; i++)
            {
                var sheet = workbook.Worksheets[i];
                writer.WriteStartElement("sheet");
                writer.WriteAttributeString("name", sheet.Name);
                writer.WriteAttributeString("sheetId", (i + 1).ToString(CultureInfo.InvariantCulture));
                if (sheet.IsHidden)
                {
                    writer.WriteAttributeString("state", "hidden");
                }

                writer.WriteAttributeString("r", "id", RelationshipNs, "rId" + (i + 1).ToString(CultureInfo.InvariantCulture));
                writer.WriteEndElement();
            }

            writer.WriteEndElement();
            writer.WriteEndElement();
            writer.Flush();
            return memory.ToArray();
        }
    }

    private static byte[] SharedStringsXml(List<string> shared)
    {
        var settings = WriterSettings();
        using (var memory = new MemoryStream())
        using (var writer = XmlWriter.Create(memory, settings))
        {
            writer.WriteStartElement("sst", SpreadsheetNs);
            writer.WriteAttributeString("count", shared.Count.ToString(CultureInfo.InvariantCulture));
            writer.WriteAttributeString("uniqueCount", shared.Count.ToString(CultureInfo.InvariantCulture));
            for (var i = 0; i < shared.Count; i++)
            {
                writer.WriteStartElement("si");
                writer.WriteStartElement("t");
                if (NeedsPreserve(shared[i]))
                {
                    writer.WriteAttributeString("xml", "space", null, "preserve");
                }

                writer.WriteString(shared[i]);
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            writer.WriteEndElement();
            writer.Flush();
            return memory.ToArray();
        }
    }

    private static byte[] StylesXml(KryptonSpreadsheetWorkbook workbook)
    {
        var settings = WriterSettings();
        using (var memory = new MemoryStream())
        using (var writer = XmlWriter.Create(memory, settings))
        {
            writer.WriteStartElement("styleSheet", SpreadsheetNs);
            var customFormats = new Dictionary<string, int>(StringComparer.Ordinal);
            var nextFormatId = 164;
            var formatIds = new int[workbook.Styles.Count];
            for (var i = 0; i < workbook.Styles.Count; i++)
            {
                formatIds[i] = AssignNumberFormatId(workbook.Styles[i].NumberFormat, customFormats, ref nextFormatId);
            }

            if (customFormats.Count > 0)
            {
                writer.WriteStartElement("numFmts");
                writer.WriteAttributeString("count", customFormats.Count.ToString(CultureInfo.InvariantCulture));
                foreach (var pair in customFormats)
                {
                    writer.WriteStartElement("numFmt");
                    writer.WriteAttributeString("numFmtId", pair.Value.ToString(CultureInfo.InvariantCulture));
                    writer.WriteAttributeString("formatCode", pair.Key);
                    writer.WriteEndElement();
                }

                writer.WriteEndElement();
            }

            writer.WriteStartElement("fonts");
            writer.WriteAttributeString("count", workbook.Styles.Count.ToString(CultureInfo.InvariantCulture));
            for (var i = 0; i < workbook.Styles.Count; i++)
            {
                var style = workbook.Styles[i];
                writer.WriteStartElement("font");
                if (style.Bold)
                {
                    writer.WriteElementString("b", string.Empty);
                }

                if (style.Italic)
                {
                    writer.WriteElementString("i", string.Empty);
                }

                if (style.Underline)
                {
                    writer.WriteElementString("u", string.Empty);
                }

                if (style.Strikethrough)
                {
                    writer.WriteElementString("strike", string.Empty);
                }

                writer.WriteStartElement("sz");
                writer.WriteAttributeString("val", style.FontSize.ToString(CultureInfo.InvariantCulture));
                writer.WriteEndElement();
                if (style.FontColor != Color.Empty)
                {
                    writer.WriteStartElement("color");
                    writer.WriteAttributeString("rgb", ToRgb(style.FontColor));
                    writer.WriteEndElement();
                }

                writer.WriteStartElement("name");
                writer.WriteAttributeString("val", string.IsNullOrEmpty(style.FontName) ? "Calibri" : style.FontName);
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            writer.WriteEndElement();
            writer.WriteStartElement("fills");
            writer.WriteAttributeString("count", (workbook.Styles.Count + 2).ToString(CultureInfo.InvariantCulture));
            WritePattern(writer, "none", Color.Empty);
            WritePattern(writer, "gray125", Color.Empty);
            for (var i = 0; i < workbook.Styles.Count; i++)
            {
                WritePattern(writer, workbook.Styles[i].FillColor == Color.Empty ? "none" : "solid", workbook.Styles[i].FillColor);
            }

            writer.WriteEndElement();
            writer.WriteStartElement("borders");
            writer.WriteAttributeString("count", workbook.Styles.Count.ToString(CultureInfo.InvariantCulture));
            for (var i = 0; i < workbook.Styles.Count; i++)
            {
                WriteBorder(writer, workbook.Styles[i].Borders);
            }

            writer.WriteEndElement();
            writer.WriteStartElement("cellXfs");
            writer.WriteAttributeString("count", workbook.Styles.Count.ToString(CultureInfo.InvariantCulture));
            for (var i = 0; i < workbook.Styles.Count; i++)
            {
                var style = workbook.Styles[i];
                writer.WriteStartElement("xf");
                writer.WriteAttributeString("numFmtId", formatIds[i].ToString(CultureInfo.InvariantCulture));
                writer.WriteAttributeString("fontId", i.ToString(CultureInfo.InvariantCulture));
                writer.WriteAttributeString("fillId", (i + 2).ToString(CultureInfo.InvariantCulture));
                writer.WriteAttributeString("borderId", i.ToString(CultureInfo.InvariantCulture));
                writer.WriteAttributeString("xfId", "0");
                writer.WriteAttributeString("applyFont", "1");
                writer.WriteAttributeString("applyFill", "1");
                writer.WriteAttributeString("applyBorder", "1");
                writer.WriteAttributeString("applyNumberFormat", "1");
                if (style.HorizontalAlignment != KryptonSpreadsheetHorizontalAlignment.General
                    || style.VerticalAlignment != KryptonSpreadsheetVerticalAlignment.Bottom
                    || style.WrapText)
                {
                    writer.WriteAttributeString("applyAlignment", "1");
                    writer.WriteStartElement("alignment");
                    if (style.HorizontalAlignment != KryptonSpreadsheetHorizontalAlignment.General)
                    {
                        writer.WriteAttributeString("horizontal", style.HorizontalAlignment.ToString().ToLowerInvariant());
                    }

                    if (style.VerticalAlignment != KryptonSpreadsheetVerticalAlignment.Bottom)
                    {
                        writer.WriteAttributeString("vertical", style.VerticalAlignment.ToString().ToLowerInvariant());
                    }

                    if (style.WrapText)
                    {
                        writer.WriteAttributeString("wrapText", "1");
                    }

                    writer.WriteEndElement();
                }

                writer.WriteEndElement();
            }

            writer.WriteEndElement();
            writer.WriteEndElement();
            writer.Flush();
            return memory.ToArray();
        }
    }

    private static byte[] WorksheetXml(KryptonSpreadsheetWorksheet sheet, Dictionary<string, int> sharedIndex, int tableIndex)
    {
        var settings = WriterSettings();
        var rows = new SortedDictionary<int, List<KeyValuePair<long, SpreadsheetCellData>>>();
        foreach (var pair in sheet.EnumerateCells())
        {
            if (pair.Value.IsSpillCell)
            {
                continue;
            }

            var address = KryptonSpreadsheetAddress.FromKey(pair.Key);
            if (!rows.TryGetValue(address.Row, out var list))
            {
                list = new List<KeyValuePair<long, SpreadsheetCellData>>();
                rows.Add(address.Row, list);
            }

            list.Add(pair);
        }

        using (var memory = new MemoryStream())
        using (var writer = XmlWriter.Create(memory, settings))
        {
            writer.WriteStartElement("worksheet", SpreadsheetNs);
            if (sheet.FreezeRows > 0 || sheet.FreezeColumns > 0)
            {
                writer.WriteStartElement("sheetViews");
                writer.WriteStartElement("sheetView");
                writer.WriteAttributeString("workbookViewId", "0");
                writer.WriteStartElement("pane");
                if (sheet.FreezeColumns > 0)
                {
                    writer.WriteAttributeString("xSplit", sheet.FreezeColumns.ToString(CultureInfo.InvariantCulture));
                }

                if (sheet.FreezeRows > 0)
                {
                    writer.WriteAttributeString("ySplit", sheet.FreezeRows.ToString(CultureInfo.InvariantCulture));
                }

                writer.WriteAttributeString("state", "frozen");
                writer.WriteEndElement();
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            if (sheet.TryGetUsedRange(out var used))
            {
                writer.WriteStartElement("cols");
                for (var column = used.Left; column <= used.Right; column++)
                {
                    writer.WriteStartElement("col");
                    writer.WriteAttributeString("min", column.ToString(CultureInfo.InvariantCulture));
                    writer.WriteAttributeString("max", column.ToString(CultureInfo.InvariantCulture));
                    writer.WriteAttributeString("width", (sheet.GetColumnWidth(column) / 8d).ToString("0.##", CultureInfo.InvariantCulture));
                    writer.WriteAttributeString("customWidth", "1");
                    if (sheet.IsColumnHidden(column))
                    {
                        writer.WriteAttributeString("hidden", "1");
                    }

                    writer.WriteEndElement();
                }

                writer.WriteEndElement();
            }

            writer.WriteStartElement("sheetData");
            foreach (var row in rows)
            {
                writer.WriteStartElement("row");
                writer.WriteAttributeString("r", row.Key.ToString(CultureInfo.InvariantCulture));
                writer.WriteAttributeString("ht", PixelsToPoints(sheet.GetRowHeight(row.Key)).ToString("0.##", CultureInfo.InvariantCulture));
                writer.WriteAttributeString("customHeight", "1");
                if (sheet.IsRowHidden(row.Key))
                {
                    writer.WriteAttributeString("hidden", "1");
                }

                row.Value.Sort((left, right) => KryptonSpreadsheetAddress.FromKey(left.Key).Column.CompareTo(KryptonSpreadsheetAddress.FromKey(right.Key).Column));
                for (var i = 0; i < row.Value.Count; i++)
                {
                    WriteCell(writer, row.Value[i], sharedIndex);
                }

                writer.WriteEndElement();
            }

            writer.WriteEndElement();
            if (sheet.MergedRanges.Count > 0)
            {
                writer.WriteStartElement("mergeCells");
                writer.WriteAttributeString("count", sheet.MergedRanges.Count.ToString(CultureInfo.InvariantCulture));
                for (var i = 0; i < sheet.MergedRanges.Count; i++)
                {
                    writer.WriteStartElement("mergeCell");
                    writer.WriteAttributeString("ref", sheet.MergedRanges[i].TopLeft + ":" + new KryptonSpreadsheetAddress(sheet.MergedRanges[i].Right, sheet.MergedRanges[i].Bottom));
                    writer.WriteEndElement();
                }

                writer.WriteEndElement();
            }

            if (sheet.IsProtected)
            {
                writer.WriteStartElement("sheetProtection");
                writer.WriteAttributeString("sheet", "1");
                writer.WriteEndElement();
            }

            if (sheet.Tables.Count > 0)
            {
                writer.WriteStartElement("tableParts");
                writer.WriteAttributeString("count", sheet.Tables.Count.ToString(CultureInfo.InvariantCulture));
                for (var i = 0; i < sheet.Tables.Count; i++)
                {
                    writer.WriteStartElement("tablePart");
                    writer.WriteAttributeString("id", RelationshipNs, "rIdTable" + (i + 1).ToString(CultureInfo.InvariantCulture));
                    writer.WriteEndElement();
                }

                writer.WriteEndElement();
            }

            writer.WriteEndElement();
            writer.Flush();
            return memory.ToArray();
        }
    }

    private static void WriteCell(XmlWriter writer, KeyValuePair<long, SpreadsheetCellData> pair, Dictionary<string, int> sharedIndex)
    {
        var address = KryptonSpreadsheetAddress.FromKey(pair.Key);
        var data = pair.Value;
        writer.WriteStartElement("c");
        writer.WriteAttributeString("r", address.ToString());
        if (data.StyleIndex > 0)
        {
            writer.WriteAttributeString("s", data.StyleIndex.ToString(CultureInfo.InvariantCulture));
        }

        var value = string.IsNullOrEmpty(data.Formula) ? data.Value : data.Cached;
        if (!string.IsNullOrEmpty(data.Formula))
        {
            if (value.Kind == KryptonSpreadsheetValueKind.Text)
            {
                writer.WriteAttributeString("t", "str");
            }
            else if (value.IsError)
            {
                writer.WriteAttributeString("t", "e");
            }

            writer.WriteElementString("f", Strip(data.Formula));
            if (!value.IsEmpty)
            {
                writer.WriteElementString("v", CellValueText(value, sharedIndex, false));
            }
        }
        else if (value.Kind == KryptonSpreadsheetValueKind.Text)
        {
            writer.WriteAttributeString("t", "s");
            writer.WriteElementString("v", sharedIndex[value.Text].ToString(CultureInfo.InvariantCulture));
        }
        else if (value.Kind == KryptonSpreadsheetValueKind.Boolean)
        {
            writer.WriteAttributeString("t", "b");
            writer.WriteElementString("v", value.Boolean ? "1" : "0");
        }
        else if (value.IsError)
        {
            writer.WriteAttributeString("t", "e");
            writer.WriteElementString("v", KryptonSpreadsheetValue.ErrorDisplay(value.Error));
        }
        else if (value.Kind == KryptonSpreadsheetValueKind.DateTime)
        {
            writer.WriteElementString("v", value.DateTime.ToOADate().ToString("R", CultureInfo.InvariantCulture));
        }
        else if (value.Kind == KryptonSpreadsheetValueKind.Number)
        {
            writer.WriteElementString("v", value.Number.ToString("R", CultureInfo.InvariantCulture));
        }

        writer.WriteEndElement();
    }

    private static string CellValueText(KryptonSpreadsheetValue value, Dictionary<string, int> sharedIndex, bool shared)
    {
        if (value.IsError)
        {
            return KryptonSpreadsheetValue.ErrorDisplay(value.Error);
        }

        if (value.Kind == KryptonSpreadsheetValueKind.Boolean)
        {
            return value.Boolean ? "1" : "0";
        }

        if (value.Kind == KryptonSpreadsheetValueKind.DateTime)
        {
            return value.DateTime.ToOADate().ToString("R", CultureInfo.InvariantCulture);
        }

        if (value.Kind == KryptonSpreadsheetValueKind.Number)
        {
            return value.Number.ToString("R", CultureInfo.InvariantCulture);
        }

        if (value.Kind == KryptonSpreadsheetValueKind.Text)
        {
            return shared && sharedIndex.ContainsKey(value.Text)
                ? sharedIndex[value.Text].ToString(CultureInfo.InvariantCulture)
                : value.Text;
        }

        return string.Empty;
    }

    private static void WritePattern(XmlWriter writer, string pattern, Color color)
    {
        writer.WriteStartElement("fill");
        writer.WriteStartElement("patternFill");
        writer.WriteAttributeString("patternType", pattern);
        if (color != Color.Empty)
        {
            writer.WriteStartElement("fgColor");
            writer.WriteAttributeString("rgb", ToRgb(color));
            writer.WriteEndElement();
        }

        writer.WriteEndElement();
        writer.WriteEndElement();
    }

    private static void WriteDefault(XmlWriter writer, string extension, string contentType)
    {
        writer.WriteStartElement("Default");
        writer.WriteAttributeString("Extension", extension);
        writer.WriteAttributeString("ContentType", contentType);
        writer.WriteEndElement();
    }

    private static void WriteOverride(XmlWriter writer, string part, string contentType)
    {
        writer.WriteStartElement("Override");
        writer.WriteAttributeString("PartName", part);
        writer.WriteAttributeString("ContentType", contentType);
        writer.WriteEndElement();
    }

    private static int AssignNumberFormatId(KryptonSpreadsheetNumberFormat format, Dictionary<string, int> customFormats, ref int nextFormatId)
    {
        if (format == null)
        {
            return 0;
        }

        switch (format.Kind)
        {
            case KryptonSpreadsheetNumberFormatKind.Number when format.DecimalPlaces == 0:
                return 1;
            case KryptonSpreadsheetNumberFormatKind.Number when format.DecimalPlaces == 2:
                return 2;
            case KryptonSpreadsheetNumberFormatKind.Percentage when format.DecimalPlaces == 0:
                return 9;
            case KryptonSpreadsheetNumberFormatKind.Percentage when format.DecimalPlaces >= 2:
                return 10;
            case KryptonSpreadsheetNumberFormatKind.Scientific:
                return 11;
            case KryptonSpreadsheetNumberFormatKind.Date:
                return 14;
            case KryptonSpreadsheetNumberFormatKind.Time:
                return 20;
            case KryptonSpreadsheetNumberFormatKind.Text:
                return 49;
            case KryptonSpreadsheetNumberFormatKind.General:
                return 0;
        }

        var code = FormatCode(format);
        if (!customFormats.TryGetValue(code, out var id))
        {
            id = nextFormatId++;
            customFormats.Add(code, id);
        }

        return id;
    }

    private static string FormatCode(KryptonSpreadsheetNumberFormat format)
    {
        switch (format.Kind)
        {
            case KryptonSpreadsheetNumberFormatKind.Number:
                return DecimalCode("0", format.DecimalPlaces);
            case KryptonSpreadsheetNumberFormatKind.Currency:
                return DecimalCode("$#,##0", format.DecimalPlaces);
            case KryptonSpreadsheetNumberFormatKind.Accounting:
                return "_(" + DecimalCode("$#,##0", format.DecimalPlaces) + "_)";
            case KryptonSpreadsheetNumberFormatKind.Percentage:
                return DecimalCode("0", format.DecimalPlaces) + "%";
            case KryptonSpreadsheetNumberFormatKind.Custom:
                return string.IsNullOrEmpty(format.Format) ? "General" : format.Format;
            default:
                return "General";
        }
    }

    private static string DecimalCode(string prefix, int decimalPlaces)
    {
        if (decimalPlaces <= 0)
        {
            return prefix;
        }

        return prefix + "." + new string('0', decimalPlaces);
    }

    private static void WriteBorder(XmlWriter writer, KryptonSpreadsheetBorders? borders)
    {
        borders ??= new KryptonSpreadsheetBorders();
        writer.WriteStartElement("border");
        WriteBorderEdge(writer, "left", borders.Left);
        WriteBorderEdge(writer, "right", borders.Right);
        WriteBorderEdge(writer, "top", borders.Top);
        WriteBorderEdge(writer, "bottom", borders.Bottom);
        writer.WriteElementString("diagonal", string.Empty);
        writer.WriteEndElement();
    }

    private static void WriteBorderEdge(XmlWriter writer, string name, KryptonSpreadsheetBorderEdge edge)
    {
        var style = BorderStyleName(edge.Style);
        writer.WriteStartElement(name);
        if (style.Length > 0)
        {
            writer.WriteAttributeString("style", style);
            if (edge.Color != Color.Empty)
            {
                writer.WriteStartElement("color");
                writer.WriteAttributeString("rgb", ToRgb(edge.Color));
                writer.WriteEndElement();
            }
        }

        writer.WriteEndElement();
    }

    private static bool IsRewrittenPart(string name)
    {
        return name.Equals("[Content_Types].xml", StringComparison.OrdinalIgnoreCase)
               || name.Equals("_rels/.rels", StringComparison.OrdinalIgnoreCase)
               || name.Equals("docProps/core.xml", StringComparison.OrdinalIgnoreCase)
               || name.Equals("xl/workbook.xml", StringComparison.OrdinalIgnoreCase)
               || name.Equals("xl/_rels/workbook.xml.rels", StringComparison.OrdinalIgnoreCase)
               || name.Equals("xl/sharedStrings.xml", StringComparison.OrdinalIgnoreCase)
               || name.Equals("xl/styles.xml", StringComparison.OrdinalIgnoreCase)
               || name.StartsWith("xl/worksheets/", StringComparison.OrdinalIgnoreCase)
               || name.StartsWith("xl/tables/", StringComparison.OrdinalIgnoreCase);
    }

    private static string Normalize(string root, string target)
    {
        var combined = target.Replace('\\', '/');
        if (combined.StartsWith("/", StringComparison.Ordinal))
        {
            return combined.TrimStart('/');
        }

        if (combined.StartsWith("xl/", StringComparison.OrdinalIgnoreCase))
        {
            return combined;
        }

        return root + combined;
    }

    private static XmlReader Open(byte[] bytes)
    {
        var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
        return XmlReader.Create(new MemoryStream(bytes), settings);
    }

    private static XmlWriterSettings WriterSettings() => new XmlWriterSettings
    {
        Encoding = new UTF8Encoding(false),
        OmitXmlDeclaration = false,
        Indent = false,
        CloseOutput = false
    };

    private static void WriteBytes(ZipArchive archive, string name, byte[] bytes)
    {
        var entry = archive.CreateEntry(name, CompressionLevel.Optimal);
        using (var output = entry.Open())
        {
            output.Write(bytes, 0, bytes.Length);
        }
    }

    private static Color? ReadColor(string? rgb)
    {
        if (string.IsNullOrEmpty(rgb))
        {
            return null;
        }

        if (rgb!.Length < 6)
        {
            return null;
        }

        var text = rgb.Length == 8 ? rgb.Substring(2) : rgb;
        if (int.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var value))
        {
            return Color.FromArgb(255, (value >> 16) & 255, (value >> 8) & 255, value & 255);
        }

        return null;
    }

    private static string ToRgb(Color color) => "FF" + color.R.ToString("X2") + color.G.ToString("X2") + color.B.ToString("X2");

    private static int PointsToPixels(double points) => Math.Max(1, (int)Math.Round(points * 96d / 72d));

    private static double PixelsToPoints(int pixels) => pixels * 72d / 96d;

    private static bool NeedsPreserve(string text) =>
        !string.IsNullOrEmpty(text) && (char.IsWhiteSpace(text[0]) || char.IsWhiteSpace(text[text.Length - 1]));

    private static string Strip(string? formula)
    {
        if (string.IsNullOrEmpty(formula))
        {
            return string.Empty;
        }

        return formula!.StartsWith("=", StringComparison.Ordinal) ? formula.Substring(1) : formula;
    }

    private struct SheetInfo
    {
        public string Name;
        public string RelationshipId;
        public bool Hidden;
    }

    private struct SharedFormula
    {
        public KryptonSpreadsheetAddress Origin;
        public string Text;
    }
}
