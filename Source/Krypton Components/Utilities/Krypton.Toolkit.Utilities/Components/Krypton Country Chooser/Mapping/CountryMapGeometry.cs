#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>
/// Offline country outlines used by <see cref="KryptonWorldMap"/>.
/// Coordinates are equirectangular longitude and latitude. This is a country picker, not a survey tool.
/// </summary>
/// <remarks>
/// The built-in outlines are simplified Natural Earth 110m Admin-0 countries, which are in the public domain.
/// Features without an ISO alpha-2 code are drawn but cannot be selected. A missing resource yields an empty geometry
/// and does not throw.
/// </remarks>
public sealed class CountryMapGeometry
{
    internal const string ResourceName = @"Krypton.Toolkit.Utilities.WorldMap.bin";
    private static readonly Lazy<CountryMapGeometry> LazyDefault = new Lazy<CountryMapGeometry>(LoadDefault);

    private readonly CountryMapFeature[] _features;
    private readonly Dictionary<string, int> _byCode;

    private CountryMapGeometry(CountryMapFeature[] features)
    {
        _features = features;
        _byCode = new Dictionary<string, int>(features.Length, StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < features.Length; i++)
        {
            string? code = features[i].Alpha2;
            if (!string.IsNullOrEmpty(code) && code != null && !_byCode.ContainsKey(code))
            {
                _byCode.Add(code, i);
            }
        }
    }

    /// <summary>Gets the built-in geometry, or an empty geometry when the resource is missing.</summary>
    public static CountryMapGeometry Default => LazyDefault.Value;

    /// <summary>Gets the number of features, including land that has no ISO code.</summary>
    public int FeatureCount => _features.Length;

    internal CountryMapFeature[] Features => _features;

    /// <summary>Returns whether a selectable feature uses <paramref name="alpha2Code"/>.</summary>
    public bool Contains(string? alpha2Code)
    {
        string code = alpha2Code ?? string.Empty;
        return !string.IsNullOrWhiteSpace(code) && _byCode.ContainsKey(code.Trim());
    }

    /// <summary>
    /// Returns the ISO alpha-2 code of the feature under the point, or null for ocean and for land with no ISO code.
    /// </summary>
    /// <param name="longitude">Degrees, west negative.</param>
    /// <param name="latitude">Degrees, south negative.</param>
    public string? HitTest(double longitude, double latitude)
    {
        int lon = Quantize(longitude);
        int lat = Quantize(latitude);
        return (from feature in _features where !string.IsNullOrEmpty(feature.Alpha2) where lon >= feature.MinLon && lon <= feature.MaxLon && lat >= feature.MinLat && lat <= feature.MaxLat where ContainsPoint(feature, longitude, latitude) select feature.Alpha2).FirstOrDefault();
    }

    /// <summary>
    /// Reads geometry written by the Natural Earth packer.
    /// </summary>
    /// <param name="stream">Binary geometry. Required.</param>
    /// <exception cref="ArgumentNullException"><paramref name="stream"/> is null.</exception>
    /// <exception cref="ArgumentException">The stream is not a country-map resource.</exception>
    public static CountryMapGeometry Load(Stream stream)
    {
        ThrowHelper.ThrowIfNull(stream);
        using var reader = new BinaryReader(stream, Encoding.ASCII, leaveOpen: true);
        if (stream.Length - stream.Position < 8)
        {
            ThrowHelper.ThrowArgumentException(@"The country map resource is incomplete.", nameof(stream));
        }

        byte[] magic = reader.ReadBytes(4);
        if (magic.Length != 4 || magic[0] != (byte)'K' || magic[1] != (byte)'W' || magic[2] != (byte)'M' || magic[3] != (byte)'1')
        {
            ThrowHelper.ThrowArgumentException(@"The country map resource is not a KWM1 geometry.", nameof(stream));
        }

        int count = reader.ReadInt32();
        if (count < 0 || count > 10000)
        {
            ThrowHelper.ThrowArgumentException(@"The country map feature count is not valid.", nameof(stream));
        }

        var features = new CountryMapFeature[count];
        for (int i = 0; i < count; i++)
        {
            features[i] = ReadFeature(reader);
        }

        return new CountryMapGeometry(features);
    }

    internal static bool ContainsPoint(CountryMapFeature feature, double longitude, double latitude)
    {
        short[][] rings = feature.Rings;

        return rings.Where(t => RingContains(t, longitude, latitude)).Aggregate(false, (current, t) => !current);
    }

    private static bool RingContains(short[] ring, double longitude, double latitude)
    {
        int count = ring.Length / 2;
        if (count < 3)
        {
            return false;
        }

        bool inside = false;
        int j = count - 1;
        for (int i = 0; i < count; i++)
        {
            double yi = ring[(i * 2) + 1] / 100d;
            double yj = ring[(j * 2) + 1] / 100d;
            if ((yi > latitude) != (yj > latitude))
            {
                double xi = ring[i * 2] / 100d;
                double xj = ring[j * 2] / 100d;
                double denom = yj - yi;
                if (Math.Abs(denom) > 0.0000001d && longitude < (((xj - xi) * (latitude - yi)) / denom) + xi)
                {
                    inside = !inside;
                }
            }

            j = i;
        }

        return inside;
    }

    private static CountryMapFeature ReadFeature(BinaryReader reader)
    {
        int codeLength = reader.ReadByte();
        string? alpha2 = null;
        if (codeLength == 2)
        {
            byte a = reader.ReadByte();
            byte b = reader.ReadByte();
            alpha2 = new string([(char)a, (char)b]);
        }
        else if (codeLength != 0)
        {
            ThrowHelper.ThrowArgumentException(@"A country map feature has an invalid code length.");
        }

        int colorIndex = reader.ReadByte();
        if (colorIndex > 7)
        {
            colorIndex = 0;
        }

        short minLon = reader.ReadInt16();
        short minLat = reader.ReadInt16();
        short maxLon = reader.ReadInt16();
        short maxLat = reader.ReadInt16();
        int ringCount = reader.ReadInt32();
        if (ringCount < 0 || ringCount > 5000)
        {
            ThrowHelper.ThrowArgumentException(@"A country map feature has an invalid ring count.");
        }

        var rings = new short[ringCount][];
        for (int i = 0; i < ringCount; i++)
        {
            int points = reader.ReadInt32();
            if (points < 0 || points > 200000)
            {
                ThrowHelper.ThrowArgumentException(@"A country map ring has an invalid point count.");
            }

            var ring = new short[points * 2];
            for (int p = 0; p < ring.Length; p++)
            {
                ring[p] = reader.ReadInt16();
            }

            rings[i] = ring;
        }

        return new CountryMapFeature(alpha2, (byte)colorIndex, minLon, minLat, maxLon, maxLat, rings);
    }

    private static CountryMapGeometry LoadDefault() =>
        FromResource(typeof(CountryMapGeometry).Assembly, ResourceName);

    /// <summary>
    /// Loads a named manifest resource, or an empty geometry when that resource is not in the assembly.
    /// </summary>
    /// <param name="assembly">Assembly that should contain the resource. Required.</param>
    /// <param name="resourceName">Manifest resource name. Required.</param>
    public static CountryMapGeometry FromResource(Assembly assembly, string resourceName)
    {
        ThrowHelper.ThrowIfNull(assembly);
        ThrowHelper.ThrowIfNullOrWhiteSpace(resourceName);
        Stream? stream = assembly.GetManifestResourceStream(resourceName);
        if (stream == null)
        {
            return new CountryMapGeometry(Array.Empty<CountryMapFeature>());
        }

        using (stream)
        {
            return Load(stream);
        }
    }

    private static int Quantize(double degrees)
    {
        double scaled = degrees * 100d;
        if (scaled > short.MaxValue)
        {
            return short.MaxValue;
        }

        if (scaled < short.MinValue)
        {
            return short.MinValue;
        }

        return (int)Math.Round(scaled, MidpointRounding.AwayFromZero);
    }
}

/// <summary>
/// One land feature in <see cref="CountryMapGeometry"/>. <see cref="Alpha2"/> is null when the feature has no ISO code.
/// </summary>
internal sealed class CountryMapFeature
{
    internal CountryMapFeature(string? alpha2, byte colorIndex, short minLon, short minLat, short maxLon, short maxLat, short[][] rings)
    {
        Alpha2 = alpha2;
        ColorIndex = colorIndex;
        MinLon = minLon;
        MinLat = minLat;
        MaxLon = maxLon;
        MaxLat = maxLat;
        Rings = rings;
    }

    internal string? Alpha2 { get; }

    /// <summary>Natural Earth MAPCOLOR7 index, or 0 when the feature has no colour.</summary>
    internal byte ColorIndex { get; }

    internal short MinLon { get; }

    internal short MinLat { get; }

    internal short MaxLon { get; }

    internal short MaxLat { get; }

    internal short[][] Rings { get; }
}
