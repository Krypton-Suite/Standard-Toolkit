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
/// A built-in preset identified by <see cref="KryptonDateRangePresetKind"/>.
/// </summary>
[ToolboxItem(false)]
public sealed class KryptonStandardDateRangePreset : KryptonDateRangePreset
{
    private KryptonDateRangePresetKind _kind;
    private bool _nameCustomized;

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonStandardDateRangePreset"/> class for <see cref="KryptonDateRangePresetKind.Today"/>.
    /// </summary>
    public KryptonStandardDateRangePreset()
        : this(KryptonDateRangePresetKind.Today)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonStandardDateRangePreset"/> class.
    /// </summary>
    /// <param name="kind">Built-in preset.</param>
    public KryptonStandardDateRangePreset(KryptonDateRangePresetKind kind)
        : base(KryptonDateRangePresetNames.For(kind), kind.ToString())
    {
        _kind = kind;
    }

    /// <summary>Gets or sets the built-in preset.</summary>
    [Category(@"Behavior")]
    [Description(@"Built-in range this preset calculates.")]
    [DefaultValue(KryptonDateRangePresetKind.Today)]
    public KryptonDateRangePresetKind Kind
    {
        get => _kind;
        set
        {
            _kind = value;
            Id = value.ToString();
            if (!_nameCustomized)
            {
                SetNameCore(KryptonDateRangePresetNames.For(value));
            }
        }
    }

    /// <summary>Gets or sets the display name. A value other than the factory caption is kept when <see cref="Kind"/> changes.</summary>
    [Category(@"Appearance")]
    [Description(@"Text shown for this preset. Leave the factory caption to use the localised string.")]
    public override string Name
    {
        get => base.Name;
        set
        {
            SetNameCore(value);
            _nameCustomized = !string.Equals(value, KryptonDateRangePresetNames.For(_kind), StringComparison.Ordinal);
        }
    }

    /// <summary>Gets a value indicating whether <see cref="Name"/> is no longer the factory caption.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsNameCustomized => _nameCustomized;

    /// <inheritdoc />
    public override bool IsCustom => _kind == KryptonDateRangePresetKind.Custom;

    /// <inheritdoc />
    public override KryptonDateRange? Calculate(KryptonDateRangePresetContext context)
    {
        if (context == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(context));
        }

        return KryptonDateRangeEngine.CalculatePreset(_kind, context);
    }

    /// <summary>Tests whether the designer should store <see cref="Name"/>.</summary>
    /// <returns><see langword="true"/> when the name is not the factory caption.</returns>
    public bool ShouldSerializeName() => _nameCustomized;

    /// <summary>Restores the factory caption.</summary>
    public void ResetName()
    {
        _nameCustomized = false;
        SetNameCore(KryptonDateRangePresetNames.For(_kind));
    }
}
