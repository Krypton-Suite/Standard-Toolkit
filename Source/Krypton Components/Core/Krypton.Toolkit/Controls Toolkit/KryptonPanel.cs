#region BSD License
/*
 * 
 * Original BSD 3-Clause License (https://github.com/ComponentFactory/Krypton/blob/master/LICENSE)
 *  © Component Factory Pty Ltd, 2006 - 2016, (Version 4.5.0.0) All rights reserved.
 * 
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2017 - 2027. All rights reserved.
 *  
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Provides an identifiable area for containing other controls.
/// </summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(KryptonPanel), "ToolboxBitmaps.KryptonPanel.bmp")]
[DefaultEvent(nameof(Paint))]
[DefaultProperty("PanelStyle")]
[Designer("Krypton.Toolkit.KryptonPanelDesigner, " + KryptonWinFormsDesignerSdk.AssemblyName)]
[DesignerCategory(@"code")]
[Description(@"Enables you to group collections of controls.")]
[Docking(DockingBehavior.Ask)]
public class KryptonPanel : VisualPanel
{
    #region Instance Fields

    private readonly PaletteDoubleRedirect _stateCommon;
    private readonly PaletteDouble? _stateDisabled;
    private readonly PaletteDouble? _stateNormal;
    private KryptonScrollbarManager? _scrollbarManager;
    private bool? _useKryptonScrollbars;

    #endregion

    #region Identity
    /// <summary>
    /// Initialize a new instance of the KryptonPanel class.
    /// </summary>
    public KryptonPanel()
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer, true);

        // Create the palette storage
        _stateCommon = new PaletteDoubleRedirect(Redirector!, PaletteBackStyle.PanelClient, PaletteBorderStyle.ControlClient, NeedPaintDelegate);
        _stateDisabled = new PaletteDouble(_stateCommon, NeedPaintDelegate);
        _stateNormal = new PaletteDouble(_stateCommon, NeedPaintDelegate);

        Construct();
    }

    /// <summary>
    /// Initialize a new instance of the KryptonPanel class.
    /// </summary>
    /// <param name="stateCommon">Common appearance state to inherit from.</param>
    /// <param name="stateDisabled">Disabled appearance state.</param>
    /// <param name="stateNormal">Normal appearance state.</param>
    public KryptonPanel(PaletteDoubleRedirect stateCommon,
        PaletteDouble stateDisabled,
        PaletteDouble stateNormal)
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer, true);

        // Debug.Assert() causes the null assignment warning.
        // Suppressed by the null forgiving operator
        Debug.Assert(stateCommon is not null);
        Debug.Assert(stateDisabled is not null);
        Debug.Assert(stateNormal is not null);

        // Remember the palette storage
        _stateCommon = stateCommon!;
        _stateDisabled = stateDisabled;
        _stateNormal = stateNormal;

        Construct();
    }
    #endregion

    #region Public

    /// <summary>
    /// Gets or sets whether to use Krypton-themed scrollbars instead of native scrollbars.
    /// If not explicitly set, uses <see cref="KryptonManager.UseKryptonScrollbars"/>, or Krypton bars while a Windows XP theme is active.
    /// </summary>
    [Category(@"Behavior")]
    [Description(@"Gets or sets whether to use Krypton-themed scrollbars instead of native scrollbars. If not explicitly set, uses the global value from KryptonManager.UseKryptonScrollbars, or Krypton bars while a Windows XP theme is active.")]
    public bool UseKryptonScrollbars
    {
        get => KryptonScrollBarTheming.ResolveUseKryptonScrollbars(_useKryptonScrollbars, this);
        set
        {
            if (_useKryptonScrollbars != value)
            {
                _useKryptonScrollbars = value;
                UpdateScrollbarManager();
            }
        }
    }

    private bool ShouldSerializeUseKryptonScrollbars() => _useKryptonScrollbars.HasValue;

    private void ResetUseKryptonScrollbars()
    {
        _useKryptonScrollbars = null;
        UpdateScrollbarManager();
    }

    /// <summary>
    /// Gets access to the scrollbar manager settings used when UseKryptonScrollbars is enabled.
    /// </summary>
    [Category(@"Behavior")]
    [Description(@"Settings for the Krypton-themed scrollbars used when UseKryptonScrollbars is enabled.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonScrollbarManager ScrollbarManager => _scrollbarManager ??= new KryptonScrollbarManager();

    /// <summary>
    /// Gets and sets the panel style.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Panel style.")]
    public PaletteBackStyle PanelBackStyle
    {
        get => _stateCommon.BackStyle;

        set
        {
            if (_stateCommon.BackStyle != value)
            {
                _stateCommon.BackStyle = value;
                PerformNeedPaint(true);
            }
        }
    }

    private bool ShouldSerializePanelBackStyle() => PanelBackStyle != PaletteBackStyle.PanelClient;

    private void ResetPanelBackStyle() => PanelBackStyle = PaletteBackStyle.PanelClient;

    /// <summary>
    /// Gets access to the common panel appearance that other states can override.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining common panel appearance that other states can override.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteBack StateCommon => _stateCommon.Back;

    private bool ShouldSerializeStateCommon() => !_stateCommon.Back.IsDefault;

    /// <summary>
    /// Gets access to the disabled panel appearance.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining disabled panel appearance.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteBack StateDisabled => _stateDisabled!.Back;

    private bool ShouldSerializeStateDisabled() => !_stateDisabled!.Back.IsDefault;

    /// <summary>
    /// Gets access to the normal panel appearance.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining normal panel appearance.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteBack StateNormal => _stateNormal!.Back;

    private bool ShouldSerializeStateNormal() => !_stateNormal!.Back.IsDefault;

    /// <summary>
    /// Fix the control to a particular palette state.
    /// </summary>
    /// <param name="state">Palette state to fix.</param>
    public virtual void SetFixedState(PaletteState state) =>
        // Request fixed state from the view
        ViewDrawPanel.FixedState = state;

    #endregion

    #region Protected

    /// <summary>
    /// Gets access to the view element used to draw the KryptonPanel.
    /// </summary>
    protected ViewDrawPanel ViewDrawPanel { get; private set; }

    /// <summary>
    /// Raises the EnabledChanged event.
    /// </summary>
    /// <param name="e">An EventArgs that contains the event data.</param>
    protected override void OnEnabledChanged(EventArgs e)
    {
        // Push correct palettes into the view
        ViewDrawPanel.SetPalettes(Enabled ? _stateNormal!.Back : _stateDisabled!.Back);

        // Update with latest enabled state
        ViewDrawPanel.Enabled = Enabled;

        // Change in enabled state requires a layout and repaint
        PerformNeedPaint(true);

        // Let base class fire standard event
        base.OnEnabledChanged(e);
    }

    /// <summary>
    /// Releases the unmanaged resources used by the <see cref="KryptonPanel"/> and optionally releases the managed resources.
    /// </summary>
    /// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _scrollbarManager?.Dispose();
            _scrollbarManager = null;
        }
        base.Dispose(disposing);
    }

    /// <summary>
    /// Raises the HandleCreated event.
    /// </summary>
    /// <param name="e">An EventArgs that contains the event data.</param>
    /// <inheritdoc />
    protected override void OnPaletteChanged(EventArgs e)
    {
        base.OnPaletteChanged(e);
        UpdateScrollbarManager();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        if (UseKryptonScrollbars)
        {
            UpdateScrollbarManager();
        }
    }

    #endregion

    #region Implementation

    private void Construct()
    {
        // Our view contains just a simple canvas that covers entire client area
        ViewDrawPanel = new ViewDrawPanel(_stateNormal!.Back);

        // Create the view manager instance
        ViewManager = new ViewManager(this, ViewDrawPanel);
    }

    private void UpdateScrollbarManager()
    {
        if (UseKryptonScrollbars)
        {
            // The manager instance persists (designer settings survive); only the
            // attachment to the panel follows the enabled state.
            if (ScrollbarManager.TargetControl == null)
            {
                ScrollbarManager.Attach(this, ScrollbarManagerMode.Container);
            }
        }
        else
        {
            _scrollbarManager?.Detach();
        }
    }

    #endregion
}