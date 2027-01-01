#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), tobitege et al. 2027 - 2027. All rights reserved.
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Paints Windows XP visual-style scrollbars from the extracted msstyles sheets.
/// Embedded has no unique sheets in <c>Krypton.Resources</c>, so that theme is drawn
/// from the active palette colours using the same part layout.
/// </summary>
internal static class WindowsXPScrollBarArt
{
    private static readonly Color GlyphChroma = Color.FromArgb(255, 0, 255);
    private const int ArrowStates = 16;
    private const int PartStates = 4;
    // luna.msstyles uses 5px sizing margins on arrow buttons and thumbs.
    private const int ThumbCap = 5;
    private const int ArrowMargin = 5;

    private static readonly WindowsXPScrollBarSheets?[] Sheets =
        new WindowsXPScrollBarSheets?[7];

    private static readonly Dictionary<Bitmap, Bitmap> PunchedChroma = new Dictionary<Bitmap, Bitmap>();

    /// <summary>Resolves the Windows XP scrollbar theme for <paramref name="control"/>.</summary>
    internal static bool TryGetTheme(Control? control, out WindowsXPScrollBarTheme theme)
    {
        for (Control? current = control; current != null; current = current.Parent)
        {
            PaletteBase? palette = null;
            if (current is VisualControlBase visual)
            {
                palette = visual.GetResolvedPalette();
            }
            else if (current is VisualPanel panel)
            {
                palette = panel.GetResolvedPalette();
            }
            else if (current is VisualForm form)
            {
                palette = form.GetResolvedPalette();
            }

            if (TryReadTheme(palette, out theme))
            {
                return true;
            }
        }

        return TryReadTheme(KryptonManager.CurrentGlobalPalette, out theme);
    }

    /// <summary>Returns whether <paramref name="palette"/> paints Windows XP chrome.</summary>
    internal static bool IsWindowsXPPalette(PaletteBase? palette) =>
        TryReadTheme(palette, out _);

    /// <summary>Draws the shaft that fills the scrollbar track.</summary>
    internal static void DrawShaft(Graphics g, Rectangle rect, ScrollBarOrientation orientation, ScrollBarState state, WindowsXPScrollBarTheme theme)
    {
        if (theme == WindowsXPScrollBarTheme.Embedded)
        {
            DrawEmbeddedShaft(g, rect, orientation, state);
            return;
        }

        WindowsXPScrollBarSheets? sheets = GetSheets(theme);
        Bitmap? shaft = orientation == ScrollBarOrientation.Vertical
            ? sheets?.ShaftVertical
            : sheets?.ShaftHorizontal;
        if (shaft == null)
        {
            DrawEmbeddedShaft(g, rect, orientation, state);
            return;
        }

        int row = PartRow(state);
        int cellHeight = Math.Max(1, shaft.Height / PartStates);
        var source = new Rectangle(0, row * cellHeight, shaft.Width, cellHeight);
        // Shaft edges are 1px; stretch only the cylinder along the bar.
        Padding margins = orientation == ScrollBarOrientation.Vertical
            ? new Padding(1, 0, 1, 0)
            : new Padding(0, 1, 0, 1);
        DrawNineSlice(g, shaft, source, rect, margins, Color.Empty);
    }

    /// <summary>Draws a thumb from the orientation-specific sheet.</summary>
    internal static void DrawThumb(Graphics g, Rectangle rect, ScrollBarState state, ScrollBarOrientation orientation, WindowsXPScrollBarTheme theme)
    {
        if (theme == WindowsXPScrollBarTheme.Embedded)
        {
            DrawEmbeddedThumb(g, rect, orientation, state);
            return;
        }

        WindowsXPScrollBarSheets? sheets = GetSheets(theme);
        Bitmap? thumb = orientation == ScrollBarOrientation.Vertical
            ? sheets?.ThumbVertical
            : sheets?.ThumbHorizontal;
        if (thumb == null)
        {
            DrawEmbeddedThumb(g, rect, orientation, state);
            return;
        }

        int row = PartRow(state);
        int cellHeight = Math.Max(1, thumb.Height / PartStates);
        var source = new Rectangle(0, row * cellHeight, thumb.Width, cellHeight);
        Rectangle dest = ThumbPaintRect(rect, orientation);
        DrawNineSlice(g, thumb, source, dest, new Padding(ThumbCap), Color.Empty);
    }

    /// <summary>Draws the thumb gripper when the thumb is large enough to hold it.</summary>
    internal static void DrawGripper(Graphics g, Rectangle thumbRect, ScrollBarState state, ScrollBarOrientation orientation, WindowsXPScrollBarTheme theme)
    {
        if (theme == WindowsXPScrollBarTheme.Embedded)
        {
            DrawEmbeddedGripper(g, thumbRect, orientation, state);
            return;
        }

        WindowsXPScrollBarSheets? sheets = GetSheets(theme);
        Bitmap? gripper = orientation == ScrollBarOrientation.Vertical
            ? sheets?.GripperVertical
            : sheets?.GripperHorizontal;
        if (gripper == null)
        {
            DrawEmbeddedGripper(g, thumbRect, orientation, state);
            return;
        }

        int cellHeight = Math.Max(1, gripper.Height / PartStates);
        Rectangle paintRect = ThumbPaintRect(thumbRect, orientation);
        if (paintRect.Width < gripper.Width + 2 || paintRect.Height < cellHeight + 2)
        {
            return;
        }

        var dest = new Rectangle(
            paintRect.X + ((paintRect.Width - gripper.Width) / 2),
            paintRect.Y + ((paintRect.Height - cellHeight) / 2),
            gripper.Width,
            cellHeight);
        DrawStretchedCell(g, PunchMagenta(gripper), PartRow(state), PartStates, dest, Color.Empty);
    }

    /// <summary>Draws one arrow button, including its directional glyph.</summary>
    internal static void DrawArrowButton(
        Graphics g,
        Rectangle rect,
        ScrollBarArrowButtonState state,
        bool arrowUp,
        ScrollBarOrientation orientation,
        WindowsXPScrollBarTheme theme)
    {
        int slice = ArrowSlice(state, arrowUp, orientation);
        if (theme == WindowsXPScrollBarTheme.Embedded)
        {
            DrawEmbeddedArrow(g, rect, state, arrowUp, orientation);
            return;
        }

        WindowsXPScrollBarSheets? sheets = GetSheets(theme);
        if (sheets?.Arrows == null)
        {
            DrawEmbeddedArrow(g, rect, state, arrowUp, orientation);
            return;
        }

        int cellHeight = Math.Max(1, sheets.Arrows.Height / ArrowStates);
        var source = new Rectangle(0, slice * cellHeight, sheets.Arrows.Width, cellHeight);
        DrawNineSlice(g, sheets.Arrows, source, rect, new Padding(ArrowMargin), Color.Empty);

        bool small = Math.Min(rect.Width, rect.Height) < 16;
        Bitmap? glyphs = small && sheets.ArrowGlyphsSmall != null
            ? sheets.ArrowGlyphsSmall
            : sheets.ArrowGlyphs;
        if (glyphs == null)
        {
            return;
        }

        glyphs = PunchMagenta(glyphs);
        int glyphHeight = Math.Max(1, glyphs.Height / ArrowStates);
        var glyphDest = new Rectangle(
            rect.X + ((rect.Width - glyphs.Width) / 2),
            rect.Y + ((rect.Height - glyphHeight) / 2),
            glyphs.Width,
            glyphHeight);
        DrawStretchedCell(g, glyphs, slice, ArrowStates, glyphDest, Color.Empty);
    }

    /// <summary>Draws the size-box corner. Falls back to a shaft-coloured fill.</summary>
    internal static void DrawSizeGrip(Graphics g, Rectangle rect, WindowsXPScrollBarTheme theme, bool enabled)
    {
        WindowsXPScrollBarSheets? sheets = theme == WindowsXPScrollBarTheme.Embedded
            ? null
            : GetSheets(theme);
        Bitmap? grip = sheets?.SizeGrip;
        if (grip != null)
        {
            int states = grip.Width >= grip.Height * 2 ? 2 : 1;
            int index = enabled ? 0 : Math.Min(1, states - 1);
            int cellWidth = Math.Max(1, grip.Width / states);
            var source = new Rectangle(index * cellWidth, 0, cellWidth, grip.Height);
            DrawImageCell(g, grip, source, rect, Color.Empty);
            return;
        }

        DrawShaft(g, rect, ScrollBarOrientation.Vertical, enabled ? ScrollBarState.Normal : ScrollBarState.Disabled, theme);
        DrawEmbeddedGripper(g, rect, ScrollBarOrientation.Vertical, enabled ? ScrollBarState.Normal : ScrollBarState.Disabled);
    }

    /// <summary>Maps a thumb or shaft state onto a four-row sheet.</summary>
    internal static int PartRow(ScrollBarState state) => state switch
    {
        ScrollBarState.Hot or ScrollBarState.Active => 1,
        ScrollBarState.Pressed => 2,
        ScrollBarState.Disabled => 3,
        _ => 0
    };

    /// <summary>Maps an arrow button onto the 16-row UxTheme sheet.</summary>
    internal static int ArrowSlice(ScrollBarArrowButtonState state, bool arrowUp, ScrollBarOrientation orientation)
    {
        int direction;
        if (orientation == ScrollBarOrientation.Vertical)
        {
            direction = arrowUp ? 0 : 1;
        }
        else
        {
            direction = arrowUp ? 2 : 3;
        }

        int stateIndex = state switch
        {
            ScrollBarArrowButtonState.UpHot or ScrollBarArrowButtonState.DownHot => 1,
            ScrollBarArrowButtonState.UpPressed or ScrollBarArrowButtonState.DownPressed => 2,
            ScrollBarArrowButtonState.UpDisabled or ScrollBarArrowButtonState.DownDisabled => 3,
            _ => 0
        };

        return (direction * 4) + stateIndex;
    }

    private static bool TryReadTheme(PaletteBase? palette, out WindowsXPScrollBarTheme theme)
    {
        PaletteBase? current = palette;
        for (int depth = 0; current != null && depth < 8; depth++)
        {
            if (current is IWindowsXPSpriteTheme sprite)
            {
                theme = (WindowsXPScrollBarTheme)(int)sprite.Theme;
                return true;
            }

            if (current is IWindowsXPLunaScheme luna)
            {
                theme = (WindowsXPScrollBarTheme)(int)luna.Scheme;
                return true;
            }

            IRenderer renderer = current.GetRenderer();
            if (renderer is RenderWindowsXPEmbedded)
            {
                theme = WindowsXPScrollBarTheme.Embedded;
                return true;
            }

            if (renderer is RenderWindowsXPLuna)
            {
                theme = WindowsXPScrollBarTheme.LunaBlue;
                return true;
            }

            if (renderer is RenderWindowsXPRoyaleNoir)
            {
                theme = WindowsXPScrollBarTheme.RoyaleNoir;
                return true;
            }

            if (renderer is RenderWindowsXPRoyale)
            {
                theme = WindowsXPScrollBarTheme.Royale;
                return true;
            }

            if (renderer is RenderWindowsXPZune)
            {
                theme = WindowsXPScrollBarTheme.Zune;
                return true;
            }

            current = current is KryptonCustomPaletteBase custom ? custom.BasePalette : null;
        }

        theme = default;
        return false;
    }

    private static WindowsXPScrollBarSheets? GetSheets(WindowsXPScrollBarTheme theme)
    {
        int index = (int)theme;
        if (index < 0 || index >= Sheets.Length)
        {
            return null;
        }

        if (Sheets[index] == null)
        {
            Sheets[index] = WindowsXPThemeResourceBridge.GetScrollBarSheets(theme);
        }

        return Sheets[index];
    }

    private static void DrawEmbeddedShaft(Graphics g, Rectangle rect, ScrollBarOrientation orientation, ScrollBarState state)
    {
        PaletteBase palette = KryptonManager.CurrentGlobalPalette;
        Color fill = palette.GetBackColor1(PaletteBackStyle.PanelClient, StateToPalette(state));
        if (fill.IsEmpty)
        {
            fill = Color.FromArgb(242, 244, 250);
        }

        using (var brush = new SolidBrush(fill))
        {
            g.FillRectangle(brush, rect);
        }

        Color edge = palette.GetBorderColor1(PaletteBorderStyle.ControlClient, PaletteState.Normal);
        if (edge.IsEmpty)
        {
            edge = Color.FromArgb(168, 191, 234);
        }

        using var pen = new Pen(edge);
        if (orientation == ScrollBarOrientation.Vertical)
        {
            g.DrawLine(pen, rect.Left, rect.Top, rect.Left, rect.Bottom - 1);
            g.DrawLine(pen, rect.Right - 1, rect.Top, rect.Right - 1, rect.Bottom - 1);
        }
        else
        {
            g.DrawLine(pen, rect.Left, rect.Top, rect.Right - 1, rect.Top);
            g.DrawLine(pen, rect.Left, rect.Bottom - 1, rect.Right - 1, rect.Bottom - 1);
        }
    }

    private static void DrawEmbeddedThumb(Graphics g, Rectangle rect, ScrollBarOrientation orientation, ScrollBarState state)
    {
        PaletteBase palette = KryptonManager.CurrentGlobalPalette;
        PaletteState paletteState = StateToPalette(state);
        Color start = palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, paletteState);
        Color end = palette.GetBackColor2(PaletteBackStyle.ButtonStandalone, paletteState);
        Color border = palette.GetBorderColor1(PaletteBorderStyle.ButtonStandalone, paletteState);
        if (start.IsEmpty)
        {
            start = Color.FromArgb(62, 157, 232);
        }

        if (end.IsEmpty)
        {
            end = WindowsXPRenderHelper.Lighten(start, 0.25f);
        }

        if (border.IsEmpty)
        {
            border = Color.FromArgb(133, 135, 140);
        }

        LinearGradientMode mode = orientation == ScrollBarOrientation.Vertical
            ? LinearGradientMode.Horizontal
            : LinearGradientMode.Vertical;
        using (var brush = new LinearGradientBrush(rect, start, end, mode))
        {
            g.FillRectangle(brush, rect);
        }

        using var pen = new Pen(border);
        g.DrawRectangle(pen, rect.X, rect.Y, Math.Max(0, rect.Width - 1), Math.Max(0, rect.Height - 1));
    }

    private static void DrawEmbeddedGripper(Graphics g, Rectangle thumbRect, ScrollBarOrientation orientation, ScrollBarState state)
    {
        Color dark = state == ScrollBarState.Disabled
            ? Color.FromArgb(181, 180, 184)
            : Color.FromArgb(255, 255, 255);
        Color light = Color.FromArgb(220, 223, 228);
        int cx = thumbRect.X + (thumbRect.Width / 2);
        int cy = thumbRect.Y + (thumbRect.Height / 2);
        using var darkPen = new Pen(dark);
        using var lightPen = new Pen(light);
        if (orientation == ScrollBarOrientation.Vertical)
        {
            if (thumbRect.Height < 12)
            {
                return;
            }

            for (int i = -3; i <= 3; i += 2)
            {
                g.DrawLine(darkPen, cx - 3, cy + i, cx + 3, cy + i);
                g.DrawLine(lightPen, cx - 3, cy + i + 1, cx + 3, cy + i + 1);
            }
        }
        else
        {
            if (thumbRect.Width < 12)
            {
                return;
            }

            for (int i = -3; i <= 3; i += 2)
            {
                g.DrawLine(darkPen, cx + i, cy - 3, cx + i, cy + 3);
                g.DrawLine(lightPen, cx + i + 1, cy - 3, cx + i + 1, cy + 3);
            }
        }
    }

    private static void DrawEmbeddedArrow(
        Graphics g,
        Rectangle rect,
        ScrollBarArrowButtonState state,
        bool arrowUp,
        ScrollBarOrientation orientation)
    {
        PaletteBase palette = KryptonManager.CurrentGlobalPalette;
        PaletteState paletteState = state switch
        {
            ScrollBarArrowButtonState.UpDisabled or ScrollBarArrowButtonState.DownDisabled => PaletteState.Disabled,
            ScrollBarArrowButtonState.UpHot or ScrollBarArrowButtonState.DownHot => PaletteState.Tracking,
            ScrollBarArrowButtonState.UpPressed or ScrollBarArrowButtonState.DownPressed => PaletteState.Pressed,
            _ => PaletteState.Normal
        };

        Color fill = palette.GetBackColor1(PaletteBackStyle.ButtonStandalone, paletteState);
        Color border = palette.GetBorderColor1(PaletteBorderStyle.ButtonStandalone, paletteState);
        if (fill.IsEmpty)
        {
            fill = Color.FromArgb(235, 233, 237);
        }

        if (border.IsEmpty)
        {
            border = Color.FromArgb(133, 135, 140);
        }

        using (var brush = new SolidBrush(fill))
        {
            g.FillRectangle(brush, rect);
        }

        using (var pen = new Pen(border))
        {
            g.DrawRectangle(pen, rect.X, rect.Y, Math.Max(0, rect.Width - 1), Math.Max(0, rect.Height - 1));
        }

        Color glyph = paletteState == PaletteState.Disabled
            ? Color.FromArgb(181, 180, 184)
            : Color.FromArgb(80, 80, 80);
        DrawEmbeddedGlyph(g, rect, glyph, arrowUp, orientation);
    }

    private static void DrawEmbeddedGlyph(Graphics g, Rectangle rect, Color color, bool arrowUp, ScrollBarOrientation orientation)
    {
        int cx = rect.X + (rect.Width / 2);
        int cy = rect.Y + (rect.Height / 2);
        Point[] points;
        if (orientation == ScrollBarOrientation.Vertical)
        {
            points = arrowUp
                ? new[] { new Point(cx, cy - 3), new Point(cx - 4, cy + 2), new Point(cx + 4, cy + 2) }
                : new[] { new Point(cx, cy + 3), new Point(cx - 4, cy - 2), new Point(cx + 4, cy - 2) };
        }
        else
        {
            points = arrowUp
                ? new[] { new Point(cx - 3, cy), new Point(cx + 2, cy - 4), new Point(cx + 2, cy + 4) }
                : new[] { new Point(cx + 3, cy), new Point(cx - 2, cy - 4), new Point(cx - 2, cy + 4) };
        }

        using var brush = new SolidBrush(color);
        g.FillPolygon(brush, points);
    }

    private static PaletteState StateToPalette(ScrollBarState state) => state switch
    {
        ScrollBarState.Disabled => PaletteState.Disabled,
        ScrollBarState.Hot or ScrollBarState.Active => PaletteState.Tracking,
        ScrollBarState.Pressed => PaletteState.Pressed,
        _ => PaletteState.Normal
    };

    /// <summary>
    /// Insets a thumb by the Luna shaft edge so the cylinder stays visible.
    /// Official vertical thumbs are 15px on a 17px shaft; the same 1px edge is kept
    /// when the control is thicker than the native sheet.
    /// </summary>
    private static Rectangle ThumbPaintRect(Rectangle rect, ScrollBarOrientation orientation)
    {
        int thickness = orientation == ScrollBarOrientation.Vertical ? rect.Width : rect.Height;
        int inset = Math.Max(1, (int)Math.Round(thickness / 17.0));
        if (orientation == ScrollBarOrientation.Vertical)
        {
            if (rect.Width > inset * 2)
            {
                return new Rectangle(rect.X + inset, rect.Y, rect.Width - (inset * 2), rect.Height);
            }
        }
        else if (rect.Height > inset * 2)
        {
            return new Rectangle(rect.X, rect.Y + inset, rect.Width, rect.Height - (inset * 2));
        }

        return rect;
    }

    /// <summary>Returns a 32bpp copy of <paramref name="source"/> with magenta replaced by transparency.</summary>
    private static Bitmap PunchMagenta(Bitmap source)
    {
        if (PunchedChroma.TryGetValue(source, out Bitmap? cached) && cached != null)
        {
            return cached;
        }

        var punched = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppArgb);
        for (int y = 0; y < source.Height; y++)
        {
            for (int x = 0; x < source.Width; x++)
            {
                Color color = source.GetPixel(x, y);
                punched.SetPixel(x, y, color.R == GlyphChroma.R && color.G == GlyphChroma.G && color.B == GlyphChroma.B
                    ? Color.Transparent
                    : Color.FromArgb(255, color.R, color.G, color.B));
            }
        }

        PunchedChroma[source] = punched;
        return punched;
    }

    private static void DrawStretchedCell(Graphics g, Bitmap sheet, int row, int states, Rectangle dest, Color chroma)
    {
        int cellHeight = Math.Max(1, sheet.Height / states);
        int index = WindowsXPRenderHelper.Clamp(row, 0, states - 1);
        var source = new Rectangle(0, index * cellHeight, sheet.Width, cellHeight);
        DrawImageCell(g, sheet, source, dest, chroma);
    }

    private static void DrawNineSlice(Graphics g, Bitmap sheet, Rectangle source, Rectangle dest, Padding margins, Color chroma)
    {
        if (dest.Width <= 0 || dest.Height <= 0)
        {
            return;
        }

        int left = Math.Min(margins.Left, source.Width / 2);
        int right = Math.Min(margins.Right, source.Width / 2);
        int top = Math.Min(margins.Top, source.Height / 2);
        int bottom = Math.Min(margins.Bottom, source.Height / 2);
        // Native 17px XP chrome must blit 1:1; slicing a same-size cell can seam the edges.
        if ((dest.Width == source.Width && dest.Height == source.Height)
            || dest.Width <= left + right
            || dest.Height <= top + bottom)
        {
            DrawImageCell(g, sheet, source, dest, chroma);
            return;
        }

        DrawImageCell(g, sheet, new Rectangle(source.X, source.Y, left, top), new Rectangle(dest.X, dest.Y, left, top), chroma);
        DrawImageCell(g, sheet, new Rectangle(source.Right - right, source.Y, right, top), new Rectangle(dest.Right - right, dest.Y, right, top), chroma);
        DrawImageCell(g, sheet, new Rectangle(source.X, source.Bottom - bottom, left, bottom), new Rectangle(dest.X, dest.Bottom - bottom, left, bottom), chroma);
        DrawImageCell(g, sheet, new Rectangle(source.Right - right, source.Bottom - bottom, right, bottom), new Rectangle(dest.Right - right, dest.Bottom - bottom, right, bottom), chroma);

        DrawImageCell(g, sheet, new Rectangle(source.X + left, source.Y, source.Width - left - right, top), new Rectangle(dest.X + left, dest.Y, dest.Width - left - right, top), chroma);
        DrawImageCell(g, sheet, new Rectangle(source.X + left, source.Bottom - bottom, source.Width - left - right, bottom), new Rectangle(dest.X + left, dest.Bottom - bottom, dest.Width - left - right, bottom), chroma);
        DrawImageCell(g, sheet, new Rectangle(source.X, source.Y + top, left, source.Height - top - bottom), new Rectangle(dest.X, dest.Y + top, left, dest.Height - top - bottom), chroma);
        DrawImageCell(g, sheet, new Rectangle(source.Right - right, source.Y + top, right, source.Height - top - bottom), new Rectangle(dest.Right - right, dest.Y + top, right, dest.Height - top - bottom), chroma);
        DrawImageCell(g, sheet, new Rectangle(source.X + left, source.Y + top, source.Width - left - right, source.Height - top - bottom), new Rectangle(dest.X + left, dest.Y + top, dest.Width - left - right, dest.Height - top - bottom), chroma);
    }

    private static void DrawImageCell(Graphics g, Bitmap sheet, Rectangle source, Rectangle dest, Color chroma)
    {
        if (source.Width <= 0 || source.Height <= 0 || dest.Width <= 0 || dest.Height <= 0)
        {
            return;
        }

        var interpolation = g.InterpolationMode;
        var offset = g.PixelOffsetMode;
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.None;
        if (chroma.IsEmpty)
        {
            g.DrawImage(sheet, dest, source, GraphicsUnit.Pixel);
        }
        else
        {
            using var attributes = new ImageAttributes();
            attributes.SetColorKey(chroma, chroma);
            g.DrawImage(sheet, dest, source.X, source.Y, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
        }

        g.InterpolationMode = interpolation;
        g.PixelOffsetMode = offset;
    }
}
