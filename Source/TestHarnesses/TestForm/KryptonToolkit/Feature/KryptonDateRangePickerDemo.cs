#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace TestForm;

/// <summary>
/// Exercises <see cref="KryptonDateRangePicker"/>: date-only, date-time, presets, limits, binding, and draft versus Apply.
/// </summary>
public sealed class KryptonDateRangePickerDemo : KryptonForm
{
    private readonly KryptonDateRangePicker _dates;
    private readonly KryptonDateRangePicker _times;
    private readonly KryptonDateRangePicker _limited;
    private readonly KryptonTextBox _bound;
    private readonly KryptonListBox _log;
    private readonly RangeModel _model = new RangeModel();
    private int _suspend;

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonDateRangePickerDemo"/> class.
    /// </summary>
    public KryptonDateRangePickerDemo()
    {
        Text = @"Date range picker";
        Size = new Size(980, 720);
        StartPosition = FormStartPosition.CenterScreen;

        var instructions = new KryptonWrapLabel
        {
            Dock = DockStyle.Top,
            AutoSize = false,
            Height = 110,
            Padding = new Padding(12),
            Text = "The closed editor shows the committed range. Type a range and press Enter, or click the text and edit it. " +
                   "The popup edits a draft: Apply commits it, Cancel, Escape, and a click outside discard it. " +
                   "Alt+Down or F4 opens the popup. The month grid, month and year presets, and weekend emphasis follow the current culture. " +
                   "A range outside Min/Max can be drafted, and Apply stays disabled until it fits. " +
                   "The native pickers mirror the committed date-only value; they are not the editor."
        };

        var theme = new KryptonThemeComboBox
        {
            Dock = DockStyle.Top,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        _dates = CreatePicker(false, @"No range selected");
        _times = CreatePicker(true, @"No range selected");
        _times.ShowTime = true;
        _limited = CreatePicker(false, @"Limited");
        _limited.MinDate = new DateTime(2026, 1, 1);
        _limited.MaxDate = new DateTime(2026, 1, 31);
        _dates.Presets.ResetToDefaults();
        _dates.Presets.Add(new KryptonOffsetDateRangePreset(@"Last 14 Days", -13, 0));

        _bound = new KryptonTextBox { ReadOnly = true, Dock = DockStyle.Top };
        var source = new BindingSource { DataSource = _model };
        // Formatting stays on so a null source becomes DBNull and KryptonDateRangeConverter maps it back to null.
        // DataSourceNullValue must be null so Clear + Apply writes null rather than DBNull.
        var binding = new Binding(nameof(KryptonDateRangePicker.Value), source, nameof(RangeModel.Range), true, DataSourceUpdateMode.OnPropertyChanged)
        {
            DataSourceNullValue = null
        };
        _dates.DataBindings.Add(binding);
        _dates.ValueChanged += (_, _) =>
        {
            _dates.DataBindings[nameof(KryptonDateRangePicker.Value)]?.WriteValue();
            ShowBound();
        };

        _log = new KryptonListBox { Dock = DockStyle.Fill };

        var nativeStart = new DateTimePicker { Enabled = false, Width = 180 };
        var nativeEnd = new DateTimePicker { Enabled = false, Width = 180 };
        _dates.ValueChanged += (_, _) =>
        {
            if (_dates.Value == null)
            {
                return;
            }

            nativeStart.Value = _dates.Value.Start;
            nativeEnd.Value = _dates.Value.End;
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 6,
            Padding = new Padding(12)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        AddRow(layout, 0, @"Date only", _dates);
        AddRow(layout, 1, @"Date and time", _times);
        AddRow(layout, 2, @"January 2026 only", _limited);
        AddRow(layout, 3, @"Bound value", _bound);
        AddRow(layout, 4, @"Native mirror", new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Controls = { nativeStart, nativeEnd }
        });
        layout.Controls.Add(new KryptonLabel { Text = @"Events" }, 0, 5);
        layout.Controls.Add(_log, 1, 5);

        Controls.Add(layout);
        Controls.Add(theme);
        Controls.Add(instructions);
        ShowBound();
    }

    private KryptonDateRangePicker CreatePicker(bool showTime, string nullText)
    {
        var picker = new KryptonDateRangePicker
        {
            Dock = DockStyle.Top,
            NullText = nullText,
            ShowTime = showTime
        };
        picker.DropDown += (_, _) => Log(picker, @"DropDown");
        picker.CloseUp += (_, args) => Log(picker, args.Applied ? @"CloseUp Apply" : @"CloseUp Cancel");
        picker.PresetSelected += (_, args) => Log(picker, @"Preset " + args.Preset.Name);
        picker.ValueChanged += (_, _) => Log(picker, @"Value " + picker.GetDisplayText());
        return picker;
    }

    private void ShowBound()
    {
        _bound.Text = _model.Range == null
            ? @"Binding: empty"
            : @"Binding: " + _model.Range.ToDisplayString(string.Empty, string.Empty, null);
    }

    private void Log(KryptonDateRangePicker picker, string message)
    {
        if (_suspend > 0 || _log == null)
        {
            return;
        }

        _suspend++;
        _log.Items.Insert(0, DateTime.Now.ToString("HH:mm:ss ") + message);
        _suspend--;
    }

    private static void AddRow(TableLayoutPanel layout, int row, string caption, Control editor)
    {
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, row == 5 ? 220 : 40));
        layout.Controls.Add(new KryptonLabel { Text = caption }, 0, row);
        layout.Controls.Add(editor, 1, row);
    }

    private sealed class RangeModel
    {
        public KryptonDateRange? Range { get; set; }
    }
}
