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
/// Colour math for <see cref="KryptonAcrylicPanel"/>.
/// The result is an in-application tint. It is not desktop Acrylic and it is not Mica.
/// </summary>
public static class AcrylicSurfaceMath
{
    /// <summary>
    /// Picks a neutral tint from the palette surface. Dark surfaces use a dark gray; light surfaces use white.
    /// </summary>
    public static Color DefaultTint(Color surface)
    {
        return WindowCompositionPolicy.PaletteIsDark(surface)
            ? Color.FromArgb(255, 32, 32, 32)
            : Color.White;
    }

    /// <summary>
    /// Mixes <paramref name="surface"/> with <paramref name="tint"/> by <paramref name="tintPercent"/>,
    /// then sets the alpha from <paramref name="surfaceOpacityPercent"/>.
    /// Both percents are 0 to 100. They do not change a blur radius.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">A percent is outside 0 to 100.</exception>
    public static Color Blend(Color surface, Color tint, int tintPercent, int surfaceOpacityPercent)
    {
        if (tintPercent < 0 || tintPercent > 100)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(tintPercent), tintPercent, "Tint percent must be between 0 and 100.");
        }

        if (surfaceOpacityPercent < 0 || surfaceOpacityPercent > 100)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(surfaceOpacityPercent), surfaceOpacityPercent, "Surface opacity percent must be between 0 and 100.");
        }

        Color tintRgb = tint.IsEmpty || tint.ToArgb() == Color.Transparent.ToArgb()
            ? DefaultTint(surface)
            : tint;
        int keep = 100 - tintPercent;
        int red = ((surface.R * keep) + (tintRgb.R * tintPercent)) / 100;
        int green = ((surface.G * keep) + (tintRgb.G * tintPercent)) / 100;
        int blue = ((surface.B * keep) + (tintRgb.B * tintPercent)) / 100;
        int alpha = (int)Math.Round(surfaceOpacityPercent * 255.0 / 100.0);
        return Color.FromArgb(alpha, red, green, blue);
    }
}

/// <summary>
/// Hover, press, and disabled transitions for a simulated Acrylic surface.
/// A timer in the control calls <see cref="Tick"/>. Disabled and design-time use do not animate.
/// </summary>
public sealed class AcrylicHoverController
{
    /// <summary>Default resting tint percent.</summary>
    public const int DefaultRestPercent = 70;

    /// <summary>Default hover tint percent.</summary>
    public const int DefaultHoverPercent = 90;

    private const int Step = 8;

    private int _restPercent;
    private int _hoverPercent;

    /// <summary>Creates a controller at the resting tint.</summary>
    public AcrylicHoverController()
    {
        _restPercent = DefaultRestPercent;
        _hoverPercent = DefaultHoverPercent;
        CurrentPercent = DefaultRestPercent;
    }

    /// <summary>Tint percent used when the pointer is outside the control.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is outside 0 to 100.</exception>
    public int RestPercent
    {
        get => _restPercent;
        set => _restPercent = CheckPercent(value, nameof(value));
    }

    /// <summary>Tint percent used while the pointer is over the control.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is outside 0 to 100.</exception>
    public int HoverPercent
    {
        get => _hoverPercent;
        set => _hoverPercent = CheckPercent(value, nameof(value));
    }

    /// <summary>When false, <see cref="Tick"/> stays at <see cref="RestPercent"/>.</summary>
    public bool EffectEnabled { get; set; }

    /// <summary><see langword="true"/> when the control is disabled. Hover and press are ignored.</summary>
    public bool IsDisabled { get; private set; }

    /// <summary><see langword="true"/> while the pointer or keyboard focus is inside the control.</summary>
    public bool IsHovered { get; private set; }

    /// <summary><see langword="true"/> while the primary button is down inside the control.</summary>
    public bool IsPressed { get; private set; }

    /// <summary>Tint percent to paint this frame.</summary>
    public int CurrentPercent { get; private set; }

    /// <summary>Percent the animation is moving toward.</summary>
    public int TargetPercent
    {
        get
        {
            if (!EffectEnabled || IsDisabled)
            {
                return _restPercent;
            }

            if (IsPressed)
            {
                return Math.Min(100, _hoverPercent + 5);
            }

            return IsHovered ? _hoverPercent : _restPercent;
        }
    }

    /// <summary>Notes pointer or focus entry. Ignored while disabled.</summary>
    public void Enter()
    {
        if (!IsDisabled)
        {
            IsHovered = true;
        }
    }

    /// <summary>Notes pointer and focus exit.</summary>
    public void Leave()
    {
        IsHovered = false;
        IsPressed = false;
    }

    /// <summary>Notes a primary press. Ignored unless the pointer is already inside and the control is enabled.</summary>
    public void Press()
    {
        if (!IsDisabled && IsHovered)
        {
            IsPressed = true;
        }
    }

    /// <summary>Notes a primary release.</summary>
    public void Release() => IsPressed = false;

    /// <summary>Enters or leaves the disabled state. Disabled clears hover and press.</summary>
    public void SetDisabled(bool disabled)
    {
        IsDisabled = disabled;
        if (disabled)
        {
            IsHovered = false;
            IsPressed = false;
        }
    }

    /// <summary>
    /// Moves <see cref="CurrentPercent"/> one step toward <see cref="TargetPercent"/>.
    /// Returns <see langword="true"/> when another tick is required.
    /// </summary>
    public bool Tick()
    {
        int target = TargetPercent;
        if (!EffectEnabled || IsDisabled)
        {
            CurrentPercent = _restPercent;
            return false;
        }

        if (CurrentPercent == target)
        {
            return false;
        }

        if (CurrentPercent < target)
        {
            CurrentPercent = Math.Min(target, CurrentPercent + Step);
        }
        else
        {
            CurrentPercent = Math.Max(target, CurrentPercent - Step);
        }

        return CurrentPercent != target;
    }

    private static int CheckPercent(int value, string name)
    {
        if (value < 0 || value > 100)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(name, value, "Percent must be between 0 and 100.");
        }

        return value;
    }
}

/// <summary>
/// One process-lifetime noise tile for simulated Acrylic surfaces. The bitmap is shared and is not disposed.
/// </summary>
public static class AcrylicNoise
{
    private const int Size = 128;
    private static readonly object _gate = new object();
    private static Bitmap _tile;

    /// <summary>Draws a faint tiled grain over <paramref name="bounds"/>.</summary>
    public static void Draw(Graphics graphics, Rectangle bounds)
    {
        if (graphics == null || bounds.Width <= 0 || bounds.Height <= 0)
        {
            return;
        }

        Bitmap tile = Tile();
        using (var brush = new TextureBrush(tile, WrapMode.Tile))
        {
            graphics.FillRectangle(brush, bounds);
        }
    }

    private static Bitmap Tile()
    {
        if (_tile != null)
        {
            return _tile;
        }

        lock (_gate)
        {
            if (_tile != null)
            {
                return _tile;
            }

            var bitmap = new Bitmap(Size, Size, PixelFormat.Format32bppArgb);
            // Fixed seed so every process paints the same grain.
            int state = 0x2F6E2B1;
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    state = unchecked((state * 1103515245) + 12345);
                    int grain = (state >> 16) & 0xFF;
                    // Most pixels stay clear. A sparse low-alpha speck reads as grain rather than a fog.
                    if (grain > 48)
                    {
                        bitmap.SetPixel(x, y, Color.Transparent);
                    }
                    else
                    {
                        bitmap.SetPixel(x, y, Color.FromArgb(40, grain, grain, grain));
                    }
                }
            }

            _tile = bitmap;
            return _tile;
        }
    }
}
