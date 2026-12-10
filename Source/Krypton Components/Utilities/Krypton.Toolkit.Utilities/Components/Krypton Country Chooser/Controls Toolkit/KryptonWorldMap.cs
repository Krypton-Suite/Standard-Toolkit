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
/// Draws a simplified world map and reports the ISO alpha-2 code under the pointer.
/// </summary>
/// <remarks>
/// The control does not detect the user's location. Outlines come from <see cref="CountryMapGeometry.Default"/>.
/// Colours follow the active Krypton palette. A missing geometry resource paints an empty palette panel.
/// <see cref="KryptonWorldMapValues.AllowZoom"/> is off by default. Turn it on for wheel and button zoom, dragging or arrow keys to pan, and a double-click that frames the country under the pointer. Zoom 1 shows the whole world.
/// </remarks>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(KryptonPanel), "ToolboxBitmaps.KryptonPanel.bmp")]
[DefaultEvent(nameof(SelectedCountryChanged))]
[DefaultProperty(nameof(Values))]
[DesignerCategory(@"code")]
[Description(@"Selects a country by clicking a simplified world map.")]
public class KryptonWorldMap : Control
{
    private CountryMapGeometry? _geometry;
    private Bitmap? _cache;
    private string _hoverCode = string.Empty;
    private bool _loading;
    private double _centerLongitude;
    private double _centerLatitude;
    private bool _dragging;
    private bool _dragMoved;
    private bool _ignoreClick;
    private Point _dragStart;
    private double _dragOriginLongitude;
    private double _dragOriginLatitude;
    private MapWheelFilter? _wheelFilter;
    private readonly KryptonToolTip _toolTip = new KryptonToolTip();

    internal const double MinimumZoomLevel = 1d;
    internal const double MaximumZoomLevel = 16d;
    private const double ZoomStep = 1.25d;
    private const int ZoomButtonSize = 22;
    private const int ZoomButtonGap = 4;
    private static Bitmap? _satellite;
    private static bool _satelliteMissing;

    /// <summary>
    /// Initialize a new instance of the <see cref="KryptonWorldMap"/> class.
    /// </summary>
    public KryptonWorldMap()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        TabStop = true;
        // The tip names whichever country is under the pointer, so focus on the whole map should not raise it.
        // Cursor placement keeps the popup off the hotspot; a control-sized tip would cover the country.
        _toolTip.EnableKeyboardToolTips = false;
        _toolTip.UseLegacyCursorAnchoredPlacement = true;
        Values = new KryptonWorldMapValues(this);
        KryptonManager.GlobalPaletteChanged += OnPaletteChanged;
    }

    /// <summary>Gets the highlighted country, colours, and zoom settings.</summary>
    [Category(@"Appearance")]
    [Description(@"Highlighted country, colours, and zoom for the world map.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonWorldMapValues Values { get; }

    /// <summary>Occurs after <see cref="KryptonWorldMapValues.SelectedCountryCode"/> changes because of a click or a property set.</summary>
    [Category(@"Property Changed")]
    [Description(@"Occurs when the highlighted country changes.")]
    public event EventHandler? SelectedCountryChanged;

    /// <summary>Zooms in by one step around the centre of the control.</summary>
    public void ZoomIn() => ZoomAt(new Point(Math.Max(0, Width / 2), Math.Max(0, Height / 2)), ZoomStep);

    /// <summary>Zooms out by one step around the centre of the control.</summary>
    public void ZoomOut() => ZoomAt(new Point(Math.Max(0, Width / 2), Math.Max(0, Height / 2)), 1d / ZoomStep);

    /// <summary>Returns the view to the whole world.</summary>
    public void ResetZoom()
    {
        if (Math.Abs(Values.Zoom - MinimumZoomLevel) < 0.0001d && _centerLongitude == 0d && _centerLatitude == 0d)
        {
            return;
        }

        Values.AssignZoom(MinimumZoomLevel);
        _centerLongitude = 0d;
        _centerLatitude = 0d;
        DisposeCache();
        Invalidate();
    }

    /// <summary>Assigns the highlight without raising <see cref="SelectedCountryChanged"/>.</summary>
    /// <param name="alpha2Code">ISO alpha-2 code, or empty.</param>
    internal void SetSelectedCodeSilently(string? alpha2Code) => SetSelectedCode(alpha2Code, raise: false);

    /// <inheritdoc />
    protected override Size DefaultSize => new Size(320, 180);

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            RemoveWheelFilter();
            KryptonManager.GlobalPaletteChanged -= OnPaletteChanged;
            _cache?.Dispose();
            _cache = null;
            _toolTip.Dispose();
        }

        base.Dispose(disposing);
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        EnsureGeometry();
        Color back = PaletteColor(PaletteBackStyle.PanelClient, PaletteState.Normal, SystemColors.Window);
        if (_cache == null || _cache.Width != Width || _cache.Height != Height)
        {
            RebuildCache(back);
        }

        if (_cache != null)
        {
            e.Graphics.DrawImageUnscaled(_cache, 0, 0);
        }
        else
        {
            using (var brush = new SolidBrush(back))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }
        }

        if (!string.IsNullOrEmpty(_hoverCode) && !string.Equals(_hoverCode, Values.SelectedCountryCode, StringComparison.OrdinalIgnoreCase))
        {
            DrawCountry(e.Graphics, _hoverCode, OverlayColor(PaletteColor(PaletteBackStyle.ButtonStandalone, PaletteState.Tracking, SystemColors.Highlight)));
        }

        DrawZoomButtons(e.Graphics);
    }

    /// <inheritdoc />
    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        if (Values.AllowZoom)
        {
            EnsureWheelFilter();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        RemoveWheelFilter();
        _dragging = false;
        Capture = false;
        Cursor = Cursors.Default;
        base.OnMouseLeave(e);
        if (_hoverCode.Length == 0)
        {
            return;
        }

        _hoverCode = string.Empty;
        HideTooltip();
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left || !Values.AllowZoom)
        {
            return;
        }

        if (HitZoomButton(e.Location) != ZoomGlyph.None)
        {
            _ignoreClick = true;
            ApplyZoomButton(HitZoomButton(e.Location));
            return;
        }

        _dragging = true;
        _dragMoved = false;
        _dragStart = e.Location;
        _dragOriginLongitude = _centerLongitude;
        _dragOriginLatitude = _centerLatitude;
        Capture = true;
    }

    /// <inheritdoc />
    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button != MouseButtons.Left)
        {
            return;
        }

        if (_dragMoved)
        {
            _ignoreClick = true;
        }

        _dragging = false;
        Capture = false;
        Cursor = Cursors.Default;
    }

    /// <inheritdoc />
    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        if (!Values.AllowZoom || e.Delta == 0)
        {
            return;
        }

        ZoomAt(e.Location, e.Delta > 0 ? ZoomStep : 1d / ZoomStep);
    }

    /// <inheritdoc />
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if ((keyData & (Keys.Control | Keys.Alt)) == 0)
        {
            Keys code = keyData & Keys.KeyCode;
            if (TryZoomKey(code) || TryPanKey(code))
            {
                return true;
            }
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    /// <inheritdoc />
    protected override bool IsInputKey(Keys keyData)
    {
        Keys code = keyData & Keys.KeyCode;
        if (Values.AllowZoom && (code == Keys.Left || code == Keys.Right || code == Keys.Up || code == Keys.Down))
        {
            return true;
        }

        return base.IsInputKey(keyData);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if ((e.Modifiers & (Keys.Control | Keys.Alt)) != 0)
        {
            return;
        }

        if (TryZoomKey(e.KeyCode) || TryPanKey(e.KeyCode))
        {
            e.Handled = true;
            return;
        }

        if (!Values.AllowZoom)
        {
            return;
        }

        if (e.KeyCode == Keys.D0 || e.KeyCode == Keys.NumPad0)
        {
            ResetZoom();
            e.Handled = true;
        }
    }

    /// <summary>
    /// Zooms from the main-keyboard or numeric-pad + and − keys.
    /// </summary>
    /// <returns>true when the key changed the view.</returns>
    private bool TryZoomKey(Keys keyCode)
    {
        if (!Values.AllowZoom)
        {
            return false;
        }

        if (keyCode == Keys.Add || keyCode == Keys.Oemplus)
        {
            ZoomIn();
            return true;
        }

        if (keyCode == Keys.Subtract || keyCode == Keys.OemMinus)
        {
            ZoomOut();
            return true;
        }

        return false;
    }

    /// <summary>
    /// Pans the zoomed view from the arrow keys. At the whole-world zoom the keys are left for the focused control.
    /// </summary>
    /// <returns>true when the key moved the view.</returns>
    private bool TryPanKey(Keys keyCode)
    {
        if (!Values.AllowZoom || Values.Zoom <= MinimumZoomLevel + 0.0001d)
        {
            return false;
        }

        double stepLongitude = 360d / Values.Zoom * 0.2d;
        double stepLatitude = 180d / Values.Zoom * 0.2d;
        if (keyCode == Keys.Left)
        {
            _centerLongitude -= stepLongitude;
        }
        else if (keyCode == Keys.Right)
        {
            _centerLongitude += stepLongitude;
        }
        else if (keyCode == Keys.Up)
        {
            _centerLatitude += stepLatitude;
        }
        else if (keyCode == Keys.Down)
        {
            _centerLatitude -= stepLatitude;
        }
        else
        {
            return false;
        }

        ClampView();
        DisposeCache();
        Invalidate();
        return true;
    }

    /// <inheritdoc />
    protected override void OnMouseDoubleClick(MouseEventArgs e)
    {
        base.OnMouseDoubleClick(e);
        if (e.Button != MouseButtons.Left || !Values.AllowZoom || HitZoomButton(e.Location) != ZoomGlyph.None)
        {
            return;
        }

        _ignoreClick = true;
        ZoomToCountry(e.Location);
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_dragging)
        {
            int dx = e.X - _dragStart.X;
            int dy = e.Y - _dragStart.Y;
            if (Math.Abs(dx) > 3 || Math.Abs(dy) > 3)
            {
                _dragMoved = true;
            }

            if (_dragMoved && Values.Zoom > MinimumZoomLevel)
            {
                Cursor = Cursors.SizeAll;
                double halfLongitude = 180d / Values.Zoom;
                double halfLatitude = 90d / Values.Zoom;
                _centerLongitude = _dragOriginLongitude - ((dx / (double)Math.Max(1, Width)) * halfLongitude * 2d);
                _centerLatitude = _dragOriginLatitude + ((dy / (double)Math.Max(1, Height)) * halfLatitude * 2d);
                ClampView();
                DisposeCache();
                Invalidate();
            }

            return;
        }

        if (Values.AllowZoom && HitZoomButton(e.Location) != ZoomGlyph.None)
        {
            Cursor = Cursors.Hand;
            if (_hoverCode.Length != 0)
            {
                _hoverCode = string.Empty;
                HideTooltip();
                Invalidate();
            }

            return;
        }

        Cursor = Cursors.Default;
        string code = HitCode(e.Location) ?? string.Empty;
        if (string.Equals(code, _hoverCode, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        bool wasHovering = _hoverCode.Length != 0;
        _hoverCode = code;
        UpdateTooltip(immediate: wasHovering);
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (_ignoreClick)
        {
            _ignoreClick = false;
            return;
        }

        if (e.Button != MouseButtons.Left || HitZoomButton(e.Location) != ZoomGlyph.None)
        {
            return;
        }

        string? hit = HitCode(e.Location);
        if (string.IsNullOrEmpty(hit))
        {
            return;
        }

        Values.SelectedCountryCode = hit;
    }

    /// <summary>
    /// Shows a themed tip for the country under the pointer, anchored to the cursor.
    /// </summary>
    /// <param name="immediate">Skip the show delay when moving from one country to another.</param>
    private void UpdateTooltip(bool immediate)
    {
        if (!Values.ShowTooltip || _hoverCode.Length == 0)
        {
            HideTooltip();
            return;
        }

        CountryInfo? country = CountryRepository.GetByAlpha2Code(_hoverCode);
        if (country == null)
        {
            HideTooltip();
            return;
        }

        Image? flag = CountryFlagCatalog.TryGetFlag(country.Alpha2Code, CountryFlagCatalog.ListWidth, CountryFlagCatalog.ListHeight);
        _toolTip.SetToolTip(this, country.Name, country.FormatTooltipContent(), flag);
        _toolTip.ShowFor(this, immediate);
    }

    private void HideTooltip()
    {
        _toolTip.HideFor(this);
        _toolTip.SetToolTip(this, string.Empty, string.Empty);
    }

    /// <inheritdoc />
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        DisposeCache();
    }

    /// <inheritdoc />
    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        DisposeCache();
        Invalidate();
    }

    /// <inheritdoc />
    protected override AccessibleObject CreateAccessibilityInstance() => new WorldMapAccessibleObject(this);

    internal void OnShowTooltipChanged()
    {
        if (Values.ShowTooltip)
        {
            UpdateTooltip(immediate: false);
        }
        else
        {
            HideTooltip();
        }
    }

    internal void RefreshAppearance()
    {
        DisposeCache();
        Invalidate();
    }

    internal void OnAllowZoomDisabled()
    {
        RemoveWheelFilter();
        ResetZoom();
    }

    internal void OnZoomChanged()
    {
        ClampView();
        DisposeCache();
        Invalidate();
    }

    internal void SetSelectedCode(string? alpha2Code, bool raise)
    {
        string raw = alpha2Code ?? string.Empty;
        string code = string.IsNullOrWhiteSpace(raw) ? string.Empty : raw.Trim().ToUpperInvariant();
        if (code.Length != 0 && code.Length != 2)
        {
            ThrowHelper.ThrowArgumentException(@"SelectedCountryCode must be an ISO alpha-2 code or empty.", nameof(alpha2Code));
        }

        if (string.Equals(Values.SelectedCountryCode, code, StringComparison.Ordinal))
        {
            return;
        }

        Values.AssignSelectedCode(code);
        DisposeCache();
        Invalidate();
        if (raise)
        {
            SelectedCountryChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void EnsureGeometry()
    {
        if (_geometry != null || _loading || DesignMode)
        {
            return;
        }

        _loading = true;
        if (!IsHandleCreated)
        {
            _geometry = CountryMapGeometry.Default;
            _loading = false;
            return;
        }

        ThreadPool.QueueUserWorkItem(_ =>
        {
            CountryMapGeometry geometry = CountryMapGeometry.Default;
            if (IsDisposed)
            {
                return;
            }

            try
            {
                BeginInvoke(new Action(() =>
                {
                    _geometry = geometry;
                    _loading = false;
                    DisposeCache();
                    Invalidate();
                }));
            }
            catch (InvalidOperationException)
            {
                _loading = false;
            }
        });
    }

    private string? HitCode(Point location)
    {
        CountryMapGeometry? geometry = _geometry;
        if (geometry == null || Width < 2 || Height < 2 || location.X < 0 || location.Y < 0 || location.X >= Width || location.Y >= Height)
        {
            return null;
        }

        Unproject(location, out double longitude, out double latitude);
        return geometry.HitTest(longitude, latitude);
    }

    private void RebuildCache(Color back)
    {
        DisposeCache();
        if (Width < 2 || Height < 2)
        {
            return;
        }

        _cache = new Bitmap(Width, Height, PixelFormat.Format32bppPArgb);
        using var graphics = Graphics.FromImage(_cache);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using (var brush = new SolidBrush(back))
        {
            graphics.FillRectangle(brush, 0, 0, Width, Height);
        }

        bool satellite = DrawSatellite(graphics);
        CountryMapGeometry? geometry = _geometry;
        if (geometry == null)
        {
            return;
        }

        Color land = PaletteColor(PaletteBackStyle.ButtonStandalone, PaletteState.Normal, SystemColors.Control);
        Color line = satellite
            ? Color.FromArgb(210, 55, 40, 25)
            : PaletteColor(PaletteBorderStyle.ControlClient, PaletteState.Normal, SystemColors.ControlDark);
        using (var pen = new Pen(line))
        {
            CountryMapFeature[] features = geometry.Features;
            if (satellite)
            {
                foreach (var t in features)
                {
                    if (IntersectsView(t))
                    {
                        DrawFeature(graphics, t, null, pen);
                    }
                }
            }
            else if (!Values.ColorCountries)
            {
                using var fill = new SolidBrush(land);
                foreach (var t in features)
                {
                    if (IntersectsView(t))
                    {
                        DrawFeature(graphics, t, fill, pen);
                    }
                }
            }
            else
            {
                var fills = new SolidBrush[CountryColors.Length];
                try
                {
                    fills[0] = new SolidBrush(land);
                    for (int i = 1; i < CountryColors.Length; i++)
                    {
                        fills[i] = new SolidBrush(CountryColors[i]);
                    }

                    foreach (var t in features)
                    {
                        int colorIndex = t.ColorIndex;
                        if (colorIndex < 0 || colorIndex >= fills.Length)
                        {
                            colorIndex = 0;
                        }

                        if (IntersectsView(t))
                        {
                            DrawFeature(graphics, t, fills[colorIndex], pen);
                        }
                    }
                }
                finally
                {
                    for (int i = 0; i < fills.Length; i++)
                    {
                        fills[i]?.Dispose();
                    }
                }
            }
        }

        if (!string.IsNullOrEmpty(Values.SelectedCountryCode))
        {
            DrawCountry(graphics, Values.SelectedCountryCode, OverlayColor(PaletteColor(PaletteBackStyle.ButtonStandalone, PaletteState.CheckedNormal, SystemColors.Highlight)));
        }
    }

    private void DrawCountry(Graphics graphics, string? alpha2Code, Color fill)
    {
        CountryMapGeometry? geometry = _geometry;
        if (geometry == null)
        {
            return;
        }

        CountryMapFeature[] features = geometry.Features;
        using var brush = new SolidBrush(fill);
        using var pen = new Pen(PaletteColor(PaletteBorderStyle.ControlClient, PaletteState.Normal, SystemColors.ControlDark));
        foreach (var t in features)
        {
            if (string.Equals(t.Alpha2, alpha2Code, StringComparison.OrdinalIgnoreCase) && IntersectsView(t))
            {
                DrawFeature(graphics, t, brush, pen);
            }
        }
    }

    private bool DrawSatellite(Graphics graphics)
    {
        if (!Values.ShowSatellite)
        {
            return false;
        }

        Bitmap? image = SatelliteImage();
        if (image == null)
        {
            return false;
        }

        double halfLongitude = 180d / Values.Zoom;
        double halfLatitude = 90d / Values.Zoom;
        double minLongitude = _centerLongitude - halfLongitude;
        double maxLongitude = _centerLongitude + halfLongitude;
        double minLatitude = _centerLatitude - halfLatitude;
        double maxLatitude = _centerLatitude + halfLatitude;
        float sourceX = (float)((minLongitude + 180d) / 360d * image.Width);
        float sourceY = (float)((90d - maxLatitude) / 180d * image.Height);
        float sourceWidth = (float)((maxLongitude - minLongitude) / 360d * image.Width);
        float sourceHeight = (float)((maxLatitude - minLatitude) / 180d * image.Height);
        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        graphics.DrawImage(image, new Rectangle(0, 0, Width, Height), sourceX, sourceY, sourceWidth, sourceHeight, GraphicsUnit.Pixel);
        return true;
    }

    private Color OverlayColor(Color color) => Values.ShowSatellite ? Color.FromArgb(110, color) : color;

    private static Bitmap? SatelliteImage()
    {
        if (_satellite != null || _satelliteMissing)
        {
            return _satellite;
        }

        Stream? stream = typeof(KryptonWorldMap).Assembly.GetManifestResourceStream(@"Krypton.Toolkit.Utilities.WorldSatellite.jpg");
        if (stream == null)
        {
            _satelliteMissing = true;
            return null;
        }

        using (stream)
        using (var loaded = new Bitmap(stream))
        {
            _satellite = new Bitmap(loaded.Width, loaded.Height, PixelFormat.Format24bppRgb);
            using Graphics copy = Graphics.FromImage(_satellite);
            copy.DrawImage(loaded, 0, 0, loaded.Width, loaded.Height);
        }

        return _satellite;
    }

    private void DrawFeature(Graphics graphics, CountryMapFeature feature, Brush? fill, Pen pen)
    {
        short[][] rings = feature.Rings;
        foreach (var t in rings)
        {
            PointF[] polygon = Project(t);
            if (polygon.Length < 3)
            {
                continue;
            }

            if (fill != null)
            {
                graphics.FillPolygon(fill, polygon);
            }

            graphics.DrawPolygon(pen, polygon);
        }
    }

    private PointF[] Project(short[] ring)
    {
        int count = ring.Length / 2;
        var points = new PointF[count];
        float width = Math.Max(1, Width);
        float height = Math.Max(1, Height);
        for (int i = 0; i < count; i++)
        {
            float longitude = ring[i * 2] / 100f;
            float latitude = ring[(i * 2) + 1] / 100f;
            points[i] = Project(longitude, latitude, width, height);
        }

        return points;
    }

    private PointF Project(float longitude, float latitude, float width, float height)
    {
        double halfLongitude = 180d / Values.Zoom;
        double halfLatitude = 90d / Values.Zoom;
        float x = (float)((longitude - (_centerLongitude - halfLongitude)) / (halfLongitude * 2d) * width);
        float y = (float)(((_centerLatitude + halfLatitude) - latitude) / (halfLatitude * 2d) * height);
        return new PointF(x, y);
    }

    private void Unproject(Point location, out double longitude, out double latitude)
    {
        double halfLongitude = 180d / Values.Zoom;
        double halfLatitude = 90d / Values.Zoom;
        double nx = location.X / (double)Math.Max(1, Width);
        double ny = location.Y / (double)Math.Max(1, Height);
        longitude = _centerLongitude + (halfLongitude * ((nx * 2d) - 1d));
        latitude = _centerLatitude - (halfLatitude * ((ny * 2d) - 1d));
    }

    private void ZoomToCountry(Point client)
    {
        if (!Values.AllowZoom || _geometry == null)
        {
            return;
        }

        string? code = HitCode(client);
        if (string.IsNullOrEmpty(code))
        {
            return;
        }

        Unproject(client, out double longitude, out double latitude);
        CountryMapFeature? feature = null;
        CountryMapFeature[] features = _geometry.Features;
        for (int i = 0; i < features.Length; i++)
        {
            CountryMapFeature candidate = features[i];
            if (!string.Equals(candidate.Alpha2, code, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (CountryMapGeometry.ContainsPoint(candidate, longitude, latitude))
            {
                feature = candidate;
                break;
            }
        }

        Values.SelectedCountryCode = code;
        if (feature == null || !TryFrame(feature, longitude, latitude, out double minLon, out double minLat, out double maxLon, out double maxLat))
        {
            return;
        }

        double spanLongitude = Math.Max(2d, (maxLon - minLon) * 1.35d);
        double spanLatitude = Math.Max(2d, (maxLat - minLat) * 1.35d);
        double zoom = 360d / spanLongitude;
        double zoomLatitude = 180d / spanLatitude;
        if (zoomLatitude < zoom)
        {
            zoom = zoomLatitude;
        }

        if (zoom < MinimumZoomLevel)
        {
            zoom = MinimumZoomLevel;
        }
        else if (zoom > MaximumZoomLevel)
        {
            zoom = MaximumZoomLevel;
        }

        Values.AssignZoom(zoom);
        _centerLongitude = (minLon + maxLon) / 2d;
        _centerLatitude = (minLat + maxLat) / 2d;
        ClampView();
        DisposeCache();
        RefreshHover(client);
        Invalidate();
    }

    private static bool TryFrame(CountryMapFeature feature, double longitude, double latitude, out double minLon, out double minLat, out double maxLon, out double maxLat)
    {
        double width = (feature.MaxLon - feature.MinLon) / 100d;
        double height = (feature.MaxLat - feature.MinLat) / 100d;
        if (width <= 100d && height <= 70d)
        {
            minLon = feature.MinLon / 100d;
            minLat = feature.MinLat / 100d;
            maxLon = feature.MaxLon / 100d;
            maxLat = feature.MaxLat / 100d;
            return maxLon > minLon && maxLat > minLat;
        }

        minLon = 180d;
        minLat = 90d;
        maxLon = -180d;
        maxLat = -90d;
        bool any = false;
        double closest = double.MaxValue;
        double closeMinLon = 0d;
        double closeMinLat = 0d;
        double closeMaxLon = 0d;
        double closeMaxLat = 0d;
        short[][] rings = feature.Rings;
        for (int i = 0; i < rings.Length; i++)
        {
            if (!RingBounds(rings[i], out double ringMinLon, out double ringMinLat, out double ringMaxLon, out double ringMaxLat))
            {
                continue;
            }

            double centerLongitude = (ringMinLon + ringMaxLon) / 2d;
            double centerLatitude = (ringMinLat + ringMaxLat) / 2d;
            double deltaLongitude = Math.Abs(centerLongitude - longitude);
            if (deltaLongitude > 180d)
            {
                deltaLongitude = 360d - deltaLongitude;
            }

            double distance = Math.Max(deltaLongitude, Math.Abs(centerLatitude - latitude));
            if (distance < closest)
            {
                closest = distance;
                closeMinLon = ringMinLon;
                closeMinLat = ringMinLat;
                closeMaxLon = ringMaxLon;
                closeMaxLat = ringMaxLat;
            }

            if (distance > 35d)
            {
                continue;
            }

            if (!any)
            {
                minLon = ringMinLon;
                minLat = ringMinLat;
                maxLon = ringMaxLon;
                maxLat = ringMaxLat;
                any = true;
                continue;
            }

            if (ringMinLon < minLon)
            {
                minLon = ringMinLon;
            }

            if (ringMinLat < minLat)
            {
                minLat = ringMinLat;
            }

            if (ringMaxLon > maxLon)
            {
                maxLon = ringMaxLon;
            }

            if (ringMaxLat > maxLat)
            {
                maxLat = ringMaxLat;
            }
        }

        if (!any && closest < double.MaxValue)
        {
            minLon = closeMinLon;
            minLat = closeMinLat;
            maxLon = closeMaxLon;
            maxLat = closeMaxLat;
            any = true;
        }

        return any && maxLon > minLon && maxLat > minLat;
    }

    private static bool RingBounds(short[] ring, out double minLon, out double minLat, out double maxLon, out double maxLat)
    {
        minLon = 180d;
        minLat = 90d;
        maxLon = -180d;
        maxLat = -90d;
        int count = ring.Length / 2;
        if (count < 3)
        {
            return false;
        }

        for (int i = 0; i < count; i++)
        {
            double longitude = ring[i * 2] / 100d;
            double latitude = ring[(i * 2) + 1] / 100d;
            if (longitude < minLon)
            {
                minLon = longitude;
            }

            if (latitude < minLat)
            {
                minLat = latitude;
            }

            if (longitude > maxLon)
            {
                maxLon = longitude;
            }

            if (latitude > maxLat)
            {
                maxLat = latitude;
            }
        }

        return maxLon > minLon && maxLat > minLat;
    }

    private void ZoomAt(Point client, double factor)
    {
        if (!Values.AllowZoom || Width < 2 || Height < 2 || factor <= 0d)
        {
            return;
        }

        Unproject(client, out double longitude, out double latitude);
        double next = Values.Zoom * factor;
        if (next < MinimumZoomLevel)
        {
            next = MinimumZoomLevel;
        }
        else if (next > MaximumZoomLevel)
        {
            next = MaximumZoomLevel;
        }

        if (Math.Abs(next - Values.Zoom) < 0.0001d)
        {
            return;
        }

        Values.AssignZoom(next);
        double halfLongitude = 180d / Values.Zoom;
        double halfLatitude = 90d / Values.Zoom;
        double nx = client.X / (double)Math.Max(1, Width);
        double ny = client.Y / (double)Math.Max(1, Height);
        _centerLongitude = longitude - (halfLongitude * ((nx * 2d) - 1d));
        _centerLatitude = latitude + (halfLatitude * ((ny * 2d) - 1d));
        ClampView();
        DisposeCache();
        RefreshHover(client);
        Invalidate();
    }

    private void ClampView()
    {
        double halfLongitude = 180d / Values.Zoom;
        double halfLatitude = 90d / Values.Zoom;
        _centerLongitude = halfLongitude >= 180d ? 0d : Clamp(_centerLongitude, -180d + halfLongitude, 180d - halfLongitude);
        _centerLatitude = halfLatitude >= 90d ? 0d : Clamp(_centerLatitude, -90d + halfLatitude, 90d - halfLatitude);
    }

    private static double Clamp(double value, double minimum, double maximum)
    {
        if (value < minimum)
        {
            return minimum;
        }

        return value > maximum ? maximum : value;
    }

    private bool IntersectsView(CountryMapFeature feature)
    {
        double halfLongitude = 180d / Values.Zoom;
        double halfLatitude = 90d / Values.Zoom;
        double viewMinLongitude = _centerLongitude - halfLongitude;
        double viewMaxLongitude = _centerLongitude + halfLongitude;
        double viewMinLatitude = _centerLatitude - halfLatitude;
        double viewMaxLatitude = _centerLatitude + halfLatitude;
        return feature.MaxLon / 100d >= viewMinLongitude
            && feature.MinLon / 100d <= viewMaxLongitude
            && feature.MaxLat / 100d >= viewMinLatitude
            && feature.MinLat / 100d <= viewMaxLatitude;
    }

    private void RefreshHover(Point client)
    {
        if (!ClientRectangle.Contains(client) || HitZoomButton(client) != ZoomGlyph.None)
        {
            return;
        }

        string code = HitCode(client) ?? string.Empty;
        if (string.Equals(code, _hoverCode, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        _hoverCode = code;
        UpdateTooltip(immediate: true);
    }

    private Rectangle ZoomInBounds => new Rectangle(Width - ZoomButtonSize - 8, 8, ZoomButtonSize, ZoomButtonSize);

    private Rectangle ZoomOutBounds => new Rectangle(Width - ZoomButtonSize - 8, 8 + ZoomButtonSize + ZoomButtonGap, ZoomButtonSize, ZoomButtonSize);

    private Rectangle ZoomResetBounds => new Rectangle(Width - ZoomButtonSize - 8, 8 + ((ZoomButtonSize + ZoomButtonGap) * 2), ZoomButtonSize, ZoomButtonSize);

    private ZoomGlyph HitZoomButton(Point location)
    {
        if (!Values.AllowZoom)
        {
            return ZoomGlyph.None;
        }

        if (ZoomInBounds.Contains(location))
        {
            return ZoomGlyph.In;
        }

        if (ZoomOutBounds.Contains(location))
        {
            return ZoomGlyph.Out;
        }

        return ZoomResetBounds.Contains(location) ? ZoomGlyph.Reset : ZoomGlyph.None;
    }

    private void ApplyZoomButton(ZoomGlyph glyph)
    {
        if (glyph == ZoomGlyph.In && Values.Zoom < MaximumZoomLevel)
        {
            ZoomIn();
        }
        else if (glyph == ZoomGlyph.Out && Values.Zoom > MinimumZoomLevel)
        {
            ZoomOut();
        }
        else if (glyph == ZoomGlyph.Reset)
        {
            ResetZoom();
        }
    }

    private void DrawZoomButtons(Graphics graphics)
    {
        if (!Values.AllowZoom || Width < ZoomButtonSize + 16 || Height < (ZoomButtonSize * 3) + 24)
        {
            return;
        }

        DrawZoomButton(graphics, ZoomInBounds, @"+", Values.Zoom < MaximumZoomLevel);
        DrawZoomButton(graphics, ZoomOutBounds, @"−", Values.Zoom > MinimumZoomLevel);
        DrawZoomButton(graphics, ZoomResetBounds, @"1", Values.Zoom > MinimumZoomLevel);
    }

    private void DrawZoomButton(Graphics graphics, Rectangle bounds, string glyph, bool enabled)
    {
        Color back = PaletteColor(PaletteBackStyle.ButtonStandalone, enabled ? PaletteState.Normal : PaletteState.Disabled, SystemColors.Control);
        Color border = PaletteColor(PaletteBorderStyle.ButtonStandalone, PaletteState.Normal, SystemColors.ControlDark);
        Color text = PaletteText(PaletteContentStyle.ButtonStandalone, enabled ? PaletteState.Normal : PaletteState.Disabled, SystemColors.ControlText);
        using (var brush = new SolidBrush(back))
        using (var pen = new Pen(border))
        {
            graphics.FillRectangle(brush, bounds);
            graphics.DrawRectangle(pen, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
        }

        using var format = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };
        using var textBrush = new SolidBrush(text);
        graphics.DrawString(glyph, Font, textBrush, bounds, format);
    }

    private void EnsureWheelFilter()
    {
        if (_wheelFilter != null || !Values.AllowZoom)
        {
            return;
        }

        _wheelFilter = new MapWheelFilter(this);
        Application.AddMessageFilter(_wheelFilter);
    }

    private void RemoveWheelFilter()
    {
        if (_wheelFilter == null)
        {
            return;
        }

        Application.RemoveMessageFilter(_wheelFilter);
        _wheelFilter = null;
    }

    private void OnPaletteChanged(object? sender, EventArgs e)
    {
        if (IsDisposed)
        {
            return;
        }

        DisposeCache();
        Invalidate();
    }

    private void DisposeCache()
    {
        _cache?.Dispose();
        _cache = null;
    }

    private static readonly Color[] CountryColors =
    {
        Color.Empty,
        Color.FromArgb(86, 180, 233),
        Color.FromArgb(230, 159, 0),
        Color.FromArgb(0, 158, 115),
        Color.FromArgb(204, 121, 167),
        Color.FromArgb(213, 94, 0),
        Color.FromArgb(0, 114, 178),
        Color.FromArgb(210, 170, 40)
    };

    private static Color PaletteColor(PaletteBackStyle style, PaletteState state, Color fallback)
    {
        try
        {
            return KryptonManager.CurrentGlobalPalette.GetBackColor1(style, state);
        }
        catch (NullReferenceException)
        {
            return fallback;
        }
    }

    private static Color PaletteText(PaletteContentStyle style, PaletteState state, Color fallback)
    {
        try
        {
            return KryptonManager.CurrentGlobalPalette.GetContentShortTextColor1(style, state);
        }
        catch (NullReferenceException)
        {
            return fallback;
        }
    }

    private static Color PaletteColor(PaletteBorderStyle style, PaletteState state, Color fallback)
    {
        try
        {
            return KryptonManager.CurrentGlobalPalette.GetBorderColor1(style, state);
        }
        catch (NullReferenceException)
        {
            return fallback;
        }
    }

    private enum ZoomGlyph
    {
        None,
        In,
        Out,
        Reset
    }

    private sealed class MapWheelFilter : IMessageFilter
    {
        private readonly KryptonWorldMap _owner;

        internal MapWheelFilter(KryptonWorldMap owner) => _owner = owner;

        public bool PreFilterMessage(ref Message message)
        {
            if (_owner.IsDisposed || !_owner.Values.AllowZoom || !_owner.IsHandleCreated)
            {
                return false;
            }

            // + and − zoom while the pointer is over the map, including when another control has focus.
            // A text box keeps the characters so the drop-down search can still be typed.
            if (message.Msg == 0x0100)
            {
                return FilterZoomKey(message);
            }

            if (message.Msg != 0x020A)
            {
                return false;
            }

            int packed = message.LParam.ToInt32();
            var screen = new Point((short)(packed & 0xFFFF), (short)((packed >> 16) & 0xFFFF));
            if (!_owner.RectangleToScreen(_owner.ClientRectangle).Contains(screen))
            {
                return false;
            }

            int delta = (short)((message.WParam.ToInt64() >> 16) & 0xFFFF);
            if (delta == 0)
            {
                return false;
            }

            _owner.ZoomAt(_owner.PointToClient(screen), delta > 0 ? ZoomStep : 1d / ZoomStep);
            return true;
        }

        private bool FilterZoomKey(Message message)
        {
            if ((Control.ModifierKeys & (Keys.Control | Keys.Alt)) != 0 || !PointerIsOverOwner() || FocusedControlAcceptsText())
            {
                return false;
            }

            var key = (Keys)(message.WParam.ToInt32() & 0xFFFF);
            if (_owner.TryZoomKey(key))
            {
                return true;
            }

            return !FocusedControlKeepsArrows() && _owner.TryPanKey(key);
        }

        private bool PointerIsOverOwner()
        {
            Rectangle bounds = _owner.RectangleToScreen(_owner.ClientRectangle);
            return bounds.Contains(Cursor.Position);
        }

        private static bool FocusedControlAcceptsText()
        {
            Control? focused = Form.ActiveForm?.ActiveControl;
            while (focused is ContainerControl container
                   && container.ActiveControl != null
                   && !ReferenceEquals(container.ActiveControl, focused))
            {
                focused = container.ActiveControl;
            }

            return focused is TextBoxBase || focused is KryptonTextBox;
        }

        private static bool FocusedControlKeepsArrows()
        {
            Control? focused = Form.ActiveForm?.ActiveControl;
            while (focused is ContainerControl container
                   && container.ActiveControl != null
                   && !ReferenceEquals(container.ActiveControl, focused))
            {
                focused = container.ActiveControl;
            }

            return focused is TextBoxBase
                   || focused is KryptonTextBox
                   || focused is ListBox
                   || focused is KryptonListBox
                   || focused is ComboBox
                   || focused is ListView
                   || focused is TreeView;
        }
    }

    private sealed class WorldMapAccessibleObject : ControlAccessibleObject
    {
        private readonly KryptonWorldMap _owner;

        internal WorldMapAccessibleObject(KryptonWorldMap owner)
            : base(owner)
        {
            _owner = owner;
        }

        public override string? Name => string.IsNullOrEmpty(_owner.AccessibleName) ? @"World map" : _owner.AccessibleName;

        public override string Description =>
            string.IsNullOrEmpty(_owner.AccessibleDescription)
                ? @"Country map. Use the country list when a keyboard is required."
                : _owner.AccessibleDescription;

        public override AccessibleRole Role => AccessibleRole.Graphic;

        public override string? Value
        {
            get
            {
                if (string.IsNullOrEmpty(_owner.Values.SelectedCountryCode))
                {
                    return string.Empty;
                }

                CountryInfo? country = CountryRepository.GetByAlpha2Code(_owner.Values.SelectedCountryCode);
                return country == null ? _owner.Values.SelectedCountryCode : country.Name;
            }
        }
    }
}
