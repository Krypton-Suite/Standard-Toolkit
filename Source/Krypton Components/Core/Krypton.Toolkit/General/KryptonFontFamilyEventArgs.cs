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
/// Provides the family name and style for a font-selection change.
/// </summary>
public sealed class KryptonFontFamilyEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonFontFamilyEventArgs"/> class.
    /// </summary>
    /// <param name="familyName">Selected family name. Empty when the selection was cleared.</param>
    /// <param name="fontStyle">Style requested for <see cref="KryptonFontSelectionSource.CreateFont"/>.</param>
    public KryptonFontFamilyEventArgs(string? familyName, FontStyle fontStyle)
    {
        FamilyName = familyName ?? string.Empty;
        FontStyle = fontStyle;
    }

    /// <summary>Gets the selected family name. Empty when nothing is selected.</summary>
    public string FamilyName { get; }

    /// <summary>Gets the style that should be applied when a <see cref="Font"/> is created.</summary>
    public FontStyle FontStyle { get; }
}
