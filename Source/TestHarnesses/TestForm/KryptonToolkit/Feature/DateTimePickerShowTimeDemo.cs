#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

namespace TestForm;

/// <summary>
/// Demo for issue #4724: optional time selection on <see cref="KryptonDateTimePicker"/>.
/// </summary>
public sealed class DateTimePickerShowTimeDemo : KryptonForm
{
    private readonly KryptonLabel _valueLabel;
    private readonly KryptonDateTimePicker _kryptonDateTime;

    public DateTimePickerShowTimeDemo()
    {
        Text = @"4724 — Date and time";
        Size = new Size(920, 560);
        StartPosition = FormStartPosition.CenterScreen;

        var instructions = new KryptonWrapLabel
        {
            Dock = DockStyle.Top,
            AutoSize = false,
            Height = 88,
            Padding = new Padding(12),
            Text =
                "Issue #4724: ShowTime is off by default, so the date-only picker is unchanged. " +
                "Turn it on to append the culture's short time to the closed control and to edit that time under the calendar. " +
                "The date and the time are one Value. Changing the day keeps the clock; changing the clock keeps the day. " +
                "Escape and a click outside close the popup and leave the last committed value. " +
                "The native picker on the left shows a date and time in the text box; its calendar does not include a time row."
        };

        var theme = new KryptonThemeComboBox
        {
            Dock = DockStyle.Top,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        _valueLabel = new KryptonLabel
        {
            Dock = DockStyle.Bottom,
            Height = 28,
            Values = { Text = @"Value:" }
        };

        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 4,
            Padding = new Padding(12)
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        table.Controls.Add(new KryptonLabel { Values = { Text = @"Native DateTimePicker" } }, 0, 0);
        table.Controls.Add(new KryptonLabel { Values = { Text = @"KryptonDateTimePicker" } }, 1, 0);

        var nativeDateTime = new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = @"dd MMM yyyy  hh:mm tt",
            Width = 240,
            Value = new DateTime(2026, 11, 24, 14, 30, 0)
        };
        _kryptonDateTime = CreatePicker(true);
        _kryptonDateTime.Value = new DateTime(2026, 11, 24, 14, 30, 45);
        Wire(_kryptonDateTime);

        var nativeUpDown = new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = @"dd MMM yyyy  hh:mm tt",
            ShowUpDown = true,
            Width = 240,
            Value = nativeDateTime.Value
        };
        var kryptonUpDown = CreatePicker(true);
        kryptonUpDown.ShowUpDown = true;
        kryptonUpDown.Value = _kryptonDateTime.Value;
        Wire(kryptonUpDown);

        var showTime = new KryptonCheckBox
        {
            Checked = true,
            AutoSize = true,
            Values = { Text = @"ShowTime" }
        };
        showTime.CheckedChanged += (_, _) =>
        {
            _kryptonDateTime.ShowTime = showTime.Checked;
            kryptonUpDown.ShowTime = showTime.Checked;
            Report();
        };

        var limits = new KryptonCheckBox
        {
            AutoSize = true,
            Values = { Text = @"Limit to 24 Nov 2026, 10:30–16:00" }
        };
        limits.CheckedChanged += (_, _) =>
        {
            DateTime min = limits.Checked ? new DateTime(2026, 11, 24, 10, 30, 0) : DateTimePicker.MinimumDateTime;
            DateTime max = limits.Checked ? new DateTime(2026, 11, 24, 16, 0, 0) : DateTimePicker.MaximumDateTime;
            _kryptonDateTime.MinDate = min;
            _kryptonDateTime.MaxDate = max;
            kryptonUpDown.MinDate = min;
            kryptonUpDown.MaxDate = max;
            Report();
        };

        var nullable = CreatePicker(true);
        nullable.ShowCheckBox = true;
        nullable.Value = _kryptonDateTime.Value;
        Wire(nullable);

        table.Controls.Add(Labeled(@"Calendar drop-down", nativeDateTime), 0, 1);
        table.Controls.Add(Labeled(@"Calendar drop-down (time row when ShowTime is on)", _kryptonDateTime), 1, 1);
        table.Controls.Add(Labeled(@"Spin buttons", nativeUpDown), 0, 2);
        table.Controls.Add(Labeled(@"Spin buttons (time fields in the text)", kryptonUpDown), 1, 2);

        var options = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            WrapContents = false,
            Padding = new Padding(0, 8, 0, 0)
        };
        options.Controls.Add(showTime);
        options.Controls.Add(limits);
        var nullableHost = Labeled(@"Nullable (clear the check box, then turn ShowTime off and on)", nullable);
        nullableHost.Dock = DockStyle.Top;
        nullableHost.Height = 64;

        var right = new KryptonPanel { Dock = DockStyle.Fill };
        right.Controls.Add(nullableHost);
        right.Controls.Add(options);
        table.Controls.Add(right, 1, 3);

        Controls.Add(table);
        Controls.Add(_valueLabel);
        Controls.Add(theme);
        Controls.Add(instructions);
        Report();
    }

    private void Wire(KryptonDateTimePicker picker)
    {
        picker.ValueChanged += (_, _) => Report();
        picker.ValueNullableChanged += (_, _) => Report();
        picker.CheckedChanged += (_, _) => Report();
    }

    private void Report()
    {
        string text = _kryptonDateTime.Checked
            ? _kryptonDateTime.Value.ToString(@"yyyy-MM-dd HH:mm:ss.fff") + @" " + _kryptonDateTime.Value.Kind
            : @"null";
        _valueLabel.Values.Text = @"Value: " + text + @"    ShowTime=" + _kryptonDateTime.ShowTime;
    }

    private static KryptonDateTimePicker CreatePicker(bool showTime) =>
        new KryptonDateTimePicker
        {
            ShowTime = showTime,
            Format = DateTimePickerFormat.Long,
            Width = 280
        };

    private static Control Labeled(string caption, Control editor)
    {
        var panel = new KryptonPanel { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 12, 4) };
        var label = new KryptonLabel
        {
            Dock = DockStyle.Top,
            Values = { Text = caption }
        };
        editor.Dock = DockStyle.Top;
        panel.Controls.Add(editor);
        panel.Controls.Add(label);
        return panel;
    }
}
