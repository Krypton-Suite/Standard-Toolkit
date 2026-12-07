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
/// Draft editor for <see cref="KryptonDateRangePicker"/>. Apply commits the draft. Every other dismissal discards it.
/// </summary>
internal sealed class VisualDateRangePopup : VisualPopup
{
    private readonly KryptonDateRangePicker _owner;
    private readonly KryptonPanel _panel;
    private readonly TableLayoutPanel _table;
    private readonly KryptonListBox _presets;
    private readonly KryptonDateRangeCalendar _calendar;
    private readonly KryptonPanel _timeRow;
    private readonly KryptonLabel _startTimeLabel;
    private readonly KryptonLabel _endTimeLabel;
    private readonly KryptonDateTimePicker _startTime;
    private readonly KryptonDateTimePicker _endTime;
    private readonly KryptonLabel _status;
    private readonly KryptonButton _clear;
    private readonly KryptonButton _apply;
    private readonly KryptonButton _cancel;
    private readonly FlowLayoutPanel _buttons;
    private bool _suppress;
    private bool _shown;
    private bool _dpiQueued;
    private bool _hasSelection;
    private bool _draftInvalid;
    private KryptonDateRange? _draft;

    /// <summary>
    /// Initializes a new instance of the <see cref="VisualDateRangePopup"/> class.
    /// </summary>
    /// <param name="owner">Picker that owns the committed value.</param>
    public VisualDateRangePopup(KryptonDateRangePicker owner)
        : base(owner.Renderer, true)
    {
        _owner = owner;
        // The base popup view manager has no root. Laying it out when child controls are added faults.
        ViewManager? emptyView = ViewManager;
        ViewManager = null;
        emptyView?.Dispose();
        Font = owner.Font;
        RightToLeft = owner.RightToLeft;

        _panel = new KryptonPanel { Dock = DockStyle.Fill };
        _table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 4,
            AutoSize = false
        };
        _table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        _table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        _table.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        _table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _table.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        _presets = new KryptonListBox { Dock = DockStyle.Fill };
        _presets.SelectedIndexChanged += OnPresetSelected;
        _calendar = new KryptonDateRangeCalendar
        {
            AnchorClickSelection = true,
            EmphasiseSelectionEnds = true,
            EmphasiseWeekends = true,
            AccessibilityParent = owner,
            ShowToday = true,
            ShowTodayCircle = true,
            Dock = DockStyle.Fill
        };
        _calendar.DateChanged += OnCalendarDateChanged;

        _startTimeLabel = new KryptonLabel { AutoSize = true, Margin = new Padding(0, 6, 8, 0) };
        _endTimeLabel = new KryptonLabel { AutoSize = true, Margin = new Padding(12, 6, 8, 0) };
        _startTime = CreateTimePicker();
        _endTime = CreateTimePicker();
        _startTime.ValueChanged += OnTimeChanged;
        _endTime.ValueChanged += OnTimeChanged;
        _timeRow = new KryptonPanel { AutoSize = false, Dock = DockStyle.Top, Height = Scale(32) };
        var timeFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = false,
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight
        };
        timeFlow.Controls.Add(_startTimeLabel);
        timeFlow.Controls.Add(_startTime);
        timeFlow.Controls.Add(_endTimeLabel);
        timeFlow.Controls.Add(_endTime);
        _timeRow.Controls.Add(timeFlow);

        _status = new KryptonLabel { AutoSize = true, Dock = DockStyle.Fill };
        _clear = new KryptonButton { AutoSize = true };
        _apply = new KryptonButton { AutoSize = true };
        _cancel = new KryptonButton { AutoSize = true };
        _clear.Click += OnClearClick;
        _apply.Click += OnApplyClick;
        _cancel.Click += OnCancelClick;
        _buttons = new FlowLayoutPanel
        {
            AutoSize = false,
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false
        };
        _buttons.Controls.Add(_cancel);
        _buttons.Controls.Add(_apply);
        _buttons.Controls.Add(_clear);

        _table.Controls.Add(_presets, 0, 0);
        _table.Controls.Add(_calendar, 1, 0);
        _table.Controls.Add(_timeRow, 0, 1);
        _table.SetColumnSpan(_timeRow, 2);
        _table.Controls.Add(_status, 0, 2);
        _table.SetColumnSpan(_status, 2);
        _table.Controls.Add(_buttons, 0, 3);
        _table.SetColumnSpan(_buttons, 2);
        _panel.Controls.Add(_table);
        Controls.Add(_panel);
    }

    /// <summary>Shows the popup under the owner and copies the committed value into the draft.</summary>
    public void ShowPopup()
    {
        ConfigureCalendarLimits();
        ApplyPalette();
        ResetDraft(_owner.Value);
        Relayout(true);
        _calendar.Focus();
    }

    /// <summary>Replaces the draft from the committed value.</summary>
    /// <param name="value">Committed range, or <see langword="null"/> for an empty selection.</param>
    public void ResetDraft(KryptonDateRange? value)
    {
        _suppress = true;
        ConfigureCalendarLimits();
        ApplyPalette();
        _timeRow.Visible = _owner.ShowTime;
        _presets.Visible = _owner.ShowPresets;
        _table.ColumnStyles[0] = new ColumnStyle(SizeType.Absolute, _owner.ShowPresets ? Scale(168) : 0);
        RefreshCaptions();
        _hasSelection = value != null;
        _draftInvalid = false;
        _draft = value;
        DateTime start = value?.Start.Date ?? DateTime.Today;
        DateTime end = value?.End.Date ?? start;
        _calendar.SetAnchorSelection(start, end, false);
        if (_owner.ShowTime)
        {
            _startTime.SpinStep = _owner.TimeIncrement;
            _endTime.SpinStep = _owner.TimeIncrement;
            _startTime.Value = value?.Start ?? DateTime.Today.Date;
            _endTime.Value = value?.End ?? KryptonDateRangeEngine.EndOfDay(DateTime.Today, DateTime.Today.Kind);
        }

        _suppress = false;
        ReloadPresets();
        UpdateChrome();
        if (_shown)
        {
            Relayout(false);
        }
    }

    /// <summary>Rebuilds the preset list from the owner collection.</summary>
    public void ReloadPresets()
    {
        _suppress = true;
        _presets.Items.Clear();
        if (_owner.ShowPresets)
        {
            KryptonDateRangePresetContext context = _owner.CreatePresetContext();
            foreach (KryptonDateRangePreset preset in _owner.Presets)
            {
                if (!preset.Enabled)
                {
                    continue;
                }

                KryptonDateRange? calculated = preset.IsCustom ? null : preset.Calculate(context);
                if (calculated != null && KryptonDateRange.IsEntirelyOutside(calculated, _owner.MinDate, _owner.MaxDate))
                {
                    continue;
                }

                _presets.Items.Add(new PresetItem(preset, Caption(preset)));
            }
        }

        _presets.SelectedIndex = -1;
        _suppress = false;
    }

    /// <summary>Commits the draft when it is valid.</summary>
    public void Apply()
    {
        if (!CanApply)
        {
            return;
        }

        _owner.CommitFromPopup(_hasSelection ? _draft : null);
        Dispose();
    }

    /// <summary>Closes the popup without committing.</summary>
    public void Cancel() => Dispose();

    /// <inheritdoc />
    protected override void WndProc(ref Message m)
    {
        const int WM_DPICHANGED = 0x02E0;
        base.WndProc(ref m);
        if (m.Msg != WM_DPICHANGED || _dpiQueued)
        {
            return;
        }

        if (!IsHandleCreated)
        {
            Cancel();
            return;
        }

        _dpiQueued = true;
        BeginInvoke(new Action(ApplyDpiChange));
    }

    /// <inheritdoc />
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == (Keys.Control | Keys.Enter))
        {
            Apply();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private bool CanApply =>
        !_draftInvalid
        && (_draft == null || KryptonDateRange.IsInsideBounds(_draft, _owner.MinDate, _owner.MaxDate));

    /// <summary>Reapplies the culture calendar and weekend days.</summary>
    internal void ApplyCulture() => ConfigureCalendarLimits();

    /// <summary>Accessibility object for the popup calendar.</summary>
    internal AccessibleObject CalendarAccessibility => _calendar.AccessibilityObject;

    private void ConfigureCalendarLimits()
    {
        Calendar cultureCalendar = CultureInfo.CurrentCulture.Calendar;
        DateTime minimum = DateTimePicker.MinimumDateTime;
        DateTime maximum = DateTimePicker.MaximumDateTime;
        if (cultureCalendar is GregorianCalendar)
        {
            _calendar.DisplayCalendar = null;
        }
        else
        {
            _calendar.DisplayCalendar = cultureCalendar;
            if (minimum < cultureCalendar.MinSupportedDateTime)
            {
                minimum = cultureCalendar.MinSupportedDateTime;
            }

            if (maximum > cultureCalendar.MaxSupportedDateTime)
            {
                maximum = cultureCalendar.MaxSupportedDateTime;
            }
        }

        _calendar.MinDate = minimum;
        _calendar.MaxDate = maximum;
        _calendar.WeekendDays = _owner.EffectiveWeekendDays;
        int span = (int)Math.Min(3000000, (_calendar.MaxDate.Date - _calendar.MinDate.Date).TotalDays + 1);
        _calendar.MaxSelectionCount = Math.Max(1, span);
        _calendar.FirstDayOfWeek = _owner.FirstDayOfWeek;
        _startTime.MinDate = DateTimePicker.MinimumDateTime;
        _startTime.MaxDate = DateTimePicker.MaximumDateTime;
        _endTime.MinDate = DateTimePicker.MinimumDateTime;
        _endTime.MaxDate = DateTimePicker.MaximumDateTime;
        string format = string.IsNullOrEmpty(_owner.TimeFormat) ? @"t" : _owner.TimeFormat;
        _startTime.CustomFormat = format;
        _endTime.CustomFormat = format;
    }

    private void RebuildDraft()
    {
        if (!_hasSelection)
        {
            _draft = null;
            _draftInvalid = false;
            UpdateChrome();
            return;
        }

        DateTime startDate = _calendar.SelectionStart.Date;
        DateTime endDate = _calendar.SelectionEnd.Date;
        if (_owner.ShowTime)
        {
            DateTime start = KryptonDateRange.ReplaceDate(_startTime.Value, startDate);
            DateTime end = KryptonDateRange.ReplaceDate(_endTime.Value, endDate);
            if (start > end || !KryptonDateRange.TryCreate(start, end, true, out KryptonDateRange? range) || range == null)
            {
                _draft = null;
                _draftInvalid = true;
            }
            else
            {
                _draft = range;
                _draftInvalid = !KryptonDateRange.IsInsideBounds(range, _owner.MinDate, _owner.MaxDate);
            }
        }
        else if (KryptonDateRange.TryCreate(startDate, endDate, false, out KryptonDateRange? dateRange) && dateRange != null)
        {
            _draft = dateRange;
            _draftInvalid = !KryptonDateRange.IsInsideBounds(dateRange, _owner.MinDate, _owner.MaxDate);
        }
        else
        {
            _draft = null;
            _draftInvalid = true;
        }

        UpdateChrome();
    }

    private void UpdateChrome()
    {
        KryptonDateRangePickerStrings strings = KryptonManager.Strings.DateRangePickerStrings;
        if (!_hasSelection)
        {
            _status.Text = strings.NoSelection;
        }
        else if (_draftInvalid || _draft == null)
        {
            _status.Text = strings.RangeOutsideLimits;
        }
        else
        {
            _status.Text = _draft.ToDisplayString(_owner.DateFormat, _owner.TimeFormat, CultureInfo.CurrentCulture);
        }

        _apply.Enabled = CanApply;
    }

    private void RefreshCaptions()
    {
        KryptonDateRangePickerStrings strings = KryptonManager.Strings.DateRangePickerStrings;
        _startTimeLabel.Text = strings.StartTime;
        _endTimeLabel.Text = strings.EndTime;
        _clear.Text = strings.Clear;
        _apply.Text = KryptonManager.Strings.CommonStrings.Commands.Apply;
        _cancel.Text = KryptonManager.Strings.GeneralStrings.Cancel;
        SizeButton(_clear);
        SizeButton(_apply);
        SizeButton(_cancel);
    }

    private void SizeButton(KryptonButton button)
    {
        Size measured = TextRenderer.MeasureText(button.Text, Font);
        button.AutoSize = false;
        button.Size = new Size(Math.Max(Scale(96), measured.Width + Scale(28)), Math.Max(Scale(28), measured.Height + Scale(12)));
    }

    private string Caption(KryptonDateRangePreset preset)
    {
        if (preset is KryptonStandardDateRangePreset standard && !standard.IsNameCustomized)
        {
            return KryptonManager.Strings.DateRangePickerStrings.GetName(standard.Kind);
        }

        return preset.Name;
    }

    private void ApplyPalette()
    {
        ApplyPalette(_panel);
        ApplyPalette(_presets);
        ApplyPalette(_calendar);
        ApplyPalette(_timeRow);
        ApplyPalette(_startTimeLabel);
        ApplyPalette(_endTimeLabel);
        ApplyPalette(_startTime);
        ApplyPalette(_endTime);
        ApplyPalette(_status);
        ApplyPalette(_clear);
        ApplyPalette(_apply);
        ApplyPalette(_cancel);
        Color back = _panel.StateNormal.GetBackColor1(PaletteState.Normal);
        if (back.A == 0)
        {
            back = _panel.StateCommon.GetBackColor1(PaletteState.Normal);
        }

        if (back.A != 0)
        {
            // Standard layout panels do not paint the palette. Match them to the panel or dark text sits on a light row.
            _table.BackColor = back;
            _buttons.BackColor = back;
            if (_timeRow.Controls.Count > 0 && _timeRow.Controls[0] is FlowLayoutPanel timeFlow)
            {
                timeFlow.BackColor = back;
            }
        }
    }

    private void ApplyPalette(VisualControlBase control)
    {
        if (_owner.PaletteMode == PaletteMode.Custom)
        {
            control.LocalCustomPalette = _owner.LocalCustomPalette;
        }
        else
        {
            control.PaletteMode = _owner.PaletteMode;
        }

        control.RightToLeft = _owner.RightToLeft;
    }

    private void ApplyPalette(KryptonPanel panel)
    {
        if (_owner.PaletteMode == PaletteMode.Custom)
        {
            panel.Palette = _owner.LocalCustomPalette;
        }
        else
        {
            panel.PaletteMode = _owner.PaletteMode;
        }

        panel.RightToLeft = _owner.RightToLeft;
    }

    private void Relayout(bool show)
    {
        int listWidth = _owner.ShowPresets ? Scale(168) : 0;
        Rectangle work = Screen.GetWorkingArea(_owner);
        bool previousSuppress = _suppress;
        _suppress = true;
        Size oneMonth = MeasureCalendar(1);
        Size twoMonths = MeasureCalendar(2);
        _suppress = previousSuppress;
        int pad = Scale(8);
        bool useTwo = twoMonths.Width + listWidth + (pad * 2) <= work.Width;
        Size calendarSize = useTwo ? twoMonths : oneMonth;
        if (!useTwo)
        {
            _suppress = true;
            calendarSize = MeasureCalendar(1);
            _suppress = previousSuppress;
        }

        int timeHeight = _owner.ShowTime ? Scale(36) : 0;
        int statusHeight = Scale(28);
        int buttonHeight = Math.Max(_clear.Height, Math.Max(_apply.Height, _cancel.Height)) + Scale(8);
        _timeRow.Visible = _owner.ShowTime;
        _timeRow.Height = timeHeight;
        _presets.Visible = listWidth > 0;
        _presets.MinimumSize = new Size(listWidth, calendarSize.Height);
        _calendar.MinimumSize = calendarSize;
        _table.Padding = new Padding(pad);
        _table.ColumnStyles[0] = new ColumnStyle(SizeType.Absolute, listWidth);
        _table.RowStyles[0] = new RowStyle(SizeType.Absolute, calendarSize.Height);
        _table.RowStyles[1] = new RowStyle(SizeType.Absolute, timeHeight);
        _table.RowStyles[2] = new RowStyle(SizeType.Absolute, statusHeight);
        _table.RowStyles[3] = new RowStyle(SizeType.Absolute, buttonHeight);
        var preferred = new Size(
            listWidth + calendarSize.Width + (pad * 2),
            calendarSize.Height + timeHeight + statusHeight + buttonHeight + (pad * 2));
        preferred.Width = Math.Min(Math.Max(preferred.Width, Scale(280)), work.Width);
        preferred.Height = Math.Min(preferred.Height, work.Height);
        Rectangle placed = Place(preferred, work);
        if (show)
        {
            Show(placed);
            _shown = true;
        }
        else if (IsHandleCreated)
        {
            SetBounds(placed.X, placed.Y, placed.Width, placed.Height);
        }

        // Parent after the popup has a width, so the month grid is not collapsed to the empty cell.
        if (_calendar.Parent != _table)
        {
            _table.Controls.Add(_calendar, 1, 0);
        }

        // Changing the month count rebuilds the grid and drops the selection. Put the draft back.
        if (_hasSelection && _draft != null)
        {
            _suppress = true;
            _calendar.SetAnchorSelection(_draft.Start.Date, _draft.End.Date, false);
            _suppress = previousSuppress;
        }
    }

    private Rectangle Place(Size size, Rectangle work)
    {
        Rectangle screen = _owner.RectangleToScreen(_owner.ClientRectangle);
        bool alignRight = _owner.DropDownAlign == LeftRightAlignment.Right;
        if (_owner.RightToLeft == RightToLeft.Yes)
        {
            alignRight = !alignRight;
        }

        int x = alignRight ? screen.Right - size.Width : screen.Left;
        int y = screen.Bottom;
        if (x + size.Width > work.Right)
        {
            x = screen.Right - size.Width;
        }

        if (x < work.Left)
        {
            x = screen.Right;
        }

        if (x < work.Left)
        {
            x = work.Left;
        }

        if (y + size.Height > work.Bottom)
        {
            y = screen.Top - size.Height;
        }

        if (y < work.Top)
        {
            y = work.Top;
        }

        if (x + size.Width > work.Right)
        {
            x = Math.Max(work.Left, work.Right - size.Width);
        }

        return new Rectangle(x, y, size.Width, size.Height);
    }

    /// <summary>
    /// Asks the calendar for the size of the requested number of month columns.
    /// </summary>
    /// <param name="monthsWide">Number of month columns.</param>
    /// <returns>The size the calendar snapped to.</returns>
    /// <remarks>
    /// Assigning <see cref="KryptonMonthCalendar.CalendarDimensions"/> measures the day grid.
    /// Forcing a wide <see cref="Control.Size"/> first makes one month stretch and then only one column fits.
    /// </remarks>
    private Size MeasureCalendar(int monthsWide)
    {
        // A parent cell narrower than two months makes AdjustSize collapse the dimensions.
        if (_calendar.Parent != null)
        {
            _calendar.Parent.Controls.Remove(_calendar);
        }

        var dimensions = new Size(Math.Max(1, monthsWide), 1);
        if (_calendar.CalendarDimensions == dimensions)
        {
            _calendar.CalendarDimensions = new Size(dimensions.Width + 1, 1);
        }

        _calendar.CalendarDimensions = dimensions;
        Size measured = _calendar.Size;
        if (measured.Width < Scale(120) || measured.Height < Scale(120))
        {
            return new Size(Scale(227) * Math.Max(1, monthsWide), Scale(186));
        }

        return measured;
    }

    private int Scale(int value) => (int)Math.Round(value * DeviceDpi / 96f);

    private KryptonDateTimePicker CreateTimePicker() =>
        new KryptonDateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            ShowUpDown = true,
            ShowCheckBox = false,
            Checked = true,
            Width = Scale(96)
        };

    private void OnCalendarDateChanged(object? sender, DateRangeEventArgs e)
    {
        if (_suppress)
        {
            return;
        }

        _hasSelection = true;
        RebuildDraft();
    }

    private void OnTimeChanged(object? sender, EventArgs e)
    {
        if (_suppress || !_owner.ShowTime)
        {
            return;
        }

        if (_hasSelection)
        {
            RebuildDraft();
        }
    }

    private void OnPresetSelected(object? sender, EventArgs e)
    {
        if (_suppress || _presets.SelectedItem is not PresetItem item)
        {
            return;
        }

        _owner.RaisePresetSelected(item.Preset);
        if (item.Preset.IsCustom)
        {
            return;
        }

        KryptonDateRange? range = item.Preset.Calculate(_owner.CreatePresetContext());
        if (range == null || KryptonDateRange.IsEntirelyOutside(range, _owner.MinDate, _owner.MaxDate))
        {
            return;
        }

        _suppress = true;
        _calendar.SetAnchorSelection(range.Start.Date, range.End.Date, false);
        if (_owner.ShowTime)
        {
            _startTime.Value = range.Start;
            _endTime.Value = range.End;
        }

        _suppress = false;
        _hasSelection = true;
        _draft = range;
        _draftInvalid = !KryptonDateRange.IsInsideBounds(range, _owner.MinDate, _owner.MaxDate);
        UpdateChrome();
    }

    private void ApplyDpiChange()
    {
        _dpiQueued = false;
        if (IsDisposed || !IsHandleCreated)
        {
            if (!IsDisposed)
            {
                Cancel();
            }

            return;
        }

        Relayout(false);
    }

    private void OnClearClick(object? sender, EventArgs e)
    {
        _hasSelection = false;
        _draft = null;
        _draftInvalid = false;
        UpdateChrome();
    }

    private void OnApplyClick(object? sender, EventArgs e) => Apply();

    private void OnCancelClick(object? sender, EventArgs e) => Cancel();

    private sealed class PresetItem
    {
        public PresetItem(KryptonDateRangePreset preset, string text)
        {
            Preset = preset;
            Text = text;
        }

        public KryptonDateRangePreset Preset { get; }

        public string Text { get; }

        public override string ToString() => Text;
    }
}
