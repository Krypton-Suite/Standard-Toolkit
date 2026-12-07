#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit;

internal class KryptonDateRangePickerActionList : DesignerActionList
{
    private readonly KryptonDateRangePicker _picker;
    private readonly IComponentChangeService? _service;

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonDateRangePickerActionList"/> class.
    /// </summary>
    /// <param name="owner">Designer that owns this action list.</param>
    public KryptonDateRangePickerActionList(KryptonDateRangePickerDesigner owner)
        : base(owner.Component)
    {
        _picker = (KryptonDateRangePicker)owner.Component!;
        _service = GetService(typeof(IComponentChangeService)) as IComponentChangeService;
    }

    /// <summary>Gets or sets a value indicating whether times are shown.</summary>
    public bool ShowTime
    {
        get => _picker.ShowTime;
        set => Set(nameof(ShowTime), _picker.ShowTime, value, applied => _picker.ShowTime = applied);
    }

    /// <summary>Gets or sets a value indicating whether presets are shown.</summary>
    public bool ShowPresets
    {
        get => _picker.ShowPresets;
        set => Set(nameof(ShowPresets), _picker.ShowPresets, value, applied => _picker.ShowPresets = applied);
    }

    /// <summary>Gets or sets the date format.</summary>
    public string DateFormat
    {
        get => _picker.DateFormat;
        set => Set(nameof(DateFormat), _picker.DateFormat, value, applied => _picker.DateFormat = applied);
    }

    /// <summary>Gets or sets the empty-selection text.</summary>
    public string NullText
    {
        get => _picker.NullText;
        set => Set(nameof(NullText), _picker.NullText, value, applied => _picker.NullText = applied);
    }

    /// <summary>Gets or sets the first day of the week.</summary>
    public Day FirstDayOfWeek
    {
        get => _picker.FirstDayOfWeek;
        set => Set(nameof(FirstDayOfWeek), _picker.FirstDayOfWeek, value, applied => _picker.FirstDayOfWeek = applied);
    }

    /// <summary>Gets or sets the palette mode.</summary>
    public PaletteMode PaletteMode
    {
        get => _picker.PaletteMode;
        set => Set(nameof(PaletteMode), _picker.PaletteMode, value, applied => _picker.PaletteMode = applied);
    }

    /// <inheritdoc />
    public override DesignerActionItemCollection GetSortedActionItems()
    {
        var actions = new DesignerActionItemCollection();
        actions.Add(new DesignerActionHeaderItem(@"Behavior"));
        actions.Add(new DesignerActionPropertyItem(nameof(ShowTime), nameof(ShowTime), @"Behavior", @"Store and display a time of day on each endpoint."));
        actions.Add(new DesignerActionPropertyItem(nameof(ShowPresets), nameof(ShowPresets), @"Behavior", @"Show the preset list in the popup."));
        actions.Add(new DesignerActionPropertyItem(nameof(FirstDayOfWeek), nameof(FirstDayOfWeek), @"Behavior", @"First day of the week."));
        actions.Add(new DesignerActionHeaderItem(@"Appearance"));
        actions.Add(new DesignerActionPropertyItem(nameof(DateFormat), nameof(DateFormat), @"Appearance", @"Date format. Empty uses the culture short date."));
        actions.Add(new DesignerActionPropertyItem(nameof(NullText), nameof(NullText), @"Appearance", @"Text shown when no range is committed."));
        actions.Add(new DesignerActionHeaderItem(@"Visuals"));
        actions.Add(new DesignerActionPropertyItem(nameof(PaletteMode), @"Palette", @"Visuals", @"Palette applied to drawing."));
        return actions;
    }

    private void Set<T>(string name, T previous, T value, Action<T> apply)
    {
        if (Equals(previous, value))
        {
            return;
        }

        _service?.OnComponentChanged(_picker, TypeDescriptor.GetProperties(_picker)[name], previous, value);
        apply(value);
    }
}
