#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Translations;

/// <summary>Documented input limits for untrusted translation configuration files.</summary>
public static class TranslationLimits
{
    /// <summary>Maximum configuration file size in bytes (4 MiB).</summary>
    public const int MaxFileBytes = 4 * 1024 * 1024;

    /// <summary>Maximum number of translation entries in one catalog file.</summary>
    public const int MaxEntries = 20000;

    /// <summary>Current generic schema version.</summary>
    public const int CurrentSchemaVersion = 1;
}
