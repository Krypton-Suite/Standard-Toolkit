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
/// Shared flag frames cut from the embedded sprite. Frames are kept for the process.
/// A missing sprite or a missing country returns null so the chooser still works.
/// </summary>
/// <remarks>
/// The sprite is rasterized from lipis/flag-icons 7.5.0 (MIT). See Resources\NOTICE.txt.
/// Callers must not dispose the returned images.
/// </remarks>
internal static class CountryFlagCatalog
{
    internal const int ListWidth = 32;
    internal const int ListHeight = 24;
    internal const string ResourceName = @"Krypton.Toolkit.Utilities.CountryFlags.png";
    internal const string IndexResourceName = @"Krypton.Toolkit.Utilities.CountryFlags.index";

    private static readonly object Gate = new object();
    private static Bitmap? _sprite;
    private static Dictionary<string, Rectangle>? _frames;
    private static readonly Dictionary<string, Bitmap> Cache = new Dictionary<string, Bitmap>(StringComparer.OrdinalIgnoreCase);
    private static bool _missing;

    internal static Image? TryGetFlag(string alpha2Code, int width, int height)
    {
        if (string.IsNullOrEmpty(alpha2Code) || width < 1 || height < 1)
        {
            return null;
        }

        string key = alpha2Code.ToUpperInvariant() + @":" + width.ToString(CultureInfo.InvariantCulture) + @"x" + height.ToString(CultureInfo.InvariantCulture);
        lock (Gate)
        {
            if (Cache.TryGetValue(key, out Bitmap? cached))
            {
                return cached;
            }

            if (!EnsureSprite())
            {
                return null;
            }

            if (_frames == null || _sprite == null || !_frames.TryGetValue(alpha2Code, out Rectangle frame))
            {
                return null;
            }

            var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                graphics.DrawImage(_sprite, new Rectangle(0, 0, width, height), frame, GraphicsUnit.Pixel);
            }

            Cache.Add(key, bitmap);
            return bitmap;
        }
    }

    private static bool EnsureSprite()
    {
        if (_sprite != null)
        {
            return true;
        }

        if (_missing)
        {
            return false;
        }

        Stream? spriteStream = typeof(CountryFlagCatalog).Assembly.GetManifestResourceStream(ResourceName);
        Stream? indexStream = typeof(CountryFlagCatalog).Assembly.GetManifestResourceStream(IndexResourceName);
        if (spriteStream == null || indexStream == null)
        {
            spriteStream?.Dispose();
            indexStream?.Dispose();
            _missing = true;
            return false;
        }

        using (spriteStream)
        using (indexStream)
        {
            _sprite = new Bitmap(spriteStream);
            _frames = ReadIndex(indexStream);
        }

        return _frames.Count > 0;
    }

    private static Dictionary<string, Rectangle> ReadIndex(Stream stream)
    {
        var frames = new Dictionary<string, Rectangle>(StringComparer.OrdinalIgnoreCase);
        using (var reader = new StreamReader(stream, Encoding.ASCII))
        {
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                if (line.Length == 0 || line[0] == '#')
                {
                    continue;
                }

                string[] parts = line.Split(',');
                if (parts.Length != 5)
                {
                    continue;
                }

                int x, y, width, height;
                if (!int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out x)
                    || !int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out y)
                    || !int.TryParse(parts[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out width)
                    || !int.TryParse(parts[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out height))
                {
                    continue;
                }

                frames[parts[0].Trim()] = new Rectangle(x, y, width, height);
            }
        }

        return frames;
    }
}
