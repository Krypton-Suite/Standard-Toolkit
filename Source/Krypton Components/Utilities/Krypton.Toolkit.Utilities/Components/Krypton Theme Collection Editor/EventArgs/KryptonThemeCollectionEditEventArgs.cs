#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>
/// Data for <see cref="VisualKryptonThemeCollectionEditorForm.ThemeEditRequested"/>.
/// </summary>
public class KryptonThemeCollectionEditEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonThemeCollectionEditEventArgs"/> class.
    /// </summary>
    /// <param name="collectionPath">Collection file that contains the theme.</param>
    /// <param name="themeName">Theme name to open. For a directory archive this is the theme inside the stored file, not the stored path.</param>
    public KryptonThemeCollectionEditEventArgs(string collectionPath, string themeName)
    {
        CollectionPath = collectionPath;
        ThemeName = themeName;
    }

    /// <summary>
    /// Gets the collection file path.
    /// </summary>
    public string CollectionPath { get; }

    /// <summary>
    /// Gets the theme name the host should open.
    /// </summary>
    public string ThemeName { get; }

    /// <summary>
    /// Gets or sets whether the host did not open the theme. The collection is left unchanged.
    /// </summary>
    public bool Cancel { get; set; }
}