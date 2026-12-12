#region BSD License
/*
 *
 * Original BSD 3-Clause License (https://github.com/ComponentFactory/Krypton/blob/master/LICENSE)
 *  © Component Factory Pty Ltd, 2006 - 2016, (Version 4.5.0.0) All rights reserved.
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2017 - 2026. All rights reserved.
 *
 */
#endregion

// ReSharper disable InconsistentNaming

using SolidBrush = System.Drawing.SolidBrush;
using Timer = System.Windows.Forms.Timer;

namespace Krypton.Toolkit;

/// <summary>
/// Draws the window chrome using a Krypton palette.
/// </summary>
[ToolboxItem(false)]
[ToolboxBitmap(typeof(KryptonForm), "ToolboxBitmaps.KryptonForm.bmp")]
[Description(@"Draws the window chrome using a Krypton palette.")]
public class KryptonForm : VisualForm,
	IContentValues
{
	#region Type Definitions

	internal class FormPaletteRedirect : PaletteRedirect
	{
		// Same FormMain radius as Office 2007 and Office 2010.
		private const float Office2024FormCornerRounding = 5f;

		private readonly KryptonForm _kryptonForm;

		public FormPaletteRedirect(PaletteBase palette, KryptonForm kryptonForm)
			: base(palette)
		{
			_kryptonForm = kryptonForm;
		}

		/// <summary>
		/// Office 2024 window chrome uses the Office 2007/2010 corner radius.
		/// Microsoft 365 stays square. A palette that already defines a radius is left alone.
		/// </summary>
		public override float GetBorderRounding(PaletteBorderStyle style, PaletteState state)
		{
			float rounding = base.GetBorderRounding(style, state);
			return rounding == 0f && IsOffice2024FormBorder(style)
				? Office2024FormCornerRounding
				: rounding;
		}

		/// <inheritdoc />
		public override PaletteCornerRounding GetBorderCornerRounding(PaletteBorderStyle style, PaletteState state)
		{
			PaletteCornerRounding corners = base.GetBorderCornerRounding(style, state);
			return IsOffice2024FormBorder(style)
				   && corners.TopLeft == 0f
				   && corners.TopRight == 0f
				   && corners.BottomRight == 0f
				   && corners.BottomLeft == 0f
				? PaletteCornerRounding.Uniform(Office2024FormCornerRounding)
				: corners;
		}

		private bool IsOffice2024FormBorder(PaletteBorderStyle style) =>
			style is PaletteBorderStyle.FormMain
				or PaletteBorderStyle.FormCustom1
				or PaletteBorderStyle.FormCustom2
				or PaletteBorderStyle.FormCustom3
			&& (Target?.GetRibbonShape() == PaletteRibbonShape.Office2024);

		public override PaletteRelativeAlign GetContentShortTextH(PaletteContentStyle style, PaletteState state)
		{
			if (style is PaletteContentStyle.HeaderForm
				or PaletteContentStyle.HeaderPrimary
				or PaletteContentStyle.HeaderDockInactive
				or PaletteContentStyle.HeaderDockActive
				or PaletteContentStyle.HeaderSecondary
				or PaletteContentStyle.HeaderCustom1
				or PaletteContentStyle.HeaderCustom2
				or PaletteContentStyle.HeaderCustom3)
			{
				// Palette Near/Far is logical. RenderStandard.RightToLeftIndex maps them to
				// physical cells, so do not invert here (that put the icon on the leading edge).
				return _kryptonForm._formTitleAlign != PaletteRelativeAlign.Inherit
					? _kryptonForm._formTitleAlign
					: base.GetContentShortTextH(style, state);
			}

			return base.GetContentShortTextH(style, state);
		}

		/// <inheritdoc/>
		public override Padding GetBorderContentPadding(KryptonForm? owningForm, PaletteContentStyle style, PaletteState state)
		{
			Padding padding = base.GetBorderContentPadding(owningForm, style, state);
			return style == PaletteContentStyle.HeaderForm
				? CommonHelper.GetFormHeaderContentPadding(_kryptonForm, padding)
				: padding;
		}

		/// <inheritdoc/>
		public override int GetContentAdjacentGap(PaletteContentStyle style, PaletteState state)
		{
			int gap = base.GetContentAdjacentGap(style, state);
			if (style != PaletteContentStyle.HeaderForm
				|| !_kryptonForm.UsesRtlFormButtonLayout()
				|| gap < 0)
			{
				return gap;
			}

			return Math.Max(gap, 4);
		}

		/// <inheritdoc/>
		/// <remarks>
		/// <para>
		/// Form window button placement is resolved in two stages:
		/// </para>
		/// <list type="number">
		/// <item>
		/// <description>
		/// <b>Palette edge</b> (<see cref="PaletteRelativeEdgeAlign"/> Near/Far) — which side of the
		/// caption docker the buttons belong on. Office/Microsoft palettes declare Far; macOS palettes
		/// declare Near for traffic-light glyphs.
		/// </description>
		/// </item>
		/// <item>
		/// <description>
		/// <b>View dock</b> — <see cref="ButtonSpecManagerBase"/> maps that edge to
		/// <see cref="ViewDockStyle"/> Left/Right. <see cref="ViewDrawDocker.CalculateDock"/> then
		/// flips Left/Right when RTL layout is active. Non-client chrome is painted in physical
		/// coordinates (issue #2103), so Far-edge (Windows) buttons rely on that flip to land on
		/// the physical left. Native Near-edge (traffic light) buttons would be flipped to the
		/// physical right; this redirector maps Near → Far in RTL so they stay on the left.
		/// </description>
		/// </item>
		/// </list>
		/// <para>
		/// Collection order (<see cref="SyncFormFixedButtonSpecOrder"/>) is separate from edge placement:
		/// the same [min, max, close] collection yields Min → Max → Close in LTR (right side) and
		/// Close → Max → Min in RTL (left side) because the docker inserts each spec before the caption
		/// spacer and lays out mirrored edges differently.
		/// </para>
		/// </remarks>
		public override PaletteRelativeEdgeAlign GetButtonSpecEdge(PaletteButtonSpecStyle style)
		{
			var edge = _kryptonForm._formTrafficLightEdge != PaletteRelativeEdgeAlign.Inherit && IsFormWindowButtonSpecStyle(style)
				? _kryptonForm._formTrafficLightEdge
				: base.GetButtonSpecEdge(style);

			if (!IsFormWindowButtonSpecStyle(style)
				|| !_kryptonForm.UsesRtlFormButtonLayout())
			{
				return edge;
			}

			// CalculateDock flips Left/Right. Near (traffic lights) would land on the physical
			// right; map Near→Far so they dock Right then flip back to the physical left.
			return edge == PaletteRelativeEdgeAlign.Near
				? PaletteRelativeEdgeAlign.Far
				: edge;
		}
	}

	/// <summary>
	/// Collection for managing ButtonSpecAny instances.
	/// </summary>
	public class FormButtonSpecCollection : ButtonSpecCollection<ButtonSpecAny>
	{
		#region Identity
		/// <summary>
		/// Initialize a new instance of the FormButtonSpecCollection class.
		/// </summary>
		/// <param name="owner">Reference to owning object.</param>
		public FormButtonSpecCollection(KryptonForm owner)
			: base(owner)
		{
		}
		#endregion
	}

	/// <summary>
	/// Collection for managing NavigatorButtonSpec instances.
	/// </summary>
	public class FormFixedButtonSpecCollection : ButtonSpecCollection<ButtonSpecFormFixed>
	{
		#region Identity
		/// <summary>
		/// Initialize a new instance of the FormFixedButtonSpecCollection class.
		/// </summary>
		/// <param name="owner">Reference to owning object.</param>
		public FormFixedButtonSpecCollection(KryptonForm owner)
			: base(owner)
		{
		}
		#endregion
	}

	#endregion

	#region Static Fields
	private static readonly Size CAPTION_ICON_SIZE = new Size(16, 16);
	private static readonly Padding DefaultCaptionIconPadding = new Padding(2);

	private const int HT_CORNER = 8;

	// Drop shadow
	private const int CS_DROPSHADOW = 0x00020000;

	private const int CP_NOCLOSE_BUTTON = 0x200;
	#endregion

	#region Instance Fields

	private readonly ButtonSpecManagerDraw _buttonManager;
	private readonly FormFixedButtonSpecCollection _buttonSpecsFixed;
	private VisualPopupToolTip? _visualPopupToolTip;
	private readonly ViewDrawForm _drawDocker;
	private readonly InputPulsingBorderViewIntegration _pulsingBorder;
	private readonly PaletteDoubleTripleAdapter _formPaletteTriple;
	private readonly ViewDrawDocker _drawHeading;
	private readonly ViewDrawContent _drawContent;
	private readonly ViewDecoratorFixedSize _headingFixedSize;
	private readonly ViewLayoutNull _layoutNull;
	private HeaderStyle _headerStyle;
	private PaletteRelativeAlign _formTitleAlign;
	private PaletteRelativeEdgeAlign _formTrafficLightEdge;
	private Padding _captionIconPadding;
	private HeaderStyle _headerStylePrev;
	private FormWindowState _regionWindowState;
	private FormWindowState _lastWindowState;
	private string? _textExtra;
	private string _oldText;
	private static bool _isInAdministratorMode;
	private static bool _isInAdministratorModeKnown;
	private bool _allowFormChrome;
	private bool _allowStatusStripMerge;
	private bool _recreateButtons;
	private bool _firstCheckView;
	private bool _lastNotNormal;
	private bool _useDropShadow;
	private StatusStrip? _statusStrip;
	private bool _mdiTransferred;
	private Bitmap? _cacheBitmap;
	// Reused across paints so the non-glass background fill does not allocate a brush every WM_PAINT (issue #3851).
	private SolidBrush? _cacheBackBrush;
	private Icon? _cacheIcon;
	private Control? _activeControl;
	private KryptonFormTitleStyle _titleStyle;
	private InheritBool _internalPanelState;
	private PaletteBackStyle? _panelStyle;
	private PaletteBackStyle? _mdiPanelStyle;
	private int _foundRibbonOffset = -1;
	private readonly KryptonPanel _internalKryptonPanel;
	private WindowBackdropType _backdrop;
	private WindowTitleBarTheme _titleBarTheme;
	private bool _extendBackdropIntoCaption;
	private bool _suppressClientBackdropFill;
	private bool _applyingComposition;
	private bool _clientDrawCaptured;
	private InheritBool _clientDrawBeforeBackdrop;
	// Compensate for Windows 11 outer accent border by shrinking the window region slightly
	private Rectangle _lastGripClientRect = Rectangle.Empty;
	private Timer? _clickTimer;
	// Issue #2922: Workaround for borderless form briefly showing system title bar on startup
	private bool _borderlessFormFirstShowPending;
	private double _borderlessTargetOpacity = 1.0;
	private int _mdiClientRedrawSuspendCount;
	private MdiClient? _hookedMdiClient;
	private KryptonSystemMenu? _kryptonSystemMenu;
	// SystemMenu context menu components
	private KryptonContextMenu _systemMenuContextMenu;

	// Titlebar
	private KryptonFormTitleBar? _titleBar;
	private ViewDrawDocker? _titleBarDocker;
	private ButtonSpecManagerDraw? _titleBarButtonManager;
	private ButtonSpecManagerDraw? _titleBarMenuStripButtonManager;
	private KryptonMenuBar? _menuBar;

	// Snap layouts (#4579). Toolkit mode replaces the shell hover menu; System keeps HTMAXBUTTON.
	private KryptonSnapLayoutMode _snapLayouts = KryptonSnapLayoutMode.Inherit;
	private Timer? _snapLayoutHoverTimer;
	private Timer? _snapLayoutDismissTimer;
	private VisualSnapLayoutPopup? _snapLayoutPopup;
	private VisualSnapLayoutAssistPopup? _snapAssistPopup;
	private KryptonSnapLayoutZone[]? _assistCardZones;
	private readonly List<int> _assistRemainingZones = new List<int>();
	private Rectangle _assistWorkArea;
	private bool _toolkitSnapActive;
	private bool _applyingToolkitSnap;
	private Rectangle _preSnapBounds;
	private Rectangle _snappedBounds;
	private const int SnapLayoutHoverDelayMs = 400;
	private const int SnapLayoutDismissDelayMs = 250;

	#endregion

	#region Window composition

	/// <summary>
	/// Gets or sets the window composition material.
	/// <see cref="WindowBackdropType.None"/> leaves the palette background in place.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Window composition material. None keeps the palette background. Mica and Desktop Acrylic require Windows 11 22H2 or later.")]
	[DefaultValue(WindowBackdropType.None)]
	public WindowBackdropType Backdrop
	{
		get => _backdrop;
		set
		{
			if (_backdrop == value)
			{
				return;
			}

			_backdrop = value;
			SyncAcrylicEnabledFromBackdrop();
			ApplyWindowComposition();
		}
	}

	/// <summary>
	/// Gets a value indicating whether <see cref="Backdrop"/> can be provided on this operating system.
	/// <see cref="WindowBackdropType.None"/> is always supported.
	/// </summary>
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public bool IsBackdropSupported =>
		WindowCompositionPolicy.Select(WindowCompositionEnvironment.Current, _backdrop).IsSupported;

	/// <summary>
	/// Gets a value indicating whether the native call for <see cref="Backdrop"/> was accepted.
	/// A <see langword="true"/> result does not prove the material is visible.
	/// </summary>
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public bool IsBackdropApplied => KryptonWindowComposition.IsApplied(this);

	/// <summary>
	/// Gets the latest composition result, including the backend, fallback, and native code.
	/// </summary>
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public WindowCompositionDiagnostics CompositionDiagnostics => KryptonWindowComposition.GetDiagnostics(this);

	/// <summary>
	/// Gets or sets a value indicating whether custom chrome should leave the caption band unpainted
	/// while a backdrop is applied. The default keeps the opaque Krypton caption.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"When true and a backdrop is applied, the caption band is not covered by the opaque chrome blit.")]
	[DefaultValue(false)]
	public bool ExtendBackdropIntoCaption
	{
		get => _extendBackdropIntoCaption;
		set
		{
			if (_extendBackdropIntoCaption == value)
			{
				return;
			}

			_extendBackdropIntoCaption = value;
			ApplyWindowComposition();
			PerformNeedPaint(false);
		}
	}

	/// <summary>
	/// Gets or sets the immersive title-bar request. This is not changed just because a backdrop is enabled.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Immersive title-bar light or dark request. Unchanged leaves the system attribute alone.")]
	[DefaultValue(WindowTitleBarTheme.Unchanged)]
	public WindowTitleBarTheme TitleBarTheme
	{
		get => _titleBarTheme;
		set
		{
			if (_titleBarTheme == value)
			{
				return;
			}

			_titleBarTheme = value;
			ApplyWindowComposition();
		}
	}

	private bool ShouldSerializeBackdrop() => _backdrop != WindowBackdropType.None;

	private void ResetBackdrop() => Backdrop = WindowBackdropType.None;

	private bool ShouldSerializeExtendBackdropIntoCaption() => _extendBackdropIntoCaption;

	private void ResetExtendBackdropIntoCaption() => ExtendBackdropIntoCaption = false;

	private bool ShouldSerializeTitleBarTheme() => _titleBarTheme != WindowTitleBarTheme.Unchanged;

	private void ResetTitleBarTheme() => TitleBarTheme = WindowTitleBarTheme.Unchanged;

	#endregion

	#region Identity

	/// <summary>
	/// Initialize a new instance of the KryptonForm class.
	/// </summary>
	public KryptonForm()
	{
		// Default properties
		_headerStyle = HeaderStyle.Form;
		_formTitleAlign = PaletteRelativeAlign.Near;
		_formTrafficLightEdge = PaletteRelativeEdgeAlign.Inherit;
		_captionIconPadding = DefaultCaptionIconPadding;
		_headerStylePrev = _headerStyle;
		AllowButtonSpecToolTips = false;
		_allowFormChrome = true;
		_allowStatusStripMerge = true;
		AllowIconDisplay = true;
		_regionWindowState = FormWindowState.Normal;
		_recreateButtons = true;
		_firstCheckView = true;
		_lastNotNormal = false;
		// Yes, we want to be drawn double buffered by default
		base.DoubleBuffered = true;

#if NET10_0_OR_GREATER
		// Fix for issue #2862: .NET 10 introduced FormCornerPreference which causes flicker
		// during resize when using custom chrome. Set to DoNotRound since KryptonForm
		// handles its own border rendering with custom chrome.
		FormCornerPreference = FormCornerPreference.DoNotRound;
#endif

		// Create storage objects
		ButtonSpecs = new FormButtonSpecCollection(this);
		_buttonSpecsFixed = new FormFixedButtonSpecCollection(this);

		// Add the fixed set of window form buttons
		ButtonSpecMin = new ButtonSpecFormWindowMin(this);
		ButtonSpecMax = new ButtonSpecFormWindowMax(this);
		ButtonSpecClose = new ButtonSpecFormWindowClose(this);
		ButtonSpecHelp = new ButtonSpecFormWindowHelp(this);
		SyncFormFixedButtonSpecOrder();

		// Create the palette storage
		StateCommon = new PaletteFormRedirect(Redirector, NeedPaintDelegate, this);
		StateInactive = new PaletteForm(StateCommon, StateCommon.Header, NeedPaintDelegate);
		StateActive = new PaletteForm(StateCommon, StateCommon.Header, NeedPaintDelegate);

		// Create a header to act as the form title bar
		_drawHeading = new ViewDrawDocker(StateActive.Header.Back,
			StateActive.Header.Border,
			StateActive.Header,
			PaletteMetricBool.None,
			PaletteMetricPadding.None,
			VisualOrientation.Top)
		{
			// We need the border drawn before content to allow any injected elements
			// such as the application button for the ribbon to draw over borders.
			ForceBorderFirst = true
		};

		// Content draws the text and icon inside the title bar
		_drawContent = new ViewDrawContent(StateActive.Header.Content, this, VisualOrientation.Top);
		_drawHeading.Add(_drawContent, ViewDockStyle.Fill);

		// Create a decorator so that the heading has a fixed sized and not based on content
		_headingFixedSize = new ViewDecoratorFixedSize(_drawHeading, Size.Empty);

		// Create a null element that takes up all remaining space
		_layoutNull = new ViewLayoutNull();
		// Create the internal panel used for containing content (custom panel draws sizing grip)
		_internalKryptonPanel = new KryptonPanel
		{
			Dock = DockStyle.Fill,
			Location = new Point(0, 0),
			Margin = new Padding(0),
			Name = "InternalKryptonPanel",
			Padding = new Padding(0),
			Size = new Size(100, 100),
			TabStop = false,
		};
		// B2318 - Since the introduction of the InternalPanel overrides for OnControlRemoved and OnControlAdded don't fire correctly.
		_internalKryptonPanel.ControlRemoved += (s, e) => OnControlRemoved(e);
		_internalKryptonPanel.ControlAdded += (s, e) => OnControlAdded(e);

		// Create the root element that contains the title bar and null filler
		_drawDocker = new ViewDrawForm(StateActive.Back, StateActive.Border)
		{
			{ _headingFixedSize, ViewDockStyle.Top },
			{ _layoutNull, ViewDockStyle.Fill }
		};

		_formPaletteTriple = new PaletteDoubleTripleAdapter(GetFormPaletteState);
		_pulsingBorder = new InputPulsingBorderViewIntegration(this, NeedPaintDelegate, () => WindowActive, () => _formPaletteTriple, _drawDocker, () => _drawDocker.State, InputPulsingBorderCategory.Forms);

		// Create button specification collection manager
		_buttonManager = new ButtonSpecManagerDraw(this, Redirector, ButtonSpecs, _buttonSpecsFixed,
			[_drawHeading],
			[StateCommon.Header],
			[PaletteMetricInt.HeaderButtonEdgeInsetForm],
			[PaletteMetricInt.HeaderButtonEdgeInsetFormRight],
			[PaletteMetricInt.HeaderButtonEdgeInsetForm],
			[PaletteMetricPadding.HeaderButtonPaddingForm],
			CreateToolStripRenderer,
			OnNeedPaint);

		// Initialize administrator mode detection
		_ = GetIsInAdministratorMode();

		// Create the manager for handling tooltips
		ToolTipManager = new ToolTipManager(new ToolTipValues(null, GetDpiFactor)); // use default, as each button "could" have different values ??!!??
		ToolTipManager.ShowToolTip += OnShowToolTip;
		ToolTipManager.CancelToolTip += OnCancelToolTip;
		_buttonManager.ToolTipManager = ToolTipManager;

		// Hook into global static events
		KryptonManager.GlobalUseThemeFormChromeBorderWidthChanged += OnGlobalUseThemeFormChromeBorderWidthChanged;
		KryptonManager.GlobalUseKryptonColorsOnFormChanged += OnGlobalUseKryptonColorsOnFormChanged;
		KryptonManager.GlobalPanelStyleChanged += OnGlobalPanelStyleChanged;
		KryptonManager.GlobalMdiPanelStyleChanged += OnGlobalMdiPanelStyleChanged;
		KryptonManager.SnapLayoutValues.ModeChanged += OnSnapLayoutModeChanged;
		KryptonManager.GlobalPaletteChanged += OnGlobalPaletteChanged;
		KryptonManager.GlobalTouchscreenSupportChanged += OnGlobalTouchscreenSupportChanged;
		SystemEvents.UserPreferenceChanged += OnFormClientUserPreferenceChanged;
		AcrylicValues.Changed += OnAcrylicValuesChanged;

		// Sync internal panel style + form/panel BackColor (or SystemColors.Control when disabled).
		ApplyFormClientThemeBackColor();

		// Create the view manager instance
		ViewManager = new ViewManager(this, _pulsingBorder.ViewRoot);

		_titleStyle = KryptonFormTitleStyle.Inherit;

		// Disable 'UseDropShadow' on creation
#pragma warning disable CS0618
		_useDropShadow = false;
#pragma warning restore CS0618
		TransparencyKey = SharedStaticVariables.TRANSPARENCY_KEY_COLOR; // Bug #1749

		// #1979 Temporary fix
		base.PaletteChanged += (s, e) => _internalKryptonPanel.PaletteMode = PaletteMode;
		// END #1979 Temporary fix

		// KryptonSystemMenu
		_systemMenuContextMenu = new();
		SystemMenuValues = new(_systemMenuContextMenu);
		_kryptonSystemMenu = GetSystemMenu();
	}
	#endregion

	#region Private
	private KryptonSystemMenu? GetSystemMenu()
	{
		// Only assign the menu at runtime
		return CommonHelper.DesignMode()
			? null
			: new(this, _drawContent, _systemMenuContextMenu);
	}
	#endregion

	#region Private SizeGrip
	private float GetDpiFactor() => DeviceDpi / 96F;

	/// <summary>
	/// Determines whether the form-level sizing grip should be shown.
	/// Issue: https://github.com/Krypton-Suite/Standard-Toolkit/issues/984
	/// PR: https://github.com/Krypton-Suite/Standard-Toolkit/pull/2436
	/// </summary>
	private bool ShouldShowSizingGrip()
	{
		// Respect SizeGripStyle
		if (SizeGripStyle == SizeGripStyle.Hide)
		{
			return false;
		}

		// Only for sizable borders
		if (FormBorderStyle is not FormBorderStyle.Sizable and not FormBorderStyle.SizableToolWindow)
		{
			return false;
		}

		// Hide when minimized or maximized
		var state = GetWindowState();
		if (state is FormWindowState.Maximized or FormWindowState.Minimized)
		{
			return false;
		}

		// If a StatusStrip is merged and will draw its own sizing grip, skip ours
		if (StatusStripMerging && _statusStrip is { SizingGrip: true, Visible: true })
		{
			return false;
		}

		// Auto/Show both allow it when resizable and not maximized/minimized
		return SizeGripStyle is SizeGripStyle.Auto or SizeGripStyle.Show;
	}

	/// <summary>
	/// Computes the grip rectangle and RTL flag in window coordinates.
	/// </summary>
	private (Rectangle gripRect, bool isRtl) GetGripRectAndRtl()
	{
		var dpi = GetDpiFactor();
		int size = Math.Max(16, (int)Math.Round(16 * dpi));
		bool isRtl = RightToLeftLayout;

		// Use real window metrics instead of ClientSize to avoid stale client values after style toggles
		Padding borders = RealWindowBorders;
		Rectangle windowBounds = RealWindowRectangle;

		int x = isRtl ? borders.Left : Math.Max(borders.Left, windowBounds.Width - borders.Right - size);
		int y = Math.Max(borders.Top, windowBounds.Height - borders.Bottom - size);

		var windowRect = new Rectangle(x, y, size, size);
		return (windowRect, isRtl);
	}

	/// <summary>
	/// Draws the classic sizing grip glyph.
	/// </summary>
	private void DrawSizingGrip(Graphics g, Rectangle gripRect)
	{
		// Try themed bitmap resource first
		if (TryDrawResourceGrip(g, gripRect))
		{
			return;
		}

		// Fallback: draw larger diagonal dots (2x2 px scaled by DPI) with theme-derived, contrast-checked color
		Color dotColor = GetGripDotColor();

		using var dotBrush = new SolidBrush(dotColor);

		int dot = Math.Max(2, (int)Math.Round(2 * GetDpiFactor()));
		int move = Math.Max(dot + 2, (int)Math.Round(4 * GetDpiFactor()));
		int lines = 3;

		if (RightToLeftLayout)
		{
			int y = gripRect.Bottom - (dot * 2);
			for (int i = lines; i >= 1; i--)
			{
				int x = gripRect.Left + 1;
				for (int j = 0; j < i; j++)
				{
					g.FillRectangle(dotBrush, new Rectangle(x, y, dot, dot));
					x += move;
				}
				y -= move;
			}
		}
		else
		{
			int y = gripRect.Bottom - (dot * 2);
			for (int i = lines; i >= 1; i--)
			{
				int x = gripRect.Right - (dot * 2);
				for (int j = 0; j < i; j++)
				{
					g.FillRectangle(dotBrush, new Rectangle(x, y, dot, dot));
					x -= move;
				}
				y -= move;
			}
		}
	}

	private Color GetGripDotColor()
	{
		var palette = GetResolvedPalette() ?? KryptonManager.CurrentGlobalPalette;
		Color back = palette.GetBackColor1(PaletteBackStyle.FormMain, PaletteState.Normal);
		if (back == SharedStaticVariables.EMPTY_COLOR || back.IsEmpty)
		{
			back = BackColor;
		}

		Color candidate = palette.GetBorderColor1(PaletteBorderStyle.FormMain, PaletteState.Normal);
		if (candidate == SharedStaticVariables.EMPTY_COLOR || candidate.IsEmpty)
		{
			candidate = StateActive.Border.Color1;
		}

		if (HasSufficientContrast(candidate, back))
		{
			return candidate;
		}

		// Try a typical text color from the palette which tends to be contrast-safe
		Color text = palette.GetContentShortTextColor1(PaletteContentStyle.LabelNormalPanel, PaletteState.Normal);
		if (!(text == SharedStaticVariables.EMPTY_COLOR || text.IsEmpty) && HasSufficientContrast(text, back))
		{
			return text;
		}

		// Final fallback: black/white based on background luminance
		return Luminance(back) > 0.5f ? Color.White : Color.Black;
	}

	private static float Luminance(Color c) => (0.2126f * c.R + 0.7152f * c.G + 0.0722f * c.B) / 255f;

	private static bool HasSufficientContrast(Color a, Color b)
	{
		// Simple luminance difference heuristic; tuned to be visible over palette backgrounds
		float diff = Math.Abs(Luminance(a) - Luminance(b));
		if (diff >= 0.35f)
		{
			return true;
		}

		// Also consider raw channel distance
		int dr = Math.Abs(a.R - b.R);
		int dg = Math.Abs(a.G - b.G);
		int db = Math.Abs(a.B - b.B);
		return (dr + dg + db) / (3f * 255f) >= 0.35f;
	}

	private bool TryDrawResourceGrip(Graphics g, Rectangle dest)
	{
		// First, ask the palette for a themed sizing grip image (RTL-aware)
		var isRtl = RightToLeftLayout ? RightToLeft.Yes : RightToLeft.No;
		Image? themedGrip = (GetResolvedPalette() ?? KryptonManager.CurrentGlobalPalette).GetSizeGripImage(isRtl);
		if (themedGrip is null)
		{
			return false;
		}

		var dpi = GetDpiFactor();
		int w = (int)Math.Ceiling(themedGrip.Width * dpi);
		int h = (int)Math.Ceiling(themedGrip.Height * dpi);
		using var scaled = CommonHelper.ScaleImageForSizedDisplay(themedGrip, w, h, true);
		if (scaled is null)
		{
			return false;
		}

		int x = RightToLeftLayout ? dest.Left : dest.Right - scaled.Width;
		int y = dest.Bottom - scaled.Height;

		// Apply color-key transparency like legacy resources (top-left pixel)
		Color key = Color.Magenta;
		if (themedGrip is Bitmap { Width: > 0, Height: > 0 } b)
		{
			key = b.GetPixel(0, 0);
		}

		using var ia1 = new System.Drawing.Imaging.ImageAttributes();
		ia1.SetColorKey(key, key);

		g.DrawImage(scaled, new Rectangle(x, y, scaled.Width, scaled.Height),
					0, 0, scaled.Width, scaled.Height, GraphicsUnit.Pixel, ia1);
		return true;
	}
	#endregion

	#region IDispose
	/// <summary>
	/// Releases all resources used by the Control.
	/// </summary>
	/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			DisposeCaptionChromeHosts();

			// Remove ant showing tooltip
			OnCancelToolTip(this, EventArgs.Empty);

			// Remember to pull down the manager instance
			_buttonManager.Destruct();

			// Unhook from the global static events
			KryptonManager.GlobalPaletteChanged -= OnGlobalPaletteChanged;
			KryptonManager.GlobalUseThemeFormChromeBorderWidthChanged -= OnGlobalUseThemeFormChromeBorderWidthChanged;
			KryptonManager.GlobalUseKryptonColorsOnFormChanged -= OnGlobalUseKryptonColorsOnFormChanged;
			KryptonManager.GlobalPanelStyleChanged -= OnGlobalPanelStyleChanged;
			KryptonManager.GlobalMdiPanelStyleChanged -= OnGlobalMdiPanelStyleChanged;
			KryptonManager.SnapLayoutValues.ModeChanged -= OnSnapLayoutModeChanged;
			KryptonManager.GlobalTouchscreenSupportChanged -= OnGlobalTouchscreenSupportChanged;
			SystemEvents.UserPreferenceChanged -= OnFormClientUserPreferenceChanged;
			AcrylicValues.Changed -= OnAcrylicValuesChanged;
			KryptonWindowComposition.Clear(this);
			KryptonSnapGroupRegistry.Unregister(this);
			DismissSnapAssistPopup();

			// #1979 Temporary fix
			base.PaletteChanged -= (s, e) => _internalKryptonPanel.PaletteMode = PaletteMode;
			// END #1979 Temporary fix

			// Clear down the cached bitmap
			if (_cacheBitmap != null)
			{
				_cacheBitmap.Dispose();
				_cacheBitmap = null;
			}

			// Clear down the cached background brush
			if (_cacheBackBrush != null)
			{
				_cacheBackBrush.Dispose();
				_cacheBackBrush = null;
			}

			// Dispose of the system menu, which will in turn release any open handle in the listener
			_kryptonSystemMenu?.Dispose();

			ButtonSpecMin.Dispose();
			ButtonSpecMax.Dispose();
			ButtonSpecClose.Dispose();
			ButtonSpecHelp.Dispose();

			// Detach the title bar fully (unsubscribes events, revokes view element,
			// clears SetOwnerForm, destructs the button manager, and disposes the docker).
			// Using DetachTitleBar keeps this in sync with the property-setter teardown
			// and prevents OnTitleBarButtonSpecChanged firing on a disposed handle.
			if (_titleBar != null)
			{
				DetachTitleBar(_titleBar);
				_titleBar = null;
			}

			// Dispose the click timer
			_clickTimer?.Dispose();
			DismissSnapLayoutPopup();
			_snapLayoutHoverTimer?.Dispose();
			_snapLayoutHoverTimer = null;
			_snapLayoutDismissTimer?.Dispose();
			_snapLayoutDismissTimer = null;

			_pulsingBorder.Dispose();
		}

		base.Dispose(disposing);
	}
	#endregion

	#region Magic Overrides to make the internal Panel work indesigners etc.

	/// <inheritdoc cref="Form" />
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
#if NET8_0_OR_GREATER
		[AllowNull]
		public override Font Font
#else
	public override Font Font
#endif
	{
		get => base.Font;
		set { } //base.Font = value;
	}

	/// <inheritdoc cref="Form" />
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override Color ForeColor
	{
		get => base.ForeColor;
		set { } // base.ForeColor = value;
	}

	/// <inheritdoc cref="Form" />
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override Color BackColor
	{
		get => base.BackColor;
		set { } // base.BackColor = value;
	}

	/// <summary>
	/// Gets and sets the background image.
	/// </summary>
	[KryptonPersist(false)]
	[Category(@"Visuals")]
	[Description(@"Background image.")]
	[DefaultValue(null)]
	[RefreshProperties(RefreshProperties.All)]
	public override Image? BackgroundImage
	{
		get => _internalKryptonPanel.StateCommon.Image;
		set => _internalKryptonPanel.StateCommon.Image = value;
	}

	/// <inheritdoc cref="Form" />
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override ImageLayout BackgroundImageLayout
	{
		get => base.BackgroundImageLayout;
		set => base.BackgroundImageLayout = value;
	}

	/// <summary>
	/// Gets and sets the background image style.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Background image style.")]
	[DefaultValue(PaletteImageStyle.Inherit)]
	[RefreshProperties(RefreshProperties.All)]
	public PaletteImageStyle ImageStyle
	{
		get => _internalKryptonPanel.StateCommon.ImageStyle;
		set => _internalKryptonPanel.StateCommon.ImageStyle = value;
	}

	/// <inheritdoc cref="Form" />
	public new void SuspendLayout()
	{
		if (_internalPanelState == InheritBool.Inherit)
		{
			_internalPanelState = InheritBool.False;
			((ISupportInitialize)(this._internalKryptonPanel)).BeginInit();
			_internalKryptonPanel.SuspendLayout();
		}

		base.SuspendLayout();
	}

	/// <summary>
	///  Gets or sets a value indicating whether the form is a container for multiple document interface
	///  (MDI) child forms.
	/// </summary>
	[Category("Window Style")]
	[DefaultValue(false)]
	[Description(
		"Gets or sets a value indicating whether the form is a container for multiple document interface (MDI) child forms.")]
	public new bool IsMdiContainer
	{
		get => base.IsMdiContainer;
		set
		{
			base.IsMdiContainer = value;
			if (value)
			{
				SetInheritedControlOverride();
				// So this (in the designer) is normally set after all the controls have been added !
				Control.ControlCollection checkForRibbon = _internalKryptonPanel.Controls;
				var controlCount = checkForRibbon.Count;
				for (var i = controlCount - 1; i >= 0; i--)
				{
					//In reverse, because they are removed when added to another control
					base.Controls.Add(checkForRibbon[i]);
				}

				ApplyMdiClientThemeBackColor();
			}
		}
	}

	/// <summary>
	/// If the `KryptonForm` is a base class, then use this to override the internal panel usage
	/// </summary>
	public void SetInheritedControlOverride()
	{
		if (_mdiTransferred)
		{
			return;
		}

		_internalPanelState = InheritBool.True;
		_foundRibbonOffset = 0;
		_mdiTransferred = true;
	}

	/// <inheritdoc cref="Form" />
	public new void ResumeLayout(bool performLayout)
	{
		if (!performLayout
			&& _internalPanelState == InheritBool.False)
		{
			_internalPanelState = InheritBool.True;

			Control.ControlCollection checkForRibbon = _internalKryptonPanel.Controls;
			var controlCount = checkForRibbon.Count;
			for (var i = controlCount - 1; i >= 0; i--)
			{
				//In reverse, because "normally" the ribbon is added last.
				// Have to do a string match as the dll reflection may not be in the project
				if (checkForRibbon[i].GetType().ToString() == @"Krypton.Ribbon.KryptonRibbon")
				{
					_foundRibbonOffset = i;
					break;
				}
			}

			if (_foundRibbonOffset == -1)
			{
				base.Controls.Add(_internalKryptonPanel);
				((ISupportInitialize)(this._internalKryptonPanel)).EndInit();
				_internalKryptonPanel.ResumeLayout(false);
				_internalKryptonPanel.PerformLayout();
			}
			else
			{
				for (var i = controlCount - 1; i >= 0; i--)
				{
					//In reverse, because they are removed when added to another control
					if (i != _foundRibbonOffset)
					{
						base.Controls.Add(checkForRibbon[i]);
					}
				}
				// Adding above removes from the _internalKryptonPanel
				base.Controls.Add(checkForRibbon[0]);
			}
		}

		base.ResumeLayout(performLayout);
	}

	/// <inheritdoc cref="Form" />
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[Description("ControlControlsDescr")]
	public new Control.ControlCollection Controls
	{
		get
		{
			if (_internalKryptonPanel.Controls.Count == 0)
			{
				_internalKryptonPanel.ClientSize = ClientSize;
			}

			// Route to base.Controls when MDI is enabled, or when SetInheritedControlOverride is called
			return (base.IsMdiContainer || _internalPanelState == InheritBool.True)
				? base.Controls
				: _internalKryptonPanel.Controls;
		}
	}

	#endregion

	#region Public (new)
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public SystemMenuValues SystemMenuValues { get; }
	public bool ShouldSerializeSystemMenuValues() => !SystemMenuValues.IsDefault;
	public void ResetSystemMenuValues() => SystemMenuValues.Reset();

	/// <summary>
	/// Toggles display of the minimize button.
	/// </summary>
	[DefaultValue(true)]
	[Category("Window Style")]
	[Description("Toggles display of the minimize button.")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	public new bool MinimizeBox
	{
		get => base.MinimizeBox;

		set
		{
			if (base.MinimizeBox != value)
			{
				base.MinimizeBox = value;
				_buttonManager.PerformNeedPaint(true);
			}
		}
	}

	/// <summary>
	/// Toggles display of the maximize button.
	/// </summary>
	[DefaultValue(true)]
	[Category("Window Style")]
	[Description("Toggles display of the maximize button.")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	public new bool MaximizeBox
	{
		get => base.MaximizeBox;

		set
		{
			if (base.MaximizeBox != value)
			{
				base.MaximizeBox = value;
				_buttonManager.PerformNeedPaint(true);
			}
		}
	}

	/// <summary>
	/// Gets or sets which layout menu the maximize button shows.
	/// </summary>
	/// <remarks>
	/// <para>
	/// <see cref="KryptonSnapLayoutMode.Inherit"/> (the default) uses <see cref="KryptonManager.SnapLayoutValues"/>.<see cref="SnapLayoutValues.Mode"/>.
	/// That global value defaults to <see cref="KryptonSnapLayoutMode.System"/>, which keeps the Windows 11 snap menu.
	/// Set the manager or this property to <see cref="KryptonSnapLayoutMode.Toolkit"/> for the palette menu.
	/// Snap Assist is not offered for toolkit zones. <see cref="KryptonSnapLayoutMode.None"/> is maximize and restore only.
	/// </para>
	/// <para>
	/// The toolkit menu is shown only for a top-level sizable form with <see cref="MaximizeBox"/>, outside design mode.
	/// MDI children keep the shell hit-test. Win+Z stays the shell menu in every mode.
	/// </para>
	/// </remarks>
	[Category(@"Window Style")]
	[Description(@"Layout menu shown when the pointer rests on the maximize button. Inherit follows KryptonManager.SnapLayoutValues.Mode.")]
	[DefaultValue(KryptonSnapLayoutMode.Inherit)]
	public KryptonSnapLayoutMode SnapLayouts
	{
		get => _snapLayouts;

		set
		{
			if (_snapLayouts == value)
			{
				return;
			}

			_snapLayouts = value;
			DismissSnapLayoutPopup();
		}
	}

	/// <summary>
	/// Toggles display of the Close button.
	/// </summary>
	[DefaultValue(true)]
	[Category("Window Style")]
	[Description("Toggles display of the close button.")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	public new bool CloseBox
	{
		get => base.CloseBox;

		set
		{
			if (base.CloseBox != value)
			{
				base.CloseBox = value;
				_buttonManager.PerformNeedPaint(true);
			}
		}
	}

	/// <summary>
	/// Toggles display of the help button.
	/// </summary>
	[DefaultValue(false)]
	[Category("Window Style")]
	[Description("Toggles display of the help button.")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	public new bool HelpButton
	{
		get => base.HelpButton;

		set
		{
			if (base.HelpButton != value)
			{
				base.HelpButton = value;
				_buttonManager.PerformNeedPaint(true);
			}
		}
	}

	/// <summary>
	/// Indicates the appearance and behavior of the border and title bar of the form.
	/// </summary>
	[Category("Appearance")]
	[DefaultValue(FormBorderStyle.Sizable)]
	[Description("Indicates the appearance and behavior of the border and title bar of the form.")]
	public new FormBorderStyle FormBorderStyle
	{
		get => base.FormBorderStyle;

		set
		{
			if (base.FormBorderStyle != value)
			{
				base.FormBorderStyle = value;
				OnFormBorderStyleChanged();
				_buttonManager.PerformNeedPaint(true);
			}
		}
	}

	/// <summary>
	/// Access to the Internal KryptonPanel.
	/// </summary>
	[Browsable(true)]
	[EditorBrowsable(EditorBrowsableState.Always)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public KryptonPanel InternalPanel => _internalKryptonPanel;

	/// <summary>
	/// Gets or sets the extra text associated with the control.
	/// </summary>
	[Category(@"Appearance")]
	[Description(@"The extra text associated with the control.")]
	[DefaultValue("")]
	[AllowNull]
	public string? TextExtra
	{
		get => _textExtra ?? string.Empty;

		set
		{
			_textExtra = value;
			PerformNeedPaint(true);
		}
	}

	/// <summary>
	/// Gets and sets a value indicating if tooltips should be Displayed for button specs.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Should tooltips be Displayed for button specs.")]
	[DefaultValue(false)]
	public bool AllowButtonSpecToolTips { get; set; }

	/// <summary>
	/// Gets or sets a value indicating if custom chrome is allowed.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Should custom chrome be allowed for this KryptonForm instance.")]
	[DefaultValue(true)]
	public new bool UseThemeFormChromeBorderWidth
	{
		get => _allowFormChrome;
		set
		{
			if (_allowFormChrome != value)
			{
				_allowFormChrome = value;
				if (StateCommon!.Border is PaletteFormBorder formBorder)
				{
					formBorder.UseThemeFormChromeBorderWidth = value;
				}

				// Do we want to switch on/off the custom chrome?
				UpdateUseThemeFormChromeBorderWidthDecision();
				RecalcNonClient();
			}
		}
	}

	/// <inheritdoc />
	protected override bool AllowCustomChromeForInstance => UseThemeFormChromeBorderWidth;

	/// <summary>
	/// Gets or sets a value indicating if the form status strip be considered for merging into chrome.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Should the form status strip be considered for merging into chrome.")]
	[DefaultValue(true)]
	public bool AllowStatusStripMerge
	{
		get => _allowStatusStripMerge;
		set
		{
			if (_allowStatusStripMerge != value)
			{
				_allowStatusStripMerge = value;

				_statusStrip?.Invalidate();

				PerformNeedPaint(false);
			}
		}
	}

	/// <summary>
	/// Gets and sets the header style for a main form.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Header style for a main form.")]
	[DefaultValue(HeaderStyle.Form)]
	public HeaderStyle HeaderStyle
	{
		get => _headerStyle;

		set
		{
			if (_headerStyle != value)
			{
				_headerStyle = value;
				PerformNeedPaint(false);
			}
		}
	}

	/// <summary>
	/// Gets and sets the header edge to display the button against.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"The Form Title position, relative to available space")]
	[RefreshProperties(RefreshProperties.All)]
	[DefaultValue(PaletteRelativeAlign.Near)]
	public PaletteRelativeAlign FormTitleAlign
	{
		get => _formTitleAlign;

		set
		{
			if (_formTitleAlign != value)
			{
				_formTitleAlign = value;
				PerformNeedPaint(true);
			}
		}
	}
	private bool ShouldSerializeFormTitleAlign() => _formTitleAlign != PaletteRelativeAlign.Near;
	private void ResetFormTitleAlign() => _formTitleAlign = PaletteRelativeAlign.Near;

	/// <summary>
	/// Gets and sets extra padding around the caption icon, in addition to the window-frame inset.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Values are physical Left, Top, Right, and Bottom. Under
	/// <see cref="Control.RightToLeft"/> + <see cref="Form.RightToLeftLayout"/> the palette's
	/// frame inset is moved onto the icon (right) side first; this padding is then added.
	/// </para>
	/// <para>
	/// Default is <c>2, 2, 2, 2</c>. Set to <see cref="Padding.Empty"/> for only the frame inset.
	/// Per-side header content padding can still be overridden via
	/// <see cref="StateCommon"/> Header.Content.Padding.
	/// </para>
	/// </remarks>
	[Category(@"Visuals")]
	[Description(@"Extra padding around the caption icon, added after the window-frame inset.")]
	[DefaultValue(typeof(Padding), "2, 2, 2, 2")]
	public Padding CaptionIconPadding
	{
		get => _captionIconPadding;

		set
		{
			if (_captionIconPadding != value)
			{
				_captionIconPadding = value;
				PerformNeedPaint(true);
			}
		}
	}

	private bool ShouldSerializeCaptionIconPadding() => _captionIconPadding != DefaultCaptionIconPadding;
	private void ResetCaptionIconPadding() => CaptionIconPadding = DefaultCaptionIconPadding;

	/// <summary>
	/// Gets and sets where form minimize/maximize/close buttons are placed for macOS-style palettes.
	/// </summary>
	/// <remarks>
	/// <see cref="PaletteRelativeEdgeAlign.Inherit"/> uses the palette default (Near / traffic lights for
	/// macOS and OS X Aqua). <see cref="PaletteRelativeEdgeAlign.Far"/> forces a standard Windows
	/// control box on the Far edge (physical right in LTR). When set to Far, the RTL Near→Far remap in
	/// <see cref="KryptonForm.FormPaletteRedirect.GetButtonSpecEdge(PaletteButtonSpecStyle)"/> is not applied
	/// (Far is left unchanged so <see cref="ViewDrawDocker.CalculateDock"/> can move the control box
	/// to the physical left). <see cref="PaletteRelativeEdgeAlign.Near"/> forces traffic-light placement on the
	/// Near edge regardless of palette; that Near value is remapped to Far under RTL so the lights stay left.
	/// </remarks>
	[Category(@"Visuals")]
	[Description(@"Placement of form traffic-light buttons. Inherit uses the palette; Far places them on the right like a standard Windows application.")]
	[RefreshProperties(RefreshProperties.All)]
	[DefaultValue(PaletteRelativeEdgeAlign.Inherit)]
	public PaletteRelativeEdgeAlign FormTrafficLightEdge
	{
		get => _formTrafficLightEdge;

		set
		{
			if (_formTrafficLightEdge != value)
			{
				_formTrafficLightEdge = value;
				ApplyLeftTrafficLightFormChromeIfNeeded();
				PerformNeedPaint(true);
			}
		}
	}
	private bool ShouldSerializeFormTrafficLightEdge() => _formTrafficLightEdge != PaletteRelativeEdgeAlign.Inherit;
	private void ResetFormTrafficLightEdge() => _formTrafficLightEdge = PaletteRelativeEdgeAlign.Inherit;


	/// <summary>
	/// Gets and sets the chrome group border style.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Chrome group border style.")]
	[DefaultValue(PaletteBorderStyle.FormMain)]
	public PaletteBorderStyle GroupBorderStyle
	{
		get => StateCommon!.BorderStyle;

		set
		{
			if (StateCommon!.BorderStyle != value)
			{
				StateCommon.BorderStyle = value;
				PerformNeedPaint(false);
			}
		}
	}

	/// <summary>
	/// Gets and sets the chrome group background style.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Chrome group background style.")]
	[DefaultValue(PaletteBackStyle.FormMain)]
	public PaletteBackStyle GroupBackStyle
	{
		get => StateCommon!.BackStyle;

		set
		{
			if (StateCommon!.BackStyle != value)
			{
				StateCommon.BackStyle = value;
				PerformNeedPaint(false);
			}
		}
	}

	/// <summary>
	/// Gets and sets the client panel background style.
	/// </summary>
	/// <remarks>
	/// Defaults to <see cref="KryptonManager.PanelStyle"/> until a local value is set.
	/// Reset clears the local override so the form inherits the manager value again.
	/// When <see cref="KryptonManager.UseKryptonColorsOnForm"/> is enabled, form and
	/// internal panel <c>BackColor</c> track the effective style (issue #4685).
	/// </remarks>
	[Category(@"Visuals")]
	[Description(@"Client panel background style. Inherits KryptonManager.PanelStyle until overridden.")]
	[DefaultValue(PaletteBackStyle.PanelClient)]
	public PaletteBackStyle PanelStyle
	{
		get => _panelStyle ?? KryptonManager.PanelStyle;

		set
		{
			if (_panelStyle != value || _internalKryptonPanel.PanelBackStyle != value)
			{
				_panelStyle = value;
				ApplyFormClientThemeBackColor();
				PerformNeedPaint(false);
			}
		}
	}

	private bool ShouldSerializePanelStyle() => _panelStyle.HasValue;

	/// <summary>
	/// Clears the local <see cref="PanelStyle"/> override so the form inherits
	/// <see cref="KryptonManager.PanelStyle"/> again.
	/// </summary>
	public void ResetPanelStyle()
	{
		if (_panelStyle == null && _internalKryptonPanel.PanelBackStyle == KryptonManager.PanelStyle)
		{
			return;
		}

		_panelStyle = null;
		ApplyFormClientThemeBackColor();
		PerformNeedPaint(false);
	}

	/// <summary>
	/// Gets and sets the MDI client background style.
	/// </summary>
	/// <remarks>
	/// Defaults to <see cref="KryptonManager.MdiPanelStyle"/> until a local value is set.
	/// Reset clears the local override so the form inherits the manager value again.
	/// When <see cref="KryptonManager.UseKryptonColorsOnForm"/> is enabled, the MDI
	/// client <c>BackColor</c> tracks the effective style (issue #4685); otherwise
	/// <see cref="SystemColors.AppWorkspace"/> is used.
	/// Independent of <see cref="PanelStyle"/>.
	/// </remarks>
	[Category(@"Visuals")]
	[Description(@"MDI client background style. Inherits KryptonManager.MdiPanelStyle until overridden.")]
	[DefaultValue(PaletteBackStyle.PanelAlternate)]
	public PaletteBackStyle MdiPanelStyle
	{
		get => _mdiPanelStyle ?? KryptonManager.MdiPanelStyle;

		set
		{
			if (_mdiPanelStyle != value)
			{
				_mdiPanelStyle = value;
				ApplyMdiClientThemeBackColor();
			}
		}
	}

	private bool ShouldSerializeMdiPanelStyle() => _mdiPanelStyle.HasValue;

	/// <summary>
	/// Clears the local <see cref="MdiPanelStyle"/> override so the form inherits
	/// <see cref="KryptonManager.MdiPanelStyle"/> again.
	/// </summary>
	public void ResetMdiPanelStyle()
	{
		if (_mdiPanelStyle == null)
		{
			return;
		}

		_mdiPanelStyle = null;
		ApplyMdiClientThemeBackColor();
	}

	/// <summary>
	/// Allows the use of drop shadow around the form.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Allows the use of drop shadow around the form.")]
	[DefaultValue(false)]
	[Obsolete("Deprecated - Only use if you are using Windows 7, 8 or 8.1.")]
	public bool UseDropShadow
	{
		get => _useDropShadow;

		set
		{
			_useDropShadow = value;

			UpdateDropShadowDraw(_useDropShadow);
		}
	}

	/// <summary>
	/// Gets or sets a value indicating whether this instance is in administrator mode.
	/// </summary>
	/// <value>
	///   <c>true</c> if this instance is in administrator mode; otherwise, <c>false</c>.
	/// </value>
	[Category(@"Appearance")]
	[Description(@"Is the user currently an administrator.")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public bool IsInAdministratorMode
	{
		get => _isInAdministratorMode;
		private set => _isInAdministratorMode = value;
	}

	/// <summary>
	/// Gets access to the common form appearance entries that other states can override.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Overrides for defining common form appearance that other states can override.")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public PaletteFormRedirect? StateCommon { get; }

	private bool ShouldSerializeStateCommon() => StateCommon is { IsDefault: false };

	/// <summary>
	/// Gets access to the inactive form appearance entries.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Overrides for defining inactive form appearance.")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public PaletteForm StateInactive { get; }

	private bool ShouldSerializeStateInactive() => !StateInactive.IsDefault;

	/// <summary>
	/// Gets access to the active form appearance entries.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Overrides for defining active form appearance.")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public PaletteForm StateActive { get; }

	private bool ShouldSerializeStateActive() => !StateActive.IsDefault;

	/// <summary>
	/// Gets access to optional pulsing border settings for the form chrome.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Optional pulsing border drawn on the form chrome.")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public InputPulsingBorderValues PulsingBorderValues => _pulsingBorder.Values;

	private bool ShouldSerializePulsingBorderValues() => !PulsingBorderValues.IsDefault;

	/// <summary>
	/// Gets the collection of button specifications.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Collection of button specifications.")]
	[Editor(typeof(KryptonDesignerButtonSpecAnyCollectionEditor), typeof(UITypeEditor))]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public FormButtonSpecCollection ButtonSpecs { get; }

	/// <summary>
	/// Gets or sets the <see cref="KryptonFormTitleBar"/> component that hosts button-spec items
	/// in the title bar caption area, to the left of the form title text.
	/// Set to <c>null</c> to remove any previously attached title bar toolbar.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Title bar component that hosts button-spec items in the form caption area.")]
	[DefaultValue(null)]
	public KryptonFormTitleBar? TitleBar
	{
		get => _titleBar;
		set
		{
			if (_titleBar == value)
			{
				return;
			}

			if (_titleBar != null)
			{
				DetachTitleBar(_titleBar);
			}

			_titleBar = value;

			if (_titleBar != null)
			{
				AttachTitleBar(_titleBar);
			}
		}
	}

	/// <summary>
	/// Gets or sets the native <see cref="KryptonMenuBar"/> used as this form's menu bar.
	/// Assignment does not dock or reparent the control. Coexists with <see cref="Form.MainMenuStrip"/>.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Native Krypton menu bar used for shortcuts and Alt activation.")]
	[DefaultValue(null)]
	public KryptonMenuBar? MenuBar
	{
		get => _menuBar;

		set
		{
			if (_menuBar == value)
			{
				return;
			}

			_menuBar = value;
		}
	}

	/// <summary>
	/// Gets access to the minimize button spec.
	/// </summary>
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public ButtonSpecFormWindowMin ButtonSpecMin { get; }

	/// <summary>
	/// Gets access to the minimize button spec.
	/// </summary>
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public ButtonSpecFormWindowMax ButtonSpecMax { get; }

	/// <summary>
	/// Gets access to the minimize button spec.
	/// </summary>
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public ButtonSpecFormWindowClose ButtonSpecClose { get; }

	/// <summary>
	/// Gets access to the help button spec.
	/// </summary>
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public ButtonSpecFormWindowHelp ButtonSpecHelp { get; }

	/// <summary>
	/// Gets and sets a value indicating if the border should be inert to changes.
	/// </summary>
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public bool InertForm { get; set; }

	/// <summary>
	/// Allow an extra view element to be injected into the caption area.
	/// </summary>
	/// <param name="element">Reference to view element.</param>
	/// <param name="style">Docking style of the element.</param>
	[EditorBrowsable(EditorBrowsableState.Never)]
	public void InjectViewElement([DisallowNull] ViewBase element, ViewDockStyle style)
	{
		Debug.Assert(element != null);
		Debug.Assert(_drawHeading != null);

		if (!IsDisposed
			&& _drawHeading != null)
		{
			// If injecting a new fill item for the caption content area
			if (style == ViewDockStyle.Fill)
			{
				// Incoming element must be a ViewLayoutDocker
				if (element is ViewLayoutDocker docker)
				{
					// Remove the existing content
					_drawHeading.Remove(_drawContent);

					// Add new element and put content inside it
					_drawHeading.Add(docker, ViewDockStyle.Fill);
					docker.Add(_drawContent, ViewDockStyle.Fill);
				}
			}
			else
			{
				// Just add to the docking edge requested
				_drawHeading.Add(element!, style);
			}
		}
	}

	/// <summary>
	/// Remove a previously injected view element from the caption area.
	/// </summary>
	/// <param name="element">Reference to view element.</param>
	/// <param name="style">Docking style of the element.</param>
	[EditorBrowsable(EditorBrowsableState.Never)]
	public void RevokeViewElement([DisallowNull] ViewBase element, ViewDockStyle style)
	{
		Debug.Assert(element != null);

		if (!IsDisposed)
		{
			// If revoking the fill item for the caption content area
			if (style == ViewDockStyle.Fill)
			{
				// Incoming element must be a ViewLayoutDocker
				if (element is ViewLayoutDocker docker)
				{
					// Remove the existing content
					docker.Remove(_drawContent);
					_drawHeading.Remove(docker);

					// Add back the original content
					_drawHeading.Add(_drawContent, ViewDockStyle.Fill);
				}
			}
			else
			{
				// Just remove the specified elements
				_drawHeading.Remove(element);
			}
		}
	}

	/// <summary>
	/// Gets and sets a value indicating if the icon is allowed to be shown.
	/// </summary>
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public bool AllowIconDisplay { get; set; }

	/// <summary>
	/// Next time a layout occurs the min/max/close buttons need recreating.
	/// When the form handle already exists, recreate immediately so palette/chrome
	/// swaps do not leave empty control-box slots until the next chrome start.
	/// </summary>
	[EditorBrowsable(EditorBrowsableState.Never)]
	public void RecreateMinMaxCloseButtons()
	{
		_recreateButtons = true;

		if (IsHandleCreated && ControlBox)
		{
			_buttonManager?.RecreateButtons();
			_recreateButtons = false;
		}
	}

	/// <summary>
	/// Gets access to the ToolTipManager used for displaying tool tips.
	/// </summary>
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public ToolTipManager ToolTipManager { get; }

	/// <summary>
	/// Gets the current state of the window.
	/// </summary>
	/// <returns>FormWindowState enumeration value.</returns>
	[EditorBrowsable(EditorBrowsableState.Never)]
	public FormWindowState GetWindowState()
	{
		// Get the current window style (cannot use the
		// WindowState property as it can be slightly out of date)
		var style = PI.GetWindowLong(Handle, PI.GWL_.STYLE);

		if ((style & PI.WS_.MINIMIZE) != 0)
		{
			return FormWindowState.Minimized;
		}
		else
		{
			return (style & PI.WS_.MAXIMIZE) != 0 ? FormWindowState.Maximized : FormWindowState.Normal;
		}
	}

	/// <summary>Gets or sets the active control on the container control.</summary>
	[DefaultValue(null),
	 Description(@"Defines an active control for this window.")]
	public new Control? ActiveControl
	{
		get => _activeControl;

		set
		{
			_activeControl = value;
			_activeControl?.Focus();
		}
	}

	/// <summary>Arranges the current window title alignment.</summary>
	/// <value>The current window title alignment.</value>
	[Category(@"Appearance")]
	[DefaultValue(KryptonFormTitleStyle.Inherit),
	 Description(@"Arranges the current window title alignment.")]
	public KryptonFormTitleStyle TitleStyle
	{
		get => _titleStyle;
		set
		{
			_titleStyle = value;
			UpdateTitleStyle(value);
		}
	}

	/// <summary>
	/// Gets or sets a value indicating whether the form has a control box.
	/// </summary>
	[Category(@"Window Style")]
	[DefaultValue(true)]
	[Description(@"Determines if the form has a control box.")]
	public new bool ControlBox
	{
		get => base.ControlBox;
		set
		{
			if (base.ControlBox != value)
			{
				base.ControlBox = value;
			}
		}
	}

	/// <summary>
	/// Gets and sets the RightToLeft property.
	/// </summary>
	[Browsable(true)]
	[DefaultValue(RightToLeft.No)]
	[EditorBrowsable(EditorBrowsableState.Always)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	public override RightToLeft RightToLeft
	{
		get => base.RightToLeft;

		set
		{
			if (base.RightToLeft != value)
			{
				base.RightToLeft = value;

				OnRightToLeftChanged(EventArgs.Empty);
			}
		}
	}

	/// <summary>
	/// Gets and sets whether the form mirrors its layout when <see cref="Control.RightToLeft"/> is <see cref="System.Windows.Forms.RightToLeft.Yes"/>.
	/// </summary>
	/// <remarks>
	/// Matches native <see cref="Form"/>: caption chrome and client docking flip only when both
	/// <see cref="Control.RightToLeft"/> is <see cref="System.Windows.Forms.RightToLeft.Yes"/> and this property is <see langword="true"/>.
	/// </remarks>
	[Browsable(true)]
	[DefaultValue(false)]
	[Localizable(true)]
	[EditorBrowsable(EditorBrowsableState.Always)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[Category(@"Appearance")]
	[Description(@"Indicates whether to use RTL layout when RightToLeft is Yes.")]
	public override bool RightToLeftLayout
	{
		get => base.RightToLeftLayout;
		set => base.RightToLeftLayout = value;
	}

	#endregion

	#region Public Chrome

	/// <summary>
	/// Gets a value indicating if the provided point is inside the minimize button.
	/// </summary>
	/// <param name="pt">Window relative point to test.</param>
	/// <returns>True if inside the button; otherwise false.</returns>
	public bool HitTestMinButton(Point pt) => GetControlBoxHitRectangle(ButtonSpecMin).Contains(pt);

	/// <summary>
	/// Gets a value indicating if the provided point is inside the maximize button.
	/// </summary>
	/// <param name="pt">Window relative point to test.</param>
	/// <returns>True if inside the button; otherwise false.</returns>
	public bool HitTestMaxButton(Point pt) => GetControlBoxHitRectangle(ButtonSpecMax).Contains(pt);

	/// <summary>
	/// Gets a value indicating if the provided point is inside the close button.
	/// </summary>
	/// <param name="pt">Window relative point to test.</param>
	/// <returns>True if inside the button; otherwise false.</returns>
	public bool HitTestCloseButton(Point pt) => GetControlBoxHitRectangle(ButtonSpecClose).Contains(pt);

	/// <summary>
	/// Gets and sets a rectangle to treat as a custom caption area.
	/// </summary>
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DisallowNull]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public Rectangle CustomCaptionArea { get; set; } = Rectangle.Empty;

	/// <summary>
	/// Gets or sets additional client-coordinate rectangles that act as caption drag regions.
	/// </summary>
	/// <remarks>
	/// Used when multiple caption injections leave more than one spare drag band
	/// (e.g. multi-strip document groups). When empty, only <see cref="CustomCaptionArea"/> is used.
	/// </remarks>
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public Rectangle[] CustomCaptionAreas { get; set; } = Array.Empty<Rectangle>();

	#endregion

	#region Public IContentValues
	/// <summary>
	/// Gets the image used for showing on the title bar.
	/// </summary>
	/// <param name="state">Form state.</param>
	/// <returns>Image.</returns>
	public Image? GetImage(PaletteState state)
	{
		Icon? displayIcon = GetDefinedIcon();

		// Has the icon to be Displayed changed since the last time around?
		if (displayIcon != _cacheIcon)
		{
			// Clear down the cached bitmap
			if (_cacheBitmap != null)
			{
				_cacheBitmap.Dispose();
				_cacheBitmap = null;
			}

			// Clear down the cached icon
			_cacheIcon = null;
		}

		// Do we need to create a cached bitmap for the display icon?
		if ((displayIcon != null) && (_cacheBitmap == null))
		{
			// Remember the icon used to generate the cached bitmap
			_cacheIcon = displayIcon;

			// Currently the `FactorDpi#`'s do _NOT_ change whilst the app is running
			//if ((ViewButton.FactorDpiX != _lastFactorDpiX)
			// || (ViewButton.FactorDpiY != _lastFactorDpiY)
			// )
			//{
			// Image needs to be regenerated
			var currentWidth = (int)(CAPTION_ICON_SIZE.Width * FactorDpiX);
			var currentHeight = (int)(CAPTION_ICON_SIZE.Height * FactorDpiY);
			//}

			Bitmap? resizedBitmap = null;
			try
			{
				using var temp = new Icon(_cacheIcon, currentWidth, currentHeight);
				resizedBitmap = temp.ToBitmap();
			}
			catch
			{
				try
				{
					// Failed so we convert the Icon directly instead of trying to get a sized version first
					resizedBitmap = _cacheIcon.ToBitmap();
				}
				catch
				{
					// Do nothing
				}
			}

			// Cache for future access
			if (resizedBitmap != null)
			{
				_cacheBitmap = CommonHelper.ScaleImageForSizedDisplay(resizedBitmap, currentWidth, currentHeight, false);
			}
		}

		return _cacheBitmap;
	}

	/// <summary>
	/// Gets the image color that should be interpreted as transparent.
	/// </summary>
	/// <param name="state">Form state.</param>
	/// <returns>Transparent Color.</returns>
	public Color GetImageTransparentColor(PaletteState state) =>
		// We never mark any color as transparent
		SharedStaticVariables.EMPTY_COLOR;

	/// <summary>
	/// Gets the short text used as the main caption title.
	/// </summary>
	/// <returns>Title string.</returns>
	public string GetShortText()
	{
		// Get the base form text
		string titleText = Text;

		// Append administrator suffix if enabled and running with elevated privileges.
		// Skip when the localised Administrator string is empty so we do not leave bare "()".
		if (KryptonManager.UseAdministratorSuffix && IsInAdministratorMode)
		{
			string administrator = KryptonManager.Strings.GeneralStrings.Administrator;
			if (!string.IsNullOrWhiteSpace(administrator))
			{
				titleText += $" ({administrator})";
			}
		}

		return titleText;
	}

	/// <summary>
	/// Gets the long text used as the secondary caption title.
	/// </summary>
	/// <returns>Title string.</returns>
	public string GetLongText() => TextExtra!;

	/// <summary>
	/// Gets the overlay image.
	/// </summary>
	/// <param name="state">The state for which the overlay image is needed.</param>
	/// <returns>Overlay image value, or null if no overlay image is set.</returns>
	public Image? GetOverlayImage(PaletteState state) => null;

	/// <summary>
	/// Gets the overlay image color that should be transparent.
	/// </summary>
	/// <param name="state">The state for which the overlay image is needed.</param>
	/// <returns>Color value.</returns>
	public Color GetOverlayImageTransparentColor(PaletteState state) => SharedStaticVariables.EMPTY_COLOR;

	/// <summary>
	/// Gets the position of the overlay image relative to the main image.
	/// </summary>
	/// <param name="state">The state for which the overlay position is needed.</param>
	/// <returns>Overlay image position.</returns>
	public OverlayImagePosition GetOverlayImagePosition(PaletteState state) => OverlayImagePosition.TopRight;

	/// <summary>
	/// Gets the scaling mode for the overlay image.
	/// </summary>
	/// <param name="state">The state for which the overlay scale mode is needed.</param>
	/// <returns>Overlay image scale mode.</returns>
	public OverlayImageScaleMode GetOverlayImageScaleMode(PaletteState state) => OverlayImageScaleMode.None;

	/// <summary>
	/// Gets the scale factor for the overlay image (used when scale mode is Percentage or ProportionalToMain).
	/// </summary>
	/// <param name="state">The state for which the overlay scale factor is needed.</param>
	/// <returns>Scale factor (0.0 to 2.0).</returns>
	public float GetOverlayImageScaleFactor(PaletteState state) => 0.5f;

	/// <summary>
	/// Gets the fixed size for the overlay image (used when scale mode is FixedSize).
	/// </summary>
	/// <param name="state">The state for which the overlay fixed size is needed.</param>
	/// <returns>Fixed size.</returns>
	public Size GetOverlayImageFixedSize(PaletteState state) => new Size(16, 16);

	#endregion

	#region Protected/Internal Override
	/// <inheritdoc/>
	internal override bool IsOnControlButtons(Point screenPoint)
	{
		// Convert screen coordinates to window coordinates
		var windowPoint = ScreenToWindow(screenPoint);

		// Check if the point is over any of the control buttons
		return GetControlBoxHitRectangle(ButtonSpecHelp).Contains(windowPoint) ||
			   GetControlBoxHitRectangle(ButtonSpecMin).Contains(windowPoint) ||
			   GetControlBoxHitRectangle(ButtonSpecMax).Contains(windowPoint) ||
			   GetControlBoxHitRectangle(ButtonSpecClose).Contains(windowPoint);
	}

	/// <inheritdoc/>
	internal override bool IsInTitleBarArea(Point screenPoint)
	{
		// Convert screen coordinates to window coordinates
		var windowPoint = ScreenToWindow(screenPoint);

		// Check if the point is in the title bar area (above the client area)
		return windowPoint.Y < _drawHeading.ClientRectangle.Height;
	}

	/// <summary>
	/// Create the redirector instance.
	/// </summary>
	/// <returns>PaletteRedirect derived class.</returns>
	protected override PaletteRedirect CreateRedirector() => new FormPaletteRedirect(GetResolvedPalette() ?? KryptonManager.CurrentGlobalPalette, this);

	/// <summary>
	/// Raises the ControlAdded event.
	/// </summary>
	/// <param name="e">An EventArgs containing event data.</param>
	protected override void OnControlAdded(ControlEventArgs e)
	{
		// Is this the type of control we need to watch?
		if (e.Control is StatusStrip strip)
		{
			// Start monitoring the status strip change in state
			MonitorStatusStrip(strip);

			// Recalc to test if status strip should be integrated
			RecalcNonClient();
		}

		if (e.Control is MdiClient client)
		{
			HookMdiClient(client);
			ApplyMdiClientThemeBackColor();
		}

		base.OnControlAdded(e);
	}

	/// <summary>
	/// Raises the ControlRemoved event.
	/// </summary>
	/// <param name="e">An EventArgs containing event data.</param>
	//protected override void OnControlRemoved(ControlEventArgs e)
	protected override void OnControlRemoved(ControlEventArgs e)
	{
		// Is the cached reference being removed?
		if (_statusStrip == e.Control)
		{
			// Unhook from status strip events
			UnMonitorStatusStrip();

			// Recalc to test if status strip should be unintegrated
			RecalcNonClient();
		}

		if (e.Control is MdiClient client && ReferenceEquals(_hookedMdiClient, client))
		{
			client.HandleCreated -= OnMdiClientHandleCreated;
			_hookedMdiClient = null;
		}

		base.OnControlRemoved(e);
	}

	/// <inheritdoc />
	protected override void SetVisibleCore(bool value)
	{
		// When showing a top-level borderless form for the first time we want to start with an opacity of 0
		// and then fade in to the target opacity. This hides the brief system-caption paint some themes
		// (e.g. Windows 11) perform before custom chrome is applied (issue #2922).
		// MDI children cannot use WS_EX_LAYERED / Opacity reliably; those use CreateParams + WM_NCCALCSIZE.
		if (value && FormBorderStyle == FormBorderStyle.None && !DesignMode && MdiParent is null && !_borderlessFormFirstShowPending)
		{
			// Native FadeValues owns opacity when fading in; skip the snap-to-target so the fade can run.
			if (CanAutoFadeIn)
			{
				_borderlessFormFirstShowPending = true;
				base.SetVisibleCore(true);
				return;
			}

			// Set a flag to indicate we are in the middle of the first show of a borderless form, so we don't interfere with subsequent calls to SetVisibleCore
			_borderlessFormFirstShowPending = true;

			// Cache the target opacity to restore after the first show
			_borderlessTargetOpacity = Opacity;

			// Start with an opacity of 0 to allow the fade in animation to work smoothly
			Opacity = 0;

			// Let the form become visible with the new opacity value
			base.SetVisibleCore(true);

			// Use BeginInvoke to ensure the opacity change happens after the form is shown, which allows the fade in animation to work correctly
			BeginInvoke(() =>
			{
				// Clear the flag to indicate the first show is complete
				Opacity = _borderlessTargetOpacity;
			});

			// We have handled the first show, so exit to avoid calling base.SetVisibleCore again
			return;
		}

		if (value && FormBorderStyle == FormBorderStyle.None && MdiParent is KryptonForm host)
		{
			host.SyncMdiClientEdgeForBorderlessFillChildren();
		}

		// For subsequent calls to SetVisibleCore we just call the base method with the provided value
		base.SetVisibleCore(value);
	}

	/// <summary>
	/// Raises the Load event.
	/// </summary>
	/// <param name="e">An EventArgs containing event data.</param>
	protected override void OnLoad(EventArgs e)
	{
		// Let base class perform standard actions such as calculating the
		// correct initial size and position of the window when first shown
		base.OnLoad(e);

		// We only apply custom chrome when control is already created and positioned
		UpdateUseThemeFormChromeBorderWidthDecision();

		ApplyMaterialFormChromeDefaultsIfNeeded();

		ApplyLeftTrafficLightFormChromeIfNeeded();

		// Ensure we don't interfere with StartPosition by waiting until after positioning
		if (IsHandleCreated)
		{
			UpdateUseThemeFormChromeBorderWidthDecision();

			ApplyLeftTrafficLightFormChromeIfNeeded();

		}
	}

	/// <summary>
	/// Raises the Shown event.
	/// </summary>
	/// <param name="e">An EventArgs containing event data.</param>
	/// <remarks>
	/// Host code (e.g. TestForm demos) may set <see cref="RightToLeft"/> after <see cref="OnLoad"/>
	/// completes. Re-sync button collection order and recreate views so edge placement and visual
	/// sequence match the final RTL/LTR state (issue #3786).
	/// </remarks>
	protected override void OnShown(EventArgs e)
	{
		base.OnShown(e);
		SyncCaptionChromeHosts();

		// Host code may set palette/RTL after OnLoad; re-sync and recreate so views match collection order.
		SyncFormFixedButtonSpecOrder();
		SyncLeftTrafficLightFormButtonOrderIfNeeded();
		if (ControlBox)
		{
			_buttonManager?.RecreateButtons();
		}
	}

	/// <summary>
	/// Raises the TextChanged event.
	/// </summary>
	/// <param name="e">An EventArgs containing event data.</param>
	protected override void OnTextChanged(EventArgs e)
	{
		base.OnTextChanged(e);
		PerformNeedPaint(true);
	}

	/// <summary>
	/// Processes a notification from palette storage of a button spec change.
	/// </summary>
	/// <param name="sender">Source of notification.</param>
	/// <param name="e">An EventArgs containing event data.</param>
	/// <exception cref="ArgumentNullException"></exception>
	protected override void OnButtonSpecChanged(object? sender, [DisallowNull] EventArgs e)
	{
		Debug.Assert(e != null);

		// Validate incoming reference
		if (e == null)
		{
			ThrowHelper.ThrowArgumentNullException(nameof(e));
		}

		// Recreate all the button specs with new values
		_buttonManager.RecreateButtons();
	}

	/// <summary>
	/// Called when the active state of the window changes.
	/// </summary>
	protected override void OnWindowActiveChanged()
	{
		// Update to use the correct state override values
		if (WindowActive)
		{
			_drawDocker.SetPalettes(StateActive.Back, StateActive.Border);
			_drawHeading.SetPalettes(StateActive.Header.Back, StateActive.Header.Border);
			_drawContent.SetPalette(StateActive.Header.Content);
		}
		else
		{
			_drawDocker.SetPalettes(StateInactive.Back, StateInactive.Border);
			_drawHeading.SetPalettes(StateInactive.Header.Back, StateInactive.Header.Border);
			_drawContent.SetPalette(StateInactive.Header.Content);
		}

		_drawDocker.Enabled = WindowActive;
		_drawHeading.Enabled = WindowActive;
		_drawContent.Enabled = WindowActive;

		_pulsingBorder.UpdateAnimationState();

		PerformNeedPaint(false);

		// Grip visibility can change with active state in some themes
		InvalidateNonClient();

		base.OnWindowActiveChanged();
	}

	/// <summary>
	/// Ensure grippie redraw on border style changes.
	/// </summary>
	protected override void OnResizeEnd(EventArgs e)
	{
		base.OnResizeEnd(e);
		InvalidateNonClient();
	}

	/// <inheritdoc />
	/// <remarks>
	/// Both <see cref="RightToLeft"/> and <see cref="RightToLeftLayout"/> are required for form RTL
	/// chrome. Either property change can arrive first, so always re-sync collection order and
	/// recreate button views on both handlers.
	/// </remarks>
	protected override void OnRightToLeftChanged(EventArgs e)
	{
		base.OnRightToLeftChanged(e);

		SyncFormFixedButtonSpecOrder();
		SyncLeftTrafficLightFormButtonOrderIfNeeded();

		// Recreate buttons when RTL changes to update their positions
		_buttonManager?.RecreateButtons();

		_titleBarButtonManager?.RecreateButtons();
		_titleBarMenuStripButtonManager?.RecreateButtons();
	}

	/// <inheritdoc />
	/// <remarks>See <see cref="OnRightToLeftChanged"/>.</remarks>
	protected override void OnRightToLeftLayoutChanged(EventArgs e)
	{
		base.OnRightToLeftLayoutChanged(e);

		SyncFormFixedButtonSpecOrder();
		SyncLeftTrafficLightFormButtonOrderIfNeeded();

		// Recreate buttons when RTL changes to update their positions
		_buttonManager?.RecreateButtons();

		_titleBarButtonManager?.RecreateButtons();
		_titleBarMenuStripButtonManager?.RecreateButtons();
	}

	/// <summary>
	/// Occurs when the global touchscreen support setting has been changed.
	/// </summary>
	/// <param name="sender">Source of the event.</param>
	/// <param name="e">An EventArgs that contains the event data.</param>
	private void OnGlobalTouchscreenSupportChanged(object? sender, EventArgs e)
	{
		// Recreate buttons when touchscreen support changes to update their sizes
		_buttonManager?.RecreateButtons();

		_titleBarButtonManager?.RecreateButtons();
		_titleBarMenuStripButtonManager?.RecreateButtons();
	}

	/// <summary>
	/// When border style changes via property, force non-client repaint so grippie updates immediately.
	/// </summary>
	protected override void OnStyleChanged(EventArgs e)
	{
		base.OnStyleChanged(e);
		// If the size grip is being hidden via SizeGripStyle, ensure any previously drawn overlay is cleared immediately
		if (SizeGripStyle == SizeGripStyle.Hide)
		{
			RecalcNonClient();
		}
		else
		{
			InvalidateNonClient();
		}
	}

	/// <summary>
	/// Raises the PaletteChanged event.
	/// </summary>
	/// <param name="e">An EventArgs containing the event data.</param>
	protected override void OnPaletteChanged(EventArgs e)
	{
		// Let base class switch the palette over
		base.OnPaletteChanged(e);

		// Test if we need to change the custom chrome usage
		UpdateUseThemeFormChromeBorderWidthDecision();

		ApplyMaterialFormChromeDefaultsIfNeeded();

		ApplyLeftTrafficLightFormChromeIfNeeded();

		ApplyMdiClientThemeBackColor();
		ApplyFormClientThemeBackColor();

		// Min/max/close views must rebuild when the palette/renderer changes (#3859, #4061).
		RecreateMinMaxCloseButtons();
		if (IsHandleCreated && ControlBox)
		{
			_buttonManager?.RecreateButtons();
		}

		// Ensure the sizing grip reflects new theme immediately
		RecalcNonClient();
		// Deferred call for theme churning during toggle
		if (IsHandleCreated)
		{
			BeginInvoke(new System.Windows.Forms.MethodInvoker(RecalcNonClient));
		}
	}

	/// <summary>
	/// Occurs when the UseThemeFormChromeBorderWidthChanged event is fired for the current palette.
	/// </summary>
	/// <param name="sender">Source of the event.</param>
	/// <param name="e">An EventArgs containing the event data.</param>
	protected override void OnUseThemeFormChromeBorderWidthChanged(object? sender, EventArgs e)
	{
		// Test if we need to change the custom chrome usage
		UpdateUseThemeFormChromeBorderWidthDecision();
		RecalcNonClient();
	}

	/// <inheritdoc />
	protected override void WndProc(ref Message m)
	{
		const int WM_HELP = 0x0053;
		const int WM_PAINT = 0x000F;
		const int WM_CONTEXTMENU = 0x007B;

		if (m.Msg == WM_HELP)
		{
			var helpInfo = Marshal.PtrToStructure<PI.HELPINFO>(m.LParam);

			Point screenPos = new Point(helpInfo.MousePos.X, helpInfo.MousePos.Y);
			Point clientPos = PointToClient(screenPos);

			Control? targetControl =
				GetChildAtPoint(clientPos, GetChildAtPointSkip.Invisible | GetChildAtPointSkip.Disabled) ?? this;

			// Try to find a HelpProvider attached to this control
			HelpProvider? provider = FindHelpProvider(targetControl);

			if (provider != null)
			{
				Help.ShowHelp(targetControl, provider.HelpNamespace, provider.GetHelpNavigator(targetControl),
					provider.GetHelpKeyword(targetControl));
			}

			m.Result = IntPtr.Zero;
			return;
		}
		else if (m.Msg == WM_CONTEXTMENU)
		{
			// Handle context menu request
			if (ContextMenuStrip != null)
			{
				Point p;
				p = (int)m.LParam == -1
					? Cursor.Position
					: new Point((short)((int)m.LParam & 0xFFFF), (short)(((int)m.LParam >> 16) & 0xFFFF));

				ContextMenuStrip.Show(p);
				m.Result = IntPtr.Zero;
				return;
			}
		}

		// Let default processing run first
		base.WndProc(ref m);

		// A finished user move or resize leaves the toolkit snap. Caption-drag unsnap clears the flag first.
		if (m.Msg == PI.WM_.EXITSIZEMOVE)
		{
			NoteToolkitSnapExitSizeMove();
		}

		// After the client has painted, draw our grip overlay last so it isn't erased
		if (m.Msg == WM_PAINT)
		{
			DrawSizingGripOverlayIfNeeded();
		}
	}

	protected override bool OnWM_NCLBUTTONDBLCLK(ref Message m)
	{
		using var context = new ViewLayoutContext(this, Renderer);

		// Discover if the form icon is being Displayed
		if (_drawContent.IsImageDisplayed(context))
		{
			// Extract the point in screen coordinates
			var screenPoint = PointFromMessageLParam(m.LParam);

			// Convert to window coordinates
			Point windowPoint = ScreenToWindow(screenPoint);

			// Is the mouse over the image area
			if (_drawContent.ImageRectangle(context).Contains(windowPoint))
			{
				// Double click on the system menu icon (ControlBox) should close the window
				SendSysCommand(PI.SC_.CLOSE);
				return true;
			}
		}

		return base.OnWM_NCLBUTTONDBLCLK(ref m);
	}

	private void DrawSizingGripOverlayIfNeeded()
	{
		if (!ShouldShowSizingGrip())
		{
			if (_lastGripClientRect != Rectangle.Empty)
			{
				var oldClient = new PI.RECT { left = _lastGripClientRect.Left, top = _lastGripClientRect.Top, right = _lastGripClientRect.Right, bottom = _lastGripClientRect.Bottom };
				PI.RedrawWindow(Handle, ref oldClient, IntPtr.Zero, PI.RDW_INVALIDATE | PI.RDW_ALLCHILDREN | PI.RDW_UPDATENOW);
				_lastGripClientRect = Rectangle.Empty;
			}
			return;
		}

		var (newRect, _) = GetGripRectAndRtl();
		Padding bordersNow = RealWindowBorders;
		var newClientRect = new Rectangle(Math.Max(0, newRect.X - bordersNow.Left), Math.Max(0, newRect.Y - bordersNow.Top), newRect.Width, newRect.Height);
		if (_lastGripClientRect != Rectangle.Empty && _lastGripClientRect != newClientRect)
		{
			var oldClient = new PI.RECT { left = _lastGripClientRect.Left, top = _lastGripClientRect.Top, right = _lastGripClientRect.Right, bottom = _lastGripClientRect.Bottom };
			PI.RedrawWindow(Handle, ref oldClient, IntPtr.Zero, PI.RDW_INVALIDATE | PI.RDW_ALLCHILDREN | PI.RDW_UPDATENOW);
			_lastGripClientRect = Rectangle.Empty;
		}

		IntPtr hDC = PI.GetWindowDC(Handle);
		if (hDC == IntPtr.Zero)
		{
			return;
		}

		uint previousLayout = BeginPhysicalWindowDcLayout(hDC);
		try
		{
			// Restrict drawing strictly to the grip rectangle in window coordinates
			PI.IntersectClipRect(hDC, newRect.Left, newRect.Top, newRect.Right, newRect.Bottom);
			using (Graphics g = Graphics.FromHdc(hDC))
			{
				DrawSizingGrip(g, newRect);
			}
			_lastGripClientRect = newClientRect;
		}
		finally
		{
			EndPhysicalWindowDcLayout(hDC, previousLayout);
			PI.ReleaseDC(Handle, hDC);
		}
	}

	/// <summary>
	/// Draw after base non-client painting using a fresh window DC. We clip out the client area
	/// so the sizing grip never paints over child controls.
	/// </summary>
	protected override void OnNonClientPaint(IntPtr hWnd)
	{
		// Let the base draw the border/chrome; our grippie is drawn in WM_PAINT overlay only
		base.OnNonClientPaint(hWnd);
	}


	// TODO: is stale but is it usable
	private Rectangle GetGripClientRect()
	{
		var dpi = GetDpiFactor();
		int size = Math.Max(16, (int)Math.Round(16 * dpi));
		int x = RightToLeftLayout ? 0 : Math.Max(0, _internalKryptonPanel.ClientSize.Width - size);
		int y = Math.Max(0, _internalKryptonPanel.ClientSize.Height - size);
		return new Rectangle(x, y, size, size);
	}

	/// <summary>Ensures MDI logic runs correctly after form creation.</summary>
	protected override void OnHandleCreated(EventArgs e)
	{
		var cloak = ShouldCloakUntilChromeReady;
		if (cloak)
		{
			SetDwmCloaked(true);
		}

		try
		{
			OnHandleCreatedCore(e);
		}
		finally
		{
			if (cloak)
			{
				SetDwmCloaked(false);
			}
		}
	}

	private void OnHandleCreatedCore(EventArgs e)
	{
		base.OnHandleCreated(e);

		if (GetResolvedPalette() is PaletteMacOSBase macPalette)
		{
			ApplyMacWindowEffects(macPalette);
		}
		else if (Renderer is RenderMacOS)
		{
			ApplyMacWindowEffects(null);
		}

		// Differ on MdiContainer first
		if (IsMdiContainer)
		{
			if (!_mdiTransferred)
			{
				SetInheritedControlOverride();

				Control.ControlCollection checkForRibbon = _internalKryptonPanel.Controls;

				for (var i = checkForRibbon.Count - 1; i >= 0; i--)
				{
					base.Controls.Add(checkForRibbon[i]);
				}
			}

			ApplyMdiClientThemeBackColor();
		}
		else if (_internalPanelState == InheritBool.Inherit && !DesignMode)
		{
			// #2448 | Work-around / fix | Only runs on non mdi containers
			// This happens when KForm is instantiated manually without designer source,
			// which runs the layout methods through InitializeComponent.
			// This block is only to be executed at runtime.
			SuspendLayout();
			ResumeLayout(false);
		}

		// Register with the ActiveFormTracker
		ActiveFormTracker.Attach(this);

		// Ensure Material defaults are applied as early as possible for new forms
		ApplyMaterialFormChromeDefaultsIfNeeded();

		// Issues #2922 / #4584: apply custom chrome before first paint. OnLoad is too late —
		// the system caption/border is already on screen by then (borderless, MDI, and
		// normal bordered ShowDialog forms on Windows 11).
		if (ShouldPrepareCustomChromeBeforeFirstPaint)
		{
			UpdateUseThemeFormChromeBorderWidthDecision();
			if (MdiParent is KryptonForm host)
			{
				host.SyncMdiClientEdgeForBorderlessFillChildren();
			}
		}

		ApplyWindowComposition();
	}

	/// <inheritdoc />
	protected override void CreateHandle()
	{
		var host = MdiParent as KryptonForm;
		host?.SuspendMdiClientRedraw();
		try
		{
			host?.SyncMdiClientEdgeForBorderlessFillChildren();
			base.CreateHandle();
		}
		finally
		{
			host?.ResumeMdiClientRedraw();
		}
	}

	/// <inheritdoc />
	protected override void OnMdiChildActivate(EventArgs e)
	{
		base.OnMdiChildActivate(e);
		SyncMdiClientEdgeForBorderlessFillChildren();
		SyncCaptionChromeHosts();
	}

	#endregion

	#region Protected Chrome
	/// <inheritdoc />
	protected override bool IsMouseReallyOverWindowChrome()
	{
		if (base.IsMouseReallyOverWindowChrome())
		{
			return true;
		}

		if (!IsHandleCreated)
		{
			return false;
		}

		Point windowPoint = ScreenToWindow(Control.MousePosition);
		return _buttonManager.IsPointOverButton(windowPoint)
			   || (_titleBarButtonManager?.IsPointOverButton(windowPoint) ?? false)
			   || (_titleBarMenuStripButtonManager?.IsPointOverButton(windowPoint) ?? false);
	}

	/// <summary>
	/// Perform setup for custom chrome.
	/// </summary>
	protected override void WindowChromeStart()
	{
		// Make sure the views for the buttons are created
		if (_recreateButtons && this.ControlBox)
		{
			_buttonManager.RecreateButtons();
			_recreateButtons = false;
		}

		_titleBarButtonManager?.RecreateButtons();
		_titleBarMenuStripButtonManager?.RecreateButtons();

		// Need to perform a layout
		PerformNeedPaint(true);
		SyncCaptionChromeHosts();

		// Make sure non-client is invalidated so the grip is drawn on start
		InvalidateNonClient();

		base.WindowChromeStart();
	}

	/// <summary>
	/// Perform cleanup when custom chrome ending.
	/// </summary>
	protected override void WindowChromeEnd()
	{
		// Remove any region "begin" used to shape the form
		UpdateBorderRegion(null);

		base.WindowChromeEnd();
	}

	/// <summary>
	/// Perform non-client mouse movement processing.
	/// </summary>
	/// <param name="pt">Point in window coordinates.</param>
	protected override void WindowChromeNonClientMouseMove(Point pt)
	{
		base.WindowChromeNonClientMouseMove(MapMaximizedControlBoxMousePoint(pt));
		UpdateSnapLayoutHover(pt);
	}

	/// <summary>
	/// Control-box hit rectangle, expanded to the top (and Close to the right) when maximized
	/// so the extreme corner still belongs to the button rather than CAPTION.
	/// </summary>
	private Rectangle GetControlBoxHitRectangle(ButtonSpecFormFixed buttonSpec)
	{
		Rectangle rect = _buttonManager.GetButtonRectangle(buttonSpec);
		if (rect.IsEmpty || GetWindowState() != FormWindowState.Maximized)
		{
			return rect;
		}

		// Close owns the leading top corner; min/max only grow upward into their own column.
		if (ReferenceEquals(buttonSpec, ButtonSpecClose))
		{
			return UsesRtlFormButtonLayout()
				? Rectangle.FromLTRB(0, 0, rect.Right, rect.Bottom)
				: Rectangle.FromLTRB(rect.Left, 0, Width, rect.Bottom);
		}

		return Rectangle.FromLTRB(rect.Left, 0, rect.Right, rect.Bottom);
	}

	/// <summary>
	/// When the mouse is in the maximized control-box fudge zone outside the painted button,
	/// snap the point into the button so hover/tracking still lights it.
	/// </summary>
	private Point MapMaximizedControlBoxMousePoint(Point pt)
	{
		if (GetWindowState() != FormWindowState.Maximized)
		{
			return pt;
		}

		ButtonSpecFormFixed[] specs =
		{
			ButtonSpecClose,
			ButtonSpecMax,
			ButtonSpecMin,
			ButtonSpecHelp
		};
		foreach (ButtonSpecFormFixed spec in specs)
		{
			Rectangle painted = _buttonManager.GetButtonRectangle(spec);
			Rectangle hit = GetControlBoxHitRectangle(spec);
			if (!painted.IsEmpty && hit.Contains(pt) && !painted.Contains(pt))
			{
				return new Point(painted.Left + painted.Width / 2, painted.Top + painted.Height / 2);
			}
		}

		return pt;
	}

	/// <summary>
	/// Perform hit testing to determine what part of the window the mouse is over.
	/// Uses standard hit testing in design mode to prevent designer interference.
	/// </summary>
	/// <remarks>
	/// <para><strong>DESIGN MODE PROTECTION:</strong> Uses IsInDesignMode() to prevent custom hit testing
	/// from interfering with Visual Studio designer operations. In design mode,
	/// delegates to base class for standard hit testing behavior.</para>
	/// 
	/// <para><strong>RUNTIME BEHAVIOR:</strong> Custom hit testing for system menu, control buttons, borders</para>
	/// <para><strong>DESIGN MODE BEHAVIOR:</strong> Standard hit testing (no custom chrome interference)</para>
	/// </remarks>
	/// <param name="pt">Point in window coordinates.</param>
	/// <returns>Hit test result indicating what part of window the point is over</returns>
	protected override IntPtr WindowChromeHitTest(Point pt)
	{
		Point originalPt = pt;

		// Check min/max/close buttons first so they take precedence over CustomCaptionArea.
		// Issue #2921: When the ribbon injects into the caption, CustomCaptionArea can overlap
		// the form buttons; hitting CAPTION instead of CLOSE prevented closing the window.
		//
		// When maximized, hit targets expand to the top edge (and Close to the right edge) so the
		// extreme corner still lights and activates the button, matching native chrome.
		if (GetControlBoxHitRectangle(ButtonSpecClose).Contains(pt))
		{
			Point trackPt = MapMaximizedControlBoxMousePoint(pt);
			ViewBase? viewBase = ViewManager?.Root.ViewFromPoint(trackPt);
			if (viewBase?.FindMouseController() is ButtonController buttonController)
			{
				buttonController.NonClientAsNormal = true;
			}

			return new IntPtr(PI.HT.CLOSE);
		}

		if (GetControlBoxHitRectangle(ButtonSpecHelp).Contains(pt))
		{
			ViewBase? viewBase = ViewManager?.Root.ViewFromPoint(pt);
			if (viewBase?.FindMouseController() is ButtonController buttonController)
			{
				buttonController.NonClientAsNormal = true;
			}

			return new IntPtr(PI.HT.HELP);
		}

		if (GetControlBoxHitRectangle(ButtonSpecMax).Contains(pt))
		{
			Point trackPt = MapMaximizedControlBoxMousePoint(pt);
			ViewBase? viewBase = ViewManager?.Root.ViewFromPoint(trackPt);
			if (viewBase?.FindMouseController() is ButtonController buttonController)
			{
				buttonController.NonClientAsNormal = true;
			}

			// HTMAXBUTTON (same value as HTZOOM) is what makes Windows 11 open its snap menu.
			// Toolkit and None must return a different code or that menu still appears.
			return new IntPtr(UseSystemSnapLayoutHitTest() ? PI.HT.MAXBUTTON : PI.HT.BORDER);
		}

		if (GetControlBoxHitRectangle(ButtonSpecMin).Contains(pt))
		{
			Point trackPt = MapMaximizedControlBoxMousePoint(pt);
			ViewBase? viewBase = ViewManager?.Root.ViewFromPoint(trackPt);
			if (viewBase?.FindMouseController() is ButtonController buttonController)
			{
				buttonController.NonClientAsNormal = true;
			}

			return new IntPtr(PI.HT.REDUCE);
		}

		// Interactive caption content (injected navigator tabs, custom ButtonSpecs, etc.).
		// Must NOT return HTCAPTION — Windows opens the system menu on right-click there.
		// HTBORDER still delivers NC mouse messages so ViewManager/ButtonController keep working.
		ViewBase? interactiveView = ViewManager?.Root.ViewFromPoint(pt);
		if (interactiveView?.FindMouseController() is ButtonController interactiveController)
		{
			interactiveController.NonClientAsNormal = true;
			return new IntPtr(PI.HT.BORDER);
		}

		// Caption editor slot: HTBORDER so a gap around the owned text box cannot start a drag.
		// The top resize band is left to the border checks below.
		if (HitTestCaptionChrome(pt))
		{
			return new IntPtr(PI.HT.BORDER);
		}

		Padding borders = RealWindowBorders;

		// Issue #2921: CustomCaptionArea is in form client coordinates (set by ribbon);
		// hit-test pt is in window coordinates — convert for correct caption/drag detection.
		var clientPt = new Point(pt.X - borders.Left, pt.Y - borders.Top);
		if (CustomCaptionAreas is { Length: > 0 })
		{
			foreach (Rectangle area in CustomCaptionAreas)
			{
				if (!area.IsEmpty && area.Contains(clientPt))
				{
					return new IntPtr(PI.HT.CAPTION);
				}
			}
		}
		else if (!CustomCaptionArea.IsEmpty && CustomCaptionArea.Contains(clientPt))
		{
			return new IntPtr(PI.HT.CAPTION);
		}

		// Do not allow the caption to be moved or the border resized
		if (InertForm)
		{
			return new IntPtr(PI.HT.CLIENT);
		}

		using (var context = new ViewLayoutContext(this, Renderer))
		{
			// Discover if the form icon is being Displayed
			if (_drawContent.IsImageDisplayed(context))
			{
				// Is the mouse over the image area
				if (_drawContent.ImageRectangle(context).Contains(pt))
				{
					// Otherwise, let Windows handle it with default system menu
					return new IntPtr(PI.HT.MENU);
				}
			}
		}

		// Respect form sizing grip preferences before border checks
		if (ShouldShowSizingGrip())
		{
			var (gripRect, isRtl) = GetGripRectAndRtl();
			if (gripRect.Contains(pt))
			{
				return new IntPtr(isRtl ? PI.HT.BOTTOMLEFT : PI.HT.BOTTOMRIGHT);
			}
		}

		bool isResizable = FormBorderStyle is FormBorderStyle.Sizable or FormBorderStyle.SizableToolWindow;

		// Material: use a wider invisible hit band for easier resize while keeping flat, borderless visuals.
		// RealWindowBorders can be 0 when the palette (e.g., Material) suppresses border width for drawing.
		// Expanding the hit test band preserves resize affordance without adding visible chrome.
		if (isResizable && Renderer is RenderMaterial)
		{
			const int materialResizeThickness = 6;
			borders = new Padding(
				Math.Max(borders.Left, materialResizeThickness),
				Math.Max(borders.Top, materialResizeThickness),
				Math.Max(borders.Right, materialResizeThickness),
				Math.Max(borders.Bottom, materialResizeThickness));
		}
		// Restrict the top border to the same size as the left as we are using
		// the values for the size of the border hit testing for resizing the window
		// and not the size of the border for drawing purposes.
		if (borders.Top > borders.Left)
		{
			borders.Top = borders.Left;
		}

		// Get the elements that contains the mouse point
		ViewBase? mouseView = ViewManager?.Root.ViewFromPoint(pt);

		// Scan up the view hierarchy until a recognized element is found
		while (mouseView != null)
		{
			// Is mouse over one of the borders?
			if (isResizable && (mouseView == _drawDocker || pt.Y < _drawHeading.ClientRectangle.Height))
			{
				// Issue #3011 (regression of #2096): When maximized, top edge/corners must return HTCAPTION
				// so the user can drag from the very top; HTTOP/HTTOPLEFT/HTTOPRIGHT prevent dragging.
				if (GetWindowState() == FormWindowState.Maximized && pt.Y <= Math.Max(borders.Top, HT_CORNER))
				{
					return new IntPtr(PI.HT.CAPTION);
				}

				// Is point over the left border?
				if ((borders.Left > 0) && (pt.X <= borders.Left))
				{
					if (pt.Y <= HT_CORNER)
					{
						return new IntPtr(PI.HT.TOPLEFT);
					}

					return pt.Y >= (Height - HT_CORNER) ? new IntPtr(PI.HT.BOTTOMLEFT) : new IntPtr(PI.HT.LEFT);
				}

				// Is point over the right border?
				if ((borders.Right > 0) && (pt.X >= (Width - borders.Right)))
				{
					if (pt.Y <= HT_CORNER)
					{
						return new IntPtr(PI.HT.TOPRIGHT);
					}

					return pt.Y >= (Height - HT_CORNER) ? new IntPtr(PI.HT.BOTTOMRIGHT) : new IntPtr(PI.HT.RIGHT);
				}

				// Is point over the bottom border?
				if ((borders.Bottom > 0) && (pt.Y >= (Height - borders.Bottom)))
				{
					if (pt.X <= HT_CORNER)
					{
						return new IntPtr(PI.HT.BOTTOMLEFT);
					}

					return pt.X >= (Width - HT_CORNER) ? new IntPtr(PI.HT.BOTTOMRIGHT) : new IntPtr(PI.HT.BOTTOM);
				}

				// Is point over the top border?
				if ((borders.Top > 0) && (pt.Y <= borders.Top))
				{
					if (pt.X <= HT_CORNER)
					{
						return new IntPtr(PI.HT.TOPLEFT);
					}

					return pt.X >= (Width - HT_CORNER) ? new IntPtr(PI.HT.TOPRIGHT) : new IntPtr(PI.HT.TOP);
				}
			}

			// Additional check: if the mouse is in the top area of the form (title bar region)
			// and we haven't identified a specific view, still allow moving
			if (mouseView == _drawHeading || pt.Y < _drawHeading.ClientRectangle.Height)
			{
				return new IntPtr(PI.HT.CAPTION);
			}

			// Mouse up another level
			mouseView = mouseView.Parent;
		}

		return base.WindowChromeHitTest(originalPt);
	}

	/// <summary>
	/// Perform painting of the window chrome.
	/// </summary>
	/// <param name="g">Graphics instance to use for drawing.</param>
	/// <param name="bounds">Bounds enclosing the window chrome.</param>
	protected override void WindowChromePaint(Graphics g, Rectangle bounds)
	{
		CheckViewLayout();
		SyncCaptionChromeHosts();
		PerformViewPaint(g, bounds);
	}

	/// <inheritdoc />
	protected override bool WantsBackdropCaptionBlit(Padding borders) =>
		borders.Top > 0
		&& borders.Left >= 0
		&& ExtendBackdropIntoCaption
		&& KryptonWindowComposition.WantsBackdropCaption(this);

	/// <inheritdoc />
	protected override bool PaintBackdropCaption(IntPtr windowDc, Rectangle windowBounds)
	{
		if (Renderer == null || windowDc == IntPtr.Zero)
		{
			return false;
		}

		bool previous = _drawHeading.DrawCanvas;
		_drawHeading.DrawCanvas = false;
		try
		{
			using (Graphics g = Graphics.FromHdc(windowDc))
			{
				using (var context = new RenderContext(this, g, windowBounds, Renderer))
				{
					_headingFixedSize.Render(context);
				}
			}

			return true;
		}
		catch (Exception)
		{
			return false;
		}
		finally
		{
			_drawHeading.DrawCanvas = previous;
		}
	}

	/// <inheritdoc />
	protected override void OnBackdropCaptionBlitResult(bool succeeded)
	{
		if (!succeeded)
		{
			KryptonWindowComposition.ReportCaptionFallback(this);
		}
	}

	/// <summary>
	/// Process the WM_NCRBUTTONDOWN message when overriding window chrome.
	/// </summary>
	/// <param name="m">A Windows-based message.</param>
	/// <returns>True if the message was processed; otherwise false.</returns>
	protected override bool OnWM_NCRBUTTONDOWN(ref Message m)
	{
		var screenPoint = PointFromMessageLParam(m.LParam);
		Point windowPoint = ScreenToWindow(screenPoint);

		// Caption strip (including injected tabs): never let DefWndProc open the system menu.
		if (IsInTitleBarArea(screenPoint) || IsOverInteractiveChromeView(windowPoint))
		{
			WindowChromeRightMouseDown(windowPoint);
			m.Result = IntPtr.Zero;
			return true;
		}

		return base.OnWM_NCRBUTTONDOWN(ref m);
	}

	/// <summary>
	/// Process the WM_NCRBUTTONUP message when overriding window chrome.
	/// </summary>
	/// <param name="m">A Windows-based message.</param>
	/// <returns>True if the message was processed; otherwise false.</returns>
	protected override bool OnWM_NCRBUTTONUP(ref Message m)
	{
		var screenPoint = PointFromMessageLParam(m.LParam);
		Point windowPoint = ScreenToWindow(screenPoint);

		if (IsInTitleBarArea(screenPoint) || IsOverInteractiveChromeView(windowPoint))
		{
			WindowChromeRightMouseUp(windowPoint);
			m.Result = IntPtr.Zero;
			return true;
		}

		return base.OnWM_NCRBUTTONUP(ref m);
	}

	/// <summary>
	/// Process the WM_NCLBUTTONDOWN message when overriding window chrome.
	/// </summary>
	/// <param name="m">A Windows-based message.</param>
	/// <returns>True if the message was processed; otherwise false.</returns>
	protected override bool OnWM_NCLBUTTONDOWN(ref Message m)
	{
		using var context = new ViewLayoutContext(this, Renderer);
		// Discover if the form icon is being Displayed
		if (_drawContent.IsImageDisplayed(context))
		{
			// Extract the point in screen coordinates
			var screenPoint = PointFromMessageLParam(m.LParam);

			// Convert to window coordinates
			Point windowPoint = ScreenToWindow(screenPoint);

			// Is the mouse over the Application icon image area
			if (_drawContent.ImageRectangle(context).Contains(windowPoint))
			{
				if (!SystemMenuValues.Enabled)
				{
					// Make this work for the offset Application Icon when ButtonSpecs are left aligned
					PI.PostMessage(Handle, PI.WM_.CONTEXTMENU, Handle, m.LParam);
					return true;
				}
			}
		}

		return base.OnWM_NCLBUTTONDOWN(ref m);
	}

	/// <summary>
	/// Process the left mouse down event.
	/// </summary>
	/// <param name="windowPoint">Window coordinate of the mouse down.</param>
	/// <returns>True if event is processed; otherwise false.</returns>
	protected override bool WindowChromeLeftMouseDown(Point windowPoint)
	{
		// Restore the pre-snap size before DefWindowProc starts the caption move.
		if (_toolkitSnapActive && IsSnapLayoutCaptionDragPoint(windowPoint))
		{
			UnsnapForCaptionDrag(windowPoint);
		}

		// Let base class perform standard processing of the event
		var ret = base.WindowChromeLeftMouseDown(windowPoint);

		// Has pressing down made a view active and indicated it also wants to capture mouse?
		if (ViewManager is { ActiveView: not null, MouseCaptured: true })
		{
			StartCapture(ViewManager.ActiveView);
			ret = true;
		}

		return ret;
	}

	/// <summary>
	/// Non-client inset used for layout. Sprite themes draw a frame thinner than the system padded border,
	/// so the client starts at that frame instead of leaving a band of caption colour inside it.
	/// </summary>
	private Padding WindowChromeBorders()
	{
		if (FormBorderStyle == FormBorderStyle.None)
		{
			return Padding.Empty;
		}

		Padding borders = RealWindowBorders;
		if (GetWindowState() == FormWindowState.Maximized || Renderer is not RenderWindowsXPSprite)
		{
			return borders;
		}

		int frame = StateCommon?.Border.GetBorderWidth(PaletteState.Normal) ?? 0;
		if (frame <= 0 || frame >= borders.Left)
		{
			return borders;
		}

		return new Padding(frame, borders.Top, frame, frame);
	}

	/// <inheritdoc />
	protected override bool OnWM_NCCALCSIZE(ref Message m)
	{
		// Does the LParam contain a RECT or an NCCALCSIZE_PARAMS
		if (m.WParam != IntPtr.Zero)
		{
			// FormBorderStyle.None must keep a zero non-client so no caption band or 3D edge remains.
			Padding borders = WindowChromeBorders();

			// If caption should be hidden, set top border to 0 to prevent white band
			if (ShouldHideCaption())
			{
				borders = new Padding(borders.Left, 0, borders.Right, borders.Bottom);
			}

			// Extract the Win32 NCCALCSIZE_PARAMS structure from LPARAM
			PI.NCCALCSIZE_PARAMS calcsize = (PI.NCCALCSIZE_PARAMS)m.GetLParam(typeof(PI.NCCALCSIZE_PARAMS))!;

			// Reduce provided RECT by the borders
			calcsize.rectProposed.left += borders.Left;
			calcsize.rectProposed.top += borders.Top;
			calcsize.rectProposed.right -= borders.Right;
			calcsize.rectProposed.bottom -= borders.Bottom;

			// Put back the modified structure
			Marshal.StructureToPtr(calcsize, m.LParam, false);
		}

		// Message processed, do not pass onto base class for processing
		return true;
	}

	protected override void OnMove(EventArgs e)
	{
		base.OnMove(e);
		SyncCaptionChromeHosts();
	}

	/// <inheritdoc />
	protected override void OnResize(EventArgs e)
	{
		base.OnResize(e);

		// Maximizing replaces a toolkit snap. Windows then restores to the snapped rectangle.
		if (!_applyingToolkitSnap && _toolkitSnapActive && WindowState == FormWindowState.Maximized)
		{
			ClearToolkitSnapState();
		}
	}

	/// <inheritdoc />
	protected override void WindowChromeMouseLeave()
	{
		base.WindowChromeMouseLeave();

		if (!CanShowToolkitSnapLayoutPopup())
		{
			StopSnapLayoutHoverTimer();
			return;
		}

		if (IsSnapLayoutPopupOpen())
		{
			if (!IsCursorOverMaxButton() && !IsCursorOverSnapLayoutPopup())
			{
				ScheduleSnapLayoutDismiss();
			}
		}
		else
		{
			StopSnapLayoutHoverTimer();
		}
	}

	#endregion

	#region Implementation

	/// <summary>
	/// Restores the bounds saved before the last toolkit snap.
	/// </summary>
	/// <returns><see langword="true"/> when a toolkit snap was active.</returns>
	internal bool TryRestoreToolkitSnap()
	{
		if (!_toolkitSnapActive)
		{
			return false;
		}

		Rectangle saved = _preSnapBounds;
		ClearToolkitSnapState();
		if (saved.Width < 1 || saved.Height < 1)
		{
			return true;
		}

		_applyingToolkitSnap = true;
		try
		{
			if (WindowState != FormWindowState.Normal)
			{
				WindowState = FormWindowState.Normal;
			}

			SetBounds(saved.X, saved.Y, saved.Width, saved.Height, BoundsSpecified.All);
		}
		finally
		{
			_applyingToolkitSnap = false;
		}

		PerformNeedPaint(true);
		return true;
	}

	/// <summary>
	/// Shell snap menu is requested only for <see cref="KryptonSnapLayoutMode.System"/>,
	/// plus MDI children and the designer, which keep the historical hit-test.
	/// </summary>
	/// <summary>
	/// Form value, or <see cref="SnapLayoutValues.Mode"/> when this form inherits.
	/// <see cref="KryptonSnapLayoutMode.Inherit"/> from the manager is the Windows menu.
	/// </summary>
	private KryptonSnapLayoutMode EffectiveSnapLayouts()
	{
		KryptonSnapLayoutMode mode = _snapLayouts == KryptonSnapLayoutMode.Inherit
			? KryptonManager.SnapLayoutValues.Mode
			: _snapLayouts;
		return mode == KryptonSnapLayoutMode.Inherit
			? KryptonSnapLayoutMode.System
			: mode;
	}

	private void OnSnapLayoutModeChanged(object? sender, EventArgs e)
	{
		if (_snapLayouts == KryptonSnapLayoutMode.Inherit)
		{
			DismissSnapLayoutPopup();
		}
	}

	private bool UseSystemSnapLayoutHitTest() =>
		IsMdiChild
		|| DesignMode
		|| CommonHelper.DesignMode()
		|| EffectiveSnapLayouts() == KryptonSnapLayoutMode.System;

	private bool CanShowToolkitSnapLayoutPopup()
	{
		if (EffectiveSnapLayouts() != KryptonSnapLayoutMode.Toolkit
			|| IsMdiChild
			|| IsDisposed
			|| Disposing
			|| !IsHandleCreated
			|| InertForm
			|| DesignMode
			|| CommonHelper.DesignMode()
			|| !MaximizeBox
			|| !ControlBox
			|| WindowState == FormWindowState.Minimized)
		{
			return false;
		}

		return FormBorderStyle is FormBorderStyle.Sizable or FormBorderStyle.SizableToolWindow;
	}

	private void UpdateSnapLayoutHover(Point windowPoint)
	{
		if (!CanShowToolkitSnapLayoutPopup())
		{
			StopSnapLayoutHoverTimer();
			DismissSnapLayoutPopup();
			return;
		}

		bool overButton = GetControlBoxHitRectangle(ButtonSpecMax).Contains(windowPoint);
		bool overPopup = IsCursorOverSnapLayoutPopup();
		if (overButton || overPopup)
		{
			CancelSnapLayoutDismiss();
			if (overButton && !IsSnapLayoutPopupOpen())
			{
				StartSnapLayoutHoverTimer();
			}

			return;
		}

		StopSnapLayoutHoverTimer();
		if (IsSnapLayoutPopupOpen())
		{
			ScheduleSnapLayoutDismiss();
		}
	}

	private void StartSnapLayoutHoverTimer()
	{
		if (_snapLayoutHoverTimer == null)
		{
			_snapLayoutHoverTimer = new Timer { Interval = SnapLayoutHoverDelayMs };
			_snapLayoutHoverTimer.Tick += OnSnapLayoutHoverTick;
		}

		if (!_snapLayoutHoverTimer.Enabled)
		{
			_snapLayoutHoverTimer.Start();
		}
	}

	private void StopSnapLayoutHoverTimer() => _snapLayoutHoverTimer?.Stop();

	private void OnSnapLayoutHoverTick(object? sender, EventArgs e)
	{
		StopSnapLayoutHoverTimer();
		if (!CanShowToolkitSnapLayoutPopup() || IsSnapLayoutPopupOpen() || !IsCursorOverMaxButton())
		{
			return;
		}

		ShowSnapLayoutPopup();
	}

	private void ScheduleSnapLayoutDismiss()
	{
		if (_snapLayoutDismissTimer == null)
		{
			_snapLayoutDismissTimer = new Timer { Interval = SnapLayoutDismissDelayMs };
			_snapLayoutDismissTimer.Tick += OnSnapLayoutDismissTick;
		}

		if (!_snapLayoutDismissTimer.Enabled)
		{
			_snapLayoutDismissTimer.Start();
		}
	}

	private void CancelSnapLayoutDismiss() => _snapLayoutDismissTimer?.Stop();

	private void OnSnapLayoutDismissTick(object? sender, EventArgs e)
	{
		CancelSnapLayoutDismiss();
		if (!IsCursorOverMaxButton() && !IsCursorOverSnapLayoutPopup())
		{
			DismissSnapLayoutPopup();
		}
	}

	private void ShowSnapLayoutPopup()
	{
		PaletteBase? palette = GetResolvedPalette() ?? KryptonManager.CurrentGlobalPalette;
		if (palette == null)
		{
			return;
		}

		Rectangle work = Screen.FromHandle(Handle).WorkingArea;
		KryptonSnapLayoutCard[] cards = KryptonSnapLayoutCatalog.GetCards(
			work.Size,
			MinimumSize,
			UsesRtlFormButtonLayout(),
			KryptonManager.SnapLayoutValues.CustomLayouts.Snapshot(),
			KryptonManager.SnapLayoutValues.IncludeBuiltinLayouts);
		if (cards.Length == 0)
		{
			return;
		}

		DismissSnapLayoutPopup();
		IRenderer renderer = Renderer ?? palette.GetRenderer();
		var popup = new VisualSnapLayoutPopup(palette, renderer, Icon);
		popup.ZoneSelected += OnSnapLayoutZoneSelected;
		popup.PointerLeft += OnSnapLayoutPointerLeft;
		popup.DismissedDelegate = OnSnapLayoutDismissed;
		_snapLayoutPopup = popup;

		Rectangle button = GetControlBoxHitRectangle(ButtonSpecMax);
		Point origin = WindowPointToScreen(button.Location);
		var anchor = new Rectangle(origin.X, origin.Y, button.Width, button.Height);
		popup.ShowBelow(anchor, cards, work, Handle);
	}

	private void OnSnapLayoutZoneSelected(object? sender, KryptonSnapLayoutZoneEventArgs e)
	{
		if (IsDisposed || !IsHandleCreated)
		{
			DismissSnapLayoutPopup();
			return;
		}

		Rectangle work = Screen.FromHandle(Handle).WorkingArea;
		if (e.IsGroupRestore && e.CardZones.Length > 0)
		{
			RestoreSnapGroup(e.CardZones, work);
			return;
		}

		ApplyToolkitSnap(e.CardZones, e.ZoneIndex, work, offerAssist: true);
	}

	private void OnSnapLayoutPointerLeft(object? sender, EventArgs e)
	{
		if (!IsCursorOverMaxButton() && !IsCursorOverSnapLayoutPopup())
		{
			ScheduleSnapLayoutDismiss();
		}
	}

	private void OnSnapLayoutDismissed(object? sender, EventArgs e)
	{
		if (ReferenceEquals(_snapLayoutPopup, sender))
		{
			_snapLayoutPopup = null;
		}
	}

	/// <summary>
	/// Snaps this form into a zone of a card and optionally opens Assist for the remaining zones.
	/// </summary>
	/// <param name="cardZones">Zones of the chosen card.</param>
	/// <param name="zoneIndex">Index of the zone this form occupies.</param>
	/// <param name="workArea">Monitor work area.</param>
	/// <param name="offerAssist"><see langword="true"/> to offer peer forms for empty zones.</param>
	internal void ApplyToolkitSnap(KryptonSnapLayoutZone[] cardZones, int zoneIndex, Rectangle workArea, bool offerAssist)
	{
		DismissSnapLayoutPopup();
		DismissSnapAssistPopup();
		if (cardZones == null || cardZones.Length == 0
			|| zoneIndex < 0 || zoneIndex >= cardZones.Length
			|| workArea.Width < 1 || workArea.Height < 1 || IsDisposed)
		{
			return;
		}

		Rectangle target = KryptonSnapLayoutCatalog.ToScreen(workArea, cardZones[zoneIndex]);
		ApplyToolkitSnapBounds(target);

		if (KryptonManager.SnapLayoutValues.RememberGroups)
		{
			KryptonSnapGroupRegistry.Register(this, cardZones, zoneIndex, workArea);
		}

		if (offerAssist
			&& KryptonManager.SnapLayoutValues.ShowAssist
			&& cardZones.Length > 1)
		{
			BeginSnapAssist(cardZones, zoneIndex, workArea);
		}
	}

	private void ApplyToolkitSnapBounds(Rectangle target)
	{
		if (target.Width < 1 || target.Height < 1 || IsDisposed)
		{
			return;
		}

		// A second zone keeps the original restored bounds, not the current snapped rectangle.
		if (!_toolkitSnapActive)
		{
			_preSnapBounds = WindowState == FormWindowState.Maximized
				&& RestoreBounds.Width > 0
				&& RestoreBounds.Height > 0
				? RestoreBounds
				: Bounds;
		}

		_applyingToolkitSnap = true;
		try
		{
			if (WindowState != FormWindowState.Normal)
			{
				WindowState = FormWindowState.Normal;
			}

			SetBounds(target.X, target.Y, target.Width, target.Height, BoundsSpecified.All);
		}
		finally
		{
			_applyingToolkitSnap = false;
		}

		_snappedBounds = Bounds;
		_toolkitSnapActive = true;
		PerformNeedPaint(true);
	}

	private void RestoreSnapGroup(KryptonSnapLayoutZone[] cardZones, Rectangle workArea)
	{
		DismissSnapLayoutPopup();
		DismissSnapAssistPopup();
		if (!KryptonSnapGroupRegistry.TryGetGroup(cardZones, workArea, out KryptonSnapGroupMember[] members))
		{
			return;
		}

		// Last activated is the form that opened the menu when it is in the group.
		for (int i = 0; i < members.Length; i++)
		{
			KryptonSnapGroupMember member = members[i];
			if (member.Form.IsDisposed)
			{
				continue;
			}

			member.Form.ApplyToolkitSnap(cardZones, member.ZoneIndex, workArea, offerAssist: false);
		}

		for (int i = 0; i < members.Length; i++)
		{
			KryptonForm form = members[i].Form;
			if (!form.IsDisposed && form.IsHandleCreated && !ReferenceEquals(form, this))
			{
				form.Activate();
			}
		}

		if (!IsDisposed)
		{
			Activate();
		}
	}

	private void BeginSnapAssist(KryptonSnapLayoutZone[] cardZones, int occupiedZoneIndex, Rectangle workArea)
	{
		_assistRemainingZones.Clear();
		for (int i = 0; i < cardZones.Length; i++)
		{
			if (i != occupiedZoneIndex)
			{
				_assistRemainingZones.Add(i);
			}
		}

		if (_assistRemainingZones.Count == 0)
		{
			return;
		}

		KryptonSnapLayoutZone[] remaining = new KryptonSnapLayoutZone[_assistRemainingZones.Count];
		for (int i = 0; i < _assistRemainingZones.Count; i++)
		{
			remaining[i] = cardZones[_assistRemainingZones[i]];
		}

		KryptonForm[] peers = KryptonSnapGroupRegistry.CollectAssistPeers(this, remaining, workArea);
		if (peers.Length == 0)
		{
			return;
		}

		_assistCardZones = KryptonSnapGroupRegistry.CloneZones(cardZones);
		_assistWorkArea = workArea;
		ShowSnapAssist(peers);
	}

	private void ShowSnapAssist(KryptonForm[] peers)
	{
		DisposeSnapAssistPopupUi();
		if (_assistCardZones == null || _assistRemainingZones.Count == 0 || peers.Length == 0)
		{
			return;
		}

		PaletteBase? palette = GetResolvedPalette() ?? KryptonManager.CurrentGlobalPalette;
		if (palette == null)
		{
			return;
		}

		int nextZone = _assistRemainingZones[0];
		string instruction = @"Snap into remaining zone " + (nextZone + 1);
		IRenderer renderer = Renderer ?? palette.GetRenderer();
		var assist = new VisualSnapLayoutAssistPopup(palette, renderer);
		assist.PeerSelected += OnSnapAssistPeerSelected;
		assist.Cancelled += OnSnapAssistCancelled;
		_snapAssistPopup = assist;
		Rectangle anchor = Bounds;
		assist.ShowPeers(anchor, peers, _assistWorkArea, instruction);
	}

	private void OnSnapAssistPeerSelected(object? sender, KryptonSnapLayoutAssistEventArgs e)
	{
		if (_assistCardZones == null || _assistRemainingZones.Count == 0 || e.Form.IsDisposed)
		{
			DismissSnapAssistPopup();
			return;
		}

		int zoneIndex = _assistRemainingZones[0];
		_assistRemainingZones.RemoveAt(0);
		e.Form.ApplyToolkitSnap(_assistCardZones, zoneIndex, _assistWorkArea, offerAssist: false);

		if (_assistRemainingZones.Count == 0)
		{
			DismissSnapAssistPopup();
			return;
		}

		KryptonSnapLayoutZone[] remaining = new KryptonSnapLayoutZone[_assistRemainingZones.Count];
		for (int i = 0; i < _assistRemainingZones.Count; i++)
		{
			remaining[i] = _assistCardZones[_assistRemainingZones[i]];
		}

		KryptonForm[] peers = KryptonSnapGroupRegistry.CollectAssistPeers(this, remaining, _assistWorkArea);
		if (peers.Length == 0)
		{
			DismissSnapAssistPopup();
			return;
		}

		ShowSnapAssist(peers);
	}

	private void OnSnapAssistCancelled(object? sender, EventArgs e) => DismissSnapAssistPopup();

	private void DisposeSnapAssistPopupUi()
	{
		VisualSnapLayoutAssistPopup? assist = _snapAssistPopup;
		_snapAssistPopup = null;
		if (assist == null || assist.IsDisposed)
		{
			return;
		}

		assist.PeerSelected -= OnSnapAssistPeerSelected;
		assist.Cancelled -= OnSnapAssistCancelled;
		assist.Dispose();
	}

	private void DismissSnapAssistPopup()
	{
		DisposeSnapAssistPopupUi();
		_assistCardZones = null;
		_assistRemainingZones.Clear();
		_assistWorkArea = Rectangle.Empty;
	}

	private void UnsnapForCaptionDrag(Point windowPoint)
	{
		Rectangle saved = _preSnapBounds;
		ClearToolkitSnapState();
		if (saved.Width < 1 || saved.Height < 1)
		{
			return;
		}

		int currentWidth = Math.Max(1, Width);
		int offsetX = Math.Max(0, Math.Min(currentWidth - 1, windowPoint.X));
		int newOffsetX = (int)Math.Round(offsetX * (saved.Width / (double)currentWidth));
		newOffsetX = Math.Max(0, Math.Min(Math.Max(0, saved.Width - 1), newOffsetX));
		Point cursor = Cursor.Position;

		_applyingToolkitSnap = true;
		try
		{
			if (WindowState != FormWindowState.Normal)
			{
				WindowState = FormWindowState.Normal;
			}

			SetBounds(cursor.X - newOffsetX, cursor.Y - Math.Max(0, windowPoint.Y), saved.Width, saved.Height, BoundsSpecified.All);
		}
		finally
		{
			_applyingToolkitSnap = false;
		}

		PerformNeedPaint(true);
	}

	private bool IsSnapLayoutCaptionDragPoint(Point windowPoint)
	{
		if (GetControlBoxHitRectangle(ButtonSpecClose).Contains(windowPoint)
			|| GetControlBoxHitRectangle(ButtonSpecMax).Contains(windowPoint)
			|| GetControlBoxHitRectangle(ButtonSpecMin).Contains(windowPoint)
			|| GetControlBoxHitRectangle(ButtonSpecHelp).Contains(windowPoint))
		{
			return false;
		}

		if (!_drawHeading.ClientRectangle.Contains(windowPoint))
		{
			return false;
		}

		ViewBase? view = ViewManager?.Root.ViewFromPoint(windowPoint);
		return view?.FindMouseController() is not ButtonController;
	}

	private void ClearToolkitSnapState()
	{
		if (!_toolkitSnapActive && _preSnapBounds.IsEmpty)
		{
			return;
		}

		_toolkitSnapActive = false;
		_preSnapBounds = Rectangle.Empty;
		_snappedBounds = Rectangle.Empty;
		KryptonSnapGroupRegistry.Unregister(this);
		PerformNeedPaint(false);
	}

	private void NoteToolkitSnapExitSizeMove()
	{
		if (_applyingToolkitSnap || !_toolkitSnapActive)
		{
			return;
		}

		if (!BoundsNear(_snappedBounds, Bounds))
		{
			ClearToolkitSnapState();
		}
	}

	private static bool BoundsNear(Rectangle left, Rectangle right) =>
		Math.Abs(left.X - right.X) <= 4
		&& Math.Abs(left.Y - right.Y) <= 4
		&& Math.Abs(left.Width - right.Width) <= 4
		&& Math.Abs(left.Height - right.Height) <= 4;

	private void DismissSnapLayoutPopup()
	{
		StopSnapLayoutHoverTimer();
		CancelSnapLayoutDismiss();
		VisualSnapLayoutPopup? popup = _snapLayoutPopup;
		_snapLayoutPopup = null;
		if (popup == null || popup.IsDisposed)
		{
			return;
		}

		if (VisualPopupManager.Singleton.IsTracking && ReferenceEquals(VisualPopupManager.Singleton.CurrentPopup, popup))
		{
			VisualPopupManager.Singleton.EndPopupTracking(popup);
		}

		if (!popup.IsDisposed)
		{
			popup.Dispose();
		}
	}

	private bool IsSnapLayoutPopupOpen() => _snapLayoutPopup is { IsDisposed: false, Visible: true };

	private bool IsCursorOverMaxButton()
	{
		if (!IsHandleCreated)
		{
			return false;
		}

		Point windowPoint = ScreenToWindow(Cursor.Position);
		return GetControlBoxHitRectangle(ButtonSpecMax).Contains(windowPoint);
	}

	private bool IsCursorOverSnapLayoutPopup()
	{
		if (_snapLayoutPopup == null || _snapLayoutPopup.IsDisposed || !_snapLayoutPopup.IsHandleCreated)
		{
			return false;
		}

		Rectangle screen = _snapLayoutPopup.RectangleToScreen(_snapLayoutPopup.ClientRectangle);
		screen.Inflate(8, 8);
		return screen.Contains(Cursor.Position);
	}

	private Point WindowPointToScreen(Point windowPoint)
	{
		if (IsHandleCreated)
		{
			var windowRect = new PI.RECT();
			if (PI.GetWindowRect(Handle, ref windowRect))
			{
				return new Point(windowRect.left + windowPoint.X, windowRect.top + windowPoint.Y);
			}
		}

		return PointToScreen(windowPoint);
	}

	private IPaletteDouble GetFormPaletteState() => WindowActive ? StateActive : StateInactive;

	private void OnFormBorderStyleChanged()
	{
		// KryptonForm uses ButtonSpecs for Form control buttons.
		// Those need synchronizing when the FormBorderStyle changes.
		// Once the style has change the user can adjust the buttons to the liking.
		// User configured buttons are changed once the FormBorderStyle changes.

		switch (FormBorderStyle)
		{
			case FormBorderStyle.None:
				ControlBox = false;
				MinimizeBox = false;
				MaximizeBox = false;
				CloseBox = false;
				break;

			case FormBorderStyle.FixedSingle:
			case FormBorderStyle.Fixed3D:
			case FormBorderStyle.FixedDialog:
			case FormBorderStyle.Sizable:
				ControlBox = true;
				MinimizeBox = true;
				MaximizeBox = true;
				CloseBox = true;
				break;

			case FormBorderStyle.FixedToolWindow:
			case FormBorderStyle.SizableToolWindow:
				ControlBox = false;
				MinimizeBox = false;
				MaximizeBox = false;
				CloseBox = true;
				break;
		}

		SyncCaptionChromeHosts();
	}

	private Icon? GetDefinedIcon()
	{
		// Are we allowed to try and show an icon?
		if (AllowIconDisplay)
		{
			// Only some of the border styles show an icon
			switch (FormBorderStyle)
			{
				case FormBorderStyle.Sizable:
				case FormBorderStyle.Fixed3D:
				case FormBorderStyle.FixedSingle:
					// Only show icon if Form properties allow it
					if (ShowIcon && ControlBox)
					{
						return Icon;
					}
					break;
			}
		}

		return null;
	}

	/// <summary>
	/// Gets the heading docker used for caption layout.
	/// </summary>
	protected ViewDrawDocker DrawHeading => _drawHeading;

	/// <summary>
	/// Gets a value indicating whether the caption area is currently hidden.
	/// </summary>
	protected bool IsCaptionHidden => ShouldHideCaption();

	/// <summary>
	/// Releases owned windows that host caption controls.
	/// </summary>
	/// <remarks>Overridden by <see cref="KryptonCaptionForm"/>.</remarks>
	protected virtual void DisposeCaptionChromeHosts()
	{
	}

	/// <summary>
	/// Moves owned caption hosts onto their laid-out slots.
	/// </summary>
	/// <remarks>Overridden by <see cref="KryptonCaptionForm"/>.</remarks>
	protected virtual void SyncCaptionChromeHosts()
	{
	}

	/// <summary>
	/// <see langword="true"/> when <paramref name="windowPoint"/> is over a caption control slot.
	/// </summary>
	/// <param name="windowPoint">Point in window coordinates.</param>
	/// <returns><see langword="true"/> when the point is over caption chrome hosting.</returns>
	/// <remarks>Overridden by <see cref="KryptonCaptionForm"/>.</remarks>
	protected virtual bool HitTestCaptionChrome(Point windowPoint) => false;

	/// <summary>
	/// Reserves caption space for hosted caption controls before the heading is laid out.
	/// </summary>
	/// <returns><see langword="true"/> when a layout is required.</returns>
	/// <remarks>Overridden by <see cref="KryptonCaptionForm"/>.</remarks>
	protected virtual bool PrepareCaptionChromeSlots() => false;

	/// <summary>
	/// Places centre-aligned caption controls after the heading layout.
	/// </summary>
	/// <param name="context">Context from the heading layout that just completed.</param>
	/// <remarks>Overridden by <see cref="KryptonCaptionForm"/>.</remarks>
	protected virtual void PlaceCaptionChromeCenter(ViewLayoutContext context)
	{
	}

	/// <summary>
	/// Determines if the caption area should be hidden (no text, no icon, no control box, no visible buttons).
	/// </summary>
	/// <returns>True if caption should be hidden; otherwise false.</returns>
	private bool ShouldHideCaption()
	{
		// FormBorderStyle.None never has a caption; Text may still be set for the taskbar / MDI.
		if (FormBorderStyle == FormBorderStyle.None)
		{
			return true;
		}
		bool hasVisibleButtons = false;
		foreach (ButtonSpecView bsv in _buttonManager.ButtonSpecViews)
		{
			if (bsv.ViewCenter.Visible && bsv.ViewButton.Enabled)
			{
				hasVisibleButtons = true;
				break;
			}
		}

		// Hide caption if no control box, no text, no icon, and no visible buttons
		return !ControlBox
			   && string.IsNullOrEmpty(GetShortText())
			   && GetDefinedIcon() == null
			   && !hasVisibleButtons;
	}

	private void SetHeaderStyle(ViewDrawDocker drawDocker,
		PaletteTripleMetricRedirect palette,
		HeaderStyle style)
	{
		palette.SetStyles(style);

		switch (style)
		{
			case HeaderStyle.Primary:
				_buttonManager.SetDockerMetrics(drawDocker, palette,
					PaletteMetricInt.HeaderButtonEdgeInsetPrimary,
					PaletteMetricPadding.HeaderButtonPaddingPrimary);
				break;

			case HeaderStyle.Secondary:
				_buttonManager.SetDockerMetrics(drawDocker, palette,
					PaletteMetricInt.HeaderButtonEdgeInsetSecondary,
					PaletteMetricPadding.HeaderButtonPaddingSecondary);
				break;

			case HeaderStyle.DockActive:
				_buttonManager.SetDockerMetrics(drawDocker, palette,
					PaletteMetricInt.HeaderButtonEdgeInsetDockActive,
					PaletteMetricPadding.HeaderButtonPaddingDockActive);
				break;

			case HeaderStyle.DockInactive:
				_buttonManager.SetDockerMetrics(drawDocker, palette,
					PaletteMetricInt.HeaderButtonEdgeInsetDockInactive,
					PaletteMetricPadding.HeaderButtonPaddingDockInactive);
				break;

			case HeaderStyle.Form:
				_buttonManager.SetDockerMetrics(drawDocker, palette,
					PaletteMetricInt.HeaderButtonEdgeInsetForm,
					PaletteMetricInt.HeaderButtonEdgeInsetFormRight,
					PaletteMetricPadding.HeaderButtonPaddingForm);
				break;

			case HeaderStyle.Calendar:
				_buttonManager.SetDockerMetrics(drawDocker, palette,
					PaletteMetricInt.HeaderButtonEdgeInsetCalendar,
					PaletteMetricPadding.HeaderButtonPaddingCalendar);
				break;

			case HeaderStyle.Custom1:
				_buttonManager.SetDockerMetrics(drawDocker, palette,
					PaletteMetricInt.HeaderButtonEdgeInsetCustom1,
					PaletteMetricPadding.HeaderButtonPaddingCustom1);
				break;

			case HeaderStyle.Custom2:
				_buttonManager.SetDockerMetrics(drawDocker, palette,
					PaletteMetricInt.HeaderButtonEdgeInsetCustom2,
					PaletteMetricPadding.HeaderButtonPaddingCustom2);
				break;

			case HeaderStyle.Custom3:
				_buttonManager.SetDockerMetrics(drawDocker, palette,
					PaletteMetricInt.HeaderButtonEdgeInsetCustom3,
					PaletteMetricPadding.HeaderButtonPaddingCustom3);
				break;

			default:
				// Should never happen!
				Debug.Assert(false);
				Shared.DebugTools.NotImplemented(style.ToString());
				break;
		}
	}

	private bool CheckViewLayout()
	{
		// Cannot process a message for a disposed control
		if (!IsDisposed && !Disposing)
		{
			// Do we have a manager to use for laying out?
			if (ViewManager != null)
			{
				// Make sure the max/restore setting is correct.
				// A toolkit snap stays Normal, so the glyph follows the snap flag as well as WindowState.
				bool showRestore = WindowState == FormWindowState.Maximized
					|| (WindowState == FormWindowState.Normal && _toolkitSnapActive);
				ButtonSpecMax.ButtonSpecType = showRestore
					? PaletteButtonSpecStyle.FormRestore
					: PaletteButtonSpecStyle.FormMax;

				// Make sure the min/restore setting is correct
				if (WindowState == FormWindowState.Minimized)
				{
					ButtonSpecMin.ButtonSpecType = PaletteButtonSpecStyle.FormRestore;
					_drawDocker.StatusStrip = null;
				}
				else
				{
					ButtonSpecMin.ButtonSpecType = PaletteButtonSpecStyle.FormMin;
					// Make sure the top level form docker has the status strip being merged
					_drawDocker.StatusStrip = StatusStripMerging ? _statusStrip : null;
				}

				// Recreate buttons to get latest state
				_buttonManager.RefreshButtons();

				// Never set the header style unless it has changed, as it causes a relayout
				if (_headerStyle != _headerStylePrev)
				{
					// Ensure the header style matches the form border style
					SetHeaderStyle(_drawHeading, StateCommon!.Header, _headerStyle);
					// Remember last header style set
					_headerStylePrev = _headerStyle;
				}

				// Update the heading to enforce a fixed Material-like caption height when Material renderer is active
				bool shouldHideCaption = ShouldHideCaption();

				if (shouldHideCaption)
				{
					// Hide the caption area when there's nothing to display
					_headingFixedSize.FixedSize = Size.Empty;
					_headingFixedSize.Visible = false;
				}
				else
				{
					// Ensure the heading is visible
					_headingFixedSize.Visible = true;

					if (Renderer is RenderMaterial)
					{
						const int materialCaptionHeight = 44; // px
						_headingFixedSize.FixedSize = new Size(materialCaptionHeight, materialCaptionHeight);
					}
					else
					{
						Padding windowBorders = RealWindowBorders;
						_headingFixedSize.FixedSize = new Size(windowBorders.Top, windowBorders.Top);
					}
				}

				// A change in window state since last time requires a layout
				if (_lastWindowState != GetWindowState())
				{
					_lastWindowState = GetWindowState();
					NeedLayout = true;
				}

				// Text can change because of a minimized/maximized MDI child so need
				// to watch out for the change and ensure a layout occurs
				if (_oldText != GetShortText())
				{
					_oldText = GetShortText();
					NeedLayout = true;
				}

				// If any of the buttons are tracking or pressed then need to layout
				if (!NeedLayout)
				{
					var notNormal = false;
					foreach (ButtonSpecView bsv in _buttonManager.ButtonSpecViews)
					{
						notNormal = bsv.ViewButton.State switch
						{
							PaletteState.Tracking or PaletteState.Pressed => true,
							_ => notNormal
						};
					}

					if (_lastNotNormal != notNormal)
					{
						_lastNotNormal = notNormal;
						NeedLayout = true;
					}
				}

				if (PrepareCaptionChromeSlots())
				{
					NeedLayout = true;
				}

				// Is a layout required?
				if (NeedLayout
					|| (GetDefinedIcon() != _cacheIcon)
				   )
				{
					Rectangle realWindowRectangle = RealWindowRectangle;
					// Ask the view to perform a layout
					if (GetWindowState() == FormWindowState.Maximized)
					{
						if (MdiParent == null)
						{
							// Get the size of each window border
							var xBorder = PI.GetSystemMetrics(PI.SM_.CXSIZEFRAME) * 2;
							// Reduce the Bounds by the padding on all but the top
							realWindowRectangle.Width -= xBorder;
						}
					}

					using (var context = new ViewLayoutContext(ViewManager, this, realWindowRectangle, Renderer))
					{
						ViewManager.Layout(context);
						PlaceCaptionChromeCenter(context);
					}

					// Layout not needed until next indicated
					NeedLayout = false;

					// If in the maximized state we manually create the region
					if (GetWindowState() == FormWindowState.Maximized)
					{
						UpdateRegionForMaximized();
					}
					else
					{
						// Track the window state at the time the region is created
						_regionWindowState = WindowState;

						// WS_EX_LAYOUTRTL mirrors SetWindowRgn into logical coordinates, which
						// shifts the realized region by about the frame width and clips the
						// physical left chrome (issue #2103). Same workaround as maximized RTL (#2457).
						Region? newRegion = null;
						if (!UsesRtlFormButtonLayout())
						{
							using var context = new RenderContext(this, null, Bounds, Renderer);
							using GraphicsPath? path = _drawDocker.GetOuterBorderPath(context);
							if (path != null)
							{
								newRegion = new Region(path);
							}
						}

						if (!_firstCheckView)
						{
							SuspendPaint();
						}

						UpdateBorderRegion(newRegion);

						if (!_firstCheckView)
						{
							ResumePaint();
						}
					}

					// Next time around we suspend/resume the drawing
					_firstCheckView = false;
					return true;
				}
			}
		}

		return false;
	}

	private void PerformViewPaint(Graphics g, Rectangle rect)
	{
		// Cannot process a message for a disposed control
		if (!IsDisposed && !Disposing && (ViewManager != null))
		{
			// If we notice we have become maximized but the layout has not updated for
			// the maximized state then we need to update the region ourself right now
			if (GetWindowState() == FormWindowState.Maximized)
			{
				if (_regionWindowState != FormWindowState.Maximized)
				{
					UpdateRegionForMaximized();
				}
			}
			else if (MdiParent != null)
			{
				Color mdiColor = MdiParent.ActiveMdiChild == MdiParent
					? StateActive.Border.Color1
					: StateInactive.Border.Color1;
				g.FillRectangle(GetCachedBackBrush(mdiColor), rect); // Bug #????
			}
			else if (TransparencyKey == SharedStaticVariables.TRANSPARENCY_KEY_COLOR)
			{
				g.FillRectangle(Brushes.Magenta, rect); // Bug #1749
			}
			else
			{
				g.FillRectangle(GetCachedBackBrush(TransparencyKey), rect); // Bug #1749
			}

			// We draw the main form and header background
			_drawDocker.DrawCanvas = FormBorderStyle != FormBorderStyle.None;
			_drawHeading.DrawCanvas = FormBorderStyle != FormBorderStyle.None;

			// Perform actual painting of the view
			ViewManager.Paint(Renderer, new PaintEventArgs(g, rect));
		}
	}

	/// <summary>
	/// Returns a reusable solid brush for the requested colour, only allocating a new
	/// instance when the colour actually changes. Avoids a per-paint allocation on the
	/// non-glass background fill path (issue #3851).
	/// </summary>
	/// <param name="color">Background colour to fill with.</param>
	private SolidBrush GetCachedBackBrush(Color color)
	{
		if (_cacheBackBrush == null || _cacheBackBrush.Color != color)
		{
			_cacheBackBrush?.Dispose();
			_cacheBackBrush = new SolidBrush(color);
		}

		return _cacheBackBrush;
	}

	private void UpdateRegionForMaximized()
	{
		if (MdiParent == null)
		{
			// Fix for #2457, please do not remove!!!
			// For RTL layout mode, disable region clipping to prevent border issues
			if (RightToLeftLayout)
			{
				SuspendPaint();
				_regionWindowState = FormWindowState.Maximized;
				UpdateBorderRegion(null); // No region clipping in RTL mode
				ResumePaint();
				return;
			}

			// Get per-side border widths
			var formBorders = StateCommon?.Border as PaletteFormBorder;

			var (borderX, borderY) =
				formBorders?.BorderWidths(FormBorderStyle)
				?? (
					PI.GetSystemMetrics(PI.SM_.CXSIZEFRAME),
					PI.GetSystemMetrics(PI.SM_.CYSIZEFRAME)
				);

			// Convert to TOTAL border (this is REQUIRED for maximized Region)
			int totalBorderX = borderX * 2;
			int totalBorderY = borderY * 2;

			var maximizedRect = new Rectangle(
				totalBorderX,
				totalBorderY,
				Width - (totalBorderX * 2),
				Height - (totalBorderY * 2));

			SuspendPaint();
			_regionWindowState = FormWindowState.Maximized;
			UpdateBorderRegion(new Region(maximizedRect));
			ResumePaint();
		}
		else
		{
			// As a maximized Mdi Child we do not need any border region
			UpdateBorderRegion(null);
		}
	}

	private void UpdateBorderRegion(Region? newRegion)
	{
		if ((newRegion != null)
			&& (newRegion.IsEmpty(CreateGraphics()))
		   )
		{
			return;
		}

		// Cache the current region setting
		Region? oldRegion = Region;

		// Use the new region
		Region = newRegion;

		// Cleanup old region gracefully
		oldRegion?.Dispose();
	}

	private MdiClient? FindMdiClient()
	{
		foreach (Control control in Controls)
		{
			if (control is MdiClient mdiClient)
			{
				return mdiClient;
			}
		}

		return null;
	}

	private void HookMdiClient(MdiClient client)
	{
		if (ReferenceEquals(_hookedMdiClient, client))
		{
			return;
		}

		if (_hookedMdiClient != null)
		{
			_hookedMdiClient.HandleCreated -= OnMdiClientHandleCreated;
		}

		_hookedMdiClient = client;
		client.HandleCreated += OnMdiClientHandleCreated;
		if (client.IsHandleCreated)
		{
			OnMdiClientHandleCreated(client, EventArgs.Empty);
		}
	}

	private void OnMdiClientHandleCreated(object? sender, EventArgs e)
	{
		// MdiClient.OnHandleCreated stamps WS_EX_CLIENTEDGE after the host handle exists.
		// Strip it here (and once more on the next message) so the system frame is gone
		// before any child is created (issue #2922).
		SyncMdiClientEdgeForBorderlessFillChildren();
		if (IsHandleCreated && !IsDisposed)
		{
			BeginInvoke(new System.Windows.Forms.MethodInvoker(SyncMdiClientEdgeForBorderlessFillChildren));
		}
	}

	/// <summary>
	/// Paints the MDI client with the effective <see cref="MdiPanelStyle"/> colour when
	/// <see cref="KryptonManager.UseKryptonColorsOnForm"/> is enabled; otherwise uses
	/// <see cref="SystemColors.AppWorkspace"/> (issue #4685).
	/// </summary>
	private void ApplyMdiClientThemeBackColor()
	{
		if (!IsMdiContainer || IsDisposed)
		{
			return;
		}

		MdiClient? client = FindMdiClient();
		if (client == null)
		{
			return;
		}

		HookMdiClient(client);

		Color back;
		if (KryptonManager.UseKryptonColorsOnForm)
		{
			var palette = GetResolvedPalette() ?? KryptonManager.CurrentGlobalPalette;
			back = palette.GetBackColor1(MdiPanelStyle, PaletteState.Normal);
			if (back == SharedStaticVariables.EMPTY_COLOR || back.IsEmpty)
			{
				back = palette.GetBackColor1(PaletteBackStyle.PanelClient, PaletteState.Normal);
			}
		}
		else
		{
			back = SystemColors.AppWorkspace;
		}

		if (client.BackColor != back)
		{
			client.BackColor = back;
		}

		SyncMdiClientEdgeForBorderlessFillChildren();
	}

	private void OnAcrylicValuesChanged(object? sender, EventArgs e)
	{
		if (_applyingComposition)
		{
			return;
		}

		if (AcrylicValues.EnableAcrylic)
		{
			if (_backdrop != WindowBackdropType.Acrylic)
			{
				Backdrop = WindowBackdropType.Acrylic;
				return;
			}
		}
		else if (_backdrop == WindowBackdropType.Acrylic)
		{
			Backdrop = WindowBackdropType.None;
			return;
		}

		ApplyWindowComposition();
	}

	private void SyncAcrylicEnabledFromBackdrop()
	{
		bool enable = _backdrop == WindowBackdropType.Acrylic;
		if (AcrylicValues.EnableAcrylic == enable)
		{
			return;
		}

		_applyingComposition = true;
		try
		{
			AcrylicValues.EnableAcrylic = enable;
		}
		finally
		{
			_applyingComposition = false;
		}
	}

	private void ApplyWindowComposition()
	{
		if (_applyingComposition || IsDisposed)
		{
			return;
		}

		_applyingComposition = true;
		try
		{
			bool macPalette = GetResolvedPalette() is PaletteMacOSBase;
			if (_backdrop != WindowBackdropType.None && IsHandleCreated)
			{
				if (macPalette)
				{
					ClearMacWindowEffects();
				}
				else
				{
					// Drop a leftover accent blur without touching frame margins on a normal palette.
					PI.Dwm.Windows10EnableBlurBehind(Handle, false, Color.Empty);
				}
			}

			var request = new WindowBackdropRequest
			{
				Backdrop = _backdrop,
				TintColor = AcrylicValues.AcrylicColor,
				TintOpacityPercent = AcrylicValues.TintOpacityPercent,
				TitleBarTheme = _titleBarTheme,
				ExtendIntoCaption = _extendBackdropIntoCaption
			};

			KryptonWindowComposition.TryApply(this, request);
			WindowCompositionDiagnostics diagnostics = KryptonWindowComposition.GetDiagnostics(this);
			if (_backdrop != WindowBackdropType.None && macPalette)
			{
				diagnostics.NoteMacOsAccentOverridden();
			}

			bool showMaterial = diagnostics.IsApplied
								&& diagnostics.Backend != WindowCompositionBackend.None;
			SetClientBackdropSuppressed(showMaterial);

			if (_backdrop == WindowBackdropType.None)
			{
				ApplyMacOSFormWindowEffectsIfNeeded();
			}
		}
		finally
		{
			_applyingComposition = false;
		}
	}

	private void SetClientBackdropSuppressed(bool suppress)
	{
		if (_internalKryptonPanel == null)
		{
			return;
		}

		if (suppress)
		{
			if (!_clientDrawCaptured)
			{
				_clientDrawBeforeBackdrop = _internalKryptonPanel.StateCommon.Draw;
				_clientDrawCaptured = true;
			}

			_suppressClientBackdropFill = true;
			_internalKryptonPanel.StateCommon.Draw = InheritBool.False;
			if (_internalKryptonPanel.BackColor != Color.Transparent)
			{
				_internalKryptonPanel.BackColor = Color.Transparent;
			}

			_internalKryptonPanel.Invalidate();
			return;
		}

		if (!_suppressClientBackdropFill && !_clientDrawCaptured)
		{
			return;
		}

		_suppressClientBackdropFill = false;
		if (_clientDrawCaptured)
		{
			_internalKryptonPanel.StateCommon.Draw = _clientDrawBeforeBackdrop;
			_clientDrawCaptured = false;
		}

		ApplyFormClientThemeBackColor();
	}

	/// <summary>
	/// Syncs the internal panel style and form/panel <see cref="Control.BackColor"/> with the
	/// effective <see cref="PanelStyle"/> when <see cref="KryptonManager.UseKryptonColorsOnForm"/>
	/// is enabled; otherwise uses <see cref="SystemColors.Control"/> (issue #4685).
	/// While a backdrop is applied the panel does not draw its own fill, and this method leaves that choice in place.
	/// </summary>
	private void ApplyFormClientThemeBackColor()
	{
		if (IsDisposed || _internalKryptonPanel == null)
		{
			return;
		}

		PaletteBackStyle style = PanelStyle;
		if (_internalKryptonPanel.PanelBackStyle != style)
		{
			_internalKryptonPanel.PanelBackStyle = style;
		}

		if (_suppressClientBackdropFill)
		{
			if (_internalKryptonPanel.StateCommon.Draw != InheritBool.False)
			{
				_internalKryptonPanel.StateCommon.Draw = InheritBool.False;
			}

			return;
		}

		Color back;
		if (KryptonManager.UseKryptonColorsOnForm)
		{
			var palette = GetResolvedPalette() ?? KryptonManager.CurrentGlobalPalette;
			back = palette.GetBackColor1(style, PaletteState.Normal);
			if (back == SharedStaticVariables.EMPTY_COLOR || back.IsEmpty)
			{
				back = SystemColors.Control;
			}

			// Leave panel paint on palette inheritance.
			if (_internalKryptonPanel.StateCommon.Color1 != SharedStaticVariables.EMPTY_COLOR)
			{
				_internalKryptonPanel.StateCommon.Color1 = SharedStaticVariables.EMPTY_COLOR;
			}

			if (_internalKryptonPanel.StateCommon.ColorStyle != PaletteColorStyle.Inherit)
			{
				_internalKryptonPanel.StateCommon.ColorStyle = PaletteColorStyle.Inherit;
			}
		}
		else
		{
			back = SystemColors.Control;

			// Force a solid Control fill so themed panel painting does not stay active.
			if (_internalKryptonPanel.StateCommon.Color1 != back)
			{
				_internalKryptonPanel.StateCommon.Color1 = back;
			}

			if (_internalKryptonPanel.StateCommon.ColorStyle != PaletteColorStyle.Solid)
			{
				_internalKryptonPanel.StateCommon.ColorStyle = PaletteColorStyle.Solid;
			}
		}

		// Public BackColor setter is a no-op; update the base value used by chrome Clear and inheritance.
		if (base.BackColor != back)
		{
			base.BackColor = back;
		}

		if (_internalKryptonPanel.BackColor != back)
		{
			_internalKryptonPanel.BackColor = back;
		}
	}

	/// <summary>
	/// The MDI client's sunken <c>WS_EX_CLIENTEDGE</c> is a system 3D border. Strip it on
	/// Krypton MDI hosts so children are not created inside a gray frame that then vanishes
	/// (issue #2922).
	/// </summary>
	private void SyncMdiClientEdgeForBorderlessFillChildren()
	{
		if (!IsMdiContainer || !IsHandleCreated || IsDisposed)
		{
			return;
		}

		MdiClient? client = FindMdiClient();

		if (client is not { IsHandleCreated: true })
		{
			return;
		}

		uint exStyle = PI.GetWindowLong(client.Handle, PI.GWL_.EXSTYLE);
		if ((exStyle & PI.WS_EX_.CLIENTEDGE) == 0)
		{
			return;
		}

		PI.SetWindowLong(client.Handle, PI.GWL_.EXSTYLE, exStyle & ~PI.WS_EX_.CLIENTEDGE);

		PI.SetWindowPos(client.Handle, IntPtr.Zero, 0, 0, 0, 0,
			PI.SWP_.NOACTIVATE | PI.SWP_.NOMOVE |
			PI.SWP_.NOZORDER | PI.SWP_.NOSIZE |
			PI.SWP_.NOOWNERZORDER | PI.SWP_.FRAMECHANGED);
	}

	private void SuspendMdiClientRedraw()
	{
		MdiClient? client = FindMdiClient();
		if (client is not { IsHandleCreated: true })
		{
			return;
		}

		if (_mdiClientRedrawSuspendCount == 0)
		{
			PI.SendMessage(client.Handle, (int)PI.WM_.SETREDRAW, IntPtr.Zero, IntPtr.Zero);
		}

		_mdiClientRedrawSuspendCount++;
	}

	private void ResumeMdiClientRedraw()
	{
		if (_mdiClientRedrawSuspendCount == 0)
		{
			return;
		}

		_mdiClientRedrawSuspendCount--;
		if (_mdiClientRedrawSuspendCount > 0)
		{
			return;
		}

		MdiClient? client = FindMdiClient();
		if (client is not { IsHandleCreated: true })
		{
			return;
		}

		PI.SendMessage(client.Handle, (int)PI.WM_.SETREDRAW, (IntPtr)1, IntPtr.Zero);
		PI.RedrawWindow(client.Handle, IntPtr.Zero, IntPtr.Zero,
			PI.RDW_INVALIDATE | PI.RDW_ALLCHILDREN | PI.RDW_FRAME | PI.RDW_UPDATENOW);
	}

	private bool _hasUseThemeFormChromeBorderWidthFirstRun;
	private void UpdateUseThemeFormChromeBorderWidthDecision()
	{
		if (IsHandleCreated)
		{
			// Decide if we should have custom chrome applied
			var needChrome = UseThemeFormChromeBorderWidth &&
							 KryptonManager.UseThemeFormChromeBorderWidth &&
							 ((GetResolvedPalette() ?? KryptonManager.CurrentGlobalPalette).UseThemeFormChromeBorderWidth == InheritBool.True);

			// Is there a change in custom chrome requirement?
			if (UseThemeFormChromeBorderWidth != needChrome
				|| !_hasUseThemeFormChromeBorderWidthFirstRun)
			{
				_hasUseThemeFormChromeBorderWidthFirstRun = true;
				_recreateButtons = true;
				_firstCheckView = true;
				UseThemeFormChromeBorderWidth = needChrome;
				base.UseThemeFormChromeBorderWidth = true; // make sure "Form" buttons are drawn correctly
				PerformNeedPaint(true);     // Force Layout size change
			}
		}
	}

	internal bool StatusStripMerging => _allowStatusStripMerge
										&& _statusStrip is { Visible: true, Dock: DockStyle.Bottom }
										&& (_statusStrip.Bottom == ClientRectangle.Bottom)
										&& (_statusStrip.RenderMode == ToolStripRenderMode.ManagerRenderMode)
										&& (ToolStripManager.Renderer is KryptonOffice2007Renderer or KryptonVisualStudio2010With2007Renderer
											or KryptonSparkleRenderer);

	private void MonitorStatusStrip(StatusStrip statusStrip)
	{
		if (_statusStrip != null)
		{
			UnMonitorStatusStrip();
		}

		// Hook into event handlers
		_statusStrip = statusStrip;
		_statusStrip.VisibleChanged += OnStatusVisibleChanged;
		_statusStrip.DockChanged += OnStatusDockChanged;
	}

	private void UnMonitorStatusStrip()
	{
		if (_statusStrip != null)
		{
			// Unhook from event handlers
			_statusStrip.VisibleChanged -= OnStatusVisibleChanged;
			_statusStrip.DockChanged -= OnStatusDockChanged;
			_statusStrip = null;
		}
	}

	private void OnShowToolTip(object? sender, ToolTipEventArgs e)
	{
		if (!IsDisposed)
		{
			// Do not show tooltips when the form we are in does not have focus
			Form? topForm = FindForm();
			if (topForm is { ContainsFocus: false })
			{
				return;
			}

			// Never show tooltips are design time
			if (!DesignMode)
			{
				IContentValues? sourceContent = null;
				var toolTipStyle = LabelStyle.ToolTip;
				var shadow = true;

				// Find the button spec associated with the tooltip request
				ButtonSpec? buttonSpec = _buttonManager.ButtonSpecFromView(e.Target);

				// If the tooltip is for a button spec
				if (buttonSpec != null)
				{
					// Are we allowed to show page related tooltips
					if (AllowButtonSpecToolTips)
					{
						// Create a helper object to provide tooltip values
						var buttonSpecMapping = new ButtonSpecToContent(Redirector, buttonSpec);

						// Is there actually anything to show for the tooltip
						if (buttonSpecMapping.HasContent)
						{
							sourceContent = buttonSpecMapping;
							toolTipStyle = buttonSpec.ToolTipStyle;
							shadow = buttonSpec.ToolTipShadow;
						}
					}
				}

				if (sourceContent != null)
				{
					// Remove any currently showing tooltip
					_visualPopupToolTip?.Dispose();

					// Create the actual tooltip popup object
					_visualPopupToolTip = new VisualPopupToolTip(Redirector,
						sourceContent,
						Renderer,
						PaletteBackStyle.ControlToolTip,
						PaletteBorderStyle.ControlToolTip,
						CommonHelper.ContentStyleFromLabelStyle(toolTipStyle),
						shadow);

					_visualPopupToolTip.Disposed += OnVisualPopupToolTipDisposed;

					// Show relative to the provided screen point
					_visualPopupToolTip.ShowCalculatingSize(e.ControlMousePosition);
				}
			}
		}
	}

	private void OnCancelToolTip(object? sender, EventArgs e) =>
		// Remove any currently showing tooltip
		_visualPopupToolTip?.Dispose();

	private void OnVisualPopupToolTipDisposed(object? sender, EventArgs e)
	{
		// Unhook events from the specific instance that generated event
		var popupToolTip =sender as VisualPopupToolTip ?? ThrowHelper.ThrowArgumentNullException(sender as VisualPopupToolTip, nameof(sender));
		popupToolTip.Disposed -= OnVisualPopupToolTipDisposed;

		// Not showing a popup page anymore
		_visualPopupToolTip = null;
	}

	private void ApplyMaterialFormChromeDefaultsIfNeeded()
	{
		var palette = GetResolvedPalette() ?? KryptonManager.CurrentGlobalPalette;
		if (palette is PaletteMacOSBase macPalette)
		{
			// MacOS renderer defaults to center aligned title and no icon, so if we are switching to a MacOS palette then apply those defaults.
			if (FormTitleAlign is PaletteRelativeAlign.Near or PaletteRelativeAlign.Far)
			{
				FormTitleAlign = PaletteRelativeAlign.Center;
			}

			AllowIconDisplay = false;
			SyncFormFixedButtonSpecOrder();
			_recreateButtons = true;
			ApplyMacWindowEffects(macPalette);
			return;
		}

		if (Renderer is RenderMacOS)
		{
			// If switching from a MacOS palette to a non-MacOS palette but still have the MacOS renderer active, then apply the MacOS defaults to prevent ending up with a misaligned title and visible icon.
			if (FormTitleAlign is PaletteRelativeAlign.Near or PaletteRelativeAlign.Far)
			{
				FormTitleAlign = PaletteRelativeAlign.Center;
			}

			AllowIconDisplay = false;
			SyncFormFixedButtonSpecOrder();
			_recreateButtons = true;
			ApplyMacWindowEffects(null);
			return;
		}

		ClearMacWindowEffects();

		if (Renderer is RenderMaterial and not RenderMacOS)
		{
			if (FormTitleAlign is PaletteRelativeAlign.Near or PaletteRelativeAlign.Inherit)
			{
				FormTitleAlign = PaletteRelativeAlign.Center;
			}

			// Hide the form icon by default for a cleaner Material header (user can still re-enable later)
			AllowIconDisplay = false;
			SyncFormFixedButtonSpecOrder();
			_recreateButtons = true;
		}
	}

	private static bool IsFormWindowButtonSpecStyle(PaletteButtonSpecStyle style) =>
	   style switch
	   {
		   PaletteButtonSpecStyle.FormClose or PaletteButtonSpecStyle.FormMin or PaletteButtonSpecStyle.FormMax
			   or PaletteButtonSpecStyle.FormRestore or PaletteButtonSpecStyle.FormHelp => true,
		   _ => false
	   };

	/// <summary>
	/// Returns true when the resolved palette places form window buttons on the Near edge
	/// (macOS / OS X Aqua traffic lights), as opposed to the standard Office Far-edge control box.
	/// </summary>
	/// <remarks>
	/// Uses the palette's <em>native</em> edge from <see cref="PaletteBase.GetButtonSpecEdge"/>,
	/// not <see cref="VisualForm.Redirector"/>. After issue #2103, the redirector remaps Near→Far for traffic-light
	/// palettes in RTL so <see cref="ViewDrawDocker.CalculateDock"/> keeps them on the physical left; consulting the
	/// redirector here would mis-classify RTL Office forms as traffic-light layouts and apply the wrong collection order.
	/// </remarks>
	private bool UsesLeftTrafficLightFormButtons()
	{
		if (_formTrafficLightEdge != PaletteRelativeEdgeAlign.Inherit)
		{
			return _formTrafficLightEdge == PaletteRelativeEdgeAlign.Near;
		}

		var palette = GetResolvedPalette() ?? KryptonManager.CurrentGlobalPalette;
		return palette.GetButtonSpecEdge(PaletteButtonSpecStyle.FormClose) == PaletteRelativeEdgeAlign.Near;
	}

	/// <summary>
	/// True when WinForms RTL layout is fully enabled for this form.
	/// </summary>
	/// <remarks>Matches <see cref="CommonHelper.IsRightToLeftLayout"/>.</remarks>
	private bool UsesRtlFormButtonLayout() =>
		RightToLeftLayout && RightToLeft == RightToLeft.Yes;

	/// <summary>
	/// Ensures <see cref="_buttonSpecsFixed"/> collection order matches the active palette and edge.
	/// </summary>
	/// <remarks>
	/// <para>
	/// <see cref="ButtonSpecManagerDraw"/> inserts each fixed spec before the caption metric spacer.
	/// That means collection index order is <b>not</b> the same as left-to-right visual order:
	/// </para>
	/// <list type="bullet">
	/// <item>
	/// <description>
	/// <b>Far-edge / Windows control box</b> — collection [min, max, close] for both LTR and RTL.
	/// LTR (dock right): Min → Max → Close. RTL (dock left after CalculateDock flip): Close → Max → Min.
	/// </description>
	/// </item>
	/// <item>
	/// <description>
	/// <b>Near-edge / traffic lights</b> — collection [max, min, close] so visuals read
	/// Close (red) → Min (yellow) → Max (green) on the physical left.
	/// </description>
	/// </item>
	/// </list>
	/// <para>
	/// Called from palette/load/RTL change paths; recreates button views when order was wrong.
	/// </para>
	/// </remarks>
	private void SyncLeftTrafficLightFormButtonOrderIfNeeded()
	{
		bool leftTrafficLights = UsesLeftTrafficLightFormButtons();
		int closeIndex = _buttonSpecsFixed.IndexOf(ButtonSpecClose);
		int minIndex = _buttonSpecsFixed.IndexOf(ButtonSpecMin);
		int maxIndex = _buttonSpecsFixed.IndexOf(ButtonSpecMax);
		if (closeIndex < 0 || minIndex < 0 || maxIndex < 0)
		{
			return;
		}

		// Near-edge traffic lights: collection [max, min, close].
		bool macCollectionOrder = maxIndex < minIndex && minIndex < closeIndex;
		// Far-edge Windows control box: collection [min, max, close] (same indices for LTR and RTL).
		bool windowsCollectionOrder = minIndex < maxIndex && maxIndex < closeIndex;
		if (leftTrafficLights && !macCollectionOrder)
		{
			_buttonSpecsFixed.Clear();
			_buttonSpecsFixed.AddRange([ButtonSpecHelp, ButtonSpecMax, ButtonSpecMin, ButtonSpecClose]);
			_buttonManager.RecreateButtons();
		}
		else if (!leftTrafficLights && !windowsCollectionOrder)
		{
			SyncFormFixedButtonSpecOrder();
			_buttonManager.RecreateButtons();
		}
	}

	private void ApplyLeftTrafficLightFormChromeIfNeeded()
	{
		// Correct collection order first (traffic-light vs Windows sequences).
		SyncLeftTrafficLightFormButtonOrderIfNeeded();

		if (!UsesLeftTrafficLightFormButtons())
		{
			return;
		}

		// macOS-style chrome defaults: centred title, no form icon in the caption.
		if (FormTitleAlign is PaletteRelativeAlign.Near or PaletteRelativeAlign.Inherit)
		{
			FormTitleAlign = PaletteRelativeAlign.Center;
		}

		AllowIconDisplay = false;
	}

	private void ApplyMacOSFormWindowEffectsIfNeeded()
	{
		// A requested backdrop owns the accent policy. Do not put macOS blur back on top of it.
		if (_backdrop != WindowBackdropType.None)
		{
			return;
		}
		if (GetResolvedPalette() is PaletteMacOSBase macPalette)
		{
			MacOSFormChromeHelper.ApplyWindowEffects(this, macPalette);
			return;
		}

		if (IsHandleCreated)
		{
			MacOSFormChromeHelper.ClearWindowEffects(this);
		}
	}

	/// <summary>
	/// Rebuilds <see cref="_buttonSpecsFixed"/> in the order required by the current palette.
	/// </summary>
	/// <remarks>
	/// Single source of truth for Min/Max/Close collection order. Visual placement (left vs right)
	/// is handled separately by <see cref="KryptonForm.FormPaletteRedirect.GetButtonSpecEdge(PaletteButtonSpecStyle)"/> and
	/// <see cref="ButtonSpecManagerBase.GetButtonSpecDockStyle"/>.
	/// <para>
	/// Near-edge traffic-light layouts (macOS, OS X Aqua, or <see cref="FormTrafficLightEdge"/> = Near)
	/// use collection [max, min, close]. All other layouts use Windows collection [min, max, close].
	/// </para>
	/// </remarks>
	private void SyncFormFixedButtonSpecOrder()
	{
		_buttonSpecsFixed.Clear();
		if (UsesLeftTrafficLightFormButtons())
		{
			// Near-edge traffic lights: collection [help, max, min, close] → Close → Min → Max along the bar.
			_buttonSpecsFixed.AddRange([ButtonSpecHelp, ButtonSpecMax, ButtonSpecMin, ButtonSpecClose]);
		}
		else
		{
			// Standard Office / Far-edge control box (including macOS + FormTrafficLightEdge = Far).
			_buttonSpecsFixed.AddRange([ButtonSpecHelp, ButtonSpecMin, ButtonSpecMax, ButtonSpecClose]);
		}
	}

	private void ApplyMacWindowEffects(PaletteMacOSBase? macPalette)
	{
		macPalette ??= GetResolvedPalette() as PaletteMacOSBase;
		macPalette ??= (KryptonManager.CurrentGlobalPaletteMode == PaletteMode.MacOSDark
			? KryptonManager.GetPaletteForMode(PaletteMode.MacOSDark)
			: KryptonManager.GetPaletteForMode(PaletteMode.MacOSLight)) as PaletteMacOSBase;

		if (macPalette is null)
		{
			return;
		}

		if (IsHandleCreated)
		{
			MacOSFormChromeHelper.ApplyWindowEffects(this, macPalette);
		}
	}

	private void ClearMacWindowEffects()
	{
		if (IsHandleCreated)
		{
			MacOSFormChromeHelper.ClearWindowEffects(this);
		}
	}

	private void OnStatusDockChanged(object? sender, EventArgs e)
	{
		if (StatusStripMerging)
		{
			PerformNeedPaint(false);
		}
	}

	private void OnStatusVisibleChanged(object? sender, EventArgs e)
	{
		if (StatusStripMerging)
		{
			PerformNeedPaint(false);
		}
	}

	private void OnGlobalUseThemeFormChromeBorderWidthChanged(object? sender, EventArgs e) => UpdateUseThemeFormChromeBorderWidthDecision();

	private void OnGlobalUseKryptonColorsOnFormChanged(object? sender, EventArgs e)
	{
		ApplyFormClientThemeBackColor();
		ApplyMdiClientThemeBackColor();
	}

	private void OnGlobalPanelStyleChanged(object? sender, EventArgs e)
	{
		// Only forms that still inherit the manager style need to refresh.
		if (!_panelStyle.HasValue)
		{
			ApplyFormClientThemeBackColor();
			PerformNeedPaint(false);
		}
	}

	private void OnGlobalMdiPanelStyleChanged(object? sender, EventArgs e)
	{
		// Only forms that still inherit the manager MDI style need to refresh.
		if (!_mdiPanelStyle.HasValue)
		{
			ApplyMdiClientThemeBackColor();
		}
	}

	private void OnFormClientUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
	{
		switch (e.Category)
		{
			case UserPreferenceCategory.Color:
			case UserPreferenceCategory.VisualStyle:
			case UserPreferenceCategory.Window:
			case UserPreferenceCategory.General:
				ApplyFormClientThemeBackColor();
				ApplyMdiClientThemeBackColor();
				ApplyWindowComposition();
				break;
		}
	}

	private void OnGlobalPaletteChanged(object? sender, EventArgs e)
	{
		// We only care if we are using the global palette
		if (PaletteMode == PaletteMode.Global)
		{
			UpdateUseThemeFormChromeBorderWidthDecision();

			// Apply Material defaults when global palette switches
			ApplyMaterialFormChromeDefaultsIfNeeded();
			ApplyLeftTrafficLightFormChromeIfNeeded();
			ApplyMacOSFormWindowEffectsIfNeeded();

			ApplyFormClientThemeBackColor();
			ApplyMdiClientThemeBackColor();
			ApplyWindowComposition();

			// Ensure sizing grip updates with theme
			RecalcNonClient();
			if (IsHandleCreated)
			{
				BeginInvoke(new System.Windows.Forms.MethodInvoker(RecalcNonClient));
			}
		}
	}

	/// <summary>Updates the title style.</summary>
	/// <param name="titleStyle">The title style.</param>
	private void UpdateTitleStyle(KryptonFormTitleStyle titleStyle)
	{
		FormTitleAlign = titleStyle switch
		{
			KryptonFormTitleStyle.Inherit => PaletteRelativeAlign.Inherit,
			KryptonFormTitleStyle.Classic => PaletteRelativeAlign.Near,
			KryptonFormTitleStyle.Modern => PaletteRelativeAlign.Center,
			_ => FormTitleAlign
		};
	}

	/*/// <summary>
	/// Starts a timer to distinguish between click and drag operations.
	/// </summary>
	/// <param name="clickPoint">The point where the click occurred.</param>
	private void StartClickTimer(Point clickPoint)
	{
		_lastClickPoint = clickPoint;
		
		// Create and start the timer if it doesn't exist
		if (_clickTimer == null)
		{
			_clickTimer = new Timer
			{
				Interval = 200 // 200ms delay to distinguish click from drag
			};
			_clickTimer.Tick += OnClickTimerTick;
		}
		
		_clickTimer.Start();
	}

	/// <summary>
	/// Stops the click timer and cleans up.
	/// </summary>
	private void StopClickTimer()
	{
		if (_clickTimer != null)
		{
			_clickTimer.Stop();
		}
	}*

	/// <summary>
	/// Handles the click timer tick event.
	/// </summary>
	/// <param name="sender">Source of the event.</param>
	/// <param name="e">Event arguments.</param>
	private void OnClickTimerTick(object? sender, EventArgs e)
	{
		StopClickTimer();
		
		// If we haven't started dragging, this was a simple click
					/*if (!_isDragging && _themedSystemMenuValues?.Enabled && _themedSystemMenuValues?.ShowOnLeftClick && _themedSystemMenuService != null)
		{
			ShowThemedSystemMenu(_lastClickPoint);
		}*
	}

	/// <summary>
	/// Override to handle form losing focus, which should cancel the click timer.
	/// </summary>
	/// <param name="e">Event arguments.</param>
	protected override void OnLostFocus(EventArgs e)
	{
		base.OnLostFocus(e);
		
		// Cancel click timer when form loses focus
		StopClickTimer();
	}

	/// <summary>
	/// Override to handle key down events for canceling click timer.
	/// </summary>
	/// <param name="e">Key event arguments.</param>
	protected override void OnKeyDown(KeyEventArgs e)
	{
		base.OnKeyDown(e);
		
		// Cancel click timer on Escape key
		if (e.KeyCode == Keys.Escape)
		{
			StopClickTimer();
		}
	}

	/// <summary>
	/// Override to handle form resize events, which should cancel the click timer.
	/// </summary>
	/// <param name="e">Event arguments.</param>
	protected override void OnResize(EventArgs e)
	{
		base.OnResize(e);
		
		// Cancel click timer when form is being resized
		StopClickTimer();
	}*/

	/// <summary>Finds the help provider.</summary>
	/// <param name="control">The control.</param>
	/// <returns>The help provider of the control.</returns>
	private HelpProvider? FindHelpProvider(Control? control)
	{
		while (control != null)
		{
			var components = control.Site?.Container?.Components;

			if (components != null)
			{
				foreach (Component component in components)
				{
					if (component is HelpProvider provider && provider.GetShowHelp(control))
					{
						return provider;
					}
				}
			}

			// If the parent is null then the caller did not find a help provider.
			control = control.Parent;
		}

		return null;
	}

	/// <inheritdoc />
	protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
	{
		if (_menuBar is { IsDisposed: false }
			&& _menuBar.ProcessBarCmdKey(ref msg, keyData))
		{
			return true;
		}

		if (_titleBar != null
			&& _titleBar.ProcessButtonSpecShortcuts(keyData))
		{
			return true;
		}

		return base.ProcessCmdKey(ref msg, keyData);
	}

	private void AttachTitleBar([DisallowNull] KryptonFormTitleBar titleBar)
	{
		// Give the title bar component a back-reference to this form so it can
		// reach form-level state (palette, metrics, etc.) during rendering.
		titleBar.SetOwnerForm(this);

		// Create a ViewDrawDocker that will act as a container for the title bar's
		// custom buttons.  It inherits the active header's back, border, and palette
		// so it blends seamlessly into the caption area.
		// PaletteMetricBool.None / PaletteMetricPadding.None mean the docker adds no
		// extra padding of its own; VisualOrientation.Top matches the caption bar.
		_titleBarDocker = new ViewDrawDocker(StateActive.Header.Back, StateActive.Header.Border, StateActive.Header,
			PaletteMetricBool.None, PaletteMetricPadding.None, VisualOrientation.Top);

		// Insert the docker before creating button managers so RecreateButtons can measure against the caption tree.
		InjectViewElement(_titleBarDocker, ViewDockStyle.Left);

		_titleBarMenuStripButtonManager = CreateTitleBarSpecManager(titleBar.MenuStripButtonSpecs);
		_titleBarButtonManager = CreateTitleBarSpecManager(titleBar.ButtonSpecs);

		titleBar.ButtonSpecInserted += OnTitleBarButtonSpecChanged;
		titleBar.ButtonSpecRemoved += OnTitleBarButtonSpecChanged;
		titleBar.MenuStripButtonSpecInserted += OnTitleBarMenuStripButtonSpecChanged;
		titleBar.MenuStripButtonSpecRemoved += OnTitleBarMenuStripButtonSpecChanged;

		RecreateMinMaxCloseButtons();
		_titleBarMenuStripButtonManager.RecreateButtons();
		_titleBarButtonManager.RecreateButtons();
		PerformNeedPaint(true);
	}

	private ButtonSpecManagerDraw CreateTitleBarSpecManager(ButtonSpecCollectionBase specs)
	{
		var manager = new ButtonSpecManagerDraw(
			this,
			Redirector,
			specs,
			null,
			[_titleBarDocker!],
			[StateCommon!.Header],
			[PaletteMetricInt.HeaderButtonEdgeInsetForm],
			[PaletteMetricPadding.HeaderButtonPaddingForm],
			CreateToolStripRenderer,
			OnNeedPaint);
		manager.ToolTipManager = ToolTipManager;
		return manager;
	}

	private void DetachTitleBar([DisallowNull] KryptonFormTitleBar titleBar)
	{
		titleBar.ButtonSpecInserted -= OnTitleBarButtonSpecChanged;
		titleBar.ButtonSpecRemoved -= OnTitleBarButtonSpecChanged;
		titleBar.MenuStripButtonSpecInserted -= OnTitleBarMenuStripButtonSpecChanged;
		titleBar.MenuStripButtonSpecRemoved -= OnTitleBarMenuStripButtonSpecChanged;

		// Remove the docker from the caption view tree before destroying it so the
		// layout engine never tries to measure a partially-disposed element.
		if (_titleBarDocker != null)
		{
			RevokeViewElement(_titleBarDocker, ViewDockStyle.Left);
		}

		// Destruct releases all button view elements created by the manager and
		// unregisters any internal event handlers it holds.
		_titleBarButtonManager?.Destruct();
		_titleBarButtonManager = null;
		_titleBarMenuStripButtonManager?.Destruct();
		_titleBarMenuStripButtonManager = null;

		// Dispose the docker view after the manager is gone so no lingering
		// button views attempt to paint through an already-disposed parent.
		_titleBarDocker?.Dispose();
		_titleBarDocker = null;

		// Clear the back-reference so the title bar component no longer holds
		// a reference to this form.
		titleBar.SetOwnerForm(null);

		// Rebuild chrome buttons and repaint for the same reason as in AttachTitleBar:
		// the caption geometry has changed and Min/Max/Close need to recalculate.
		RecreateMinMaxCloseButtons();
		PerformNeedPaint(true);
	}

	private void OnTitleBarButtonSpecChanged(object? sender, ButtonSpecEventArgs e)
	{
		// A ButtonSpec was added to or removed from the KryptonFormTitleBar collection.
		// RefreshButtons re-creates only the affected view button(s) inside the manager
		// without rebuilding the entire caption tree, then RecreateMinMaxCloseButtons
		// adjusts the chrome button spacing and a repaint makes the change visible.
		_titleBarButtonManager?.RefreshButtons();
		RecreateMinMaxCloseButtons();
		PerformNeedPaint(true);
	}

	private void OnTitleBarMenuStripButtonSpecChanged(object? sender, ButtonSpecEventArgs e)
	{
		_titleBarMenuStripButtonManager?.RefreshButtons();
		RecreateMinMaxCloseButtons();
		PerformNeedPaint(true);
	}

	#endregion

	#region Drop Shadow Methods
	/// <summary>
	/// Calls the method that draws the drop shadow around the form.
	/// </summary>
	/// <param name="useDropShadow">Use drop shadow user input value.</param>
	public void UpdateDropShadowDraw(bool useDropShadow)
	{
		if (useDropShadow)
		{
			DrawDropShadow();
		}

		Invalidate();
	}

	/// <summary>
	/// A wrapper that draws the drop shadow around the form.
	/// </summary>
	/// <returns>The shadow around the form.</returns>
	private void DrawDropShadow()
	{
		GetCreateParams();

		// Redraw
		Invalidate();
	}

	/// <summary>
	/// Test code
	/// </summary>
	/// <returns>The overrides</returns>
	private CreateParams GetCreateParams()
	{
		CreateParams cp = base.CreateParams;

		return cp;
	}

	/// <summary>
	/// Example by juverpp
	/// </summary>
	protected override CreateParams CreateParams
	{
		get
		{
			// add the drop shadow flag for automatically drawing
			// a drop shadow around the form
			CreateParams cp = base.CreateParams;

			// Issue #2922: MDI children are often given WS_CAPTION by the MDI client even when
			// FormBorderStyle is None. Strip caption/frame styles from CreateParams so the HWND
			// is created without a system title bar.
			if (FormBorderStyle == FormBorderStyle.None)
			{
				cp.Style &= unchecked((int)~(PI.WS_.CAPTION | PI.WS_.SIZEFRAME | PI.WS_.DLGFRAME | PI.WS_.SYSMENU | PI.WS_.BORDER));
				cp.ExStyle &= unchecked((int)~(PI.WS_EX_.CLIENTEDGE | PI.WS_EX_.WINDOWEDGE | PI.WS_EX_.DLGMODALFRAME | PI.WS_EX_.STATICEDGE));
			}

			// MDI children default to Visible=true, so CreateWindow would paint the system
			// frame before OnHandleCreated can apply chrome. Create hidden, then WinForms
			// shows the window after chrome is ready (issue #2922).
			if (!DesignMode && MdiParent != null && !IsHandleCreated)
			{
				cp.Style &= unchecked((int)~PI.WS_.VISIBLE);
			}

#pragma warning disable CS0618 // Type or member is obsolete
			if (UseDropShadow)
			{
				cp.ClassStyle |= CS_DROPSHADOW;
			}
#pragma warning restore CS0618 // Type or member is obsolete

			return cp;
		}
	}
	#endregion

	#region Admin Code
	/// <summary>
	/// Gets the has current instance got administrative rights.
	/// </summary>
	/// <returns></returns>
	public static bool GetHasCurrentInstanceGotAdministrativeRights()
	{
		bool result = false;
		try
		{
			var principal = new WindowsPrincipal(WindowsIdentity.GetCurrent());
			result = principal.IsInRole(WindowsBuiltInRole.Administrator);
		}
		catch { }

		SetIsInAdministratorMode(result);
		return result;
	}

	/// <summary>Sets the is in administrator mode.</summary>
	/// <param name="value">if set to <c>true</c> [value].</param>
	public static void SetIsInAdministratorMode(bool value)
	{
		_isInAdministratorMode = value;
		_isInAdministratorModeKnown = true;
	}

	/// <summary>Gets the is in administrator mode.</summary>
	/// <returns>IsInAdministratorMode</returns>
	public static bool GetIsInAdministratorMode()
	{
		if (!_isInAdministratorModeKnown)
		{
			GetHasCurrentInstanceGotAdministrativeRights();
			_isInAdministratorModeKnown = true;
		}

		return _isInAdministratorMode;
	}
	#endregion


	/// <summary>
	/// Determines whether the form has usable caption content
	/// for non-client area painting.
	/// </summary>
	protected override bool HasCaptionContent()
	{
		// No border means no non-client caption at all.
		if (FormBorderStyle == FormBorderStyle.None)
		{
			return false;
		}

		/*
		 * Special-case workaround:
		 *
		 * For Sizable forms without a control box and without any caption text,
		 * the framework may still attempt non-client painting, which can result
		 * in visual artifacts (e.g. a white bar when the form is deactivated).
		 *
		 * This check is intentionally limited to FormBorderStyle.Sizable.
		 * Tool window styles are excluded because they may legitimately have
		 * no visible title text and still require non-client painting.
		 */
		if (FormBorderStyle == FormBorderStyle.Sizable &&
			!ControlBox &&
			string.IsNullOrWhiteSpace(Text) &&
			string.IsNullOrWhiteSpace(TextExtra))
		{
			return false;
		}

		// All remaining bordered styles are considered to have usable
		// caption content from a non-client painting perspective,
		// regardless of whether a visible title text is present.
		return FormBorderStyle switch
		{
			FormBorderStyle.FixedSingle => true,
			FormBorderStyle.Fixed3D => true,
			FormBorderStyle.FixedDialog => true,
			FormBorderStyle.Sizable => true,
			FormBorderStyle.FixedToolWindow => true,
			FormBorderStyle.SizableToolWindow => true,
			_ => false
		};
	}
}