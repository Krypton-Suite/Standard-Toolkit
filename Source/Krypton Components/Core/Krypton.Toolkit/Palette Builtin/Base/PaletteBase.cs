#region BSD License
/*
 * Original BSD 3-Clause License (https://github.com/ComponentFactory/Krypton/blob/master/LICENSE)
 *  © Component Factory Pty Ltd, 2006 - 2016, (Version 4.5.0.0) All rights reserved.
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac & Ahmed Abdelhameed, tobitege et al. 2017 - 2027. All rights reserved.
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Provides base class implementation for palettes.
/// </summary>
[ToolboxItem(false)]
public abstract class PaletteBase : Component
{
    #region Instance Fields

    /// <summary>
    /// Direct indexed access to the palette's backing color array.
    /// </summary>
    protected abstract Color[] SchemeColors { get; }
    
    internal Color[] GetSchemeColors() => SchemeColors;

    private Padding? _inputControlPadding;
    
    private PaletteDragFeedback _dragFeedback;
    
    private Image[] _toolBarImages;

    private readonly bool _systemEventsUserPreferenceSubscribed;

    private readonly Font _defaultFontStyle = new Font("Segoe UI", 9f, FontStyle.Regular);

    #region Font Stuff

    private Font _baseFont; // = _defaultFontStyle;
    public Font? BoldFont;
    public Font? ItalicFont;
    public Font? Header1ShortFont;
    public Font? Header2ShortFont;
    public Font? Header1LongFont;
    public Font? Header2LongFont;
    public Font? SuperToolFont;
    public Font? HeaderFormFont;
    public Font? ButtonFont;
    public Font? ButtonFontNavigatorStack;
    public Font? ButtonFontNavigatorMini;
    public Font? TabFontNormal;
    public Font? TabFontSelected;
    public Font? RibbonTabFont;
    public Font? GridFont;
    public Font? CalendarFont;
    public Font? CalendarBoldFont;
    public Font? RibbonTabContextFont;
    public Font? MenuStripFont;
    public Font? ToolStripFont;
    public Font? StatusStripFont;

    #endregion

    #endregion Instance Fields

    #region Events
    /// <summary>
    /// Occurs when a palette change requires a repaint for a Krypton component or control.<br/>
    /// Note: Only for components or controls to subscribe to.
    /// </summary>
    internal event EventHandler<PaletteLayoutEventArgs>? PalettePaintInternal;
    
    /// <summary>
    /// Occurs when a palette change requires a repaint.
    /// </summary>
    public event EventHandler<PaletteLayoutEventArgs>? PalettePaint;

    /// <summary>
    /// Occurs when the UseThemeFormChromeBorderWidth setting changes.
    /// </summary>
    public event EventHandler? UseThemeFormChromeBorderWidthChanged;

    /// <summary>
    /// Occurs when the BasePalette/BasePaletteMode setting changes.
    /// </summary>
    public event EventHandler? BasePaletteChanged;

    /// <summary>
    /// Occurs when the BaseRenderer/BaseRendererMode setting changes.
    /// </summary>
    public event EventHandler? BaseRendererChanged;

    /// <summary>
    /// Occurs when a button spec change occurs.
    /// </summary>
    public event EventHandler? ButtonSpecChanged;

    /// <summary>
    /// Occurs when a single scheme color is changed.
    /// </summary>
    public event EventHandler<SchemeColorChangedEventArgs>? SchemeColorChanged;

    /// <summary>
    /// Occurs when a single scheme extra color is changed.
    /// </summary>
    public event EventHandler<SchemeExtraColorChangedEventArgs>? SchemeExtraColorChanged;
    #endregion

    #region Identity

    /// <summary>Initializes a new instance of the <see cref="PaletteBase" /> class.</summary>
    protected PaletteBase()
        : this(attachUserPreferenceChanged: true)
    {
    }

    /// <summary>
    /// Initializes palette identity; optionally skips <see cref="SystemEvents.UserPreferenceChanged"/> so
    /// <see cref="PaletteRedirect"/> (often never disposed) is not rooted by a static event (#3385).
    /// </summary>
    /// <param name="attachUserPreferenceChanged">When <see langword="true"/>, subscribes to user preference changes.</param>
    protected PaletteBase(bool attachUserPreferenceChanged)
    {
        _systemEventsUserPreferenceSubscribed = attachUserPreferenceChanged;
        if (attachUserPreferenceChanged)
        {
            // We need to notice when system color settings change
            SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
        }

        // Inherit means we need to calculate the value next time it is requested
        _dragFeedback = PaletteDragFeedback.Inherit;

        BaseFont = _defaultFontStyle;
        ThemeName = @"PaletteBase"; // DisallowNull !
    }

    #endregion

    #region UseThemeFormChromeBorderWidth
    private InheritBool _allowFormChrome = InheritBool.True;

    /// <summary>
    /// Gets or sets a value indicating if KryptonForm instances should UseThemeFormChromeBorderWidth.
    /// </summary>
    /// <returns>InheritBool value.</returns>
    [KryptonPersist(false)]
    [Category(@"Visuals")]
    [Description(@"Should KryptonForm instances UseThemeFormChromeBorderWidth.")]
    [DefaultValue(InheritBool.Inherit)]
    public virtual InheritBool UseThemeFormChromeBorderWidth
    {
        get => _allowFormChrome;

        set
        {
            if (_allowFormChrome != value)
            {
                _allowFormChrome = value;
                OnUseThemeFormChromeBorderWidthChanged(this, EventArgs.Empty);
            }
        }
    }
    private void ResetUseThemeFormChromeBorderWidth() => UseThemeFormChromeBorderWidth = InheritBool.True;
    private bool ShouldSerializeUseThemeFormChromeBorderWidth() => UseThemeFormChromeBorderWidth != InheritBool.True;
    #endregion

    #region RippleEffect
    private bool _rippleEffect;

    /// <summary>
    /// Gets or sets whether the Material renderer ripple overlay is enabled.
    /// </summary>
    [KryptonPersist(false)]
    [Category(@"Visuals")]
    [Description(@"Enable touch/click ripple overlay for Material renderer.")]
    [DefaultValue(false)]
    public virtual bool RippleEffect
    {
        get => _rippleEffect;

        set
        {
            if (_rippleEffect != value)
            {
                _rippleEffect = value;
                OnPalettePaint(this, new PaletteLayoutEventArgs(true, false));
            }
        }
    }
    private void ResetRippleEffect() => RippleEffect = false;
    private bool ShouldSerializeRippleEffect() => RippleEffect != false;
    #endregion
    #region Renderer
    /// <summary>
    /// Gets the renderer to use for this palette.
    /// </summary>
    /// <returns>Renderer to use for drawing palette settings.</returns>
    public abstract IRenderer GetRenderer();
    #endregion

    #region Back
    /// <summary>
    /// Gets a value indicating if background should be drawn.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>InheritBool value.</returns>
    public abstract InheritBool GetBackDraw(PaletteBackStyle style, PaletteState state);

    /// <summary>
    /// Gets the graphics drawing hint for the background.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>PaletteGraphicsHint value.</returns>
    public abstract PaletteGraphicsHint GetBackGraphicsHint(PaletteBackStyle style, PaletteState state);

    /// <summary>
    /// Gets the first background color.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetBackColor1(PaletteBackStyle style, PaletteState state);

    /// <summary>
    /// Gets the second back color.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetBackColor2(PaletteBackStyle style, PaletteState state);

    /// <summary>
    /// Gets the color background drawing style.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color drawing style.</returns>
    public abstract PaletteColorStyle GetBackColorStyle(PaletteBackStyle style, PaletteState state);

    /// <summary>
    /// Gets the color alignment.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color alignment style.</returns>
    public abstract PaletteRectangleAlign GetBackColorAlign(PaletteBackStyle style, PaletteState state);

    /// <summary>
    /// Gets the color background angle.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Angle used for color drawing.</returns>
    public abstract float GetBackColorAngle(PaletteBackStyle style, PaletteState state);

    /// <summary>
    /// Gets a background image.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image instance.</returns>
    public abstract Image? GetBackImage(PaletteBackStyle style, PaletteState state);

    /// <summary>
    /// Gets the background image style.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image style value.</returns>
    public abstract PaletteImageStyle GetBackImageStyle(PaletteBackStyle style, PaletteState state);

    /// <summary>
    /// Gets the image alignment.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image alignment style.</returns>
    public abstract PaletteRectangleAlign GetBackImageAlign(PaletteBackStyle style, PaletteState state);
    #endregion

    #region Border
    /// <summary>
    /// Gets a value indicating if border should be drawn.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>InheritBool value.</returns>
    public abstract InheritBool GetBorderDraw(PaletteBorderStyle style, PaletteState state);

    /// <summary>
    /// Gets a value indicating which borders to draw.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>PaletteDrawBorders value.</returns>
    public abstract PaletteDrawBorders GetBorderDrawBorders(PaletteBorderStyle style, PaletteState state);

    /// <summary>
    /// Gets the graphics drawing hint for the border.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>PaletteGraphicsHint value.</returns>
    public abstract PaletteGraphicsHint GetBorderGraphicsHint(PaletteBorderStyle style, PaletteState state);

    /// <summary>
    /// Gets the first border color.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetBorderColor1(PaletteBorderStyle style, PaletteState state);

    /// <summary>
    /// Gets the second border color.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetBorderColor2(PaletteBorderStyle style, PaletteState state);

    /// <summary>
    /// Gets the color border drawing style.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color drawing style.</returns>
    public abstract PaletteColorStyle GetBorderColorStyle(PaletteBorderStyle style, PaletteState state);

    /// <summary>
    /// Gets the color border alignment.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color alignment style.</returns>
    public abstract PaletteRectangleAlign GetBorderColorAlign(PaletteBorderStyle style, PaletteState state);

    /// <summary>
    /// Gets the color border angle.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Angle used for color drawing.</returns>
    public abstract float GetBorderColorAngle(PaletteBorderStyle style, PaletteState state);

    /// <summary>
    /// Gets the border width.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Integer width.</returns>
    public abstract int GetBorderWidth(PaletteBorderStyle style, PaletteState state);

    /// <summary>
    /// Gets the border corner rounding.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Float rounding.</returns>
    public abstract float GetBorderRounding(PaletteBorderStyle style, PaletteState state);

    /// <summary>
    /// Gets the border corner rounding for each corner.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Per-corner rounding radii.</returns>
    public virtual PaletteCornerRounding GetBorderCornerRounding(PaletteBorderStyle style, PaletteState state) =>
        PaletteCornerRounding.Uniform(GetBorderRounding(style, state));

    /// <summary>
    /// Gets a border image.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image instance.</returns>
    public abstract Image? GetBorderImage(PaletteBorderStyle style, PaletteState state);

    /// <summary>
    /// Gets the border image style.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image style value.</returns>
    public abstract PaletteImageStyle GetBorderImageStyle(PaletteBorderStyle style, PaletteState state);

    /// <summary>
    /// Gets the image border alignment.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image alignment style.</returns>
    public abstract PaletteRectangleAlign GetBorderImageAlign(PaletteBorderStyle style, PaletteState state);
    #endregion

    #region Content
    /// <summary>
    /// Gets a value indicating if content should be drawn.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>InheritBool value.</returns>
    public abstract InheritBool GetContentDraw(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets a value indicating if content should be drawn with focus indication.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>InheritBool value.</returns>
    public abstract InheritBool GetContentDrawFocus(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the horizontal relative alignment of the image.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>RelativeAlignment value.</returns>
    public abstract PaletteRelativeAlign GetContentImageH(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the vertical relative alignment of the image.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>RelativeAlignment value.</returns>
    public abstract PaletteRelativeAlign GetContentImageV(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the effect applied to drawing of the image.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>PaletteImageEffect value.</returns>
    public abstract PaletteImageEffect GetContentImageEffect(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the image color to remap into another color.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetContentImageColorMap(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the color to use in place of the image map color.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetContentImageColorTo(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the image color that should be transparent.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetContentImageColorTransparent(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the font for the short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Font value.</returns>
    public abstract Font? GetContentShortTextFont(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the font for the short text by generating a new font instance.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Font value.</returns>
    public abstract Font? GetContentShortTextNewFont(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the rendering hint for the short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>PaletteTextHint value.</returns>
    public abstract PaletteTextHint GetContentShortTextHint(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the prefix drawing setting for short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>PaletteTextPrefix value.</returns>
    public abstract PaletteTextHotkeyPrefix GetContentShortTextPrefix(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the flag indicating if multiline text is allowed for short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>InheritBool value.</returns>
    public abstract InheritBool GetContentShortTextMultiLine(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the text trimming to use for short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>PaletteTextTrim value.</returns>
    public abstract PaletteTextTrim GetContentShortTextTrim(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the horizontal relative alignment of the short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>RelativeAlignment value.</returns>
    public abstract PaletteRelativeAlign GetContentShortTextH(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the vertical relative alignment of the short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>RelativeAlignment value.</returns>
    public abstract PaletteRelativeAlign GetContentShortTextV(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the horizontal relative alignment of multiline short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>RelativeAlignment value.</returns>
    public abstract PaletteRelativeAlign GetContentShortTextMultiLineH(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the first back color for the short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetContentShortTextColor1(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the second back color for the short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetContentShortTextColor2(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the color drawing style for the short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color drawing style.</returns>
    public abstract PaletteColorStyle GetContentShortTextColorStyle(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the color alignment for the short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color alignment style.</returns>
    public abstract PaletteRectangleAlign GetContentShortTextColorAlign(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the color background angle for the short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Angle used for color drawing.</returns>
    public abstract float GetContentShortTextColorAngle(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets a background image for the short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image instance.</returns>
    public abstract Image? GetContentShortTextImage(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the background image style.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image style value.</returns>
    public abstract PaletteImageStyle GetContentShortTextImageStyle(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the image alignment for the short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image alignment style.</returns>
    public abstract PaletteRectangleAlign GetContentShortTextImageAlign(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the font for the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Font value.</returns>
    public abstract Font? GetContentLongTextFont(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the font for the long text by generating a new font instance.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Font value.</returns>
    public abstract Font? GetContentLongTextNewFont(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the rendering hint for the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>PaletteTextHint value.</returns>
    public abstract PaletteTextHint GetContentLongTextHint(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the prefix drawing setting for long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>PaletteTextPrefix value.</returns>
    public abstract PaletteTextHotkeyPrefix GetContentLongTextPrefix(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the flag indicating if multiline text is allowed for long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>InheritBool value.</returns>
    public abstract InheritBool GetContentLongTextMultiLine(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the text trimming to use for long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>PaletteTextTrim value.</returns>
    public abstract PaletteTextTrim GetContentLongTextTrim(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the horizontal relative alignment of the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>RelativeAlignment value.</returns>
    public abstract PaletteRelativeAlign GetContentLongTextH(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the vertical relative alignment of the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>RelativeAlignment value.</returns>
    public abstract PaletteRelativeAlign GetContentLongTextV(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the horizontal relative alignment of multiline long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>RelativeAlignment value.</returns>
    public abstract PaletteRelativeAlign GetContentLongTextMultiLineH(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the first back color for the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetContentLongTextColor1(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the second back color for the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetContentLongTextColor2(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the color drawing style for the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color drawing style.</returns>
    public abstract PaletteColorStyle GetContentLongTextColorStyle(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the color alignment for the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color alignment style.</returns>
    public abstract PaletteRectangleAlign GetContentLongTextColorAlign(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the color background angle for the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Angle used for color drawing.</returns>
    public abstract float GetContentLongTextColorAngle(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets a background image for the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image instance.</returns>
    public abstract Image? GetContentLongTextImage(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the background image style for the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image style value.</returns>
    public abstract PaletteImageStyle GetContentLongTextImageStyle(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the image alignment for the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image alignment style.</returns>
    public abstract PaletteRectangleAlign GetContentLongTextImageAlign(PaletteContentStyle style, PaletteState state);

    /// <summary>
    /// Gets the padding between the border and content drawing.
    /// </summary>
    /// <param name="owningForm"></param>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Padding value.</returns>
    public abstract Padding GetBorderContentPadding(KryptonForm? owningForm, PaletteContentStyle style,
        PaletteState state);

    /// <summary>
    /// Gets the padding between adjacent content items.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Integer value.</returns>
    public abstract int GetContentAdjacentGap(PaletteContentStyle style, PaletteState state);
    #endregion

    #region Metric

    /// <summary>
    /// Gets an integer metric value.
    /// </summary>
    /// <param name="owningForm"></param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <param name="metric">Requested metric.</param>
    /// <returns>Integer value.</returns>
    public abstract int GetMetricInt(KryptonForm? owningForm, PaletteState state, PaletteMetricInt metric);

    /// <summary>
    /// Gets a boolean metric value.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <param name="metric">Requested metric.</param>
    /// <returns>InheritBool value.</returns>
    public abstract InheritBool GetMetricBool(PaletteState state, PaletteMetricBool metric);

    /// <summary>
    /// Gets a padding metric value.
    /// </summary>
    /// <param name="owningForm"></param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <param name="metric">Requested metric.</param>
    /// <returns>Padding value.</returns>
    public abstract Padding GetMetricPadding(KryptonForm? owningForm, PaletteState state, PaletteMetricPadding metric);

    #endregion

    #region Images

    /// <summary>
    /// Gets a tree view image appropriate for the provided state.
    /// </summary>
    /// <param name="expanded">Is the node expanded</param>
    /// <returns>Appropriate image for drawing; otherwise null.</returns>
    public abstract Image? GetTreeViewImage(bool expanded);

    /// <summary>
    /// Gets a property grid toolbar image.
    /// </summary>
    /// <param name="image">Which toolbar image is required.</param>
    /// <returns>Appropriate image for drawing; otherwise null to use the stock WinForms image.</returns>
    // TODO: PropertyGrid toolbar artwork — builtin implementations should return theme 16×16 images when available.
    public abstract Image? GetPropertyGridImage(PropertyGridToolImage image);

    /// <summary>
    /// Resolves the shared builtin property grid toolbar image from
    /// <see cref="ResourceFiles.PropertyGrid.PropertyGridImageResources"/>.
    /// </summary>
    /// <param name="image">Which toolbar image is required.</param>
    /// <returns>
    /// The theme resource image when present; otherwise <see langword="null"/> so the control
    /// can fall back to <see cref="KryptonManager.Images"/> then stock WinForms.
    /// </returns>
    // TODO: PropertyGrid toolbar artwork — once PropertyGridImageResources has images, dark/light
    // family bases may still override GetPropertyGridImage with family-specific art.
    protected static Image? GetBuiltinPropertyGridImage(PropertyGridToolImage image)
    {
        switch (image)
        {
            case PropertyGridToolImage.Alphabetical:
                return PropertyGridImageResources.Alphabetical;
            case PropertyGridToolImage.Categorized:
                return PropertyGridImageResources.Categorized;
            case PropertyGridToolImage.PropertyPages:
                return PropertyGridImageResources.PropertyPages;
            case PropertyGridToolImage.Events:
                return PropertyGridImageResources.Events;
            default:
                return null;
        }
    }

    /// <summary>
    /// Gets a sizing grip image appropriate for the provided orientation.
    /// </summary>
    /// <param name="isRtl">If Yes, request an RTL-oriented image; otherwise LTR.</param>
    /// <returns>Appropriate image for drawing; otherwise null.</returns>
    public abstract Image? GetSizeGripImage(RightToLeft isRtl);

    /// <summary>
    /// Gets a check box image appropriate for the provided state.
    /// </summary>
    /// <param name="enabled">Is the check box enabled.</param>
    /// <param name="checkState">Is the check box checked/unchecked/indeterminate.</param>
    /// <param name="tracking">Is the check box being hot tracked.</param>
    /// <param name="pressed">Is the check box being pressed.</param>
    /// <returns>Appropriate image for drawing; otherwise null.</returns>
    public abstract Image? GetCheckBoxImage(bool enabled, CheckState checkState, bool tracking, bool pressed);

    /// <summary>
    /// Gets a check box image appropriate for the provided state.
    /// </summary>
    /// <param name="enabled">Is the radio button enabled.</param>
    /// <param name="checkState">Is the radio button checked.</param>
    /// <param name="tracking">Is the radio button being hot tracked.</param>
    /// <param name="pressed">Is the radio button being pressed.</param>
    /// <returns>Appropriate image for drawing; otherwise null.</returns>
    public abstract Image? GetRadioButtonImage(bool enabled, bool checkState, bool tracking, bool pressed);

    /// <summary>
    /// Gets a checked image appropriate for a context menu item.
    /// </summary>
    /// <returns>Appropriate image for drawing; otherwise null.</returns>
    public abstract Image? GetContextMenuCheckedImage();

    /// <summary>
    /// Gets a indeterminate image appropriate for a context menu item.
    /// </summary>
    /// <returns>Appropriate image for drawing; otherwise null.</returns>
    public abstract Image? GetContextMenuIndeterminateImage();

    /// <summary>
    /// Gets an image indicating a sub-menu on a context menu item.
    /// </summary>
    /// <returns>Appropriate image for drawing; otherwise null.</returns>
    public abstract Image? GetContextMenuSubMenuImage();

    /// <summary>
    /// Gets a check box image appropriate for the provided state.
    /// </summary>
    /// <param name="button">Enum of the button to fetch.</param>
    /// <param name="state">State of the button to fetch.</param>
    /// <returns>Appropriate image for drawing; otherwise null.</returns>
    public abstract Image? GetGalleryButtonImage(PaletteRibbonGalleryButton button, PaletteState state);
    #endregion

    #region ButtonSpec

    /// <summary>
    /// Gets the icon to display for the button.
    /// </summary>
    /// <param name="style">Style of button spec.</param>
    /// <returns>Icon value.</returns>
    public virtual Icon? GetButtonSpecIcon(PaletteButtonSpecStyle style)
    {
        switch (style)
        {
            case PaletteButtonSpecStyle.Generic:
            case PaletteButtonSpecStyle.Close:
            case PaletteButtonSpecStyle.Context:
            case PaletteButtonSpecStyle.Next:
            case PaletteButtonSpecStyle.Previous:
            case PaletteButtonSpecStyle.ArrowLeft:
            case PaletteButtonSpecStyle.ArrowRight:
            case PaletteButtonSpecStyle.ArrowUp:
            case PaletteButtonSpecStyle.ArrowDown:
            case PaletteButtonSpecStyle.DropDown:
            case PaletteButtonSpecStyle.PinVertical:
            case PaletteButtonSpecStyle.PinHorizontal:
            case PaletteButtonSpecStyle.FormClose:
            case PaletteButtonSpecStyle.FormMin:
            case PaletteButtonSpecStyle.FormMax:
            case PaletteButtonSpecStyle.FormRestore:
            case PaletteButtonSpecStyle.FormHelp:
            case PaletteButtonSpecStyle.PendantClose:
            case PaletteButtonSpecStyle.PendantMin:
            case PaletteButtonSpecStyle.PendantRestore:
            case PaletteButtonSpecStyle.WorkspaceMaximize:
            case PaletteButtonSpecStyle.WorkspaceRestore:
            case PaletteButtonSpecStyle.RibbonMinimize:
            case PaletteButtonSpecStyle.RibbonExpand:
                return null;
            case PaletteButtonSpecStyle.New:
            case PaletteButtonSpecStyle.Open:
            case PaletteButtonSpecStyle.SaveAll:
            case PaletteButtonSpecStyle.SaveAs:
            case PaletteButtonSpecStyle.Save:
            case PaletteButtonSpecStyle.Cut:
            case PaletteButtonSpecStyle.Copy:
            case PaletteButtonSpecStyle.Paste:
            case PaletteButtonSpecStyle.Undo:
            case PaletteButtonSpecStyle.Redo:
            case PaletteButtonSpecStyle.PageSetup:
            case PaletteButtonSpecStyle.PrintPreview:
            case PaletteButtonSpecStyle.Print:
            case PaletteButtonSpecStyle.QuickPrint:
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(style.ToString());
        }
    }

    /// <summary>
    /// Gets the image to display for the button.
    /// </summary>
    /// <param name="style">Style of button spec.</param>
    /// <param name="state">State for which image is required.</param>
    /// <returns>Image value.</returns>
    public abstract Image? GetButtonSpecImage(PaletteButtonSpecStyle style, PaletteState state);

    /// <summary>
    /// Gets the image transparent color.
    /// </summary>
    /// <param name="style">Style of button spec.</param>
    /// <returns>Color value.</returns>
    public virtual Color GetButtonSpecImageTransparentColor(PaletteButtonSpecStyle style)
    {
        switch (style)
        {
            case PaletteButtonSpecStyle.Generic:
                return SharedStaticVariables.EMPTY_COLOR;
            case PaletteButtonSpecStyle.Close:
            case PaletteButtonSpecStyle.Context:
            case PaletteButtonSpecStyle.Next:
            case PaletteButtonSpecStyle.Previous:
            case PaletteButtonSpecStyle.ArrowLeft:
            case PaletteButtonSpecStyle.ArrowRight:
            case PaletteButtonSpecStyle.ArrowUp:
            case PaletteButtonSpecStyle.ArrowDown:
            case PaletteButtonSpecStyle.DropDown:
            case PaletteButtonSpecStyle.PinVertical:
            case PaletteButtonSpecStyle.PinHorizontal:
            case PaletteButtonSpecStyle.FormClose:
            case PaletteButtonSpecStyle.FormMin:
            case PaletteButtonSpecStyle.FormMax:
            case PaletteButtonSpecStyle.FormRestore:
            case PaletteButtonSpecStyle.FormHelp:
            case PaletteButtonSpecStyle.PendantClose:
            case PaletteButtonSpecStyle.PendantMin:
            case PaletteButtonSpecStyle.PendantRestore:
            case PaletteButtonSpecStyle.WorkspaceMaximize:
            case PaletteButtonSpecStyle.WorkspaceRestore:
            case PaletteButtonSpecStyle.RibbonMinimize:
            case PaletteButtonSpecStyle.RibbonExpand:
                return SharedStaticVariables.TRANSPARENCY_KEY_COLOR;
            case PaletteButtonSpecStyle.New:
            case PaletteButtonSpecStyle.Open:
            case PaletteButtonSpecStyle.SaveAll:
            case PaletteButtonSpecStyle.SaveAs:
            case PaletteButtonSpecStyle.Save:
            case PaletteButtonSpecStyle.Cut:
            case PaletteButtonSpecStyle.Copy:
            case PaletteButtonSpecStyle.Paste:
            case PaletteButtonSpecStyle.Undo:
            case PaletteButtonSpecStyle.Redo:
            case PaletteButtonSpecStyle.PageSetup:
            case PaletteButtonSpecStyle.PrintPreview:
            case PaletteButtonSpecStyle.Print:
            case PaletteButtonSpecStyle.QuickPrint:
                return SharedStaticVariables.EMPTY_COLOR;
            default:
                // Should never happen!
                Debug.Assert(false);
                Shared.DebugTools.NotImplemented(style.ToString());
                return SharedStaticVariables.EMPTY_COLOR;
        }
    }

    /// <summary>
    /// Gets the short text to display for the button.
    /// </summary>
    /// <param name="style">Style of button spec.</param>
    /// <returns>String value.</returns>
    public virtual string GetButtonSpecShortText(PaletteButtonSpecStyle style)
    {
        switch (style)
        {
            case PaletteButtonSpecStyle.Generic:
            case PaletteButtonSpecStyle.Close:
            case PaletteButtonSpecStyle.Context:
            case PaletteButtonSpecStyle.Next:
            case PaletteButtonSpecStyle.Previous:
            case PaletteButtonSpecStyle.ArrowLeft:
            case PaletteButtonSpecStyle.ArrowRight:
            case PaletteButtonSpecStyle.ArrowUp:
            case PaletteButtonSpecStyle.ArrowDown:
            case PaletteButtonSpecStyle.DropDown:
            case PaletteButtonSpecStyle.PinVertical:
            case PaletteButtonSpecStyle.PinHorizontal:
            case PaletteButtonSpecStyle.FormClose:
            case PaletteButtonSpecStyle.FormMin:
            case PaletteButtonSpecStyle.FormMax:
            case PaletteButtonSpecStyle.FormRestore:
            case PaletteButtonSpecStyle.FormHelp:
            case PaletteButtonSpecStyle.PendantClose:
            case PaletteButtonSpecStyle.PendantMin:
            case PaletteButtonSpecStyle.PendantRestore:
            case PaletteButtonSpecStyle.WorkspaceMaximize:
            case PaletteButtonSpecStyle.WorkspaceRestore:
            case PaletteButtonSpecStyle.RibbonMinimize:
            case PaletteButtonSpecStyle.RibbonExpand:
            case PaletteButtonSpecStyle.New:
            case PaletteButtonSpecStyle.Open:
            case PaletteButtonSpecStyle.SaveAll:
            case PaletteButtonSpecStyle.SaveAs:
            case PaletteButtonSpecStyle.Save:
            case PaletteButtonSpecStyle.Cut:
            case PaletteButtonSpecStyle.Copy:
            case PaletteButtonSpecStyle.Paste:
            case PaletteButtonSpecStyle.Undo:
            case PaletteButtonSpecStyle.Redo:
            case PaletteButtonSpecStyle.PageSetup:
            case PaletteButtonSpecStyle.PrintPreview:
            case PaletteButtonSpecStyle.Print:
            case PaletteButtonSpecStyle.QuickPrint:
                return string.Empty;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(style.ToString());
        }
    }

    /// <summary>
    /// Gets the long text to display for the button.
    /// </summary>
    /// <param name="style">Style of button spec.</param>
    /// <returns>String value.</returns>
    public virtual string GetButtonSpecLongText(PaletteButtonSpecStyle style)
    {
        switch (style)
        {
            case PaletteButtonSpecStyle.Generic:
            case PaletteButtonSpecStyle.Close:
            case PaletteButtonSpecStyle.Context:
            case PaletteButtonSpecStyle.Next:
            case PaletteButtonSpecStyle.Previous:
            case PaletteButtonSpecStyle.ArrowLeft:
            case PaletteButtonSpecStyle.ArrowRight:
            case PaletteButtonSpecStyle.ArrowUp:
            case PaletteButtonSpecStyle.ArrowDown:
            case PaletteButtonSpecStyle.DropDown:
            case PaletteButtonSpecStyle.PinVertical:
            case PaletteButtonSpecStyle.PinHorizontal:
            case PaletteButtonSpecStyle.FormClose:
            case PaletteButtonSpecStyle.FormMin:
            case PaletteButtonSpecStyle.FormMax:
            case PaletteButtonSpecStyle.FormRestore:
            case PaletteButtonSpecStyle.FormHelp:
            case PaletteButtonSpecStyle.PendantClose:
            case PaletteButtonSpecStyle.PendantMin:
            case PaletteButtonSpecStyle.PendantRestore:
            case PaletteButtonSpecStyle.WorkspaceMaximize:
            case PaletteButtonSpecStyle.WorkspaceRestore:
            case PaletteButtonSpecStyle.RibbonMinimize:
            case PaletteButtonSpecStyle.RibbonExpand:
            case PaletteButtonSpecStyle.New:
            case PaletteButtonSpecStyle.Open:
            case PaletteButtonSpecStyle.SaveAll:
            case PaletteButtonSpecStyle.SaveAs:
            case PaletteButtonSpecStyle.Save:
            case PaletteButtonSpecStyle.Cut:
            case PaletteButtonSpecStyle.Copy:
            case PaletteButtonSpecStyle.Paste:
            case PaletteButtonSpecStyle.Undo:
            case PaletteButtonSpecStyle.Redo:
            case PaletteButtonSpecStyle.PageSetup:
            case PaletteButtonSpecStyle.PrintPreview:
            case PaletteButtonSpecStyle.Print:
            case PaletteButtonSpecStyle.QuickPrint:
                return string.Empty;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(style.ToString());
        }
    }

    /// <summary>
    /// Gets the tooltip title text to display for the button.
    /// </summary>
    /// <param name="style">Style of button spec.</param>
    /// <returns>String value.</returns>
    public virtual string GetButtonSpecToolTipTitle(PaletteButtonSpecStyle style)
    {
        var controlBox = KryptonManager.Strings.ControlBoxButtonStrings;

        switch (style)
        {
            case PaletteButtonSpecStyle.Close:
            case PaletteButtonSpecStyle.PendantClose:
            case PaletteButtonSpecStyle.FormClose:
                return controlBox.Close;
            case PaletteButtonSpecStyle.Context:
                return "Select";
            case PaletteButtonSpecStyle.Next:
                return "Next";
            case PaletteButtonSpecStyle.Previous:
                return "Previous";
            case PaletteButtonSpecStyle.FormMin:
            case PaletteButtonSpecStyle.PendantMin:
            case PaletteButtonSpecStyle.RibbonMinimize:
                return controlBox.Minimize;
            case PaletteButtonSpecStyle.FormMax:
                return controlBox.Maximize;
            case PaletteButtonSpecStyle.FormRestore:
                // Maximize button toggled to restore (Windows MUI: Restore Down).
                return controlBox.Restore;
            case PaletteButtonSpecStyle.PendantRestore:
                // Minimize-side restore (Windows MUI: Restore Up), e.g. maximized MDI child.
                return controlBox.RestoreUp;
            case PaletteButtonSpecStyle.FormHelp:
                return controlBox.Help;
            case PaletteButtonSpecStyle.RibbonExpand:
                return "Expand";
            case PaletteButtonSpecStyle.PinVertical:
            case PaletteButtonSpecStyle.PinHorizontal:
            case PaletteButtonSpecStyle.Generic:
            case PaletteButtonSpecStyle.ArrowLeft:
            case PaletteButtonSpecStyle.ArrowRight:
            case PaletteButtonSpecStyle.ArrowUp:
            case PaletteButtonSpecStyle.ArrowDown:
            case PaletteButtonSpecStyle.DropDown:
            case PaletteButtonSpecStyle.New:
            case PaletteButtonSpecStyle.Open:
            case PaletteButtonSpecStyle.SaveAll:
            case PaletteButtonSpecStyle.SaveAs:
            case PaletteButtonSpecStyle.Save:
            case PaletteButtonSpecStyle.Cut:
            case PaletteButtonSpecStyle.Copy:
            case PaletteButtonSpecStyle.Paste:
            case PaletteButtonSpecStyle.Undo:
            case PaletteButtonSpecStyle.Redo:
            case PaletteButtonSpecStyle.PageSetup:
            case PaletteButtonSpecStyle.PrintPreview:
            case PaletteButtonSpecStyle.Print:
            case PaletteButtonSpecStyle.QuickPrint:
                return string.Empty;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(style.ToString());
        }
    }

    /// <summary>
    /// Gets the color to remap from the image to the container foreground.
    /// </summary>
    /// <param name="style">Style of button spec.</param>
    /// <returns>Color value.</returns>
    public virtual Color GetButtonSpecColorMap(PaletteButtonSpecStyle style)
    {
        switch (style)
        {
            case PaletteButtonSpecStyle.FormClose:
            case PaletteButtonSpecStyle.FormMin:
            case PaletteButtonSpecStyle.FormMax:
            case PaletteButtonSpecStyle.FormRestore:
            case PaletteButtonSpecStyle.FormHelp:
            case PaletteButtonSpecStyle.PendantClose:
            case PaletteButtonSpecStyle.PendantMin:
            case PaletteButtonSpecStyle.PendantRestore:
            case PaletteButtonSpecStyle.Generic:
            case PaletteButtonSpecStyle.New:
            case PaletteButtonSpecStyle.Open:
            case PaletteButtonSpecStyle.SaveAll:
            case PaletteButtonSpecStyle.SaveAs:
            case PaletteButtonSpecStyle.Save:
            case PaletteButtonSpecStyle.Cut:
            case PaletteButtonSpecStyle.Copy:
            case PaletteButtonSpecStyle.Paste:
            case PaletteButtonSpecStyle.Undo:
            case PaletteButtonSpecStyle.Redo:
            case PaletteButtonSpecStyle.PageSetup:
            case PaletteButtonSpecStyle.PrintPreview:
            case PaletteButtonSpecStyle.Print:
            case PaletteButtonSpecStyle.QuickPrint:
                return SharedStaticVariables.EMPTY_COLOR;
            case PaletteButtonSpecStyle.Close:
            case PaletteButtonSpecStyle.Context:
            case PaletteButtonSpecStyle.Next:
            case PaletteButtonSpecStyle.Previous:
            case PaletteButtonSpecStyle.ArrowLeft:
            case PaletteButtonSpecStyle.ArrowRight:
            case PaletteButtonSpecStyle.ArrowUp:
            case PaletteButtonSpecStyle.ArrowDown:
            case PaletteButtonSpecStyle.DropDown:
            case PaletteButtonSpecStyle.PinVertical:
            case PaletteButtonSpecStyle.PinHorizontal:
            case PaletteButtonSpecStyle.WorkspaceMaximize:
            case PaletteButtonSpecStyle.WorkspaceRestore:
            case PaletteButtonSpecStyle.RibbonMinimize:
            case PaletteButtonSpecStyle.RibbonExpand:
                return Color.Black;
            default:
                // Should never happen!
                Debug.Assert(false);
                Shared.DebugTools.NotImplemented(style.ToString());
                return SharedStaticVariables.EMPTY_COLOR;
        }
    }

    /// <summary>
    /// Gets the color to remap to transparent.
    /// </summary>
    /// <param name="style">Style of button spec.</param>
    /// <returns>Color value.</returns>
    public virtual Color GetButtonSpecColorTransparent(PaletteButtonSpecStyle style)
    {
        switch (style)
        {
            case PaletteButtonSpecStyle.Generic:
            case PaletteButtonSpecStyle.New:
            case PaletteButtonSpecStyle.Open:
            case PaletteButtonSpecStyle.SaveAll:
            case PaletteButtonSpecStyle.SaveAs:
            case PaletteButtonSpecStyle.Save:
            case PaletteButtonSpecStyle.Cut:
            case PaletteButtonSpecStyle.Copy:
            case PaletteButtonSpecStyle.Paste:
            case PaletteButtonSpecStyle.Undo:
            case PaletteButtonSpecStyle.Redo:
            case PaletteButtonSpecStyle.PageSetup:
            case PaletteButtonSpecStyle.PrintPreview:
            case PaletteButtonSpecStyle.Print:
            case PaletteButtonSpecStyle.QuickPrint:
                return SharedStaticVariables.EMPTY_COLOR;
            case PaletteButtonSpecStyle.Close:
            case PaletteButtonSpecStyle.Context:
            case PaletteButtonSpecStyle.Next:
            case PaletteButtonSpecStyle.Previous:
            case PaletteButtonSpecStyle.ArrowLeft:
            case PaletteButtonSpecStyle.ArrowRight:
            case PaletteButtonSpecStyle.ArrowUp:
            case PaletteButtonSpecStyle.ArrowDown:
            case PaletteButtonSpecStyle.DropDown:
            case PaletteButtonSpecStyle.PinVertical:
            case PaletteButtonSpecStyle.PinHorizontal:
            case PaletteButtonSpecStyle.FormClose:
            case PaletteButtonSpecStyle.FormMin:
            case PaletteButtonSpecStyle.FormMax:
            case PaletteButtonSpecStyle.FormRestore:
            case PaletteButtonSpecStyle.FormHelp:
            case PaletteButtonSpecStyle.PendantClose:
            case PaletteButtonSpecStyle.PendantMin:
            case PaletteButtonSpecStyle.PendantRestore:
            case PaletteButtonSpecStyle.WorkspaceMaximize:
            case PaletteButtonSpecStyle.WorkspaceRestore:
            case PaletteButtonSpecStyle.RibbonMinimize:
            case PaletteButtonSpecStyle.RibbonExpand:
                return SharedStaticVariables.TRANSPARENCY_KEY_COLOR;
            default:
                // Should never happen!
                Debug.Assert(false);
                Shared.DebugTools.NotImplemented(style.ToString());
                return SharedStaticVariables.EMPTY_COLOR;
        }
    }

    /// <summary>
    /// Gets the button style used for drawing the button.
    /// </summary>
    /// <param name="style">Style of button spec.</param>
    /// <returns>PaletteButtonStyle value.</returns>
    public virtual PaletteButtonStyle GetButtonSpecStyle(PaletteButtonSpecStyle style)
    {
        switch (style)
        {
            case PaletteButtonSpecStyle.FormMin:
            case PaletteButtonSpecStyle.FormMax:
            case PaletteButtonSpecStyle.FormRestore:
            case PaletteButtonSpecStyle.FormHelp:
                return PaletteButtonStyle.Form;
            case PaletteButtonSpecStyle.FormClose:
                return PaletteButtonStyle.FormClose;
            case PaletteButtonSpecStyle.Generic:
            case PaletteButtonSpecStyle.Close:
            case PaletteButtonSpecStyle.Context:
            case PaletteButtonSpecStyle.Next:
            case PaletteButtonSpecStyle.Previous:
            case PaletteButtonSpecStyle.ArrowLeft:
            case PaletteButtonSpecStyle.ArrowRight:
            case PaletteButtonSpecStyle.ArrowUp:
            case PaletteButtonSpecStyle.ArrowDown:
            case PaletteButtonSpecStyle.DropDown:
            case PaletteButtonSpecStyle.PinVertical:
            case PaletteButtonSpecStyle.PinHorizontal:
            case PaletteButtonSpecStyle.PendantClose:
            case PaletteButtonSpecStyle.PendantMin:
            case PaletteButtonSpecStyle.PendantRestore:
            case PaletteButtonSpecStyle.WorkspaceMaximize:
            case PaletteButtonSpecStyle.WorkspaceRestore:
            case PaletteButtonSpecStyle.RibbonMinimize:
            case PaletteButtonSpecStyle.RibbonExpand:
            case PaletteButtonSpecStyle.New:
            case PaletteButtonSpecStyle.Open:
            case PaletteButtonSpecStyle.SaveAll:
            case PaletteButtonSpecStyle.SaveAs:
            case PaletteButtonSpecStyle.Save:
            case PaletteButtonSpecStyle.Cut:
            case PaletteButtonSpecStyle.Copy:
            case PaletteButtonSpecStyle.Paste:
            case PaletteButtonSpecStyle.Undo:
            case PaletteButtonSpecStyle.Redo:
            case PaletteButtonSpecStyle.PageSetup:
            case PaletteButtonSpecStyle.PrintPreview:
            case PaletteButtonSpecStyle.Print:
            case PaletteButtonSpecStyle.QuickPrint:
                return PaletteButtonStyle.ButtonSpec;
            default:
                // Should never happen!
                Debug.Assert(false);
                Shared.DebugTools.NotImplemented(style.ToString());
                return PaletteButtonStyle.ButtonSpec;
        }
    }

    /// <summary>
    /// Get the location for the button.
    /// </summary>
    /// <param name="style">Style of button spec.</param>
    /// <returns>HeaderLocation value.</returns>
    public virtual HeaderLocation GetButtonSpecLocation(PaletteButtonSpecStyle style)
    {
        switch (style)
        {
            case PaletteButtonSpecStyle.Generic:
            case PaletteButtonSpecStyle.Close:
            case PaletteButtonSpecStyle.Context:
            case PaletteButtonSpecStyle.Next:
            case PaletteButtonSpecStyle.Previous:
            case PaletteButtonSpecStyle.ArrowLeft:
            case PaletteButtonSpecStyle.ArrowRight:
            case PaletteButtonSpecStyle.ArrowUp:
            case PaletteButtonSpecStyle.ArrowDown:
            case PaletteButtonSpecStyle.DropDown:
            case PaletteButtonSpecStyle.PinVertical:
            case PaletteButtonSpecStyle.PinHorizontal:
            case PaletteButtonSpecStyle.FormClose:
            case PaletteButtonSpecStyle.FormMin:
            case PaletteButtonSpecStyle.FormMax:
            case PaletteButtonSpecStyle.FormRestore:
            case PaletteButtonSpecStyle.FormHelp:
            case PaletteButtonSpecStyle.PendantClose:
            case PaletteButtonSpecStyle.PendantMin:
            case PaletteButtonSpecStyle.PendantRestore:
            case PaletteButtonSpecStyle.WorkspaceMaximize:
            case PaletteButtonSpecStyle.WorkspaceRestore:
            case PaletteButtonSpecStyle.RibbonMinimize:
            case PaletteButtonSpecStyle.RibbonExpand:
            case PaletteButtonSpecStyle.New:
            case PaletteButtonSpecStyle.Open:
            case PaletteButtonSpecStyle.SaveAll:
            case PaletteButtonSpecStyle.SaveAs:
            case PaletteButtonSpecStyle.Save:
            case PaletteButtonSpecStyle.Cut:
            case PaletteButtonSpecStyle.Copy:
            case PaletteButtonSpecStyle.Paste:
            case PaletteButtonSpecStyle.Undo:
            case PaletteButtonSpecStyle.Redo:
            case PaletteButtonSpecStyle.PageSetup:
            case PaletteButtonSpecStyle.PrintPreview:
            case PaletteButtonSpecStyle.Print:
            case PaletteButtonSpecStyle.QuickPrint:
                return HeaderLocation.PrimaryHeader;
            default:
                // Should never happen!
                Debug.Assert(false);
                Shared.DebugTools.NotImplemented(style.ToString());
                return HeaderLocation.PrimaryHeader;
        }
    }

    /// <summary>
    /// Gets the edge to position the button against.
    /// </summary>
    /// <param name="style">Style of button spec.</param>
    /// <returns>PaletteRelativeEdgeAlign value.</returns>
    public virtual PaletteRelativeEdgeAlign GetButtonSpecEdge(PaletteButtonSpecStyle style)
    {
        switch (style)
        {
            case PaletteButtonSpecStyle.Generic:
            case PaletteButtonSpecStyle.Close:
            case PaletteButtonSpecStyle.Context:
            case PaletteButtonSpecStyle.Next:
            case PaletteButtonSpecStyle.Previous:
            case PaletteButtonSpecStyle.ArrowLeft:
            case PaletteButtonSpecStyle.ArrowRight:
            case PaletteButtonSpecStyle.ArrowUp:
            case PaletteButtonSpecStyle.ArrowDown:
            case PaletteButtonSpecStyle.DropDown:
            case PaletteButtonSpecStyle.PinVertical:
            case PaletteButtonSpecStyle.PinHorizontal:
            case PaletteButtonSpecStyle.FormClose:
            case PaletteButtonSpecStyle.FormMin:
            case PaletteButtonSpecStyle.FormMax:
            case PaletteButtonSpecStyle.FormRestore:
            case PaletteButtonSpecStyle.FormHelp:
            case PaletteButtonSpecStyle.PendantClose:
            case PaletteButtonSpecStyle.PendantMin:
            case PaletteButtonSpecStyle.PendantRestore:
            case PaletteButtonSpecStyle.WorkspaceMaximize:
            case PaletteButtonSpecStyle.WorkspaceRestore:
            case PaletteButtonSpecStyle.RibbonMinimize:
            case PaletteButtonSpecStyle.RibbonExpand:
            case PaletteButtonSpecStyle.New:
            case PaletteButtonSpecStyle.Open:
            case PaletteButtonSpecStyle.SaveAll:
            case PaletteButtonSpecStyle.SaveAs:
            case PaletteButtonSpecStyle.Save:
            case PaletteButtonSpecStyle.Cut:
            case PaletteButtonSpecStyle.Copy:
            case PaletteButtonSpecStyle.Paste:
            case PaletteButtonSpecStyle.Undo:
            case PaletteButtonSpecStyle.Redo:
            case PaletteButtonSpecStyle.PageSetup:
            case PaletteButtonSpecStyle.PrintPreview:
            case PaletteButtonSpecStyle.Print:
            case PaletteButtonSpecStyle.QuickPrint:
                return PaletteRelativeEdgeAlign.Far;
            default:
                // Should never happen!
                Debug.Assert(false);
                Shared.DebugTools.NotImplemented(style.ToString());
                return PaletteRelativeEdgeAlign.Far;
        }
    }

    /// <summary>
    /// Gets the button orientation.
    /// </summary>
    /// <param name="style">Style of button spec.</param>
    /// <returns>PaletteButtonOrientation value.</returns>
    public virtual PaletteButtonOrientation GetButtonSpecOrientation(PaletteButtonSpecStyle style)
    {
        switch (style)
        {
            case PaletteButtonSpecStyle.Close:
            case PaletteButtonSpecStyle.Context:
            case PaletteButtonSpecStyle.ArrowLeft:
            case PaletteButtonSpecStyle.ArrowRight:
            case PaletteButtonSpecStyle.ArrowUp:
            case PaletteButtonSpecStyle.ArrowDown:
            case PaletteButtonSpecStyle.DropDown:
            case PaletteButtonSpecStyle.PinVertical:
            case PaletteButtonSpecStyle.PinHorizontal:
            case PaletteButtonSpecStyle.FormClose:
            case PaletteButtonSpecStyle.FormMin:
            case PaletteButtonSpecStyle.FormMax:
            case PaletteButtonSpecStyle.FormRestore:
            case PaletteButtonSpecStyle.FormHelp:
            case PaletteButtonSpecStyle.PendantClose:
            case PaletteButtonSpecStyle.PendantMin:
            case PaletteButtonSpecStyle.PendantRestore:
            case PaletteButtonSpecStyle.WorkspaceMaximize:
            case PaletteButtonSpecStyle.WorkspaceRestore:
            case PaletteButtonSpecStyle.RibbonMinimize:
            case PaletteButtonSpecStyle.RibbonExpand:
            case PaletteButtonSpecStyle.New:
            case PaletteButtonSpecStyle.Open:
            case PaletteButtonSpecStyle.SaveAll:
            case PaletteButtonSpecStyle.SaveAs:
            case PaletteButtonSpecStyle.Save:
            case PaletteButtonSpecStyle.Cut:
            case PaletteButtonSpecStyle.Copy:
            case PaletteButtonSpecStyle.Paste:
            case PaletteButtonSpecStyle.Undo:
            case PaletteButtonSpecStyle.Redo:
            case PaletteButtonSpecStyle.PageSetup:
            case PaletteButtonSpecStyle.PrintPreview:
            case PaletteButtonSpecStyle.Print:
            case PaletteButtonSpecStyle.QuickPrint:
                return PaletteButtonOrientation.FixedTop;
            case PaletteButtonSpecStyle.Generic:
            case PaletteButtonSpecStyle.Next:
            case PaletteButtonSpecStyle.Previous:
                return PaletteButtonOrientation.Auto;
            default:
                // Should never happen!
                Debug.Assert(false);
                Shared.DebugTools.NotImplemented(style.ToString());
                return PaletteButtonOrientation.Auto;
        }
    }

    #endregion

    #region RibbonGeneral
    /// <summary>
    /// Gets the ribbon shape that should be used.
    /// </summary>
    /// <returns>Ribbon shape value.</returns>
    public abstract PaletteRibbonShape GetRibbonShape();

    /// <summary>
    /// Gets the text alignment for the ribbon context text.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Font value.</returns>
    public abstract PaletteRelativeAlign GetRibbonContextTextAlign(PaletteState state);

    /// <summary>
    /// Gets the font for the ribbon context text.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Font value.</returns>
    public abstract Font GetRibbonContextTextFont(PaletteState state);

    /// <summary>
    /// Gets the color for the ribbon context text.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Font value.</returns>
    public abstract Color GetRibbonContextTextColor(PaletteState state);

    /// <summary>
    /// Gets the dark disabled color used for ribbon glyphs.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetRibbonDisabledDark(PaletteState state);

    /// <summary>
    /// Gets the light disabled color used for ribbon glyphs.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetRibbonDisabledLight(PaletteState state);

    /// <summary>
    /// Gets the color for the drop arrow light.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetRibbonDropArrowLight(PaletteState state);

    /// <summary>
    /// Gets the color for the drop arrow dark.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetRibbonDropArrowDark(PaletteState state);

    /// <summary>
    /// Gets the color for the dialog launcher dark.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetRibbonGroupDialogDark(PaletteState state);

    /// <summary>
    /// Gets the color for the dialog launcher light.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetRibbonGroupDialogLight(PaletteState state);

    /// <summary>
    /// Gets the color for the group separator dark.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetRibbonGroupSeparatorDark(PaletteState state);

    /// <summary>
    /// Gets the color for the group separator light.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetRibbonGroupSeparatorLight(PaletteState state);

    /// <summary>
    /// Gets the color for the minimize bar dark.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetRibbonMinimizeBarDark(PaletteState state);

    /// <summary>
    /// Gets the color for the minimize bar light.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetRibbonMinimizeBarLight(PaletteState state);

    /// <summary>
    /// Gets the gradient dark rafting color for the tab background.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetRibbonTabRowBackgroundGradientRaftingDark(PaletteState state);

    /// <summary>
    /// Gets the gradient light rafting color for the tab background.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetRibbonTabRowBackgroundGradientRaftingLight(PaletteState state);

    /// <summary>
    /// Gets the solid color for the tab background.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetRibbonTabRowBackgroundSolidColor(PaletteState state);

    /// <summary>
    /// Gets the color for the tab separator.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetRibbonTabSeparatorColor(PaletteState state);

    /// <summary>
    /// Gets the color for the tab context separators.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetRibbonTabSeparatorContextColor(PaletteState state);

    /// <summary>
    /// Gets the font for the ribbon text.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Font value.</returns>
    public abstract Font GetRibbonTextFont(PaletteState state);

    /// <summary>
    /// Gets the rendering hint for the ribbon font.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>PaletteTextHint value.</returns>
    public abstract PaletteTextHint GetRibbonTextHint(PaletteState state);

    /// <summary>
    /// Gets the color for the extra QAT button dark content color.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetRibbonQATButtonDark(PaletteState state);

    /// <summary>
    /// Gets the color for the extra QAT button light content color.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetRibbonQATButtonLight(PaletteState state);

    /// <summary>Gets the ribbon tab row gradient first color.</summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>The gradient first color.</returns>
    public abstract Color GetRibbonTabRowGradientColor1(PaletteState state);

    /// <summary>Gets the ribbon app button dark color.</summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>The app button dark color.</returns>
    public abstract Color GetRibbonFileAppTabBottomColor(PaletteState state);

    /// <summary>Gets the ribbon app button light color.</summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>The app button light color.</returns>
    public abstract Color GetRibbonFileAppTabTopColor(PaletteState state);

    /// <summary>Gets the ribbon app button text color.</summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>The app button text color.</returns>
    public abstract Color GetRibbonFileAppTabTextColor(PaletteState state);

    /// <summary>Gets the ribbon tab row gradient rafting angle.</summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>The gradient rafting angle.</returns>
    public abstract float GetRibbonTabRowGradientRaftingAngle(PaletteState state);
    #endregion

    #region RibbonBack
    /// <summary>
    /// Gets the method used to draw the background of a ribbon item.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>PaletteRibbonBackStyle value.</returns>
    public abstract PaletteRibbonColorStyle GetRibbonBackColorStyle(PaletteRibbonBackStyle style, PaletteState state);

    /// <summary>
    /// Gets the first background color for the ribbon item.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetRibbonBackColor1(PaletteRibbonBackStyle style, PaletteState state);

    /// <summary>
    /// Gets the second background color for the ribbon item.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetRibbonBackColor2(PaletteRibbonBackStyle style, PaletteState state);

    /// <summary>
    /// Gets the third background color for the ribbon item.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetRibbonBackColor3(PaletteRibbonBackStyle style, PaletteState state);

    /// <summary>
    /// Gets the fourth background color for the ribbon item.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetRibbonBackColor4(PaletteRibbonBackStyle style, PaletteState state);

    /// <summary>
    /// Gets the fifth background color for the ribbon item.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetRibbonBackColor5(PaletteRibbonBackStyle style, PaletteState state);
    #endregion

    #region RibbonText

    /// <summary>
    /// Gets the tab color for the item text.
    /// </summary>
    /// <param name="style">Text style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetRibbonTextColor(PaletteRibbonTextStyle style, PaletteState state);

    #endregion

    #region ElementColor
    /// <summary>
    /// Gets the first element color.
    /// </summary>
    /// <param name="element">Element for which color is required.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetElementColor1(PaletteElement element, PaletteState state);

    /// <summary>
    /// Gets the second element color.
    /// </summary>
    /// <param name="element">Element for which color is required.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetElementColor2(PaletteElement element, PaletteState state);

    /// <summary>
    /// Gets the third element color.
    /// </summary>
    /// <param name="element">Element for which color is required.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetElementColor3(PaletteElement element, PaletteState state);

    /// <summary>
    /// Gets the fourth element color.
    /// </summary>
    /// <param name="element">Element for which color is required.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetElementColor4(PaletteElement element, PaletteState state);

    /// <summary>
    /// Gets the fifth element color.
    /// </summary>
    /// <param name="element">Element for which color is required.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public abstract Color GetElementColor5(PaletteElement element, PaletteState state);

    /// <summary>
    /// Resolves transfer-speed graph colours from <see cref="SchemeBaseColors"/> slots when set;
    /// otherwise falls back to panel, accent, border, and label styles.
    /// Color1 = plot, Color2 = series, Color3 = grid, Color4 = frame, Color5 = speed label.
    /// </summary>
    /// <param name="colorIndex">One-based colour slot (1–5).</param>
    /// <param name="state">Palette state.</param>
    /// <returns>Theme colour for the graph role.</returns>
    protected Color GetTransferSpeedGraphElementColor(int colorIndex, PaletteState state) =>
        GetTransferGraphChromeElementColor(false, 0, colorIndex, state);

    /// <summary>
    /// Resolves a transfer-progress graph colour from scheme slots when set;
    /// otherwise falls back to panel, accent, border, and label styles.
    /// Color1 = plot, Color2 = series, Color3 = grid, Color4 = frame, Color5 = progress label.
    /// </summary>
    /// <param name="colorIndex">One-based colour slot (1–5).</param>
    /// <param name="state">Palette state.</param>
    /// <returns>Theme colour for the graph role.</returns>
    protected Color GetTransferProgressGraphElementColor(int colorIndex, PaletteState state) =>
        GetTransferGraphChromeElementColor(true, 0, colorIndex, state);

    /// <summary>
    /// Resolves the transfer-speed graph crest from <see cref="SchemeBaseColors.TransferSpeedGraphCrest"/>.
    /// </summary>
    /// <param name="state">Palette state.</param>
    /// <returns>
    /// Theme crest colour, or <see cref="Color.Empty"/> when the scheme slot is unset so the graph can derive a crest.
    /// </returns>
    protected Color GetTransferSpeedGraphCrestElementColor(PaletteState state) =>
        GetTransferGraphCrestElementColor(false, 0, state);

    /// <summary>
    /// Resolves the transfer-progress graph crest from <see cref="SchemeBaseColors.TransferProgressGraphCrest"/>.
    /// </summary>
    /// <param name="state">Palette state.</param>
    /// <returns>
    /// Theme crest colour, or <see cref="Color.Empty"/> when the scheme slot is unset so the graph can derive a crest.
    /// </returns>
    protected Color GetTransferProgressGraphCrestElementColor(PaletteState state) =>
        GetTransferGraphCrestElementColor(true, 0, state);

    /// <summary>
    /// Resolves a transfer-graph palette element, including paused, cancelled, and error chrome.
    /// Empty state slots fall back to the matching Normal slot.
    /// </summary>
    /// <param name="element">Palette element requested by the graph.</param>
    /// <param name="colorIndex">One-based colour slot (1–5). Crest elements ignore this and use Color1.</param>
    /// <param name="state">Palette state. <see cref="PaletteState.Disabled"/> lightens the resolved colour.</param>
    /// <param name="color">Resolved colour when this method returns <see langword="true"/>.</param>
    /// <returns><see langword="true"/> when <paramref name="element"/> is a transfer-graph element.</returns>
    protected bool TryGetTransferGraphPaletteColor(PaletteElement element, int colorIndex, PaletteState state, out Color color)
    {
        switch (element)
        {
            case PaletteElement.TransferSpeedGraph:
                color = GetTransferGraphChromeElementColor(false, 0, colorIndex, state);
                return true;
            case PaletteElement.TransferProgressGraph:
                color = GetTransferGraphChromeElementColor(true, 0, colorIndex, state);
                return true;
            case PaletteElement.TransferSpeedGraphCrest:
                color = GetTransferGraphCrestElementColor(false, 0, state);
                return true;
            case PaletteElement.TransferProgressGraphCrest:
                color = GetTransferGraphCrestElementColor(true, 0, state);
                return true;
            case PaletteElement.TransferSpeedGraphPaused:
                color = GetTransferGraphChromeElementColor(false, 1, colorIndex, state);
                return true;
            case PaletteElement.TransferSpeedGraphPausedCrest:
                color = GetTransferGraphCrestElementColor(false, 1, state);
                return true;
            case PaletteElement.TransferSpeedGraphCancelled:
                color = GetTransferGraphChromeElementColor(false, 2, colorIndex, state);
                return true;
            case PaletteElement.TransferSpeedGraphCancelledCrest:
                color = GetTransferGraphCrestElementColor(false, 2, state);
                return true;
            case PaletteElement.TransferSpeedGraphError:
                color = GetTransferGraphChromeElementColor(false, 3, colorIndex, state);
                return true;
            case PaletteElement.TransferSpeedGraphErrorCrest:
                color = GetTransferGraphCrestElementColor(false, 3, state);
                return true;
            case PaletteElement.TransferProgressGraphPaused:
                color = GetTransferGraphChromeElementColor(true, 1, colorIndex, state);
                return true;
            case PaletteElement.TransferProgressGraphPausedCrest:
                color = GetTransferGraphCrestElementColor(true, 1, state);
                return true;
            case PaletteElement.TransferProgressGraphCancelled:
                color = GetTransferGraphChromeElementColor(true, 2, colorIndex, state);
                return true;
            case PaletteElement.TransferProgressGraphCancelledCrest:
                color = GetTransferGraphCrestElementColor(true, 2, state);
                return true;
            case PaletteElement.TransferProgressGraphError:
                color = GetTransferGraphChromeElementColor(true, 3, colorIndex, state);
                return true;
            case PaletteElement.TransferProgressGraphErrorCrest:
                color = GetTransferGraphCrestElementColor(true, 3, state);
                return true;
            default:
                color = Color.Empty;
                return false;
        }
    }

    /// <summary>
    /// Resolves plot, series, grid, border, or label for a speed or progress graph state.
    /// </summary>
    /// <param name="progress">When <see langword="true"/>, use progress-graph slots; otherwise speed-graph slots.</param>
    /// <param name="stateKind">0 = Normal, 1 = Paused, 2 = Cancelled, 3 = Error.</param>
    /// <param name="colorIndex">One-based chrome slot (1–5).</param>
    /// <param name="state">Palette state used for disabled lightening and fallback styles.</param>
    /// <returns>Theme colour for the graph role.</returns>
    private Color GetTransferGraphChromeElementColor(bool progress, int stateKind, int colorIndex, PaletteState state)
    {
        Color fromScheme = GetTransferGraphSchemeColor(progress, stateKind, colorIndex);
        if (!SchemeBaseColorsExtensions.IsEmptySchemeColor(fromScheme))
        {
            return state == PaletteState.Disabled
                ? ControlPaint.Light(fromScheme)
                : fromScheme;
        }

        return colorIndex switch
        {
            1 => GetBackColor1(PaletteBackStyle.PanelClient, state),
            // Checked button back is a high-contrast accent on both light and dark families.
            2 => GetBackColor1(PaletteBackStyle.ButtonStandalone,
                state == PaletteState.Disabled ? PaletteState.Disabled : PaletteState.CheckedNormal),
            3 => GetBorderColor1(PaletteBorderStyle.ControlClient, state),
            4 => GetBorderColor1(PaletteBorderStyle.ControlClient, state),
            5 => GetContentShortTextColor1(PaletteContentStyle.LabelNormalControl, state),
            _ => Color.Red
        };
    }

    /// <summary>
    /// Resolves the crest stroke for a speed or progress graph state.
    /// </summary>
    /// <param name="progress">When <see langword="true"/>, use progress-graph crest slots.</param>
    /// <param name="stateKind">0 = Normal, 1 = Paused, 2 = Cancelled, 3 = Error.</param>
    /// <param name="state">Palette state used for disabled lightening.</param>
    /// <returns>
    /// Theme crest colour, or <see cref="Color.Empty"/> when the scheme slot is unset so the graph can derive a crest.
    /// </returns>
    private Color GetTransferGraphCrestElementColor(bool progress, int stateKind, PaletteState state)
    {
        Color fromScheme = GetTransferGraphSchemeColor(progress, stateKind, 6);
        if (SchemeBaseColorsExtensions.IsEmptySchemeColor(fromScheme))
        {
            return Color.Empty;
        }

        return state == PaletteState.Disabled
            ? ControlPaint.Light(fromScheme)
            : fromScheme;
    }

    /// <summary>
    /// Reads a graph scheme slot. Empty paused, cancelled, or error slots fall back to the matching Normal slot.
    /// </summary>
    /// <param name="progress">When <see langword="true"/>, use progress-graph slots.</param>
    /// <param name="stateKind">0 = Normal, 1 = Paused, 2 = Cancelled, 3 = Error.</param>
    /// <param name="colorIndex">1–5 chrome, 6 crest.</param>
    /// <returns>The scheme colour, or empty when neither the state slot nor the Normal slot is set.</returns>
    private Color GetTransferGraphSchemeColor(bool progress, int stateKind, int colorIndex)
    {
        SchemeBaseColors slot = GetTransferGraphSchemeSlot(progress, stateKind, colorIndex);
        Color fromScheme = SchemeBaseColorsExtensions.Get(SchemeColors, slot);
        if (!SchemeBaseColorsExtensions.IsEmptySchemeColor(fromScheme) || stateKind == 0)
        {
            return fromScheme;
        }

        return SchemeBaseColorsExtensions.Get(SchemeColors, GetTransferGraphSchemeSlot(progress, 0, colorIndex));
    }

    /// <summary>
    /// Maps a graph family, state, and colour role onto a <see cref="SchemeBaseColors"/> slot.
    /// </summary>
    /// <param name="progress">When <see langword="true"/>, use progress-graph slots.</param>
    /// <param name="stateKind">0 = Normal, 1 = Paused, 2 = Cancelled, 3 = Error.</param>
    /// <param name="colorIndex">1–5 chrome, 6 crest.</param>
    /// <returns>The matching scheme slot.</returns>
    private static SchemeBaseColors GetTransferGraphSchemeSlot(bool progress, int stateKind, int colorIndex)
    {
        if (!progress)
        {
            return stateKind switch
            {
                1 => colorIndex switch
                {
                    1 => SchemeBaseColors.TransferSpeedGraphPausedPlot,
                    2 => SchemeBaseColors.TransferSpeedGraphPausedSeries,
                    3 => SchemeBaseColors.TransferSpeedGraphPausedGrid,
                    4 => SchemeBaseColors.TransferSpeedGraphPausedBorder,
                    5 => SchemeBaseColors.TransferSpeedGraphPausedLabel,
                    _ => SchemeBaseColors.TransferSpeedGraphPausedCrest
                },
                2 => colorIndex switch
                {
                    1 => SchemeBaseColors.TransferSpeedGraphCancelledPlot,
                    2 => SchemeBaseColors.TransferSpeedGraphCancelledSeries,
                    3 => SchemeBaseColors.TransferSpeedGraphCancelledGrid,
                    4 => SchemeBaseColors.TransferSpeedGraphCancelledBorder,
                    5 => SchemeBaseColors.TransferSpeedGraphCancelledLabel,
                    _ => SchemeBaseColors.TransferSpeedGraphCancelledCrest
                },
                3 => colorIndex switch
                {
                    1 => SchemeBaseColors.TransferSpeedGraphErrorPlot,
                    2 => SchemeBaseColors.TransferSpeedGraphErrorSeries,
                    3 => SchemeBaseColors.TransferSpeedGraphErrorGrid,
                    4 => SchemeBaseColors.TransferSpeedGraphErrorBorder,
                    5 => SchemeBaseColors.TransferSpeedGraphErrorLabel,
                    _ => SchemeBaseColors.TransferSpeedGraphErrorCrest
                },
                _ => colorIndex switch
                {
                    1 => SchemeBaseColors.TransferSpeedGraphPlot,
                    2 => SchemeBaseColors.TransferSpeedGraphSeries,
                    3 => SchemeBaseColors.TransferSpeedGraphGrid,
                    4 => SchemeBaseColors.TransferSpeedGraphBorder,
                    5 => SchemeBaseColors.TransferSpeedGraphLabel,
                    _ => SchemeBaseColors.TransferSpeedGraphCrest
                }
            };
        }

        return stateKind switch
        {
            1 => colorIndex switch
            {
                1 => SchemeBaseColors.TransferProgressGraphPausedPlot,
                2 => SchemeBaseColors.TransferProgressGraphPausedSeries,
                3 => SchemeBaseColors.TransferProgressGraphPausedGrid,
                4 => SchemeBaseColors.TransferProgressGraphPausedBorder,
                5 => SchemeBaseColors.TransferProgressGraphPausedLabel,
                _ => SchemeBaseColors.TransferProgressGraphPausedCrest
            },
            2 => colorIndex switch
            {
                1 => SchemeBaseColors.TransferProgressGraphCancelledPlot,
                2 => SchemeBaseColors.TransferProgressGraphCancelledSeries,
                3 => SchemeBaseColors.TransferProgressGraphCancelledGrid,
                4 => SchemeBaseColors.TransferProgressGraphCancelledBorder,
                5 => SchemeBaseColors.TransferProgressGraphCancelledLabel,
                _ => SchemeBaseColors.TransferProgressGraphCancelledCrest
            },
            3 => colorIndex switch
            {
                1 => SchemeBaseColors.TransferProgressGraphErrorPlot,
                2 => SchemeBaseColors.TransferProgressGraphErrorSeries,
                3 => SchemeBaseColors.TransferProgressGraphErrorGrid,
                4 => SchemeBaseColors.TransferProgressGraphErrorBorder,
                5 => SchemeBaseColors.TransferProgressGraphErrorLabel,
                _ => SchemeBaseColors.TransferProgressGraphErrorCrest
            },
            _ => colorIndex switch
            {
                1 => SchemeBaseColors.TransferProgressGraphPlot,
                2 => SchemeBaseColors.TransferProgressGraphSeries,
                3 => SchemeBaseColors.TransferProgressGraphGrid,
                4 => SchemeBaseColors.TransferProgressGraphBorder,
                5 => SchemeBaseColors.TransferProgressGraphLabel,
                _ => SchemeBaseColors.TransferProgressGraphCrest
            }
        };
    }
    #endregion

    #region DragDrop
    /// <summary>
    /// Gets the feedback drawing method used.
    /// </summary>
    /// <returns>Feedback enumeration value.</returns>
    public virtual PaletteDragFeedback GetDragDropFeedback()
    {
        // Do we need to calculate the feedback value again?
        if (_dragFeedback == PaletteDragFeedback.Inherit)
        {
            // We default to using rounded feedback on Vista upwards and square on earlier versions
            _dragFeedback = Environment.OSVersion.Version.Major >= 6 ? PaletteDragFeedback.Rounded : PaletteDragFeedback.Square;

            // If trying to use rounded feedback...
            if (_dragFeedback == PaletteDragFeedback.Rounded)
            {
                // Rounded feedback uses a per-pixel alpha blending and so we need to be on a machine that supports
                // more than 256 colors and also allows the layered windows feature. If not then revert to squares
                if ((OSFeature.Feature.GetVersionPresent(OSFeature.LayeredWindows) == null) || (CommonHelper.ColorDepth() <= 8))
                {
                    _dragFeedback = PaletteDragFeedback.Square;
                }
            }
        }

        return _dragFeedback;
    }

    /// <summary>
    /// Gets the background color for a solid drag drop area.
    /// </summary>
    /// <returns>Color value.</returns>
    public virtual Color GetDragDropSolidBack() => SystemColors.ActiveCaption;

    /// <summary>
    /// Gets the border color for a solid drag drop area.
    /// </summary>
    /// <returns>Color value.</returns>
    public virtual Color GetDragDropSolidBorder() => SystemColors.Control;

    /// <summary>
    /// Gets the opacity of the solid area.
    /// </summary>
    /// <returns>Opacity ranging from 0 to 1.</returns>
    public virtual float GetDragDropSolidOpacity() => 0.37f;

    /// <summary>
    /// Gets the background color for the docking indicators area.
    /// </summary>
    /// <returns>Color value.</returns>
    public virtual Color GetDragDropDockBack() => Color.FromArgb(228, 228, 228);

    /// <summary>
    /// Gets the border color for the docking indicators area.
    /// </summary>
    /// <returns>Color value.</returns>
    public virtual Color GetDragDropDockBorder() => Color.FromArgb(181, 181, 181);

    /// <summary>
    /// Gets the active color for docking indicators.
    /// </summary>
    /// <returns>Color value.</returns>
    public virtual Color GetDragDropDockActive() => SystemColors.ActiveCaption;

    /// <summary>
    /// Gets the inactive color for docking indicators.
    /// </summary>
    /// <returns>Color value.</returns>
    public virtual Color GetDragDropDockInactive() => SystemColors.InactiveCaption;

    #endregion

    #region SpellCheck
    /// <summary>
    /// Gets the colour of the spelling wave.
    /// </summary>
    /// <returns>Colour value.</returns>
    public virtual Color GetSpellCheckSpellingColor() => Color.FromArgb(196, 32, 32);

    /// <summary>
    /// Gets the colour of the grammar mark.
    /// </summary>
    /// <returns>Colour value.</returns>
    public virtual Color GetSpellCheckGrammarColor() => Color.FromArgb(30, 90, 180);

    /// <summary>
    /// Gets the colour of the contextual spelling wave.
    /// </summary>
    /// <returns>Colour value.</returns>
    public virtual Color GetSpellCheckContextualColor() => Color.FromArgb(0, 64, 220);

    #endregion

    #region GetPaletteTextHotkeyPrefix

    /// <summary>Gets the palette text hot key prefix.</summary>
    /// <returns>The palette text hot key prefix.</returns>
    public virtual PaletteTextHotkeyPrefix GetPaletteTextHotKeyPrefix() =>
        GetContentShortTextPrefix(PaletteContentStyle.LabelNormalControl, PaletteState.Normal);

    #endregion

    #region Public

    /// <summary>Gets or sets the base palette font.</summary>
    /// <value>The base palette font.</value>
    [Description(@"Gets or sets the base palette font.")]
    [DisallowNull]
    public Font BaseFont
    {
        get => _baseFont;

        set
        {
            _baseFont = value;
            DefineFonts();
            // Call an event to force repaint style things
            OnPalettePaint(this, new PaletteLayoutEventArgs(true, false));
        }
    }
    internal void ResetBaseFont() => BaseFont = _defaultFontStyle;
    internal bool ShouldSerializeBaseFont() => !Equals(BaseFont, _defaultFontStyle);

    /// <summary>Gets or sets the name of the theme.</summary>
    /// <value>The name of the theme.</value>
    [Description(@"Gets or sets the name of the theme.")]
    [DisallowNull]
    [DesignerSerializationVisibility( DesignerSerializationVisibility.Hidden)]
    public string ThemeName { get; set; }

    /// <summary>Gets or sets the type of the base palette.</summary>
    /// <value>The type of the base palette.</value>
    [Description(@"Gets or sets the type of the base palette.")]
    [DesignerSerializationVisibility( DesignerSerializationVisibility.Hidden)]
    public BasePaletteType BasePaletteType { get; set; }

    #endregion

    #region ToolBar Images

    public virtual Image[] ToolBarImages(Image[] toolBarImages)
    {
        _toolBarImages = toolBarImages;

        return _toolBarImages;
    }

    #endregion

    #region Protected

    /// <summary>
    /// Update the fonts to reflect system or user defined changes.
    /// </summary>
    protected virtual void DefineFonts()
    {
        // Release resources
        DisposeFonts();

        var baseFontName = BaseFont.Name;
        var baseFontSize = BaseFont.Size;

        Header1ShortFont = new Font(baseFontName, baseFontSize + 4.5f, FontStyle.Bold);
        Header2ShortFont = new Font(baseFontName, baseFontSize, FontStyle.Regular);
        HeaderFormFont = new Font(baseFontName, SystemFonts.CaptionFont!.SizeInPoints, FontStyle.Regular);
        Header1LongFont = new Font(baseFontName, baseFontSize + 1.5f, FontStyle.Regular);
        Header2LongFont = new Font(baseFontName, baseFontSize, FontStyle.Regular);
        ButtonFont = new Font(baseFontName, baseFontSize, FontStyle.Regular);
        ButtonFontNavigatorStack = new Font(ButtonFont, FontStyle.Bold);
        ButtonFontNavigatorMini = new Font(baseFontName, baseFontSize + 3.5f, FontStyle.Bold);
        TabFontNormal = new Font(baseFontName, baseFontSize, FontStyle.Regular);
        TabFontSelected = new Font(TabFontNormal, FontStyle.Bold);
        RibbonTabFont = new Font(baseFontName, baseFontSize, FontStyle.Regular);
        GridFont = new Font(baseFontName, baseFontSize, FontStyle.Regular);
        SuperToolFont = new Font(baseFontName, baseFontSize, FontStyle.Bold);
        CalendarFont = new Font(baseFontName, baseFontSize, FontStyle.Regular);
        CalendarBoldFont = new Font(baseFontName, baseFontSize, FontStyle.Bold);
        BoldFont = new Font(baseFontName, baseFontSize, FontStyle.Bold);
        ItalicFont = new Font(baseFontName, baseFontSize, FontStyle.Italic);
        RibbonTabContextFont = new Font(RibbonTabFont, FontStyle.Bold);
        MenuStripFont = new Font(baseFontName, baseFontSize, FontStyle.Regular);
        ToolStripFont = new Font(baseFontName, baseFontSize, FontStyle.Regular);
        StatusStripFont = new Font(baseFontName, baseFontSize, FontStyle.Regular);
    }

    protected virtual void DisposeFonts()
    {
        Header1ShortFont?.Dispose();
        Header2ShortFont?.Dispose();
        Header1LongFont?.Dispose();
        Header2LongFont?.Dispose();
        HeaderFormFont?.Dispose();
        ButtonFont?.Dispose();
        ButtonFontNavigatorStack?.Dispose();
        ButtonFontNavigatorMini?.Dispose();
        TabFontNormal?.Dispose();
        TabFontSelected?.Dispose();
        RibbonTabFont?.Dispose();
        GridFont?.Dispose();
        CalendarFont?.Dispose();
        CalendarBoldFont?.Dispose();
        SuperToolFont?.Dispose();
        BoldFont?.Dispose();
        ItalicFont?.Dispose();
        RibbonTabContextFont?.Dispose();
        MenuStripFont?.Dispose();
        ToolStripFont?.Dispose();
        StatusStripFont?.Dispose();

        Header1ShortFont = null;
        Header2ShortFont = null;
        Header1LongFont = null;
        Header2LongFont = null;
        HeaderFormFont = null;
        ButtonFont = null;
        ButtonFontNavigatorStack = null;
        ButtonFontNavigatorMini = null;
        TabFontNormal = null;
        TabFontSelected = null;
        RibbonTabFont = null;
        GridFont = null;
        CalendarFont = null;
        CalendarBoldFont = null;
        SuperToolFont = null;
        BoldFont = null;
        ItalicFont = null;
        RibbonTabContextFont = null;
        MenuStripFont = null;
        ToolStripFont = null;
        StatusStripFont = null;
    }

    #endregion

    #region ColorTable
    /// <summary>
    /// Gets access to the color table instance.
    /// </summary>
    public abstract KryptonColorTable ColorTable { get; }
    #endregion

    #region Static Color Routines
    /// <summary>
    /// Merge two colors together using relative percentages.
    /// </summary>
    /// <param name="color1">First color.</param>
    /// <param name="percent1">Percentage of first color to use.</param>
    /// <param name="color2">Second color.</param>
    /// <param name="percent2">Percentage of second color to use.</param>
    /// <returns>Merged color.</returns>
    public static Color MergeColors(Color color1, float percent1,
        Color color2, float percent2) =>
        CommonHelper.MergeColors(color1, percent1, color2, percent2);

    /// <summary>
    /// Merge three colors together using relative percentages.
    /// </summary>
    /// <param name="color1">First color.</param>
    /// <param name="percent1">Percentage of first color to use.</param>
    /// <param name="color2">Second color.</param>
    /// <param name="percent2">Percentage of second color to use.</param>
    /// <param name="color3">Third color.</param>
    /// <param name="percent3">Percentage of third color to use.</param>
    /// <returns>Merged color.</returns>
    public static Color MergeColors(Color color1, float percent1,
        Color color2, float percent2,
        Color color3, float percent3) =>
        CommonHelper.MergeColors(color1, percent1,
            color2, percent2,
            color3, percent3);

    /// <summary>
    /// Create a faded version of provided color.
    /// </summary>
    /// <param name="baseColor">Starting color.</param>
    /// <returns>Faded version of parameter color.</returns>
    public static Color FadedColor(Color baseColor)
    {
        // Convert to HSL space
        ColorHSL hsl = new ColorHSL(baseColor)
        {
            // Remove saturation and fix luminance
            Saturation = 0.0f,
            Luminance = 0.55f
        };

        return hsl.Color;
    }
    #endregion

    #region InputControlPadding
    /// <summary>
    /// Gets the input control padding needed to add a border to a borderless input control.
    /// </summary>
    protected virtual Padding InputControlPadding
    {
        get
        {
            if (!_inputControlPadding.HasValue)
            {
                // Find size of a input control with and without a border
                var tb = new TextBox
                {
                    BorderStyle = BorderStyle.None
                };
                Size sn = tb.GetPreferredSize(new Size(int.MaxValue, int.MaxValue));
                tb.BorderStyle = BorderStyle.FixedSingle;
                Size ss = tb.GetPreferredSize(new Size(int.MaxValue, int.MaxValue));

                // Always subtract one from top and bottom edges to account for border placed there later by Krypton
                var inputControlPadding = new Padding(0);
                var xDiff = Math.Max(0, ss.Width - sn.Width);
                var yDiff = Math.Max(0, ss.Height - sn.Height - 2);

                // If on Vista or upwards
                if (Environment.OSVersion.Version.Major == 6)
                {
                    // Under Aero we need to reduce by 2, otherwise in Classic and reduce by 1
                    if (PI.IsAppThemed() && PI.IsThemeActive())
                    {
                        yDiff = Math.Max(0, yDiff - 3);
                    }
                    else
                    {
                        yDiff = Math.Max(0, yDiff - 2);
                    }
                }

                // Allocate the difference between the border edges
                if (xDiff > 0)
                {
                    inputControlPadding.Left = xDiff / 2;
                    inputControlPadding.Right = xDiff - inputControlPadding.Left;
                }

                if (yDiff > 0)
                {
                    inputControlPadding.Top = yDiff / 2;
                    inputControlPadding.Bottom = yDiff - inputControlPadding.Top;
                }

                _inputControlPadding = inputControlPadding;
            }

            return _inputControlPadding.Value;
        }
    }
    #endregion

    #region OnUserPreferenceChanged
    public void UserPreferenceChanged() =>
        OnUserPreferenceChanged(this, new UserPreferenceChangedEventArgs(UserPreferenceCategory.General));

    /// <summary>
    /// Handle a change in the user preferences.
    /// </summary>
    /// <param name="sender">Source of event.</param>
    /// <param name="e">Event data.</param>
    protected virtual void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
    {
        _inputControlPadding = null;
        _dragFeedback = PaletteDragFeedback.Inherit;
    }
    #endregion

    #region OnPalettePaint

    /// <summary>
    /// Raises the PalettePaint event.
    /// </summary>
    /// <param name="sender">Source of the event.</param>
    /// <param name="e">An PaletteLayoutEventArgs containing event data.</param>
    protected virtual void OnPalettePaint(object sender, PaletteLayoutEventArgs e)
    {
        // https://github.com/Krypton-Suite/Standard-Toolkit/issues/1023#issuecomment-1588810368
        PalettePaintInternal?.Invoke(this, e);
        PalettePaint?.Invoke(this, e);
    }

    #endregion

    #region OnUseThemeFormChromeBorderWidthChanged

    /// <summary>
    /// Raises the UseThemeFormChromeBorderWidthChanged event.
    /// </summary>
    /// <param name="sender">Source of the event.</param>
    /// <param name="e">An EventArgs containing event data.</param>
    protected virtual void OnUseThemeFormChromeBorderWidthChanged(object sender, EventArgs e) => UseThemeFormChromeBorderWidthChanged?.Invoke(this, e);

    #endregion

    #region OnBasePaletteChanged

    /// <summary>
    /// Raises the BasePaletteChanged event.
    /// </summary>
    /// <param name="sender">Source of the event.</param>
    /// <param name="e">An EventArgs containing event data.</param>
    protected virtual void OnBasePaletteChanged(object sender, EventArgs e) => BasePaletteChanged?.Invoke(this, e);

    #endregion

    #region OnBaseRendererChanged
    /// <summary>
    /// Raises the BaseRendererChanged event.
    /// </summary>
    /// <param name="sender">Source of the event.</param>
    /// <param name="e">An EventArgs containing event data.</param>
    protected virtual void OnBaseRendererChanged(object sender, EventArgs e) => BaseRendererChanged?.Invoke(this, e);

    #endregion

    #region OnButtonSpecChanged
    /// <summary>
    /// Raises the ButtonSpecChanged event.
    /// </summary>
    /// <param name="sender">Source of the event.</param>
    /// <param name="e">An EventArgs containing event data.</param>
    protected virtual void OnButtonSpecChanged(object sender, EventArgs e) => ButtonSpecChanged?.Invoke(this, e);

    #endregion

    #region IDisposable Implementation
    /// <summary>
    /// Releases the unmanaged resources used by the PaletteBase and optionally releases the managed resources.
    /// </summary>
    /// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_systemEventsUserPreferenceSubscribed)
            {
                // Detach from static SystemEvents to prevent memory leaks
                SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
            }

            // Dispose any font resources we created
            DisposeFonts();
        }

        base.Dispose(disposing);
    }
    #endregion

    #region Palette Helpers

    // Lookup table that holds every colour previously kept in the old static Color[] arrays.
    // Key = (palette base type, enum type that defines the slot, zero-based index)
    private static readonly Dictionary<(Type Owner, Type Enum, int Index), Color> _colorLut = new Dictionary<(Type Owner, Type Enum, int Index), Color>();

    // Hits from ResolveColorLutKey, keyed by the palette runtime type (Owner) so a derived override
    // does not share a base palette's cached colour. Static: every instance of a type shares
    // the same registration. _colorLock guards per-instance scheme arrays, not this table.
    private static readonly Dictionary<(Type Owner, Type Enum, int Index), Color> _resolvedColors = new Dictionary<(Type Owner, Type Enum, int Index), Color>();
    private static readonly object _resolvedColorLock = new object();

    /// <summary>
    /// Called once from a family base static constructor to seed default colours for a particular enum slot.
    /// </summary>
    protected internal static void RegisterColor<TEnum>(TEnum slot, Color value) where TEnum : struct, Enum
    {
        RegisterColor<PaletteBase, TEnum>(slot, value);
    }

    /// <summary>
    /// Called once from a family base static constructor (or same-assembly helpers) to seed default colours
    /// for a particular enum slot, keyed by <typeparamref name="TOwner"/> so derived palettes can override
    /// shared family defaults without mutating the <see cref="PaletteBase"/> fallback entries.
    /// </summary>
    protected internal static void RegisterColor<TOwner, TEnum>(TEnum slot, Color value)
        where TOwner : PaletteBase
        where TEnum : struct, Enum
    {
        _colorLut[(typeof(TOwner), typeof(TEnum), Convert.ToInt32(slot))] = value;
    }

    /// <summary>
    /// Retrieves a colour previously registered for <typeparamref name="TEnum"/>.
    /// </summary>
    public Color GetArrayColor<TEnum>(TEnum slot) where TEnum : struct, Enum
    {
        var enumType = typeof(TEnum);
        var index = Convert.ToInt32(slot);
        var cacheKey = (GetType(), enumType, index);

        lock (_resolvedColorLock)
        {
            if (_resolvedColors.TryGetValue(cacheKey, out var cached))
            {
                return cached;
            }
        }

        var key = ResolveColorLutKey(enumType, index);

        if (!key.HasValue)
        {
            throw new KeyNotFoundException($@"No registered color for {enumType.Name}.{slot}.");
        }

        var color = _colorLut[key.Value];
        lock (_resolvedColorLock)
        {
            // SetArrayColor may have published a newer runtime override while the owner walk ran.
            if (_resolvedColors.TryGetValue(cacheKey, out var published))
            {
                return published;
            }

            if (_colorLut.TryGetValue(cacheKey, out var overridden))
            {
                color = overridden;
            }

            _resolvedColors[cacheKey] = color;
        }

        return color;
    }

    /// <summary>
    /// Replaces a registered colour at run-time and triggers a repaint.
    /// </summary>
    public void SetArrayColor<TEnum>(TEnum slot, Color newColor) where TEnum : struct, Enum
    {
        var runtimeType = GetType();
        var key = (runtimeType, typeof(TEnum), Convert.ToInt32(slot));

        _colorLut[key] = newColor;
        lock (_resolvedColorLock)
        {
            // The next lookup walks owners again so this override replaces the family default.
            var stale = new List<(Type Owner, Type Enum, int Index)>();
            foreach (var entry in _resolvedColors)
            {
                if (entry.Key.Owner == runtimeType)
                {
                    stale.Add(entry.Key);
                }
            }

            foreach (var staleKey in stale)
            {
                _resolvedColors.Remove(staleKey);
            }
        }

        // Inform listeners that colours have changed so UI repaints.
        OnPalettePaint(this, new PaletteLayoutEventArgs(true, true));
    }

    private (Type Owner, Type Enum, int Index)? ResolveColorLutKey(Type enumType, int index)
    {
        for (var owner = GetType(); owner != null; owner = owner.BaseType)
        {
            System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(owner.TypeHandle);

            var key = (owner, enumType, index);

            if (_colorLut.ContainsKey(key))
            {
                return key;
            }
        }

        return null;
    }

    private readonly object _colorLock = new();
    private readonly Color[] _extraColors = new Color[36];
    private KryptonColorSchemeBase? _backingScheme;
    private bool _backingSchemeResolved;

    /// <summary>
    /// Resets <see cref="ColorTable"/> to be updated on next paint.
    /// </summary>
    protected virtual void InvalidateColorTable()
    {
        // Walk the runtime type: GetField/GetProperty do not see private/protected
        // members declared on a base class. Office 2010/2013/365 cache the table in a
        // `Table` auto-property (backing field `<Table>k__BackingField`), not `_table`.
        const BindingFlags declared = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        for (var type = GetType(); type != null && type != typeof(object); type = type.BaseType)
        {
            var tableProperty = type.GetProperty("Table", declared);
            if (tableProperty != null && tableProperty.CanWrite)
            {
                tableProperty.SetValue(this, null);
                return;
            }

            var tableField = type.GetField("_table", declared) ?? type.GetField("Table", declared);
            if (tableField != null && tableField is { IsInitOnly: false, IsLiteral: false })
            {
                tableField.SetValue(this, null);
                return;
            }
        }

        var colorTableProp = GetType().GetProperty(nameof(ColorTable), BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        if (colorTableProp != null && colorTableProp.CanWrite)
        {
            colorTableProp.SetValue(this, null);
        }
    }

    /// <summary>
    /// Updates scheme colors and invalidates the color table.
    /// </summary>
    protected void UpdateColorTable()
    {
        InvalidateColorTable();
    }

    /// <summary>
    /// Discovers and returns every static <see cref="Color"/> field defined on this palette instance,
    /// regardless of its declared visibility.
    /// The method inspects the actual runtime type of the palette (including all base types)
    /// and uses reflection with <see cref="BindingFlags.Static"/>,
    /// <see cref="BindingFlags.NonPublic"/>, <see cref="BindingFlags.Public"/>,
    /// and <see cref="BindingFlags.FlattenHierarchy"/> to locate all fields whose element type is <see cref="Color"/>.
    /// </summary>
    /// <returns>
    /// An <see cref="IReadOnlyDictionary{String,Color}"/> where each key is the exact name of a static <see cref="Color"/>
    /// field (including private, internal, protected and public), and each value is the corresponding <see cref="Color"/> instance
    /// as initialized by the type’s static constructor.
    /// This allows harvesting every palette color array in a fully automated, deterministic manner.
    /// </returns>
    public IReadOnlyDictionary<string, Color[]> GetStaticColorArrays()
    {
        // Look at this palette’s exact runtime type
        var type   = GetType();
        var result = new Dictionary<string, Color[]>();

        // Grab every static field (public or non-public) on this type or its base types
        var fields = type.GetFields(BindingFlags.Static
                                | BindingFlags.NonPublic
                                | BindingFlags.Public
                                | BindingFlags.FlattenHierarchy);

        // Filter down to only Color[] fields
        foreach (var f in fields)
        {
            if (f.FieldType == typeof(Color[]))
            {
                // Read the array (private or not) and store it
                var array = (Color[])f.GetValue(null)!;
                result[f.Name] = array;
            }
        }

        return result;
    }

    /// <summary>
    /// Copies <paramref name="source"/> into <see cref="SchemeColors"/> and invalidates the color table.
    /// <param name="source">Color array with all values.</param>
    /// </summary>
    public virtual void CopySchemeColors(Color[] source)
    {
        if (source == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(source));
        }

        lock (_colorLock)
        {
            Array.Copy(source, SchemeColors, Math.Min(source.Length, SchemeColors.Length));
            SyncBackingSchemeFromArray();
            InvalidateColorTable();
        }

        OnPalettePaint(this, new PaletteLayoutEventArgs(true, true));
    }

    // Thread-safe single-color setter
    public virtual void SetSchemeColor(SchemeBaseColors colorIndex, Color newColor)
    {
        lock (_colorLock)
        {
            if (SchemeColors[(int)colorIndex] == newColor)
            {
                return; // no change
            }

            SchemeColors[(int)colorIndex] = newColor;
            SyncBackingSchemeColor(colorIndex, newColor);
            InvalidateColorTable();
        }
        OnSchemeColorChanged(colorIndex, newColor);
        SchemeColorChanged?.Invoke(this, new SchemeColorChangedEventArgs(colorIndex, newColor));
        OnPalettePaint(this, new PaletteLayoutEventArgs(true, true));
    }

    // Thread-safe single-color getter
    public virtual Color GetSchemeColor(SchemeBaseColors colorIndex)
    {
        lock (_colorLock)
        {
            Color[] colors = SchemeColors;
            int index = (int)colorIndex;
            return index >= 0 && index < colors.Length
                ? colors[index]
                : SharedStaticVariables.EMPTY_COLOR;
        }
    }

    // Thread-safe batch update
    public virtual void UpdateSchemeColors(Dictionary<SchemeBaseColors, Color> colorUpdates)
    {
        if (colorUpdates is null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(colorUpdates));
        }

        foreach (var kv in colorUpdates)
            SetSchemeColor(kv.Key, kv.Value); // reuses events + paint
    }

    /// <summary>
    /// Sets a scheme extra color by index.
    /// </summary>
    /// <param name="colorIndex">The scheme extra color index.</param>
    /// <param name="newColor">The new color value.</param>
    public virtual void SetSchemeExtraColor(SchemeExtraColors colorIndex, Color newColor)
    {
        lock (_colorLock)
        {
            var idx = (int)colorIndex;
            if (idx >= _extraColors.Length || _extraColors[idx] == newColor)
            {
                return;
            }

            _extraColors[idx] = newColor;
            InvalidateColorTable();
        }
        OnSchemeExtraColorChanged(colorIndex, newColor);
        SchemeExtraColorChanged?.Invoke(this, new SchemeExtraColorChangedEventArgs(colorIndex, newColor));
        OnPalettePaint(this, new PaletteLayoutEventArgs(true, true));
    }

    /// <summary>
    /// Gets a scheme extra color by index.
    /// </summary>
    /// <param name="colorIndex">The scheme extra color index.</param>
    /// <returns>The color value.</returns>
    public virtual Color GetSchemeExtraColor(SchemeExtraColors colorIndex)
    {
        lock (_colorLock)
        {
            var idx = (int)colorIndex;
            return idx >= 0 && idx < _extraColors.Length ? _extraColors[idx] : SharedStaticVariables.EMPTY_COLOR;
        }
    }

    /// <summary>
    /// Batch updates scheme extra colors.
    /// </summary>
    /// <param name="colorUpdates">Dictionary of scheme extra color index to new color value.</param>
    public virtual void UpdateSchemeExtraColors(Dictionary<SchemeExtraColors, Color> colorUpdates)
    {
        if (colorUpdates is null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(colorUpdates));
        }

        foreach (var kv in colorUpdates)
            SetSchemeExtraColor(kv.Key, kv.Value);
    }

    // Thread-safe full-scheme replacement
    public void ApplyScheme(KryptonColorSchemeBase newScheme)
    {
        if (newScheme is null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(newScheme));
        }

        lock (_colorLock)
        {
            Array.Copy(newScheme.ToArray(), SchemeColors, SchemeColors.Length);
            SyncBackingSchemeFromArray();
            InvalidateColorTable();
        }
        // notify each index has changed
        foreach (SchemeBaseColors idx in Enum.GetValues(typeof(SchemeBaseColors)))
        {
            SchemeColorChanged?.Invoke(this, new SchemeColorChangedEventArgs(idx, SchemeColors[(int)idx]));
        }
        OnPalettePaint(this, new PaletteLayoutEventArgs(true, true));
    }

    #endregion Palette Helpers

    /// <summary>
    /// Returns the scheme colour at <paramref name="primary"/>, or <paramref name="fallback"/> when that slot is empty or missing.
    /// </summary>
    /// <param name="primary">Preferred scheme slot.</param>
    /// <param name="fallback">Slot used when <paramref name="primary"/> is empty.</param>
    /// <returns>The resolved colour.</returns>
    protected Color GetSchemeColorOrFallback(SchemeBaseColors primary, SchemeBaseColors fallback) =>
        SchemeColors.Resolve(primary, fallback);

    private KryptonColorSchemeBase? GetBackingScheme()
    {
        if (_backingSchemeResolved)
        {
            return _backingScheme;
        }

        _backingSchemeResolved = true;
        const BindingFlags declared = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        for (var type = GetType(); type != null && type != typeof(object); type = type.BaseType)
        {
            var field = type.GetField("BaseColors", declared);
            if (field != null)
            {
                _backingScheme = field.GetValue(this) as KryptonColorSchemeBase;
                return _backingScheme;
            }

            var property = type.GetProperty("BaseColors", declared);
            if (property != null)
            {
                _backingScheme = property.GetValue(this) as KryptonColorSchemeBase;
                return _backingScheme;
            }
        }

        return null;
    }

    private void SyncBackingSchemeColor(SchemeBaseColors index, Color newColor) =>
        GetBackingScheme().Set(index, newColor);

    private void SyncBackingSchemeFromArray()
    {
        var scheme = GetBackingScheme();
        if (scheme is null)
        {
            return;
        }

        var colors = SchemeColors;
        foreach (SchemeBaseColors index in Enum.GetValues(typeof(SchemeBaseColors)))
        {
            var i = (int)index;
            if (i >= 0 && i < colors.Length)
            {
                scheme.Set(index, colors[i]);
            }
        }
    }

    /// <summary>
    /// Gets ribbon group text color with optional disabled and tracking handling.
    /// </summary>
    /// <param name="state">Palette state.</param>
    /// <param name="trackingColor">Color when tracking; if empty, defaultColor is used.</param>
    /// <param name="defaultColor">Color when state is normal or when tracking color is empty.</param>
    /// <param name="disabledColor">Optional color when disabled; if null, disabled is not checked.</param>
    /// <returns>The resolved color.</returns>
    protected static Color GetRibbonGroupTextColor(PaletteState state, Color trackingColor, Color defaultColor, Color? disabledColor = null)
    {
        if (disabledColor.HasValue && state == PaletteState.Disabled)
        {
            return disabledColor.Value;
        }

        if (state is PaletteState.Tracking or PaletteState.CheckedTracking)
        {
            return trackingColor != SharedStaticVariables.EMPTY_COLOR && !trackingColor.IsEmpty
                ? trackingColor
                : defaultColor;
        }

        return defaultColor;
    }

    /// <summary>Hook for derived families to rebuild caches when a color changes.</summary>
    protected virtual void OnSchemeColorChanged(SchemeBaseColors index, Color newColor) { }

    /// <summary>Hook for derived families when a scheme extra color changes.</summary>
    protected virtual void OnSchemeExtraColorChanged(SchemeExtraColors index, Color newColor) { }
}

/// <summary>
/// Data for when one scheme color changes.
/// </summary>
public sealed class SchemeColorChangedEventArgs : EventArgs
{
    public SchemeBaseColors Index { get; }
    public Color NewColor { get; }

    public SchemeColorChangedEventArgs(SchemeBaseColors index, Color newColor)
    {
        Index = index;
        NewColor = newColor;
    }
}

/// <summary>
/// Data for when one scheme extra color changes.
/// </summary>
public sealed class SchemeExtraColorChangedEventArgs : EventArgs
{
    public SchemeExtraColors Index { get; }
    public Color NewColor { get; }

    public SchemeExtraColorChangedEventArgs(SchemeExtraColors index, Color newColor)
    {
        Index = index;
        NewColor = newColor;
    }
}
