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
/// Accessibility object for <see cref="KryptonDateRangePicker"/>.
/// </summary>
internal sealed class KryptonDateRangePickerAccessibleObject : Control.ControlAccessibleObject
{
    private readonly KryptonDateRangePicker _owner;
    private readonly KryptonDateRangeDropButtonAccessibleObject _button;

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonDateRangePickerAccessibleObject"/> class.
    /// </summary>
    /// <param name="owner">Owning picker.</param>
    public KryptonDateRangePickerAccessibleObject(KryptonDateRangePicker owner)
        : base(owner)
    {
        _owner = owner;
        _button = new KryptonDateRangeDropButtonAccessibleObject(owner);
    }

    /// <inheritdoc />
    public override string? Name =>
        string.IsNullOrEmpty(_owner.AccessibleName) ? base.Name ?? @"Date range" : _owner.AccessibleName;

    /// <inheritdoc />
    public override AccessibleRole Role =>
        _owner.AccessibleRole == AccessibleRole.Default ? AccessibleRole.DropList : _owner.AccessibleRole;

    /// <inheritdoc />
    public override string? Value
    {
        get
        {
            string text = _owner.GetDisplayText();
            return text.Length == 0
                ? KryptonManager.Strings.DateRangePickerStrings.AccessibleValueEmpty
                : text;
        }
    }

    /// <inheritdoc />
    public override AccessibleStates State
    {
        get
        {
            AccessibleStates state = AccessibleStates.Focusable;
            if (_owner.Focused)
            {
                state |= AccessibleStates.Focused;
            }

            if (!_owner.Enabled)
            {
                state |= AccessibleStates.Unavailable;
            }

            if (_owner.ReadOnly)
            {
                state |= AccessibleStates.ReadOnly;
            }

            if (_owner.IsDropped)
            {
                state |= AccessibleStates.Expanded;
            }

            return state;
        }
    }

    /// <inheritdoc />
    public override int GetChildCount() => _owner.PopupCalendarAccessibility == null ? 1 : 2;

    /// <inheritdoc />
    public override AccessibleObject? GetChild(int index)
    {
        if (index == 0)
        {
            return _button;
        }

        return index == 1 ? _owner.PopupCalendarAccessibility : null;
    }

    /// <inheritdoc />
    public override void DoDefaultAction()
    {
        if (_owner is { Enabled: true, ReadOnly: false })
        {
            _owner.ShowDropDown();
        }
    }
}

/// <summary>
/// Accessibility object for the date-range drop-down button.
/// </summary>
internal sealed class KryptonDateRangeDropButtonAccessibleObject : AccessibleObject
{
    private readonly KryptonDateRangePicker _owner;

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonDateRangeDropButtonAccessibleObject"/> class.
    /// </summary>
    /// <param name="owner">Owning picker.</param>
    public KryptonDateRangeDropButtonAccessibleObject(KryptonDateRangePicker owner) => _owner = owner;

    /// <inheritdoc />
    public override AccessibleObject Parent => _owner.AccessibilityObject;

    /// <inheritdoc />
    public override string Name => KryptonManager.Strings.DateRangePickerStrings.DropDownButton;

    /// <inheritdoc />
    public override AccessibleRole Role => AccessibleRole.PushButton;

    /// <inheritdoc />
    public override AccessibleStates State
    {
        get
        {
            AccessibleStates state = AccessibleStates.Focusable;
            if (!_owner.Enabled || _owner.ReadOnly)
            {
                state |= AccessibleStates.Unavailable;
            }

            if (_owner.IsDropped)
            {
                state |= AccessibleStates.Pressed;
            }

            return state;
        }
    }

    /// <inheritdoc />
    public override Rectangle Bounds => _owner.RectangleToScreen(_owner.DropButtonBounds);

    /// <inheritdoc />
    public override void DoDefaultAction()
    {
        if (_owner is { Enabled: true, ReadOnly: false })
        {
            _owner.ShowDropDown();
        }
    }
}

/// <summary>
/// Month calendar used by the date-range popup. Day cells are exposed only from this subclass.
/// </summary>
internal sealed class KryptonDateRangeCalendar : KryptonMonthCalendar
{
    /// <summary>Picker that owns this popup calendar.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal KryptonDateRangePicker? AccessibilityParent { get; set; }

    /// <inheritdoc />
    protected override AccessibleObject CreateAccessibilityInstance() =>
        new KryptonDateRangeCalendarAccessibleObject(this);
}

/// <summary>
/// Accessibility object that exposes each visible day in <see cref="KryptonDateRangeCalendar"/>.
/// </summary>
internal sealed class KryptonDateRangeCalendarAccessibleObject : Control.ControlAccessibleObject
{
    private readonly KryptonDateRangeCalendar _calendar;
    private readonly List<KryptonMonthDayCell> _cells = [];
    private readonly List<KryptonDateRangeDayAccessibleObject> _children = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonDateRangeCalendarAccessibleObject"/> class.
    /// </summary>
    /// <param name="calendar">Owning calendar.</param>
    public KryptonDateRangeCalendarAccessibleObject(KryptonDateRangeCalendar calendar)
        : base(calendar) =>
        _calendar = calendar;

    /// <inheritdoc />
    public override AccessibleObject? Parent =>
        _calendar.AccessibilityParent?.AccessibilityObject ?? base.Parent;

    /// <inheritdoc />
    public override AccessibleRole Role =>
        _calendar.AccessibleRole == AccessibleRole.Default ? AccessibleRole.Table : _calendar.AccessibleRole;

    /// <inheritdoc />
    public override int GetChildCount()
    {
        RefreshChildren();
        return _children.Count;
    }

    /// <inheritdoc />
    public override AccessibleObject? GetChild(int index)
    {
        RefreshChildren();
        return index >= 0 && index < _children.Count ? _children[index] : null;
    }

    private void RefreshChildren()
    {
        _cells.Clear();
        _calendar.CollectDayCells(_cells);
        if (_children.Count == _cells.Count)
        {
            for (int i = 0; i < _cells.Count; i++)
            {
                _children[i].Update(_cells[i]);
            }

            return;
        }

        _children.Clear();
        foreach (KryptonMonthDayCell cell in _cells)
        {
            _children.Add(new KryptonDateRangeDayAccessibleObject(_calendar, this, cell));
        }
    }
}

/// <summary>
/// Accessibility object for one day cell in the date-range popup calendar.
/// </summary>
internal sealed class KryptonDateRangeDayAccessibleObject : AccessibleObject
{
    private readonly KryptonDateRangeCalendar _calendar;
    private readonly KryptonDateRangeCalendarAccessibleObject _parent;
    private KryptonMonthDayCell _cell;

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonDateRangeDayAccessibleObject"/> class.
    /// </summary>
    public KryptonDateRangeDayAccessibleObject(KryptonDateRangeCalendar calendar,
        KryptonDateRangeCalendarAccessibleObject parent,
        KryptonMonthDayCell cell)
    {
        _calendar = calendar;
        _parent = parent;
        _cell = cell;
    }

    /// <summary>Replaces the cell after a layout.</summary>
    /// <param name="cell">Current cell.</param>
    public void Update(KryptonMonthDayCell cell) => _cell = cell;

    /// <inheritdoc />
    public override AccessibleObject Parent => _parent;

    /// <inheritdoc />
    public override string Name => KryptonCalendarMath.DayName(_calendar.DisplayCalendar, _cell.Date);

    /// <inheritdoc />
    public override AccessibleRole Role => AccessibleRole.Cell;

    /// <inheritdoc />
    public override Rectangle Bounds => _calendar.RectangleToScreen(_cell.Bounds);

    /// <inheritdoc />
    public override AccessibleStates State
    {
        get
        {
            AccessibleStates state = AccessibleStates.Selectable | AccessibleStates.Focusable;
            DateTime day = _cell.Date.Date;
            if (day < _calendar.MinDate.Date || day > _calendar.MaxDate.Date || !_calendar.Enabled)
            {
                state |= AccessibleStates.Unavailable;
            }

            if (day >= _calendar.SelectionStart.Date && day <= _calendar.SelectionEnd.Date)
            {
                state |= AccessibleStates.Selected;
            }

            if (_calendar.FocusDay.HasValue && _calendar.FocusDay.Value.Date == day && _calendar.Focused)
            {
                state |= AccessibleStates.Focused;
            }

            return state;
        }
    }

    /// <inheritdoc />
    public override void DoDefaultAction() => _calendar.AnchorSelect(_cell.Date);
}
