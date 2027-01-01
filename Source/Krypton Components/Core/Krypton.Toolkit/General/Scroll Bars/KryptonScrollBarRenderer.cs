#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2017 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// The scrollbar renderer class.
/// </summary>
internal static class KryptonScrollBarRenderer
{
    #region Instance Fields

    /// <summary>
    /// The colors of the thumb in the 3 states.
    /// </summary>
    private static readonly Color[,] _thumbColors = new Color[3, 8];

    /// <summary>
    /// The arrow colors in the three states.
    /// </summary>
    private static readonly Color[,] _arrowColors = new Color[3, 8];

    /// <summary>
    /// The arrow border colors.
    /// </summary>
    private static readonly Color[] _arrowBorderColors = new Color[4];

    /// <summary>
    /// The background colors.
    /// </summary>
    private static readonly Color[] _backgroundColors = new Color[5];

    /// <summary>
    /// The track colors.
    /// </summary>
    private static readonly Color[] _trackColors = new Color[2];

    /// <summary>
    /// The Border colors.
    /// </summary>
    public static Color[] BorderColors = new Color[2];

    /// <summary>
    /// The Grip colors.
    /// </summary>
    public static Color[] GripColors = new Color[2];

    private static PaletteBase _palette;
    private static PaletteRedirect _paletteRedirect;
    private static bool _xpActive;
    private static WindowsXPScrollBarTheme _xpTheme;
    #endregion

    #region Identity

    /// <summary>
    /// Initializes static members of the <see cref="KryptonScrollBarRenderer"/> class.
    /// </summary>
    static KryptonScrollBarRenderer()
    {
        InitColors();
    }

    /// <summary>
    /// Gets the solid background fill color, used by <see cref="KryptonScrollBarCorner"/>
    /// to paint the intersection square as a flat surface.
    /// </summary>
    internal static Color BackgroundFillColor => _backgroundColors[4];

    /// <summary>
    /// Gets whether the last <see cref="InitColors(Control)"/> call selected Windows XP scrollbar art.
    /// </summary>
    internal static bool UsesWindowsXPArt => _xpActive;

    public static void InitColors() => InitColors(null);

    /// <summary>
    /// Reloads scrollbar colours from the palette resolved for <paramref name="control"/>.
    /// </summary>
    /// <param name="control">Scrollbar or host whose palette should be used.</param>
    public static void InitColors(Control? control)
    {
        _xpActive = WindowsXPScrollBarArt.TryGetTheme(control, out _xpTheme);

        // add Palette Handler
        //if (_palette != null)
        //{
        //    _palette.PalettePaintInternal += OnPalettePaint;
        //}

        //KryptonManager.GlobalPaletteChanged += OnGlobalPaletteChanged;

        _palette = ResolvePaintPalette(control);
        _paletteRedirect = new PaletteRedirect(_palette);

        if (RetroRenderHelper.IsRetroPalette(_palette))
        {
            InitColorsForRetroPalette(_palette);
            return;
        }

        //Init Colors
        // hot state
        _thumbColors[0, 0] = _palette.GetBorderColor1(PaletteBorderStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(96, 111, 148); // border color
        _thumbColors[0, 1] = _palette.GetBackColor2(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(232, 233, 233); // left/top start color
        _thumbColors[0, 2] = _palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(230, 233, 241); // left/top end color
        _thumbColors[0, 3] = _palette.GetBackColor2(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(233, 237, 242); // right/bottom line color
        _thumbColors[0, 4] = _palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(209, 218, 228); // right/bottom start color
        _thumbColors[0, 5] = _palette.GetBackColor2(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(218, 227, 235); // right/bottom end color
        _thumbColors[0, 6] = _palette.GetBackColor2(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(190, 202, 219); // right/bottom middle color
        _thumbColors[0, 7] = _palette.GetBackColor2(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(96, 11, 148); // left/top line color

        // over state
        _thumbColors[1, 0] = _palette.GetBorderColor1(PaletteBorderStyle.ButtonCluster, PaletteState.Normal);//Color.FromArgb(60, 110, 176);
        _thumbColors[1, 1] = _palette.GetBackColor2(PaletteBackStyle.ButtonCluster, PaletteState.Normal); //Color.FromArgb(187, 204, 228);
        _thumbColors[1, 2] = _palette.GetBackColor1(PaletteBackStyle.ButtonCluster, PaletteState.Normal);  //Color.FromArgb(205, 227, 254);
        _thumbColors[1, 3] = _palette.GetBackColor2(PaletteBackStyle.ButtonCluster, PaletteState.Normal);  //Color.FromArgb(252, 253, 255);
        _thumbColors[1, 4] = _palette.GetBackColor1(PaletteBackStyle.ButtonCluster, PaletteState.Normal);  //Color.FromArgb(170, 207, 247);
        _thumbColors[1, 5] = _palette.GetBackColor2(PaletteBackStyle.ButtonAlternate, PaletteState.Normal);  //Color.FromArgb(219, 232, 251);
        _thumbColors[1, 6] = _palette.GetBackColor2(PaletteBackStyle.ButtonCluster, PaletteState.Normal);  //Color.FromArgb(190, 202, 219);
        _thumbColors[1, 7] = _palette.GetBackColor2(PaletteBackStyle.ButtonCluster, PaletteState.Normal);  //Color.FromArgb(233, 233, 235);

        // pressed state
        _thumbColors[2, 0] = _palette.GetBorderColor1(PaletteBorderStyle.ButtonStandalone, PaletteState.CheckedNormal);//Color.FromArgb(23, 73, 138);
        _thumbColors[2, 1] = _palette.GetBackColor2(PaletteBackStyle.ButtonStandalone, PaletteState.CheckedNormal); //Color.FromArgb(154, 184, 225);
        _thumbColors[2, 2] = _palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.CheckedNormal); // Color.FromArgb(166, 202, 250);
        _thumbColors[2, 3] = _palette.GetBackColor2(PaletteBackStyle.ButtonStandalone, PaletteState.CheckedNormal);//Color.FromArgb(221, 235, 251);
        _thumbColors[2, 4] = _palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.CheckedNormal); //Color.FromArgb(110, 166, 240);
        _thumbColors[2, 5] = _palette.GetBackColor2(PaletteBackStyle.ButtonStandalone, PaletteState.CheckedNormal); //Color.FromArgb(194, 218, 248);
        _thumbColors[2, 6] = _palette.GetBackColor2(PaletteBackStyle.ButtonStandalone, PaletteState.CheckedNormal); //Color.FromArgb(190, 202, 219);
        _thumbColors[2, 7] = _palette.GetBackColor2(PaletteBackStyle.ButtonStandalone, PaletteState.CheckedNormal); //Color.FromArgb(194, 211, 231);

        /* picture of colors and indices
         *(0,0)
         * -----------------------------------------------
         * |                                             |
         * | |-----------------------------------------| |
         * | |                  (2)                    | |
         * | | |-------------------------------------| | |
         * | | |                (0)                  | | |
         * | | |                                     | | |
         * | | |                                     | | |
         * | |3|                (1)                  |3| |
         * | |6|                (4)                  |6| |
         * | | |                                     | | |
         * | | |                (5)                  | | |
         * | | |-------------------------------------| | |
         * | |                  (12)                   | |
         * | |-----------------------------------------| |
         * |                                             |
         * ----------------------------------------------- (15,17)
         *
         * The 15x17 diagram describes the source arrow bitmap only.
         * Track and thumb rectangles are supplied by the controls and can
         * be larger at high DPI, so those paint paths must fill rect, not a
         * fixed 15px interior.
         */

        // hot state
        _arrowColors[0, 0] = _palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Normal);//Color.FromArgb(223, 236, 252);
        _arrowColors[0, 1] = _palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(207, 225, 248);
        _arrowColors[0, 2] = _palette.GetBackColor2(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(245, 249, 255);
        _arrowColors[0, 3] = _palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(237, 244, 252);
        _arrowColors[0, 4] = _palette.GetBackColor2(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(244, 249, 255);
        _arrowColors[0, 5] = _palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(244, 249, 255);
        _arrowColors[0, 6] = _palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(251, 253, 255);
        _arrowColors[0, 7] = _palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(251, 253, 255);

        // over state
        _arrowColors[1, 0] = _palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Normal);//Color.FromArgb(205, 222, 243); //Colore bottone sul tracking
        _arrowColors[1, 1] = _palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(186, 208, 235);
        _arrowColors[1, 2] = _palette.GetBackColor2(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(238, 244, 252);
        _arrowColors[1, 3] = _palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(229, 237, 247);
        _arrowColors[1, 4] = _palette.GetBackColor2(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(223, 234, 247);
        _arrowColors[1, 5] = _palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(241, 246, 254);
        _arrowColors[1, 6] = _palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(243, 247, 252);
        _arrowColors[1, 7] = _palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(250, 252, 255);

        // pressed state
        _arrowColors[2, 0] = _palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Tracking);//Color.FromArgb(215, 220, 225);
        _arrowColors[2, 1] = _palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Tracking); //Color.FromArgb(195, 202, 210);
        _arrowColors[2, 2] = _palette.GetBackColor2(PaletteBackStyle.ButtonStandalone, PaletteState.Tracking); //Color.FromArgb(242, 244, 245);
        _arrowColors[2, 3] = _palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Tracking); //Color.FromArgb(232, 235, 238);
        _arrowColors[2, 4] = _palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Tracking); //Color.FromArgb(226, 228, 230);
        _arrowColors[2, 5] = _palette.GetBackColor2(PaletteBackStyle.ButtonStandalone, PaletteState.Tracking); //Color.FromArgb(230, 233, 236);
        _arrowColors[2, 6] = _palette.GetBackColor2(PaletteBackStyle.ButtonStandalone, PaletteState.Tracking); //Color.FromArgb(244, 245, 245);
        _arrowColors[2, 7] = _palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Tracking); //Color.FromArgb(245, 247, 248);

        // background colors
        _backgroundColors[0] = _palette.GetBackColor2(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(235, 237, 239);
        _backgroundColors[1] = _palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(252, 252, 252);
        _backgroundColors[2] = _palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(247, 247, 247);
        _backgroundColors[3] = _palette.GetBackColor2(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(238, 238, 238);
        _backgroundColors[4] = _palette.GetBackColor2(PaletteBackStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(240, 240, 240);

        // track colors
        _trackColors[0] = _palette.ColorTable.StatusStripGradientEnd; //Color.FromArgb(204, 204, 204);
        _trackColors[1] = _palette.ColorTable.StatusStripGradientBegin; //Color.FromArgb(220, 220, 220);

        // arrow border colors
        _arrowBorderColors[0] = _palette.GetBorderColor1(PaletteBorderStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(135, 146, 160);
        _arrowBorderColors[1] = _palette.GetBorderColor1(PaletteBorderStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(140, 151, 165);
        _arrowBorderColors[2] = _palette.GetBorderColor1(PaletteBorderStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(128, 139, 153);
        _arrowBorderColors[3] = _palette.GetBorderColor1(PaletteBorderStyle.ButtonStandalone, PaletteState.Normal); //Color.FromArgb(99, 110, 125);

        //Border colors
        BorderColors[0] = _palette.GetBorderColor1(PaletteBorderStyle.InputControlCustom1, PaletteState.Normal);
        BorderColors[1] = _palette.GetBorderColor1(PaletteBorderStyle.InputControlCustom1, PaletteState.Normal);

        //Grip colors
        GripColors[0] = _palette.ColorTable.GripLight;
        GripColors[1] = _palette.ColorTable.GripDark;

        DropDownArrowGlyphCache.Clear();
    }

    private static void InitColorsForRetroPalette(PaletteBase palette)
    {
        Color face = palette.GetBackColor1(PaletteBackStyle.PanelAlternate, PaletteState.Normal);
        if (face.IsEmpty || face == SharedStaticVariables.EMPTY_COLOR)
        {
            face = palette is PaletteRetroBase retro
                ? retro.ButtonDisabledColor
                : Color.FromArgb(192, 192, 192);
        }

        Color faceLight = Color.FromArgb(223, 223, 223);
        Color faceMid = face;
        Color faceDark = Color.FromArgb(160, 160, 160);
        Color border = palette.GetBorderColor1(PaletteBorderStyle.InputControlStandalone, PaletteState.Normal);
        if (border.IsEmpty || border == SharedStaticVariables.EMPTY_COLOR)
        {
            border = Color.Black;
        }

        _thumbColors[0, 0] = border;
        _thumbColors[0, 1] = faceLight;
        _thumbColors[0, 2] = faceMid;
        _thumbColors[0, 3] = faceDark;
        _thumbColors[0, 4] = faceMid;
        _thumbColors[0, 5] = faceLight;
        _thumbColors[0, 6] = faceDark;
        _thumbColors[0, 7] = border;

        _thumbColors[1, 0] = border;
        _thumbColors[1, 1] = faceLight;
        _thumbColors[1, 2] = Color.White;
        _thumbColors[1, 3] = faceLight;
        _thumbColors[1, 4] = faceMid;
        _thumbColors[1, 5] = faceLight;
        _thumbColors[1, 6] = faceDark;
        _thumbColors[1, 7] = faceDark;

        _thumbColors[2, 0] = border;
        _thumbColors[2, 1] = faceDark;
        _thumbColors[2, 2] = faceMid;
        _thumbColors[2, 3] = faceLight;
        _thumbColors[2, 4] = faceDark;
        _thumbColors[2, 5] = faceMid;
        _thumbColors[2, 6] = faceDark;
        _thumbColors[2, 7] = faceDark;

        _arrowColors[0, 0] = faceLight;
        _arrowColors[0, 1] = faceMid;
        _arrowColors[0, 2] = Color.White;
        _arrowColors[0, 3] = faceLight;
        _arrowColors[0, 4] = faceMid;
        _arrowColors[0, 5] = faceLight;
        _arrowColors[0, 6] = Color.White;
        _arrowColors[0, 7] = Color.White;

        _arrowColors[1, 0] = faceMid;
        _arrowColors[1, 1] = faceMid;
        _arrowColors[1, 2] = faceLight;
        _arrowColors[1, 3] = faceLight;
        _arrowColors[1, 4] = faceMid;
        _arrowColors[1, 5] = faceLight;
        _arrowColors[1, 6] = faceLight;
        _arrowColors[1, 7] = Color.White;

        _arrowColors[2, 0] = faceDark;
        _arrowColors[2, 1] = faceDark;
        _arrowColors[2, 2] = faceMid;
        _arrowColors[2, 3] = faceMid;
        _arrowColors[2, 4] = faceDark;
        _arrowColors[2, 5] = faceDark;
        _arrowColors[2, 6] = faceMid;
        _arrowColors[2, 7] = faceLight;

        _backgroundColors[0] = faceDark;
        _backgroundColors[1] = Color.White;
        _backgroundColors[2] = faceLight;
        _backgroundColors[3] = faceMid;
        _backgroundColors[4] = face;

        _trackColors[0] = faceDark;
        _trackColors[1] = faceLight;

        _arrowBorderColors[0] = border;
        _arrowBorderColors[1] = border;
        _arrowBorderColors[2] = faceDark;
        _arrowBorderColors[3] = faceDark;

        BorderColors[0] = border;
        BorderColors[1] = border;

        GripColors[0] = Color.FromArgb(64, 64, 64);
        GripColors[1] = border;

        DropDownArrowGlyphCache.Clear();
    }
    #endregion

    #region Implementation

    #region public methods

    /// <summary>
    /// Draws the background.
    /// </summary>
    /// <param name="g">The <see cref="Graphics"/> used to paint.</param>
    /// <param name="rect">The rectangle in which to paint.</param>
    /// <param name="orientation">The <see cref="ScrollBarOrientation"/>.</param>
    public static void DrawBackground(
        Graphics g,
        Rectangle rect,
        ScrollBarOrientation orientation)
    {
        if (g == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(g));
        }

        if (rect.IsEmpty || g.IsVisibleClipEmpty
                         || !g.VisibleClipBounds.IntersectsWith(rect))
        {
            return;
        }

        if (_xpActive)
        {
            WindowsXPScrollBarArt.DrawShaft(g, rect, orientation, ScrollBarState.Normal, _xpTheme);
            return;
        }

        if (orientation == ScrollBarOrientation.Vertical)
        {
            DrawBackgroundVertical(g, rect);
        }
        else
        {
            DrawBackgroundHorizontal(g, rect);
        }
    }

    /// <summary>
    /// Draws the channel ( or track ).
    /// </summary>
    /// <param name="g">The <see cref="Graphics"/> used to paint.</param>
    /// <param name="rect">The rectangle in which to paint.</param>
    /// <param name="state">The scrollbar state.</param>
    /// <param name="orientation">The <see cref="ScrollBarOrientation"/>.</param>
    public static void DrawTrack(
        Graphics g,
        Rectangle rect,
        ScrollBarState state,
        ScrollBarOrientation orientation)
    {
        if (g == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(g));
        }

        if (rect.Width <= 0 || rect.Height <= 0
                            || g.IsVisibleClipEmpty
                            || !g.VisibleClipBounds.IntersectsWith(rect))
        {
            return;
        }

        if (_xpActive)
        {
            if (state == ScrollBarState.Pressed)
            {
                WindowsXPScrollBarArt.DrawShaft(g, rect, orientation, ScrollBarState.Pressed, _xpTheme);
            }

            return;
        }

        if (state != ScrollBarState.Pressed)
        {
            return;
        }

        if (orientation == ScrollBarOrientation.Vertical)
        {
            DrawTrackVertical(g, rect);
        }
        else
        {
            DrawTrackHorizontal(g, rect);
        }
    }

    /// <summary>
    /// Draws the thumb.
    /// </summary>
    /// <param name="g">The <see cref="Graphics"/> used to paint.</param>
    /// <param name="rect">The rectangle in which to paint.</param>
    /// <param name="state">The <see cref="ScrollBarState"/> of the thumb.</param>
    /// <param name="orientation">The <see cref="ScrollBarOrientation"/>.</param>
    public static void DrawThumb(
        Graphics g,
        Rectangle rect,
        ScrollBarState state,
        ScrollBarOrientation orientation)
    {
        if (g == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(g));
        }

        if (rect.IsEmpty || g.IsVisibleClipEmpty
                         || !g.VisibleClipBounds.IntersectsWith(rect)
                         || (state == ScrollBarState.Disabled && !_xpActive))
        {
            return;
        }

        if (_xpActive)
        {
            WindowsXPScrollBarArt.DrawThumb(g, rect, state, orientation, _xpTheme);
            return;
        }

        if (orientation == ScrollBarOrientation.Vertical)
        {
            DrawThumbVertical(g, rect, state);
        }
        else
        {
            DrawThumbHorizontal(g, rect, state);
        }
    }

    /// <summary>
    /// Draws the grip of the thumb.
    /// </summary>
    /// <param name="g">The <see cref="Graphics"/> used to paint.</param>
    /// <param name="rect">The rectangle in which to paint.</param>
    /// <param name="orientation">The <see cref="ScrollBarOrientation"/>.</param>
    public static void DrawThumbGrip(
        Graphics g,
        Rectangle rect,
        ScrollBarOrientation orientation) =>
        DrawThumbGrip(g, rect, orientation, ScrollBarState.Normal);

    /// <summary>
    /// Draws the grip of the thumb.
    /// </summary>
    /// <param name="g">The <see cref="Graphics"/> used to paint.</param>
    /// <param name="rect">The rectangle in which to paint.</param>
    /// <param name="orientation">The <see cref="ScrollBarOrientation"/>.</param>
    /// <param name="state">The thumb state used by Windows XP gripper sheets.</param>
    public static void DrawThumbGrip(
        Graphics g,
        Rectangle rect,
        ScrollBarOrientation orientation,
        ScrollBarState state)
    {
        if (g == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(g));
        }

        if (rect.IsEmpty || g.IsVisibleClipEmpty
                         || !g.VisibleClipBounds.IntersectsWith(rect))
        {
            return;
        }

        if (_xpActive)
        {
            WindowsXPScrollBarArt.DrawGripper(g, rect, state, orientation, _xpTheme);
            return;
        }

        // get grip image
        using Image gripImage = GetGripNormalBitmap();
        // adjust rectangle and rotate grip image if necessary
        Rectangle r = AdjustThumbGrip(rect, orientation, gripImage);

        // adjust alpha channel of grip image
        using var attr = new ImageAttributes();
        attr.SetColorMatrix(
            new ColorMatrix([
                [1F, 0, 0, 0, 0],
                [0, 1F, 0, 0, 0],
                [0, 0, 1F, 0, 0],
                [0, 0, 0,  .8F, 0],
                [0, 0, 0, 0, 1F]
            ]),
            ColorMatrixFlag.Default,
            ColorAdjustType.Bitmap
        );

        // draw grip image
        g.DrawImage(gripImage, r, 0, 0, r.Width, r.Height, GraphicsUnit.Pixel, attr);
    }

    /// <summary>
    /// Draws the GripNormal Bitmap.
    /// </summary>
    public static Bitmap GetGripNormalBitmap()
    {
        var btm = new Bitmap(8, 8);
        btm.SetResolution(72, 72);
        Graphics g = Graphics.FromImage(btm);

        g.DrawLine(new Pen(GripColors[1]), new Point(0, 0), new Point(8, 0));//dark
        g.DrawLine(new Pen(GripColors[0]), new Point(1, 1), new Point(7, 1));//light
        g.DrawLine(new Pen(GripColors[1]), new Point(0, 2), new Point(7, 2));//dark
        g.DrawLine(new Pen(GripColors[0]), new Point(1, 3), new Point(7, 3));//light
        g.DrawLine(new Pen(GripColors[1]), new Point(0, 4), new Point(7, 4));//dark
        g.DrawLine(new Pen(GripColors[0]), new Point(1, 5), new Point(7, 5));//light
        g.DrawLine(new Pen(GripColors[1]), new Point(0, 6), new Point(8, 6));//dark
        g.DrawLine(new Pen(GripColors[0]), new Point(1, 7), new Point(7, 7));//light

        return btm;
    }

    /// <summary>
    /// Draws the GetScrollBarArrowDownBitmap
    /// </summary>
    public static Image GetScrollBarArrowDownBitmap()
    {
        var img = new Bitmap(9, 5, PixelFormat.Format32bppArgb);
        img.SetResolution(72, 72);
        Graphics g = Graphics.FromImage(img);

        g.DrawLine(new Pen(GripColors[1]), new Point(0, 0), new Point(8, 0));//dark---------
        g.DrawLine(new Pen(GripColors[1]), new Point(1, 1), new Point(7, 1));//dark -------
        g.DrawLine(new Pen(GripColors[1]), new Point(2, 2), new Point(6, 2));//dark  -----
        g.DrawLine(new Pen(GripColors[1]), new Point(3, 3), new Point(5, 3));//dark   ---
        g.DrawLine(new Pen(GripColors[1]), new Point(4, 0), new Point(4, 4));//dark    -

        g.DrawLine(new Pen(GripColors[0]), new Point(3, 0), new Point(5, 0));//light
        g.DrawLine(new Pen(GripColors[0]), new Point(4, 0), new Point(4, 1));//light

        return img;
    }



    /// <summary>
    /// Draws an arrow button.
    /// </summary>
    /// <param name="g">The <see cref="Graphics"/> used to paint.</param>
    /// <param name="rect">The rectangle in which to paint.</param>
    /// <param name="state">The <see cref="ScrollBarArrowButtonState"/> of the arrow button.</param>
    /// <param name="arrowUp">true for an up arrow, false otherwise.</param>
    /// <param name="orientation">The <see cref="ScrollBarOrientation"/>.</param>
    public static void DrawArrowButton(
        Graphics g,
        Rectangle rect,
        ScrollBarArrowButtonState state,
        bool arrowUp,
        ScrollBarOrientation orientation)
    {
        if (g == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(g));
        }

        if (rect.IsEmpty || g.IsVisibleClipEmpty
                         || !g.VisibleClipBounds.IntersectsWith(rect))
        {
            return;
        }

        if (_xpActive)
        {
            WindowsXPScrollBarArt.DrawArrowButton(g, rect, state, arrowUp, orientation, _xpTheme);
            return;
        }

        if (orientation == ScrollBarOrientation.Vertical)
        {
            DrawArrowButtonVertical(g, rect, state, arrowUp);
        }
        else
        {
            DrawArrowButtonHorizontal(g, rect, state, arrowUp);
        }
    }

    private static PaletteBase ResolvePaintPalette(Control? control)
    {
        for (Control? current = control; current != null; current = current.Parent)
        {
            if (current is VisualControlBase visual)
            {
                return visual.GetResolvedPalette();
            }

            if (current is VisualPanel panel)
            {
                return panel.GetResolvedPalette();
            }

            if (current is VisualForm form)
            {
                return form.GetResolvedPalette();
            }
        }

        return KryptonManager.CurrentGlobalPalette;
    }

    #endregion

    #region private methods

    /// <summary>
    /// Draws the background.
    /// </summary>
    /// <param name="g">The <see cref="Graphics"/> used to paint.</param>
    /// <param name="rect">The rectangle in which to paint.</param>
    private static void DrawBackgroundVertical(Graphics g, Rectangle rect)
    {
        // Fill the full supplied bounds first. At high DPI the themed scrollbar is
        // wider than the original 15px bitmap math, and fixed interior widths leave
        // stale pixels along the inner edge while dragging.
        using (var brush = new SolidBrush(_backgroundColors[4]))
        {
            g.FillRectangle(brush, rect);
        }

        using (var p = new Pen(_backgroundColors[0]))
        {
            g.DrawLine(p, rect.Left + 1, rect.Top + 1, rect.Left + 1, rect.Bottom - 1);
            g.DrawLine(p, rect.Right - 2, rect.Top + 1, rect.Right - 2, rect.Bottom - 1);
        }

        using (var p = new Pen(_backgroundColors[1]))
        {
            g.DrawLine(p, rect.Left + 2, rect.Top + 1, rect.Left + 2, rect.Bottom - 1);
        }

        int gradientLeft = rect.Left + 3;
        int gradientRight = rect.Right - 2;

        if (gradientRight <= gradientLeft)
        {
            return;
        }

        var gradientRect = Rectangle.FromLTRB(gradientLeft, rect.Top, gradientRight, rect.Bottom);

        using (var brush = new LinearGradientBrush(gradientRect, _backgroundColors[2],
                   _backgroundColors[4], LinearGradientMode.Horizontal))
        {
            brush.InterpolationColors = new ColorBlend(3)
            {
                Colors =
                [
                    _backgroundColors[2],
                    _backgroundColors[3],
                    _backgroundColors[4]
                ],
                Positions = [0f, .5f, 1f]
            };

            g.FillRectangle(brush, gradientRect);
        }
    }

    /// <summary>
    /// Draws the background.
    /// </summary>
    /// <param name="g">The <see cref="Graphics"/> used to paint.</param>
    /// <param name="rect">The rectangle in which to paint.</param>
    private static void DrawBackgroundHorizontal(Graphics g, Rectangle rect)
    {
        // See DrawBackgroundVertical: this rect can be DPI-scaled, so the whole
        // background must be repainted before drawing the themed interior.
        using (var brush = new SolidBrush(_backgroundColors[4]))
        {
            g.FillRectangle(brush, rect);
        }

        using (var p = new Pen(_backgroundColors[0]))
        {
            g.DrawLine(p, rect.Left + 1, rect.Top + 1, rect.Right - 1, rect.Top + 1);
            g.DrawLine(p, rect.Left + 1, rect.Bottom - 2, rect.Right - 1, rect.Bottom - 2);
        }

        using (var p = new Pen(_backgroundColors[1]))
        {
            g.DrawLine(p, rect.Left + 1, rect.Top + 2, rect.Right - 1, rect.Top + 2);
        }

        int gradientTop = rect.Top + 3;
        int gradientBottom = rect.Bottom - 2;

        if (gradientBottom <= gradientTop)
        {
            return;
        }

        var gradientRect = Rectangle.FromLTRB(rect.Left, gradientTop, rect.Right, gradientBottom);

        using (var brush = new LinearGradientBrush(gradientRect, _backgroundColors[2],
                   _backgroundColors[4], LinearGradientMode.Vertical))
        {
            brush.InterpolationColors = new ColorBlend(3)
            {
                Colors =
                [
                    _backgroundColors[2],
                    _backgroundColors[3],
                    _backgroundColors[4]
                ],
                Positions = [0f, .5f, 1f]
            };

            g.FillRectangle(brush, gradientRect);
        }
    }

    /// <summary>
    /// Draws the channel ( or track ).
    /// </summary>
    /// <param name="g">The <see cref="Graphics"/> used to paint.</param>
    /// <param name="rect">The rectangle in which to paint.</param>
    private static void DrawTrackVertical(Graphics g, Rectangle rect)
    {
        // Keep this relative to rect.Width; hard-coded 15px track painting misses
        // the right-side pixels when the scrollbar is scaled.
        var innerRect = new Rectangle(rect.Left + 1, rect.Top, Math.Max(0, rect.Width - 2), rect.Height);

        if (innerRect.Width <= 0 || innerRect.Height <= 0)
        {
            return;
        }

        using var brush = new LinearGradientBrush(innerRect, _trackColors[0], _trackColors[1],
            LinearGradientMode.Horizontal);
        g.FillRectangle(brush, innerRect);
    }

    /// <summary>
    /// Draws the channel ( or track ).
    /// </summary>
    /// <param name="g">The <see cref="Graphics"/> used to paint.</param>
    /// <param name="rect">The rectangle in which to paint.</param>
    private static void DrawTrackHorizontal(Graphics g, Rectangle rect)
    {
        // Keep this relative to rect.Height; hard-coded 15px track painting misses
        // the lower pixels when the scrollbar is scaled.
        var innerRect = new Rectangle(rect.Left, rect.Top + 1, rect.Width, Math.Max(0, rect.Height - 2));

        if (innerRect.Width <= 0 || innerRect.Height <= 0)
        {
            return;
        }

        using var brush = new LinearGradientBrush(innerRect, _trackColors[0], _trackColors[1],
            LinearGradientMode.Vertical);
        g.FillRectangle(brush, innerRect);
    }

    /// <summary>
    /// Adjusts the thumb grip according to the specified <see cref="ScrollBarOrientation"/>.
    /// </summary>
    /// <param name="rect">The rectangle to adjust.</param>
    /// <param name="orientation">The scrollbar orientation.</param>
    /// <param name="gripImage">The grip image.</param>
    /// <returns>The adjusted rectangle.</returns>
    /// <remarks>Also rotates the grip image if necessary.</remarks>
    private static Rectangle AdjustThumbGrip(
        Rectangle rect,
        ScrollBarOrientation orientation,
        Image gripImage)
    {
        Rectangle r = rect;

        r.Inflate(-1, -1);

        if (orientation == ScrollBarOrientation.Vertical)
        {
            r.X += 3;
            r.Y += (r.Height / 2) - (gripImage.Height / 2);
        }
        else
        {
            gripImage.RotateFlip(RotateFlipType.Rotate90FlipNone);

            r.X += (r.Width / 2) - (gripImage.Width / 2);
            r.Y += 3;
        }

        r.Width = gripImage.Width;
        r.Height = gripImage.Height;

        return r;
    }

    /// <summary>
    /// Draws the thumb.
    /// </summary>
    /// <param name="g">The <see cref="Graphics"/> used to paint.</param>
    /// <param name="rect">The rectangle in which to paint.</param>
    /// <param name="state">The <see cref="ScrollBarState"/> of the thumb.</param>
    private static void DrawThumbVertical(
        Graphics g,
        Rectangle rect,
        ScrollBarState state)
    {
        var index = state switch
        {
            ScrollBarState.Hot => 1,
            ScrollBarState.Pressed => 2,
            _ => 0
        };

        Rectangle innerRect = rect;
        innerRect.Inflate(-1, -1);

        if (innerRect.Width <= 0 || innerRect.Height <= 0)
        {
            return;
        }

        // Clear the full inner thumb before applying the split gradient. The old
        // fixed 6px halves only covered a 12px interior and could leave stale
        // vertical strips at high DPI.
        using (var brush = new SolidBrush(_thumbColors[index, 5]))
        {
            g.FillRectangle(brush, innerRect);
        }

        int leftWidth = Math.Max(1, innerRect.Width / 2);

        Rectangle r = new Rectangle(innerRect.Left, innerRect.Top, leftWidth, innerRect.Height + 1);

        // draw left gradient
        using (var brush = new LinearGradientBrush(r, _thumbColors[index, 1],
                   _thumbColors[index, 2], LinearGradientMode.Horizontal))
        {
            g.FillRectangle(brush, r);
        }

        r = new Rectangle(r.Right, innerRect.Top, Math.Max(1, innerRect.Right - r.Right), innerRect.Height + 1);

        // draw right gradient
        if (index == 0)
        {
            using var brush = new LinearGradientBrush(r, _thumbColors[index, 4],
                _thumbColors[index, 5], LinearGradientMode.Horizontal);
            brush.InterpolationColors = new ColorBlend(3)
            {
                Colors =
                [
                    _thumbColors[index, 4],
                    _thumbColors[index, 6],
                    _thumbColors[index, 5]
                ],
                Positions = [0f, .5f, 1f]
            };

            g.FillRectangle(brush, r);
        }
        else
        {
            using (var brush = new LinearGradientBrush(r, _thumbColors[index, 4],
                       _thumbColors[index, 5], LinearGradientMode.Horizontal))
            {
                g.FillRectangle(brush, r);
            }

            // draw left line
            using (var p = new Pen(_thumbColors[index, 7]))
            {
                g.DrawLine(p, innerRect.X, innerRect.Y, innerRect.X, innerRect.Bottom);
            }
        }

        // draw right line
        using (var p = new Pen(_thumbColors[index, 3]))
        {
            g.DrawLine(p, innerRect.Right, innerRect.Y, innerRect.Right, innerRect.Bottom);
        }

        using var gh = new GraphicsHint(g, PaletteGraphicsHint.AntiAlias);
        // draw border
        using (var p = new Pen(_thumbColors[index, 0]))
        {
            using (GraphicsPath path = CreateRoundPath(rect, 2f, 2f))
            {
                g.DrawPath(p, path);
            }
        }
    }

    /// <summary>
    /// Draws the thumb.
    /// </summary>
    /// <param name="g">The <see cref="Graphics"/> used to paint.</param>
    /// <param name="rect">The rectangle in which to paint.</param>
    /// <param name="state">The <see cref="ScrollBarState"/> of the thumb.</param>
    private static void DrawThumbHorizontal(
        Graphics g,
        Rectangle rect,
        ScrollBarState state)
    {
        var index = state switch
        {
            ScrollBarState.Hot => 1,
            ScrollBarState.Pressed => 2,
            _ => 0
        };

        Rectangle innerRect = rect;
        innerRect.Inflate(-1, -1);

        if (innerRect.Width <= 0 || innerRect.Height <= 0)
        {
            return;
        }

        // Clear the full inner thumb before applying the split gradient. The old
        // fixed 6px halves only covered a 12px interior and could leave stale
        // horizontal strips at high DPI.
        using (var brush = new SolidBrush(_thumbColors[index, 5]))
        {
            g.FillRectangle(brush, innerRect);
        }

        int topHeight = Math.Max(1, innerRect.Height / 2);

        Rectangle r = new Rectangle(innerRect.Left, innerRect.Top, innerRect.Width + 1, topHeight);

        // draw left gradient
        using (var brush = new LinearGradientBrush(r, _thumbColors[index, 1],
                   _thumbColors[index, 2], LinearGradientMode.Vertical))
        {
            g.FillRectangle(brush, r);
        }

        r = new Rectangle(innerRect.Left, r.Bottom, innerRect.Width + 1, Math.Max(1, innerRect.Bottom - r.Bottom));

        // draw right gradient
        if (index == 0)
        {
            using var brush = new LinearGradientBrush(r, _thumbColors[index, 4],
                _thumbColors[index, 5], LinearGradientMode.Vertical);
            brush.InterpolationColors = new ColorBlend(3)
            {
                Colors =
                [
                    _thumbColors[index, 4],
                    _thumbColors[index, 6],
                    _thumbColors[index, 5]
                ],
                Positions = [0f, .5f, 1f]
            };

            g.FillRectangle(brush, r);
        }
        else
        {
            using (var brush = new LinearGradientBrush(r, _thumbColors[index, 4],
                       _thumbColors[index, 5], LinearGradientMode.Vertical))
            {
                g.FillRectangle(brush, r);
            }

            // draw left line
            using (var p = new Pen(_thumbColors[index, 7]))
            {
                g.DrawLine(p, innerRect.X, innerRect.Y, innerRect.Right, innerRect.Y);
            }
        }

        // draw right line
        using (var p = new Pen(_thumbColors[index, 3]))
        {
            g.DrawLine(p, innerRect.X, innerRect.Bottom, innerRect.Right, innerRect.Bottom);
        }

        using var gh = new GraphicsHint(g, PaletteGraphicsHint.AntiAlias);
        // draw border
        using (var p = new Pen(_thumbColors[index, 0]))
        {
            using (GraphicsPath path = CreateRoundPath(rect, 2f, 2f))
            {
                g.DrawPath(p, path);
            }
        }
    }

    /// <summary>
    /// Draws an arrow button.
    /// </summary>
    /// <param name="g">The <see cref="Graphics"/> used to paint.</param>
    /// <param name="rect">The rectangle in which to paint.</param>
    /// <param name="state">The <see cref="ScrollBarArrowButtonState"/> of the arrow button.</param>
    /// <param name="arrowUp">true for an up arrow, false otherwise.</param>
    private static void DrawArrowButtonVertical(
        Graphics g,
        Rectangle rect,
        ScrollBarArrowButtonState state,
        bool arrowUp)
    {
        using Image chromeImage = GetArrowDownButtonChromeImage(state);
        if (arrowUp)
        {
            chromeImage.RotateFlip(RotateFlipType.Rotate180FlipNone);
        }

        g.DrawImage(chromeImage, rect);

        DropDownArrowGlyphDirection direction = arrowUp
            ? DropDownArrowGlyphDirection.Up
            : DropDownArrowGlyphDirection.Down;
        DrawArrowGlyph(g, rect, state, direction);
    }

    /// <summary>
    /// Draws an arrow button.
    /// </summary>
    /// <param name="g">The <see cref="Graphics"/> used to paint.</param>
    /// <param name="rect">The rectangle in which to paint.</param>
    /// <param name="state">The <see cref="ScrollBarArrowButtonState"/> of the arrow button.</param>
    /// <param name="arrowUp">true for an up arrow, false otherwise.</param>
    private static void DrawArrowButtonHorizontal(
        Graphics g,
        Rectangle rect,
        ScrollBarArrowButtonState state,
        bool arrowUp)
    {
        using Image chromeImage = GetArrowDownButtonChromeImage(state);
        chromeImage.RotateFlip(arrowUp ? RotateFlipType.Rotate90FlipNone : RotateFlipType.Rotate270FlipNone);

        g.DrawImage(chromeImage, rect);

        DropDownArrowGlyphDirection direction = arrowUp
            ? DropDownArrowGlyphDirection.Left
            : DropDownArrowGlyphDirection.Right;
        DrawArrowGlyph(g, rect, state, direction);
    }

    private static void DrawArrowGlyph(
        Graphics g,
        Rectangle buttonRect,
        ScrollBarArrowButtonState state,
        DropDownArrowGlyphDirection direction)
    {
        Rectangle glyphRect = GetArrowGlyphCellRect(buttonRect);
        if (glyphRect.Width <= 0 || glyphRect.Height <= 0)
        {
            return;
        }

        PaletteState paletteState = MapArrowStateToPaletteState(state);
        (Color outline, Color fill) = DropDownArrowGlyphColors.Resolve(_palette, paletteState);

        // The arrow buttons are fixed-size cells in physical pixels, so size the glyph
        // straight from the cell (no DPI-scaled drop-down metrics, which produced tiny
        // glyphs at 100% scaling). Unicode glyphs are scaled to their visible outline
        // so the arrow fills the cell instead of shrinking to the font's em padding.
        DropDownArrowGlyphCache.DrawFixedCell(g, glyphRect, outline, fill, direction);
    }

    private static Rectangle GetArrowGlyphCellRect(Rectangle buttonRect)
    {
        int size = Math.Min(buttonRect.Width, buttonRect.Height);
       
        // -6 keeps the arrow visually uniform with other glyph consumers (e.g. KryptonComboBox).
        size = Math.Max(5, size - 6);

        return new Rectangle(
            buttonRect.X + ((buttonRect.Width - size) / 2),
            buttonRect.Y + ((buttonRect.Height - size) / 2),
            size,
            size);
    }

    private static PaletteState MapArrowStateToPaletteState(ScrollBarArrowButtonState state) => state switch
    {
        ScrollBarArrowButtonState.UpDisabled or ScrollBarArrowButtonState.DownDisabled => PaletteState.Disabled,
        ScrollBarArrowButtonState.UpHot or ScrollBarArrowButtonState.DownHot => PaletteState.Tracking,
        ScrollBarArrowButtonState.UpPressed or ScrollBarArrowButtonState.DownPressed => PaletteState.Pressed,
        _ => PaletteState.Normal
    };

    /// <summary>
    /// Draws the arrow button chrome (without the chevron glyph) for the scrollbar.
    /// </summary>
    /// <param name="state">The button state.</param>
    /// <returns>The arrow button chrome as <see cref="Image"/>.</returns>
    private static Image GetArrowDownButtonChromeImage(
        ScrollBarArrowButtonState state)
    {
        var rect = new Rectangle(0, 0, 15, 17);
        var bitmap = new Bitmap(15, 17, PixelFormat.Format32bppArgb);
        bitmap.SetResolution(72f, 72f);

        using Graphics g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.None;
        g.InterpolationMode = InterpolationMode.Low;

        var index = state switch
        {
            ScrollBarArrowButtonState.UpHot or ScrollBarArrowButtonState.DownHot => 1,
            ScrollBarArrowButtonState.UpActive or ScrollBarArrowButtonState.DownActive => 0,
            ScrollBarArrowButtonState.UpPressed or ScrollBarArrowButtonState.DownPressed => 2,
            _ => -1
        };

        if (index != -1)
        {
            using (Pen p1 = new Pen(_arrowBorderColors[0]),
                   p2 = new Pen(_arrowBorderColors[1]))
            {
                g.DrawLine(p1, rect.X, rect.Y, rect.Right - 1, rect.Y);
                g.DrawLine(p2, rect.X, rect.Bottom - 1, rect.Right - 1, rect.Bottom - 1);
            }

            rect.Inflate(0, -1);

            using (var brush = new LinearGradientBrush(rect, _arrowBorderColors[2],
                       _arrowBorderColors[1], LinearGradientMode.Vertical))
            {
                var blend = new ColorBlend(3)
                {
                    Positions = [0f, .5f, 1f],
                    Colors =
                    [
                        _arrowBorderColors[2],
                        _arrowBorderColors[3],
                        _arrowBorderColors[0]
                    ]
                };

                brush.InterpolationColors = blend;

                using (var p = new Pen(brush))
                {
                    g.DrawLine(p, rect.X, rect.Y, rect.X, rect.Bottom - 1);
                    g.DrawLine(p, rect.Right - 1, rect.Y, rect.Right - 1, rect.Bottom - 1);
                }
            }

            rect.Inflate(0, 1);

            Rectangle upper = rect;
            upper.Inflate(-1, 0);
            upper.Y++;
            upper.Height = 7;

            using (var brush = new LinearGradientBrush(upper, _arrowColors[index, 2],
                       _arrowColors[index, 3], LinearGradientMode.Vertical))
            {
                g.FillRectangle(brush, upper);
            }

            upper.Inflate(-1, 0);
            upper.Height = 6;

            using (var brush = new LinearGradientBrush(upper, _arrowColors[index, 0],
                       _arrowColors[index, 1], LinearGradientMode.Vertical))
            {
                g.FillRectangle(brush, upper);
            }

            Rectangle lower = rect;
            lower.Inflate(-1, 0);
            lower.Y = 8;
            lower.Height = 8;

            using (var brush = new LinearGradientBrush(lower, _arrowColors[index, 6],
                       _arrowColors[index, 7], LinearGradientMode.Vertical))
            {
                g.FillRectangle(brush, lower);
            }

            lower.Inflate(-1, 0);

            using (var brush = new LinearGradientBrush(lower, _arrowColors[index, 4],
                       _arrowColors[index, 5], LinearGradientMode.Vertical))
            {
                g.FillRectangle(brush, lower);
            }
        }

        return bitmap;
    }

    /// <summary>
    /// Creates a rounded rectangle.
    /// </summary>
    /// <param name="r">The rectangle to create the rounded rectangle from.</param>
    /// <param name="radiusX">The x-radius.</param>
    /// <param name="radiusY">The y-radius.</param>
    /// <returns>A <see cref="GraphicsPath"/> object representing the rounded rectangle.</returns>
    private static GraphicsPath CreateRoundPath(
        Rectangle r,
        float radiusX,
        float radiusY)
    {
        // create new graphics path object
        var path = new GraphicsPath();

        // calculate radius of edges
        var d = new PointF(Math.Min(radiusX * 2, r.Width), Math.Min(radiusY * 2, r.Height));

        // make sure radius is valid
        d.X = Math.Max(1, d.X);
        d.Y = Math.Max(1, d.Y);

        // add top left arc
        path.AddArc(r.X, r.Y, d.X, d.Y, 180, 90);

        // add top right arc
        path.AddArc(r.Right - d.X, r.Y, d.X, d.Y, 270, 90);

        // add bottom right arc
        path.AddArc(r.Right - d.X, r.Bottom - d.Y, d.X, d.Y, 0, 90);

        // add bottom left arc
        path.AddArc(r.X, r.Bottom - d.Y, d.X, d.Y, 90, 90);

        // close path
        path.CloseFigure();

        return path;
    }

    #endregion

    #endregion

    #region ... Krypton ...

    /*
    //Krypton Palette Events
    private static void OnGlobalPaletteChanged(object sender, EventArgs e)
    {
        if (_palette != null)
        {
            _palette.PalettePaintInternal -= OnPalettePaint;
        }

        _palette = KryptonManager.CurrentGlobalPalette;
        _paletteRedirect.Target = _palette;

        if (_palette != null)
        {
            _palette.PalettePaintInternal += OnPalettePaint;
            //repaint with new values

            InitColors();
        }

        //Invalidate();
    }

    //Krypton Palette Events
    private static void OnPalettePaint(object sender, PaletteLayoutEventArgs e)
    {
        //Invalidate();
    }*/

    #endregion
}
