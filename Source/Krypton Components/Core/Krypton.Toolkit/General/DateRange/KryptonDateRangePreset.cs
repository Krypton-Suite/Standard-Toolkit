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
/// A named range that is calculated when the user selects it.
/// </summary>
/// <remarks>
/// Do not store a fixed pair of dates on a preset that should move with the clock.
/// <see cref="Calculate"/> receives the clock date each time it is called.
/// </remarks>
[ToolboxItem(false)]
[TypeConverter(typeof(ExpandableObjectConverter))]
public abstract class KryptonDateRangePreset
{
    private string _name;
    private string _description;
    private bool _enabled;

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonDateRangePreset"/> class.
    /// </summary>
    /// <param name="name">Display name.</param>
    /// <param name="id">Stable identifier.</param>
    protected KryptonDateRangePreset(string name, string id)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            ThrowHelper.ThrowArgumentNullException(nameof(name));
        }

        if (string.IsNullOrWhiteSpace(id))
        {
            ThrowHelper.ThrowArgumentNullException(nameof(id));
        }

        _name = name;
        _description = string.Empty;
        _enabled = true;
        Id = id;
    }

    /// <summary>Gets the stable identifier.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Id { get; protected set; }

    /// <summary>Gets or sets the display name.</summary>
    [Category(@"Appearance")]
    [Description(@"Text shown for this preset.")]
    public virtual string Name
    {
        get => _name;
        set => SetNameCore(value);
    }

    /// <summary>Stores a display name that has already been checked by the caller.</summary>
    /// <param name="value">Display name.</param>
    protected void SetNameCore(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            ThrowHelper.ThrowArgumentNullException(nameof(value));
        }

        _name = value;
    }

    /// <summary>Gets or sets the optional description.</summary>
    [Category(@"Appearance")]
    [Description(@"Optional description of this preset.")]
    [DefaultValue("")]
    public string Description
    {
        get => _description;
        set => _description = value ?? string.Empty;
    }

    /// <summary>Gets or sets a value indicating whether the preset can be selected.</summary>
    [Category(@"Behavior")]
    [Description(@"Whether the user can select this preset.")]
    [DefaultValue(true)]
    public bool Enabled
    {
        get => _enabled;
        set => _enabled = value;
    }

    /// <summary>Gets a value indicating whether this preset leaves the draft for manual selection.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public virtual bool IsCustom => false;

    /// <summary>
    /// Calculates the range for the supplied clock date.
    /// </summary>
    /// <param name="context">Clock date, week start, time mode, and limits.</param>
    /// <returns>The range, or <see langword="null"/> when the preset does not calculate one.</returns>
    public abstract KryptonDateRange? Calculate(KryptonDateRangePresetContext context);

    /// <inheritdoc />
    public override string ToString() => Name;
}
