#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Drop-down row that edits the time of day on a <see cref="KryptonDateTimePicker"/> without a second calendar.
/// </summary>
[ToolboxItem(false)]
[DesignerCategory(@"code")]
[DesignTimeVisible(false)]
internal sealed class KryptonContextMenuTimePicker : KryptonContextMenuItemBase
{
    private readonly PopupTimeEditor _picker;
    private bool _suppress;
    private IContextMenuProvider? _menuProvider;

    /// <summary>
    /// Raised when the user changes the time. Assignments made by <see cref="SetTime"/> do not raise it.
    /// </summary>
    internal event EventHandler? TimeChanged;

    /// <summary>
    /// Initialize a new instance of the KryptonContextMenuTimePicker class.
    /// </summary>
    public KryptonContextMenuTimePicker()
    {
        _picker = new PopupTimeEditor(this)
        {
            ShowUpDown = true,
            ShowCheckBox = false,
            ShowTime = false,
            TabStop = true,
            AccessibleName = @"Time",
            AccessibleDescription = @"Time of day for the selected date."
        };
        _picker.ValueChanged += OnPickerValueChanged;
    }

    /// <summary>
    /// Gets the hosted time editor.
    /// </summary>
    internal KryptonDateTimePicker Editor => _picker;

    /// <summary>
    /// Gets a value indicating whether the time pattern includes seconds.
    /// </summary>
    internal bool IncludeSeconds { get; private set; }

    /// <summary>
    /// Gets the editor value, including any fields the pattern does not show.
    /// </summary>
    internal DateTime TimeValue => _picker.Value;

    /// <inheritdoc />
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public override int ItemChildCount => 0;

    /// <inheritdoc />
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public override KryptonContextMenuItemBase? this[int index] => null;

    /// <inheritdoc />
    public override bool ProcessShortcut(Keys keyData) => false;

    /// <inheritdoc />
    public override ViewBase GenerateView(IContextMenuProvider provider,
        object parent,
        ViewLayoutStack columns,
        bool standardStyle,
        bool imageColumn)
    {
        SetProvider(provider);
        _menuProvider = provider;
        return new ViewDrawMenuTimePicker(provider, this);
    }

    /// <summary>
    /// Copies the owner value, limits, pattern, palette, and right-to-left flags onto the editor.
    /// </summary>
    internal void Bind(KryptonDateTimePicker owner)
    {
        string pattern = DateTimePickerTime.PopupTimePattern(owner.Format, owner.CustomFormat, CultureInfo.CurrentCulture);
        IncludeSeconds = DateTimePickerTime.ContainsUnquotedSpecifier(pattern, 's');
        _suppress = true;
        try
        {
            _picker.ShowTime = false;
            _picker.ShowUpDown = true;
            _picker.ShowCheckBox = false;
            _picker.Format = DateTimePickerFormat.Custom;
            _picker.CustomFormat = pattern;
            _picker.MinDate = DateTimePicker.MinimumDateTime;
            _picker.MaxDate = DateTimePicker.MaximumDateTime;
            _picker.Value = owner.Value;
            _picker.MinDate = owner.MinDate;
            _picker.MaxDate = owner.MaxDate;
            if (owner.PaletteMode != PaletteMode.Custom)
            {
                _picker.PaletteMode = owner.PaletteMode;
            }
            else
            {
                _picker.LocalCustomPalette = owner.LocalCustomPalette;
            }

            _picker.RightToLeft = owner.RightToLeft;
            _picker.RightToLeftLayout = owner.RightToLeftLayout;
            _picker.Enabled = owner.Enabled;
        }
        finally
        {
            _suppress = false;
        }
    }

    /// <summary>
    /// Assigns the committed time without raising <see cref="TimeChanged"/>.
    /// </summary>
    internal void SetTime(DateTime value)
    {
        if (_picker.Value == value && _picker.Value.Kind == value.Kind)
        {
            return;
        }

        _suppress = true;
        try
        {
            _picker.Value = value;
        }
        finally
        {
            _suppress = false;
        }
    }

    /// <summary>
    /// Applies the owner's full date and time limits to the editor.
    /// </summary>
    internal void SetLimits(DateTime min, DateTime max)
    {
        _suppress = true;
        try
        {
            // Assign the limit that stays valid against the editor's current opposite bound first.
            if (max < _picker.MinDate)
            {
                _picker.MinDate = min;
                _picker.MaxDate = max;
            }
            else
            {
                _picker.MaxDate = max;
                _picker.MinDate = min;
            }
        }
        finally
        {
            _suppress = false;
        }
    }

    internal bool CommitAndClose()
    {
        if (_menuProvider == null || !_menuProvider.ProviderCanCloseMenu)
        {
            return false;
        }

        _menuProvider.OnClose(new CloseReasonEventArgs(ToolStripDropDownCloseReason.Keyboard));
        return true;
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _picker.ValueChanged -= OnPickerValueChanged;
            _picker.Parent?.Controls.Remove(_picker);
            _picker.Dispose();
        }

        base.Dispose(disposing);
    }

    private void OnPickerValueChanged(object? sender, EventArgs e)
    {
        if (!_suppress)
        {
            TimeChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private sealed class PopupTimeEditor : KryptonDateTimePicker
    {
        private readonly KryptonContextMenuTimePicker _owner;

        public PopupTimeEditor(KryptonContextMenuTimePicker owner) => _owner = owner;

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if ((keyData & Keys.KeyCode) == Keys.Enter && _owner.CommitAndClose())
            {
                return true;
            }

            return base.ProcessDialogKey(keyData);
        }
    }
}
