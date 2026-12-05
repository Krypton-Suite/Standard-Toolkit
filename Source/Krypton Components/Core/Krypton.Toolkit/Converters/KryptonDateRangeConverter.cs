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
/// Converts <see cref="DBNull"/> to a null <see cref="KryptonDateRange"/> so data binding can push an empty selection.
/// </summary>
/// <remarks>
/// WinForms treats a null data-source value as <see cref="DBNull"/> when formatting is enabled, then asks the target
/// converter for the control property type. Without this conversion the binding throws
/// <see cref="FormatException"/> while the form is created.
/// </remarks>
public sealed class KryptonDateRangeConverter : ExpandableObjectConverter
{
    /// <inheritdoc />
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType) =>
        sourceType == typeof(DBNull) || base.CanConvertFrom(context, sourceType);

    /// <inheritdoc />
    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
    {
        if (value is null || value is DBNull)
        {
            return null;
        }

        return base.ConvertFrom(context, culture, value);
    }
}
