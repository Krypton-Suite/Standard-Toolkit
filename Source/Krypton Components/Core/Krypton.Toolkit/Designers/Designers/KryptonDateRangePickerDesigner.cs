#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit;

internal class KryptonDateRangePickerDesigner : ControlDesigner
{
    private KryptonDateRangePicker? _picker;
    private IComponentChangeService? _changeService;

    /// <inheritdoc />
    public override void Initialize([DisallowNull] IComponent component)
    {
        base.Initialize(component);
        _picker = component as KryptonDateRangePicker;
        _changeService = GetService(typeof(IComponentChangeService)) as IComponentChangeService;
        if (_changeService != null)
        {
            _changeService.ComponentRemoving += OnComponentRemoving;
        }
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (_changeService != null)
        {
            _changeService.ComponentRemoving -= OnComponentRemoving;
        }

        base.Dispose(disposing);
    }

    /// <inheritdoc />
    public override DesignerActionListCollection ActionLists
    {
        get
        {
            var lists = new DesignerActionListCollection();
            if (_picker != null)
            {
                lists.Add(new KryptonDateRangePickerActionList(this));
            }

            return lists;
        }
    }

    /// <inheritdoc />
    public override SelectionRules SelectionRules =>
        base.SelectionRules & ~(SelectionRules.TopSizeable | SelectionRules.BottomSizeable);

    private void OnComponentRemoving(object? sender, ComponentEventArgs e)
    {
        if (e.Component == _picker && _changeService != null)
        {
            _changeService.ComponentRemoving -= OnComponentRemoving;
        }
    }
}
