#region BSD License
/*
 * Original BSD 3-Clause License (https://github.com/ComponentFactory/Krypton/blob/master/LICENSE)
 *  © Component Factory Pty Ltd, 2006 - 2016, All rights reserved.
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2017 - 2027. All rights reserved.
 */
#endregion

namespace Krypton.Ribbon;

/// <summary>
/// Ribbon control presents a tabbed set of user options.
/// </summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(KryptonRibbon), "ToolboxBitmaps.KryptonRibbon.bmp")]
[DefaultEvent(nameof(SelectedTabChanged))]
[DefaultProperty(nameof(RibbonTabs))]
[Designer("Krypton.Ribbon.KryptonRibbonDesigner, " + KryptonWinFormsDesignerSdk.AssemblyName)]
[DesignerCategory(@"code")]
[Description(@"Ribbon control presents a tabbed set of user options.")]
[Docking(DockingBehavior.Never)]
public partial class KryptonRibbon : VisualSimple,
    IMessageFilter
{
    #region Type Definitions
    /// <summary>
    /// Collection for managing ButtonSpecAny instances.
    /// </summary>
    public class RibbonButtonSpecAnyCollection : ButtonSpecCollection<ButtonSpecAny>
    {
        #region Identity
        /// <summary>
        /// Initialize a new instance of the RibbonButtonSpecAnyCollection class.
        /// </summary>
        /// <param name="owner">Reference to owning object.</param>
        public RibbonButtonSpecAnyCollection(KryptonRibbon owner)
            : base(owner)
        {
        }
        #endregion
    }
    #endregion

    #region Static Fields
    private static readonly MethodInfo _containerSelect;
    #endregion

    #region Instance Fields
    private NeedPaintHandler _needPaintGroups;
    private VisualPopupMinimized? _minimizedPopup;
    private KryptonContextMenu? _kcm;
    private EventHandler? _kcmFinishDelegate;
    private IntPtr _keyboardFocusWindow;
    private bool _keyboardFocusCaret;
    private bool _designHelpers;
    private bool _invalidateOnResize;
    private bool _forcingRefresh;
    private bool _uxthemeNotAvailable;
    private bool _altDown;
    private int _altUpCount;
    private int _keyboardAltUpCount;
    private ViewBase? _focusView;
    private KeyTipControl? _keyTipControlE;
    private KeyTipControl? _keyTipControlD;
    private KeyTipMode _keyTipMode;
    private Button? _hiddenFocusTarget;

    // View Elements
    private ViewDrawPanel _drawMinimizedPanel;
    private ViewLayoutDocker? _rootDocker;
    private ViewLayoutDocker _ribbonDocker;
    private ViewDrawRibbonQATBorder _qatBelowRibbon;
    private ViewLayoutRibbonQATFromRibbon _qatBelowContents;
    private ViewDrawRibbonMinimizeBar _minimizeBar;
    private ViewDrawRibbonNotificationBar _notificationBar;

    // User ButtonSpecs

    // Palettes
    private PaletteBackInheritRedirect _backPanelInherit;
    private PaletteRibbonGeneralInheritRedirect _ribbonGeneralInherit;

    // Properties
    private bool _minimizedMode;
    private bool _compactMode;
    private bool _animateCompactMode;
    private bool _showMinimizeButton;
    private bool _showCompactButton;
    private CompactButtonLocation _compactButtonLocation;

    /// <summary>
    /// Height reserved at the bottom of the groups border when the compact arrow sits inside the card.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    internal int CompactBelowGroupsReserve { get; set; }

    private readonly HashSet<IRibbonGroupItem> _compactOverflowItems = new HashSet<IRibbonGroupItem>();

    /// <summary>
    /// True while a compact-overflow popup view is being created.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    internal bool CompactOverflowCapture { get; set; }

    /// <summary>
    /// True when the command is currently held in the compact overflow set.
    /// </summary>
    /// <param name="item">Command to test.</param>
    /// <returns>True when the command did not fit on the compact row.</returns>
    internal bool IsCompactOverflow(IRibbonGroupItem item) => _compactOverflowItems.Contains(item);

    /// <summary>
    /// Layout-only hiding. Does not change the item <see cref="IRibbonGroupItem.Visible"/> property.
    /// </summary>
    /// <param name="item">Command or separator to test.</param>
    /// <param name="showOnlyOverflow">True inside the overflow popup.</param>
    /// <returns>True when this view should skip the item.</returns>
    internal bool CompactOverflowHides(IRibbonGroupItem item, bool showOnlyOverflow)
    {
        if (!CompactMode || (_compactOverflowItems.Count == 0))
        {
            return false;
        }

        // Containers stay in the tree. Their children are hidden one command at a time.
        if (item is KryptonRibbonGroupLines ||
            item is KryptonRibbonGroupTriple ||
            item is KryptonRibbonGroupCluster)
        {
            return false;
        }

        if (showOnlyOverflow && item is KryptonRibbonGroupSeparator)
        {
            return true;
        }

        bool overflowed = _compactOverflowItems.Contains(item);
        return showOnlyOverflow ? !overflowed : overflowed;
    }

    /// <summary>
    /// Clears commands hidden by the compact ellipsis.
    /// </summary>
    internal void ClearCompactOverflow() => _compactOverflowItems.Clear();

    /// <summary>
    /// Replaces the commands hidden by the compact ellipsis.
    /// </summary>
    /// <param name="items">Commands that do not fit, in reading order.</param>
    internal void SetCompactOverflow(IEnumerable<IRibbonGroupItem> items)
    {
        _compactOverflowItems.Clear();
        foreach (IRibbonGroupItem item in items)
        {
            _compactOverflowItems.Add(item);
        }
    }

    /// <summary>
    /// Adds one separator or command to the compact overflow set.
    /// </summary>
    /// <param name="item">Item that should leave the compact row.</param>
    internal void AddCompactOverflow(IRibbonGroupItem item) => _compactOverflowItems.Add(item);

    /// <summary>
    /// Creates a group view while <see cref="CompactOverflowCapture"/> selects popup filtering.
    /// </summary>
    /// <param name="showOnlyOverflow">True when the new view belongs to the overflow popup.</param>
    /// <param name="create">Builds the view.</param>
    /// <returns>The view returned by <paramref name="create"/>.</returns>
    internal ViewBase CreateCompactOverflowView(bool showOnlyOverflow, Func<ViewBase> create)
    {
        bool previous = CompactOverflowCapture;
        CompactOverflowCapture = showOnlyOverflow;
        try
        {
            return create();
        }
        finally
        {
            CompactOverflowCapture = previous;
        }
    }

    /// <summary>
    /// True when this view should publish itself as the ribbon item's view.
    /// Overflow popup copies must not replace the on-ribbon view.
    /// </summary>
    /// <param name="overflowCopy">Remembered creation mode. Set on the first call.</param>
    /// <returns>True for the on-ribbon view.</returns>
    internal bool ShouldClaimRibbonItemView(ref bool? overflowCopy)
    {
        if (!overflowCopy.HasValue)
        {
            overflowCopy = CompactOverflowCapture;
        }

        return overflowCopy == false;
    }
    // Field default must be true so CreateViewManager never builds a tabless ribbon by accident (#331 / #2501).
    private bool _showTabHeaders = true;
    private bool _scrollTabGroupArea;
    private string _selectedContext;
    private Size _hideRibbonSize;
    private QATLocation _qatLocation;
    private ButtonStyle _groupButtonStyle;
    private ButtonStyle _groupClusterButtonStyle;
    private ButtonStyle _groupDialogButtonStyle;
    private ButtonStyle _groupCollapsedButtonStyle;
    private ButtonStyle _qatButtonStyle;
    private ButtonStyle _scrollerStyle;
    private PaletteBackStyle _backStyle;
    private PaletteBackStyle _backInactiveStyle;
    private KryptonRibbonTab? _minSelectedTab;
    private KryptonRibbonTab? _selectedTab;
    private VisualBackstageOverlayForm? _backstageOverlay;
    private KryptonRibbonTab? _backstageRestoreTab;
    private KryptonForm? _rtlSourceForm;
    private bool _isRightToLeftLayout;

    private KryptonRibbonNotificationBarData _notificationBarData;

    private Timer? _autoDismissTimer;
    private Timer? _compactAnimationTimer;
    private int _compactAnimationStartHeight;
    private int _compactAnimationEndHeight;
    private int _compactAnimationStarted;

    // Detachable ribbon support
    private VisualRibbonFloatingWindow? _floatingWindow;
    private Control? _originalParent;
    private Point _originalLocation;
    private Size _originalSize;
    private DockStyle _originalDock;
    private bool _allowDetach;
    private bool _allowDragReattach;
    private bool _isMouseDownForDrag;
    private Point _dragMouseDownPoint;
    private string _floatingWindowText;
    
    // Preference persistence support
    private Point? _savedFloatingWindowPosition;
    private bool _savePreferencesOnStateChange = true;

    #endregion

    #region Events
    /// <summary>
    /// Occurs when the selected tab changes.
    /// </summary>
    [Category(@"Ribbon")]
    [Description(@"Occurs when the selected tab changes.")]
    public event EventHandler? SelectedTabChanged;

    /// <summary>
    /// Occurs when the selected context changes.
    /// </summary>
    [Category(@"Ribbon")]
    [Description(@"Occurs when the selected context changes.")]
    public event EventHandler? SelectedContextChanged;

    /// <summary>
    /// Occurs when the application button menu is opening.
    /// </summary>
    [Category(@"Ribbon")]
    [Description(@"Occurs when application button menu is opening but not Displayed as yet.")]
    public event CancelEventHandler? AppButtonMenuOpening;

    /// <summary>
    /// Occurs when the application button menu is opened.
    /// </summary>
    [Category(@"Ribbon")]
    [Description(@"Occurs when the application button menu is fully opened for display.")]
    public event EventHandler? AppButtonMenuOpened;

    /// <summary>
    /// Occurs when the application button menu is about to close.
    /// </summary>
    [Category(@"Ribbon")]
    [Description(@"Occurs when the application button menu is about to close.")]
    public event CancelEventHandler? AppButtonMenuClosing;

    /// <summary>
    /// Occurs when the application button menu has been closed.
    /// </summary>
    [Category(@"Ribbon")]
    [Description(@"Occurs when the application button menu has been closed.")]
    public event ToolStripDropDownClosedEventHandler? AppButtonMenuClosed;

    /// <summary>
    /// Occurs when the backstage view is opening.
    /// </summary>
    [Category(@"Ribbon")]
    [Description(@"Occurs when backstage view is opening but not displayed as yet.")]
    public event CancelEventHandler? BackstageOpening;

    /// <summary>
    /// Occurs when the backstage view is opened.
    /// </summary>
    [Category(@"Ribbon")]
    [Description(@"Occurs when backstage view is fully opened for display.")]
    public event EventHandler? BackstageOpened;

    /// <summary>
    /// Occurs when the backstage view is about to close.
    /// </summary>
    [Category(@"Ribbon")]
    [Description(@"Occurs when backstage view is about to close.")]
    public event CancelEventHandler? BackstageClosing;

    /// <summary>
    /// Occurs when the backstage view has been closed.
    /// </summary>
    [Category(@"Ribbon")]
    [Description(@"Occurs when backstage view has been closed.")]
    public event EventHandler? BackstageClosed;

    /// <summary>
    /// Occurs when the ribbon context menu is about to be shown.
    /// </summary>
    [Category(@"Ribbon")]
    [Description(@"Occurs when the ribbon context menu is about to be shown.")]
    public event EventHandler<ContextMenuArgs>? ShowRibbonContextMenu;

    /// <summary>
    /// Occurs when the quick access toolbar customize menu is about to be shown.
    /// </summary>
    [Category(@"Ribbon")]
    [Description(@"Occurs when the quick access toolbar customize menu is about to be shown.")]
    public event EventHandler<ContextMenuArgs>? ShowQATCustomizeMenu;

    /// <summary>
    /// Occurs when the MinimizedMode property has changed value.
    /// </summary>
    [Category(@"Property Changed")]
    [Description(@"Occurs when the MinimizedMode property has changed value.")]
    public event EventHandler? MinimizedModeChanged;

    /// <summary>
    /// Occurs when the <see cref="CompactMode"/> property has changed value.
    /// </summary>
    [Category(@"Property Changed")]
    [Description(@"Occurs when the CompactMode property has changed value.")]
    public event EventHandler? CompactModeChanged;

    /// <summary>
    /// Occurs when the ribbon is detached into a floating window.
    /// </summary>
    [Category(@"Action")]
    [Description(@"Occurs when the ribbon is detached into a floating window.")]
    public event EventHandler? RibbonDetached;

    /// <summary>
    /// Occurs when the ribbon is reattached to its original parent.
    /// </summary>
    [Category(@"Action")]
    [Description(@"Occurs when the ribbon is reattached to its original parent.")]
    public event EventHandler? RibbonReattached;

    /// <summary>
    /// Occurs when preferences should be saved (detached state and window position).
    /// </summary>
    [Category(@"Action")]
    [Description(@"Occurs when preferences should be saved. Handle this event to persist the detached state and window position.")]
    public event EventHandler<DetachPreferencesEventArgs>? DetachPreferencesChanged;

    /// <summary>
    /// Occurs add design time when the user requests a tab be added.
    /// </summary>
    [Category(@"Design Time Only")]
    [Description(@"Occurs add design time when the user requests a tab be added.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Browsable(false)]
    public event EventHandler? DesignTimeAddTab;

    /// <summary>
    /// Occurs when a notification bar button is clicked.
    /// </summary>
    [Category(@"Action")]
    [Description(@"Occurs when a notification bar action button or close button is clicked.")]
    public event EventHandler<RibbonNotificationBarEventArgs>? NotificationBarButtonClick;
    #endregion

    #region Identity
    static KryptonRibbon() =>
        // Cache access to the internal 'Select' method of the ContainerControl
        _containerSelect = typeof(ContainerControl).GetMethod("Select",
            BindingFlags.Instance |
            BindingFlags.NonPublic)!;

    /// <summary>
    /// Initialize a new instance of the KryptonRibbon class.
    /// </summary>
    public KryptonRibbon()
    {
        // Ribbon cannot take the focus
        SetStyle(ControlStyles.Selectable, false);
        SetStyle(ControlStyles.ResizeRedraw, false);

        _selectedContext = string.Empty;
        _allowDetach = false;

        RibbonTranslationCatalog.Ensure();
        FloatingWindowText = KryptonManager.Strings.MiscellaneousStrings.RibbonFloatingWindowText;

        CreateRibbonCollections();
        CreateButtonSpecs();
        CreateStorageObjects();
        CreateViewManager();
        CreateInternal();
        AssignDefaultFields();

        // Snoop windows messages to handle command keys such as CTRL+F1 to 
        // toggle minimized mode and also when to exit keyboard access mode
        Application.AddMessageFilter(this);
    }

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            UnregisterTranslationAutoDiscovery();

            // Remember to unhook otherwise memory cannot be garbage collected
            Application.RemoveMessageFilter(this);

            // Stop and dispose auto-dismiss timer
            if (_autoDismissTimer != null)
            {
                _autoDismissTimer.Stop();
                _autoDismissTimer.Dispose();
                _autoDismissTimer = null;
            }

            if (_compactAnimationTimer != null)
            {
                _compactAnimationTimer.Stop();
                _compactAnimationTimer.Tick -= OnCompactAnimationTick;
                _compactAnimationTimer.Dispose();
                _compactAnimationTimer = null;
            }

            // Unhook from notification bar data
            if (_notificationBarData != null)
            {
                _notificationBarData.PropertyChanged -= OnNotificationBarDataPropertyChanged;
            }


            // Prevent the removing of child controls from causing a 
            // layout that then causes the children to be added again!
            SuspendLayout();

            // Caption area must have chance to un-integrated from the custom chrome
            CaptionArea?.Dispose();

            // Must get the tabs to dispose as it holds event hooks to other windows/controls
            TabsArea?.Dispose();

            // Dispose of the cached krypton context menu
            if (_kcm != null)
            {
                _kcm.Close();
                _kcm.Dispose();
                _kcm = null;
            }

            // Dispose of per-tab resources
            foreach (KryptonRibbonTab tab in RibbonTabs)
            {
                tab.Dispose();
            }

            // Ensure any backstage overlay is dismissed
            if (_backstageOverlay != null)
            {
                _backstageOverlay.BackRequested -= OnBackstageBackRequested;
                _backstageOverlay.Disposed -= OnBackstageOverlayDisposed;
                _backstageOverlay.Close();
                _backstageOverlay.Dispose();
                _backstageOverlay = null;
            }

            _backstageRestoreTab = null;

            UnhookRtlSourceForm();

            // Clean up floating window if detached
            if (_floatingWindow is { IsDisposed: false })
            {
                _floatingWindow.WindowClosing -= OnFloatingWindowClosing;
                _floatingWindow.Close();
                _floatingWindow.Dispose();
                _floatingWindow = null;
            }

            ResumeLayout();
        }

        base.Dispose(disposing);
    }

    /// <summary>
    /// Creates the accessibility object for the ribbon.
    /// </summary>
    /// <returns>A new KryptonRibbonAccessibleObject instance.</returns>
    protected override AccessibleObject CreateAccessibilityInstance() => new KryptonRibbonAccessibleObject(this);
    #endregion

    #region Public Hidden Properties
    /// <summary>
    /// Gets or sets the edges of the container to which a control is bound and determines how a control is resized with its parent.
    /// </summary>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override AnchorStyles Anchor
    {
        get => base.Anchor;
        set => base.Anchor = value;
    }

    /// <summary>
    /// Gets and sets the automatic resize of the control to fit contents.
    /// </summary>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override bool AutoSize
    {
        get => base.AutoSize;

        set
        {
            // Can only ever set the auto size to true
            if (value)
            {
                base.AutoSize = true;
            }
        }
    }

    /// <summary>
    /// Gets and sets the auto size mode.
    /// </summary>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override AutoSizeMode AutoSizeMode
    {
        get => base.AutoSizeMode;

        set
        {
            // Can only ever set to grow and shrink automatically
            if (value == AutoSizeMode.GrowAndShrink)
            {
                base.AutoSizeMode = value;
            }
        }
    }

    /// <summary>
    /// Gets and sets the context menu associated with the control.
    /// </summary>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override ContextMenuStrip? ContextMenuStrip
    {
        get => base.ContextMenuStrip;
        set => base.ContextMenuStrip = value;
    }

    /// <summary>
    /// Gets and sets which control border to dock control against.
    /// </summary>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override DockStyle Dock
    {
        get => base.Dock;

        set
        {
            // Can only ever set the property to dock at the top
            if (value == DockStyle.Top)
            {
                base.Dock = value;
            }
        }
    }

    /// <summary>
    /// Gets or sets the coordinates of the upper-left corner of the control relative to the upper-left corner of its container.
    /// </summary>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new Point Location
    {
        get => base.Location;
        set => base.Location = value;
    }

    /// <summary>
    /// Gets or sets the space between controls.
    /// </summary>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new Padding Margin
    {
        get => base.Margin;
        set => base.Margin = value;
    }

    /// <summary>
    /// Gets or sets the size that is the upper limit that GetPreferredSize can specify.
    /// </summary>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override Size MaximumSize
    {
        get => base.MaximumSize;
        set => base.MaximumSize = value;
    }

    /// <summary>
    /// Gets or sets the size that is the lower limit that GetPreferredSize can specify.
    /// </summary>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override Size MinimumSize
    {
        get => base.MinimumSize;
        set => base.MinimumSize = value;
    }

    /// <summary>
    /// Gets or sets padding within the control.
    /// </summary>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new Padding Padding
    {
        get => base.Padding;
        set => base.Padding = value;
    }

    /// <summary>
    /// Gets or sets the text associated with this control.
    /// </summary>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [AllowNull]
    public override string Text
    {
        get => base.Text;
        set => base.Text = value;
    }
    #endregion

    #region Public Exposed Properties

    /// <summary>
    /// Gets or sets if the user is allowed to change the minimized mode.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Determines if the user is allowed to change the minimized mode.")]
    [DefaultValue(true)]
    public bool AllowMinimizedChange { get; set; }

    /// <summary>
    /// Gets or sets if the ribbon can be detached into a floating window.
    /// </summary>
    [Category(@"Behavior")]
    [Description(@"Determines if the ribbon can be detached into a floating window.")]
    [DefaultValue(false)]
    public bool AllowDetach
    {
        get => _allowDetach;
        set
        {
            if (_allowDetach != value)
            {
                _allowDetach = value;
                
                // If disabling detach and currently detached, reattach
                if (!_allowDetach && IsDetached)
                {
                    Reattach();
                }
            }
        }
    }

    /// <summary>
    /// Gets or sets if dragging the floating ribbon window near the parent window will automatically snap and reattach.
    /// </summary>
    [Category(@"Behavior")]
    [Description(@"Determines if dragging the floating ribbon window near the parent window will automatically snap and reattach.")]
    [DefaultValue(true)]
    public bool AllowDragReattach
    {
        get => _allowDragReattach;
        set => _allowDragReattach = value;
    }

    /// <summary>
    /// Gets the original parent control the ribbon was detached from.
    /// </summary>
    internal Control? OriginalParent => _originalParent;

    /// <summary>
    /// Gets a value indicating whether the ribbon is currently detached.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsDetached => _floatingWindow is { IsDisposed: false };

    /// <summary>
    /// Gets and sets a value indicating if tooltips should be Displayed for button specs.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Should tooltips be Displayed for button specs.")]
    [DefaultValue(false)]
    public bool AllowButtonSpecToolTips { get; set; }

    /// <summary>
    /// Gets and sets a value indicating if button spec tooltips should remove the parent tooltip.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Should button spec tooltips should remove the parent tooltip")]
    [DefaultValue(false)]
    public bool AllowButtonSpecToolTipPriority { get; set; }

    /// <summary>
    /// Gets access to the common ribbon appearance that other states can override.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining common ribbon appearance that other states can override.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteRibbonRedirect StateCommon { get; private set; }

    private bool ShouldSerializeStateCommon() => !StateCommon.IsDefault;

    /// <summary>
    /// Gets access to the disabled ribbon appearance.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining disabled ribbon appearance.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteRibbonDisabled StateDisabled { get; private set; }

    private bool ShouldSerializeStateDisabled() => !StateDisabled.IsDefault;

    /// <summary>
    /// Gets access to the normal ribbon appearance.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining normal ribbon appearance.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteRibbonNormal StateNormal { get; private set; }

    private bool ShouldSerializeStateNormal() => !StateNormal.IsDefault;

    /// <summary>
    /// Gets access to the tracking ribbon appearance.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining tracking ribbon appearance.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteRibbonAppGroupTab StateTracking { get; private set; }

    private bool ShouldSerializeStateTracking() => !StateTracking.IsDefault;

    /// <summary>
    /// Gets access to the pressed ribbon appearance.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining pressed ribbon appearance.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteRibbonAppButton StatePressed { get; private set; }

    private bool ShouldSerializeStatePressed() => !StatePressed.IsDefault;

    /// <summary>
    /// Gets access to the tracking checked normal appearance.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining checked normal ribbon appearance.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteRibbonGroupAreaTab StateCheckedNormal { get; private set; }

    private bool ShouldSerializeStateCheckedNormal() => !StateCheckedNormal.IsDefault;

    /// <summary>
    /// Gets access to the tracking checked tracking appearance.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining checked tracking ribbon appearance.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteRibbonJustTab StateCheckedTracking { get; private set; }

    private bool ShouldSerializeStateCheckedTracking() => !StateCheckedTracking.IsDefault;

    /// <summary>
    /// Gets access to the context normal appearance.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining context normal ribbon appearance.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteRibbonJustGroup StateContextNormal { get; private set; }

    private bool ShouldSerializeStateContextNormal() => !StateContextNormal.IsDefault;

    /// <summary>
    /// Gets access to the context tracking appearance.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining context tracking ribbon appearance.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteRibbonGroupTab StateContextTracking { get; private set; }

    private bool ShouldSerializeStateContextTracking() => !StateContextTracking.IsDefault;

    /// <summary>
    /// Gets access to the checked context normal appearance.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining checked context normal ribbon appearance.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteRibbonGroupAreaTab StateContextCheckedNormal { get; private set; }

    private bool ShouldSerializeStateContextCheckedNormal() => !StateContextCheckedNormal.IsDefault;

    /// <summary>
    /// Gets access to the checked context tracking appearance.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Overrides for defining checked context tracking ribbon appearance.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteRibbonJustTab StateContextCheckedTracking { get; private set; }

    private bool ShouldSerializeStateContextCheckedTracking() => !StateContextCheckedTracking.IsDefault;

    /// <summary>
    /// Gets access to the ribbon appearance when it has focus.
    /// </summary>
    //[Category(@"Visuals")]
    //[Description(@"Overrides for defining ribbon appearance when it has focus.")]
    //[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public PaletteRibbonFocus OverrideFocus { get; private set; }

    private bool ShouldSerializeOverrideFocus() => !OverrideFocus.IsDefault;

    /// <summary>
    /// Gets the collection of button specifications.
    /// </summary>
    [Category(@"Values")]
    [Description(@"Collection of button specifications.")]
    [Editor(typeof(KryptonDesignerButtonSpecAnyCollectionEditor), typeof(UITypeEditor))]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public RibbonButtonSpecAnyCollection ButtonSpecs { get; private set; }

    /// <summary>
    /// Gets the collection of ribbon tabs.
    /// </summary>
    [Category(@"Values")]
    [Description(@"Collection of ribbon tabs.")]
    [MergableProperty(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonRibbonTabCollection RibbonTabs { get; private set; }

    /// <summary>
    /// Gets and sets the currently selected tab.
    /// </summary>
    [Category(@"Values")]
    [Description(@"Currently selected ribbon tab.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public KryptonRibbonTab? SelectedTab
    {
        get => _selectedTab;

        set
        {
            if ((value != null) &&                          // Cannot remove selection
                (value.Visible || InDesignHelperMode) &&  // Tab must be visible
                RibbonTabs.Contains(value) &&               // Tab must be in our collection
                TabIsContextValid(value))                   // Context tab must be in current context selection
            {
                if (_selectedTab != value)
                {
                    if (!IsInitializing || !RealMinimizedMode)
                    {
                        _selectedTab = value;
                        OnSelectedTabChanged(EventArgs.Empty);
                        PerformNeedPaint(true);
                    }

                    if (!IsInitializing && RealMinimizedMode)
                    {
                        // If we still have a selected tab after the change event has been processed
                        if (_selectedTab != null)
                        {
                            // Remember this tab as the last one selected for use when leaving minimized mode
                            _minSelectedTab = value;

                            // First time around we show the popup, next time we update
                            if (_minimizedPopup == null)
                            {
                                ShowMinimizedPopup();
                            }
                            else
                            {
                                UpdateMinimizedPopup();
                            }
                        }
                    }
                }
            }
        }
    }

    /// <summary>
    /// Reset the SelectedTab to the default value.
    /// </summary>
    public void ResetSelectedTab() =>
        // Update selection to match ribbon settings
        ValidateSelectedTab();

    private bool ShouldSerializeSelectedTab() => _selectedTab != null;

    /// <summary>
    /// Gets and sets the common separated list of selected context names.
    /// </summary>
    [Category(@"Values")]
    [Description(@"Common separated list of selected context names.")]
    [DefaultValue("")]
    [AllowNull]
    public string SelectedContext
    {
        get => _selectedContext;

        set
        {
            // Always maintain a value reference
            value ??= string.Empty;

            if (_selectedContext != value)
            {
                // Note the change in selected context
                _selectedContext = value;
                PerformNeedPaint(true);
                OnSelectedContextChanged(EventArgs.Empty);

                // Update selection to match ribbon settings
                ValidateSelectedTab();
            }
        }
    }

    private void ResetSelectedContext() => SelectedContext = string.Empty;
    private bool ShouldSerializeSelectedContext() => !string.IsNullOrEmpty(_selectedContext);

    /// <summary>
    /// Gets or sets the text displayed in the floating window.
    /// </summary>
    [Category(@"Appearance")]
    [Description(@"Text displayed in the floating window.")]
    [Localizable(true)]
    [DefaultValue(@"Ribbon")]
    public string FloatingWindowText
    {
        get => _floatingWindowText;
        set
        {
            _floatingWindowText = value;
            if (_floatingWindow is { IsDisposed: false })
            {
                _floatingWindow.Text = value ?? @"Ribbon";
            }
        }
    }

    /// <summary>
    /// Resets the FloatingWindowText property to its default value.
    /// </summary>
    public void ResetFloatingWindowText() => FloatingWindowText = KryptonManager.Strings.MiscellaneousStrings.RibbonFloatingWindowText;

    private bool ShouldSerializeFloatingWindowText() => !string.Equals(FloatingWindowText, KryptonManager.Strings.MiscellaneousStrings.RibbonFloatingWindowText, StringComparison.Ordinal);

    /// <summary>
    /// Gets or sets a value indicating whether preferences are automatically saved when the detached state changes.
    /// </summary>
    [Category(@"Behavior")]
    [Description(@"Indicates whether preferences are automatically saved when the detached state changes.")]
    [DefaultValue(true)]
    public bool SavePreferencesOnStateChange
    {
        get => _savePreferencesOnStateChange;
        set => _savePreferencesOnStateChange = value;
    }

    /// <summary>
    /// Gets the collection of ribbon context definitions.
    /// </summary>
    [Category(@"Values")]
    [Description(@"Collection of ribbon context definitions.")]
    [MergableProperty(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonRibbonContextCollection RibbonContexts { get; private set; }

    /// <summary>
    /// Gets the collection of ribbon quick access toolbar buttons.
    /// </summary>
    [Category(@"Values")]
    [Description(@"Collection of ribbon quick access toolbar buttons.")]
    [MergableProperty(false)]
    [Editor(typeof(KryptonRibbonQATButtonCollectionEditor), typeof(UITypeEditor))]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonRibbonQATButtonCollection QATButtons { get; private set; }

    /// <summary>
    /// Inserts a standard set of quick access toolbar buttons (New, Open, Save, etc.),
    /// similar to the WinForms MenuStrip "Insert Standard Items" option.
    /// </summary>
    public void InsertStandardQATItems()
    {
        QATButtons.Clear();
        QATButtons.AddRange(CreateStandardQATButtons());
    }

    /// <summary>
    /// Creates a standard set of quick access toolbar button templates.
    /// </summary>
    /// <returns>Array of QAT button templates.</returns>
    internal static KryptonRibbonQATButton[] CreateStandardQATButtons()
    {
        var tb = KryptonManager.Strings.ToolBarStrings;

        return
        [
            new KryptonRibbonQATButton { Type = PaletteButtonSpecStyle.New,       Text = tb.New },
            new KryptonRibbonQATButton { Type = PaletteButtonSpecStyle.Open,      Text = tb.Open },
            new KryptonRibbonQATButton { Type = PaletteButtonSpecStyle.Save,      Text = tb.Save },
            new KryptonRibbonQATButton { Type = PaletteButtonSpecStyle.SaveAs,    Text = tb.SaveAs },
            new KryptonRibbonQATButton { Type = PaletteButtonSpecStyle.SaveAll,   Text = tb.SaveAll },
            new KryptonRibbonQATButton { Type = PaletteButtonSpecStyle.Cut,       Text = tb.Cut },
            new KryptonRibbonQATButton { Type = PaletteButtonSpecStyle.Copy,      Text = tb.Copy },
            new KryptonRibbonQATButton { Type = PaletteButtonSpecStyle.Paste,     Text = tb.Paste },
            new KryptonRibbonQATButton { Type = PaletteButtonSpecStyle.Undo,      Text = tb.Undo },
            new KryptonRibbonQATButton { Type = PaletteButtonSpecStyle.Redo,      Text = tb.Redo },
            new KryptonRibbonQATButton { Type = PaletteButtonSpecStyle.PageSetup, Text = tb.PageSetup },
            new KryptonRibbonQATButton { Type = PaletteButtonSpecStyle.PrintPreview, Text = tb.PrintPreview },
            new KryptonRibbonQATButton { Type = PaletteButtonSpecStyle.Print,     Text = tb.Print },
            new KryptonRibbonQATButton { Type = PaletteButtonSpecStyle.QuickPrint,Text = tb.QuickPrint }
        ];
    }

    /// <summary>
    /// Gets the set of ribbon shortcuts.
    /// </summary>
    [Category(@"Values")]
    [Description(@"Collection of ribbon shortcuts.")]
    [MergableProperty(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public RibbonShortcuts RibbonShortcuts { get; private set; }

    /// <summary>
    /// Gets the set of ribbon application button display strings.
    /// </summary>
    [Category(@"Values")]
    [Description(@"Collection of ribbon app button settings.")]
    [MergableProperty(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    [Localizable(true)]
    public RibbonFileAppButton RibbonFileAppButton { get; private set; }

    /// <summary>
    /// Gets the set of ribbon application button display strings.
    /// </summary>
    [Category(@"Values")]
    [Description(@"Collection of ribbon 'File app tab' settings.")]
    [MergableProperty(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    [Localizable(true)]
    public RibbonFileAppTab RibbonFileAppTab { get; private set; }

    /// <summary>
    /// Gets the styles for various ribbon elements.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Styles for various ribbon elements.")]
    [MergableProperty(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteRibbonStyles RibbonStyles { get; private set; }

    private bool ShouldSerializeRibbonStyles() => !RibbonStyles.IsDefault;

    /// <summary>
    /// Gets and sets the vertical and horizontal minimum sizes at which the ribbon hides itself. 
    /// </summary>
    [Category(@"Values")]
    [Description(@"Vertical and horizontal minimum sizes at which the ribbon hides itself.")]
    [DefaultValue(typeof(Size), "300,250")]
    public Size HideRibbonSize
    {
        get => _hideRibbonSize;

        set
        {
            if (_hideRibbonSize != value)
            {
                _hideRibbonSize = value;
                TabsArea?.CheckRibbonSize();
            }
        }
    }

    /// <summary>
    /// Reset the HideRibbonSize to the default value.
    /// </summary>
    private void ResetHideRibbonSize() => HideRibbonSize = new Size(300, 250);

    /// <summary>
    /// Gets or sets whether ribbon chrome packs from the reading-order start edge.
    /// </summary>
    /// <remarks>
    /// When hosted on a <see cref="KryptonForm"/>, this is copied from the form automatically.
    /// Packing also requires <see cref="Control.RightToLeft"/> equal to <see cref="RightToLeft.Yes"/>.
    /// Named to match WinForms <see cref="Form"/>; not the Toolkit <c>RightToLeftLayout</c> enum.
    /// </remarks>
    [Category(@"Appearance")]
    [Localizable(true)]
    [Description(@"Indicates whether the ribbon layout is from right to left.")]
    [DefaultValue(false)]
    [Browsable(true)]
    [EditorBrowsable(EditorBrowsableState.Always)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public override bool RightToLeftLayout
    {
        get => _isRightToLeftLayout;
        set
        {
            if (_isRightToLeftLayout != value)
            {
                _isRightToLeftLayout = value;
                OnRightToLeftLayoutChanged(EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// Gets and sets a value indicating if the ribbon is in minimized mode.
    /// </summary>
    [Localizable(true)]
    [Category(@"Values")]
    [Description(@"Is the ribbon in minimized mode.")]
    [DefaultValue(false)]
    public bool MinimizedMode
    {
        get => _minimizedMode;

        set
        {
            if (_minimizedMode != value)
            {
                _minimizedMode = value;

                // Only show the minimize bar if in minimized mode and not showing the QAT below the ribbon
                _minimizeBar.Visible = RealMinimizedMode && (QATLocation != QATLocation.Below);

                if (RealMinimizedMode)
                {
                    // Remove groups view from main display and place inside minimized panel
                    _ribbonDocker.Remove(GroupsArea);

                    // Put the groups view back into the main display
                    if (!_drawMinimizedPanel.Contains(GroupsArea))
                    {
                        _drawMinimizedPanel.Add(GroupsArea);
                    }

                    // Need to move any child controls out of the client area, so they are not shown,
                    // this can have when the QAT is below the ribbon and then the child controls that
                    // contain the per tab details will still be visible in that area.
                    foreach (Control child in Controls)
                    {
                        child.SetBounds(-child.Width, -child.Height, child.Width, child.Height);
                    }

                    // Update selection to match ribbon settings
                    if (_selectedTab != null)
                    {
                        _minSelectedTab = _selectedTab;
                    }
                    ValidateSelectedTab();

                    // Must layout to effect changes
                    TabsArea?.RecreateButtons();
                    PerformNeedPaint(true);
                }
                else
                {
                    using var obscurer = new ScreenObscurer(_minimizedPopup!, DesignMode);

                    // Remove any showing popup for the minimized area
                    KillMinimizedPopup();

                    // Remove groups from minimized panel
                    _drawMinimizedPanel.Remove(GroupsArea);

                    // Put the groups view back into the main display
                    if (!_ribbonDocker.Contains(GroupsArea))
                    {
                        _ribbonDocker.Insert(0, GroupsArea);
                        _ribbonDocker.SetDock(GroupsArea, ViewDockStyle.Fill);
                    }

                    // If there is a remembered selected tab then try and reapply it as the new selected tab
                    if (_minSelectedTab != null)
                    {
                        // Check the remembered entry is actually valid
                        if (_minSelectedTab.Visible &&
                            RibbonTabs.Contains(_minSelectedTab) &&
                            TabIsContextValid(_minSelectedTab))
                        {
                            SelectedTab = _minSelectedTab;
                        }

                        _minSelectedTab = null;
                    }

                    // Ensure that selected tab is valid
                    ValidateSelectedTab();

                    // Must layout to effect changes
                    TabsArea?.RecreateButtons();
                    PerformNeedPaint(true);

                    // Allow the ribbon to be laid out and painted before we 
                    // remove the control obscurer the reduces flicker when switching.
                    Application.DoEvents();
                }

                // Raises change event
                OnMinimizedModeChanged(EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// Resets the MinimizedMode property to its default value.
    /// </summary>
    public void ResetMinimizedMode() => MinimizedMode = false;

    /// <summary>
    /// Gets and sets a value indicating if groups draw as a single command row.
    /// </summary>
    /// <remarks>
    /// Compact mode keeps the same tabs and groups and lays items out in one line.
    /// Large items use the icon-and-text presentation. <see cref="MinimizedMode"/> still hides the groups band until a tab is selected.
    /// <see cref="ShowCompactButton"/> can add an arrow that switches this property. <see cref="CompactButtonLocation"/> chooses where that arrow sits.
    /// <see cref="AnimateCompactMode"/> eases the groups area between the two heights.
    /// </remarks>
    [Localizable(true)]
    [Category(@"Values")]
    [Description(@"Lay groups out as a single row of commands.")]
    [DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool CompactMode
    {
        get => _compactMode;

        set
        {
            if (_compactMode != value)
            {
                bool animate = _animateCompactMode && !InDesignMode && IsHandleCreated && !RealMinimizedMode;
                int startHeight = 0;
                if (animate)
                {
                    CalculatedValues.Recalculate();
                    startHeight = CalculatedValues.GroupsHeight;
                    CalculatedValues.AnimatedGroupsHeight = null;
                }

                _compactMode = value;
                GroupsArea?.RecreateButtons();
                TabsArea?.RecreateButtons();

                if (animate)
                {
                    CalculatedValues.Recalculate();
                    StartCompactHeightAnimation(startHeight, CalculatedValues.GroupsHeight);
                }

                PerformNeedPaint(true);
                OnCompactModeChanged(EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// Gets and sets a value indicating if changing <see cref="CompactMode"/> eases the groups area height.
    /// </summary>
    /// <remarks>
    /// The commands use the target layout immediately. The groups band eases between the classic and compact heights.
    /// Animation is skipped in the designer, before the handle exists, and while <see cref="MinimizedMode"/> hides the groups.
    /// </remarks>
    [Category(@"Values")]
    [Description(@"Ease the groups area height when CompactMode changes.")]
    [DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool AnimateCompactMode
    {
        get => _animateCompactMode;

        set
        {
            if (_animateCompactMode != value)
            {
                _animateCompactMode = value;
                if (!value)
                {
                    StopCompactHeightAnimation();
                    PerformNeedPaint(true);
                }
            }
        }
    }

    /// <summary>
    /// Resets the <see cref="AnimateCompactMode"/> property to its default value.
    /// </summary>
    public void ResetAnimateCompactMode() => AnimateCompactMode = true;

    /// <summary>
    /// Resets the <see cref="CompactMode"/> property to its default value.
    /// </summary>
    public void ResetCompactMode() => CompactMode = false;

    /// <summary>
    /// Gets the notification bar data for customization.
    /// </summary>
    [Category(@"Appearance")]
    [Description(@"Provides access to notification bar customization properties.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonRibbonNotificationBarData NotificationBar
    {
        get => _notificationBarData;
    }

    private bool ShouldSerializeNotificationBar() => !NotificationBar.IsDefault;

    /// <summary>
    /// Resets the <see cref="NotificationBar"/> property to its default value.
    /// </summary>
    public void ResetNotificationBar() => NotificationBar.Reset();

    /// <summary>
    /// Gets and sets the display method for the quick access toolbar.
    /// </summary>
    [Localizable(true)]
    [Category(@"Values")]
    [Description(@"Determines how the quick access toolbar is Displayed.")]
    [DefaultValue(typeof(QATLocation), "Above")]
    public QATLocation QATLocation
    {
        get => _qatLocation;

        set
        {
            if (_qatLocation != value)
            {
                _qatLocation = value;

                using var obscurer = new ScreenObscurer(this, DesignMode);
                // Only show the minimize bar if in minimized mode 
                // and not showing the QAT below the ribbon
                _minimizeBar.Visible = RealMinimizedMode && (QATLocation != QATLocation.Below);

                // Update the full-bar version of the QAT
                _qatBelowRibbon.Visible = _qatLocation == QATLocation.Below && RibbonShape != PaletteRibbonShape.MacOS;

                // Update the minibar versions of the QAT
                CaptionArea?.UpdateQAT();

                // Must layout to effect changes
                PerformLayout();
                Refresh();
            }
        }
    }

    /// <summary>
    /// Resets the QATLocation property to its default value.
    /// </summary>
    public void ResetQATLocation() => QATLocation = QATLocation.Above;

    /// <summary>
    /// Gets and sets a value indicating if user is allowed to change the QAT entries.
    /// </summary>
    [Category(@"Values")]
    [Description(@"Is the user allowed to change the quick access toolbar entries.")]
    [DefaultValue(true)]
    public bool QATUserChange { get; set; }

    /// <summary>
    /// Resets the QATUserChange property to its default value.
    /// </summary>
    public void ResetQATUserChange() => QATUserChange = true;

    /// <summary>
    /// Gets and sets a value indicating if a minimize/expand button appears on the ribbon tab ara.
    /// </summary>
    [Category(@"Values")]
    [Description(@"Does a minimize/expand button appear on the ribbon tab ara.")]
    [DefaultValue(true)]
    public bool ShowMinimizeButton
    {
        get => _showMinimizeButton;

        set
        {
            if (_showMinimizeButton != value)
            {
                _showMinimizeButton = value;
                TabsArea?.RecreateButtons();
                PerformNeedPaint(true);
            }
        }
    }

    /// <summary>
    /// Gets and sets a value indicating whether ribbon tab headers are visible.
    /// </summary>
    /// <remarks>
    /// When <c>false</c>, the ribbon keeps the selected tab's groups (toolbar style) but hides the
    /// tab strip so users cannot switch tabs via the headers. Caption chrome, the application
    /// button/tab, QAT, and button specs are unchanged. Prefer a single tab for this mode.
    /// </remarks>
    [Category(@"Values")]
    [Description(@"Shows or hides the ribbon tab headers. When false, the ribbon acts as a toolbar for the selected tab.")]
    [DefaultValue(true)]
    public bool ShowTabHeaders
    {
        get => _showTabHeaders;

        set
        {
            if (_showTabHeaders != value)
            {
                _showTabHeaders = value;
                ApplyTabHeaderVisibility();

                // Toolbar mode still needs a valid SelectedTab so GroupsArea has content.
                if (!_showTabHeaders)
                {
                    ValidateSelectedTab();
                }

                PerformNeedPaint(true);
            }
        }
    }

    /// <summary>
    /// Gets and sets a value indicating whether scrolling over the RibbonGroupArea changes the ribbon tab.
    /// </summary>
    [Category(@"Values")]
    [Description(@"Does scrolling over the RibbonGroupArea change the ribbon tab.")]
    [DefaultValue(true)]
    public bool ScrollTabGroupArea
    {
        get => _scrollTabGroupArea;

        set
        {
            if (_scrollTabGroupArea != value)
            {
                _scrollTabGroupArea = value;
            }
        }
    }

    /// <summary>
    /// Resets the ShowMinimizeButton property to its default value.
    /// </summary>
    public void ResetShowMinimizeButton() => ShowMinimizeButton = true;

    /// <summary>
    /// Gets and sets a value indicating if an arrow switches between classic and compact ribbons.
    /// </summary>
    /// <remarks>
    /// The arrow is hidden unless this is set. <see cref="CompactButtonLocation"/> chooses under the groups, at the end of the groups, or on the tab row.
    /// The up arrow turns <see cref="CompactMode"/> on. The down arrow restores the classic ribbon.
    /// </remarks>
    [Category(@"Values")]
    [Description(@"Does an arrow switch between classic and compact ribbons.")]
    [DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowCompactButton
    {
        get => _showCompactButton;

        set
        {
            if (_showCompactButton != value)
            {
                _showCompactButton = value;
                RefreshCompactButton();
            }
        }
    }

    /// <summary>
    /// Resets the <see cref="ShowCompactButton"/> property to its default value.
    /// </summary>
    public void ResetShowCompactButton() => ShowCompactButton = false;

    /// <summary>
    /// Gets and sets where the compact-mode arrow is drawn when <see cref="ShowCompactButton"/> is set.
    /// </summary>
    /// <remarks>
    /// <see cref="CompactButtonLocation.BelowGroups"/> places the arrow at the right of the groups card.
    /// <see cref="CompactButtonLocation.GroupsTrailing"/> places it at the trailing edge of the groups area.
    /// <see cref="CompactButtonLocation.Tabs"/> places it on the tab row, beside the window buttons.
    /// </remarks>
    [Category(@"Values")]
    [Description(@"Where the compact-mode arrow is drawn.")]
    [DefaultValue(typeof(CompactButtonLocation), nameof(CompactButtonLocation.BelowGroups))]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public CompactButtonLocation CompactButtonLocation
    {
        get => _compactButtonLocation;

        set
        {
            if (_compactButtonLocation != value)
            {
                _compactButtonLocation = value;
                RefreshCompactButton();
            }
        }
    }

    /// <summary>
    /// Resets the <see cref="CompactButtonLocation"/> property to its default value.
    /// </summary>
    public void ResetCompactButtonLocation() => CompactButtonLocation = CompactButtonLocation.BelowGroups;

    private void RefreshCompactButton()
    {
        GroupsArea?.RecreateButtons();
        TabsArea?.RecreateButtons();
        PerformNeedPaint(true);
    }

    /// <summary>
    /// Resets the ShowTabHeaders property to its default value.
    /// </summary>
    public void ResetShowTabHeaders() => ShowTabHeaders = true;

    /// <summary>
    /// Detaches the ribbon into a floating window.
    /// </summary>
    /// <returns>True if the ribbon was successfully detached; otherwise, false.</returns>
    public bool Detach()
    {
        // Check if detach is allowed
        if (!_allowDetach)
        {
            return false;
        }

        // Check if already detached
        if (IsDetached)
        {
            return true;
        }

        // Must have a parent to detach from
        if (Parent == null)
        {
            return false;
        }

        // Find the owner form
        Form? ownerForm = FindForm();
        if (ownerForm == null)
        {
            return false;
        }

        try
        {
            // Store original state
            _originalParent = Parent;
            _originalLocation = Location;
            _originalSize = Size;
            _originalDock = Dock;

            // Prevent form integration when detached
            CaptionArea!.PreventIntegration = true;
            MainPanel.Visible = true;
            TabsArea?.CheckRibbonSize();

            // Create floating window
            _floatingWindow = new VisualRibbonFloatingWindow(ownerForm, this);
            _floatingWindow.WindowClosing += OnFloatingWindowClosing;
            _floatingWindow.TitleBarDoubleClick += OnFloatingWindowTitleBarDoubleClick;

            // Store the ribbon's current size before removing from parent
            var ribbonWidth = Width > 0 ? Width : 400;
            var preferredSize = GetPreferredSize(new Size(Math.Max(400, ribbonWidth), 0));
            var ribbonHeight = preferredSize.Height > 0 ? preferredSize.Height : (Height > 0 ? Height : 115);

            // Remove from original parent and refresh original parent
            _originalParent.Controls.Remove(this);
            _originalParent.PerformLayout();
            _originalParent.Invalidate(true);
            _originalParent.Update();

            Dock = DockStyle.Top;
            Visible = true;

            // Add to floating window
            _floatingWindow.Controls.Add(this);
            BringToFront();

            // Set client size of floating window based on ribbon dimensions
            _floatingWindow.ClientSize = new Size(Math.Max(400, ribbonWidth), ribbonHeight);
            _floatingWindow.MinimumSize = _floatingWindow.Size;

            // Force layout to ensure proper display
            SuspendLayout();
            _floatingWindow.SuspendLayout();

            PerformLayout();
            _floatingWindow.PerformLayout();

            ResumeLayout(true);
            _floatingWindow.ResumeLayout(true);

            // Show the floating window
            _floatingWindow.Show();

            if (_floatingWindow is { IsDisposed: false })
            {
                _savedFloatingWindowPosition = _floatingWindow.Location;
            }

            // Force a refresh after showing
            Invalidate(true);
            Update();
            _floatingWindow?.Invalidate(true);
            _floatingWindow?.Update();

            // Hook up position tracking and save initial position
            if (_floatingWindow != null)
            {
                _floatingWindow.LocationChanged += OnFloatingWindowLocationChanged;
                _savedFloatingWindowPosition = _floatingWindow.Location;
            }

            // Raise event
            OnRibbonDetached(EventArgs.Empty);

            // Save preferences if enabled
            if (_savePreferencesOnStateChange)
            {
                SaveDetachPreferences();
            }

            return true;
        }
        catch (Exception exc)
        {
            Debug.WriteLine(@"KryptonRibbon.Detach() failed: {0}", exc.Message);
            // If anything goes wrong, try to restore state
            Reattach();
            return false;
        }
    }

    /// <summary>
    /// Detaches the ribbon into a floating window and immediately begins an interactive drag operation.
    /// </summary>
    /// <param name="screenPoint">Initial cursor position in screen coordinates.</param>
    /// <returns>True if the ribbon was successfully detached and drag initiated; otherwise, false.</returns>
    public bool DetachAndDrag(Point screenPoint)
    {
        Capture = false;

        if (!Detach())
        {
            return false;
        }

        if (_floatingWindow is { IsDisposed: false })
        {
            // Position floating window centered horizontally under cursor with title bar under mouse
            var targetX = screenPoint.X - (_floatingWindow.Width / 2);
            var targetY = Math.Max(0, screenPoint.Y - 15);
            _floatingWindow.Location = new Point(targetX, targetY);

            // Post message to initiate window move modal loop
            var lParam = (IntPtr)((screenPoint.Y << 16) | (screenPoint.X & 0xFFFF));
            PI.SendMessage(_floatingWindow.Handle, (int)PI.WM_.NCLBUTTONDOWN, (IntPtr)PI.HT.CAPTION, lParam);
            return true;
        }

        return false;
    }

    /// <summary>
    /// Reattaches the ribbon to its original parent.
    /// </summary>
    /// <returns>True if the ribbon was successfully reattached; otherwise, false.</returns>
    public bool Reattach()
    {
        // Check if actually detached
        if (!IsDetached || _floatingWindow == null || _originalParent == null)
        {
            return false;
        }

        try
        {
            var floatingWindow = _floatingWindow;
            Control targetParent = _originalParent;

            // Save position before closing
            if (floatingWindow is { IsDisposed: false })
            {
                _savedFloatingWindowPosition = floatingWindow.Location;
            }

            // Remove from floating window
            floatingWindow.Controls.Remove(this);
            floatingWindow.WindowClosing -= OnFloatingWindowClosing;
            floatingWindow.TitleBarDoubleClick -= OnFloatingWindowTitleBarDoubleClick;
            floatingWindow.LocationChanged -= OnFloatingWindowLocationChanged;

            _floatingWindow = null;

            // Close and dispose floating window
            if (!floatingWindow.IsDisposed)
            {
                floatingWindow.Close();
                floatingWindow.Dispose();
            }

            // Restore original state
            Dock = _originalDock;
            Location = _originalLocation;
            Size = _originalSize;

            // Add back to original parent FIRST so Parent is valid when updating PreventIntegration
            targetParent.Controls.Add(this);
            targetParent.Controls.SetChildIndex(this, 0); // Bring to front of z-order for docking

            // Re-enable form integration
            CaptionArea!.PreventIntegration = false;
            MainPanel.Visible = true;
            TabsArea?.CheckRibbonSize();

            // Clear stored state
            _originalParent = null;

            // Perform layout and invalidate parent and ribbon
            targetParent.PerformLayout();
            targetParent.Invalidate(true);
            targetParent.Update();

            PerformLayout();
            Invalidate(true);
            Update();

            // If the target parent form is a KryptonForm, refresh custom chrome
            if (targetParent.FindForm() is KryptonForm kForm)
            {
                kForm.RecreateMinMaxCloseButtons();
                kForm.PerformNeedPaint(true);
            }

            // Raise event
            OnRibbonReattached(EventArgs.Empty);

            // Save preferences if enabled
            if (_savePreferencesOnStateChange)
            {
                SaveDetachPreferences();
            }

            return true;
        }
        catch (Exception exc)
        {
            Debug.WriteLine(@"KryptonRibbon.Reattach() failed: {0}", exc.Message);
            return false;
        }
    }

    /// <summary>
    /// Raises the RibbonDetached event.
    /// </summary>
    /// <param name="e">An EventArgs that contains the event data.</param>
    protected virtual void OnRibbonDetached(EventArgs e) => RibbonDetached?.Invoke(this, e);

    /// <summary>
    /// Raises the RibbonReattached event.
    /// </summary>
    /// <param name="e">An EventArgs that contains the event data.</param>
    protected virtual void OnRibbonReattached(EventArgs e) => RibbonReattached?.Invoke(this, e);

    /// <summary>
    /// Handles the floating window closing event.
    /// </summary>
    private void OnFloatingWindowClosing(object? sender, EventArgs e) => Reattach();

    /// <summary>
    /// Handles the floating window title bar double-click event.
    /// </summary>
    private void OnFloatingWindowTitleBarDoubleClick(object? sender, EventArgs e) => Reattach();

    /// <summary>
    /// Handles the floating window location changed event to track position for persistence.
    /// </summary>
    private void OnFloatingWindowLocationChanged(object? sender, EventArgs e)
    {
        if (_floatingWindow is { IsDisposed: false })
        {
            _savedFloatingWindowPosition = _floatingWindow.Location;
            
            // Save preferences if enabled
            if (_savePreferencesOnStateChange)
            {
                SaveDetachPreferences();
            }
        }
    }

    /// <summary>
    /// Saves the current detach preferences (detached state and window position).
    /// </summary>
    /// <remarks>
    /// This method raises the <see cref="DetachPreferencesChanged"/> event, allowing
    /// applications to persist the preferences using their preferred storage mechanism
    /// (Settings, Registry, file, etc.).
    /// </remarks>
    public void SaveDetachPreferences()
    {
        var args = new DetachPreferencesEventArgs
        {
            IsDetached = IsDetached,
            FloatingWindowPosition = _savedFloatingWindowPosition
        };
        
        OnDetachPreferencesChanged(args);
    }

    /// <summary>
    /// Loads and restores the detach preferences (detached state and window position).
    /// </summary>
    /// <param name="isDetached">The saved detached state.</param>
    /// <param name="floatingWindowPosition">The saved floating window position, or null if not saved.</param>
    /// <returns>True if preferences were successfully loaded; otherwise false.</returns>
    /// <remarks>
    /// Call this method during form initialization to restore the previous state.
    /// If <paramref name="isDetached"/> is true, the ribbon will be detached after the form is loaded.
    /// If <paramref name="floatingWindowPosition"/> is provided, the floating window will be positioned at that location.
    /// </remarks>
    public bool LoadDetachPreferences(bool isDetached, Point? floatingWindowPosition = null)
    {
        if (!AllowDetach)
        {
            return false;
        }

        _savedFloatingWindowPosition = floatingWindowPosition;

        if (isDetached)
        {
            // Detach after form is loaded (use BeginInvoke to ensure form is fully initialized)
            if (Parent != null && Parent.FindForm() != null)
            {
                var form = Parent.FindForm();
                if (form != null)
                {
                    form.Load += (s, e) =>
                    {
                        // Use BeginInvoke to ensure form is fully laid out
                        BeginInvoke(new Action(() =>
                        {
                            if (Detach())
                            {
                                // Restore position if available
                                if (_savedFloatingWindowPosition.HasValue && _floatingWindow != null)
                                {
                                    RestoreFloatingWindowPosition(_savedFloatingWindowPosition.Value);
                                }
                            }
                        }));
                    };
                }
            }
            else
            {
                // If parent form is not available yet, try to detach immediately
                // This might not work if called too early
                if (Detach() && _savedFloatingWindowPosition.HasValue && _floatingWindow != null)
                {
                    RestoreFloatingWindowPosition(_savedFloatingWindowPosition.Value);
                }
            }

            return true;
        }

        return false;
    }

    /// <summary>
    /// Restores the floating window position, ensuring it's on a visible screen.
    /// </summary>
    /// <param name="position">The position to restore.</param>
    private void RestoreFloatingWindowPosition(Point position)
    {
        if (_floatingWindow == null || _floatingWindow.IsDisposed)
        {
            return;
        }

        // Ensure the position is on a visible screen
        var screen = Screen.FromPoint(position);
        var workingArea = screen.WorkingArea;

        // Clamp position to screen bounds
        var x = Math.Max(workingArea.Left, Math.Min(position.X, workingArea.Right - _floatingWindow.Width));
        var y = Math.Max(workingArea.Top, Math.Min(position.Y, workingArea.Bottom - _floatingWindow.Height));

        _floatingWindow.Location = new Point(x, y);
        _savedFloatingWindowPosition = _floatingWindow.Location;
    }

    /// <summary>
    /// Raises the DetachPreferencesChanged event.
    /// </summary>
    /// <param name="e">A DetachPreferencesEventArgs that contains the event data.</param>
    protected virtual void OnDetachPreferencesChanged(DetachPreferencesEventArgs e) => DetachPreferencesChanged?.Invoke(this, e);

    /// <summary>
    /// Gets access to the ToolTipManager used for displaying tool tips.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ToolTipManager ToolTipManager => TabsArea!.ToolTipManager;

    /// <summary>
    /// Gets the collection of controls contained within the control.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new ControlCollection Controls => base.Controls;

    /// <summary>
    /// Internal design time method.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public new bool InDesignMode =>
        // Removed warning CS0108: "IndesignMode hides inherited member VisualControl.InDesignMode".
        // By marking the property as new.
        DesignMode;

    /// <summary>
    /// Internal design time method.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool InDesignHelperMode
    {
        get => InDesignMode && _designHelpers;

        set
        {
            // Change mode
            _designHelpers = value;

            // Change might cause the selected tab to no longer be allowed
            ValidateSelectedTab();

            // Must layout to effect change
            PerformNeedPaint(true);
        }
    }

    /// <summary>
    /// Gets a value indicating if currently in keyboard mode.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool KeyboardMode { get; private set; }

    #endregion

    #region Public Methods
    /// <summary>
    /// Toggles into and out off keyboard mode.
    /// </summary>
    public void ToggleKeyboardMode()
    {
        // Invert keyboard mode
        KeyboardMode = !KeyboardMode;

        if (KeyboardMode)
        {
            // Remember number of ALT key ups at time of entering keyboard mode
            _keyboardAltUpCount = _altUpCount;

            // Find current focus location
            _keyboardFocusWindow = PI.GetFocus();

            // Hide caret from appearing in the source window
            if (_keyboardFocusWindow != IntPtr.Zero)
            {
                _keyboardFocusCaret = PI.HideCaret(_keyboardFocusWindow);
            }

            // Take the focus for ourself
            PI.SetFocus(Handle);

            // We are entering key tips mode
            InKeyTipsMode = true;

            // Create the control for showing the initial set of key tips for the root items
            SetKeyTips(GenerateKeyTipsAtTopLevel(), KeyTipMode.Root);
        }
        else
        {
            // Remove key tips from display
            KillKeyboardKeyTips();

            if (!IgnoreRestoreFocus)
            {
                if (_keyboardFocusWindow != IntPtr.Zero)
                {
                    // Put focus back to original source
                    PI.SetFocus(_keyboardFocusWindow);

                    // If the caret was showing when we stole focus, then put it back
                    if (_keyboardFocusCaret)
                    {
                        PI.ShowCaret(_keyboardFocusWindow);
                    }
                }
            }

            // Remove focus from current view
            FocusView = null;

            IgnoreRestoreFocus = false;
        }
    }

    /// <summary>
    /// Filters out a message before it is dispatched.
    /// </summary>
    /// <param name="m">The message to be dispatched. You cannot modify this message.</param>
    /// <returns>true to filter the message and stop it from being dispatched; false to allow the message to continue to the next filter or control.</returns>
    public bool PreFilterMessage(ref Message m)
    {
        // Prevent interception of messages during design time, or after we have died
        if (!IsDisposed && !DesignMode)
        {
            switch (m.Msg)
            {
                case PI.WM_.LBUTTONDOWN:
                case PI.WM_.MBUTTONDOWN:
                case PI.WM_.RBUTTONDOWN:
                case PI.WM_.NCLBUTTONDOWN:
                case PI.WM_.NCMBUTTONDOWN:
                case PI.WM_.NCRBUTTONDOWN:
                    // Pressing the mouse in keyboard mode always kills keyboard mode
                    KillKeyboardMode();
                    break;
                case PI.WM_.LBUTTONUP:
                case PI.WM_.NCLBUTTONUP:
                    // FullClient backstage covers the File button, so the second release never reaches it.
                    if (NoteBackstageAppButtonMouseUp())
                    {
                        return true;
                    }
                    break;
                case PI.WM_.SYSKEYUP:
                    CheckForAltUp();
                    break;
                case PI.WM_.KEYDOWN:
                case PI.WM_.SYSKEYDOWN:
                    // Only interested if we are usable
                    if (Visible && Enabled)
                    {
                        // Only interested if the owning form is usable and has the focus
                        Form? ownerForm = FindForm();
                        if (ownerForm is { Visible: true, Enabled: true, ContainsFocus: true })
                        {
                            // Extract the keys being pressed
                            var keys = (Keys)(int)m.WParam.ToInt64();

                            // If the user standard combination ALT + F4
                            if ((keys == Keys.F4) && ((ModifierKeys & Keys.Alt) == Keys.Alt))
                            {
                                // Attempt to close the form
                                ownerForm.Close();
                                return true;
                            }
                            else
                            {
                                // Give ourself a chance to process any shortcuts
                                return ProcessCmdKey(ref m, keys | ModifierKeys);
                            }
                        }
                    }
                    break;

                case PI.WM_.MOUSEWHEEL:
                    // Only interested if we are usable and not a control on the tab has focus and not in minimized mode or keyboard mode.
                    // Tab-header scrolling is disabled when ShowTabHeaders is false (toolbar mode).
                    if (Visible && Enabled && !RealMinimizedMode && !KeyboardMode && !InDesignMode && ShowTabHeaders)
                    {
                        // Only interested is the owning form is usable and has the focus
                        if (TabsArea is not null
                            && FindForm() is Form { Visible: true, Enabled: true, ContainsFocus: true })
                        {
                            // Extract the x and y mouse position from message
                            var pt = new Point
                            {
                                X = PI.LOWORD((int)m.LParam),
                                Y = PI.HIWORD((int)m.LParam)
                            };

                            // Only interested if over the tabs area
                            if (TabsArea.ClientRectangle.Contains(PointToClient(pt)) || (_scrollTabGroupArea && GroupsArea.ClientRectangle.Contains(PointToClient(pt))))
                            {
                                if (MouseControlFinder.ControlUnderMouse(pt) is Control { Enabled: true } control)
                                {
                                    if (control is ComboBox or KryptonTrackBar or KryptonDateTimePicker or VisualPopupAppMenu or VisualContextMenu || control.Parent is DomainUpDown or NumericUpDown)
                                    {
                                        return false;
                                    }
                                    else if (control is TextBox { Multiline: true, ScrollBars: ScrollBars.Both or ScrollBars.Vertical or ScrollBars.Horizontal })
                                    {
                                        return false;
                                    }
                                    else if (control is RichTextBox { Multiline: true, ScrollBars: RichTextBoxScrollBars.Vertical or RichTextBoxScrollBars.ForcedVertical or RichTextBoxScrollBars.Both or RichTextBoxScrollBars.ForcedBoth })
                                    {
                                        return false;
                                    }
                                    else
                                    {
                                        var delta = (short)PI.HIWORD((int)m.WParam.ToInt64());
                                        TabsArea.LayoutTabs.ProcessMouseWheel(delta < 0);
                                        return true;
                                    }
                                }
                            }
                        }
                    }
                    break;
            }
        }
        return false;
    }

    /// <summary>
    /// Internal design time method.
    /// </summary>
    /// <param name="pt">Mouse location.</param>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Browsable(false)]
    public bool DesignerGetHitTest(Point pt)
    {
        // Ignore call as view builder is already destructed
        if (IsDisposed)
        {
            return false;
        }

        // Get the view the mouse is currently over
        ViewBase? mouseView = ViewManager?.Root.ViewFromPoint(pt);

        // Do we match of the views we always allow?
        var matchView = (mouseView?.Parent != null)
                        && ((mouseView is ViewDrawRibbonScrollButton or ViewDrawRibbonDesignBase) ||
                            (mouseView.Parent is ViewDrawRibbonDesignBase)
                        );

        // If the mouse is over a scroll button or a component then take the mouse
        return matchView || (DesignerComponentFromPoint(pt) != null);
    }

    /// <summary>
    /// Internal design time method.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Browsable(false)]
    public void DesignerMouseLeave() =>
        // Simulate the mouse leaving the control so that the tracking
        // element that thinks it has the focus is informed it does not
        OnMouseLeave(EventArgs.Empty);

    /// <summary>
    /// Internal design time method.
    /// </summary>
    /// <param name="view">ViewBase reference.</param>
    /// <returns>Mouse point.</returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Browsable(false)]
    public Point ViewRectangleToPoint(ViewBase? view)
    {
        Rectangle screenRect = view!.OwningControl!.RectangleToScreen(view.ClientRectangle);
        return new Point(screenRect.Left, screenRect.Bottom);
    }

    /// <summary>
    /// Internal design time method.
    /// </summary>
    /// <param name="pt">Mouse location.</param>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Browsable(false)]
    public Component? DesignerComponentFromPoint(Point pt)
    {
        // Ignore call as view builder is already destructed
        if (IsDisposed)
        {
            return null;
        }

        // Get the view the mouse is currently over
        ViewBase? mouseView = ViewManager?.Root.ViewFromPoint(pt);

        if (mouseView is ViewDrawRibbonGroupDateTimePicker picker)
        {
            return picker.Component;
        }
        else
        {
            return ViewManager?.ComponentFromPoint(pt);
        }
    }
    #endregion

    #region Protected
    /// <summary>
    /// Raises the Initialized event.
    /// </summary>
    /// <param name="e">An EventArgs containing event data.</param>
    protected override void OnInitialized(EventArgs e)
    {
        // If no selected tab is designated at startup then we choose the first visible tab
        if (SelectedTab == null)
        {
            ResetSelectedTab();
        }

        // Let base class generate event
        base.OnInitialized(e);

        // Parent may already be assigned before this fires.
        SyncRightToLeftLayoutFromParent();
    }

    /// <summary>
    /// Raises the ParentChanged event.
    /// </summary>
    /// <param name="e">An EventArgs containing event data.</param>
    protected override void OnParentChanged(EventArgs e)
    {
        base.OnParentChanged(e);
        SyncRightToLeftLayoutFromParent();
    }

    /// <summary>
    /// Raises the HandleCreated event. 
    /// </summary>
    /// <param name="e">An EventArgs containing event data.</param>
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);

        OnHandleCreatedAutoDiscover();

        // Size and position of the application button and context titles will not
        // be correct in the caption area until the control handle has been created
        PerformNeedPaint(true);
    }

    /// <summary>
    /// Creates a new instance of the control collection for the control.
    /// </summary>
    /// <returns>A new instance of KryptonNavigatorControlCollection assigned to the control.</returns>
    protected override ControlCollection CreateControlsInstance() =>
        // Create a navigator specific control collection
        new KryptonReadOnlyControls(this);

    /// <summary>
    /// Raises the Layout event.
    /// </summary>
    /// <param name="levent">A LayoutEventArgs that contains the event data.</param>
    protected override void OnLayout(LayoutEventArgs levent)
    {
        // Cannot process a message for a disposed control
        if (!IsDisposed && !Disposing)
        {
            TabsArea?.AppButtonVisibleChanged();

            CaptionArea?.AppButtonVisibleChanged();
        }

        base.OnLayout(levent);
    }

    /// <summary>
    /// Process Windows-based messages.
    /// </summary>
    /// <param name="m">A Windows-based message.</param>
    protected override void WndProc(ref Message m)
    {
        // Only interested in intercepting the hit testing
        if (m.Msg == PI.WM_.NCHITTEST)
        {
            // Extract the screen point for the hit test
            var screenPoint = new Point((int)m.LParam.ToInt64());

            // Convert to a client point
            Point clientPoint = PointToClient(screenPoint);

            if (TabsArea?.LayoutTabs.GetViewForSpare != null)
            {
                // Convert the spare tabs area from child control coordinates to ribbon control coordinates
                Rectangle spareRect = TabsArea.LayoutTabs.GetViewForSpare.ClientRectangle;
                spareRect.Offset(TabsArea.TabsContainerControl.ChildControl!.Location);

                // If the point is over the spare area of the tabs then treat that area transparent so 
                // that the form processing can then treat it as a caption area of the actual owning form
                if (spareRect.Contains(clientPoint))
                {
                    m.Result = (IntPtr)PI.HT.TRANSPARENT;
                    return;
                }
            }
        }

        base.WndProc(ref m);
    }

    /// <summary>
    /// Processes a dialog key.
    /// </summary>
    /// <param name="keyData">One of the Keys values that represents the key to process.</param>
    /// <returns>True is handled; otherwise false.</returns>
    protected override bool ProcessDialogKey(Keys keyData)
    {
        // When in keyboard mode...
        if (_focusView != null)
        {
            // We pass movements keys onto the view
            switch (keyData)
            {
                case Keys.Tab | Keys.Shift:
                case Keys.Tab:
                case Keys.Left:
                case Keys.Right:
                case Keys.Up:
                case Keys.Down:
                case Keys.Space:
                case Keys.Enter:
                    // Any navigation keys remove the key-tips
                    KillKeyboardKeyTips();

                    _focusView.KeyDown(new KeyEventArgs(keyData));
                    return true;
            }
        }
        else
        {
            // Not in keyboard mode but user pressing the tab key
            switch (keyData)    // Do not use `if (keyData.HasFlag(Keys.Tab))` otherwise `Keys.D9` etc will also match
            {
                case Keys.Tab | Keys.Shift:
                case Keys.Tab:
                    // If one of our child controls has the focus
                    if (ContainsFocus)
                    {
                        // Move focus forward/background until out of the ribbon
                        SelectNonRibbonControl(keyData == Keys.Tab);
                        return true;
                    }

                    break;
            }
        }

        return base.ProcessDialogKey(keyData);
    }

    /// <summary>
    /// Processes a command key.
    /// </summary>
    /// <param name="msg">A Message, passed by reference, that represents the window message to process.</param>
    /// <param name="keyData">One of the Keys values that represents the key to process.</param>
    /// <returns>True is handled; otherwise false.</returns>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        CheckForAltUp();
        CheckForAltDown();

        // If user presses the escape key and we are showing a context menu strip
        // then we do not want to process the key as the context menu strip handling
        // should use that key to dismiss the context menu itself.
        if (keyData == Keys.Escape)
        {
            if (VisualPopupManager.Singleton.IsShowingCMS)
            {
                return false;
            }
        }

        // If the user presses escape when in keyboard mode
        if (KeyboardMode && (keyData == Keys.Escape))
        {
            // If showing a popup menu then let the escape key be processed
            // by the VisualPopupManager and so used to dismiss the popup
            if (VisualPopupManager.Singleton.IsTracking)
            {
                return false;
            }

            // If showing key tips...
            if (InKeyTipsMode && (KeyTipMode != KeyTipMode.Root))
            {
                // Revert back top key tips for root items
                SetKeyTips(GenerateKeyTipsAtTopLevel(), KeyTipMode.Root);
            }
            else
            {
                // Turn off keyboard mode altogether
                ToggleKeyboardMode();
            }

            return true;
        }

        // Check for toggling keyboard access to the ribbon
        if ((RibbonShortcuts.ToggleKeyboardAccess1 == keyData)
            || (RibbonShortcuts.ToggleKeyboardAccess2 == keyData)
           )
        {
            // Cannot begin/end tooltips when showing the app menu
            if (!VisualPopupManager.Singleton.IsTracking)
            {
                if (InKeyboardMode)
                {
                    // Only when the ALT key has been released do we exit keyboard mode
                    if (_keyboardAltUpCount != _altUpCount)
                    {
                        ToggleKeyboardMode();
                    }
                }
                else
                {
                    ToggleKeyboardMode();
                }

                return true;
            }
        }

        // Check for toggling minimized mode key combination (default = Ctrl+F1)
        if ((RibbonShortcuts.ToggleMinimizeMode == keyData)
            && AllowMinimizedChange
           )
        {
            MinimizedMode = !MinimizedMode;
            return true;
        }

        // Check if a shortcut is triggered on the application button context menu
        if (RibbonFileAppButton.AppButtonMenuItems.ProcessShortcut(keyData))
        {
            ActionOccurred();
            return true;
        }

        // Remove any ALT key from the key tips processing
        Keys processData = keyData & ~Keys.Alt;

        // Ask the tabs to check for command key processing
        foreach (KryptonRibbonTab tab in RibbonTabs)
        {
            if (tab.Visible && tab.ProcessCmdKey(ref msg, processData))
            {
                return true;
            }
        }

        // Check each quick access toolbar button
        foreach (var qatButton in QATButtons.OfType<IQuickAccessToolbarButton>()
                     .Where(static qatButton => qatButton.GetVisible() && qatButton.GetEnabled()))
        {
            var shortcut = qatButton.GetShortcutKeys();
            if ((shortcut != Keys.None) && (shortcut == keyData))
            {
                // Click the button and finish processing
                qatButton.PerformClick();
                return true;
            }
        }

        // If we want to intercept key pressed for use with key tips
        if (InKeyboardMode && InKeyTipsMode)
        {
            var key = (char)processData;

            // We only want letters and digits and not control keys such as arrow left/right
            if (char.IsLetterOrDigit(key))
            {
                _keyTipControlE?.AppendKeyPress(key);
                return true;
            }
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    /// <summary>
    /// Processes a notification from palette storage of a button spec change.
    /// </summary>
    /// <param name="sender">Source of notification.</param>
    /// <param name="e">An EventArgs containing event data.</param>
    protected override void OnButtonSpecChanged(object? sender, EventArgs e)
    {
        // Recreate all the button specs with new values
        TabsArea?.RecreateButtons();

        // Let base class perform standard processing
        base.OnButtonSpecChanged(sender, e);
    }

    /// <summary>
    /// Raises the MouseDown event.
    /// </summary>
    /// <param name="e">A MouseEventArgs that contains the event data.</param>
    protected override void OnMouseDown(MouseEventArgs e)
    {
        // Cannot process a message for a disposed control
        if (!IsDisposed)
        {
            if (_allowDetach && !IsDetached && e.Button == MouseButtons.Left)
            {
                _isMouseDownForDrag = true;
                _dragMouseDownPoint = new Point(e.X, e.Y);
            }

            // Do we have a manager for processing mouse messages?
            ViewManager?.MouseDown(e, new Point(e.X, e.Y));
        }

        // Do not call base class! Prevent capture of the mouse
    }

    /// <summary>
    /// Raises the MouseMove event.
    /// </summary>
    /// <param name="e">A MouseEventArgs that contains the event data.</param>
    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (!IsDisposed)
        {
            ViewManager?.MouseMove(e, new Point(e.X, e.Y));

            if (_isMouseDownForDrag && _allowDetach && !IsDetached && e.Button == MouseButtons.Left)
            {
                var diffX = Math.Abs(e.X - _dragMouseDownPoint.X);
                var diffY = Math.Abs(e.Y - _dragMouseDownPoint.Y);
                if (diffX >= SystemInformation.DragSize.Width || diffY >= SystemInformation.DragSize.Height)
                {
                    _isMouseDownForDrag = false;
                    DetachAndDrag(Cursor.Position);
                }
            }
        }
    }

    /// <summary>
    /// Raises the MouseUp event.
    /// </summary>
    /// <param name="e">A MouseEventArgs that contains the event data.</param>
    protected override void OnMouseUp(MouseEventArgs e)
    {
        _isMouseDownForDrag = false;

        // Cannot process a message for a disposed control
        if (!IsDisposed)
        {
            // Do we have a manager for processing mouse messages?
            ViewManager?.MouseUp(e, new Point(e.X, e.Y));
        }

        // Do not call base class! Prevent context menu from appearing by default
    }

    /// <summary>
    /// Raises the MouseDoubleClick event.
    /// </summary>
    /// <param name="e">A MouseEventArgs containing event data.</param>
    protected override void OnMouseDoubleClick(MouseEventArgs e)
    {
        // If detach is allowed and ribbon is attached, check if double-click is on caption area
        if (_allowDetach && !IsDetached && e.Button == MouseButtons.Left)
        {
            // Check if the click is within the caption area using the view manager
            if (ViewManager != null && CaptionArea is { Visible: true })
            {
                var point = new Point(e.X, e.Y);
                var viewAtPoint = ViewManager.Root.ViewFromPoint(point);
                
                // Check if the view at the point is the caption area or a child of it
                ViewBase? currentView = viewAtPoint;
                while (currentView != null)
                {
                    if (currentView == CaptionArea)
                    {
                        // Double-click on caption area - detach the ribbon
                        Detach();
                        return; // Don't process further
                    }
                    currentView = currentView.Parent;
                }
            }
        }

        base.OnMouseDoubleClick(e);
    }

    /// <summary>
    /// Raises the GotFocus event.
    /// </summary>
    /// <param name="e">An EventArgs that contains the event data.</param>
    protected override void OnGotFocus(EventArgs e)
    {
        ViewBase? newFocus = null;

        if (ShowTabHeaders && SelectedTab != null)
        {
            newFocus = TabsArea?.LayoutTabs.GetViewForRibbonTab(SelectedTab);
        }
        else if (ShowTabHeaders && !RealMinimizedMode)
        {
            newFocus = TabsArea?.LayoutTabs.GetViewForFirstRibbonTab();
        }

        // If no tab to select, then use the application button
        if (newFocus == null
            && TabsArea != null)
        {
            if (TabsArea.LayoutAppButton.Visible)
            {
                newFocus = TabsArea.LayoutAppButton.AppButton;
            }
            else if (TabsArea.LayoutAppTab.Visible)
            {
                newFocus = TabsArea.LayoutAppTab.AppTab;
            }
        }

        // Toolbar mode: fall through to first focusable group item when chrome has no tab/app target.
        if (newFocus == null && !ShowTabHeaders && !RealMinimizedMode && SelectedTab != null)
        {
            newFocus = GroupsArea.ViewGroups.GetFirstFocusItem();
        }

        // Give focus to the target view
        FocusView = newFocus;

        // Change in focus means a change in appearance
        PerformNeedPaint(true);
        Refresh();
    }

    /// <summary>
    /// Raises the LostFocus event.
    /// </summary>
    /// <param name="e">An EventArgs that contains the event data.</param>
    protected override void OnLostFocus(EventArgs e)
    {
        // By default losing the focus causes the keyboard mode to be ended
        if (LostFocusLosesKeyboard)
        {
            // Remove focus from current view
            FocusView = null;

            // Losing the focus in keyboard mode, always loses keyboard mode
            KillKeyboardMode();
            VisualPopupManager.Singleton.EndAllTracking();
        }
        else
        {
            // Reset the flag back to default state
            LostFocusLosesKeyboard = true;
        }

        // Change in focus means a change in appearance
        PerformNeedPaint(true);
        Refresh();
    }

    /// <summary>
    /// Raises the KeyPress event.
    /// </summary>
    /// <param name="e">An KeyPressEventArgs that contains the event data.</param>
    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        // If we want to intercept key pressed for use with key tips
        if (KeyboardMode && InKeyTipsMode)
        {
            _keyTipControlE?.AppendKeyPress(char.ToUpper(e.KeyChar));
        }
        else
        {
            base.OnKeyPress(e);
        }
    }

    /// <summary>
    /// Raises the Resize event.
    /// </summary>
    /// <param name="e">An EventArgs that contains the event data.</param>
    protected override void OnResize(EventArgs e)
    {
        // If the application is not themed (Windows Classic) then already repaint
        if (_invalidateOnResize || !IsAppThemed)
        {
            Invalidate();
        }

        base.OnResize(e);
    }

    /// <summary>
    /// Perform background painting with the provided default values.
    /// </summary>
    /// <param name="g">Graphics reference for drawing.</param>
    /// <param name="backBrush">Brush to use when painting.</param>
    /// <param name="backRect">Client area to paint.</param>
    protected override void PaintBackground(Graphics g, Brush backBrush, Rectangle backRect) => g.FillRectangle(backBrush, backRect);

    /// <summary>
    /// Processes a notification from palette storage of a paint and optional layout required.
    /// </summary>
    /// <param name="sender">Source of notification.</param>
    /// <param name="e">An NeedLayoutEventArgs containing event data.</param>
    protected override void OnNeedPaint(object? sender, NeedLayoutEventArgs e)
    {
        // When in minimized mode...
        if (RealMinimizedMode)
        {
            // And we have a popup showing...
            // Then ensure the popup gets painted as well
            _minimizedPopup?.PerformNeedPaint(e.NeedLayout);
        }

        // Let base class perform usual painting
        base.OnNeedPaint(sender, e);

        // Layout-only invalidation leaves the groups child control stale until the next
        // mouse move. Paint the ribbon and its children before the caller returns.
        if (e.NeedLayout && IsHandleCreated && !IsDisposed && !_forcingRefresh)
        {
            _forcingRefresh = true;
            try
            {
                Refresh();
            }
            finally
            {
                _forcingRefresh = false;
            }
        }
    }

    /// <summary>
    /// Raises the PaletteChanged event.
    /// </summary>
    /// <param name="e">An EventArgs containing the event data.</param>
    protected override void OnPaletteChanged(EventArgs e)
    {
        base.OnPaletteChanged(e);

        // RibbonShape (orb vs File tab, QAT Above, form icon, injected caption chrome)
        // comes from the palette. Refresh immediately rather than waiting for a resize
        // or form-chrome event (#3859, #4061).
        TabsArea?.AppButtonVisibleChanged();
        CaptionArea?.ApplyPaletteChanged();
    }

    /// <summary>
    /// Raises the Enabled event.
    /// </summary>
    /// <param name="e">An EventArgs containing event data.</param>
    protected override void OnEnabledChanged(EventArgs e)
    {
        PerformNeedPaint(true);
        base.OnEnabledChanged(e);
    }

    /// <summary>
    /// Raises the SelectedTabChanged event.
    /// </summary>
    /// <param name="e">An EventArgs containing event data.</param>
    protected virtual void OnSelectedTabChanged(EventArgs e)
    {
        // Request item processing from the focus lost helper
        FocusLostMenuHelper.ProcessItems();

        // Need to recalculate anything relying on the palette
        DirtyPaletteCounter++;

        SelectedTabChanged?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the SelectedContextChanged event.
    /// </summary>
    /// <param name="e">An EventArgs containing event data.</param>
    protected virtual void OnSelectedContextChanged(EventArgs e) => SelectedContextChanged?.Invoke(this, e);

    /// <summary>
    /// Raises the ShowRibbonContextMenu event.
    /// </summary>
    /// <param name="e">A ContextMenuArgs containing event data.</param>
    protected virtual void OnShowRibbonContextMenu(ContextMenuArgs e) => ShowRibbonContextMenu?.Invoke(this, e);

    /// <summary>
    /// Raises the ShowQATCustomizeMenu event.
    /// </summary>
    /// <param name="e">A ContextMenuArgs containing event data.</param>
    protected virtual void OnShowQATCustomizeMenu(ContextMenuArgs e) => ShowQATCustomizeMenu?.Invoke(this, e);

    /// <summary>
    /// Raises the AppButtonMenuOpening event.
    /// </summary>
    /// <param name="e">A CancelEventArgs containing the event data.</param>
    protected internal virtual void OnAppButtonMenuOpening(CancelEventArgs e) => AppButtonMenuOpening?.Invoke(this, e);

    /// <summary>
    /// Raises the AppButtonMenuOpened event.
    /// </summary>
    /// <param name="e">An EventArgs containing the event data.</param>
    protected internal virtual void OnAppButtonMenuOpened(EventArgs e) => AppButtonMenuOpened?.Invoke(this, e);

    /// <summary>
    /// Raises the AppButtonMenuClosing event.
    /// </summary>
    /// <param name="e">A CancelEventArgs containing the event data.</param>
    protected internal virtual void OnAppButtonMenuClosing(CancelEventArgs e) => AppButtonMenuClosing?.Invoke(this, e);

    /// <summary>
    /// Raises the AppButtonMenuClosed event.
    /// </summary>
    /// <param name="e">An ToolStripDropDownClosedEventArgs containing the event data.</param>
    protected internal virtual void OnAppButtonMenuClosed(ToolStripDropDownClosedEventArgs e) => AppButtonMenuClosed?.Invoke(this, e);

    /// <summary>
    /// Raises the BackstageOpening event.
    /// </summary>
    /// <param name="e">An CancelEventArgs containing the event data.</param>
    protected internal virtual void OnBackstageOpening(CancelEventArgs e) => BackstageOpening?.Invoke(this, e);

    /// <summary>
    /// Raises the BackstageOpened event.
    /// </summary>
    /// <param name="e">An EventArgs containing event data.</param>
    protected internal virtual void OnBackstageOpened(EventArgs e) => BackstageOpened?.Invoke(this, e);

    /// <summary>
    /// Raises the BackstageClosing event.
    /// </summary>
    /// <param name="e">An CancelEventArgs containing the event data.</param>
    protected internal virtual void OnBackstageClosing(CancelEventArgs e) => BackstageClosing?.Invoke(this, e);

    /// <summary>
    /// Raises the BackstageClosed event.
    /// </summary>
    /// <param name="e">An EventArgs containing event data.</param>
    protected internal virtual void OnBackstageClosed(EventArgs e) => BackstageClosed?.Invoke(this, e);

    /// <summary>
    /// Raises the MinimizedModeChanged event.
    /// </summary>
    /// <param name="e">An EventArgs containing event data.</param>
    protected virtual void OnMinimizedModeChanged(EventArgs e) => MinimizedModeChanged?.Invoke(this, e);

    /// <summary>
    /// Raises the <see cref="CompactModeChanged"/> event.
    /// </summary>
    /// <param name="e">An <see cref="EventArgs"/> containing event data.</param>
    protected virtual void OnCompactModeChanged(EventArgs e) => CompactModeChanged?.Invoke(this, e);

    #endregion

    #region Internal
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal bool IgnoreDoubleClickClose { get; set; }

    internal void OnDesignTimeAddTab() => DesignTimeAddTab?.Invoke(this, EventArgs.Empty);

    internal bool RealMinimizedMode => MinimizedMode && !InDesignMode;

    internal bool BackstageVisible => _backstageOverlay != null;

    internal bool TryToggleBackstageView()
    {
        if (RibbonShape == PaletteRibbonShape.Office2007)
        {
            return false;
        }

        if (!RibbonFileAppTab.UseBackstageView)
        {
            return false;
        }

        if (RibbonFileAppTab.BackstageContent is null)
        {
            return false;
        }

        if (_backstageOverlay != null)
        {
            return CloseBackstageView();
        }

        // Give event handler a chance to cancel the open request
        var cea = new CancelEventArgs();
        OnBackstageOpening(cea);

        if (cea.Cancel)
        {
            return false;
        }

        Form? topForm = FindForm();
        if (topForm is null)
        {
            return false;
        }

        // Close any existing app menu popup before showing backstage
        TabsArea?.DismissAppButtonMenu();

        // Remove any minimized popup window from display
        if (RealMinimizedMode)
        {
            KillMinimizedPopup();
        }

        // Remember the currently selected tab so we can restore it on close
        _backstageRestoreTab = SelectedTab;

        // Get overlay mode from BackstageView if available
        BackstageOverlayMode overlayMode = BackstageOverlayMode.FullClient;
        if (RibbonFileAppTab.BackstageView != null)
        {
            overlayMode = RibbonFileAppTab.BackstageView.OverlayMode;
        }

        _backstageOverlay = new VisualBackstageOverlayForm(topForm, overlayMode, this);
        _backstageOverlay.SetContent(RibbonFileAppTab.BackstageContent);
        _backstageOverlay.BackRequested += OnBackstageBackRequested;
        _backstageOverlay.Disposed += OnBackstageOverlayDisposed;
        _backstageOverlay.UpdateOwnerBounds();

        // Indicate the backstage view is fully constructed and displayed
        OnBackstageOpened(EventArgs.Empty);

        return true;
    }

    public bool CloseBackstageView()
    {
        if (_backstageOverlay is null)
        {
            return false;
        }

        // Give event handler a chance to cancel the close request
        var cea = new CancelEventArgs();
        OnBackstageClosing(cea);

        if (cea.Cancel)
        {
            return false;
        }

        // Close triggers disposal and centralized cleanup
        _backstageOverlay.Close();
        return true;
    }

    private void OnBackstageBackRequested(object? sender, EventArgs e) => CloseBackstageView();

    private void OnBackstageOverlayDisposed(object? sender, EventArgs e)
    {
        if (_backstageOverlay != null)
        {
            _backstageOverlay.BackRequested -= OnBackstageBackRequested;
            _backstageOverlay.Disposed -= OnBackstageOverlayDisposed;
            _backstageOverlay = null;
        }

        // Remove the fixed 'pressed' state from the application tab
        TabsArea?.RemoveFixedAppTab();

        // We always kill keyboard mode when backstage is removed
        KillKeyboardMode();

        // Restore previous selected tab if possible
        if (_backstageRestoreTab != null && _backstageRestoreTab != SelectedTab)
        {
            SelectedTab = _backstageRestoreTab;
        }

        _backstageRestoreTab = null;

        OnBackstageClosed(EventArgs.Empty);
    }

    internal ViewRibbonManager? ViewRibbonManager => ViewManager as ViewRibbonManager;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal ViewDrawRibbonPanel MainPanel { get; private set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal ViewLayoutRibbonTabsArea? TabsArea { get; private set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal ViewLayoutRibbonGroupsArea GroupsArea { get; private set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal ViewDrawRibbonCaptionArea? CaptionArea { get; private set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal CalculatedValues CalculatedValues { get; private set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal PaletteBackStyle BackStyle
    {
        get => _backStyle;

        set
        {
            _backStyle = value;
            UpdateBackStyle();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal PaletteBackStyle BackInactiveStyle
    {
        get => _backInactiveStyle;
        set
        {
            _backInactiveStyle = value;
            UpdateBackStyle();
        }
    }

    internal void UpdateBackStyle()
    {
        // Default to using the BackStyle property
        PaletteBackStyle backStyle = BackStyle;

        // Walk up the parent chain looking for the owning form
        Form? f = null;
        Control? c = this;
        while (c.Parent != null)
        {
            c = c.Parent;
            if (c is Form form)
            {
                f = form;
                break;
            }
        }

        if (f != null)
        {
            if (f is KryptonForm kryptonForm)
            {
                if (!kryptonForm.WindowActive)
                {
                    backStyle = BackInactiveStyle;
                }
            }
            else if (!f.ContainsFocus)
            {
                backStyle = BackInactiveStyle;
            }
        }

        if (GroupsArea.BackStyle != backStyle)
        {
            _backPanelInherit.Style = backStyle;
            GroupsArea.BackStyle = backStyle;
            TabsArea?.RecreateButtons();
            PerformNeedPaint(true);
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal ButtonStyle ScrollerStyle
    {
        get => _scrollerStyle;

        set
        {
            if (_scrollerStyle != value)
            {
                _scrollerStyle = value;
                StateCommon.RibbonScroller.SetStyles(value);
                PerformNeedPaint(true);
            }
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal ButtonStyle GroupButtonStyle
    {
        get => _groupButtonStyle;

        set
        {
            if (_groupButtonStyle != value)
            {
                _groupButtonStyle = value;
                StateCommon.RibbonGroupButton.SetStyles(value);
                PerformNeedPaint(true);
            }
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal ButtonStyle GroupClusterButtonStyle
    {
        get => _groupClusterButtonStyle;

        set
        {
            if (_groupClusterButtonStyle != value)
            {
                _groupClusterButtonStyle = value;
                StateCommon.RibbonGroupClusterButton.SetStyles(value);
                PerformNeedPaint(true);
            }
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal ButtonStyle GroupCollapsedButtonStyle
    {
        get => _groupCollapsedButtonStyle;

        set
        {
            if (_groupCollapsedButtonStyle != value)
            {
                _groupCollapsedButtonStyle = value;
                StateCommon.RibbonGroupCollapsedButton.SetStyles(value);
                PerformNeedPaint(true);
            }
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal ButtonStyle GroupDialogButtonStyle
    {
        get => _groupDialogButtonStyle;

        set
        {
            if (_groupDialogButtonStyle != value)
            {
                _groupDialogButtonStyle = value;
                StateCommon.RibbonGroupDialogButton.SetStyles(value);
                PerformNeedPaint(true);
            }
        }
    }

    internal bool TestForAppButtonDoubleClick() => TabsArea?.TestForAppButtonDoubleClick() ?? false;

    /// <summary>
    /// Screen rectangle of the File / application button, or empty when that button is hidden.
    /// </summary>
    private Rectangle AppButtonScreenRectangle()
    {
        if (TabsArea == null)
        {
            return Rectangle.Empty;
        }

        // Office 2007 uses the orb. Later shapes use the File tab.
        if (RibbonShape == PaletteRibbonShape.Office2007)
        {
            return TabsArea.LayoutAppButton.Visible
                ? RectangleToScreen(TabsArea.LayoutAppButton.AppButton.ClientRectangle)
                : Rectangle.Empty;
        }

        return TabsArea.LayoutAppTab.Visible
            ? RectangleToScreen(TabsArea.LayoutAppTab.AppTab.ClientRectangle)
            : Rectangle.Empty;
    }

    /// <summary>
    /// Counts a left release on the File button while the backstage overlay is covering it.
    /// </summary>
    /// <returns>True when that release closes the owner form.</returns>
    private bool NoteBackstageAppButtonMouseUp()
    {
        if (_backstageOverlay == null)
        {
            return false;
        }

        Rectangle appRect = AppButtonScreenRectangle();
        if (appRect.IsEmpty || !appRect.Contains(Cursor.Position))
        {
            return false;
        }

        Control? under = MouseControlFinder.ControlUnderMouse(Cursor.Position);
        if (under == null)
        {
            return false;
        }

        // BelowRibbon leaves the File button uncovered. OnAppButtonReleased already counts that release.
        if (ReferenceEquals(under, this) || Contains(under))
        {
            return false;
        }

        if (!ReferenceEquals(under, _backstageOverlay) && !_backstageOverlay.Contains(under))
        {
            return false;
        }

        return TestForAppButtonDoubleClick();
    }

    internal void HideFocus(Control? c)
    {
        // Keep going till be find a known parent control
        while (c != null)
        {
            // If inside a view control...
            if (c is ViewLayoutRibbonScrollPort.RibbonViewControl control)
            {
                // Use the hide control inside the view control
                control.HideFocus();
                break;
            }

            // If inside a popup group, because a collapsed group has been expanded
            if (c is VisualPopupGroup popGroup)
            {
                // Use the hide control inside the view control
                popGroup.HideFocus();
                break;
            }

            // Climb control tree
            c = c.Parent;
        }

        // Last resort, use the hidden one in the ribbon
        if (c == null)
        {
            _hiddenFocusTarget?.Focus();
        }
    }

    internal KryptonForm? FindKryptonForm()
    {
        Control? c = this;
        while (c != null)
        {
            if (c is Form)
            {
                break;
            }

            c = c.Parent;
        }

        // Caller is only interested in the KryptonForm parent
        return c as KryptonForm;
    }

    /// <summary>
    /// Gets whether ribbon packing should use Office-style RTL (both RTL flags).
    /// </summary>
    internal bool IsRtlLayout => RibbonRtlLayout.IsRtl(this);

    private void SyncRightToLeftLayoutFromParent()
    {
        UnhookRtlSourceForm();

        var form = FindKryptonForm();
        if (form == null)
        {
            return;
        }

        _rtlSourceForm = form;
        _rtlSourceForm.RightToLeftChanged += OnRtlSourceFormRtlChanged;
        _rtlSourceForm.RightToLeftLayoutChanged += OnRtlSourceFormRtlChanged;
        CopyRightToLeftLayoutFromForm(form);
    }

    private void UnhookRtlSourceForm()
    {
        if (_rtlSourceForm == null)
        {
            return;
        }

        _rtlSourceForm.RightToLeftChanged -= OnRtlSourceFormRtlChanged;
        _rtlSourceForm.RightToLeftLayoutChanged -= OnRtlSourceFormRtlChanged;
        _rtlSourceForm = null;
    }

    private void OnRtlSourceFormRtlChanged(object? sender, EventArgs e)
    {
        if (_rtlSourceForm != null)
        {
            CopyRightToLeftLayoutFromForm(_rtlSourceForm);
        }
    }

    private void CopyRightToLeftLayoutFromForm(KryptonForm form)
    {
        if (this.RightToLeftLayout != form.RightToLeftLayout)
        {
            this.RightToLeftLayout = form.RightToLeftLayout;
        }
        else
        {
            PerformNeedPaint(true);
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal ButtonStyle QATButtonStyle
    {
        get => _qatButtonStyle;

        set
        {
            if (_qatButtonStyle != value)
            {
                _qatButtonStyle = value;
                StateCommon.RibbonQATButton.SetStyles(value);
                PerformNeedPaint(true);
            }
        }
    }

    internal void DisplayQATCustomizeMenu(Rectangle screenRectangle,
        ViewLayoutRibbonQATContents contents,
        EventHandler? finishDelegate)
    {
        // Ensure cached krypton context menu is ready for use
        ResetCachedKryptonContextMenu();

        // Add heading at top of the context menu
        var heading = new KryptonContextMenuHeading
        {
            Text = KryptonManager.Strings.RibbonStrings.CustomizeQuickAccessToolbar
        };
        _kcm?.Items.Add(heading);

        // Create a container for a set of individual menu items
        var menuItems = new KryptonContextMenuItems();
        _kcm?.Items.Add(menuItems);

        // Is user allowed to change the QAT entries?
        if (QATUserChange)
        {
            // Add an entry for each quick access toolbar button
            foreach (var qatButton in QATButtons.OfType<IQuickAccessToolbarButton>())
            {
                var menuItem = new KryptonContextMenuItem
                {
                    Text = qatButton.GetText(),
                    Checked = qatButton.GetVisible()
                };
                menuItem.Click += OnQATCustomizeClick;
                menuItem.Tag = QATButtons.IndexOf(qatButton);
                menuItems.Items.Add(menuItem);
            }
        }

        // Do we need to allow the QAT location to be inverted?
        if (QATLocation != QATLocation.Hidden)
        {
            var showQAT = new KryptonContextMenuItem
            {
                Text = QATLocation == QATLocation.Above
                    ? KryptonManager.Strings.RibbonStrings.ShowBelowRibbon
                    : KryptonManager.Strings.RibbonStrings.ShowAboveRibbon
            };
            showQAT.Click += OnInvertQATLocation;

            // Add into the context menu
            if (menuItems.Items.Count > 0)
            {
                menuItems.Items.Add(new KryptonContextMenuSeparator());
            }

            menuItems.Items.Add(showQAT);
        }

        if (AllowMinimizedChange)
        {
            // Allow the ribbon to be minimized
            var minimize = new KryptonContextMenuItem
            {
                Text = KryptonManager.Strings.RibbonStrings.Minimize,
                Checked = MinimizedMode
            };
            minimize.Click += OnInvertMinimizeMode;

            // Add into the context menu
            if (menuItems.Items.Count > 0)
            {
                menuItems.Items.Add(new KryptonContextMenuSeparator());
            }

            menuItems.Items.Add(minimize);
        }

        // Give developers a change to modify the customize menu or even cancel it
        var args = new ContextMenuArgs(_kcm!);
        OnShowQATCustomizeMenu(args);

        // If not cancelled, then show it
        if (args is { Cancel: false, KryptonContextMenu: not null } && CommonHelper.ValidKryptonContextMenu(_kcm))
        {
            // Cache the finish delegate to call when the menu is closed
            _kcmFinishDelegate = finishDelegate;

            // Show at the bottom of the button on the left hand side
            VisualPopupManager.Singleton.EndAllTracking();
            _kcm?.Show(new Point(screenRectangle.X, screenRectangle.Bottom + 1));
        }
        else
        {
            // if not showing the menu then fire completion delegate right away
            finishDelegate?.Invoke(this, EventArgs.Empty);
        }
    }

    internal void DisplayQATOverflowMenu(Rectangle screenRectangle,
        ViewLayoutRibbonQATContents contents,
        EventHandler? finishDelegate)
    {
        // Create the popup window for the group
        var popupGroup = new VisualPopupQATOverflow(this, contents, Renderer);

        // Ask the popup to show itself relative to ourself
        popupGroup.ShowCalculatingSize(screenRectangle, finishDelegate);
    }

    internal void DisplayRibbonContextMenu(MouseEventArgs e)
    {
        // Ensure cached krypton context menu is ready for use
        ResetCachedKryptonContextMenu();

        // Create a container for a set of individual menu items
        var menuItems = new KryptonContextMenuItems();
        _kcm?.Items.Add(menuItems);

        // Do we need to allow the QAT location to be inverted?
        if (QATLocation != QATLocation.Hidden)
        {
            var showQAT = new KryptonContextMenuItem
            {
                Text = QATLocation == QATLocation.Above
                    ? KryptonManager.Strings.RibbonStrings.ShowQATBelowRibbon
                    : KryptonManager.Strings.RibbonStrings.ShowQATAboveRibbon
            };
            showQAT.Click += OnInvertQATLocation;

            // Add into the context menu
            menuItems.Items.Add(showQAT);
        }

        if (AllowMinimizedChange)
        {
            // Allow the ribbon to be minimized
            var minimize = new KryptonContextMenuItem
            {
                Text = KryptonManager.Strings.RibbonStrings.Minimize,
                Checked = MinimizedMode
            };
            minimize.Click += OnInvertMinimizeMode;

            // Add into the context menu
            menuItems.Items.Add(new KryptonContextMenuSeparator());
            menuItems.Items.Add(minimize);
        }

        // Give developers a change to modify the context menu or even cancel it
        var args = new ContextMenuArgs(_kcm!);
        OnShowRibbonContextMenu(args);

        // If not cancelled, then show it
        if (args is { Cancel: false, KryptonContextMenu: not null } && CommonHelper.ValidKryptonContextMenu(_kcm))
        {
            // Show at location we were provided, but need to convert to screen coordinates
            VisualPopupManager.Singleton.EndAllTracking();
            _kcm?.Show(PointToScreen(new Point(e.X, e.Y)));
        }
    }

    internal ViewBase? GetFirstQATView()
    {
        switch (QATLocation)
        {
            case QATLocation.Above:
                return CaptionArea?.VisibleQAT.GetFirstQATView();
            case QATLocation.Below:
                return _qatBelowContents.GetFirstQATView();
            case QATLocation.Hidden:
                return null;
            default:
                // Should never happen!
                Debug.Assert(false);
                Shared.DebugTools.NotImplemented(QATLocation.ToString());
                return null;
        }
    }

    internal ViewBase? GetLastQATView()
    {
        switch (QATLocation)
        {
            case QATLocation.Above:
                return CaptionArea?.VisibleQAT.GetLastQATView();
            case QATLocation.Below:
                return _qatBelowContents.GetLastQATView();
            case QATLocation.Hidden:
                return null;
            default:
                // Should never happen!
                Debug.Assert(false);
                Shared.DebugTools.NotImplemented(QATLocation.ToString());
                return null;
        }
    }

    internal ViewBase? GetNextQATView(ViewBase qatView, bool tab)
    {
        ViewBase? view = QATLocation switch
        {
            QATLocation.Above => CaptionArea?.VisibleQAT.GetNextQATView(qatView),
            QATLocation.Below => _qatBelowContents.GetNextQATView(qatView),
            _ => null
        };

        // Get the first near edge button (the last near button is the leftmost one!)
        view ??= TabsArea?.ButtonSpecManager?.GetLastVisibleViewButton(PaletteRelativeEdgeAlign.Near);

        if (view == null
            && TabsArea != null)
        {
            if (tab && (SelectedTab != null))
            {
                // Get the currently selected tab page
                view = TabsArea.LayoutTabs.GetViewForRibbonTab(SelectedTab);
            }
            else
            {
                // Get the first visible tab page
                view = TabsArea.LayoutTabs.GetViewForFirstRibbonTab();
            }
        }

        //// Move across to any far defined buttons
        //view ??= TabsArea.ButtonSpecManager?.GetFirstVisibleViewButton(PaletteRelativeEdgeAlign.Far);

        // Move across to any inherit defined buttons
        view ??= TabsArea?.ButtonSpecManager?.GetFirstVisibleViewButton(PaletteRelativeEdgeAlign.Inherit);

        // Move back to the application button/tab
        if (view == null
            && TabsArea != null)
        {
            if (TabsArea.LayoutAppButton.Visible)
            {
                view = TabsArea.LayoutAppButton.AppButton;
            }
            else if (TabsArea.LayoutAppTab.Visible)
            {
                view = TabsArea.LayoutAppTab.AppTab;
            }
        }

        return view;
    }

    internal ViewBase? GetPreviousQATView(ViewBase qatView)
    {
        ViewBase? view = QATLocation switch
        {
            QATLocation.Above => CaptionArea?.VisibleQAT.GetPreviousQATView(qatView),
            QATLocation.Below => _qatBelowContents.GetPreviousQATView(qatView),
            _ => null
        };

        // Move back to the application button/tab
        if (view == null
            && TabsArea != null)
        {
            if (TabsArea.LayoutAppButton.Visible)
            {
                view = TabsArea.LayoutAppButton.AppButton;
            }
            else if (TabsArea.LayoutAppTab.Visible)
            {
                view = TabsArea.LayoutAppTab.AppTab;
            }
        }

        return view;
    }

    internal bool InKeyboardMode => KeyboardMode;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal bool InKeyTipsMode { get; private set; }

    internal void KillKeyboardMode()
    {
        // If in keyboard mode, then exit the mode
        if (KeyboardMode)
        {
            ToggleKeyboardMode();
        }
    }

    internal void KillKeyboardKeyTips()
    {
        if (InKeyTipsMode)
        {
            KeyTipMode = KeyTipMode.Root;
            InKeyTipsMode = false;

            if (_keyTipControlE != null)
            {
                _keyTipControlE.Dispose();
                _keyTipControlE = null;
            }

            if (_keyTipControlD != null)
            {
                _keyTipControlD.Dispose();
                _keyTipControlD = null;
            }
        }
    }

    internal void KillMinimizedPopup()
    {
        // Is there a minimized popup showing?
        if (_minimizedPopup != null)
        {
            // Unhook events from popup
            _minimizedPopup.Disposed -= OnMinimizedPopupDisposed;

            // Kill all the showing popups
            VisualPopupManager.Singleton.EndAllTracking();
            _minimizedPopup = null;

            // Update selection to match ribbon settings
            ValidateSelectedTab();
        }
    }

    internal void RestorePreviousFocus()
    {
        if (_keyboardFocusWindow != IntPtr.Zero)
        {
            // Put focus back to original source
            PI.SetFocus(_keyboardFocusWindow);

            // If the caret was showing when we stole focus, then put it back
            if (_keyboardFocusCaret)
            {
                PI.ShowCaret(_keyboardFocusWindow);
            }
        }
    }

    internal void ActionOccurred()
    {
        // If showing the popup in minimized mode, then remove it gracefully
        if (_minimizedPopup != null)
        {
            KillMinimizedPopup();
        }
        else
        {
            // Just remove all popups in the popup stack
            VisualPopupManager.Singleton.EndAllTracking();
        }

        // Exit any keyboard mode and return focus to original source
        KillKeyboardMode();
    }

    internal void UpdateQAT() => CaptionArea?.UpdateQAT();

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal KeyTipMode KeyTipMode
    {
        get => _keyTipMode;

        set
        {
            _keyTipMode = value;

            switch (_keyTipMode)
            {
                case KeyTipMode.PopupGroup:
                    VisualPopupManager.Singleton.TrackingByType(typeof(VisualPopupGroup));
                    break;
                case KeyTipMode.PopupMinimized:
                    VisualPopupManager.Singleton.TrackingByType(typeof(VisualPopupMinimized));
                    break;
                case KeyTipMode.PopupQATOverflow:
                    VisualPopupManager.Singleton.TrackingByType(typeof(VisualPopupQATOverflow));
                    break;
                case KeyTipMode.SelectedGroups:
                case KeyTipMode.Root:
                default:
                    break;
            }
        }
    }

    internal void SetKeyTips(KeyTipInfoList keyTipList, KeyTipMode newMode)
    {
        _keyTipControlE?.Dispose();

        _keyTipControlD?.Dispose();

        _keyTipControlE = new KeyTipControl(this, keyTipList, false);
        _keyTipControlD = new KeyTipControl(this, keyTipList, true);
        _keyTipMode = newMode;
    }

    internal void AppendKeyTipPress(char key)
    {
        if (InKeyboardMode && InKeyTipsMode)
        {
            _keyTipControlE?.AppendKeyPress(char.ToUpper(key));
        }
    }

    internal KeyTipInfoList GenerateKeyTipsAtTopLevel()
    {
        // Make sure all the elements in current ribbon have been synced 
        // and created so that the generated contents are accurate
        Refresh();

        var keyTipList = new KeyTipInfoList();

        // Add the application button/tab
        if (TabsArea!.LayoutAppButton.Visible)
        {
            keyTipList.Add(TabsArea.GetAppButtonKeyTip());
        }

        if (TabsArea.LayoutAppTab.Visible)
        {
            keyTipList.Add(TabsArea.GetAppTabKeyTip());
        }

        // Add the quick access toolbar buttons
        keyTipList.AddRange(QATLocation == QATLocation.Above
            ? CaptionArea!.VisibleQAT.GetQATKeyTips()
            : _qatBelowContents.GetQATKeyTips(this.FindKryptonForm()!));

        // Add the tab headers (toolbar mode has no selectable tab strip)
        if (ShowTabHeaders)
        {
            keyTipList.AddRange(TabsArea.GetTabKeyTips());
        }

        return keyTipList;
    }

    internal KeyTipInfoList GenerateKeyTipsForSelectedTab()
    {
        // Make sure all the elements in current tab have been synced 
        // and created so that the generated contents are accurate
        Refresh();

        var keyTipList = new KeyTipInfoList();

        // There should be a selected page
        if (SelectedTab != null)
        {
            keyTipList.AddRange(GroupsArea.ViewGroups.GetGroupKeyTips(SelectedTab));
        }

        return keyTipList;
    }

    internal Rectangle ToolTipScreenRectangle
    {
        get
        {
            // If currently showing a popup
            if (VisualPopupManager.Singleton.CurrentPopup != null)
            {
                // We are only interested in popup groups the popup ribbon itself
                Control? c = VisualPopupManager.Singleton.CurrentPopup;
                if ((c is VisualPopupGroup or VisualPopupMinimized))
                {
                    return c.RectangleToScreen(c.ClientRectangle);
                }

                // Check the stacked popups to see if any of those are of interest
                foreach (VisualPopup popup in VisualPopupManager.Singleton.StackedPopups)
                {
                    if ((popup is VisualPopupGroup or VisualPopupMinimized))
                    {
                        return popup.RectangleToScreen(popup.ClientRectangle);
                    }
                }
            }

            return RectangleToScreen(ClientRectangle);
        }
    }


    internal Point ViewPointToScreen(Point pt) => VisualPopupManager.Singleton.CurrentPopup != null
        ? VisualPopupManager.Singleton.CurrentPopup.PointToScreen(pt)
        : PointToScreen(pt);

    internal Rectangle ViewRectangleToScreen(ViewBase view) => view.OwningControl!.RectangleToScreen(view.ClientRectangle);

    internal Rectangle KeyTipToScreen(ViewBase? view) => view!.OwningControl!.RectangleToScreen(view.ClientRectangle);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal ViewBase? FocusView
    {
        get => _focusView;

        set
        {
            // Only interested in changes of focus
            if (_focusView != value)
            {
                // Remove focus from existing view
                _focusView?.LostFocus(this);

                _focusView = value;

                // Add focus to the new view
                _focusView?.GotFocus(this);
            }
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal bool LostFocusLosesKeyboard { get; set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal bool IgnoreRestoreFocus { get; set; }

    internal PaletteRibbonShape RibbonShape => StateCommon.RibbonGeneral.GetRibbonShape();

    internal PaletteRedirect GetRedirector() => Redirector;

    internal Control? GetControllerControl(Control? c)
    {
        // Keep searching till we get to the top of the hierarchy
        while (c != null)
        {
            // If the control is a well known control for use by controllers
            if ((c is KryptonRibbon or VisualPopupGroup or VisualPopupMinimized))
            {
                return c;
            }

            // Move up a level
            c = c.Parent;
        }

        return c;
    }

    internal void MinimizedKeyDown(Keys keyData)
    {
        // When in keyboard mode...
        if (_focusView != null)
        {
            // We pass movements keys onto the view
            switch (keyData)
            {
                case Keys.Tab | Keys.Shift:
                case Keys.Tab:
                case Keys.Left:
                case Keys.Right:
                case Keys.Up:
                case Keys.Down:
                case Keys.Space:
                case Keys.Enter:
                    // Any navigation keys remove the key-tips
                    KillKeyboardKeyTips();
                    _focusView.KeyDown(new KeyEventArgs(keyData));
                    break;
            }
        }
    }
    #endregion

    #region Private Identity
    private void AssignDefaultFields()
    {
        _designHelpers = true;

        AllowButtonSpecToolTips = false;
        AllowButtonSpecToolTipPriority = false;
        AllowMinimizedChange = true;
        _allowDragReattach = true;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Dock = DockStyle.Top;
        HideRibbonSize = new Size(300, 250);
        MinimizedMode = false;
        ScrollerStyle = ButtonStyle.Standalone;
        ShowMinimizeButton = true;
        ShowCompactButton = false;
        CompactButtonLocation = CompactButtonLocation.BelowGroups;
        AnimateCompactMode = true;
        ShowTabHeaders = true;
        ScrollTabGroupArea = true;
        QATLocation = QATLocation.Above;
        QATUserChange = true;
        LostFocusLosesKeyboard = true;

        BackStyle = PaletteBackStyle.PanelClient;
        BackInactiveStyle = PaletteBackStyle.PanelRibbonInactive;
        GroupButtonStyle = ButtonStyle.ButtonSpec;
        GroupClusterButtonStyle = ButtonStyle.Cluster;
        GroupCollapsedButtonStyle = ButtonStyle.Alternate;
        GroupDialogButtonStyle = ButtonStyle.ButtonSpec;
        QATButtonStyle = ButtonStyle.ButtonSpec;
        ScrollerStyle = ButtonStyle.Standalone;
    }

    private void CreateInternal()
    {
        CalculatedValues = new CalculatedValues(this);

        // On Vista and above we always invalidate the control on a resize
        _invalidateOnResize = Environment.OSVersion.Version.Major >= 6;

        // Create a hidden button not inside the visible area, so acts as a target for
        // giving the focus when we do not want the focus showing on a child control
        _hiddenFocusTarget = new Button
        {
            TabStop = false
        };
        _hiddenFocusTarget.Location = new Point(-_hiddenFocusTarget.Width, -_hiddenFocusTarget.Height);
        CommonHelper.AddControlToParent(this, _hiddenFocusTarget);
    }

    private void CreateRibbonCollections()
    {
        RibbonContexts = [];
        RibbonContexts.Clearing += OnRibbonContextsClearing;
        RibbonContexts.Cleared += OnRibbonContextsCleared;
        RibbonContexts.Inserted += OnRibbonContextsInserted;
        RibbonContexts.Removed += OnRibbonContextsRemoved;

        RibbonTabs = [];
        RibbonTabs.Clearing += OnRibbonTabsClearing;
        RibbonTabs.Cleared += OnRibbonTabsCleared;
        RibbonTabs.Inserted += OnRibbonTabsInserted;
        RibbonTabs.Removed += OnRibbonTabsRemoved;

        QATButtons = [];
        QATButtons.Clearing += OnRibbonQATButtonsClearing;
        QATButtons.Cleared += OnRibbonQATButtonsCleared;
        QATButtons.Inserted += OnRibbonQATButtonsInserted;
        QATButtons.Removed += OnRibbonQATButtonsRemoved;
    }

    private void CreateButtonSpecs() => ButtonSpecs = new RibbonButtonSpecAnyCollection(this);

    private void CreateStorageObjects()
    {
        RibbonShortcuts = new RibbonShortcuts();

        _notificationBarData = new KryptonRibbonNotificationBarData();
        
        _notificationBarData.PropertyChanged += OnNotificationBarDataPropertyChanged;

        // Create direct access to the redirector for panel background
        _backPanelInherit = new PaletteBackInheritRedirect(Redirector, PaletteBackStyle.PanelClient);

        _ribbonGeneralInherit = new PaletteRibbonGeneralInheritRedirect(Redirector);

        RibbonFileAppButton = new RibbonFileAppButton(this);
        RibbonFileAppTab = new RibbonFileAppTab(this);

        RibbonStyles = new PaletteRibbonStyles(this, NeedPaintPaletteDelegate);
        StateCommon = new PaletteRibbonRedirect(Redirector, PaletteBackStyle.PanelClient, NeedPaintPaletteDelegate);
        StateDisabled = new PaletteRibbonDisabled(StateCommon, NeedPaintPaletteDelegate);
        StateNormal = new PaletteRibbonNormal(StateCommon, NeedPaintPaletteDelegate);
        StateTracking = new PaletteRibbonAppGroupTab(StateCommon, NeedPaintPaletteDelegate);
        StatePressed = new PaletteRibbonAppButton(StateCommon, NeedPaintPaletteDelegate);
        StateCheckedNormal = new PaletteRibbonGroupAreaTab(StateCommon, NeedPaintPaletteDelegate);
        StateCheckedTracking = new PaletteRibbonJustTab(StateCommon, NeedPaintPaletteDelegate);
        StateContextNormal = new PaletteRibbonJustGroup(StateCommon, NeedPaintPaletteDelegate);
        StateContextTracking = new PaletteRibbonGroupTab(StateCommon, NeedPaintPaletteDelegate);
        StateContextCheckedNormal = new PaletteRibbonGroupAreaTab(StateCommon, NeedPaintPaletteDelegate);
        StateContextCheckedTracking = new PaletteRibbonJustTab(StateCommon, NeedPaintPaletteDelegate);
        OverrideFocus = new PaletteRibbonFocus(Redirector, NeedPaintPaletteDelegate);
    }

    private void CreateViewManager()
    {
        // Setup the need paint delegate
        _needPaintGroups = OnNeedPaintMinimizedGroups;

        // Create the background panel for the entire ribbon area and the groups area when minimized
        MainPanel = new ViewDrawRibbonPanel(this, _backPanelInherit, NeedPaintDelegate, StateCommon.RibbonGeneral);
        _drawMinimizedPanel = new ViewDrawPanel(_backPanelInherit);

        // Create layout docker for the entire ribbon control
        _rootDocker = new ViewLayoutDocker();

        // Docker for the area below the Form Bar
        _ribbonDocker = new ViewLayoutDocker();

        // Create caption area which is used if custom chrome cannot perform task
        CaptionArea = new ViewDrawRibbonCaptionArea(this, Redirector, NeedPaintDelegate);

        // Create tabs area containing the tabs, pendant buttons etc...
        TabsArea = new ViewLayoutRibbonTabsArea(this, Redirector, CaptionArea, CaptionArea.ContextTitles, NeedPaintDelegate);

        // Create groups area containing the groups of the selected tab
        GroupsArea = new ViewLayoutRibbonGroupsArea(this, Redirector, _needPaintGroups);

        // Create the quick access toolbar for when below the ribbon
        _qatBelowContents = new ViewLayoutRibbonQATFromRibbon(this, NeedPaintDelegate, true);
        _qatBelowRibbon = new ViewDrawRibbonQATBorder(this, NeedPaintDelegate, false)
        {
            Visible = false
        };
        _qatBelowRibbon.Add(_qatBelowContents);

        // Separator used at bottom of tabs when ribbon is minimized
        _minimizeBar = new ViewDrawRibbonMinimizeBar(StateCommon.RibbonGeneral)
        {
            Visible = false
        };

        // Create notification bar
        _notificationBar = new ViewDrawRibbonNotificationBar(this, NeedPaintDelegate)
        {
            Visible = false,
            NotificationData = _notificationBarData
        };
        _notificationBar.ButtonClick += OnNotificationBarButtonClick;

        // Connect up the various view elements
        MainPanel.Add(_ribbonDocker);
        _ribbonDocker.Add(GroupsArea, ViewDockStyle.Fill);
        _ribbonDocker.Add(_minimizeBar, ViewDockStyle.Bottom);
        _ribbonDocker.Add(_qatBelowRibbon, ViewDockStyle.Bottom);
        _ribbonDocker.Add(_notificationBar, ViewDockStyle.Bottom);
        _ribbonDocker.Add(TabsArea, ViewDockStyle.Top);
        _ribbonDocker.Add(CaptionArea, ViewDockStyle.Top);

        // The root contains the top and fills out with the panel areas
        _rootDocker.Add(MainPanel, ViewDockStyle.Fill);

        // Final construction steps
        CaptionArea.HookToolTipHandling();
        TabsArea.HookToolTipHandling();

        // Honor ShowTabHeaders without removing CaptionArea/TabsArea from the docker (#331).
        ApplyTabHeaderVisibility();

        // Create the view manager instance
        ViewManager = new ViewRibbonManager(this, GroupsArea.ViewGroups, _rootDocker, false, NeedPaintDelegate);
    }

    /// <summary>
    /// Shows or hides the tab strip inside TabsArea without disturbing caption chrome.
    /// </summary>
    private void ApplyTabHeaderVisibility()
    {
        TabsArea?.ApplyTabHeaderVisibility(_showTabHeaders);

        // CaptionArea may show solely because contexts exist; keep that tied to tab headers.
        CaptionArea?.UpdateVisible();

        // Context titles are often injected into KryptonForm chrome — force that surface to refresh.
        CaptionArea?.RedrawCustomChrome(true);
    }

    private void OnNotificationBarDataPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (_notificationBar == null)
        {
            return;
        }

        switch (e.PropertyName)
        {
            case nameof(KryptonRibbonNotificationBarData.Visible):
                _notificationBar.Visible = _notificationBarData.Visible;
                UpdateAutoDismissTimer();
                PerformNeedPaint(true);
                break;
            case nameof(KryptonRibbonNotificationBarData.AutoDismissSeconds):
                UpdateAutoDismissTimer();
                break;
            default:
                PerformNeedPaint(true);
                break;
        }
    }

    private void OnNotificationBarButtonClick(object? sender, RibbonNotificationBarEventArgs e)
    {
        // Stop auto-dismiss timer if button was clicked
        if (_autoDismissTimer != null)
        {
            _autoDismissTimer.Stop();
            _autoDismissTimer.Dispose();
            _autoDismissTimer = null;
        }

        // Raise the event
        NotificationBarButtonClick?.Invoke(this, e);

        // If close button was clicked, hide the notification bar
        if (e.ActionButtonIndex == -1)
        {
            _notificationBarData.Visible = false;
        }
    }

    private void UpdateAutoDismissTimer()
    {
        // Dispose existing timer if any
        if (_autoDismissTimer != null)
        {
            _autoDismissTimer.Stop();
            _autoDismissTimer.Dispose();
            _autoDismissTimer = null;
        }

        // Create new timer if auto-dismiss is enabled and notification is visible
        if (_notificationBarData is { Visible: true, AutoDismissSeconds: > 0 })
        {
            _autoDismissTimer = new System.Windows.Forms.Timer
            {
                Interval = _notificationBarData.AutoDismissSeconds * 1000
            };
            _autoDismissTimer.Tick += OnAutoDismissTimerTick;
            _autoDismissTimer.Start();
        }
    }

    private const int COMPACT_ANIMATION_DURATION_MS = 180;
    private const int COMPACT_ANIMATION_INTERVAL_MS = 15;

    /// <summary>
    /// Ease <see cref="CalculatedValues.GroupsHeight"/> from the height before the mode change to the height after it.
    /// </summary>
    private void StartCompactHeightAnimation(int startHeight, int endHeight)
    {
        if (startHeight == endHeight)
        {
            StopCompactHeightAnimation();
            return;
        }

        _compactAnimationStartHeight = startHeight;
        _compactAnimationEndHeight = endHeight;
        _compactAnimationStarted = Environment.TickCount;
        CalculatedValues.AnimatedGroupsHeight = startHeight;

        if (_compactAnimationTimer == null)
        {
            _compactAnimationTimer = new System.Windows.Forms.Timer
            {
                Interval = COMPACT_ANIMATION_INTERVAL_MS
            };
            _compactAnimationTimer.Tick += OnCompactAnimationTick;
        }

        _compactAnimationTimer.Start();
    }

    private void OnCompactAnimationTick(object? sender, EventArgs e)
    {
        if (IsDisposed)
        {
            StopCompactHeightAnimation();
            return;
        }

        int elapsed = unchecked(Environment.TickCount - _compactAnimationStarted);
        if (elapsed >= COMPACT_ANIMATION_DURATION_MS)
        {
            StopCompactHeightAnimation();
            PerformNeedPaint(true);
            return;
        }

        float t = elapsed / (float)COMPACT_ANIMATION_DURATION_MS;
        float eased = 1f - ((1f - t) * (1f - t) * (1f - t));
        int height = _compactAnimationStartHeight + (int)Math.Round((_compactAnimationEndHeight - _compactAnimationStartHeight) * eased);
        CalculatedValues.AnimatedGroupsHeight = height;
        PerformNeedPaint(true);
    }

    private void StopCompactHeightAnimation()
    {
        if (_compactAnimationTimer != null)
        {
            _compactAnimationTimer.Stop();
        }

        if (CalculatedValues != null)
        {
            CalculatedValues.AnimatedGroupsHeight = null;
        }
    }

    private void OnAutoDismissTimerTick(object? sender, EventArgs e)
    {
        if (_autoDismissTimer != null)
        {
            _autoDismissTimer.Stop();
            _autoDismissTimer.Dispose();
            _autoDismissTimer = null;
        }

        _notificationBarData.Visible = false;
    }

    #endregion

        #region Private
    private void CheckForAltUp()
    {
        if (_altDown)
        {
            if ((ModifierKeys & Keys.Alt) != Keys.Alt)
            {
                _altDown = false;
                _altUpCount++;
            }
        }
    }

    private void CheckForAltDown()
    {
        if (!_altDown)
        {
            if ((ModifierKeys & Keys.Alt) == Keys.Alt)
            {
                _altDown = true;
            }
        }
    }

    private bool IsAppThemed
    {
        get
        {
            // If an exception was thrown last time, then always false
            if (_uxthemeNotAvailable)
            {
                return false;
            }
            else
            {
                try
                {
                    // Not all operating systems have Uxtheme.dll for these calls
                    return PI.IsAppThemed() && PI.IsThemeActive();
                }
                catch (Exception exc)
                {
                    Debug.WriteLine(exc);

                    // Is platform invoke not available, then definitely not themed
                    _uxthemeNotAvailable = true;
                    return false;
                }
            }
        }
    }

    private bool TabIsContextValid(KryptonRibbonTab tab)
    {
        // If the tab is not part of a context, then it is context valid or if 
        // in design mode then all tabs are valid as the context is ignored
        if (string.IsNullOrEmpty(tab.ContextName) || InDesignHelperMode)
        {
            return true;
        }
        else
        {
            // If there is a selected context to test against...
            if (!string.IsNullOrEmpty(SelectedContext))
            {
                // Get list of all valid contexts
                var contexts = SelectedContext?.Split(',');

                // If the tab context name is one of the selected contexts, then fine
                foreach (var context in contexts!)
                {
                    if (context == tab.ContextName)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }

    private void ValidateSelectedTab()
    {
        KryptonRibbonTab? newSelection = null;

        // If not minimized...
        if (!RealMinimizedMode)
        {
            if ((SelectedTab == null) ||                            // If there is no selection...
                (!SelectedTab.Visible && !InDesignHelperMode) ||    // Or the selection is no longer visible
                !RibbonTabs.Contains(SelectedTab) ||                // Or the selection is not part of our tab collection...
                !TabIsContextValid(SelectedTab))                    // Or the selection is not part of the context...
            {
                // Search for a non-context tab to select
                foreach (KryptonRibbonTab tab in RibbonTabs)
                {
                    if (string.IsNullOrEmpty(tab.ContextName))
                    {
                        // Only interested in visible tabs 
                        if (tab.Visible)
                        {
                            // Make it the new selection
                            newSelection = tab;
                            break;
                        }
                    }
                }

                // Still nothing found?
                if (newSelection == null)
                {
                    // Search for a context tab
                    foreach (KryptonRibbonTab tab in RibbonTabs)
                    {
                        if (!string.IsNullOrEmpty(tab.ContextName))
                        {
                            // Only interested in visible tabs that are part of the context selection
                            if (tab.Visible && TabIsContextValid(tab))
                            {
                                // Make it the new selection
                                newSelection = tab;
                                break;
                            }
                        }
                    }
                }
            }
            else
            {
                // Current tab selection is valid, continue to use it
                newSelection = SelectedTab;
            }
        }

        // Newly calculated tab different to current selection?
        if (SelectedTab != newSelection)
        {
            _selectedTab = newSelection;
            OnSelectedTabChanged(EventArgs.Empty);
            PerformNeedPaint(true);
        }
    }

    private bool SelectNonRibbonControl(bool forward)
    {
        // Find the control in our hierarchy that has the focus
        Control? focus = CommonHelper.GetControlWithFocus(this);

        // If nothing has the focus then we cannot perform processing
        if (focus != null)
        {
            // Get the owning form because we want to search all controls in the
            // form hierarchy and not just the controls in our own hierarchy
            Control? form = focus.FindForm();

            // If we cannot find an owning form
            if (form == null)
            {
                // Walk up the parent chain until we reach the top
                form = focus;
                while (form.Parent != null)
                {
                    form = form.Parent;
                }
            }

            // Start searching from the current focus control
            Control? next = focus;

            // Have we wrapped around the end yet?
            var wrapped = false;

            do
            {
                // Find the next control in sequence
                next = form.GetNextControl(next!, forward);

                // If no more controls found, then finished
                if (next == null)
                {
                    // If already wrapped around end of list then must be finished
                    if (wrapped)
                    {
                        return false;
                    }

                    // Keep going from the start
                    wrapped = true;
                }
                else
                {
                    // We never give focus to ourself
                    if ((next != this) && !Contains(next))
                    {
                        // If the next control is allowed to become selected 
                        // and allowed to be selected because of a tab action
                        if (next is { CanSelect: true, TabStop: true })
                        {
                            // Is the next control a container control?
                            if (next is ContainerControl)
                            {
                                // If the source control of the next/previous is inside the container
                                // then we do not want to stop at the container itself as that would 
                                // just put the focus straight back into the container. So keep going.
                                if (!next.Contains(focus))
                                {
                                    // We need to call the protected select method in order to have 
                                    // it perform an internal select of the first/last ordered item
                                    _containerSelect.Invoke(next, [true, forward]);
                                    return true;
                                }
                            }
                            else
                            {
                                // Select the actual control
                                next.Select();
                                return true;
                            }
                        }
                    }
                }
            }
            while (next != focus);
        }

        // We cannot select the next page control
        return false;
    }

    private void OnRibbonContextsClearing(object? sender, EventArgs e)
    {
        // Unhook from all the context instances
        foreach (KryptonRibbonContext context in RibbonContexts)
        {
            context.PropertyChanged -= OnContextPropertyChanged;
        }
    }

    private void OnRibbonContextsCleared(object? sender, EventArgs e)
    {
        // Layout now the collection has been cleared down
        CaptionArea?.UpdateVisible();
        PerformNeedPaint(true);
    }

    private void OnRibbonContextsInserted(object sender, TypedCollectionEventArgs<KryptonRibbonContext> e)
    {
        // Hook into property changes for the context
        e.Item!.PropertyChanged += OnContextPropertyChanged;
        CaptionArea!.UpdateVisible();
        PerformNeedPaint(true);
    }

    private void OnRibbonContextsRemoved(object sender, TypedCollectionEventArgs<KryptonRibbonContext> e)
    {
        // Remove context instance hook
        e.Item!.PropertyChanged -= OnContextPropertyChanged;
        CaptionArea!.UpdateVisible();
        PerformNeedPaint(true);
    }

    private void OnContextPropertyChanged(object? sender, PropertyChangedEventArgs e) =>
        // Layout to show the context change
        PerformNeedPaint(true);

    private void OnRibbonTabsClearing(object? sender, EventArgs e)
    {
        // Remove all the back references
        foreach (KryptonRibbonTab tab in RibbonTabs)
        {
            // Unhook from tab property change event
            tab.PropertyChanged -= OnTabPropertyChanged;

            // Remove back reference
            tab.Ribbon = null;
        }
    }

    private void OnRibbonTabsCleared(object? sender, EventArgs e)
    {
        // Do not remember a tab this is now removed
        _minSelectedTab = null;

        // Update selection to match ribbon settings
        ValidateSelectedTab();

        // Display not updated until a layout occurs
        PerformNeedPaint(true);
    }

    private void OnRibbonTabsInserted(object sender, TypedCollectionEventArgs<KryptonRibbonTab> e)
    {
        // Setup the back reference from tab to ribbon control
        e.Item!.Ribbon = this;

        // Need to monitor tab in case its properties change
        e.Item.PropertyChanged += OnTabPropertyChanged;

        // Update selection to match ribbon settings
        ValidateSelectedTab();

        // Display not updated until a layout occurs
        PerformNeedPaint(true);
    }

    private void OnRibbonTabsRemoved(object sender, TypedCollectionEventArgs<KryptonRibbonTab> e)
    {
        // Unhook from tab property change event
        e.Item!.PropertyChanged -= OnTabPropertyChanged;

        // Remove the back-reference
        e.Item.Ribbon = null;

        // Do not remember a tab this is now removed
        if (_minSelectedTab == e.Item)
        {
            _minSelectedTab = null;
        }

        // Update selection to match ribbon settings
        ValidateSelectedTab();

        // Display not updated until a layout occurs
        PerformNeedPaint(true);
    }

    private void OnTabPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(Visible):
                // Update selection to match ribbon settings
                ValidateSelectedTab();

                // Display not updated until a layout occurs
                PerformNeedPaint(true);
                break;
        }
    }

    private void OnRibbonQATButtonsClearing(object? sender, EventArgs e)
    {
        // Stop tracking changes in button properties
        foreach (var component in QATButtons.OfType<IQuickAccessToolbarButton>())
        {
            component.PropertyChanged -= OnQATButtonPropertyChanged;
        }
    }

    private void OnRibbonQATButtonsCleared(object? sender, EventArgs e)
    {
        // Display not updated until a layout occurs
        PerformNeedPaint(true);

        // Inform the caption area it might need to repaint the integrated QAT
        CaptionArea?.QATButtonsChanged();
    }

    private void OnRibbonQATButtonsInserted(object sender, TypedCollectionEventArgs<Component> e)
    {
        Debug.Assert(e.Item is IQuickAccessToolbarButton);

        // Setup the back reference from tab to ribbon control
        if (e.Item is IQuickAccessToolbarButton qatButton)
        {
            qatButton.SetRibbon(this);
            // Track changes in button properties
            qatButton.PropertyChanged += OnQATButtonPropertyChanged;
        }

        // Display not updated until a layout occurs
        PerformNeedPaint(true);

        // Inform the caption area it might need to repaint the integrated QAT
        CaptionArea?.QATButtonsChanged();
    }

    private void OnRibbonQATButtonsRemoved(object sender, TypedCollectionEventArgs<Component> e)
    {
        Debug.Assert(e.Item is IQuickAccessToolbarButton);

        // Stop tracking changes in button properties
        if (e.Item is IQuickAccessToolbarButton qatButton)
        {
            qatButton.PropertyChanged -= OnQATButtonPropertyChanged;

            // Remove the back-reference
            qatButton.SetRibbon(null);
        }

        // Display not updated until a layout occurs
        PerformNeedPaint(true);

        // Inform the caption area it might need to repaint the integrated QAT
        CaptionArea?.QATButtonsChanged();
    }

    private void OnNeedPaintMinimizedGroups(object? sender, NeedLayoutEventArgs e)
    {
        // When in minimized mode...
        if (RealMinimizedMode)
        {
            // And we have a popup showing...
            // Then pass the paint request to the popup control
            _minimizedPopup?.PerformNeedPaint(e.NeedLayout);
        }
        else
        {
            // Not minimized, so paint ourself as normal
            OnNeedPaint(this, e);
        }
    }

    private void OnQATButtonPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        // Changing button property requires a layout effect change
        PerformNeedPaint(true);

        // If the buttons are integrated into caption area then needs laying out as well
        CaptionArea?.QATButtonsChanged();
    }

    private void OnInvertQATLocation(object? sender, EventArgs e)
    {
        // Remove any popups, the customize context menu can appear because
        // the use selected the QAT overflow button causing a popup to show
        VisualPopupManager.Singleton.EndAllTracking();

        // End any keyboard mode
        KillKeyboardMode();

        QATLocation = QATLocation == QATLocation.Above ? QATLocation.Below : QATLocation.Above;
    }

    private void OnInvertMinimizeMode(object? sender, EventArgs e)
    {
        // Remove any popups, the customize context menu can appear because
        // the use selected the QAT overflow button causing a popup to show
        VisualPopupManager.Singleton.EndAllTracking();

        // End any keyboard mode
        KillKeyboardMode();

        MinimizedMode = !MinimizedMode;
    }

    private void ShowMinimizedPopup()
    {
        // Need to recalculate anything relying on the palette
        DirtyPaletteCounter++;

        // Create a popup control with the minimized panel as the view
        var popupManager = new ViewRibbonMinimizedManager(this, GroupsArea.ViewGroups,
            _drawMinimizedPanel, true, _needPaintGroups);
        _minimizedPopup = new VisualPopupMinimized(this, popupManager, CaptionArea!, Renderer);
        _minimizedPopup.Disposed += OnMinimizedPopupDisposed;
        popupManager.Attach(_minimizedPopup, _drawMinimizedPanel);

        // Show the groups area as a popup!
        _minimizedPopup.Show(TabsArea!, _drawMinimizedPanel);
    }

    private void UpdateMinimizedPopup() =>
        // Update the screen location of popup to reflect a change in selected tab
        _minimizedPopup?.Show(TabsArea!, _drawMinimizedPanel);

    private void OnMinimizedPopupDisposed(object? sender, EventArgs e)
    {
        // We no longer have a popup showing
        _minimizedPopup = null;

        // Enforce tab selection rules now that the popup is no longer present
        ValidateSelectedTab();

        // Repaint to show changes
        PerformNeedPaint(true);
    }

    private void OnQATCustomizeClick(object? sender, EventArgs e)
    {
        // Remove any popups, the customize context menu can appear because
        // the use selected the QAT overflow button causing a popup to show
        VisualPopupManager.Singleton.EndAllTracking();

        // End any keyboard mode
        KillKeyboardMode();

        // Cast to correct type
        var menuItem =sender as KryptonContextMenuItem ?? ThrowHelper.ThrowArgumentNullException(sender as KryptonContextMenuItem, nameof(sender));

        // Find index of the item to toggle
        var index = (int)(menuItem.Tag ?? -1);

        // Double check the index is still valid
        if ((index >= 0) && (index < QATButtons.Count) &&
            QATButtons[index] is IQuickAccessToolbarButton qatButton)
        {
            // Invert the visible state
            qatButton.SetVisible(!qatButton.GetVisible());

            // Need a layout to see the change
            CaptionArea?.UpdateQAT();
            PerformNeedPaint(true);
        }
    }

    private void ResetCachedKryptonContextMenu()
    {
        // First time around we need to create the strip
        if (_kcm == null)
        {
            _kcm = new KryptonContextMenu();
            _kcm.Closed += OnKryptonContextMenuClosed;
        }

        // Remove any existing items
        _kcm.Items.Clear();
    }

    private void OnKryptonContextMenuClosed(object? sender, EventArgs e)
    {
        // Fire any associated finish delegate
        if (_kcmFinishDelegate != null)
        {
            _kcmFinishDelegate(this, e);
            _kcmFinishDelegate = null;
        }
    }
    #endregion
}

