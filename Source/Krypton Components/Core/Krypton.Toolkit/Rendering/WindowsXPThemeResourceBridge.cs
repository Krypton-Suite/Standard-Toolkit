#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), tobitege et al. 2026 - 2027. All rights reserved.
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Bridges Windows XP theme renderers to the strongly typed bitmaps in <c>Krypton.Resources</c>.
/// </summary>
internal static partial class WindowsXPThemeResourceBridge
{
    internal static Bitmap? LunaButton => WindowsXPLunaImageResources.Button;

    internal static Bitmap? EmbeddedButton => WindowsXPEmbeddedImageResources.Button;

    internal static Bitmap? RoyaleButton => WindowsXPRoyaleImageResources.Button;

    internal static Bitmap? RoyaleNoirButton => WindowsXPRoyaleNoirImageResources.DARKROYALEBUTTONBmp;

    internal static Bitmap? ZuneButton => WindowsXPZuneImageResources.Button;

    /// <summary>Loads the scrollbar sprite sheets for one Windows XP theme.</summary>
    /// <param name="theme">Theme whose sheets should be returned.</param>
    /// <returns>The matching sheets for <paramref name="theme"/>.</returns>
    internal static WindowsXPScrollBarSheets? GetScrollBarSheets(WindowsXPScrollBarTheme theme)
    {
        switch (theme)
        {
            case WindowsXPScrollBarTheme.LunaOlive:
                return new WindowsXPScrollBarSheets(
                    WindowsXPLunaImageResources.HOMESTEADSCROLLARROWSBmp,
                    WindowsXPLunaImageResources.HOMESTEADSCROLLARROWGLYPHSBmp,
                    WindowsXPLunaImageResources.HOMESTEADSCROLLARROWGLYPHSSMALLBmp,
                    WindowsXPLunaImageResources.HOMESTEADSCROLLSHAFTVERTICALBmp,
                    WindowsXPLunaImageResources.HOMESTEADSCROLLSHAFTHORIZONTALBmp,
                    WindowsXPLunaImageResources.HOMESTEADSCROLLTHUMBVERTICALBmp,
                    WindowsXPLunaImageResources.HOMESTEADSCROLLTHUMBHORIZONTALBmp,
                    WindowsXPLunaImageResources.HOMESTEADSCROLLTHUMBGRIPPERVERTICALBmp,
                    WindowsXPLunaImageResources.HOMESTEADSCROLLTHUMBGRIPPERHORIZONTALBmp,
                    WindowsXPLunaImageResources.HOMESTEADResizegrip2Bmp);
            case WindowsXPScrollBarTheme.LunaSilver:
                return new WindowsXPScrollBarSheets(
                    WindowsXPLunaImageResources.METALLICSCROLLARROWSBmp,
                    WindowsXPLunaImageResources.METALLICSCROLLARROWGLYPHSBmp,
                    WindowsXPLunaImageResources.METALLICSCROLLARROWGLYPHSSMALLBmp,
                    WindowsXPLunaImageResources.METALLICSCROLLSHAFTVERTICALBmp,
                    WindowsXPLunaImageResources.METALLICSCROLLSHAFTHORIZONTALBmp,
                    WindowsXPLunaImageResources.METALLICSCROLLTHUMBVERTICALBmp,
                    WindowsXPLunaImageResources.METALLICSCROLLTHUMBHORIZONTALBmp,
                    WindowsXPLunaImageResources.METALLICSCROLLTHUMBGRIPPERVERTICALBmp,
                    WindowsXPLunaImageResources.METALLICSCROLLTHUMBGRIPPERHORIZONTALBmp,
                    WindowsXPLunaImageResources.METALLICResizegrip2Bmp);
            case WindowsXPScrollBarTheme.Royale:
                // Royale button chrome already loads ROYALE* sheets from the Royale Noir resource set.
                return new WindowsXPScrollBarSheets(
                    WindowsXPRoyaleNoirImageResources.ROYALESCROLLARROWSBmp,
                    WindowsXPRoyaleNoirImageResources.ROYALESCROLLARROWGLYPHSBmp,
                    WindowsXPRoyaleNoirImageResources.ROYALESCROLLARROWGLYPHSSMALLBmp,
                    WindowsXPRoyaleNoirImageResources.ROYALESCROLLSHAFTVERTICALBmp,
                    WindowsXPRoyaleNoirImageResources.ROYALESCROLLSHAFTHORIZONTALBmp,
                    WindowsXPRoyaleNoirImageResources.ROYALESCROLLTHUMBVERTICALBmp,
                    WindowsXPRoyaleNoirImageResources.ROYALESCROLLTHUMBHORIZONTALBmp,
                    WindowsXPRoyaleNoirImageResources.ROYALESCROLLTHUMBGRIPPERVERTICALBmp,
                    WindowsXPRoyaleNoirImageResources.ROYALESCROLLTHUMBGRIPPERHORIZONTALBmp,
                    WindowsXPRoyaleNoirImageResources.ROYALEResizegrip2Bmp);
            case WindowsXPScrollBarTheme.RoyaleNoir:
                return new WindowsXPScrollBarSheets(
                    WindowsXPRoyaleNoirImageResources.DARKROYALESCROLLARROWSBmp,
                    WindowsXPRoyaleNoirImageResources.DARKROYALESCROLLARROWGLYPHSBmp,
                    WindowsXPRoyaleNoirImageResources.DARKROYALESCROLLARROWGLYPHSSMALLBmp,
                    WindowsXPRoyaleNoirImageResources.DARKROYALESCROLLSHAFTVERTICALBmp,
                    WindowsXPRoyaleNoirImageResources.DARKROYALESCROLLSHAFTHORIZONTALBmp,
                    WindowsXPRoyaleNoirImageResources.DARKROYALESCROLLTHUMBVERTICALBmp,
                    WindowsXPRoyaleNoirImageResources.DARKROYALESCROLLTHUMBHORIZONTALBmp,
                    WindowsXPRoyaleNoirImageResources.DARKROYALESCROLLTHUMBGRIPPERVERTICALBmp,
                    WindowsXPRoyaleNoirImageResources.DARKROYALESCROLLTHUMBGRIPPERHORIZONTALBmp,
                    WindowsXPRoyaleNoirImageResources.DARKROYALEResizegrip2Bmp);
            case WindowsXPScrollBarTheme.Zune:
                return new WindowsXPScrollBarSheets(
                    WindowsXPZuneImageResources.Scrollarrows,
                    WindowsXPZuneImageResources.Scrollarrowglyphs,
                    WindowsXPZuneImageResources.Scrollarrowglyphssmall,
                    WindowsXPZuneImageResources.Scrollshaftvertical,
                    WindowsXPZuneImageResources.Scrollshafthorizontal,
                    WindowsXPZuneImageResources.Scrollthumbvertical,
                    WindowsXPZuneImageResources.Scrollthumbhorizontal,
                    WindowsXPZuneImageResources.Scrollthumbgrippervertical,
                    WindowsXPZuneImageResources.Scrollthumbgripperhorizontal,
                    null);
            case WindowsXPScrollBarTheme.Embedded:
                return new WindowsXPScrollBarSheets(
                    WindowsXPEmbeddedImageResources.ScrollArrows,
                    WindowsXPEmbeddedImageResources.ScrollArrowGlyphs,
                    WindowsXPEmbeddedImageResources.SCROLLARROWGLYPHSSMALLBmp,
                    WindowsXPEmbeddedImageResources.SCROLLSHAFTVERTICALBmp,
                    WindowsXPEmbeddedImageResources.SCROLLSHAFTHORIZONTALBmp,
                    WindowsXPEmbeddedImageResources.ScrollThumbVertical,
                    WindowsXPEmbeddedImageResources.ScrollThumbHorizontal,
                    WindowsXPEmbeddedImageResources.SCROLLTHUMBGRIPPERVERTICALBmp,
                    WindowsXPEmbeddedImageResources.SCROLLTHUMBGRIPPERHORIZONTALBmp,
                    WindowsXPEmbeddedImageResources.ResizeGrip2);
            default:
                return new WindowsXPScrollBarSheets(
                    WindowsXPLunaImageResources.ScrollArrows,
                    WindowsXPLunaImageResources.ScrollArrowGlyphs,
                    WindowsXPLunaImageResources.SCROLLARROWGLYPHSSMALLBmp,
                    WindowsXPLunaImageResources.SCROLLSHAFTVERTICALBmp,
                    WindowsXPLunaImageResources.SCROLLSHAFTHORIZONTALBmp,
                    WindowsXPLunaImageResources.ScrollThumbVertical,
                    WindowsXPLunaImageResources.ScrollThumbHorizontal,
                    WindowsXPLunaImageResources.SCROLLTHUMBGRIPPERVERTICALBmp,
                    WindowsXPLunaImageResources.SCROLLTHUMBGRIPPERHORIZONTALBmp,
                    WindowsXPLunaImageResources.ResizeGrip2);
        }
    }

    /// <summary>
    /// Draws a vertically stacked XP theme sprite state (typically five states).
    /// </summary>
    internal static void DrawSpriteSlice(Graphics graphics, Bitmap? sprite, Rectangle destination, int state, int states)
    {
        if (graphics == null || sprite == null || destination.Width <= 0 || destination.Height <= 0 || states <= 0)
        {
            return;
        }

        var sourceHeight = Math.Max(1, sprite.Height / states);
        var index = WindowsXPRenderHelper.Clamp(state, 0, states - 1);
        var source = new Rectangle(0, index * sourceHeight, sprite.Width, sourceHeight);
        var interpolation = graphics.InterpolationMode;
        var pixelOffset = graphics.PixelOffsetMode;
        graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        graphics.PixelOffsetMode = PixelOffsetMode.Half;
        graphics.DrawImage(sprite, destination, source, GraphicsUnit.Pixel);
        graphics.InterpolationMode = interpolation;
        graphics.PixelOffsetMode = pixelOffset;
    }
}
