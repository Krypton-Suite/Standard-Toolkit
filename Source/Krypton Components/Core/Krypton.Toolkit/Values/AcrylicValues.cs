#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2024 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Tint used by <see cref="WindowBackdropType.Acrylic"/>.
/// This does not configure Mica, Mica Alt, or Desktop Acrylic. Those materials are owned by Windows and ignore these values.
/// </summary>
[TypeConverter(typeof(ExpandableObjectConverter))]
public class AcrylicValues : Storage
{
    /// <summary>Default for <see cref="EnableAcrylic"/>.</summary>
    public const bool DefaultAcrylicEnabled = false;

    /// <summary>Default for <see cref="TintOpacityPercent"/>.</summary>
    public const int DefaultTintOpacityPercent = 60;

    private bool _enableAcrylic;
    private Color _acrylicColor;
    private int _tintOpacityPercent;

    /// <summary>
    /// Occurs when a value changes.
    /// </summary>
    public event EventHandler? Changed;

    /// <summary>
    /// Initializes a new instance of the <see cref="AcrylicValues"/> class with the defaults.
    /// </summary>
    public AcrylicValues()
    {
        Reset();
    }

    /// <summary>
    /// Gets or sets a value indicating whether legacy Acrylic should be requested.
    /// On a <see cref="KryptonForm"/>, <see langword="true"/> selects <see cref="WindowBackdropType.Acrylic"/>
    /// and <see langword="false"/> returns the backdrop to <see cref="WindowBackdropType.None"/> only when the current material is Acrylic.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Requests the legacy Acrylic window backdrop. Does not enable Mica or Desktop Acrylic.")]
    [DefaultValue(DefaultAcrylicEnabled)]
    public bool EnableAcrylic
    {
        get => _enableAcrylic;
        set
        {
            if (_enableAcrylic == value)
            {
                return;
            }

            _enableAcrylic = value;
            OnChanged();
        }
    }

    /// <summary>
    /// Gets or sets the legacy Acrylic tint.
    /// <see cref="Color.Transparent"/> lets the backdrop use white RGB. The colour alpha is ignored; use <see cref="TintOpacityPercent"/>.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Legacy Acrylic tint colour. Transparent uses white RGB. The colour alpha is ignored; use TintOpacityPercent.")]
    [DefaultValue(typeof(Color), "Transparent")]
    public Color AcrylicColor
    {
        get => _acrylicColor;
        set
        {
            if (_acrylicColor == value)
            {
                return;
            }

            _acrylicColor = value;
            OnChanged();
        }
    }

    /// <summary>
    /// Gets or sets the legacy Acrylic tint opacity as a percent from 0 to 100.
    /// This is the accent-policy alpha. It is not a blur radius, and system backdrops do not honour it.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is outside 0 to 100.</exception>
    [Category(@"Visuals")]
    [Description(@"Legacy Acrylic tint opacity, from 0 to 100. This sets the accent alpha, not a blur radius.")]
    [DefaultValue(DefaultTintOpacityPercent)]
    public int TintOpacityPercent
    {
        get => _tintOpacityPercent;
        set
        {
            if (value < 0 || value > 100)
            {
                ThrowHelper.ThrowArgumentOutOfRangeException(nameof(value), value, "Tint opacity percent must be between 0 and 100.");
            }

            if (_tintOpacityPercent == value)
            {
                return;
            }

            _tintOpacityPercent = value;
            OnChanged();
        }
    }

    /// <summary>
    /// Gets a value indicating that every property is at its default.
    /// </summary>
    [Browsable(false)]
    public override bool IsDefault =>
        _enableAcrylic == DefaultAcrylicEnabled
        && _acrylicColor.ToArgb() == Color.Transparent.ToArgb()
        && _tintOpacityPercent == DefaultTintOpacityPercent;

    /// <summary>
    /// Restores the default enabled flag, transparent tint, and 60 percent opacity.
    /// </summary>
    public void Reset()
    {
        // Assign fields directly so a single Changed event is raised.
        bool changed = _enableAcrylic != DefaultAcrylicEnabled
                       || _acrylicColor.ToArgb() != Color.Transparent.ToArgb()
                       || _tintOpacityPercent != DefaultTintOpacityPercent;
        _enableAcrylic = DefaultAcrylicEnabled;
        _acrylicColor = Color.Transparent;
        _tintOpacityPercent = DefaultTintOpacityPercent;
        if (changed)
        {
            OnChanged();
        }
    }

    private bool ShouldSerializeEnableAcrylic() => _enableAcrylic != DefaultAcrylicEnabled;

    private bool ShouldSerializeAcrylicColor() => _acrylicColor.ToArgb() != Color.Transparent.ToArgb();

    private bool ShouldSerializeTintOpacityPercent() => _tintOpacityPercent != DefaultTintOpacityPercent;

    private void OnChanged()
    {
        PerformNeedPaint(false);
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
