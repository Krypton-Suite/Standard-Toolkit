#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Graphs;

/// <summary>
/// Scrolls a theme-aware area chart of transfer speed samples.
/// </summary>
/// <remarks>
/// Part of <c>Krypton.Toolkit.Utilities</c>. The file-operation progress dialog in
/// <c>Krypton.Dialogs</c> hosts an instance behind More details.
/// Colours inherit from <see cref="PaletteElement.TransferSpeedGraph"/> via <see cref="StateCommon"/>.
/// </remarks>
[ToolboxItem(true)]
[DefaultProperty(nameof(Values))]
[Description("Displays a scrolling transfer-speed area chart.")]
public class KryptonTransferSpeedGraph : Control
{
    #region Instance Fields

    private double[] _samples;
    private int _capacity;
    private int _count;
    private int _write;
    private double _peak;
    private double _trough;
    private PaletteBase? _palette;
    private readonly PaletteRedirect _paletteRedirect;
    private readonly PaletteTransferSpeedGraphRedirect _pausedRedirect;
    private readonly PaletteTransferSpeedGraphRedirect _cancelledRedirect;
    private readonly PaletteTransferSpeedGraphRedirect _errorRedirect;
    private TransferGraphStatus _status;
    private bool _updatingStatus;

    #endregion

    #region Identity

    /// <summary>
    /// Creates an empty graph with the factory capacity.
    /// </summary>
    public KryptonTransferSpeedGraph()
        : this(PaletteElement.TransferSpeedGraph)
    {
    }

    /// <summary>
    /// Creates an empty graph that inherits colours from <paramref name="paletteElement"/>.
    /// </summary>
    /// <param name="paletteElement">Speed or progress graph palette element.</param>
    protected KryptonTransferSpeedGraph(PaletteElement paletteElement)
    {
        Values = new SpeedGraphValues(this);
        _capacity = Values.Capacity;
        _samples = new double[_capacity];
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw |
                 ControlStyles.SupportsTransparentBackColor, true);
        Size = new Size(320, 96);
        TabStop = false;

        _palette = KryptonManager.CurrentGlobalPalette;
        if (_palette != null)
        {
            _palette.PalettePaint += OnPalettePaint;
        }

        KryptonManager.GlobalPaletteChanged += OnGlobalPaletteChanged;
        _paletteRedirect = new PaletteRedirect(_palette);
        StateCommon = new PaletteTransferSpeedGraphRedirect(_paletteRedirect, OnNeedPaintHandler, paletteElement);
        StateDisabled = new PaletteTransferSpeedGraphStates(StateCommon, OnNeedPaintHandler);
        StateNormal = new PaletteTransferSpeedGraphStates(StateCommon, OnNeedPaintHandler);
        _pausedRedirect = new PaletteTransferSpeedGraphRedirect(_paletteRedirect, OnNeedPaintHandler, PaletteTransferSpeedGraphColorInheritRedirect.PausedElement(paletteElement));
        _cancelledRedirect = new PaletteTransferSpeedGraphRedirect(_paletteRedirect, OnNeedPaintHandler, PaletteTransferSpeedGraphColorInheritRedirect.CancelledElement(paletteElement));
        _errorRedirect = new PaletteTransferSpeedGraphRedirect(_paletteRedirect, OnNeedPaintHandler, PaletteTransferSpeedGraphColorInheritRedirect.ErrorElement(paletteElement));
        StatePaused = new PaletteTransferSpeedGraphStates(_pausedRedirect, OnNeedPaintHandler);
        StateCancelled = new PaletteTransferSpeedGraphStates(_cancelledRedirect, OnNeedPaintHandler);
        StateError = new PaletteTransferSpeedGraphStates(_errorRedirect, OnNeedPaintHandler);
    }

    #endregion

    #region Public

    /// <summary>
    /// Gets the behaviour and appearance values for this control.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Capacity, speed label, and related transfer-speed graph values.")]
    [TypeConverter(typeof(ExpandableObjectConverter))]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public SpeedGraphValues Values { get; }

    private bool ShouldSerializeValues() => !Values.IsDefault;

    private void ResetValues() => Values.Reset();

    /// <summary>
    /// Gets access to the common appearance that other states can override.
    /// </summary>
    /// <remarks>
    /// <see cref="PaletteTransferSpeedGraphRedirect.Plot"/> is the plot background,
    /// <see cref="PaletteTransferSpeedGraphRedirect.Series"/> is the series fill,
    /// <see cref="PaletteTransferSpeedGraphRedirect.Grid"/> draws the grid,
    /// <see cref="PaletteTransferSpeedGraphRedirect.Border"/> draws the frame,
    /// <see cref="PaletteTransferSpeedGraphRedirect.Label"/> draws the speed label,
    /// and <see cref="PaletteTransferSpeedGraphRedirect.Crest"/> draws the series crest.
    /// </remarks>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining common transfer-speed graph appearance that other states can override.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteTransferSpeedGraphRedirect StateCommon { get; }

    private bool ShouldSerializeStateCommon() => !StateCommon.IsDefault;

    /// <summary>
    /// Gets access to the disabled appearance entries.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining disabled transfer-speed graph appearance.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteTransferSpeedGraphStates StateDisabled { get; }

    private bool ShouldSerializeStateDisabled() => !StateDisabled.IsDefault;

    /// <summary>
    /// Gets access to the normal appearance entries.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining normal transfer-speed graph appearance.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteTransferSpeedGraphStates StateNormal { get; }

    private bool ShouldSerializeStateNormal() => !StateNormal.IsDefault;

    /// <summary>
    /// Gets access to the paused appearance entries.
    /// </summary>
    /// <remarks>
    /// Unset colours inherit from the paused graph palette element, not from <see cref="StateCommon"/>.
    /// </remarks>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining paused transfer-speed graph appearance.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteTransferSpeedGraphStates StatePaused { get; }

    private bool ShouldSerializeStatePaused() => !StatePaused.IsDefault;

    /// <summary>
    /// Gets access to the cancelled appearance entries.
    /// </summary>
    /// <remarks>
    /// Unset colours inherit from the cancelled graph palette element, not from <see cref="StateCommon"/>.
    /// </remarks>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining cancelled transfer-speed graph appearance.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteTransferSpeedGraphStates StateCancelled { get; }

    private bool ShouldSerializeStateCancelled() => !StateCancelled.IsDefault;

    /// <summary>
    /// Gets access to the error appearance entries.
    /// </summary>
    /// <remarks>
    /// Unset colours inherit from the error graph palette element, not from <see cref="StateCommon"/>.
    /// </remarks>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining error transfer-speed graph appearance.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteTransferSpeedGraphStates StateError { get; }

    private bool ShouldSerializeStateError() => !StateError.IsDefault;

    /// <summary>
    /// Gets or sets the runtime graph status that selects paused, cancelled, or error chrome.
    /// </summary>
    /// <remarks>
    /// Disabled chrome still wins when <see cref="Control.Enabled"/> is <c>false</c>.
    /// <see cref="TransferGraphStatus.Paused"/>, <see cref="TransferGraphStatus.Cancelled"/>, and
    /// <see cref="TransferGraphStatus.Error"/> freeze samples.
    /// </remarks>
    [Category(@"Behavior")]
    [DefaultValue(TransferGraphStatus.Normal)]
    [Description(@"Selects normal, paused, cancelled, or error graph chrome.")]
    public TransferGraphStatus Status
    {
        get => _status;
        set
        {
            if (!Enum.IsDefined(typeof(TransferGraphStatus), value))
            {
                ThrowHelper.ThrowArgumentOutOfRangeException(nameof(value));
            }

            SetStatus(value);
        }
    }

    /// <summary>
    /// Gets the highest sample in the current window, in bytes per second.
    /// </summary>
    /// <remarks>Returns <c>0</c> when the chart has no samples.</remarks>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public double Peak => _peak;

    /// <summary>
    /// Gets the lowest sample in the current window, in bytes per second.
    /// </summary>
    /// <remarks>Returns <c>0</c> when the chart has no samples.</remarks>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public double Trough => _trough;

    #endregion

    #region Implementation

    /// <summary>
    /// Appends one sample in bytes per second and scrolls the chart.
    /// </summary>
    /// <param name="bytesPerSecond">Transfer rate for this sample.</param>
    /// <remarks>Ignored while <see cref="SpeedGraphValues.Paused"/> is <c>true</c>.</remarks>
    public void AddSample(double bytesPerSecond)
    {
        if (Values.Paused)
        {
            return;
        }

        if (bytesPerSecond < 0)
        {
            bytesPerSecond = 0;
        }

        bool windowFull = _count == _capacity;
        double overwritten = windowFull ? _samples[_write] : 0;
        _samples[_write] = bytesPerSecond;
        _write = (_write + 1) % _capacity;
        if (_count < _capacity)
        {
            _count++;
        }

        UpdateExtremaAfterAdd(bytesPerSecond, windowFull, overwritten);
        Invalidate();
    }

    /// <summary>
    /// Stops accepting samples so the chart stays frozen and paints <see cref="StatePaused"/>.
    /// </summary>
    public void Pause() => SetStatus(TransferGraphStatus.Paused);

    /// <summary>
    /// Starts accepting samples again after <see cref="Pause"/>.
    /// </summary>
    /// <remarks>Ignored unless <see cref="Status"/> is <see cref="TransferGraphStatus.Paused"/>.</remarks>
    public void Resume()
    {
        if (_status == TransferGraphStatus.Paused)
        {
            SetStatus(TransferGraphStatus.Normal);
        }
    }

    /// <summary>
    /// Freezes samples and paints <see cref="StateCancelled"/>.
    /// </summary>
    public void Cancel() => SetStatus(TransferGraphStatus.Cancelled);

    /// <summary>
    /// Paints <see cref="StateError"/> and freezes samples.
    /// </summary>
    public void SetError() => SetStatus(TransferGraphStatus.Error);

    /// <summary>
    /// Clears <see cref="TransferGraphStatus.Error"/> and returns to <see cref="TransferGraphStatus.Normal"/>.
    /// </summary>
    /// <remarks>Ignored unless <see cref="Status"/> is <see cref="TransferGraphStatus.Error"/>.</remarks>
    public void ClearError()
    {
        if (_status == TransferGraphStatus.Error)
        {
            SetStatus(TransferGraphStatus.Normal);
        }
    }

    /// <summary>
    /// Removes every sample and returns <see cref="Status"/> to <see cref="TransferGraphStatus.Normal"/>.
    /// </summary>
    public void Clear()
    {
        Array.Clear(_samples, 0, _samples.Length);
        _count = 0;
        _write = 0;
        _peak = 0;
        _trough = 0;
        SetStatus(TransferGraphStatus.Normal);
        Invalidate();
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_palette != null)
            {
                _palette.PalettePaint -= OnPalettePaint;
                _palette = null;
            }

            KryptonManager.GlobalPaletteChanged -= OnGlobalPaletteChanged;
        }

        base.Dispose(disposing);
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        PaletteState paletteState = Enabled ? PaletteState.Normal : PaletteState.Disabled;
        GetPaintBags(out PaletteTransferSpeedGraphStates state, out PaletteTransferSpeedGraphRedirect inherit);
        TransferGraphChrome chrome = TransferGraphStyle.ResolveChrome(state, inherit, paletteState);
        TransferGraphSeriesStyle series = TransferGraphStyle.ResolveSeries(
            state.Series,
            inherit.Series,
            state.Label,
            inherit.Label,
            paletteState,
            chrome.Plot,
            Color.SeaGreen,
            state.Crest,
            inherit.Crest);
        Color back = chrome.Plot;
        Color border = chrome.Border;
        Color fill = series.Fill;
        Color text = series.Label;
        float gridWidth = TransferGraphStyle.PenWidth(this, 1f);
        float edgeWidth = TransferGraphStyle.PenWidth(this, 1.75f);
        float crestWidth = TransferGraphStyle.PenWidth(this, 2f);
        float borderWidth = TransferGraphStyle.PenWidth(this, 1f);

        using (var backBrush = new SolidBrush(back))
        {
            g.FillRectangle(backBrush, ClientRectangle);
        }

        Rectangle chart = ClientRectangle;
        chart.Inflate(-1, -1);
        if (chart.Width < 4 || chart.Height < 4)
        {
            return;
        }

        if (Values.ShowGrid)
        {
            Color grid = chrome.Grid;
            int midY = chart.Top + (chart.Height / 2);
            using (var gridPen = new Pen(grid, gridWidth))
            {
                g.DrawLine(gridPen, chart.Left, midY, chart.Right, midY);
                int stepX = Math.Max(12, chart.Width / 8);
                for (int x = chart.Left + stepX; x < chart.Right; x += stepX)
                {
                    g.DrawLine(gridPen, x, chart.Top, x, chart.Bottom);
                }

                int stepY = Math.Max(12, chart.Height / 4);
                for (int y = chart.Top + stepY; y < chart.Bottom; y += stepY)
                {
                    if (y == midY)
                    {
                        continue;
                    }

                    g.DrawLine(gridPen, chart.Left, y, chart.Right, y);
                }
            }
        }

        // Keep the crest around two-thirds of the plot height so flat transfers are not a full-height slab.
        double max = Peak <= 0 ? 1 : Peak / 0.65;

        // Fixed window step: grow from the left until full, then scroll (oldest left, newest right).
        float step = chart.Width / (float)(Math.Max(_capacity, 2) - 1);
        float firstX = chart.Left;

        if (_count == 1)
        {
            float x = firstX;
            float y = YFor(SampleAt(0), max, chart);
            float columnWidth = Math.Max(3f, step * 0.65f);
            using (var columnBrush = new SolidBrush(Color.FromArgb(200, fill)))
            using (var edgePen = new Pen(series.Edge, edgeWidth))
            {
                g.FillRectangle(columnBrush, x, y, columnWidth, chart.Bottom - y);
                g.DrawLine(edgePen, x, y, x + columnWidth, y);
            }
        }
        else if (_count >= 2)
        {
            var points = new PointF[_count];
            for (int i = 0; i < _count; i++)
            {
                points[i] = new PointF(firstX + (i * step), YFor(SampleAt(i), max, chart));
            }

            using (var area = new GraphicsPath())
            using (var edge = new GraphicsPath())
            {
                area.StartFigure();
                area.AddLine(points[0].X, chart.Bottom, points[0].X, points[0].Y);
                for (int i = 1; i < _count; i++)
                {
                    area.AddLine(points[i - 1], points[i]);
                }

                area.AddLine(points[_count - 1].X, points[_count - 1].Y, points[_count - 1].X, chart.Bottom);
                area.AddLine(points[_count - 1].X, chart.Bottom, points[0].X, chart.Bottom);
                area.CloseFigure();

                edge.AddLines(points);

                float top = points[0].Y;
                float bottom = chart.Bottom;
                for (int i = 1; i < _count; i++)
                {
                    if (points[i].Y < top)
                    {
                        top = points[i].Y;
                    }
                }

                if (bottom - top < 1f)
                {
                    top = bottom - 1f;
                }

                using (var gradient = new LinearGradientBrush(
                           new PointF(chart.Left, bottom),
                           new PointF(chart.Left, top),
                           Color.FromArgb(220, fill),
                           Color.FromArgb(90, fill)))
                using (var edgePen = new Pen(series.Edge, crestWidth))
                {
                    g.FillPath(gradient, area);
                    g.DrawPath(edgePen, edge);
                }
            }
        }

        using (var borderPen = new Pen(border, borderWidth))
        {
            g.DrawRectangle(borderPen, chart.Left, chart.Top, chart.Width - 1, chart.Height - 1);
        }

        if (Values.ShowSpeedLabel)
        {
            double current = _count == 0 ? 0 : SampleAt(_count - 1);
            string rate = FormatSample(current, Values.SampleDisplay);
            string peakRate = FormatSample(Peak, Values.SampleDisplay);
            string troughRate = FormatSample(Trough, Values.SampleDisplay);
            string label = string.Format(CultureInfo.CurrentCulture, Values.SpeedLabelFormat, rate, peakRate, troughRate);
            using (var textBrush = new SolidBrush(text))
            {
                SizeF size = g.MeasureString(label, Font);
                float x = chart.Right - size.Width - 6;
                float y = chart.Top + 4;
                g.DrawString(label, Font, textBrush, x, y);
            }
        }
    }

    /// <summary>
    /// Applies changes from <see cref="Values"/>.
    /// </summary>
    internal void OnSpeedGraphValuesChanged()
    {
        if (!_updatingStatus)
        {
            if (Values.Paused && _status == TransferGraphStatus.Normal)
            {
                SetStatus(TransferGraphStatus.Paused);
            }
            else if (!Values.Paused && _status == TransferGraphStatus.Paused)
            {
                SetStatus(TransferGraphStatus.Normal);
            }
        }

        if (_capacity != Values.Capacity)
        {
            ResizeBuffer(Values.Capacity);
            return;
        }

        Invalidate();
    }

    private static float YFor(double sample, double max, Rectangle chart)
    {
        double ratio = max <= 0 ? 0 : sample / max;
        if (ratio < 0)
        {
            ratio = 0;
        }

        if (ratio > 1)
        {
            ratio = 1;
        }

        return (float)(chart.Bottom - (ratio * chart.Height));
    }

    private double SampleAt(int logicalIndex)
    {
        int start = _count < _capacity ? 0 : _write;
        int index = (start + logicalIndex) % _capacity;
        return _samples[index];
    }

    private void UpdateExtremaAfterAdd(double sample, bool windowFull, double overwritten)
    {
        if (_count == 1)
        {
            _peak = sample;
            _trough = sample;
            return;
        }

        if (sample > _peak)
        {
            _peak = sample;
        }
        else if (windowFull && overwritten >= _peak)
        {
            RecomputeExtrema();
            return;
        }

        if (sample < _trough)
        {
            _trough = sample;
        }
        else if (windowFull && overwritten <= _trough)
        {
            RecomputeExtrema();
        }
    }

    private void RecomputeExtrema()
    {
        if (_count == 0)
        {
            _peak = 0;
            _trough = 0;
            return;
        }

        double peak = SampleAt(0);
        double trough = peak;
        for (int i = 1; i < _count; i++)
        {
            double sample = SampleAt(i);
            if (sample > peak)
            {
                peak = sample;
            }

            if (sample < trough)
            {
                trough = sample;
            }
        }

        _peak = peak;
        _trough = trough;
    }

    private void ResizeBuffer(int capacity)
    {
        var next = new double[capacity];
        int copy = Math.Min(_count, capacity);
        for (int i = 0; i < copy; i++)
        {
            next[i] = SampleAt(_count - copy + i);
        }

        _samples = next;
        _capacity = capacity;
        _count = copy;
        _write = copy % capacity;
        RecomputeExtrema();
        Invalidate();
    }

    private void OnGlobalPaletteChanged(object? sender, EventArgs e)
    {
        if (_palette != null)
        {
            _palette.PalettePaint -= OnPalettePaint;
        }

        _palette = KryptonManager.CurrentGlobalPalette;
        _paletteRedirect.Target = _palette;
        StateCommon.SetRedirector(_paletteRedirect);
        _pausedRedirect.SetRedirector(_paletteRedirect);
        _cancelledRedirect.SetRedirector(_paletteRedirect);
        _errorRedirect.SetRedirector(_paletteRedirect);
        if (_palette != null)
        {
            _palette.PalettePaint += OnPalettePaint;
        }

        Invalidate();
    }

    private void OnPalettePaint(object? sender, PaletteLayoutEventArgs e) => Invalidate();

    private void OnNeedPaintHandler(object? sender, NeedLayoutEventArgs e) => Invalidate();

    /// <summary>
    /// Applies a runtime status, keeps <see cref="SpeedGraphValues.Paused"/> in step, and repaints.
    /// </summary>
    /// <param name="status">Normal, paused, cancelled, or error.</param>
    private void SetStatus(TransferGraphStatus status)
    {
        if (_status == status)
        {
            bool frozen = status != TransferGraphStatus.Normal;
            if (Values.Paused != frozen)
            {
                _updatingStatus = true;
                Values.Paused = frozen;
                _updatingStatus = false;
            }

            return;
        }

        _status = status;
        _updatingStatus = true;
        Values.Paused = status != TransferGraphStatus.Normal;
        _updatingStatus = false;
        Invalidate();
    }

    /// <summary>
    /// Selects the state bag and inherit redirect for the current enabled flag and <see cref="Status"/>.
    /// </summary>
    /// <param name="state">State overrides to paint.</param>
    /// <param name="inherit">Palette redirect those overrides inherit from.</param>
    private void GetPaintBags(out PaletteTransferSpeedGraphStates state, out PaletteTransferSpeedGraphRedirect inherit)
    {
        if (!Enabled)
        {
            state = StateDisabled;
            inherit = StateCommon;
            return;
        }

        switch (_status)
        {
            case TransferGraphStatus.Error:
                state = StateError;
                inherit = _errorRedirect;
                return;
            case TransferGraphStatus.Cancelled:
                state = StateCancelled;
                inherit = _cancelledRedirect;
                return;
            case TransferGraphStatus.Paused:
                state = StatePaused;
                inherit = _pausedRedirect;
                return;
            default:
                state = StateNormal;
                inherit = StateCommon;
                return;
        }
    }

    private static string FormatSample(double value, TransferGraphSampleDisplay display)
    {
        switch (display)
        {
            case TransferGraphSampleDisplay.Percent:
                return value.ToString("0", CultureInfo.CurrentCulture) + "%";
            case TransferGraphSampleDisplay.Bytes:
                return FormatBytes(value);
            default:
                return FormatBytes(value) + "/s";
        }
    }

    private static string FormatBytes(double bytes)
    {
        string[] units = ["B", "KB", "MB", "GB", "TB"];
        double value = Math.Max(0, bytes);
        int unit = 0;
        while (value >= 1024 && unit < units.Length - 1)
        {
            value /= 1024;
            unit++;
        }

        if (unit == 0)
        {
            return ((ulong)value).ToString(CultureInfo.CurrentCulture) + " B";
        }

        return value.ToString("0.##", CultureInfo.CurrentCulture) + " " + units[unit];
    }

    #endregion

}
