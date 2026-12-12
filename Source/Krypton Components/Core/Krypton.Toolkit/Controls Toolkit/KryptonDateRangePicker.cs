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
/// Displays an inclusive date range and edits it in a themed popup.
/// </summary>
/// <remarks>
/// <para>
/// This control is an original Krypton editor. It was designed and implemented independently.
/// DevExpress documentation was not used beyond the functional concepts already listed in the issue.
/// No DevExpress source, binaries, assets, or implementation details were used.
/// Rendering and assets come from Krypton Toolkit or are original to this control.
/// </para>
/// <para>
/// <see cref="Value"/> is the committed range. The popup edits a draft and commits it only on Apply.
/// Cancel, Escape, and a click outside the popup discard the draft.
/// The closed editor shows the range and parses a typed range when Enter is pressed or the control loses focus.
/// </para>
/// </remarks>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(KryptonDateRangePicker), "ToolboxBitmaps.KryptonDateRangePicker.bmp")]
[DefaultEvent(nameof(ValueChanged))]
[DefaultProperty(nameof(Value))]
[DefaultBindingProperty(nameof(Value))]
[Designer("Krypton.Toolkit.KryptonDateRangePickerDesigner, " + KryptonWinFormsDesignerSdk.AssemblyName)]
[DesignerCategory(@"code")]
[Description(@"Selects an inclusive start and end date, with optional times and presets.")]
public class KryptonDateRangePicker : VisualControlBase, IContentValues
{
    private const int DefaultControlHeight = 22;
    private static readonly TimeSpan DefaultTimeIncrement = TimeSpan.FromMinutes(30);

    private readonly ViewDrawContent _drawText;
    private readonly ViewLayoutDocker _drawDockerInner;
    private readonly ViewDrawDocker _drawDockerOuter;
    private readonly ViewLayoutStretch _dropStretch;
    private readonly ViewDrawDateRangeDropButton _dropButton;
    private readonly InputPulsingBorderViewIntegration _pulsingBorder;
    private readonly KryptonDateRangePresetCollection _presets;
    private readonly ToolTip _toolTip;
    private VisualDateRangePopup? _popup;
    private PaletteInputControlTripleRedirect _stateCommon;
    private PaletteInputControlTripleStates _stateDisabled;
    private PaletteInputControlTripleStates _stateNormal;
    private PaletteInputControlTripleStates _stateActive;
    private InputControlStyle _inputControlStyle;
    private KryptonDateRange? _value;
    private bool _editing;
    private bool _editReplace;
    private string _editText = string.Empty;
    private KryptonWeekendDays? _weekendDays;
    private DateTime _minDate;
    private DateTime _maxDate;
    private bool _showTime;
    private bool _showPresets;
    private bool _readOnly;
    private bool _applying;
    private bool _suspendPresetCustomize;
    private string _dateFormat;
    private string _timeFormat;
    private string _nullText;
    private TimeSpan _timeIncrement;
    private bool _mouseOver;

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonDateRangePicker"/> class.
    /// </summary>
    public KryptonDateRangePicker()
    {
        SetStyle(ControlStyles.FixedHeight, true);
        SetStyle(ControlStyles.Selectable, true);
        TabStop = true;
        _inputControlStyle = InputControlStyle.Standalone;
        _minDate = DateTimePicker.MinimumDateTime;
        _maxDate = DateTimePicker.MaximumDateTime;
        _showPresets = true;
        _dateFormat = string.Empty;
        _timeFormat = string.Empty;
        _nullText = string.Empty;
        _timeIncrement = DefaultTimeIncrement;
        DropDownAlign = LeftRightAlignment.Left;
        FirstDayOfWeek = Day.Default;
        _presets = new KryptonDateRangePresetCollection();
        _presets.Changed += OnPresetsChanged;
        _toolTip = new ToolTip();

        _stateCommon = new PaletteInputControlTripleRedirect(Redirector, PaletteBackStyle.InputControlStandalone, PaletteBorderStyle.InputControlStandalone, PaletteContentStyle.InputControlStandalone, NeedPaintDelegate);
        _stateDisabled = new PaletteInputControlTripleStates(_stateCommon, NeedPaintDelegate);
        _stateNormal = new PaletteInputControlTripleStates(_stateCommon, NeedPaintDelegate);
        _stateActive = new PaletteInputControlTripleStates(_stateCommon, NeedPaintDelegate);

        _drawText = new ViewDrawContent(_stateNormal.Content, this, VisualOrientation.Top);
        _drawDockerInner = new ViewLayoutDocker { IgnoreRightToLeftLayout = true };
        _drawDockerInner.Add(_drawText, ViewDockStyle.Fill);

        var paletteDropDown = new PaletteTripleToPalette(Redirector, PaletteBackStyle.ButtonInputControl, PaletteBorderStyle.ButtonInputControl, PaletteContentStyle.ButtonInputControl);
        _dropButton = new ViewDrawDateRangeDropButton(this, paletteDropDown, new PaletteMetricRedirect(Redirector), NeedPaintDelegate);
        _dropButton.Click += OnDropButtonClick;
        _dropStretch = new ViewLayoutStretch(Orientation.Vertical) { _dropButton };
        _drawDockerInner.Add(_dropStretch, ViewDockStyle.Right);

        _drawDockerOuter = new ViewDrawDocker(_stateNormal.Back, _stateNormal.Border)
        {
            { new ViewLayoutPadding(new Padding(2, 0, 1, 0), _drawDockerInner), ViewDockStyle.Fill }
        };
        _pulsingBorder = new InputPulsingBorderViewIntegration(this, NeedPaintDelegate, () => IsActive, GetTripleState, _drawDockerOuter);
        ViewManager = new ViewManager(this, _pulsingBorder.ViewRoot);
        UpdateStateAndPalettes();
    }

    /// <summary>Occurs when the committed start date changes.</summary>
    [Category(@"Property Changed")]
    [Description(@"Occurs when the committed start date changes.")]
    public event EventHandler? StartDateChanged;

    /// <summary>Occurs when the committed end date changes.</summary>
    [Category(@"Property Changed")]
    [Description(@"Occurs when the committed end date changes.")]
    public event EventHandler? EndDateChanged;

    /// <summary>Occurs when the committed range changes.</summary>
    [Category(@"Property Changed")]
    [Description(@"Occurs when the committed range changes.")]
    public event EventHandler? ValueChanged;

    /// <summary>Occurs when a preset is chosen in the open popup. The committed value is unchanged.</summary>
    [Category(@"Action")]
    [Description(@"Occurs when a preset is chosen in the open popup.")]
    public event EventHandler<KryptonDateRangePresetEventArgs>? PresetSelected;

    /// <summary>Occurs before the popup opens. Cancel to keep it closed.</summary>
    [Category(@"Action")]
    [Description(@"Occurs before the popup opens.")]
    public event EventHandler<KryptonDateRangeDropArgs>? DropDown;

    /// <summary>Occurs after the popup closes.</summary>
    [Category(@"Action")]
    [Description(@"Occurs after the popup closes.")]
    public event EventHandler<KryptonDateRangeCloseArgs>? CloseUp;

    /// <summary>Gets or sets the committed range. <see langword="null"/> is an empty selection.</summary>
    [Category(@"Data")]
    [Description(@"Committed inclusive range. Null is an empty selection.")]
    [Bindable(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public KryptonDateRange? Value
    {
        get => _value;
        set
        {
            if (Equals(_value, value))
            {
                return;
            }

            if (value != null && !KryptonDateRange.IsInsideBounds(value, _minDate, _maxDate))
            {
                ThrowHelper.ThrowArgumentOutOfRangeException(nameof(value), @"The range is outside the minimum and maximum dates.");
            }

            KryptonDateRange? previous = _value;
            _value = value;
            RaiseCommitted(previous, value);
            _popup?.ResetDraft(value);
            UpdateToolTip();
            PerformNeedPaint(true);
        }
    }

    /// <summary>Gets or sets the committed start. Setting one side of an empty selection creates a single day.</summary>
    [Category(@"Data")]
    [Description(@"Committed start. Setting one side of an empty selection creates a single day.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public DateTime? StartDate
    {
        get => _value?.Start;
        set => SetEndpoint(value, true);
    }

    /// <summary>Gets or sets the committed end. Setting one side of an empty selection creates a single day.</summary>
    [Category(@"Data")]
    [Description(@"Committed end. Setting one side of an empty selection creates a single day.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public DateTime? EndDate
    {
        get => _value?.End;
        set => SetEndpoint(value, false);
    }

    /// <summary>Gets or sets the earliest committed instant.</summary>
    [Category(@"Behavior")]
    [Description(@"Earliest date that can be committed.")]
    public DateTime MinDate
    {
        get => _minDate;
        set => SetLimit(value, true);
    }

    /// <summary>Gets or sets the latest committed instant.</summary>
    [Category(@"Behavior")]
    [Description(@"Latest date that can be committed.")]
    public DateTime MaxDate
    {
        get => _maxDate;
        set => SetLimit(value, false);
    }

    /// <summary>Gets or sets a value indicating whether the editors and the display include a time.</summary>
    [Category(@"Behavior")]
    [Description(@"Store and display a time of day on each endpoint.")]
    [DefaultValue(false)]
    public bool ShowTime
    {
        get => _showTime;
        set
        {
            if (_showTime == value)
            {
                return;
            }

            _showTime = value;
            if (_value != null)
            {
                KryptonDateRange converted = value ? _value.ToDateTime() : _value.ToDateOnly();
                if (!Equals(_value, converted))
                {
                    Value = converted;
                }
            }

            _popup?.ResetDraft(Value);
            UpdateToolTip();
            PerformNeedPaint(true);
        }
    }

    /// <summary>Gets or sets a value indicating whether the popup shows the preset list.</summary>
    [Category(@"Behavior")]
    [Description(@"Show the preset list in the popup.")]
    [DefaultValue(true)]
    public bool ShowPresets
    {
        get => _showPresets;
        set
        {
            if (_showPresets != value)
            {
                _showPresets = value;
                _popup?.ResetDraft(Value);
            }
        }
    }

    /// <summary>Gets or sets the date format. An empty string uses the culture short date.</summary>
    [Category(@"Appearance")]
    [Description(@"Date format. Empty uses the culture short date.")]
    [DefaultValue("")]
    [Localizable(true)]
    public string DateFormat
    {
        get => _dateFormat;
        set
        {
            value ??= string.Empty;
            if (_dateFormat != value)
            {
                _dateFormat = value;
                UpdateToolTip();
                PerformNeedPaint(true);
                _popup?.ResetDraft(Value);
            }
        }
    }

    /// <summary>Gets or sets the time format. An empty string uses the culture short time.</summary>
    [Category(@"Appearance")]
    [Description(@"Time format. Empty uses the culture short time.")]
    [DefaultValue("")]
    [Localizable(true)]
    public string TimeFormat
    {
        get => _timeFormat;
        set
        {
            value ??= string.Empty;
            if (_timeFormat != value)
            {
                _timeFormat = value;
                UpdateToolTip();
                PerformNeedPaint(true);
                _popup?.ResetDraft(Value);
            }
        }
    }

    /// <summary>Gets or sets the text shown when <see cref="Value"/> is <see langword="null"/>.</summary>
    [Category(@"Appearance")]
    [Description(@"Text shown when no range is committed.")]
    [DefaultValue("")]
    [Localizable(true)]
    public string NullText
    {
        get => _nullText;
        set
        {
            value ??= string.Empty;
            if (_nullText != value)
            {
                _nullText = value;
                UpdateToolTip();
                PerformNeedPaint(true);
            }
        }
    }

    /// <summary>Gets or sets a value indicating whether the popup stays closed.</summary>
    [Category(@"Behavior")]
    [Description(@"Keep the display and refuse to open the popup.")]
    [DefaultValue(false)]
    public bool ReadOnly
    {
        get => _readOnly;
        set
        {
            if (_readOnly != value)
            {
                _readOnly = value;
                if (value)
                {
                    CloseDropDown(false);
                }

                _dropButton.Enabled = Enabled && !value;
                PerformNeedPaint(true);
            }
        }
    }

    /// <summary>Gets or sets which edge of the control the popup aligns to.</summary>
    [Category(@"Behavior")]
    [Description(@"Edge of the control the popup aligns to.")]
    [DefaultValue(LeftRightAlignment.Left)]
    public LeftRightAlignment DropDownAlign { get; set; }

    /// <summary>Gets or sets the first day of the week. <see cref="Day.Default"/> uses the culture.</summary>
    [Category(@"Behavior")]
    [Description(@"First day of the week. Default uses the culture.")]
    [DefaultValue(Day.Default)]
    public Day FirstDayOfWeek { get; set; }

    /// <summary>
    /// Gets or sets the days drawn bold in the popup. Null follows the current culture.
    /// </summary>
    /// <remarks>
    /// Many Middle Eastern cultures use Friday and Saturday. Other cultures use Saturday and Sunday.
    /// </remarks>
    [Category(@"Behavior")]
    [Description(@"Days drawn bold in the popup. Null follows the current culture.")]
    [DefaultValue(null)]
    public KryptonWeekendDays? WeekendDays
    {
        get => _weekendDays;
        set
        {
            if (_weekendDays != value)
            {
                _weekendDays = value;
                _popup?.ApplyCulture();
            }
        }
    }

    /// <summary>Restores <see cref="WeekendDays"/> so the culture chooses the days.</summary>
    public void ResetWeekendDays() => WeekendDays = null;

    private bool ShouldSerializeWeekendDays() => _weekendDays.HasValue;

    /// <summary>Gets the weekend days for <paramref name="culture"/>.</summary>
    /// <param name="culture">Culture to read. Null uses the current culture.</param>
    /// <returns>Friday and Saturday, or Saturday and Sunday.</returns>
    public static KryptonWeekendDays WeekendDaysFor(CultureInfo? culture)
    {
        culture ??= CultureInfo.CurrentCulture;
        string region = RegionOf(culture);
        if (IsFridaySaturday(region) || (region.Length != 2 && IsFridaySaturdayLanguage(culture)))
        {
            return KryptonWeekendDays.Friday | KryptonWeekendDays.Saturday;
        }

        return KryptonWeekendDays.Saturday | KryptonWeekendDays.Sunday;
    }

    /// <summary>Weekend days after applying an explicit override.</summary>
    internal KryptonWeekendDays EffectiveWeekendDays => _weekendDays ?? WeekendDaysFor(CultureInfo.CurrentCulture);

    /// <summary>Gets or sets the interval added or subtracted by the time spin buttons.</summary>
    [Category(@"Behavior")]
    [Description(@"Interval added or subtracted by the time spin buttons.")]
    public TimeSpan TimeIncrement
    {
        get => _timeIncrement;
        set
        {
            if (value <= TimeSpan.Zero)
            {
                ThrowHelper.ThrowArgumentOutOfRangeException(nameof(value), @"The time increment must be positive.");
            }

            _timeIncrement = value;
            _popup?.ResetDraft(Value);
        }
    }

    /// <summary>Gets the presets shown in the popup.</summary>
    [Category(@"Data")]
    [Description(@"Presets shown in the popup.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    [Editor(typeof(KryptonDateRangePresetCollectionEditor), typeof(UITypeEditor))]
    public KryptonDateRangePresetCollection Presets => _presets;

    /// <summary>Gets or sets a value indicating whether <see cref="Presets"/> should be serialized.</summary>
    [Browsable(false)]
    [DefaultValue(false)]
    public bool PresetsModified { get; set; }

    /// <summary>Gets a value indicating whether the popup is open.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsDropped { get; private set; }

    /// <summary>Gets a value indicating whether the control should draw as active.</summary>
    [Browsable(false)]
    public bool IsActive => DesignMode || ContainsFocus || _mouseOver || IsDropped;

    /// <summary>Gets or sets the input border style.</summary>
    [Category(@"Visuals")]
    [Description(@"Input control style.")]
    public InputControlStyle InputControlStyle
    {
        get => _inputControlStyle;
        set
        {
            if (_inputControlStyle != value)
            {
                _inputControlStyle = value;
                _stateCommon.SetStyles(value);
                PerformNeedPaint(true);
            }
        }
    }

    /// <summary>Gets the common input palette.</summary>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining common input appearance.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteInputControlTripleRedirect StateCommon => _stateCommon;

    /// <summary>Gets the disabled input palette.</summary>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining disabled input appearance.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteInputControlTripleStates StateDisabled => _stateDisabled;

    /// <summary>Gets the normal input palette.</summary>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining normal input appearance.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteInputControlTripleStates StateNormal => _stateNormal;

    /// <summary>Gets the active input palette.</summary>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining active input appearance.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteInputControlTripleStates StateActive => _stateActive;

    /// <summary>Drop-down button bounds in client coordinates.</summary>
    internal Rectangle DropButtonBounds => _dropButton.ClientRectangle;

    /// <summary>Opens the popup unless the control is read-only, disabled, or the drop-down is cancelled.</summary>
    public void ShowDropDown()
    {
        if (!Enabled || _readOnly || IsDropped)
        {
            return;
        }

        if (_editing && !TryCommitEdit(revertOnFailure: false))
        {
            return;
        }

        EnsureDefaultPresets();
        var args = new KryptonDateRangeDropArgs();
        DropDown?.Invoke(this, args);
        if (args.Cancel)
        {
            return;
        }

        _popup = new VisualDateRangePopup(this);
        _popup.DismissedDelegate = OnPopupDismissed;
        IsDropped = true;
        _dropButton.Enabled = true;
        PerformNeedPaint(true);
        _popup.ShowPopup();
        NotifyAccessibilityStructure();
    }

    /// <summary>Closes the popup.</summary>
    /// <param name="apply"><see langword="true"/> to commit a valid draft. <see langword="false"/> discards it.</param>
    public void CloseDropDown(bool apply)
    {
        if (_popup == null)
        {
            return;
        }

        if (apply)
        {
            _popup.Apply();
        }
        else
        {
            _popup.Cancel();
        }
    }

    /// <summary>Text currently drawn in the closed editor.</summary>
    /// <returns>The formatted range, or <see cref="NullText"/> when nothing is committed.</returns>
    public string GetDisplayText() =>
        _value == null ? _nullText : _value.ToDisplayString(_dateFormat, _timeFormat, CultureInfo.CurrentCulture);

    /// <inheritdoc />
    public Image? GetImage(PaletteState state) => null;

    /// <inheritdoc />
    public Color GetImageTransparentColor(PaletteState state) => SharedStaticVariables.EMPTY_COLOR;

    /// <inheritdoc />
    public string GetShortText() => _editing ? _editText : GetDisplayText();

    /// <inheritdoc />
    public string GetLongText() => string.Empty;

    /// <inheritdoc />
    public Image? GetOverlayImage(PaletteState state) => null;

    /// <inheritdoc />
    public Color GetOverlayImageTransparentColor(PaletteState state) => SharedStaticVariables.EMPTY_COLOR;

    /// <inheritdoc />
    public OverlayImagePosition GetOverlayImagePosition(PaletteState state) => OverlayImagePosition.TopRight;

    /// <inheritdoc />
    public OverlayImageScaleMode GetOverlayImageScaleMode(PaletteState state) => OverlayImageScaleMode.None;

    /// <inheritdoc />
    public float GetOverlayImageScaleFactor(PaletteState state) => 0.5f;

    /// <inheritdoc />
    public Size GetOverlayImageFixedSize(PaletteState state) => new Size(16, 16);

    /// <inheritdoc />
    public override Size GetPreferredSize(Size proposedSize)
    {
        Size size = ViewManager != null ? ViewManager.GetPreferredSize(Renderer, proposedSize) : base.GetPreferredSize(proposedSize);
        if (size.Height < DefaultControlHeight && string.IsNullOrWhiteSpace(GetShortText()))
        {
            size.Height = DefaultControlHeight;
        }

        if (MinimumControlHeight > 0)
        {
            size.Height = Math.Max(MinimumControlHeight, size.Height);
        }

        return size;
    }

    /// <summary>Builds the context used to calculate presets.</summary>
    internal KryptonDateRangePresetContext CreatePresetContext() =>
        new KryptonDateRangePresetContext(DateTime.Today, ResolveFirstDayOfWeek(), _showTime, _minDate, _maxDate, CultureInfo.CurrentCulture.Calendar);

    /// <summary>Popup calendar accessibility object while the popup is open.</summary>
    internal AccessibleObject? PopupCalendarAccessibility => IsDropped ? _popup?.CalendarAccessibility : null;

    /// <summary>Raises <see cref="PresetSelected"/>.</summary>
    /// <param name="preset">Preset the user chose.</param>
    internal void RaisePresetSelected(KryptonDateRangePreset preset) =>
        PresetSelected?.Invoke(this, new KryptonDateRangePresetEventArgs(preset));

    /// <summary>Assigns the committed value from Apply.</summary>
    /// <param name="draft">Draft to commit. <see langword="null"/> clears the selection.</param>
    internal void CommitFromPopup(KryptonDateRange? draft)
    {
        _applying = true;
        Value = draft;
    }

    /// <inheritdoc />
    protected override void OnCreateControl()
    {
        base.OnCreateControl();
        EnsureDefaultPresets();
        UpdateToolTip();
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _presets.Changed -= OnPresetsChanged;
            if (_popup != null)
            {
                _applying = false;
                _popup.Dispose();
            }

            _toolTip.Dispose();
            _pulsingBorder.Dispose();
        }

        base.Dispose(disposing);
    }

    /// <inheritdoc />
    protected override AccessibleObject CreateAccessibilityInstance() =>
        new KryptonDateRangePickerAccessibleObject(this);

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        if (!Enabled)
        {
            CloseDropDown(false);
        }

        _dropButton.Enabled = Enabled && !_readOnly;
        _drawDockerOuter.Enabled = Enabled;
        UpdateStateAndPalettes();
        PerformNeedPaint(true);
        base.OnEnabledChanged(e);
    }

    /// <inheritdoc />
    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        UpdateStateAndPalettes();
        PerformNeedPaint(true);
    }

    /// <inheritdoc />
    protected override void OnLostFocus(EventArgs e)
    {
        if (_editing)
        {
            TryCommitEdit(revertOnFailure: true);
        }

        base.OnLostFocus(e);
        UpdateStateAndPalettes();
        PerformNeedPaint(true);
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left || !Enabled || _readOnly || IsDropped || DropButtonBounds.Contains(e.Location))
        {
            return;
        }

        BeginEdit(replaceOnNextChar: true);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (_editing && e.KeyCode == Keys.Back)
        {
            _editReplace = false;
            if (_editText.Length > 0)
            {
                _editText = _editText.Substring(0, _editText.Length - 1);
            }

            e.Handled = true;
            PerformNeedPaint(true);
        }

        base.OnKeyDown(e);
    }

    /// <inheritdoc />
    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        if (Enabled && !_readOnly && !IsDropped && !char.IsControl(e.KeyChar))
        {
            if (!_editing)
            {
                BeginEdit(replaceOnNextChar: true);
            }

            if (_editReplace)
            {
                _editText = string.Empty;
                _editReplace = false;
            }

            _editText += e.KeyChar;
            e.Handled = true;
            PerformNeedPaint(true);
        }

        base.OnKeyPress(e);
    }

    /// <inheritdoc />
    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _mouseOver = true;
        UpdateStateAndPalettes();
        PerformNeedPaint(true);
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _mouseOver = false;
        UpdateStateAndPalettes();
        PerformNeedPaint(true);
    }

    /// <inheritdoc />
    protected override void OnRightToLeftChanged(EventArgs e)
    {
        UpdateForRightToLeft();
        base.OnRightToLeftChanged(e);
    }

    /// <inheritdoc />
    protected override bool ProcessDialogKey(Keys keyData)
    {
        if (_editing && !IsDropped && keyData == Keys.Enter)
        {
            TryCommitEdit(revertOnFailure: false);
            return true;
        }

        if (_editing && !IsDropped && keyData == Keys.Escape)
        {
            CancelEdit();
            return true;
        }

        if (Enabled && !_readOnly && (keyData == (Keys.Alt | Keys.Down) || keyData == Keys.F4))
        {
            if (IsDropped)
            {
                CloseDropDown(false);
            }
            else
            {
                ShowDropDown();
            }

            return true;
        }

        return base.ProcessDialogKey(keyData);
    }

    /// <inheritdoc />
    protected override void OnLayout(LayoutEventArgs levent)
    {
        if (!IsDisposed)
        {
            Height = PreferredHeight;
        }

        base.OnLayout(levent);
        UpdateToolTip();
    }

    /// <inheritdoc />
    protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
    {
        if ((specified & BoundsSpecified.Height) == BoundsSpecified.Height)
        {
            height = PreferredHeight;
        }

        base.SetBoundsCore(x, y, width, height, specified);
    }

    /// <inheritdoc />
    protected override Size DefaultSize => new Size(240, PreferredHeight);

    private int PreferredHeight
    {
        get
        {
            Size preferred = GetPreferredSize(new Size(int.MaxValue, int.MaxValue));
            return preferred.Height > 0 ? preferred.Height : DefaultControlHeight;
        }
    }

    private bool ShouldSerializeValue() => _value != null;

    /// <summary>Clears the committed range.</summary>
    public void ResetValue() => Value = null;

    private bool ShouldSerializeMinDate() => _minDate != DateTimePicker.MinimumDateTime;

    /// <summary>Restores <see cref="MinDate"/>.</summary>
    public void ResetMinDate() => MinDate = DateTimePicker.MinimumDateTime;

    private bool ShouldSerializeMaxDate() => _maxDate != DateTimePicker.MaximumDateTime;

    /// <summary>Restores <see cref="MaxDate"/>.</summary>
    public void ResetMaxDate() => MaxDate = DateTimePicker.MaximumDateTime;

    private bool ShouldSerializeTimeIncrement() => _timeIncrement != DefaultTimeIncrement;

    /// <summary>Restores <see cref="TimeIncrement"/>.</summary>
    public void ResetTimeIncrement() => TimeIncrement = DefaultTimeIncrement;

    private bool ShouldSerializePresets() => PresetsModified;

    /// <summary>Restores the factory presets.</summary>
    public void ResetPresets()
    {
        _suspendPresetCustomize = true;
        _presets.ResetToDefaults();
        _suspendPresetCustomize = false;
        PresetsModified = false;
        _popup?.ReloadPresets();
    }

    private void ResetInputControlStyle() => InputControlStyle = InputControlStyle.Standalone;

    private bool ShouldSerializeInputControlStyle() => InputControlStyle != InputControlStyle.Standalone;

    private bool ShouldSerializeStateCommon() => !_stateCommon.IsDefault;

    private bool ShouldSerializeStateDisabled() => !_stateDisabled.IsDefault;

    private bool ShouldSerializeStateNormal() => !_stateNormal.IsDefault;

    private bool ShouldSerializeStateActive() => !_stateActive.IsDefault;

    private void SetEndpoint(DateTime? value, bool start)
    {
        if (value == null)
        {
            Value = null;
            return;
        }

        if (_value == null)
        {
            DateTime day = value.Value;
            Value = _showTime
                ? KryptonDateRange.Create(DateTime.SpecifyKind(day.Date, day.Kind), KryptonDateRangeEngine.EndOfDay(day, day.Kind), true)
                : KryptonDateRange.Create(day, day, false);
            return;
        }

        DateTime other = start ? _value.End : _value.Start;
        DateTime chosen = value.Value;
        bool inverted = _showTime
            ? (start ? chosen > other : other > chosen)
            : (start ? chosen.Date > other.Date : other.Date > chosen.Date);
        if (inverted)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(start ? nameof(StartDate) : nameof(EndDate), @"The start of the range is later than the end.");
        }

        Value = KryptonDateRange.Create(start ? chosen : other, start ? other : chosen, _showTime);
    }

    private void SetLimit(DateTime value, bool minimum)
    {
        if (value < DateTimePicker.MinimumDateTime || value > DateTimePicker.MaximumDateTime)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(minimum ? nameof(MinDate) : nameof(MaxDate), @"The date is outside the supported calendar range.");
        }

        if (minimum)
        {
            if (value > _maxDate)
            {
                ThrowHelper.ThrowArgumentOutOfRangeException(nameof(MinDate), @"The minimum date is later than the maximum date.");
            }

            if (value == _minDate)
            {
                return;
            }

            _minDate = value;
        }
        else
        {
            if (value < _minDate)
            {
                ThrowHelper.ThrowArgumentOutOfRangeException(nameof(MaxDate), @"The maximum date is earlier than the minimum date.");
            }

            if (value == _maxDate)
            {
                return;
            }

            _maxDate = value;
        }

        ClampCommitted();
        _popup?.ResetDraft(Value);
    }

    private void ClampCommitted()
    {
        if (_value == null)
        {
            return;
        }

        if (KryptonDateRange.TryClamp(_value, _minDate, _maxDate, out KryptonDateRange? clamped))
        {
            Value = clamped;
        }
        else
        {
            Value = null;
        }
    }

    private void RaiseCommitted(KryptonDateRange? previous, KryptonDateRange? value)
    {
        if (!SamePoint(previous?.Start, value?.Start))
        {
            StartDateChanged?.Invoke(this, EventArgs.Empty);
        }

        if (!SamePoint(previous?.End, value?.End))
        {
            EndDateChanged?.Invoke(this, EventArgs.Empty);
        }

        ValueChanged?.Invoke(this, EventArgs.Empty);
    }

    private static bool SamePoint(DateTime? left, DateTime? right)
    {
        if (!left.HasValue || !right.HasValue)
        {
            return left.HasValue == right.HasValue;
        }

        return left.Value == right.Value && left.Value.Kind == right.Value.Kind;
    }

    private void EnsureDefaultPresets()
    {
        if (!PresetsModified && _presets.Count == 0)
        {
            _suspendPresetCustomize = true;
            _presets.ResetToDefaults();
            _suspendPresetCustomize = false;
        }
    }

    private void OnPresetsChanged(object? sender, EventArgs e)
    {
        if (!_suspendPresetCustomize)
        {
            PresetsModified = true;
        }

        _popup?.ReloadPresets();
    }

    private void OnDropButtonClick(object? sender, EventArgs e)
    {
        if (IsDropped)
        {
            CloseDropDown(false);
        }
        else
        {
            ShowDropDown();
        }
    }

    private void OnPopupDismissed(object? sender, EventArgs e)
    {
        bool applied = _applying;
        _applying = false;
        _popup = null;
        IsDropped = false;
        _dropButton.RemoveFixed();
        _dropButton.Enabled = Enabled && !_readOnly;
        CloseUp?.Invoke(this, new KryptonDateRangeCloseArgs(applied, Value));
        UpdateStateAndPalettes();
        PerformNeedPaint(true);
        NotifyAccessibilityStructure();
    }

    private void NotifyAccessibilityStructure()
    {
        if (!IsHandleCreated)
        {
            return;
        }

        AccessibilityNotifyClients(AccessibleEvents.StateChange, -1);
        AccessibilityNotifyClients(AccessibleEvents.Reorder, -1);
    }

    private void BeginEdit(bool replaceOnNextChar)
    {
        _editing = true;
        _editReplace = replaceOnNextChar;
        _editText = GetDisplayText();
        PerformNeedPaint(true);
    }

    private void CancelEdit()
    {
        _editing = false;
        _editReplace = false;
        _editText = string.Empty;
        PerformNeedPaint(true);
    }

    private bool TryCommitEdit(bool revertOnFailure)
    {
        if (!_editing)
        {
            return true;
        }

        string text = _editText.Trim();
        bool empty = text.Length == 0
                     || (_nullText.Length > 0 && string.Equals(text, _nullText, StringComparison.CurrentCulture));
        KryptonDateRange? range = null;
        bool parsed = empty || KryptonDateRange.TryParse(text, _showTime, _dateFormat, _timeFormat, CultureInfo.CurrentCulture, out range);
        if (empty)
        {
            range = null;
        }

        if (!parsed)
        {
            if (revertOnFailure)
            {
                CancelEdit();
            }

            return revertOnFailure;
        }

        _editing = false;
        _editReplace = false;
        try
        {
            Value = range;
        }
        catch (ArgumentOutOfRangeException)
        {
            if (!revertOnFailure)
            {
                _editing = true;
                return false;
            }
        }

        PerformNeedPaint(true);
        return true;
    }

    private static string RegionOf(CultureInfo culture)
    {
        int dash = culture.Name.LastIndexOf('-');
        if (dash < 0 || dash >= culture.Name.Length - 1)
        {
            return string.Empty;
        }

        return culture.Name.Substring(dash + 1);
    }

    private static bool IsFridaySaturday(string region)
    {
        switch (region.ToUpperInvariant())
        {
            case "AE":
            case "AF":
            case "BD":
            case "BH":
            case "DJ":
            case "DZ":
            case "EG":
            case "IL":
            case "IQ":
            case "IR":
            case "JO":
            case "KW":
            case "LY":
            case "MV":
            case "OM":
            case "PS":
            case "QA":
            case "SA":
            case "SD":
            case "SY":
            case "YE":
                return true;
            default:
                return false;
        }
    }

    private static bool IsFridaySaturdayLanguage(CultureInfo culture)
    {
        switch (culture.TwoLetterISOLanguageName)
        {
            case "ar":
            case "fa":
            case "ps":
                return true;
            default:
                return culture.Name.StartsWith("prs", StringComparison.OrdinalIgnoreCase);
        }
    }

    private DayOfWeek ResolveFirstDayOfWeek()
    {
        if (FirstDayOfWeek == Day.Default)
        {
            return CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek;
        }

        return FirstDayOfWeek == Day.Sunday
            ? DayOfWeek.Sunday
            : (DayOfWeek)((int)FirstDayOfWeek + 1);
    }

    private void UpdateForRightToLeft() =>
        _drawDockerInner.SetDock(_dropStretch, RightToLeft == RightToLeft.Yes ? ViewDockStyle.Left : ViewDockStyle.Right);

    private void UpdateStateAndPalettes()
    {
        IPaletteTriple triple = GetTripleState();
        _drawDockerOuter.SetPalettes(triple.PaletteBack, triple.PaletteBorder!);
        _drawDockerOuter.Enabled = Enabled;
        PaletteState state = Enabled ? (IsActive ? PaletteState.Tracking : PaletteState.Normal) : PaletteState.Disabled;
        _drawDockerOuter.ElementState = state;
        if (triple.PaletteContent != null)
        {
            _drawText.SetPalette(triple.PaletteContent);
        }

        _drawText.ElementState = state;
        _dropButton.Enabled = Enabled && !_readOnly;
        _pulsingBorder.UpdateAnimationState();
    }

    private IPaletteTriple GetTripleState() => Enabled ? (IsActive ? _stateActive : _stateNormal) : _stateDisabled;

    private void UpdateToolTip()
    {
        if (!IsHandleCreated)
        {
            return;
        }

        string text = GetDisplayText();
        if (text.Length == 0)
        {
            _toolTip.SetToolTip(this, string.Empty);
            return;
        }

        Size measured = TextRenderer.MeasureText(text, Font);
        _toolTip.SetToolTip(this, measured.Width > ClientSize.Width - _dropButton.ClientRectangle.Width ? text : string.Empty);
    }
}
