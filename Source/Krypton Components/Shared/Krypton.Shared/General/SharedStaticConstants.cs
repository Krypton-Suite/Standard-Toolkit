#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Shared;

public class SharedStaticConstants
{
    /// <summary>The empty color</summary>
    public static Color EMPTY_COLOR = Color.Empty;

    /// <summary>The default date and time value</summary>
    public static DateTime DEFAULT_DATE_TIME_VALUE = DateTime.Now;

    /// <summary>The default UAC shield icon custom size</summary>
    public static Size DEFAULT_UAC_SHIELD_ICON_CUSTOM_SIZE = new Size(16, 16);

    /// <summary>The default use stack trace</summary>
    internal const bool DEFAULT_USE_STACK_TRACE = true;

    /// <summary>The default use exception message</summary>
    internal const bool DEFAULT_USE_EXCEPTION_MESSAGE = true;

    /// <summary>The default use inner exception</summary>
    internal const bool DEFAULT_USE_INNER_EXCEPTION = true;

    /// <summary>The default toggle switch animation speed</summary>
    internal const int DEFAULT_TOGGLE_SWITCH_ANIMATION_SPEED = 10;

    /// Used for 'Material' themes
    public const float DEFAULT_MATERIAL_THEME_CORNER_ROUNDING_VALUE = -1f;

    /// Used for the default control corners
    public const float DEFAULT_PRIMARY_CORNER_ROUNDING_VALUE = -1f;

    /// <summary>The standard UAC shield icon ID in imageres.dll</summary>
    public const int UAC_SHIELD_ICON_ID = (int)ImageresIconID.Shield;

    /// <summary>The alternative UAC shield icon ID in imageres.dll</summary>
    public const int UAC_SHIELD_ICON_ID_ALT = (int)ImageresIconID.ShieldAlt;

    /// <summary>
    /// The command-link arrow icon resource ID in <c>shell32.dll</c>.
    /// Present on Windows 10 and later; missing or mapped differently on Windows 7 / 8 / 8.1.
    /// </summary>
    public const int COMMAND_LINK_ARROW_ICON_ID = 16805;

    /// <summary>The global button padding</summary>
    public const int GLOBAL_BUTTON_PADDING = 10;

    /// <summary>The default countdown interval</summary>
    internal const int DEFAULT_COUNTDOWN_INTERVAL = 1000;

    /// <summary>The default countdown value</summary>
    internal const int DEFAULT_COUNTDOWN_VALUE = 60;

    /// <summary>The default padding</summary>
    internal const int DEFAULT_PADDING = 10;

    /// <summary>The current supported palette version</summary>
    public const int CURRENT_SUPPORTED_PALETTE_VERSION = 23;

    /// <summary>The default rafting ribbon tab background gradient</summary>
    public const float DEFAULT_RAFTING_RIBBON_TAB_BACKGROUND_GRADIENT = 90F;

    /// <summary>Windows convention for positioning windows off-screen (e.g. to hide them). Used when placing windows so they are not visible.</summary>
    public const int OFF_SCREEN_POSITION = -32000;

    /// <summary>The latest emoji list URL</summary>
    public const string DEFAULT_LATEST_EMOJI_LIST_URL = @"https://unicode.org/Public/emoji/latest/emoji-test.txt";

    /// <summary>The public emoji list URL</summary>
    public const string DEFAULT_PUBLIC_EMOJI_LIST_URL = @"https://unicode.org/Public/draft/emoji/emoji-test.txt";

    /// <summary>The required toolbar image count</summary>
    public const int REQUIRED_TOOLBAR_IMAGE_COUNT = 14;

    /// <summary>
    /// Container version written into single-theme and kind-2 KPLT <c>.ktheme</c> files.
    /// </summary>
    /// <remarks>
    /// This is the KPLT envelope version, not <see cref="CURRENT_SUPPORTED_PALETTE_VERSION"/> (the XML palette schema)
    /// and not the trailing thumbnail-catalog version. Do not raise it unless that layout is incompatible with
    /// version 1 readers. The optional <c>KPTH</c> thumbnail catalog is a trailing section and does not require a bump.
    /// A directory archive uses <see cref="DIRECTORY_ARCHIVE_CONTAINER_VERSION"/> instead.
    /// <c>KryptonPaletteFile.ContainerVersion</c> is this value.
    /// </remarks>
    public const int DEFAULT_THEME_PALETTE_CONTAINER_VERSION = 1;

    /// <summary>
    /// Container version written when a folder of palette files is stored as a directory archive.
    /// Readers accept versions 1 through this value. A higher value is newer than this toolkit.
    /// Single-theme and kind-2 writers stay on <see cref="DEFAULT_THEME_PALETTE_CONTAINER_VERSION"/>.
    /// </summary>
    /// <remarks>
    /// <c>KryptonPaletteFile.DirectoryArchiveVersion</c> is this value. Version 1 readers cannot parse the archive.
    /// </remarks>
    public const int DIRECTORY_ARCHIVE_CONTAINER_VERSION = 2;
}
