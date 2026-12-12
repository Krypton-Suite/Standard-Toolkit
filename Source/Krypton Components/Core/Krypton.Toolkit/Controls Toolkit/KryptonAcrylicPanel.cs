#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Panel that paints a simulated Acrylic tint, optional grain, and an optional hover transition.
/// This is an in-application approximation. It does not sample the desktop and it is not Mica or Desktop Acrylic.
/// Place it on a window that has a real backdrop when the two effects should be seen together.
/// </summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(KryptonPanel), "ToolboxBitmaps.KryptonPanel.bmp")]
[DefaultEvent(nameof(Paint))]
[DefaultProperty(nameof(TintPercent))]
[Designer("Krypton.Toolkit.KryptonPanelDesigner, " + KryptonWinFormsDesignerSdk.AssemblyName)]
[DesignerCategory(@"code")]
[Description(@"Simulated in-application Acrylic surface. This is not desktop Acrylic or Mica.")]
[Docking(DockingBehavior.Ask)]
public class KryptonAcrylicPanel : KryptonPanel
{
    private const int DefaultTintPercent = AcrylicHoverController.DefaultRestPercent;
    private const int DefaultSurfaceOpacityPercent = 85;
    private const int DefaultHoverTintPercent = AcrylicHoverController.DefaultHoverPercent;

    private readonly AcrylicHoverController _hover;
    private readonly System.Windows.Forms.Timer _timer;
    private Color _tintColor;
    private int _tintPercent;
    private int _surfaceOpacityPercent;
    private int _hoverTintPercent;
    private bool _showNoise;
    private bool _enableHoverEffect;
    private bool _pointerInside;
    private bool _focusInside;

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonAcrylicPanel"/> class.
    /// </summary>
    public KryptonAcrylicPanel()
    {
        AccessibleRole = AccessibleRole.Pane;
        _tintColor = Color.Empty;
        _tintPercent = DefaultTintPercent;
        _surfaceOpacityPercent = DefaultSurfaceOpacityPercent;
        _hoverTintPercent = DefaultHoverTintPercent;
        _showNoise = true;
        _hover = new AcrylicHoverController();
        _timer = new System.Windows.Forms.Timer
        {
            Interval = 16,
            Enabled = false
        };
        _timer.Tick += OnHoverTick;
    }

    /// <summary>
    /// Gets or sets the tint. <see cref="Color.Empty"/> derives a light or dark neutral from the palette surface.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Simulated Acrylic tint. Empty derives a neutral tint from the palette. This does not change a window backdrop.")]
    [KryptonDefaultColor]
    public Color TintColor
    {
        get => _tintColor;
        set
        {
            if (_tintColor == value)
            {
                return;
            }

            _tintColor = value;
            Invalidate();
        }
    }

    private bool ShouldSerializeTintColor() => _tintColor != Color.Empty;

    private void ResetTintColor() => TintColor = Color.Empty;

    /// <summary>
    /// Gets or sets how far the tint moves the palette surface, from 0 to 100.
    /// This is not a window-backdrop opacity and it is not a blur radius.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is outside 0 to 100.</exception>
    [Category(@"Visuals")]
    [Description(@"Tint strength from 0 to 100. Mixes the palette surface toward TintColor. Not a blur radius.")]
    [DefaultValue(DefaultTintPercent)]
    public int TintPercent
    {
        get => _tintPercent;
        set
        {
            _tintPercent = CheckPercent(value, nameof(value));
            if (!_enableHoverEffect || !_hover.IsHovered)
            {
                _hover.RestPercent = _tintPercent;
            }

            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the alpha of the simulated fill, from 0 to 100.
    /// The panel still paints its own pixels. It does not rely on <see cref="Control.BackColor"/> being transparent.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is outside 0 to 100.</exception>
    [Category(@"Visuals")]
    [Description(@"Alpha of the simulated fill, from 0 to 100. This is not desktop Acrylic blur.")]
    [DefaultValue(DefaultSurfaceOpacityPercent)]
    public int SurfaceOpacityPercent
    {
        get => _surfaceOpacityPercent;
        set
        {
            _surfaceOpacityPercent = CheckPercent(value, nameof(value));
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the tint percent used while the pointer or keyboard focus is inside the panel.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is outside 0 to 100.</exception>
    [Category(@"Visuals")]
    [Description(@"Tint percent used while hovered or focused, from 0 to 100.")]
    [DefaultValue(DefaultHoverTintPercent)]
    public int HoverTintPercent
    {
        get => _hoverTintPercent;
        set
        {
            _hoverTintPercent = CheckPercent(value, nameof(value));
            _hover.HoverPercent = _hoverTintPercent;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether a faint grain tile is painted over the tint.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Paints a faint grain tile over the simulated tint.")]
    [DefaultValue(true)]
    public bool ShowNoise
    {
        get => _showNoise;
        set
        {
            if (_showNoise == value)
            {
                return;
            }

            _showNoise = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether pointer, keyboard focus, and press states animate the tint.
    /// The animation timer belongs to this control and runs only while the tint is changing.
    /// </summary>
    [Category(@"Behavior")]
    [Description(@"Animates the tint while the pointer or keyboard focus is inside the panel.")]
    [DefaultValue(false)]
    public bool EnableHoverEffect
    {
        get => _enableHoverEffect;
        set
        {
            if (_enableHoverEffect == value)
            {
                return;
            }

            _enableHoverEffect = value;
            _hover.EffectEnabled = value;
            _hover.RestPercent = _tintPercent;
            _hover.HoverPercent = _hoverTintPercent;
            SyncHoverTarget();
        }
    }

    /// <summary>
    /// Releases the hover timer.
    /// </summary>
    /// <param name="disposing"><see langword="true"/> to release managed resources.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer.Tick -= OnHoverTick;
            _timer.Dispose();
        }

        base.Dispose(disposing);
    }

    /// <summary>
    /// Paints the palette panel, then the simulated tint and optional grain.
    /// </summary>
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (e == null || e.Graphics == null || ClientRectangle.Width <= 0 || ClientRectangle.Height <= 0)
        {
            return;
        }

        Color surface = StateCommon.GetBackColor1(Enabled ? PaletteState.Normal : PaletteState.Disabled);
        if (surface.IsEmpty)
        {
            surface = SystemColors.Control;
        }

        int tintPercent = _enableHoverEffect ? _hover.CurrentPercent : _tintPercent;
        Color fill = AcrylicSurfaceMath.Blend(surface, _tintColor, tintPercent, _surfaceOpacityPercent);
        using (var brush = new SolidBrush(fill))
        {
            e.Graphics.FillRectangle(brush, ClientRectangle);
        }

        if (_showNoise)
        {
            AcrylicNoise.Draw(e.Graphics, ClientRectangle);
        }

        Color edge = Color.FromArgb(96, fill.R, fill.G, fill.B);
        using (var pen = new Pen(edge))
        {
            e.Graphics.DrawRectangle(pen, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
        }
    }

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        _hover.SetDisabled(!Enabled);
        SyncHoverTarget();
        base.OnEnabledChanged(e);
    }

    /// <inheritdoc />
    protected override void OnMouseEnter(EventArgs e)
    {
        _pointerInside = true;
        SyncHoverTarget();
        base.OnMouseEnter(e);
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        _pointerInside = false;
        _hover.Release();
        SyncHoverTarget();
        base.OnMouseLeave(e);
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _hover.Press();
            SyncHoverTarget();
        }

        base.OnMouseDown(e);
    }

    /// <inheritdoc />
    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _hover.Release();
            SyncHoverTarget();
        }

        base.OnMouseUp(e);
    }

    /// <inheritdoc />
    protected override void OnGotFocus(EventArgs e)
    {
        _focusInside = true;
        SyncHoverTarget();
        base.OnGotFocus(e);
    }

    /// <inheritdoc />
    protected override void OnLostFocus(EventArgs e)
    {
        _focusInside = false;
        SyncHoverTarget();
        base.OnLostFocus(e);
    }

    private void SyncHoverTarget()
    {
        if (DesignMode || !_enableHoverEffect)
        {
            _timer.Enabled = false;
            _hover.EffectEnabled = _enableHoverEffect && !DesignMode;
            Invalidate();
            return;
        }

        if (_pointerInside || _focusInside)
        {
            _hover.Enter();
        }
        else
        {
            _hover.Leave();
        }

        _timer.Enabled = true;
        if (!_hover.Tick())
        {
            _timer.Enabled = _hover.CurrentPercent != _hover.TargetPercent;
        }

        Invalidate();
    }

    private void OnHoverTick(object? sender, EventArgs e)
    {
        if (DesignMode || !_enableHoverEffect || !Enabled)
        {
            _timer.Enabled = false;
            return;
        }

        bool more = _hover.Tick();
        Invalidate();
        if (!more)
        {
            _timer.Enabled = false;
        }
    }

    private static int CheckPercent(int value, string name)
    {
        if (value < 0 || value > 100)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(name, value, "Percent must be between 0 and 100.");
        }

        return value;
    }
}
