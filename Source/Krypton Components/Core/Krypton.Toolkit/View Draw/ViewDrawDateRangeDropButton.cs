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
/// Drop-down button drawn by <see cref="KryptonDateRangePicker"/>.
/// </summary>
internal sealed class ViewDrawDateRangeDropButton : ViewDrawButton
{
    private readonly KryptonDateRangePicker _picker;
    private readonly ButtonController _controller;

    /// <summary>
    /// Initializes a new instance of the <see cref="ViewDrawDateRangeDropButton"/> class.
    /// </summary>
    /// <param name="picker">Owning picker.</param>
    /// <param name="palette">Button palette.</param>
    /// <param name="paletteMetric">Button metrics.</param>
    /// <param name="needPaint">Paint callback.</param>
    public ViewDrawDateRangeDropButton(KryptonDateRangePicker picker,
        IPaletteTriple palette,
        IPaletteMetric paletteMetric,
        NeedPaintHandler needPaint)
        : base(palette, palette, palette, palette, paletteMetric, EmptyContent.Instance, VisualOrientation.Top, false)
    {
        _picker = picker;
        _controller = new ButtonController(this, needPaint)
        {
            BecomesFixed = true,
            Repeat = false,
            ClickOnDown = true
        };
        _controller.Click += OnButtonClick;
        MouseController = _controller;
    }

    /// <summary>Occurs when the button is clicked.</summary>
    public event EventHandler? Click;

    /// <summary>Clears the fixed pressed appearance.</summary>
    public void RemoveFixed() => _controller.RemoveFixed();

    /// <inheritdoc />
    public override Size GetPreferredSize(ViewLayoutContext context) =>
        new Size(SystemInformation.VerticalScrollBarWidth - 2, 0);

    /// <inheritdoc />
    public override void Layout([DisallowNull] ViewLayoutContext context)
    {
        if (context == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(context));
        }

        Rectangle before = context.DisplayRectangle;
        context.DisplayRectangle = before.Height > 2
            ? before with { Y = before.Y + 1, Height = before.Height - 2 }
            : before;
        base.Layout(context);
        context.DisplayRectangle = before;
        ClientRectangle = before;
    }

    /// <inheritdoc />
    public override void RenderAfter([DisallowNull] RenderContext context)
    {
        if (context.Renderer is null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(context.Renderer));
        }

        context.Renderer.RenderGlyph.DrawInputControlDropDownGlyph(context, ClientRectangle, CurrentPalette.PaletteContent!, State);
    }

    /// <inheritdoc />
    protected override void CheckPaletteState(ViewContext context)
    {
        PaletteState state = ElementState;
        if (_picker.IsDropped)
        {
            state = PaletteState.Pressed;
        }
        else if (ElementState is PaletteState.Normal or PaletteState.CheckedNormal)
        {
            state = _picker.IsActive ? PaletteState.CheckedNormal : PaletteState.Normal;
        }

        ElementState = state;
        foreach (ViewBase child in this)
        {
            child.ElementState = state;
        }
    }

    private void OnButtonClick(object? sender, MouseEventArgs e) => Click?.Invoke(this, e);

    private sealed class EmptyContent : IContentValues
    {
        public static readonly EmptyContent Instance = new EmptyContent();

        public Image? GetImage(PaletteState state) => null;
        public Color GetImageTransparentColor(PaletteState state) => Color.Empty;
        public string GetShortText() => string.Empty;
        public string GetLongText() => string.Empty;
        public Image? GetOverlayImage(PaletteState state) => null;
        public Color GetOverlayImageTransparentColor(PaletteState state) => Color.Empty;
        public OverlayImagePosition GetOverlayImagePosition(PaletteState state) => OverlayImagePosition.TopRight;
        public OverlayImageScaleMode GetOverlayImageScaleMode(PaletteState state) => OverlayImageScaleMode.None;
        public float GetOverlayImageScaleFactor(PaletteState state) => 0.5f;
        public Size GetOverlayImageFixedSize(PaletteState state) => new Size(16, 16);
    }
}
