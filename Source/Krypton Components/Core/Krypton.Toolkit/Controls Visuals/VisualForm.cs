#region BSD License
/*
 *
 * Original BSD 3-Clause License (https://github.com/ComponentFactory/Krypton/blob/master/LICENSE)
 *  © Component Factory Pty Ltd, 2006 - 2016, (Version 4.5.0.0) All rights reserved.
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac & Ahmed Abdelhameed, tobitege et al. 2017 - 2026. All rights reserved.
 *
 */
#endregion

// ReSharper disable CommentTypo
// ReSharper disable IdentifierTypo
// ReSharper disable InconsistentNaming

using Timer = System.Windows.Forms.Timer;

namespace Krypton.Toolkit;

/// <summary>
/// Base class that allows a form to have custom chrome applied. You should derive
/// a class from this that performs the specific chrome drawing that is required.
/// </summary>
[ToolboxItem(false)]
public abstract class VisualForm : Form,
	IKryptonDebug
{
	#region Static Fields
	private static readonly bool _themedApp;

	/// <summary>
	/// Registered "TaskbarButtonCreated" message. Must handle this before using ITaskbarList3 (e.g. ThumbBarAddButtons).
	/// </summary>
	private static readonly uint s_taskbarButtonCreatedMsg = PI.RegisterWindowMessage("TaskbarButtonCreated");

	// To avoid lag when Acrylic is in use
	public const int WS_EX_NOREDIRECTIONBITMAP = 0x00200000;

	#endregion

	#region Instance Fields

	private bool _activated;
	private bool _windowActive;
	private bool _trackingMouse;
	private bool _useThemeFormChromeBorderWidth;
	private bool _captured;
	private bool _disposing;
	private int _ignoreCount;
	private int _lastWmSizeState = -1;
	private KryptonCustomPaletteBase? _localCustomPalette;
	private PaletteBase _palette;
	private PaletteMode _paletteMode;
	private readonly IntPtr _screenDC;
	private ShadowValues _shadowValues;
	private ShadowManager _shadowManager;
	private BlurValues _blurValues;
	private AcrylicValues _acrylicValues;
	private BlurManager _blurManager;
	private readonly object lockObject = new();
	readonly JumpListValues _jumpListValues;
	private readonly WindowsShellValues _shellValues;
	private bool _thumbButtonsAdded;
	private bool _taskbarButtonCreated;

	private readonly PaletteSpecificValues _paletteValues;

	private Timer? _fadeTimer;
	private bool _fadeIncreasing;
	private bool _closeAfterFadeOut;
	private bool _fadeOutComplete;
	private bool _isFading;
	private bool _fadeInPrepared;
	private double _fadeTargetOpacity = 1.0;
	private float _fadeSpeedUnits;

	#endregion

	#region Events
	/// <summary>
	/// Occurs when the palette changes.
	/// </summary>
	[Category(@"Property Changed")]
	[Description(@"Occurs when the value of the Palette property is changed.")]
	public event EventHandler? PaletteChanged;

	/// <summary>
	/// Occurs when the use of custom chrome changes.
	/// </summary>
	[Browsable(false)]  // SKC: Probably a special case for not exposing this event in the designer....
	[EditorBrowsable(EditorBrowsableState.Never)]
	public event EventHandler? ApplyUseThemeFormChromeBorderWidthChanged;

	/// <summary>
	/// Occurs when the active window setting changes.
	/// </summary>
	[Browsable(false)]  // SKC: Probably a special case for not exposing this event in the designer....
	[EditorBrowsable(EditorBrowsableState.Never)]
	public event EventHandler? WindowActiveChanged;

	/// <summary>
	/// Occurs when the Global palette changes.
	/// </summary>
	[Category(@"Property Changed")]
	[Description(@"Occurs when the value of the GlobalPalette property is changed.")]
	public event EventHandler? GlobalPaletteChanged;

	/// <summary>
	/// Occurs when a taskbar thumbnail toolbar button is clicked.
	/// </summary>
	[Category(@"Action")]
	[Description(@"Occurs when the user clicks a button in the taskbar thumbnail preview.")]
	public event EventHandler<ThumbnailButtonClickEventArgs>? ThumbnailButtonClick;

	#endregion

	#region Identity
	static VisualForm()
	{
		try
		{
			// Is this application in an OS that is capable of themes and is currently themed
			_themedApp = VisualStyleInformation.IsEnabledByUser && !string.IsNullOrEmpty(VisualStyleInformation.ColorScheme);
		}
		catch
		{
			// Do nothing
		}
	}

	/// <summary>
	/// Initialize a new instance of the VisualForm class.
	/// </summary>
	protected VisualForm()
	{
		// FadeValues can be read from SetVisibleCore during InitializeComponent.
		FadeValues = new FadeValues();

		InitializeComponent();

		// Automatically redraw whenever the size of the window changes
		SetStyle(ControlStyles.ResizeRedraw, true);

		// We need to create and cache a device context compatible with the display
		_screenDC = PI.CreateCompatibleDC(IntPtr.Zero);

		// Setup the need paint delegate
		NeedPaintDelegate = OnNeedPaint;

		// Set the palette and renderer to the defaults as specified by the manager
		_localCustomPalette = null;
		SetPalette(KryptonManager.CurrentGlobalPalette);
		_paletteMode = PaletteMode.Global;

		// We need to layout the view
		NeedLayout = true;

		// Create constant target for resolving palette delegates
		Redirector = CreateRedirector();

		// Hook into global static events
		KryptonManager.GlobalPaletteChanged += OnGlobalPaletteChanged;
		SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;

		ShadowValues = new ShadowValues();
		BlurValues = new BlurValues();
		_acrylicValues = new AcrylicValues();

		// Taskbar configuration
		_shellValues = new WindowsShellValues(NeedPaintDelegate);
		_shellValues.OverlayIconValues.OnTaskbarOverlayChanged += UpdateTaskbarOverlayIcon;
		_shellValues.ThumbnailButtonValues.OnThumbnailButtonsChanged += UpdateTaskbarThumbnailButtons;

		// Jump list
		_jumpListValues = new JumpListValues(NeedPaintDelegate);
		_jumpListValues.JumpListChanged += OnJumpListChanged;

		// Create the palette specific values object that is used to cache values from the palette for quick access
		_paletteValues = new PaletteSpecificValues(this);

#if !NET462
		DpiChanged += OnDpiChanged;
#endif
		// Note: Will not handle movement between monitors
		UpdateDpiFactors();
	}

	/// <summary>
	/// Releases all resources used by the Control.
	/// </summary>
	/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
	protected override void Dispose(bool disposing)
	{
		_disposing = true;

		if (disposing)
		{
			// Must unhook from the palette paint events
			if (_palette != null!)
			{
				_palette.PalettePaintInternal -= OnNeedPaint;
				_palette.ButtonSpecChanged -= OnButtonSpecChanged;
				_palette.UseThemeFormChromeBorderWidthChanged -= OnUseThemeFormChromeBorderWidthChanged;
				_palette.BasePaletteChanged -= OnBaseChanged;
				_palette.BaseRendererChanged -= OnBaseChanged;
				_palette = null!;
			}

			// Unhook from global static events
			KryptonManager.GlobalPaletteChanged -= OnGlobalPaletteChanged;
			SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;

			StopFadeTimer();
		}

		base.Dispose(disposing);

		ViewManager?.Dispose();

		if (_screenDC != IntPtr.Zero)
		{
			PI.DeleteDC(_screenDC);
		}
	}
	#endregion

	#region Public

	/// <summary>
	/// Gets the legacy Acrylic tint used when the window backdrop is <see cref="WindowBackdropType.Acrylic"/>.
	/// Mica, Mica Alt, and Desktop Acrylic ignore these values.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Legacy Acrylic tint. EnableAcrylic requests the Acrylic backdrop. System backdrops ignore this tint.")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public AcrylicValues AcrylicValues
	{
		get => _acrylicValues;
	}

	private bool ShouldSerializeAcrylicValues() => !_acrylicValues.IsDefault;

	/// <summary>
	/// Resets <see cref="AcrylicValues"/> to the legacy Acrylic defaults.
	/// </summary>
	public void ResetAcrylicValues() => _acrylicValues.Reset();

	/// <summary>
	/// Gets the DpiX of the view.
	/// </summary>
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public float FactorDpiX
	{
		[DebuggerStepThrough]
		get;
		set;
	} = 1;

	/// <summary>
	/// Gets the DpiY of the view.
	/// </summary>
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public float FactorDpiY
	{
		[DebuggerStepThrough]
		get;
		set;
	} = 1;

	/// <summary>
	/// Gets and sets a value indicating if palette chrome should be applied.
	/// </summary>
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	internal bool UseThemeFormChromeBorderWidth
	{
		[DebuggerStepThrough]
		get => _useThemeFormChromeBorderWidth;

		set
		{
			// Only interested in changed values
			if (_useThemeFormChromeBorderWidth != value)
			{
				// Cache old setting
				var oldUseThemeFormChromeBorderWidth = _useThemeFormChromeBorderWidth;

				// Store the new setting
				_useThemeFormChromeBorderWidth = value;

				// If we need custom chrome drawing...
				if (_useThemeFormChromeBorderWidth)
				{
					try
					{
						// Set back to false in case we decide that the operating system
						// is not capable of supporting our custom chrome implementation
						_useThemeFormChromeBorderWidth = false;

						// Only need to remove the window theme, if there is one
						if (PI.IsAppThemed() && PI.IsThemeActive())
						{
							// Assume that we can apply custom chrome
							_useThemeFormChromeBorderWidth = true;

							// Remove any theme that is currently drawing chrome
							PI.SetWindowTheme(Handle, string.Empty, string.Empty);

							// Disable DWM non-client rendering so Win11 does not paint the system
							// caption while custom chrome is active (issues #2922 / #4584).
							PI.Dwm.WindowSetAttribute(Handle, PI.Dwm.DWMWINDOWATTRIBUTE.NCRenderingPolicy,
								(int)PI.Dwm.DWMNCRENDERINGPOLICY.Disabled);

							// Call virtual method for initializing own chrome
							WindowChromeStart();
						}
					}
					catch
					{
						// Failed and so cannot provide custom chrome
						_useThemeFormChromeBorderWidth = false;
					}
				}
				else
				{
					try
					{
						// Restore the application to previous theme setting
						PI.SetWindowTheme(Handle, null, null);

						PI.Dwm.WindowSetAttribute(Handle, PI.Dwm.DWMWINDOWATTRIBUTE.NCRenderingPolicy,
							(int)PI.Dwm.DWMNCRENDERINGPOLICY.UseWindowStyle);

						// Call virtual method to reverse own chrome setup
						WindowChromeEnd();
					}
					catch
					{
						//
					}
				}

				// Raise event to notify a change in setting
				if (_useThemeFormChromeBorderWidth != oldUseThemeFormChromeBorderWidth)
				{
					// Generate change event
					OnApplyUseThemeFormChromeBorderWidthChanged(EventArgs.Empty);
				}
			}
		}
	}

	/// <summary>Gets or sets a value indicating whether the Close button is displayed in the caption bar of the form.</summary>
	/// <returns>
	/// <see langword="true" /> to display a Close button for the form; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
	[Category("Window Style")]
	[DefaultValue(true)]
	[Description(
		"Form Close Button Visiblity: This will also Hide the System Menu `Close` and disable the `Alt+F4` action")]
	public bool CloseBox { [DebuggerStepThrough] get; set; } = true;

	/// <summary>
	/// Gets or sets the palette to be applied.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Palette applied to drawing.")]
	public PaletteMode PaletteMode
	{
		[DebuggerStepThrough]
		get => _paletteMode;

		set
		{
			if (_paletteMode != value)
			{
				// Action depends on new value
				switch (value)
				{
					case PaletteMode.Custom:
						// Do nothing, you must assign a palette to the
						// 'Palette' property in order to get the custom mode
						break;
					default:
						// Use the new value
						_paletteMode = value;

						// Get a reference to the standard palette from its name
						_localCustomPalette = null;
						SetPalette(KryptonManager.GetPaletteForMode(_paletteMode));

						// Must raise event to change palette in redirector
						OnPaletteChanged(EventArgs.Empty);

						// Need to layout again use new palette
						PerformLayout();
						break;
				}
			}
		}
	}

	private void ResetPaletteMode() => PaletteMode = PaletteMode.Global;

	private bool ShouldSerializePaletteMode() => PaletteMode != PaletteMode.Global;

	/// <summary>
	/// Gets access to the form fade in/out settings.
	/// </summary>
	/// <remarks>
	/// Fading is opt-in. Leave <see cref="FadeValues.FadingEnabled"/> <c>false</c> (the default)
	/// unless the form should animate opacity on show and close. Manual
	/// <see cref="FadeIn()"/> / <see cref="FadeOut()"/> / <see cref="FadeOutAndClose()"/> still work when disabled.
	/// Do not also enable <c>KryptonMessageBoxExtended</c> <c>UseFade</c> on the same instance.
	/// </remarks>
	[Category(@"Visuals")]
	[Description(@"Form fade in/out. Disabled by default.")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public FadeValues FadeValues { get; }

	private bool ShouldSerializeFadeValues() => !FadeValues.IsDefault;

	/// <summary>
	/// Resets the <see cref="FadeValues"/> to their defaults.
	/// </summary>
	public void ResetFadeValues() => FadeValues.Reset();

	/// <summary>
	/// Occurs when a fade-in animation completes.
	/// </summary>
	[Category(@"Behavior")]
	[Description(@"Occurs when a fade-in animation completes.")]
	public event EventHandler? FadeInCompleted;

	/// <summary>
	/// Occurs when a fade-out animation completes.
	/// </summary>
	[Category(@"Behavior")]
	[Description(@"Occurs when a fade-out animation completes.")]
	public event EventHandler? FadeOutCompleted;

	/// <summary>
	/// Fades the form in from transparent using <see cref="FadeValues"/>.
	/// </summary>
	/// <remarks>
	/// Works whether or not <see cref="FadeValues.FadingEnabled"/> is set. Starts from the current opacity when already partially visible.
	/// </remarks>
	public void FadeIn() => StartFade(true, false);

	/// <summary>
	/// Fades the form out to transparent using <see cref="FadeValues"/>. Does not close the form.
	/// </summary>
	public void FadeOut() => StartFade(false, false);

	/// <summary>
	/// Fades the form out using <see cref="FadeValues"/> and closes it when the fade completes.
	/// </summary>
	public void FadeOutAndClose() => StartFade(false, true);

	/// <summary>
	/// Gets access to the button content.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Form Shadowing")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public ShadowValues ShadowValues
	{
		[DebuggerStepThrough]
		get => _shadowValues;
		set
		{
			_shadowValues = value;
			_shadowManager = new ShadowManager(this, _shadowValues);
		}
	}

	private bool ShouldSerializeShadowValues() => !_shadowValues.IsDefault;

	/// <summary>
	/// Resets the <see cref="KryptonForm"/> shadow values.
	/// </summary>
	public void ResetShadowValues() => _shadowValues.Reset();

	/// <summary>Gets the palette values.</summary>
	/// <value>The palette values.</value>
	[Category(@"Visuals")]
	[Description(@"Palette specific values applied to drawing.")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public PaletteSpecificValues PaletteValues => _paletteValues;

	private bool ShouldSerializePaletteValues() => !_paletteValues.IsDefault;

	/// <summary>
	/// Resets the <see cref="KryptonForm"/> palette specific values.
	/// </summary>
	public void ResetPaletteValues() => _paletteValues.Reset();

	/// <summary>
	/// Gets access to the button content.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Form Blurring")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public BlurValues BlurValues
	{
		[DebuggerStepThrough]
		get => _blurValues;
		set
		{
			_blurValues = value;
			_blurManager = new BlurManager(this, _blurValues);
		}
	}

	private bool ShouldSerializeBlurValues() => !_blurValues.IsDefault;

	/// <summary>
	/// Resets the <see cref="KryptonForm"/> blur values.
	/// </summary>
	public void ResetBlurValues() => _blurValues.Reset();

	/// <summary>
	/// Gets access to the shell values.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Windows shell related values.")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public WindowsShellValues ShellValues => _shellValues;

	/// <summary>
	/// Resets the ShellValues property to its default value.
	/// </summary>
	public void ResetShellValues() => ShellValues.Reset();

	/// <summary>
	/// Indicates whether the ShellValues property should be serialized.
	/// </summary>
	/// <returns>true if the ShellValues property should be serialized; otherwise, false.</returns>
	public bool ShouldSerializeShellValues() => !ShellValues.IsDefault;

	/// <summary>
	/// Gets access to the jump list values.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Jump list configuration for the taskbar button.")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public JumpListValues JumpList => _jumpListValues;

	/// <summary>
	/// Resets the JumpList property to its default value.
	/// </summary>
	public void ResetJumpList() => JumpList.Reset();

	/// <summary>
	/// Indicates whether the JumpList property should be serialized.
	/// </summary>
	/// <returns>true if the JumpList property should be serialized; otherwise, false.</returns>
	public bool ShouldSerializeJumpList() => !JumpList.IsDefault;

	/// <summary>
	/// Gets and sets the custom palette implementation.
	/// </summary>
	[Category(@"Visuals")]
	[Description(@"Custom palette applied to drawing.")]
	[DefaultValue(null)]
	public KryptonCustomPaletteBase? LocalCustomPalette
	{
		[DebuggerStepThrough]
		get => _localCustomPalette;

		set
		{
			// Only interested in changes of value
			if (_localCustomPalette != value)
			{
				// Remember the starting palette
				PaletteBase? old = _localCustomPalette;

				// If no custom palette is required
				if (value == null)
				{
					// No custom palette, so revert back to the global setting
					_paletteMode = PaletteMode.Global;

					// Get the appropriate palette for the global mode
					_localCustomPalette = null;
					SetPalette(KryptonManager.GetPaletteForMode(_paletteMode));
				}
				else
				{
					// No longer using a standard palette
					_localCustomPalette = value;
					_paletteMode = PaletteMode.Custom;
					// Use the provided palette value
					SetPalette(value);
				}

				// If real change has occurred
				if (old != _localCustomPalette)
				{
					// Raise the change event
					OnPaletteChanged(EventArgs.Empty);

					// Need to layout again use new palette
					PerformLayout();
				}
			}
		}
	}

	/// <summary>
	/// Resets the Palette property to its default value.
	/// </summary>
	public void ResetPalette() => _localCustomPalette = null;

	/// <summary>
	/// Gets access to the current renderer.
	/// </summary>
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IRenderer Renderer
	{
		[DebuggerStepThrough]
		get;
		private set;
	}

	/// <summary>
	/// Fires the NeedPaint event.
	/// </summary>
	/// <param name="needLayout">Does the palette change require a layout.</param>
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public void PerformNeedPaint(bool needLayout) => OnNeedPaint(this, new NeedLayoutEventArgs(needLayout));

	/// <summary>
	/// Gets the resolved palette to actually use when drawing.
	/// </summary>
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public PaletteBase GetResolvedPalette() => _palette;

	/// <summary>
	/// Create a tool strip renderer appropriate for the current renderer/palette pair.
	/// </summary>
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public ToolStripRenderer CreateToolStripRenderer()
	{
		var palette = GetResolvedPalette() ?? KryptonManager.CurrentGlobalPalette;
		return Renderer.RenderToolStrip(palette);
	}

	/// <summary>
	/// Send the provided system command to the window for processing.
	/// </summary>
	/// <param name="sysCommand">System command.</param>
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal void SendSysCommand(PI.SC_ sysCommand) => SendSysCommand(sysCommand, IntPtr.Zero);

	/// <summary>
	/// Send the provided system command to the window for processing.
	/// </summary>
	/// <param name="sysCommand">System command.</param>
	/// <param name="lParam">LPARAM value.</param>
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal void SendSysCommand(PI.SC_ sysCommand, IntPtr lParam) =>
		// Send window message to ourself
		PI.SendMessage(Handle, PI.WM_.SYSCOMMAND, (IntPtr)sysCommand, lParam);

	/// <summary>
	/// Gets the size of the borders requested by the real window.
	/// </summary>
	/// <returns>Border sizing.</returns>
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public Padding RealWindowBorders => CommonHelper.GetWindowBorders(CreateParams);

	/// <summary>
	/// Gets a count of the number of paints that have occurred.
	/// </summary>
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public int PaintCount { get; private set; }

	/// <summary>
	/// Gets and sets the active state of the window.
	/// </summary>
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public bool WindowActive
	{
		get => _windowActive;

		set
		{
			if (_windowActive != value)
			{
				_windowActive = value;
				_blurManager.SetBlurState(_windowActive);
				OnWindowActiveChanged();
			}
		}
	}

	/// <summary>
	/// Request the non-client area be repainted.
	/// </summary>
	public void RedrawNonClient() => InvalidateNonClient(Rectangle.Empty, true);

	/// <summary>
	/// Request the non-client area be recalculated.
	/// </summary>
	public void RecalcNonClient()
	{
		if (!IsDisposed && !Disposing && IsHandleCreated)
		{
			PI.SetWindowPos(Handle, IntPtr.Zero, 0, 0, 0, 0,
				PI.SWP_.NOACTIVATE | PI.SWP_.NOMOVE |
				PI.SWP_.NOZORDER | PI.SWP_.NOSIZE |
				PI.SWP_.NOOWNERZORDER | PI.SWP_.FRAMECHANGED);
		}
	}

	/// <summary>
	/// Caption and 3D-edge styles that an MDI client may force onto a child even when
	/// <see cref="Form.FormBorderStyle"/> is <see cref="FormBorderStyle.None"/>.
	/// </summary>
	private const uint SystemCaptionStyleBits = PI.WS_.CAPTION | PI.WS_.SIZEFRAME | PI.WS_.DLGFRAME | PI.WS_.BORDER;

	/// <summary>
	/// Extended edge styles that leave a sunken/gray frame on a borderless window.
	/// </summary>
	private const uint SystemCaptionExStyleBits =
		PI.WS_EX_.CLIENTEDGE | PI.WS_EX_.WINDOWEDGE | PI.WS_EX_.DLGMODALFRAME | PI.WS_EX_.STATICEDGE;

	/// <summary>
	/// Whether <c>WM_NCCALCSIZE</c> should take the custom-chrome path.
	/// Borderless forms always intercept so the first CreateWindow layout has no caption.
	/// MDI children also intercept immediately — <see cref="UseThemeFormChromeBorderWidth"/>
	/// is still false until handle-created chrome runs (issue #2922).
	/// </summary>
	private bool ShouldInterceptNonClientCalcSize()
	{
		if (FormBorderStyle == FormBorderStyle.None)
		{
			return true;
		}

		return _themedApp && !CommonHelper.IsFormMaximized(this);
	}

	/// <summary>
	/// True when this instance allows themed custom chrome (overridden by <see cref="KryptonForm"/>).
	/// </summary>
	protected virtual bool AllowCustomChromeForInstance => true;

	/// <summary>
	/// True when custom chrome must be prepared before the first paint so the system caption
	/// cannot flash (issues #2922 / #4584).
	/// </summary>
	protected bool ShouldPrepareCustomChromeBeforeFirstPaint
	{
		get
		{
			if (DesignMode)
			{
				return false;
			}

			// Borderless / MDI: always prepare early (#2922).
			if (FormBorderStyle == FormBorderStyle.None || MdiParent != null)
			{
				return true;
			}

			// Bordered dialogs (#4584): cloak / apply chrome early only when managers + palette agree.
			if (!AllowCustomChromeForInstance || !KryptonManager.UseThemeFormChromeBorderWidth)
			{
				return false;
			}

			var palette = GetResolvedPalette() ?? KryptonManager.CurrentGlobalPalette;
			return palette != null && palette.UseThemeFormChromeBorderWidth == InheritBool.True;
		}
	}

	/// <summary>
	/// True when DWM composition should hide this window until custom chrome is applied.
	/// </summary>
	protected bool ShouldCloakUntilChromeReady => ShouldPrepareCustomChromeBeforeFirstPaint;

	/// <summary>
	/// Cloaks the window (and disables DWM NC rendering / transitions) so the system frame
	/// cannot paint before custom chrome is ready.
	/// </summary>
	/// <param name="cloaked">True to hide the window from DWM; false to show it again.</param>
	protected void SetDwmCloaked(bool cloaked)
	{
		if (!IsHandleCreated || IsDisposed)
		{
			return;
		}

		try
		{
			PI.Dwm.WindowSetAttribute(Handle, PI.Dwm.DWMWINDOWATTRIBUTE.Cloak, cloaked ? 1 : 0);
			if (cloaked)
			{
				PI.Dwm.WindowSetAttribute(Handle, PI.Dwm.DWMWINDOWATTRIBUTE.TransitionsForceDisabled, 1);
				PI.Dwm.WindowDisableRendering(Handle);
			}
		}
		catch
		{
			// DWM may be unavailable (remote session, composition off).
		}
	}

	/// <summary>
	/// Rejects caption / 3D-edge bits while a borderless form's style is changing.
	/// </summary>
	private void SuppressSystemCaptionStyleChange(ref Message m)
	{
		if (FormBorderStyle != FormBorderStyle.None || DesignMode || m.LParam == IntPtr.Zero)
		{
			return;
		}

		uint mask;
		if (m.WParam == (IntPtr)(int)PI.GWL_.STYLE)
		{
			mask = SystemCaptionStyleBits;
		}
		else if (m.WParam == (IntPtr)(int)PI.GWL_.EXSTYLE)
		{
			mask = SystemCaptionExStyleBits;
		}
		else
		{
			return;
		}

		var style = (PI.STYLESTRUCT)Marshal.PtrToStructure(m.LParam, typeof(PI.STYLESTRUCT))!;
		uint stripped = style.styleNew & ~mask;
		if (stripped == style.styleNew)
		{
			return;
		}

		style.styleNew = stripped;
		Marshal.StructureToPtr(style, m.LParam, false);
	}

	/// <summary>
	/// Removes system caption and 3D-edge styles the MDI client may have applied after handle creation.
	/// </summary>
	private void StripSystemCaptionStyles()
	{
		if (!IsHandleCreated || IsDisposed)
		{
			return;
		}

		var changed = false;
		uint style = PI.GetWindowLong(Handle, PI.GWL_.STYLE);
		uint strippedStyle = style & ~SystemCaptionStyleBits;
		if (strippedStyle != style)
		{
			PI.SetWindowLong(Handle, PI.GWL_.STYLE, strippedStyle);
			changed = true;
		}

		uint exStyle = PI.GetWindowLong(Handle, PI.GWL_.EXSTYLE);
		uint strippedEx = exStyle & ~SystemCaptionExStyleBits;
		if (strippedEx != exStyle)
		{
			PI.SetWindowLong(Handle, PI.GWL_.EXSTYLE, strippedEx);
			changed = true;
		}

		if (changed)
		{
			RecalcNonClient();
		}
	}

#if NET8_0_OR_GREATER
		/// <summary>Gets or sets the anchoring for minimized MDI children.</summary>
		/// <value> <c>true</c> to anchor minimized MDI children to the bottom left of the parent form; <c>false</c> to anchor to the top left of the parent form.</value>
		[Category(@"Window Style")]
		[Description(@"Gets or sets the anchoring for minimized MDI children.")]
		[DefaultValue(true)]
		public new bool MdiChildrenMinimizedAnchorBottom
		{
			get => base.MdiChildrenMinimizedAnchorBottom;

			set
			{
				base.MdiChildrenMinimizedAnchorBottom = value;
				ThrowHelper.ThrowNotSupportedException(@"Please use .NET 6 or newer to use this feature.");
			}
		}
#endif

	/// <summary>Gets or sets the toolbar manager.</summary>
	/// <value>The toolbar manager.</value>
	[DefaultValue(null), Category(@"Visuals"), Description(@"Gets or sets the tool bar manager.")]
	public KryptonIntegratedToolBarManager? ToolBarManager { get; set; }

	#endregion

	#region Public IKryptonDebug
	/// <summary>
	/// Reset the internal counters.
	/// </summary>
	[EditorBrowsable(EditorBrowsableState.Never)]
	public void KryptonResetCounters() => ViewManager?.ResetCounters();

	/// <summary>
	/// Gets the number of layout cycles performed since last reset.
	/// </summary>
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public int KryptonLayoutCounter => ViewManager?.LayoutCounter ?? 0;

	/// <summary>
	/// Gets the number of paint cycles performed since last reset.
	/// </summary>
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public int KryptonPaintCounter => ViewManager?.PaintCounter ?? 0;

	#endregion

	#region Protected
	/// <summary>
	/// Gets and sets the ViewManager instance.
	/// </summary>
	protected ViewManager? ViewManager
	{
		[DebuggerStepThrough]
		get;
		set;
	}

	/// <summary>
	/// Gets access to the palette redirector.
	/// </summary>
	protected PaletteRedirect Redirector
	{
		[DebuggerStepThrough]
		get;
	}

	/// <summary>
	/// Gets access to the need paint delegate.
	/// </summary>
	protected NeedPaintHandler NeedPaintDelegate
	{
		[DebuggerStepThrough]
		get;
	}

	/// <summary>
	/// Convert a screen location to a window location.
	/// </summary>
	/// <param name="screenPt">Screen point.</param>
	/// <returns>Point in window coordinates.</returns>
	/// <remarks>
	/// Uses <see cref="PI.GetWindowRect"/> so the origin is the physical top-left of the window.
	/// <see cref="Control.PointToClient"/> mirrors X when <c>WS_EX_LAYOUTRTL</c> is set, which
	/// inverted left/right resize and mouse mapping for custom chrome (issue #2103).
	/// </remarks>
	protected Point ScreenToWindow(Point screenPt)
	{
		if (IsHandleCreated)
		{
			var windowRect = new PI.RECT();
			if (PI.GetWindowRect(Handle, ref windowRect))
			{
				return new Point(screenPt.X - windowRect.left, screenPt.Y - windowRect.top);
			}
		}

		Point clientPt = PointToClient(screenPt);
		Padding borders = RealWindowBorders;
		clientPt.Offset(borders.Left, borders.Top);
		return clientPt;
	}

	/// <summary>
	/// Unpacks a packed mouse <c>lParam</c> into a point using signed 16-bit coordinates.
	/// </summary>
	/// <param name="lParam">Message <c>lParam</c>.</param>
	/// <returns>Point with signed X/Y (required on monitors with negative origin).</returns>
	protected static Point PointFromMessageLParam(IntPtr lParam)
	{
		long packed = lParam.ToInt64();
		return new Point((short)(packed & 0xFFFF), (short)((packed >> 16) & 0xFFFF));
	}

	/// <summary>
	/// Clears <see cref="PI.LAYOUT_.RTL"/> on a window DC so GDI drawing and <c>BitBlt</c> use physical coordinates.
	/// </summary>
	/// <param name="hdc">Device context from <c>GetWindowDC</c>.</param>
	/// <returns>Previous layout flags, or <see cref="PI.GDI_ERROR"/> if they could not be read.</returns>
	internal static uint BeginPhysicalWindowDcLayout(IntPtr hdc)
	{
		uint previous = PI.GetLayout(hdc);
		if (previous != PI.GDI_ERROR && (previous & PI.LAYOUT_.RTL) != 0)
		{
			PI.SetLayout(hdc, previous & ~PI.LAYOUT_.RTL);
		}

		return previous;
	}

	/// <summary>
	/// Restores layout flags saved by <see cref="BeginPhysicalWindowDcLayout"/>.
	/// </summary>
	/// <param name="hdc">Device context whose layout should be restored.</param>
	/// <param name="previous">Value returned from <see cref="BeginPhysicalWindowDcLayout"/>.</param>
	internal static void EndPhysicalWindowDcLayout(IntPtr hdc, uint previous)
	{
		if (previous != PI.GDI_ERROR)
		{
			PI.SetLayout(hdc, previous);
		}
	}

	/// <summary>
	/// Request the non-client area be repainted.
	/// </summary>
	public void InvalidateNonClient() => InvalidateNonClient(Rectangle.Empty, true);

	/// <summary>
	/// Request the non-client area be repainted.
	/// </summary>
	/// <param name="invalidRect">Area to invalidate.</param>
	protected void InvalidateNonClient(Rectangle invalidRect) => InvalidateNonClient(invalidRect, true);

	/// <summary>
	/// Request the non-client area be repainted.
	/// </summary>
	/// <param name="invalidRect">Area to invalidate.</param>
	/// <param name="excludeClientArea">Should client area be excluded.</param>
	protected void InvalidateNonClient(Rectangle invalidRect, bool excludeClientArea)
	{
		if (IsDisposed || Disposing || !IsHandleCreated)
		{
			return;
		}

		lock (lockObject)
		{
			if (invalidRect.IsEmpty)
			{
				Padding realWindowBorders = RealWindowBorders;
				Rectangle realWindowRectangle = RealWindowRectangle;

				invalidRect = realWindowRectangle with
				{
					X = -realWindowBorders.Left,
					Y = -realWindowBorders.Top
				};
			}

			using var invalidRegion = new Region(invalidRect);
			if (excludeClientArea)
			{
				invalidRegion.Exclude(ClientRectangle);
			}

			using Graphics g = Graphics.FromHwnd(Handle);
			IntPtr? hRgn = null;
			try
			{
				hRgn = invalidRegion.GetHrgn(g);

				if (!this.HasCaptionContent())
				{
					this.SuspendPaint();
				}

				PI.RedrawWindow(Handle, IntPtr.Zero, hRgn.Value,
					PI.RDW_FRAME | PI.RDW_UPDATENOW | PI.RDW_INVALIDATE);

				if (!this.HasCaptionContent())
				{
					this.ResumePaint();
				}
			}
			catch (InvalidOperationException ioEx)
			{
				// Object is currently in use elsewhere. ??
				Debug.WriteLine(ioEx.Message);
			}
			finally
			{
				if (hRgn != null)
				{
					PI.DeleteObject(hRgn.Value);
				}
			}
		}
	}

	/// <summary>
	/// Synchronously repaint the non-client frame after an atomic window-state transition.
	/// </summary>
	/// <remarks>
	/// <see cref="InvalidateNonClient()"/> may run while <see cref="SuspendPaint"/> is active,
	/// in which case the resulting <c>WM_NCPAINT</c> is ignored. Discrete maximize/restore
	/// transitions need the frame painted before DWM presents, so this path temporarily
	/// clears the ignore count around <c>RedrawWindow</c> with <c>RDW_UPDATENOW</c>.
	/// Interactive drag-resize is not routed here.
	/// </remarks>
	protected void RedrawNonClientNow()
	{
		if (IsDisposed || Disposing || !IsHandleCreated)
		{
			return;
		}

		if (CommonHelper.IsFormMinimized(this))
		{
			return;
		}

		lock (lockObject)
		{
			Padding realWindowBorders = RealWindowBorders;
			Rectangle realWindowRectangle = RealWindowRectangle;
			Rectangle invalidRect = realWindowRectangle with
			{
				X = -realWindowBorders.Left,
				Y = -realWindowBorders.Top
			};

			using var invalidRegion = new Region(invalidRect);
			invalidRegion.Exclude(ClientRectangle);

			using Graphics g = Graphics.FromHwnd(Handle);
			IntPtr? hRgn = null;
			try
			{
				hRgn = invalidRegion.GetHrgn(g);

				// Ungate only this deliberate synchronous paint so it is not swallowed by SuspendPaint.
				int savedIgnoreCount = _ignoreCount;
				_ignoreCount = 0;
				try
				{
					PI.RedrawWindow(Handle, IntPtr.Zero, hRgn.Value,
						PI.RDW_FRAME | PI.RDW_UPDATENOW | PI.RDW_INVALIDATE);
				}
				finally
				{
					_ignoreCount = savedIgnoreCount;
				}
			}
			catch (InvalidOperationException ioEx)
			{
				Debug.WriteLine(ioEx.Message);
			}
			finally
			{
				if (hRgn != null)
				{
					PI.DeleteObject(hRgn.Value);
				}
			}
		}
	}

	/// <summary>
	/// Determines whether the form has a native non-client frame with a usable caption.
	/// 
	/// This method must be overridden by derived classes that provide
	/// a concrete implementation of form chrome handling.
	/// </summary>
	/// <exception cref="NotSupportedException">
	/// Thrown when the method is not overridden in a derived class.
	/// </exception>
	protected virtual bool HasCaptionContent() =>
		ThrowHelper.ThrowNotSupportedException<bool>($"{GetType().Name} must override HasCaptionContent() to provide a valid implementation.");

	/// <summary>
	/// Gets rectangle that is the real window rectangle based on Win32 API call.
	/// </summary>
	protected Rectangle RealWindowRectangle
	{
		get
		{
			// Grab the actual current size of the window, this is more accurate than using
			// the 'this.Size' which is out of date when performing a resize of the window.
			var windowRect = new PI.RECT();
			PI.GetWindowRect(Handle, ref windowRect);
			// Create rectangle that encloses the entire window
			return new Rectangle(0, 0,
				windowRect.right - windowRect.left,
			   windowRect.bottom - windowRect.top);
		}
	}
	#endregion

	#region Protected Override

	//protected override CreateParams CreateParams
	//{
	//    get
	//    {
	//        CreateParams cp = base.CreateParams;

	//        cp.ExStyle |= WS_EX_NOREDIRECTIONBITMAP;

	//        return cp;
	//    }
	//}

	/// <summary>
	/// Raises the HandleCreated event.
	/// </summary>
	/// <param name="e">An EventArgs containing the event data.</param>
	protected override void OnHandleCreated(EventArgs e)
	{
		// Can fail on versions before XP SP1
		try
		{
			// Prevent the OS from drawing the non-client area in classic look
			// if the application stops responding to windows messages
			PI.DisableProcessWindowsGhosting();
		}
		catch
		{
			// Do nothing
		}

		base.OnHandleCreated(e);

		// Issue #2922: MDI may have forced WS_CAPTION during CreateWindow. Strip it here
		// (after Form.OnHandleCreated / UpdateStyles) so MdiChildActivate still fires.
		if (FormBorderStyle == FormBorderStyle.None && !DesignMode)
		{
			StripSystemCaptionStyles();
		}

		// Update taskbar overlay icon if set
		UpdateTaskbarOverlayIcon();
		UpdateTaskbarThumbnailButtons();

		// Apply jump list when handle is created (properties may have been set before handle existed)
		OnJumpListChanged();
	}

	/// <summary>
	/// Raises the HandleDestroyed event.
	/// </summary>
	/// <param name="e">An EventArgs containing the event data.</param>
	protected override void OnHandleDestroyed(EventArgs e)
	{
		_thumbButtonsAdded = false;
		_taskbarButtonCreated = false;
		base.OnHandleDestroyed(e);
	}

	/// <summary>
	/// Start capturing mouse input for a particular element that is inside the chrome.
	/// </summary>
	/// <param name="element">Target element for the capture events.</param>
	protected void StartCapture(ViewBase element)
	{
		// Capture mouse input, so we notice the WM_LBUTTONUP when the mouse is released
		Capture = true;
		_captured = true;
	}

	/// <summary>
	/// Raises the Resize event.
	/// </summary>
	/// <param name="e">An EventArgs containing the event data.</param>
	protected override void OnResize(EventArgs e)
	{
		// Allow an extra region change to occur during resize
		ResumePaint();

		base.OnResize(e);

		if (!((MdiParent != null)
			  && CommonHelper.IsFormMaximized(this))
		   )
		{
			PerformNeedPaint(true);
		}

		// Reverse the resume from earlier
		SuspendPaint();
	}

	/// <summary>
	/// Raises the Activated event.
	/// </summary>
	/// <param name="e">An EventArgs containing the event data.</param>
	protected override void OnActivated(EventArgs e)
	{
		WindowActive = true;
		base.OnActivated(e);
	}

	/// <summary>
	/// Raises the Deactivate event.
	/// </summary>
	/// <param name="e">An EventArgs containing the event data.</param>
	protected override void OnDeactivate(EventArgs e)
	{
		WindowActive = false;
		base.OnDeactivate(e);
	}

	/// <summary>
	/// Raises the Shown event.
	/// </summary>
	/// <param name="e">An EventArgs containing event data.</param>
	protected override void OnShown(EventArgs e)
	{
		// Under Windows7 a modal window with custom chrome under the DWM
		// will sometimes not be drawn when first shown.
		if (Environment.OSVersion.Version.Major >= 6)
		{
			PerformNeedPaint(true);
		}

		base.OnShown(e);

		if (CanAutoFadeIn && Opacity < _fadeTargetOpacity)
		{
			StartFade(true, false);
		}
	}

	/// <inheritdoc />
	protected override void SetVisibleCore(bool value)
	{
		if (value && CanAutoFadeIn)
		{
			PrepareFadeInOpacity();
		}

		base.SetVisibleCore(value);
	}

	/// <summary>
	/// Raises the FormClosing event.
	/// </summary>
	/// <param name="e">A <see cref="FormClosingEventArgs"/> that contains the event data.</param>
	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		base.OnFormClosing(e);

		if (e.Cancel || _fadeOutComplete || DesignMode)
		{
			return;
		}

		if (!FadeValues.FadingEnabled || !FadeValues.FadeOut)
		{
			return;
		}

		if (IsImmediateCloseReason(e.CloseReason))
		{
			return;
		}

		if (_isFading && !_fadeIncreasing)
		{
			e.Cancel = true;
			return;
		}

		e.Cancel = true;
		StartFade(false, true);
	}

	/// <inheritdoc />
	protected override void OnVisibleChanged(EventArgs e)
	{
		base.OnVisibleChanged(e);

		// Allow a later Show() to fade in again after Hide().
		if (!Visible && !IsDisposed)
		{
			_fadeInPrepared = false;
		}
	}

	//protected override void OnPaint(PaintEventArgs e)
	//{
	//    base.OnPaint(e);
	//}

	///// <inheritdoc />
	//protected override void OnPaintBackground(PaintEventArgs e)
	//{
	//    if (AcrylicValues.EnableAcrylic)
	//    {
	//        e.Graphics.Clear(Color.Transparent);
	//    }
	//}

	#endregion

	#region Private Fade
	/// <summary>
	/// Gets whether automatic fade-in should run for this show.
	/// </summary>
	protected bool CanAutoFadeIn => !DesignMode && FadeValues is { FadingEnabled: true, FadeIn: true };

	private static bool IsImmediateCloseReason(CloseReason closeReason) =>
		closeReason is CloseReason.WindowsShutDown or CloseReason.TaskManagerClosing or CloseReason.ApplicationExitCall;

	private void PrepareFadeInOpacity()
	{
		if (_fadeInPrepared)
		{
			return;
		}

		_fadeInPrepared = true;
		_fadeTargetOpacity = Opacity > 0.01 ? Opacity : 1.0;
		Opacity = 0;
	}

	private void StartFade(bool fadeIn, bool closeAfterFadeOut)
	{
		if (IsDisposed || Disposing)
		{
			return;
		}

		StopFadeTimer();
		_fadeIncreasing = fadeIn;
		_closeAfterFadeOut = closeAfterFadeOut;
		_isFading = true;
		_fadeOutComplete = false;
		_fadeSpeedUnits = KryptonFormFadeSpeed.Resolve(FadeValues.FadeSpeed, FadeValues.CustomFadeSpeed);

		if (fadeIn)
		{
			if (_fadeTargetOpacity <= 0.01)
			{
				_fadeTargetOpacity = 1.0;
			}

			if (Opacity <= 0.01)
			{
				Opacity = 0;
			}
		}

		_fadeTimer = new Timer
		{
			Interval = 10
		};
		_fadeTimer.Tick += OnFadeTick;
		_fadeTimer.Start();
	}

	private void OnFadeTick(object? sender, EventArgs e)
	{
		if (IsDisposed)
		{
			StopFadeTimer();
			return;
		}

		double step = _fadeSpeedUnits / 1000.0;

		if (_fadeIncreasing)
		{
			if (Opacity < _fadeTargetOpacity)
			{
				Opacity = Math.Min(_fadeTargetOpacity, Opacity + step);
				return;
			}

			Opacity = _fadeTargetOpacity;
			CompleteCurrentFade(true);
			return;
		}

		if (Opacity > 0.1)
		{
			Opacity = Math.Max(0, Opacity - step);
			return;
		}

		Opacity = 0;
		bool closeAfterFadeOut = _closeAfterFadeOut;
		CompleteCurrentFade(false);
		if (closeAfterFadeOut)
		{
			_fadeOutComplete = true;
			Close();
		}
	}

	private void CompleteCurrentFade(bool fadeIn)
	{
		StopFadeTimer();
		_isFading = false;

		if (fadeIn)
		{
			FadeInCompleted?.Invoke(this, EventArgs.Empty);
		}
		else
		{
			FadeOutCompleted?.Invoke(this, EventArgs.Empty);
		}
	}

	private void StopFadeTimer()
	{
		if (_fadeTimer == null)
		{
			return;
		}

		_fadeTimer.Stop();
		_fadeTimer.Tick -= OnFadeTick;
		_fadeTimer.Dispose();
		_fadeTimer = null;
	}
	#endregion

	#region Protected/Internal Virtual
	/// <summary>
	/// Determines if the specified screen point is within the title bar area.
	/// </summary>
	/// <param name="screenPoint">The screen coordinates to test.</param>
	/// <returns>True if the point is in the title bar area; otherwise false.</returns>
	internal virtual bool IsInTitleBarArea(Point screenPoint) => false;

	/// <summary>
	/// Determines if the specified screen point is over the control buttons (min/max/close).
	/// </summary>
	/// <param name="screenPoint">The screen coordinates to test.</param>
	/// <returns>True if the point is over control buttons; otherwise false.</returns>
	internal virtual bool IsOnControlButtons(Point screenPoint) => false;

	/// <summary>
	/// Determines if the specified screen point is over chrome content that handles its own
	/// mouse input, such as injected caption views (navigator tabs) or ButtonSpecs.
	/// </summary>
	/// <param name="screenPoint">The screen coordinates to test.</param>
	/// <returns>True if interactive chrome content is under the point; otherwise false.</returns>
	internal bool IsOverInteractiveChromeContent(Point screenPoint) =>
		IsOverInteractiveChromeView(PointToWindow(screenPoint));

	// ReSharper disable VirtualMemberNeverOverridden.Global
	/// <summary>
	/// Suspend processing of non-client painting.
	/// </summary>
	protected virtual void SuspendPaint() => _ignoreCount++;

	/// <summary>
	/// Resume processing of non-client painting.
	/// </summary>
	protected virtual void ResumePaint() => _ignoreCount--;

	/// <summary>
	/// Create the redirector instance.
	/// </summary>
	/// <returns>PaletteRedirect derived class.</returns>
	protected virtual PaletteRedirect CreateRedirector() => new PaletteRedirect(_palette);

	/// <summary>
	/// Processes a notification from palette storage of a button spec change.
	/// </summary>
	/// <param name="sender">Source of notification.</param>
	/// <param name="e">An EventArgs containing event data.</param>
	protected virtual void OnButtonSpecChanged(object? sender, EventArgs e)
	{
	}

	/// <summary>
	/// Raises the PaletteChanged event.
	/// </summary>
	/// <param name="e">An EventArgs containing the event data.</param>
	protected virtual void OnPaletteChanged(EventArgs e)
	{
		// Update the redirector with latest palette
		Redirector.Target = _palette;

		// A new palette source means we need to layout and redraw
		OnNeedPaint(LocalCustomPalette!, new NeedLayoutEventArgs(true));

		PaletteChanged?.Invoke(this, e);
	}

	/// <summary>
	/// Raises the ApplyUseThemeFormChromeBorderWidth event.
	/// </summary>
	/// <param name="e">An EventArgs containing the event data.</param>
	protected virtual void OnApplyUseThemeFormChromeBorderWidthChanged(EventArgs e) => ApplyUseThemeFormChromeBorderWidthChanged?.Invoke(this, e);

	/// <summary>
	/// Occurs when the UseThemeFormChromeBorderWidthChanged event is fired for the current palette.
	/// </summary>
	/// <param name="sender">Source of the event.</param>
	/// <param name="e">An EventArgs containing the event data.</param>
	protected virtual void OnUseThemeFormChromeBorderWidthChanged(object? sender, EventArgs e)
	{
	}

	/// <summary>
	/// Processes a notification from palette storage of a paint and optional layout required.
	/// </summary>
	/// <param name="sender">Source of notification.</param>
	/// <param name="e">An NeedLayoutEventArgs containing event data.</param>
	/// <exception cref="ArgumentNullException"></exception>
	protected virtual void OnNeedPaint(object? sender, [DisallowNull] NeedLayoutEventArgs e)
	{
		Debug.Assert(e != null);

		// Validate incoming reference
		if (e == null)
		{
			ThrowHelper.ThrowArgumentNullException(nameof(e));
		}

		// Do we need to recalc the border size as well as invalidate?
		if (e.NeedLayout)
		{
			NeedLayout = true;
		}
		InvalidateNonClient();
	}

	/// <summary>
	/// Process Windows-based messages.
	/// </summary>
	/// <param name="m">A Windows-based message.</param>
	protected override void WndProc(ref Message m)
	{
		var processed = false;

		// We do not process the message if on an MDI child, because doing so prevents the
		// LayoutMdi call on the parent from working and cascading/tiling the children
		// WM_GETMINMAXINFO and WM_WINDOWPOSCHANGING must both be intercepted to prevent the
		// DWM-extended values from being applied. Fixes issue #3013.
		//
		// WM_GETMINMAXINFO: Windows sends this multiple times during the maximize sequence —
		// including after IsFormMaximized becomes true. We fill our work-area values and return 0
		// immediately so neither DefWndProc nor base.WndProc can overwrite lParam.
		//
		// WM_WINDOWPOSCHANGING: DefWindowProc reads our MINMAXINFO correctly but then adds its
		// own DWM extended-frame offset (typically ±8 px), producing the final x/y/cx/cy values
		// it sends here. We snap them back to the work area so the window lands exactly on it.
		if (_themedApp
			&& m.Msg is PI.WM_.GETMINMAXINFO or PI.WM_.WINDOWPOSCHANGING
			&& (MdiParent is null || UseThemeFormChromeBorderWidth))
		{
			if (m.Msg == PI.WM_.GETMINMAXINFO)
			{
				// Fill our MINMAXINFO and return 0 (required by WM_GETMINMAXINFO docs).
				// Do NOT call DefWndProc or base.WndProc as either would overwrite lParam.
				OnWM_GETMINMAXINFO(ref m);
				m.Result = IntPtr.Zero;
				return;
			}

			// WM_WINDOWPOSCHANGING — snap any DWM-extended position/size back to the work area.
			if (m.LParam != IntPtr.Zero)
			{
				var wp = (PI.WINDOWPOS)Marshal.PtrToStructure(m.LParam, typeof(PI.WINDOWPOS))!;
				const int MONITOR_DEFAULT_TO_NEAREST = 0x00000002;
				IntPtr mon = PI.MonitorFromWindow(m.HWnd, MONITOR_DEFAULT_TO_NEAREST);
				if (mon != IntPtr.Zero)
				{
					PI.MONITORINFO mi = PI.GetMonitorInfo(mon);
					int workLeft = mi.rcWork.left;
					int workTop = mi.rcWork.top;
					int workWidth = mi.rcWork.right - mi.rcWork.left;
					int workHeight = mi.rcWork.bottom - mi.rcWork.top;

					// Detect the DWM-extended pattern: window extends past all four work-area edges.
					bool overLeft = wp.x < workLeft;
					bool overTop = wp.y < workTop;
					bool overRight = (wp.x + wp.cx) > (workLeft + workWidth);
					bool overBottom = (wp.y + wp.cy) > (workTop + workHeight);

					if (overLeft && overTop && overRight && overBottom)
					{
						wp.x = workLeft;
						wp.y = workTop;
						wp.cx = workWidth;
						wp.cy = workHeight;
						Marshal.StructureToPtr(wp, m.LParam, true);
					}
				}
			}
		}

		// WM_NCCALCSIZE is skipped for maximized forms and MDI children with a system caption
		// so LayoutMdi / maximize can use OS chrome. FormBorderStyle.None must still intercept
		// from the first CreateWindow message — otherwise an MDI child flashes the system title bar
		// before OnLoad enables custom chrome (issue #2922).
		if (m.Msg == PI.WM_.NCCALCSIZE && ShouldInterceptNonClientCalcSize())
		{
			processed = OnWM_NCCALCSIZE(ref m);
		}

		// Do we need to override message processing?
		if (!IsDisposed && !Disposing)
		{
			if (s_taskbarButtonCreatedMsg != 0 && m.Msg == (int)s_taskbarButtonCreatedMsg)
			{
				_taskbarButtonCreated = true;
				UpdateTaskbarThumbnailButtons();
				processed = true;
			}

			switch (m.Msg)
			{
				case PI.WM_.STYLECHANGING:
					// MDI client / DefMDIChildProc may add WS_CAPTION during WM_CREATE.
					// Strip it before the style lands so the first paint has no system caption.
					SuppressSystemCaptionStyleChange(ref m);
					break;

				case PI.WM_.ERASEBKGND:
					// Windows erases newly exposed regions before WM_NCPAINT/WM_PAINT.
					// On custom chrome that fill is a black flash during max/min/restore.
					if (_themedApp && !DesignMode)
					{
						m.Result = (IntPtr)1;
						processed = true;
					}
					break;

				case PI.WM_.NCPAINT:
					processed = _ignoreCount > 0 || OnWM_NCPAINT(ref m);
					break;

				case PI.WM_.NCHITTEST:
					processed = OnWM_NCHITTEST(ref m);
					break;

				case PI.WM_.NCACTIVATE:
					processed = OnWM_NCACTIVATE(ref m);
					break;

				case PI.WM_.NCMOUSEMOVE:
					processed = OnWM_NCMOUSEMOVE(ref m);
					break;

				case PI.WM_.NCLBUTTONDOWN:
					processed = OnWM_NCLBUTTONDOWN(ref m);
					break;

				case PI.WM_.NCLBUTTONUP:
					processed = OnWM_NCLBUTTONUP(ref m);
					break;

				case PI.WM_.NCRBUTTONDOWN:
					processed = OnWM_NCRBUTTONDOWN(ref m);
					break;

				case PI.WM_.NCRBUTTONUP:
					processed = OnWM_NCRBUTTONUP(ref m);
					break;

				case PI.WM_.MOUSEMOVE:
					if (_captured)
					{
						processed = OnWM_MOUSEMOVE(ref m);
					}

					break;
				case PI.WM_.LBUTTONUP:
					if (_captured)
					{
						processed = OnWM_LBUTTONUP(ref m);
					}
					break;

				case PI.WM_.NCMOUSELEAVE:
					if (!_captured)
					{
						processed = OnWM_NCMOUSELEAVE(ref m);
					}
					break;

				case PI.WM_.NCLBUTTONDBLCLK:
					processed = OnWM_NCLBUTTONDBLCLK(ref m);
					break;

				case PI.WM_.SYSCOMMAND:
					{
						var sc = (PI.SC_)(m.WParam.ToInt64() & 0xFFF0);
						// Is this the command for closing the form?
						if (sc == PI.SC_.CLOSE)
						{
							PropertyInfo? pi = typeof(Form).GetProperty(nameof(CloseReason),
								BindingFlags.Instance |
								BindingFlags.SetProperty |
								BindingFlags.NonPublic);

							// Update form with the reason for the close
							pi?.SetValue(this, CloseReason.UserClosing, null);
						}

						// Right-click on themed caption must not open the system menu when over
						// interactive chrome, or anywhere in the title-bar strip we own.
						if (sc == PI.SC_.MOUSEMENU)
						{
							Point screenPt = Control.MousePosition;
							if (IsOverInteractiveChromeView(PointToWindow(screenPt)) || IsInTitleBarArea(screenPt))
							{
								processed = true;
								m.Result = IntPtr.Zero;
								break;
							}
						}

						if (sc is PI.SC_.MINIMIZE or PI.SC_.MAXIMIZE or PI.SC_.RESTORE)
						{
							// Atomic caption/taskbar transitions emit several WM_SIZE messages.
							// Coalesce layout to one pass at the final size; skip the wasted
							// 0-px client layout when minimizing.
							SuspendLayout();
							try
							{
								base.WndProc(ref m);
							}
							finally
							{
								ResumeLayout(!CommonHelper.IsFormMinimized(this));
							}

							processed = true;
							break;
						}

						if (sc != PI.SC_.KEYMENU)
						{
							processed = OnPaintNonClient(ref m);
						}
					}
					break;
				case PI.WM_.INITMENU:
				case PI.WM_.SETTEXT:
				case PI.WM_.HELP:
					processed = OnPaintNonClient(ref m);
					break;
				case 0x00AE:
					// Mystery message causes OS title bar buttons to draw, we want to
					// prevent that and ignoring the messages seems to do no harm.
					processed = true;
					break;
				case 0xC1BC:
					// Under Windows7 a modal window with custom chrome under the DWM
					// will sometimes not be drawn when first shown. So we spot the window
					// message used to indicate a window is shown and manually request layout
					// and paint of the non-client area to get it shown.
					PerformNeedPaint(true);
					break;
				case PI.WM_.COMMAND:
					{
						var wp = (uint)(m.WParam.ToInt64() & 0xFFFFFFFF);
						if (((wp >> 16) & 0xFFFF) == PI.THBN_CLICKED)
						{
							var buttonId = wp & 0xFFFF;
							ThumbnailButtonClick?.Invoke(this, new ThumbnailButtonClickEventArgs(buttonId));
							processed = true;
						}
					}
					break;
			}
		}

		// If the message has not been handled, let base class process it
		if (!processed && m.Msg != PI.WM_.GETMINMAXINFO)
		{
			base.WndProc(ref m);
			_shadowManager.WndProc(ref m);
		}

		if (m.Msg == PI.WM_.SIZE)
		{
			// Make sure sizing is completed (due to above base) before taking a clean snapshot for focus lost
			_blurManager.TakeSnapshot();

			// Discrete maximize/restore needs a synchronous NC paint; repeated SIZE_RESTORED
			// during border-drag must not take this path.
			var sizeState = (int)(m.WParam.ToInt64() & 0xFFFF);
			if (sizeState != _lastWmSizeState)
			{
				int previousState = _lastWmSizeState;
				_lastWmSizeState = sizeState;

				if (sizeState == (int)PI.SIZE_.MAXIMIZED
					|| (sizeState == (int)PI.SIZE_.RESTORED
						&& previousState is (int)PI.SIZE_.MAXIMIZED or (int)PI.SIZE_.MINIMIZED))
				{
					RedrawNonClientNow();
				}
			}
		}
	}

	/// <summary>
	/// Creates and populates the MINMAXINFO structure for a maximized window.
	/// Puts the structure into memory address given by lParam.
	/// Only used to process a WM_GETMINMAXINFO message.
	/// </summary>
	/// <param name="m">A Windows-based message.</param>
	protected virtual void OnWM_GETMINMAXINFO(ref Message m)
	{
		PI.MINMAXINFO mmi = (PI.MINMAXINFO)Marshal.PtrToStructure(m.LParam, typeof(PI.MINMAXINFO))!;

		// Adjust the maximized size and position to fit the work area of the correct monitor.
		// For multi-monitor: ptMaxPosition must be in primary-monitor coordinates per MSDN.
		// See https://stackoverflow.com/questions/35984883 and https://github.com/Krypton-Suite/Standard-Toolkit/issues/3249
		const int MONITOR_DEFAULT_TO_NEAREST = 0x00000002;
		const int MONITOR_DEFAULT_TO_PRIMARY = 0x00000001;
		IntPtr targetMonitor = PI.MonitorFromWindow(m.HWnd, MONITOR_DEFAULT_TO_NEAREST);
		IntPtr primaryMonitor = PI.MonitorFromWindow(IntPtr.Zero, MONITOR_DEFAULT_TO_PRIMARY);

		if (targetMonitor != IntPtr.Zero && primaryMonitor != IntPtr.Zero)
		{
			PI.MONITORINFO targetInfo = PI.GetMonitorInfo(targetMonitor);
			PI.MONITORINFO primaryInfo = PI.GetMonitorInfo(primaryMonitor);
			PI.RECT rcWorkArea = targetInfo.rcWork;
			PI.RECT rcTargetMonitor = targetInfo.rcMonitor;

			// ptMaxPosition must be expressed relative to the primary monitor so Windows
			// correctly places the maximized window on the target (possibly secondary) monitor.
			mmi.ptMaxPosition.X = primaryInfo.rcMonitor.left + rcWorkArea.left - rcTargetMonitor.left;
			mmi.ptMaxPosition.Y = primaryInfo.rcMonitor.top + rcWorkArea.top - rcTargetMonitor.top;
			mmi.ptMaxSize.X = rcWorkArea.right - rcWorkArea.left;
			mmi.ptMaxSize.Y = rcWorkArea.bottom - rcWorkArea.top;
			// https://github.com/Krypton-Suite/Standard-Toolkit/issues/415 so changed to "* 3 / 2"
			mmi.ptMinTrackSize.X = Math.Max(mmi.ptMinTrackSize.X * 3 / 2, MinimumSize.Width);
			mmi.ptMinTrackSize.Y = Math.Max(mmi.ptMinTrackSize.Y * 2, MinimumSize.Height);

			// https://github.com/Krypton-Suite/Standard-Toolkit/issues/459
			if (MaximumSize.Width > mmi.ptMinTrackSize.X
				&& MaximumSize.Width < mmi.ptMaxSize.X)
			{
				mmi.ptMaxSize.X = MaximumSize.Width;
			}
			if (MaximumSize.Height > mmi.ptMinTrackSize.Y
				&& MaximumSize.Height < mmi.ptMaxSize.Y)
			{
				mmi.ptMaxSize.Y = MaximumSize.Height;
			}
		}

		Marshal.StructureToPtr(mmi, m.LParam, true);
	}

	/// <summary>
	/// Process the WM_NCCALCSIZE message when overriding window chrome.
	/// </summary>
	/// <param name="m">A Windows-based message.</param>
	/// <returns>True if the message was processed; otherwise false.</returns>
	protected virtual bool OnWM_NCCALCSIZE(ref Message m)
	{
		// Does the LParam contain a RECT or an NCCALCSIZE_PARAMS
		if (m.WParam != IntPtr.Zero)
		{
			// Get the border sizing needed around the client area
			Padding borders = RealWindowBorders;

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

	/// <summary>
	/// Process the WM_NCPAINT message when overriding window chrome.
	/// </summary>
	/// <param name="m">A Windows-based message.</param>
	/// <returns>True if the message was processed; otherwise false.</returns>
	protected virtual bool OnWM_NCPAINT(ref Message m)
	{
		// Perform actual paint operation
		if (!_disposing)
		{
			OnNonClientPaint(m.HWnd);
		}

		// We have handled the message
		m.Result = (IntPtr)1;

		// Message processed, do not pass onto base class for processing
		return true;
	}

	/// <summary>
	/// Process the WM_NCHITTEST message when overriding window chrome.
	/// </summary>
	/// <param name="m">A Windows-based message.</param>
	/// <returns>True if the message was processed; otherwise false.</returns>
	protected virtual bool OnWM_NCHITTEST(ref Message m)
	{
		// Extract the point in screen coordinates
		var screenPoint = PointFromMessageLParam(m.LParam);

		// Convert to window coordinates
		Point windowPoint = ScreenToWindow(screenPoint);

		// Perform hit testing
		m.Result = WindowChromeHitTest(windowPoint);

		// Message processed, do not pass onto base class for processing
		return true;
	}


	/// <summary>
	/// Process the WM_NCACTIVATE message when overriding window chrome.
	/// </summary>
	/// <param name="m">A Windows-based message.</param>
	/// <returns>True if the message was processed; otherwise false.</returns>
	protected virtual bool OnWM_NCACTIVATE(ref Message m)
	{
		// Cache the new active state
		WindowActive = m.WParam == (IntPtr)1;

		// Never pass WM_NCACTIVATE to DefWndProc for MDI children: the first activate
		// would paint the system caption/border before custom chrome is on screen (issue #2922).
		// MDI activation still proceeds via WM_MDIACTIVATE / MdiChildActivate.
		if ((MdiParent != null) && !_activated)
		{
			_activated = true;
		}

		m.Result = (IntPtr)1;
		return true;
	}

	/// <summary>
	/// Process a windows message that requires the non client area be repainted.
	/// </summary>
	/// <param name="m">A Windows-based message.</param>
	/// <returns>True if the message was processed; otherwise false.</returns>
	protected virtual bool OnPaintNonClient(ref Message m)
	{
		// DefWndProc can re-enter WndProc with WM_NCPAINT (e.g. WM_SETTEXT). Suspend nested
		// chrome paints, then request a single coalesced repaint. Modal move/size loops must
		// keep painting live because DefWndProc does not return until the drag ends.
		var suppressNestedPaint = true;
		if (m.Msg == PI.WM_.SYSCOMMAND)
		{
			var sc = (PI.SC_)(m.WParam.ToInt64() & 0xFFF0);
			if (sc is PI.SC_.SIZE or PI.SC_.MOVE)
			{
				suppressNestedPaint = false;
			}
		}

		if (suppressNestedPaint)
		{
			SuspendPaint();
			try
			{
				DefWndProc(ref m);
			}
			finally
			{
				ResumePaint();
			}
		}
		else
		{
			DefWndProc(ref m);
		}

		InvalidateNonClient();

		return true;
	}

	/// <summary>
	/// Process the WM_NCMOUSEMOVE message when overriding window chrome.
	/// </summary>
	/// <param name="m">A Windows-based message.</param>
	/// <returns>True if the message was processed; otherwise false.</returns>
	protected virtual bool OnWM_NCMOUSEMOVE(ref Message m)
	{
		// Extract the point in screen coordinates
		var screenPoint = PointFromMessageLParam(m.LParam);

		// Convert to window coordinates
		Point windowPoint = ScreenToWindow(screenPoint);

		// Perform actual mouse movement actions
		WindowChromeNonClientMouseMove(windowPoint);

		// If we are not tracking when the mouse leaves the non-client window
		if (!_trackingMouse)
		{
			var tme = new PI.TRACKMOUSEEVENTS
			{
				// This structure needs to know its own size in bytes
				cbSize = (uint)Marshal.SizeOf(typeof(PI.TRACKMOUSEEVENTS)),
				dwHoverTime = 100,

				// We need to know then the mouse leaves the non client window area
				dwFlags = PI.TME_LEAVE | PI.TME_NONCLIENT,

				// We want to track our own window
				hWnd = Handle
			};

			// Call Win32 API to start tracking
			PI.TrackMouseEvent(ref tme);

			// Do not need to track again until mouse reenters the window
			_trackingMouse = true;
		}

		// Indicate that we processed the message
		m.Result = IntPtr.Zero;

		// Message processed, do not pass onto base class for processing
		return true;
	}

	/// <summary>
	/// Process the WM_NCLBUTTONDOWN message when overriding window chrome.
	/// </summary>
	/// <param name="m">A Windows-based message.</param>
	/// <returns>True if the message was processed; otherwise false.</returns>
	protected virtual bool OnWM_NCLBUTTONDOWN(ref Message m)
	{
		// Extract the point in screen coordinates
		var screenPoint = PointFromMessageLParam(m.LParam);

		// Convert to window coordinates
		Point windowPoint = ScreenToWindow(screenPoint);

		// Perform actual mouse down processing
		return WindowChromeLeftMouseDown(windowPoint);
	}

	/// <summary>
	/// Process the WM_LBUTTONUP message when overriding window chrome.
	/// </summary>
	/// <param name="m">A Windows-based message.</param>
	/// <returns>True if the message was processed; otherwise false.</returns>
	protected virtual bool OnWM_NCLBUTTONUP(ref Message m)
	{
		// Extract the point in screen coordinates
		var screenPoint = PointFromMessageLParam(m.LParam);

		// Convert to window coordinates
		Point windowPoint = ScreenToWindow(screenPoint);

		// Perform actual mouse up processing
		return WindowChromeLeftMouseUp(windowPoint);
	}

	/// <summary>
	/// Process the WM_NCRBUTTONDOWN message when overriding window chrome.
	/// </summary>
	/// <param name="m">A Windows-based message.</param>
	/// <returns>True if the message was processed; otherwise false.</returns>
	protected virtual bool OnWM_NCRBUTTONDOWN(ref Message m)
	{
		var screenPoint = PointFromMessageLParam(m.LParam);
		Point windowPoint = ScreenToWindow(screenPoint);

		// Always route through the view first so caption tabs / button specs can handle RightClick.
		WindowChromeRightMouseDown(windowPoint);

		// Swallow when over interactive chrome so DefWndProc cannot open the system menu
		// (HTCAPTION right-clicks otherwise show Restore/Move/Size/…).
		if (IsOverInteractiveChromeView(windowPoint))
		{
			m.Result = IntPtr.Zero;
			return true;
		}

		return false;
	}

	/// <summary>
	/// Process the WM_NCRBUTTONUP message when overriding window chrome.
	/// </summary>
	/// <param name="m">A Windows-based message.</param>
	/// <returns>True if the message was processed; otherwise false.</returns>
	protected virtual bool OnWM_NCRBUTTONUP(ref Message m)
	{
		var screenPoint = PointFromMessageLParam(m.LParam);
		Point windowPoint = ScreenToWindow(screenPoint);

		WindowChromeRightMouseUp(windowPoint);

		// Must swallow UP as well — Windows often opens the system menu from NCRBUTTONUP.
		if (IsOverInteractiveChromeView(windowPoint))
		{
			m.Result = IntPtr.Zero;
			return true;
		}

		return false;
	}

	/// <summary>
	/// Process the WM_NCMOUSELEAVE message when overriding window chrome.
	/// </summary>
	/// <param name="m">A Windows-based message.</param>
	/// <returns>True if the message was processed; otherwise false.</returns>
	protected virtual bool OnWM_NCMOUSELEAVE(ref Message m)
	{
		_blurManager.TakeSnapshot();
		// Next time the mouse enters the window we need to track it leaving
		_trackingMouse = false;

		// Spurious WM_NCMOUSELEAVE can fire while moving between title-bar ButtonSpecs or into the client area.
		if (!IsMouseReallyOverWindowChrome())
		{
			WindowChromeMouseLeave();
			InvalidateNonClient();
		}

		// Indicate that we processed the message
		m.Result = IntPtr.Zero;

		// Message processed, do not pass onto base class for processing
		return true;
	}

	/// <summary>
	/// Process the OnWM_MOUSEMOVE message when overriding window chrome.
	/// </summary>
	/// <param name="m">A Windows-based message.</param>
	/// <returns>True if the message was processed; otherwise false.</returns>
	protected virtual bool OnWM_MOUSEMOVE(ref Message m)
	{
		// Extract the point in client coordinates
		var clientPoint = PointFromMessageLParam(m.LParam);

		// Convert to screen coordinates
		Point screenPoint = PointToScreen(clientPoint);

		// Convert to window coordinates
		Point windowPoint = ScreenToWindow(screenPoint);

		// Perform actual mouse movement actions
		WindowChromeNonClientMouseMove(windowPoint);

		return true;
	}

	/// <summary>
	/// Process the WM_LBUTTONUP message when overriding window chrome.
	/// </summary>
	/// <param name="m">A Windows-based message.</param>
	/// <returns>True if the message was processed; otherwise false.</returns>
	protected virtual bool OnWM_LBUTTONUP(ref Message m)
	{
		// Capture has now expired
		_captured = false;
		Capture = false;

		// Next time the mouse enters the window we need to track it leaving
		_trackingMouse = false;

		// Extract the point in client coordinates
		var clientPoint = PointFromMessageLParam(m.LParam);

		// Convert to screen coordinates
		Point screenPoint = PointToScreen(clientPoint);

		// Convert to window coordinates
		Point windowPoint = ScreenToWindow(screenPoint);

		// Pass message onto the view elements
		ViewManager?.MouseUp(new MouseEventArgs(MouseButtons.Left, 0, windowPoint.X, windowPoint.Y, 0), windowPoint);

		// Pass message onto the view elements
		ViewManager?.MouseLeave(EventArgs.Empty);

		// Need a repaint to show change
		InvalidateNonClient();

		return true;
	}

	/// <summary>
	/// Process the WM_NCLBUTTONDBLCLK message when overriding window chrome.
	/// </summary>
	/// <param name="m">A Windows-based message.</param>
	/// <returns>True if the message was processed; otherwise false.</returns>
	protected virtual bool OnWM_NCLBUTTONDBLCLK(ref Message m)
	{
		// Extract the point in screen coordinates
		var screenPoint = PointFromMessageLParam(m.LParam);

		// Convert to window coordinates
		Point windowPoint = ScreenToWindow(screenPoint);

		// Find the view element under the mouse
		ViewBase? pointView = ViewManager?.Root.ViewFromPoint(windowPoint);

		// Try and find a mouse controller for the active view
		IMouseController? controller = pointView?.FindMouseController();

		// Eat the message
		return controller != null;
	}

	/// <summary>
	/// <see langword="true"/> when the non-client blit should leave the caption band for the window backdrop.
	/// </summary>
	protected virtual bool WantsBackdropCaptionBlit(Padding borders) => false;

	/// <summary>
	/// Paints caption text and buttons onto <paramref name="windowDc"/> without an opaque caption fill.
	/// </summary>
	protected virtual bool PaintBackdropCaption(IntPtr windowDc, Rectangle windowBounds) => false;

	/// <summary>
	/// Reports whether the transparent caption blit succeeded.
	/// </summary>
	protected virtual void OnBackdropCaptionBlitResult(bool succeeded)
	{
	}

	/// <summary>
	/// Perform chrome window painting in the non-client areas.
	/// </summary>
	/// <param name="hWnd">Window handle of window being painted.</param>
	protected virtual void OnNonClientPaint(IntPtr hWnd)
	{
		// Create rectangle that encloses the entire window
		Rectangle windowBounds = RealWindowRectangle;
		// We can only draw a window that has some size
		if (windowBounds is { Width: > 0, Height: > 0 })
		{
			// Get the device context for this window
			IntPtr hDC = PI.GetWindowDC(Handle);

			// If we managed to get a device context
			if (hDC != IntPtr.Zero)
			{
				uint previousLayout = BeginPhysicalWindowDcLayout(hDC);
				try
				{
					// Find the rectangle that covers the client area of the form
					Padding borders = RealWindowBorders;

					var clipClientRect = new Rectangle(borders.Left, borders.Top,
						windowBounds.Width - borders.Horizontal, windowBounds.Height - borders.Vertical);

					var minimized = CommonHelper.IsFormMinimized(this);

					// After excluding the client area, is there anything left to draw?
					if (minimized || clipClientRect is { Width: > 0, Height: > 0 })
					{
						// If not minimized we need to clip the client area
						if (!minimized)
						{
							// Exclude client area from being drawn into and bit blitted
							PI.ExcludeClipRect(hDC, clipClientRect.Left, clipClientRect.Top,
								clipClientRect.Right, clipClientRect.Bottom);
						}

						// Create one the correct size and cache for future drawing
						IntPtr hBitmap = PI.CreateCompatibleBitmap(hDC, windowBounds.Width, windowBounds.Height);

						// If we managed to get a compatible bitmap
						if (hBitmap != IntPtr.Zero)
						{
							// Draw into a display-compatible memory DC so opacity works. The window DC
							// has LAYOUT_RTL cleared for this paint so BitBlt does not mirror glyphs
							// (issue #2103).
							// Select the new bitmap into the screen DC
							IntPtr oldBitmap = PI.SelectObject(_screenDC, hBitmap);

							try
							{
								// Drawing is easier when using a Graphics instance
								using (Graphics g = Graphics.FromHdc(_screenDC))
								{
									// CreateCompatibleBitmap is uninitialized (reads as black). Clear to
									// BackColor so gaps during a size transition are not blit as black.
									// The destination DC already excludes the client area.
									g.Clear(BackColor);
									WindowChromePaint(g, windowBounds);
								}

								// Leave the caption band unpainted when a backdrop should show through it.
								// The memory bitmap stays opaque so a failed caption pass can still blit the chrome.
								bool captionBlit = WantsBackdropCaptionBlit(borders);
								if (captionBlit)
								{
									int saved = PI.IntSaveDC(new HandleRef(this, hDC));
									PI.ExcludeClipRect(hDC, borders.Left, 0, windowBounds.Width - borders.Right, borders.Top);
									PI.BitBlt(hDC, 0, 0, windowBounds.Width, windowBounds.Height, _screenDC, 0, 0, PI.SRCCOPY);
									if (saved != 0)
									{
										PI.IntRestoreDC(new HandleRef(this, hDC), saved);
									}

									bool captionPainted = PaintBackdropCaption(hDC, windowBounds);
									if (!captionPainted)
									{
										PI.BitBlt(hDC, 0, 0, windowBounds.Width, windowBounds.Height, _screenDC, 0, 0, PI.SRCCOPY);
									}

									OnBackdropCaptionBlitResult(captionPainted);
								}
								else
								{
									PI.BitBlt(hDC, 0, 0, windowBounds.Width, windowBounds.Height, _screenDC, 0, 0, PI.SRCCOPY);
								}
							}
							finally
							{
								// Restore the original bitmap
								PI.SelectObject(_screenDC, oldBitmap);

								// Delete the temporary bitmap
								PI.DeleteObject(hBitmap);
							}
						}
						else
						{
							// Drawing is easier when using a Graphics instance
							using Graphics g = Graphics.FromHdc(hDC);
							g.Clear(BackColor);
							WindowChromePaint(g, windowBounds);
						}
					}
				}
				finally
				{
					EndPhysicalWindowDcLayout(hDC, previousLayout);

					// Must always release the device context
					PI.ReleaseDC(Handle, hDC);
				}
			}
		}

		// Bump the number of paints that have occurred
		PaintCount++;
	}

	/// <summary>
	/// Called when the active state of the window changes.
	/// </summary>
	protected virtual void OnWindowActiveChanged() => WindowActiveChanged?.Invoke(this, EventArgs.Empty);

	/// <summary>
	/// Gets and sets the need to layout the view.
	/// </summary>
	protected bool NeedLayout { get; set; }
	// ReSharper restore VirtualMemberNeverOverridden.Global
	#endregion

	#region Protected Chrome
	/// <summary>
	/// Perform setup for custom chrome.
	/// </summary>
	protected virtual void WindowChromeStart()
	{
	}

	/// <summary>
	/// Perform cleanup when custom chrome ending.
	/// </summary>
	protected virtual void WindowChromeEnd()
	{
	}

	/// <summary>
	/// Perform hit testing.
	/// </summary>
	/// <param name="pt">Point in window coordinates.</param>
	/// <returns></returns>
	protected virtual IntPtr WindowChromeHitTest(Point pt) => (IntPtr)PI.HT.CLIENT;

	/// <summary>
	/// Perform painting of the window chrome.
	/// </summary>
	/// <param name="g">Graphics instance to use for drawing.</param>
	/// <param name="bounds">Bounds enclosing the window chrome.</param>
	protected virtual void WindowChromePaint(Graphics g, Rectangle bounds)
	{
	}

	/// <summary>
	/// Perform non-client mouse movement processing.
	/// </summary>
	/// <param name="pt">Point in window coordinates.</param>
	protected virtual void WindowChromeNonClientMouseMove(Point pt) => ViewManager?.MouseMove(new MouseEventArgs(MouseButtons.None, 0, pt.X, pt.Y, 0), pt);

	/// <summary>
	/// Process the left mouse down event.
	/// </summary>
	/// <param name="windowPoint">Window coordinate of the mouse down.</param>
	/// <returns>True if event is processed; otherwise false.</returns>
	protected virtual bool WindowChromeLeftMouseDown(Point windowPoint)
	{
		ViewManager?.MouseDown(new MouseEventArgs(MouseButtons.Left, 1, windowPoint.X, windowPoint.Y, 0), windowPoint);

		// If we moused down on an active view element
		// Ask the controller if the mouse down should be ignored by wnd proc processing
		IMouseController? controller = ViewManager?.ActiveView?.FindMouseController();
		return controller is { IgnoreVisualFormLeftButtonDown: true };
	}

	/// <summary>
	/// Process the left mouse up event.
	/// </summary>
	/// <param name="pt">Window coordinate of the mouse up.</param>
	/// <returns>True if event is processed; otherwise false.</returns>
	protected virtual bool WindowChromeLeftMouseUp(Point pt)
	{
		ViewManager?.MouseUp(new MouseEventArgs(MouseButtons.Left, 0, pt.X, pt.Y, 0), pt);

		// By default, we have not handled the mouse up event
		return false;
	}

	/// <summary>
	/// Process the right mouse down event.
	/// </summary>
	/// <param name="windowPoint">Window coordinate of the mouse down.</param>
	/// <returns>True if event is processed; otherwise false.</returns>
	protected virtual bool WindowChromeRightMouseDown(Point windowPoint)
	{
		ViewManager?.MouseDown(new MouseEventArgs(MouseButtons.Right, 1, windowPoint.X, windowPoint.Y, 0), windowPoint);
		return IsOverInteractiveChromeView(windowPoint);
	}

	/// <summary>
	/// Process the right mouse up event.
	/// </summary>
	/// <param name="pt">Window coordinate of the mouse up.</param>
	/// <returns>True if event is processed; otherwise false.</returns>
	protected virtual bool WindowChromeRightMouseUp(Point pt)
	{
		ViewManager?.MouseUp(new MouseEventArgs(MouseButtons.Right, 0, pt.X, pt.Y, 0), pt);
		return IsOverInteractiveChromeView(pt);
	}

	/// <summary>
	/// Gets whether the window point is over chrome content that owns a mouse controller
	/// (caption tabs, button specs, etc.).
	/// </summary>
	/// <param name="windowPoint">Point in window coordinates.</param>
	/// <returns>True when an interactive chrome view is under the point.</returns>
	protected virtual bool IsOverInteractiveChromeView(Point windowPoint)
	{
		if (ViewManager?.Root == null)
		{
			return false;
		}

		ViewBase? view = ViewManager.Root.ViewFromPoint(windowPoint);
		return view?.FindMouseController() != null;
	}

	/// <summary>
	/// Converts a screen point into window coordinates.
	/// </summary>
	/// <param name="screenPoint">Point in screen coordinates.</param>
	/// <returns>Point in window coordinates.</returns>
	protected Point PointToWindow(Point screenPoint) => ScreenToWindow(screenPoint);

	/// <summary>
	/// Perform mouse leave processing.
	/// </summary>
	protected virtual void WindowChromeMouseLeave()
	{
		if (IsMouseReallyOverWindowChrome())
		{
			return;
		}

		// Pass message onto the view elements
		ViewManager?.MouseLeave(EventArgs.Empty);
	}

	/// <summary>
	/// Gets a value indicating if the screen mouse position is still over window chrome that should retain button tracking.
	/// </summary>
	/// <returns>True if the pointer should not be treated as having left; otherwise false.</returns>
	protected virtual bool IsMouseReallyOverWindowChrome()
	{
		if (!IsHandleCreated)
		{
			return false;
		}

		var screenPoint = Control.MousePosition;

		if (ClientRectangle.Contains(PointToClient(screenPoint)))
		{
			return true;
		}

		Point windowPoint = ScreenToWindow(screenPoint);
		ViewBase? view = ViewManager?.Root.ViewFromPoint(windowPoint);
		while (view != null)
		{
			if (view.FindMouseController() != null)
			{
				return true;
			}

			view = view.Parent;
		}

		return false;
	}

	#endregion

	#region Implementation
	private void OnGlobalPaletteChanged(object? sender, EventArgs e)
	{
		// We only care if we are using the global palette
		if (PaletteMode == PaletteMode.Global)
		{
			// Update ourself with the new global palette
			_localCustomPalette = null;
			SetPalette(KryptonManager.CurrentGlobalPalette);
			Redirector.Target = _palette;

			// A new palette source means we need to layout and redraw
			OnNeedPaint(LocalCustomPalette!, new NeedLayoutEventArgs(true));

			GlobalPaletteChanged?.Invoke(sender, e);
		}
	}

	private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
	{
		// If a change has occurred that could affect the color table then it needs regenerating
		switch (e.Category)
		{
			case UserPreferenceCategory.Icon:
			case UserPreferenceCategory.Menu:
			case UserPreferenceCategory.Color:
			case UserPreferenceCategory.VisualStyle:
			case UserPreferenceCategory.General:
			case UserPreferenceCategory.Window:
			case UserPreferenceCategory.Desktop:
				PerformNeedPaint(true);
				break;
		}
	}

	private void SetPalette([DisallowNull] PaletteBase palette)
	{
		if (palette != _palette)
		{
			// Unhook from current palette events
			if (_palette != null!)  // Will be null on first set !
			{
				_palette.PalettePaintInternal -= OnNeedPaint;
				_palette.ButtonSpecChanged -= OnButtonSpecChanged;
				_palette.UseThemeFormChromeBorderWidthChanged -= OnUseThemeFormChromeBorderWidthChanged;
				_palette.BasePaletteChanged -= OnBaseChanged;
				_palette.BaseRendererChanged -= OnBaseChanged;
			}

			// Remember the new palette
			_palette = palette;

			// Get the renderer associated with the palette
			Renderer = _palette.GetRenderer();

			// Hook to new palette events
			_palette.PalettePaintInternal += OnNeedPaint;
			_palette.ButtonSpecChanged += OnButtonSpecChanged;
			_palette.UseThemeFormChromeBorderWidthChanged += OnUseThemeFormChromeBorderWidthChanged;
			_palette.BasePaletteChanged += OnBaseChanged;
			_palette.BaseRendererChanged += OnBaseChanged;
			// PaletteImageScaler.ScalePalette(FactorDpiX, FactorDpiY, _palette);
		}
	}

	private void OnBaseChanged(object? sender, EventArgs e) =>
		// Change in base renderer or base palette require we fetch the latest renderer
		Renderer = _palette.GetRenderer();// PaletteImageScaler.ScalePalette(FactorDpiX, FactorDpiY, _palette);

#if !NET462
	private void OnDpiChanged(object? sender, DpiChangedEventArgs e) => UpdateDpiFactors();
#endif

	#region Jump List

	/// <summary>
	/// Updates the jump list using the Windows ICustomDestinationList API.
	/// </summary>
	private void OnJumpListChanged()
	{
		// Only update at runtime, not in designer
		if (CommonHelper.DesignMode() || !IsHandleCreated)
		{
			return;
		}

		try
		{
			// Check if Windows 7+ (ICustomDestinationList requires Windows 7+)
			if (Environment.OSVersion.Version.Major < 6 ||
				(Environment.OSVersion.Version.Major == 6 && Environment.OSVersion.Version.Minor < 1))
			{
				return; // Not supported on Windows Vista or earlier
			}

			// Check if AppId is set
			if (string.IsNullOrEmpty(_jumpListValues.AppId))
			{
				return;
			}

			// Create CustomDestinationList COM object
			var destinationList = (PI.ICustomDestinationList)new PI.CustomDestinationList();
			destinationList.SetAppID(_jumpListValues.AppId);

			// Begin jump list creation
			Guid iidObjectArray = new Guid("92ca9dcd-5622-4bba-a805-5e9f541bd8c9");
			destinationList.BeginList(out uint maxSlots, ref iidObjectArray, out IntPtr removedItems);

			// Add known categories if requested
			if (_jumpListValues.ShowFrequentCategory)
			{
				destinationList.AppendKnownCategory(PI.KNOWNDESTCATEGORY.KDC_FREQUENT);
			}

			if (_jumpListValues.ShowRecentCategory)
			{
				destinationList.AppendKnownCategory(PI.KNOWNDESTCATEGORY.KDC_RECENT);
			}

			// Add custom categories
			foreach (var category in _jumpListValues.Categories)
			{
				if (category.Value.Count > 0)
				{
					var categoryItems = CreateObjectArray(category.Value);
					if (categoryItems != null)
					{
						destinationList.AppendCategory(category.Key, categoryItems);
					}
				}
			}

			// Add user tasks
			if (_jumpListValues.UserTasks.Count > 0)
			{
				var taskItems = CreateObjectArray(_jumpListValues.UserTasks);
				if (taskItems != null)
				{
					destinationList.AddUserTasks(taskItems);
				}
			}

			// Commit the jump list
			destinationList.CommitList();
		}
		catch (System.Runtime.InteropServices.COMException ex) when (ex.HResult == unchecked((int)0x80040154))
		{
			// REGDB_E_CLASSNOTREG: Jump list COM (CustomDestinationList) not available.
			// Common on Server Core, 32/64-bit mismatch, or restricted environments.
		}
		catch (Exception ex)
		{
			// Silently fail if jump list API is not available
			// This can happen on older Windows versions or if COM registration fails
			KryptonExceptionHandler.CaptureException(ex, showStackTrace: SharedStaticConstants.DEFAULT_USE_STACK_TRACE);
		}
	}

	/// <summary>
	/// Creates an IObjectArray from a list of JumpListItem objects.
	/// Per MSDN: IShellLink for jump lists must have SetPath, SetArguments, SetIconLocation,
	/// and display name via PKEY_Title (IPropertyStore).
	/// </summary>
	private PI.IObjectArray? CreateObjectArray(List<JumpListItem> items)
	{
		if (items == null || items.Count == 0)
		{
			return null;
		}

		try
		{
			// Create ObjectCollection (EnumerableObjectCollection)
			var objectCollection = (PI.IObjectCollection)new PI.ObjectCollection();

			// Create shell links for each item
			foreach (var item in items)
			{
				if (string.IsNullOrEmpty(item.Path))
				{
					continue;
				}

				var shellLink = (PI.IShellLinkW)new PI.ShellLink();
				shellLink.SetPath(item.Path);

				// Required: User Tasks must declare an argument list (MSDN). Use space if none.
				shellLink.SetArguments(string.IsNullOrEmpty(item.Arguments) ? " " : item.Arguments);

				if (!string.IsNullOrEmpty(item.WorkingDirectory))
				{
					shellLink.SetWorkingDirectory(item.WorkingDirectory);
				}

				// Description provides tooltip; use Title as fallback
				shellLink.SetDescription(string.IsNullOrEmpty(item.Description) ? item.Title : item.Description);

				// Required: Icon location. Use path as fallback when no icon specified.
				var iconPath = !string.IsNullOrEmpty(item.IconPath) ? item.IconPath : item.Path;
				shellLink.SetIconLocation(iconPath, item.IconIndex);

				// Set display name via PKEY_Title (required for custom jump list display names)
				if (!string.IsNullOrEmpty(item.Title))
				{
					PI.TrySetShellLinkTitle(shellLink, item.Title);
				}

				// Add to collection
				objectCollection.AddObject(shellLink);
			}

			// Return as IObjectArray
			return (PI.IObjectArray)objectCollection;
		}
		catch (Exception ex)
		{
			KryptonExceptionHandler.CaptureException(ex, showStackTrace: SharedStaticConstants.DEFAULT_USE_STACK_TRACE);
			return null;
		}
	}

	#endregion

	#endregion

	private void UpdateDpiFactors()
	{
		// Invalidate the global DPI cache to ensure fresh values are calculated
		KryptonManager.InvalidateDpiCache();

		// Use per-monitor DPI for proper high DPI and touchscreen scaling support
		IntPtr hWnd = IsHandleCreated ? Handle : IntPtr.Zero;

		if (hWnd != IntPtr.Zero)
		{
			try
			{
				// Try to use GetDpiForWindow for per-monitor DPI awareness (Windows 10 version 1607+)
				uint dpi = PI.GetDpiForWindow(hWnd);
				if (dpi > 0)
				{
					FactorDpiX = dpi / 96f;
					FactorDpiY = dpi / 96f;
					return;
				}
			}
			catch
			{
				// GetDpiForWindow may not be available on older Windows versions
			}

			// Fallback to window's Graphics DPI
			try
			{
				using Graphics graphics = Graphics.FromHwnd(hWnd);
				FactorDpiX = graphics.DpiX / 96f;
				FactorDpiY = graphics.DpiY / 96f;
				return;
			}
			catch
			{
				// Continue to primary monitor fallback
			}
		}

		// Fallback
		// Do not use the control dpi, as these values are being used to target the screen
		IntPtr screenDc = PI.GetDC(IntPtr.Zero);
		if (screenDc != IntPtr.Zero)
		{
			FactorDpiX = PI.GetDeviceCaps(screenDc, PI.DeviceCap.LOGPIXELSX) / 96f;
			FactorDpiY = PI.GetDeviceCaps(screenDc, PI.DeviceCap.LOGPIXELSY) / 96f;
			PI.ReleaseDC(IntPtr.Zero, screenDc);
		}
		else
		{
			// Do it the slow "init everything long way"
			using Graphics graphics = Graphics.FromHwnd(IntPtr.Zero);
			FactorDpiX = graphics.DpiX / 96f;
			FactorDpiY = graphics.DpiY / 96f;
		}
		// _palette.HasAlreadyBeenScaled = false;
		// PaletteImageScaler.ScalePalette(FactorDpiX, FactorDpiY, _palette);
	}

	private void InitializeComponent()
	{
		SuspendLayout();
		//
		// VisualForm
		//
		ClientSize = new Size(284, 261);
		Name = "VisualForm";
		ResumeLayout(false);
	}

	/// <summary>
	/// Updates the taskbar overlay icon using the Windows ITaskbarList3 API.
	/// </summary>
	private void UpdateTaskbarOverlayIcon()
	{
		// Only update at runtime, not in designer
		if (CommonHelper.DesignMode() || !IsHandleCreated)
		{
			return;
		}

		try
		{
			// Check if Windows 7+ (ITaskbarList3 requires Windows 7+)
			if (Environment.OSVersion.Version.Major < 6 ||
				(Environment.OSVersion.Version.Major == 6 && Environment.OSVersion.Version.Minor < 1))
			{
				return; // Not supported on Windows Vista or earlier
			}

			// Create TaskbarList COM object
			var taskbarList = (PI.ITaskbarList3)new PI.TaskbarList();
			taskbarList.HrInit();

			// Get icon handle
			IntPtr hIcon = IntPtr.Zero;
			if (_shellValues.OverlayIconValues.Icon != null)
			{
				hIcon = _shellValues.OverlayIconValues.Icon.Handle;
			}

			// Set overlay icon (passing null clears it)
			string description = _shellValues.OverlayIconValues.Description ?? string.Empty;
			taskbarList.SetOverlayIcon(Handle, hIcon, description);
		}
		catch (Exception ex)
		{
			// Silently fail if taskbar API is not available
			// This can happen on older Windows versions or if COM registration fails
			KryptonExceptionHandler.CaptureException(ex, showStackTrace: SharedStaticConstants.DEFAULT_USE_STACK_TRACE);
		}
	}

	/// <summary>
	/// Updates the taskbar thumbnail toolbar buttons using the Windows ITaskbarList3 API.
	/// </summary>
	private void UpdateTaskbarThumbnailButtons()
	{
		if (CommonHelper.DesignMode() || !IsHandleCreated || !ShowInTaskbar || !_taskbarButtonCreated)
		{
			return;
		}

		try
		{
			if (Environment.OSVersion.Version.Major < 6 ||
				(Environment.OSVersion.Version.Major == 6 && Environment.OSVersion.Version.Minor < 1))
			{
				return;
			}

			var buttons = _shellValues.ThumbnailButtonValues.Buttons;
			if (buttons.Count == 0)
			{
				return;
			}

			var arr = new PI.THUMBBUTTON[buttons.Count];
			const int maxTip = 259;
			for (var i = 0; i < buttons.Count; i++)
			{
				var b = buttons[i];
				var tip = (b.Tooltip ?? string.Empty);
				if (tip.Length > maxTip)
				{
					tip = tip.Substring(0, maxTip);
				}

				var flags = b.Hidden
					? PI.THUMBBUTTONFLAGS.THBF_HIDDEN
					: (b.Enabled ? PI.THUMBBUTTONFLAGS.THBF_ENABLED : PI.THUMBBUTTONFLAGS.THBF_DISABLED);

				arr[i] = new PI.THUMBBUTTON
				{
					dwMask = PI.THUMBBUTTONMASK.THB_ICON | PI.THUMBBUTTONMASK.THB_TOOLTIP | PI.THUMBBUTTONMASK.THB_FLAGS,
					iId = b.Id,
					iBitmap = 0,
					hIcon = b.Icon?.Handle ?? IntPtr.Zero,
					szTip = tip,
					dwFlags = flags
				};
			}

			var size = Marshal.SizeOf<PI.THUMBBUTTON>();
			var buf = Marshal.AllocHGlobal(size * arr.Length);
			try
			{
				for (var i = 0; i < arr.Length; i++)
				{
					Marshal.StructureToPtr(arr[i], IntPtr.Add(buf, i * size), false);
				}

				var taskbarList = (PI.ITaskbarList3)new PI.TaskbarList();
				taskbarList.HrInit();

				if (!_thumbButtonsAdded)
				{
					taskbarList.ThumbBarAddButtons(Handle, (uint)arr.Length, buf);
					_thumbButtonsAdded = true;
				}
				else
				{
					taskbarList.ThumbBarUpdateButtons(Handle, (uint)arr.Length, buf);
				}
			}
			finally
			{
				Marshal.FreeHGlobal(buf);
			}
		}
		catch (Exception ex)
		{
			KryptonExceptionHandler.CaptureException(ex, showStackTrace: SharedStaticConstants.DEFAULT_USE_STACK_TRACE);
		}
	}
}
