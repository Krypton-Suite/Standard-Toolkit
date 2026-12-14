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
/// Exposes <see cref="KryptonCountryChooser"/> as a combo box whose value is the selected country name.
/// </summary>
internal sealed class KryptonCountryChooserAccessibleObject : UtilitiesActionControlAccessibleObject<KryptonCountryChooser>
{
    internal KryptonCountryChooserAccessibleObject(KryptonCountryChooser owner)
        : base(owner, AccessibleRole.ComboBox, @"Open")
    {
    }

    /// <inheritdoc />
    protected override string? DefaultName => OwnerControl.Values.Strings.AccessibleName;

    /// <inheritdoc />
    protected override string? DefaultDescription => OwnerControl.Values.Strings.AccessibleDescription;

    /// <inheritdoc />
    public override string? Value =>
        OwnerControl.Values.SelectedCountry == null
            ? OwnerControl.Values.PlaceholderText
            : OwnerControl.FormatCountry(OwnerControl.Values.SelectedCountry);

    /// <inheritdoc />
    protected override void PerformAction() => OwnerControl.ShowDropDown();
}
