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
/// Ordered presets shown by <see cref="KryptonDateRangePicker"/>.
/// </summary>
public class KryptonDateRangePresetCollection : Collection<KryptonDateRangePreset>
{
    private bool _updating;

    /// <summary>Occurs after the contents change.</summary>
    public event EventHandler? Changed;

    /// <summary>
    /// Gets a value indicating whether the collection is the factory list, in order, with factory names and every item enabled.
    /// </summary>
    [Browsable(false)]
    public bool MatchesFactoryDefaults()
    {
        KryptonDateRangePresetKind[] expected = KryptonDateRangeEngine.DefaultPresetKinds;
        if (Count != expected.Length)
        {
            return false;
        }

        for (int i = 0; i < expected.Length; i++)
        {
            if (this[i] is not KryptonStandardDateRangePreset standard)
            {
                return false;
            }

            if (standard.Kind != expected[i]
                || !standard.Enabled
                || standard.IsNameCustomized
                || standard.Description.Length > 0)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Replaces the contents with the built-in presets.</summary>
    public void ResetToDefaults()
    {
        _updating = true;
        Clear();
        KryptonDateRangePresetKind[] kinds = KryptonDateRangeEngine.DefaultPresetKinds;
        for (int i = 0; i < kinds.Length; i++)
        {
            Add(new KryptonStandardDateRangePreset(kinds[i]));
        }

        _updating = false;
        OnChanged();
    }

    /// <inheritdoc />
    protected override void InsertItem(int index, KryptonDateRangePreset item)
    {
        if (item == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(item));
        }

        base.InsertItem(index, item);
        OnChanged();
    }

    /// <inheritdoc />
    protected override void SetItem(int index, KryptonDateRangePreset item)
    {
        if (item == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(item));
        }

        base.SetItem(index, item);
        OnChanged();
    }

    /// <inheritdoc />
    protected override void RemoveItem(int index)
    {
        base.RemoveItem(index);
        OnChanged();
    }

    /// <inheritdoc />
    protected override void ClearItems()
    {
        base.ClearItems();
        OnChanged();
    }

    /// <summary>Raises <see cref="Changed"/> unless a reset is in progress.</summary>
    protected virtual void OnChanged()
    {
        if (!_updating)
        {
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
