#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), tobitege et al. 2027 - 2027. All rights reserved.
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Sprite sheets used to paint one Windows XP visual-style scrollbar family.
/// </summary>
internal sealed class WindowsXPScrollBarSheets
{
    /// <summary>Initialize a new instance of the <see cref="WindowsXPScrollBarSheets"/> class.</summary>
    public WindowsXPScrollBarSheets(
        Bitmap? arrows,
        Bitmap? arrowGlyphs,
        Bitmap? arrowGlyphsSmall,
        Bitmap? shaftVertical,
        Bitmap? shaftHorizontal,
        Bitmap? thumbVertical,
        Bitmap? thumbHorizontal,
        Bitmap? gripperVertical,
        Bitmap? gripperHorizontal,
        Bitmap? sizeGrip)
    {
        Arrows = arrows;
        ArrowGlyphs = arrowGlyphs;
        ArrowGlyphsSmall = arrowGlyphsSmall;
        ShaftVertical = shaftVertical;
        ShaftHorizontal = shaftHorizontal;
        ThumbVertical = thumbVertical;
        ThumbHorizontal = thumbHorizontal;
        GripperVertical = gripperVertical;
        GripperHorizontal = gripperHorizontal;
        SizeGrip = sizeGrip;
    }

    /// <summary>Gets the 16-state arrow-button chrome sheet (17×272).</summary>
    public Bitmap? Arrows { get; }

    /// <summary>Gets the 16-state arrow glyph sheet (9×144).</summary>
    public Bitmap? ArrowGlyphs { get; }

    /// <summary>Gets the compact 16-state arrow glyph sheet (7×112).</summary>
    public Bitmap? ArrowGlyphsSmall { get; }

    /// <summary>Gets the vertical shaft sheet (17×68).</summary>
    public Bitmap? ShaftVertical { get; }

    /// <summary>Gets the horizontal shaft sheet (17×68).</summary>
    public Bitmap? ShaftHorizontal { get; }

    /// <summary>Gets the vertical thumb sheet (15×88).</summary>
    public Bitmap? ThumbVertical { get; }

    /// <summary>Gets the horizontal thumb sheet (22×60).</summary>
    public Bitmap? ThumbHorizontal { get; }

    /// <summary>Gets the vertical thumb gripper sheet (8×32).</summary>
    public Bitmap? GripperVertical { get; }

    /// <summary>Gets the horizontal thumb gripper sheet (8×32).</summary>
    public Bitmap? GripperHorizontal { get; }

    /// <summary>Gets the size-box grip sheet, or <see langword="null"/> when the theme has none.</summary>
    public Bitmap? SizeGrip { get; }

    /// <summary>Gets whether the required painting sheets are present.</summary>
    public bool IsComplete =>
        Arrows != null &&
        ArrowGlyphs != null &&
        ShaftVertical != null &&
        ShaftHorizontal != null &&
        ThumbVertical != null &&
        ThumbHorizontal != null &&
        GripperVertical != null &&
        GripperHorizontal != null;
}
