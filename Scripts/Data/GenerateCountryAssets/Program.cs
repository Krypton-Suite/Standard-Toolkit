using System.Drawing;
using System.Drawing.Imaging;
using System.Reflection;
using System.Text;
using System.Text.Json;

if (args.Length < 1)
{
    Console.Error.WriteLine("Usage: GenerateCountryAssets flags <svgDir> <drawingDll> <pngOut> <indexOut>");
    Console.Error.WriteLine("       GenerateCountryAssets map <geojson> <binOut>");
    return 1;
}

return args[0] switch
{
    "flags" => BuildFlags(args),
    "map" => BuildMap(args),
    "probe" => Probe(args),
    _ => Fail("Unknown command.")
};

static int BuildFlags(string[] args)
{
    if (args.Length < 5)
    {
        return Fail("flags needs svgDir, drawingDll, pngOut, indexOut.");
    }

    string svgDir = args[1];
    string drawingDll = args[2];
    string pngOut = args[3];
    string indexOut = args[4];
    MethodInfo rasterize = ResolveRasterize(drawingDll);
    const int cellWidth = 64;
    const int cellHeight = 48;
    const int columns = 16;
    string[] files = Directory.GetFiles(svgDir, "*.svg", SearchOption.TopDirectoryOnly);
    Array.Sort(files, StringComparer.OrdinalIgnoreCase);
    var frames = new List<(string Code, Bitmap Image)>();
    foreach (string file in files)
    {
        string code = Path.GetFileNameWithoutExtension(file);
        if (code.Length != 2 || code.IndexOf('-') >= 0)
        {
            continue;
        }

        string svg = File.ReadAllText(file);
        try
        {
            object? drawn = rasterize.Invoke(null, new object[] { svg, cellWidth, cellHeight });
            if (drawn is Bitmap bitmap)
            {
                frames.Add((code.ToUpperInvariant(), bitmap));
            }
        }
        catch (TargetInvocationException ex)
        {
            Console.Error.WriteLine("skip " + code + ": " + ex.InnerException?.Message);
        }
    }

    if (frames.Count == 0)
    {
        return Fail("No flags were rasterized.");
    }

    int rows = (frames.Count + columns - 1) / columns;
    using var sprite = new Bitmap(columns * cellWidth, rows * cellHeight, PixelFormat.Format32bppArgb);
    using (var graphics = Graphics.FromImage(sprite))
    {
        graphics.Clear(Color.Transparent);
        var index = new StringBuilder();
        index.Append("# lipis/flag-icons rasterized 64x48, 16 columns").Append('\n');
        for (int i = 0; i < frames.Count; i++)
        {
            int x = (i % columns) * cellWidth;
            int y = (i / columns) * cellHeight;
            graphics.DrawImageUnscaled(frames[i].Image, x, y);
            frames[i].Image.Dispose();
            index.Append(frames[i].Code).Append(',').Append(x).Append(',').Append(y).Append(',').Append(cellWidth).Append(',').Append(cellHeight).Append('\n');
        }

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(pngOut))!);
        sprite.Save(pngOut, ImageFormat.Png);
        File.WriteAllText(indexOut, index.ToString().Replace("\r\n", "\n").Replace("\n", "\r\n"), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }

    Console.WriteLine("flags " + frames.Count + " -> " + pngOut);
    return 0;
}

static MethodInfo ResolveRasterize(string drawingDll)
{
    string folder = Path.GetDirectoryName(Path.GetFullPath(drawingDll))!;
    AppDomain.CurrentDomain.AssemblyResolve += (_, eventArgs) =>
    {
        string name = new AssemblyName(eventArgs.Name).Name + ".dll";
        string candidate = Path.Combine(folder, name);
        return File.Exists(candidate) ? Assembly.LoadFrom(candidate) : null;
    };

    Assembly drawing = Assembly.LoadFrom(drawingDll);
    Type? type = drawing.GetType("Krypton.Drawing.KryptonSvgDirect2D", throwOnError: false);
    if (type == null)
    {
        throw new InvalidOperationException("KryptonSvgDirect2D was not found.");
    }

    foreach (MethodInfo method in type.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
    {
        ParameterInfo[] parameters = method.GetParameters();
        if (method.Name == "Rasterize" && parameters.Length == 3 && parameters[0].ParameterType == typeof(string))
        {
            return method;
        }
    }

    throw new InvalidOperationException("Rasterize(string, int, int) was not found.");
}

static int Probe(string[] args)
{
    using JsonDocument document = JsonDocument.Parse(File.ReadAllText(args[1]));
    JsonElement features = document.RootElement.GetProperty("features");
    int shown = 0;
    foreach (JsonElement feature in features.EnumerateArray())
    {
        JsonElement properties = feature.GetProperty("properties");
        if (shown == 0)
        {
            foreach (JsonProperty property in properties.EnumerateObject())
            {
                string text = property.Value.ValueKind == JsonValueKind.String ? property.Value.GetString() ?? "" : property.Value.ToString();
                if (property.Name.Contains("ISO", StringComparison.OrdinalIgnoreCase) || property.Name.Contains("A2", StringComparison.OrdinalIgnoreCase) || property.Name.Contains("NAME", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine(property.Name + "=" + text);
                }
            }
        }

        string name = properties.TryGetProperty("NAME", out JsonElement nameValue) ? nameValue.GetString() ?? "" : "";
        string iso = properties.TryGetProperty("ISO_A2", out JsonElement isoValue) ? isoValue.ToString() : "";
        if (!IsAlpha2(iso.Trim('"')))
        {
            string wb = properties.TryGetProperty("WB_A2", out JsonElement wbValue) ? wbValue.ToString() : "";
            string a3 = properties.TryGetProperty("ISO_A3", out JsonElement a3Value) ? a3Value.ToString() : "";
            string adm = properties.TryGetProperty("ADM0_A3", out JsonElement admValue) ? admValue.ToString() : "";
            Console.WriteLine(name + " ISO_A2=" + iso + " WB_A2=" + wb + " ISO_A3=" + a3 + " ADM0_A3=" + adm);
        }

        shown++;
    }

    return 0;
}

static int BuildMap(string[] args)
{
    if (args.Length < 3)
    {
        return Fail("map needs geojson and binOut.");
    }

    using JsonDocument document = JsonDocument.Parse(File.ReadAllText(args[1]));
    var alpha3ToAlpha2 = args.Length > 3
        ? LoadAlpha3Map(args[3])
        : new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    JsonElement features = document.RootElement.GetProperty("features");
    var keyed = new Dictionary<string, FeatureBuilder>(StringComparer.OrdinalIgnoreCase);
    var inert = new List<FeatureBuilder>();
    foreach (JsonElement feature in features.EnumerateArray())
    {
        JsonElement properties = feature.GetProperty("properties");
        string? code = ReadCode(properties, alpha3ToAlpha2);
        var builder = new FeatureBuilder { ColorIndex = ReadMapColor(properties) };
        JsonElement geometry = feature.GetProperty("geometry");
        AddGeometry(builder, geometry);
        if (builder.Rings.Count == 0)
        {
            continue;
        }

        if (string.IsNullOrEmpty(code))
        {
            inert.Add(builder);
            continue;
        }

        if (!keyed.TryGetValue(code, out FeatureBuilder? existing))
        {
            keyed.Add(code, builder);
        }
        else
        {
            existing.Rings.AddRange(builder.Rings);
            if (existing.ColorIndex == 0)
            {
                existing.ColorIndex = builder.ColorIndex;
            }
        }
    }

    var all = new List<FeatureBuilder>(keyed.Count + inert.Count);
    foreach (KeyValuePair<string, FeatureBuilder> pair in keyed.OrderBy(pair => pair.Key, StringComparer.Ordinal))
    {
        pair.Value.Code = pair.Key;
        all.Add(pair.Value);
    }

    all.AddRange(inert);
    using var stream = File.Create(args[2]);
    using var writer = new BinaryWriter(stream, Encoding.ASCII, leaveOpen: false);
    writer.Write((byte)'K');
    writer.Write((byte)'W');
    writer.Write((byte)'M');
    writer.Write((byte)'1');
    writer.Write(all.Count);
    foreach (FeatureBuilder feature in all)
    {
        WriteFeature(writer, feature);
    }

    Console.WriteLine("map features " + all.Count + " coded " + keyed.Count + " -> " + args[2]);
    return 0;
}

static Dictionary<string, string> LoadAlpha3Map(string path)
{
    var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    using JsonDocument document = JsonDocument.Parse(File.ReadAllText(path));
    JsonElement codeMap = document.RootElement.GetProperty("supplemental").GetProperty("codeMappings");
    foreach (JsonProperty property in codeMap.EnumerateObject())
    {
        if (property.Name.Length != 2 || !property.Value.TryGetProperty("_alpha3", out JsonElement alpha3) || alpha3.ValueKind != JsonValueKind.String)
        {
            continue;
        }

        string? code = alpha3.GetString();
        if (!string.IsNullOrEmpty(code) && code.Length == 3 && !map.ContainsKey(code))
        {
            map.Add(code, property.Name.ToUpperInvariant());
        }
    }

    return map;
}

static string? ReadCode(JsonElement properties, Dictionary<string, string> alpha3ToAlpha2)
{
    foreach (string name in new[] { "ISO_A2", "ISO_A2_EH", "WB_A2" })
    {
        string? code = ReadString(properties, name);
        if (IsAlpha2(code))
        {
            return code!.ToUpperInvariant();
        }
    }

    foreach (string name in new[] { "ISO_A3", "ISO_A3_EH", "ADM0_A3" })
    {
        string? code = ReadString(properties, name);
        if (code != null && code.Length == 3 && alpha3ToAlpha2.TryGetValue(code, out string? alpha2))
        {
            return alpha2;
        }
    }

    return null;
}

static string? ReadString(JsonElement properties, string name)
{
    if (!properties.TryGetProperty(name, out JsonElement value) || value.ValueKind != JsonValueKind.String)
    {
        return null;
    }

    return value.GetString();
}

static byte ReadMapColor(JsonElement properties)
{
    if (!properties.TryGetProperty("MAPCOLOR7", out JsonElement value) || value.ValueKind != JsonValueKind.Number)
    {
        return 0;
    }

    int color = (int)Math.Round(value.GetDouble(), MidpointRounding.AwayFromZero);
    return color >= 1 && color <= 7 ? (byte)color : (byte)0;
}

static bool IsAlpha2(string? code) =>
    code != null && code.Length == 2 && code[0] is >= 'A' and <= 'Z' or >= 'a' and <= 'z' && code[1] is >= 'A' and <= 'Z' or >= 'a' and <= 'z';

static void AddGeometry(FeatureBuilder builder, JsonElement geometry)
{
    if (geometry.ValueKind == JsonValueKind.Null)
    {
        return;
    }

    string type = geometry.GetProperty("type").GetString() ?? string.Empty;
    JsonElement coordinates = geometry.GetProperty("coordinates");
    if (type == "Polygon")
    {
        AddPolygon(builder, coordinates);
    }
    else if (type == "MultiPolygon")
    {
        foreach (JsonElement polygon in coordinates.EnumerateArray())
        {
            AddPolygon(builder, polygon);
        }
    }
    else if (type == "GeometryCollection")
    {
        foreach (JsonElement child in geometry.GetProperty("geometries").EnumerateArray())
        {
            AddGeometry(builder, child);
        }
    }
}

static void AddPolygon(FeatureBuilder builder, JsonElement rings)
{
    foreach (JsonElement ring in rings.EnumerateArray())
    {
        var points = new List<PointD>(ring.GetArrayLength());
        foreach (JsonElement point in ring.EnumerateArray())
        {
            points.Add(new PointD(point[0].GetDouble(), point[1].GetDouble()));
        }

        foreach (List<PointD> split in SplitAntimeridian(points))
        {
            List<PointD> simple = Simplify(split, 0.35);
            if (simple.Count >= 3)
            {
                builder.Rings.Add(simple);
            }
        }
    }
}

static List<List<PointD>> SplitAntimeridian(List<PointD> ring)
{
    var result = new List<List<PointD>>();
    if (ring.Count == 0)
    {
        return result;
    }

    var current = new List<PointD> { ring[0] };
    for (int i = 1; i < ring.Count; i++)
    {
        PointD previous = current[current.Count - 1];
        PointD next = ring[i];
        // A jump from 180 to -180 along the pole is the map's bottom (or top) edge.
        // Splitting it turns Antarctica into two chords that slash across the ocean.
        bool polarEdge = Math.Abs(previous.Lat) >= 89.9d
            && Math.Abs(next.Lat) >= 89.9d
            && Math.Abs(Math.Abs(previous.Lon) - 180d) <= 0.05d
            && Math.Abs(Math.Abs(next.Lon) - 180d) <= 0.05d;
        if (Math.Abs(next.Lon - previous.Lon) > 180d && !polarEdge)
        {
            if (current.Count >= 3)
            {
                result.Add(current);
            }

            current = new List<PointD>();
        }

        current.Add(ring[i]);
    }

    if (current.Count >= 3)
    {
        result.Add(current);
    }

    return result;
}

static List<PointD> Simplify(List<PointD> ring, double epsilon)
{
    if (ring.Count <= 12)
    {
        return ring;
    }

    var kept = new List<PointD> { ring[0] };
    double limit = epsilon * epsilon;
    for (int i = 1; i < ring.Count - 1; i++)
    {
        PointD last = kept[kept.Count - 1];
        double dlon = ring[i].Lon - last.Lon;
        double dlat = ring[i].Lat - last.Lat;
        if ((dlon * dlon) + (dlat * dlat) >= limit)
        {
            kept.Add(ring[i]);
        }
    }

    kept.Add(ring[ring.Count - 1]);
    return kept.Count >= 3 ? kept : ring;
}

static void WriteFeature(BinaryWriter writer, FeatureBuilder feature)
{
    if (feature.Code == null)
    {
        writer.Write((byte)0);
    }
    else
    {
        writer.Write((byte)2);
        writer.Write((byte)feature.Code[0]);
        writer.Write((byte)feature.Code[1]);
    }

    writer.Write(feature.ColorIndex);

    var rings = new List<short[]>(feature.Rings.Count);
    short minLon = short.MaxValue;
    short minLat = short.MaxValue;
    short maxLon = short.MinValue;
    short maxLat = short.MinValue;
    foreach (List<PointD> ring in feature.Rings)
    {
        var packed = new List<short>(ring.Count * 2);
        foreach (PointD point in ring)
        {
            short lon = Quantize(point.Lon);
            short lat = Quantize(point.Lat);
            if (packed.Count >= 2 && packed[packed.Count - 2] == lon && packed[packed.Count - 1] == lat)
            {
                continue;
            }

            packed.Add(lon);
            packed.Add(lat);
            if (lon < minLon) minLon = lon;
            if (lat < minLat) minLat = lat;
            if (lon > maxLon) maxLon = lon;
            if (lat > maxLat) maxLat = lat;
        }

        if (packed.Count >= 6)
        {
            rings.Add(packed.ToArray());
        }
    }

    if (rings.Count == 0)
    {
        minLon = minLat = maxLon = maxLat = 0;
    }

    writer.Write(minLon);
    writer.Write(minLat);
    writer.Write(maxLon);
    writer.Write(maxLat);
    writer.Write(rings.Count);
    foreach (short[] ring in rings)
    {
        writer.Write(ring.Length / 2);
        foreach (short value in ring)
        {
            writer.Write(value);
        }
    }
}

static short Quantize(double degrees)
{
    double scaled = Math.Round(degrees * 100d, MidpointRounding.AwayFromZero);
    if (scaled > short.MaxValue)
    {
        return short.MaxValue;
    }

    if (scaled < short.MinValue)
    {
        return short.MinValue;
    }

    return (short)scaled;
}

static int Fail(string message)
{
    Console.Error.WriteLine(message);
    return 1;
}

sealed class FeatureBuilder
{
    public string? Code { get; set; }

    public byte ColorIndex { get; set; }

    public List<List<PointD>> Rings { get; } = new();
}

readonly record struct PointD(double Lon, double Lat);
