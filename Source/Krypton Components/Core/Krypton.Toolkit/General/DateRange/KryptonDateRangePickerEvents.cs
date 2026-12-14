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
/// Provides data for the <see cref="KryptonDateRangePicker.DropDown"/> event.
/// </summary>
public class KryptonDateRangeDropArgs : CancelEventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonDateRangeDropArgs"/> class.
    /// </summary>
    public KryptonDateRangeDropArgs()
    {
    }
}

/// <summary>
/// Provides data for the <see cref="KryptonDateRangePicker.CloseUp"/> event.
/// </summary>
public class KryptonDateRangeCloseArgs : EventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonDateRangeCloseArgs"/> class.
    /// </summary>
    /// <param name="applied"><see langword="true"/> when Apply committed the draft.</param>
    /// <param name="value">Committed range after the popup closed.</param>
    public KryptonDateRangeCloseArgs(bool applied, KryptonDateRange? value)
    {
        Applied = applied;
        Value = value;
    }

    /// <summary>Gets a value indicating whether Apply committed the draft.</summary>
    public bool Applied { get; }

    /// <summary>Gets the committed range after the popup closed.</summary>
    public KryptonDateRange? Value { get; }
}

/// <summary>
/// Provides data for <see cref="KryptonDateRangePicker.PresetSelected"/>.
/// </summary>
public class KryptonDateRangePresetEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonDateRangePresetEventArgs"/> class.
    /// </summary>
    /// <param name="preset">Preset the user selected.</param>
    public KryptonDateRangePresetEventArgs(KryptonDateRangePreset preset)
    {
        if (preset == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(preset));
        }

        Preset = preset;
    }

    /// <summary>Gets the preset the user selected.</summary>
    public KryptonDateRangePreset Preset { get; }
}
