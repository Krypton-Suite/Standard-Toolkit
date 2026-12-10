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
/// The styles offered by <c>KryptonFontStyleComboBox</c> and <c>KryptonFontStyleRibbonComboBox</c>.
/// </summary>
public static class KryptonFontStyleChoices
{
    private static readonly FontStyle[] _styles =
    {
        FontStyle.Regular,
        FontStyle.Bold,
        FontStyle.Italic,
        FontStyle.Bold | FontStyle.Italic,
        FontStyle.Underline,
        FontStyle.Strikeout
    };

    private static readonly string[] _names =
    {
        @"Regular",
        @"Bold",
        @"Italic",
        @"Bold Italic",
        @"Underline",
        @"Strikeout"
    };

    /// <summary>Gets the number of styles in the list.</summary>
    public static int Count => _styles.Length;

    /// <summary>Gets the style at <paramref name="index"/>.</summary>
    /// <param name="index">Zero-based index.</param>
    public static FontStyle StyleAt(int index)
    {
        if (index < 0 || index >= _styles.Length)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(index), index, @"Style index is outside the choice list.");
        }

        return _styles[index];
    }

    /// <summary>Gets the display name at <paramref name="index"/>.</summary>
    /// <param name="index">Zero-based index.</param>
    public static string TextAt(int index)
    {
        if (index < 0 || index >= _names.Length)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(index), index, @"Style index is outside the choice list.");
        }

        return _names[index];
    }

    /// <summary>Finds <paramref name="style"/> in the choice list.</summary>
    /// <param name="style">Style to find. Combined values must match exactly.</param>
    /// <returns>The index, or -1 when the style is not one of the choices.</returns>
    public static int IndexOf(FontStyle style)
    {
        for (int i = 0; i < _styles.Length; i++)
        {
            if (_styles[i] == style)
            {
                return i;
            }
        }

        return -1;
    }
}
