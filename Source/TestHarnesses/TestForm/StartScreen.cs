#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner(aka Wagnerp) & Simon Coghlan(aka Smurf-IV), tobitege et al. 2024 - 2027. All rights reserved.
 *
 */
#endregion

using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;

using Krypton.Toolkit.Utilities;

using Krypton.Shared;


namespace TestForm;

public partial class StartScreen : KryptonForm
{
	private readonly List<KryptonCommandLinkButton> _buttons;
	private readonly IComparer<KryptonCommandLinkButton> _headingComparer;
	private readonly Timer _filterTimer;
	private readonly int _panelWidth;
	private readonly Size _sizeAtStartup;
	private readonly RegistryAccess _registryAccess;
	private bool _dockTopRight;

	public StartScreen()
	{
		InitializeComponent();

		// Init & basic settings
		_registryAccess  = new RegistryAccess();
		_dockTopRight    = false;
		_buttons         = [];
		_headingComparer = new ButtonHeadingComparer();
		_panelWidth      = tlpMain.Width;
		_filterTimer     = new Timer();
		_sizeAtStartup   = new Size(902, 633);
		
		this.Size        =  _sizeAtStartup;
		this.FormClosing += OnFormClosing;

		btnDockTopRight.Click += OnBtnDockTopRightClick;
		btnRestoreSize.Click  += OnBtnRestoreSizeClick;

		SetupFilterBox();
		SetupExitButton();
		SetupTableLayoutPanel();
		AddButtons();
		SortButtons();
		AddButtonsToTlpMain();
		RestoreSettings();
	}

	/// <summary>
	/// Buttons to be displayed in the list can be added / removed or altered here.
	/// </summary>
	private void AddButtons()
	{
		CreateButton<KryptonSpreadsheetDemo>("4743 Spreadsheet", "Issue #4743: workbook grid, formulas, formatting, sheets, clipboard, sort, filter, undo, fill handle, and print preview. Type in the formula bar or a cell. Function and table names complete as you type, and referenced cells are outlined. Column F shows whole-column SUM, SUMIF, TEXT, union, and an array constant. H2 spills SEQUENCE. I2 is LET, J2 is LAMBDA, and K shows INDIRECT, OFFSET, a Stock table, and FILTER. Drag the fill handle to continue a series. Light and Dark switch the palette.");
		CreateButton<AcrylicMicaCompositionDemo>("4721 Acrylic and Mica", "Issue #4721: window Mica, Mica Alt, Desktop Acrylic, and legacy Acrylic, plus simulated panels, a vertical pane, hover, a transient surface, caption opt-in, and diagnostics. Unsupported materials explain the fallback.");
		CreateButton<FormClientBackColorDemo>("4685 Form Client BackColor", "Issue #4685: UseKryptonColorsOnForm syncs Form/internal-panel BackColor to PanelStyle. Manager.PanelStyle is the default; form PanelStyle Inherit keeps it, or pick a local override. Off uses SystemColors.Control. MDI client uses separate Manager/Form MdiPanelStyle (default PanelAlternate) — open via Borderless Form Demo MDI host. Compare native WinForms inheritance with a Krypton panel.");
		CreateButton<FileOperationProgressDemo>("4672 File operation dialogs", "Issue #4672: Krypton.Dialogs copy, move, rename, recycle, and permanent-delete progress. Name conflict offers Replace, Skip, or Keep both. Large copy stays open for Pause and Cancel. Explorer's own copy window is not used.");
		CreateButton<KryptonSVGPictureBoxDemo>("4657 SVG Picture Box", "Issue #4657: KryptonSVGPictureBox in Krypton.Drawing. Apply markup, load an SVG file, try each SizeMode, resize for DPI rasterization, hover for the tooltip, and send invalid markup.");
		CreateButton<WinFormsDesignerSdkDemo>("593 WinForms Designer SDK", "Issue #593: runtime host for the OOP designer sample controls. Custom designers, smart tags, and Client editors are visible only in Visual Studio when this library is consumed via NuGet (packed nupkg or local feed), not from a ProjectReference IDE build of TestForm.");
		CreateButton<ThemeCatalogDemo>("4230 Theme Catalog / 3870 Theme ListView", "Issue #4230: core vs extra palettes, ShowExtraThemes, extra-only Sparkle, theme browser, and KryptonThemeAvailability export/import. Issue #3870: KryptonThemeListView shows stored or generated theme previews (Large Icons / Tile / Details); hover a row for a live theme preview; custom palettes without a Thumbnail use the Kr tile.");
		CreateButton<ApplicationStringsTest>("Custom Strings", "Issue #3757: store and localise custom strings via KryptonCustomStrings in Krypton.Toolkit.Utilities.");
		CreateButton<TranslationsXmlDemoForm>("Toolkit Translations XML (Import/Export)", "Export/import KryptonManager toolkit strings via ToolkitTranslations.xml (designer/runtime validation). Ribbon instance captions: see Ribbon Translations (#4369).");
		CreateButton<RibbonTranslationsDemo>("Ribbon Translations (#4369)", "Issue #4369: export/import KryptonRibbon captions via RibbonTranslations.xml/JSON, analyze coverage, and Auto Discover RibbonTranslations.de.xml.");
		CreateButton<AboutBoxTest>("AboutBox", "Try this About Box for a change. System Information now opens the Krypton msinfo32-style viewer (#3176).");
		CreateButton<KryptonSystemInformationDemo>("System Information (#3176)", "Krypton msinfo32 drop-in in Krypton.Toolkit.Utilities: category tree, lazy WMI, Find/Copy/Save/Refresh, optional native MSInfo32, RTL, modal vs modeless.");
		CreateButton<AboutBoxTest>("AboutBox (#2222)", "Issue #2222: comprehensive About dialog. Show (this app) uses KryptonAboutBox.Show() from assembly attributes. Show custom exercises images, toolkit page, full build date, RTL, and File Information grids.");
		CreateButton<AccessibilityTest>("Accessibility Test (UIA Providers)", "Comprehensive demo and test for UIA Provider implementation (Issue #762). Tests all 10 controls with accessibility support, organized by category with detailed results.");
		CreateButton<ButtonBadgeTest>("Badge Test", "Comprehensive badge functionality demonstration for KryptonButton and KryptonCheckButton.");
		CreateButton<ButtonTextTrackingExample>("Button Text Tracking", "Demonstrates alternate text color for tracking (hover) state on KryptonButton, KryptonCheckButton, KryptonColorButton and other controls (Issue #1326). Improves readability in dark themes.");
		CreateButton<TextListItemExample>("Text List Item", "Demonstrates independent list and tree item text color via SchemeBaseColors.TextListItem (Issue #880). TextLabelControl, TextListItem, and TextButtonNormal each drive labels, tree/list controls, and buttons separately. Contrast preset, per-slot color pickers, live scheme readout, and theme switching.");
		CreateButton<SchemeStripTextDemo>("1100 Scheme Strip Text", "Issue #1100: MenuStrip, ToolStrip, StatusStrip, and context/menu-item text are independent SchemeBaseColors slots. Contrast demo plus per-slot pickers; Krypton and native strips share the ColorTable. Empty ToolStripText keeps the historic alias only when it contrasts with the strip (#4373).");
		CreateButton<Bug4373ToolStripTextContrastDemo>("Bug 4373 ToolStrip Text Contrast", "Issue #4373: ToolStrip labels stay readable on Office White, Office 2007 Black, and Visual Studio 2010 variations. Cycle themes or jump to a previously unreadable one; Krypton and native strips share the ColorTable.");
		CreateButton<ButtonsTest>("Buttons Test", "All the buttons you want to test. ElevatedClick (#4648) overlays the UAC shield on a content image; try to hide it and read the click log.");
		CreateButton<KryptonSplitButtonDemo>("Krypton SplitButton (#4366)", "Issue #4366: dedicated KryptonSplitButton. Body click fires Click; chevron fires DropDown. Compare with KryptonButton, KryptonButton + ShowSplitOption, and KryptonDropButton (Splitter off). Alt+S on &Save must Click. Switch the theme to check chevron contrast.");
		CreateButton<LimeGreenButtonThemeDemo>("Lime Green Theme", "Builtin Lime Green PaletteMode themes (Office 2007 / 2010 / Microsoft 365, light + dark), available in theme selectors like any other builtin theme. Demo: family switch, apply/reset/export.");
		CreateButton<VisualStudioThemesDemo>("1083 Visual Studio Themes", "Issue #1083: Visual Studio 2010–2026 built-in themes. 2012–2022 Dark/Light/Blue; 2026 Fluent Dark/Light from MS theme color tokens; VS2010 Office renderer variations.");
		CreateButton<WindowsXPThemesDemo>("Windows XP Themes", "Extra Windows XP visual styles: Luna Blue/Olive/Silver, Royale, Royale Noir, Zune, and Embedded. Switch themes and check buttons, inputs, group box, horizontal and vertical progress bars, menu strip, form chrome, and the XP scrollbar samples.");
		CreateButton<WindowsXPScrollBarDemo>("Windows XP ScrollBars (#4982)", "Issue #4982: XP themes paint KryptonHScrollBar/KryptonVScrollBar from msstyles sprites. Switch all seven XP themes plus Microsoft 365, disable bars, force native hosted bars, compare min/max thumbs, and check caption buttons, the help button, checkboxes, and radio buttons.");
		CreateButton<CustomRendererDemo>("Custom renderer", "KryptonCustomPaletteBase.BaseRenderer replaces the palette renderer. Luna Blue stays the base palette. Use Luna renderer keeps the Luna sprites and progress chunks. Use stripe renderer paints the sample button with orange bands and returns the progress bar to the standard bar.");
		CreateButton<CustomThemeGeneratorDemo>("4234 Custom Theme Generator", "Issue #4234: generate a custom theme from a few colours (hex, RGB, or a screen dropper). Switch the picker flyout between Classic (PowerToys) and Krypton chrome. Apply, register, export .kthemex/XML, and open the Utilities builder.");
		CreateButton<KryptonColorPickerDemo>("KryptonColorPicker", "Toolbox/tray component for the PowerToys-style screen colour picker. Set flyout, magnifier, zoom, and formats, then ShowDialog. Side-by-side with native ColorDialog (palette dialog, not a screen dropper).");
		CreateButton<LimeGreenButtonThemeDemo>("Lime Green Theme", "Builtin Lime Green PaletteMode themes (Office 2007 / 2010 / Microsoft 365 / Material light+dark, including Material Ripple), available in theme selectors. Demo: family switch, apply/reset/export.");
		CreateButton<Issue1551ThemeDemo>("1551 Materialize Themes", "Issue #1551: Materialize Blue, Materialize Light Blue, and Silver Dark Alternate as builtin PaletteMode themes on Office 2007 / 2010 / 2013, Microsoft 365, and Material (+ Ripple). Switch variants and compare chrome.");
		CreateButton<Office2013GrayThemesDemo>("942 / 4252 Grey Themes", "Issues #942 and #4252: Light Grey and Dark Grey chrome for Office 2007, 2010, 2013, Microsoft 365, and Material. Switch themes and check title bar, ribbon tab row, headers, status strip, and light client area. Open the nested context menu on Light Gray Office 2007/2010/Microsoft 365 — File must show a submenu arrow without throwing.");
		CreateButton<BlinkingStatusStripLabelDemo>("Blinking Status Strip Label", "KryptonBlinkingToolStripStatusLabel in Krypton.Toolkit.Utilities: Hard/Soft/Visibility blink modes, timing, colours, PauseOnMouseOver, and side-by-side comparison with a normal ToolStripStatusLabel.");
		CreateButton<ToolStripHostsDemo>("ToolStrip Hosts", "Krypton.Toolkit.Utilities hosts: KryptonBasicToolStrip, KryptonEnhancedToolStrip (ClickThrough), and KryptonProgressStatusStrip (UseAsProgressBar), side-by-side with native ToolStrip/StatusStrip.");
		CreateButton<ToolStripHostedItemsDemo>("ToolStrip Hosted Items", "Hosted editors: KryptonToolStripTextBox, BrowseBox (open/save/folder/reset), DateTimePicker, NumericUpDown, ColourButton, TrackBar, and ThemeToolStripComboBox with live value readout.");
		CreateButton<ToolStripMenuExtrasDemo>("ToolStrip Menu Extras", "Menu extras: radio/checkbox EnhancedToolStripMenuItem, EnhancedSeparator, Marquee, ExpandingMenuItem, UAC shield (elevation off), ClearClipboard, and LoadingCircle on a MenuStrip/ContextMenuStrip.");
		CreateButton<ToolStripSliderDemo>("ToolStrip Slider", "KryptonSlider on a ToolStrip plus standalone KryptonToolbarSlider (plus/minus KryptonSliderButton chrome). Adjust Value, Range, Steps, FireInterval, and SingleClick.");
		CreateButton<ToolStripProgressLoadingDemo>("ToolStrip Progress && Loading", "EnhancedToolStripProgressBar, ProgressBarWithValueText, LoadingCircle presets, LoadingCircleToolStripMenuItem, and ProgressStatusStrip with animate-to-100. Standalone circle Color.Empty follows the palette.");
		CreateButton<LoadingCircleDemo>("Loading Circle Spinner", "KryptonLoadingCircle in Krypton.Toolkit.Utilities as a form Toolbox spinner: palette-resolved spokes when Color is Empty, theme switching, Active/Enabled, MacOSX/Firefox/IE7 presets, and explicit colour override.");
		CreateButton<TimelineDemo>("4218 Timeline", "Issue #4218: KryptonTimeline step list (horizontal or vertical; alternate, compact, or snap icon) and KryptonDateTimeline (task bars, milestone diamonds, today line). Click to select. Ctrl+wheel zooms the date chart around the cursor; drag empty space to pan. Switch the theme to check palette colours.");
		CreateButton<Bug4746DateTimelineCollectionEditorDemo>("Bug 4746 Date timeline item editor", "Issue #4746: the date-timeline Items editor uses the Krypton collection dialog (themed list, property grid, and buttons) instead of the stock Windows Forms collection editor. Open the editor, confirm the sample item Design review, and confirm there is no taskbar button.");
		CreateButton<ApplicationUpdaterDemo>("Application Updater (#4669)", "Issue #4669: KryptonApplicationUpdater in Krypton.Toolkit.Utilities. Local manifest 1.5.0 and 9.9.9 versus current 1.0.0. The prompt shows the newest version. Release notes opens its own window, and Update now installs 9.9.9. Remind later asks for a date up to the manifest maximumPostponeDays, or skips this version. Critical hides postpone unless allowPostpone is true, and hides skip unless allowSkip is true. allowResume and allowRetry can hide Resume and Restart. Try severity, Notify versus Automatic, Check now versus Scheduled check, a .cmd installer, and a zip extracted into a temp folder. Check Transfer speed graph on 9.9.9 for KryptonTransferProgressPanel (graph + circular percent). GitHub check uses the owner and repository boxes, then returns to the local manifest.");
		CreateButton<TransferProgressPanelDemo>("Transfer Progress Panel", "Toolbox KryptonTransferProgressPanel: SideBySide or DualSeries (KryptonTransferDualGraph). Start / Pause / Resume / Clear / Cancel / Error / Clear error; toggle Show progress, sample mode, and chart layout; Unknown total uses Auto→bytes. Pause, Cancel, and Error paint the matching theme slots. Switch Theme, including Microsoft 365 Black and Black Dark Mode, and confirm Black graphs use a black plot, cyan speed series, original dark-gray grid and border, and white label. Crest colours inherit from TransferSpeedGraphCrest / TransferProgressGraphCrest."); CreateButton<ToolStripLabelsDemo>("ToolStrip Labels Extended", "KryptonToolStripLabelExtended safe alert/gradient/blink properties vs a normal ToolStripStatusLabel. Prefer KryptonBlinkingToolStripStatusLabel for production blink (see Blinking Status Strip Label demo).");
		CreateButton<ToolStripMRUDemo>("ToolStrip MRU", "Most-recently-used files: KryptonMRUMenuItem, KryptonMRUOpenFileMenuItem, MostRecentlyUsedFileManager (registry). Save/SaveAs items shown as stubs until OnClick is implemented.");
		CreateButton<CheckBoxExtendedDemo>("CheckBox Extended", "Issue #3833: KryptonCheckBoxExtended in Krypton.Toolkit.Utilities for word-wrapped check box text and optional subtext. Compare with standard KryptonCheckBox at the same width.");
		CreateButton<KryptonTagInputDemo>("Tag Input (#3927)", "Issue #3927: KryptonTagInput wrap chips with Enter/comma commit, Backspace remove, suggestions, category colours, duplicates/max, read-only, and theme switching.");
		CreateButton<TextBoxInputModeDemo>("TextBox InputMode (#4417)", "Issue #4417: KryptonTextBox.InputMode filters typing and paste (Any / Digits / Letters / Alphanumeric). Compare with native TextBox; try Paste sample on the live mode box.");
		CreateButton<KryptonTagInputControlDemo>("Tag Input Control (Utilities)", "KryptonTagInputControl in Krypton.Toolkit.Utilities: same wrap/commit behaviour as KryptonTagInput, using KryptonPanel chrome and header-style chips.");
		CreateButton<KryptonSearchBoxPerformanceDemo>("SearchBox Performance (#4580)", "Issue #4580: KryptonSearchBox with 5,000 suggestions. Type quickly, use Up/Down/Enter or click a suggestion; adjust SuggestionUpdateDelay (0 = immediate). Typing, dropdown, and selection should stay responsive.");
		CreateButton<KryptonColorButtonDemo>("KryptonColorButton Custom Colours", "Comprehensive demo of KryptonColorButton custom colours (Issue #776): CustomColors, MaxCustomColors, and visibility. Only 10 colours, or custom + theme + standard, or cap display count.");
		CreateButton<KryptonComboBoxUserControlDemo>("KryptonComboBoxUserControl", "Demo for Issue #3443: a ComboBox-style control whose drop-down hosts any UserControl. Shows tree-picker, grid-picker and a plain (non-contract) UserControl scenario.");
		CreateButton<KryptonTreeComboBoxDemo>("KryptonTreeComboBox", "Demo for Issue #3444: ComboBox-style control with a grouped tree drop-down (leaf/full path, breadcrumb, and parent-node selection).");
		CreateButton<KryptonCheckedListComboBoxDemo>("KryptonCheckedListComboBox", "Multi-select combo (#3445) with KryptonCheckedListBox drop-down: items + DataSource/DisplayMember/ValueMember demo and live summary.");
		CreateButton<KryptonMultiColumnComboBoxDemo>("KryptonMultiColumnComboBox", "Issue #4237: ComboBox-style control with a multi-column KryptonDataGridView drop-down. Explicit columns, auto-generated DataTable columns, filter-as-you-type, and closed-editor chrome next to KryptonComboBox. Extra ButtonSpec clears the first combo.");
		CreateButton<BorderlessFormDemo>("Borderless Form Demo", "Demo for Issue #2922: Borderless KryptonForm without system title bar or MDI client border flicker on startup (top-level and MDI child with Dock.Fill). Form should appear directly in borderless state; MdiChildActivate must still fire. Also #4685 MdiPanelStyle on the MDI host (Manager/Form, default PanelAlternate).");
		CreateButton<Bug1103GdiTextPerfDemo>("Bug 1103 Native GDI Text", "Issue #1103: benchmark Graphics.DrawString vs TextRenderer vs P/Invoke DrawText/ExtTextOut (cached HFONT), visual parity panel, and toggle AccurateText.PreferNativeGdiText on live Krypton button/label. Requires SetCompatibleTextRenderingDefault(false).");
		CreateButton<Bug2914Test>("Bug 2914 Test", "Tests the fix for 2914.");
		CreateButton<Bug2984SeparatorTest>("Bug 2984 Separator Test", "Demo for Issue #2984: NullReferenceException in ViewDrawSeparator.RenderBefore. Exercises KryptonNavigator (Outlook), KryptonSplitContainer, and KryptonSeparator. Swap themes to verify no crash.");
		CreateButton<Bug3025KryptonLabelAutoSizeDemo>("Bug 3025 KryptonLabel AutoSize Demo", "Demo for Issue #3025: KryptonLabel with AutoSize now resizes to fit text when placed in the Designer (click-drag). Shows AutoSize on/off, LabelStyles, short/long text, and text + image.");
		CreateButton<Feature882NavigatorTaskbarThumbnailsDemo>("Feature 882 Navigator Taskbar Thumbnails", "Issue #882/#4129: KryptonNavigatorTaskbarThumbnails — per-page taskbar thumbnails; enable Tab group composites for Explorer-like Group | … entries.");
		CreateButton<Feature4129SnapGroupsDemo>("Feature 4129 Snap Groups", "Issue #4129: Windows 11 Snap Group eligibility — open an unowned peer KryptonForm, snap both, hover taskbar; optional docking floats on the taskbar.");
		CreateButton<SnapLayoutOverlayDemo>("4579 Snap Layout Overlay", "Issue #4579: KryptonManager.SnapLayoutValues.Mode, also Snap layout on a KryptonManager, chooses the Windows menu (System, the default) or the palette menu (Toolkit) for every form that inherits. This form's SnapLayouts can override that. None is maximize only. Switch the theme and confirm the Toolkit menu follows it. Add 70/30 layout appends a custom card; clear it to leave the builtin cards. Include builtin layouts can hide those cards so only custom ones remain. Show shadow, offset, blur, strength, and colour change the menu drop shadow. Open peer form, snap both into a two-zone card (Assist), then restore the Group from the menu. Remember groups / Show Assist turn those off.");
		CreateButton<Feature4193DateTimePickerCalendarViewDemo>("Feature 4193 Month/Year Calendar", "Issue #4193: KryptonDateTimePicker and KryptonMonthCalendar CalendarView (Days / Months / Years). Compare native DateTimePicker caption-only vs themed month/year drop-down; click the header to drill up.");
		CreateButton<DateTimePickerShowTimeDemo>("4724 Date and time", "Issue #4724: ShowTime is off by default. Turn it on to append a culture-aware time to the date and edit that time under the calendar. The date and time are one Value. Compare with the native picker, spin buttons, a nullable check box, and a same-day min/max.");
		CreateButton<Feature3784PulsingTextBoxBorderDemo>("Feature 3784 / 4248 Glowing Borders", "Comprehensive demo for issues #3784 and #4248: glowing border on all supported input controls, KryptonManager.PulsingBorderValues global inherit, cue shimmer, live settings panel, and KryptonForm chrome glow.");
		CreateButton<Feature3847ListViewVirtualModeDemo>("Feature 3847 ListView Virtual Mode", "Issue #3847: KryptonListView VirtualMode, VirtualListSize, RetrieveVirtualItem, CacheVirtualItems, and SearchForVirtualItem. Side-by-side with native ListView: 10k rows, filter, find, grow/shrink, theme switch. Confirm Krypton headers and overlay scrolling.");
		CreateButton<Feature3851RenderingDpiDemo>("Feature 3851 / 4253 / 4254 Rendering & DPI", "Issues #3851, #4253 and #4254: ribbon QAT overflow chevrons (per-theme metrics) and extra-button size/padding across themes and DPI. Compare Office 2007 vs 2010/OSX/macOS, toggle QAT Above/Below, note the DPI/scale readout, and toggle MultilineStringEditor. Issue #4406: the editor button opens the themed Text Editor; OK writes the full text back and Cancel leaves it.");
		CreateButton<Bug4336ListViewStateTrackingDemo>("Bug 4336 ListView StateTracking", "Issue #4336: KryptonListView hover uses StateTracking / StateCheckedTracking instead of Win32 hot-track, and ShowItemToolTips uses KryptonToolTip. Side-by-side with native ListView: hover, select, item tips, Orange StateTracking override, CheckBoxes, Details/List/SmallIcon, theme switch.");
		CreateButton<Bug3342KryptonTextBoxResizeFlickerDemo>("Bug 3342 Multiline TextBox Flicker", "Demo for issue #3342: multiline KryptonTextBox text flicker while resizing. Includes manual resize steps and an automated stress-resize toggle.");
		CreateButton<Bug3786ControlBoxOrderDemo>("Bug 3786 Control Box Order", "Issue #3786: comprehensive demo for KryptonForm control box order (LTR/RTL), macOS traffic lights (red-yellow-green), RTL left-side placement, FormTrafficLightEdge, and live PASS/FAIL diagnostics.");
		CreateButton<Bug2475KryptonFormHelpButtonDemo>("Bug 2475 Form Help Button", "Issue #2475: KryptonForm HelpButton shows a themed ? in the title bar. Toggle HelpButton/min/max, click ? to fire HelpRequested, open a sample child form.");
		CreateButton<Bug4086AdministratorSuffixDemo>("Bug 4086 Administrator Suffix", "Issue #4086: elevated KryptonForm title must not show bare () when ShowAdministratorSuffix is false or Administrator is empty; toggle suffix and clear/localise the string.");
		CreateButton<Bug4132FormBorderClippingDemo>("Bug 4132 Form Border Clipping", "Issue #4132: the right and bottom KryptonForm borders were clipped by the window region, which also cut the flush Close button edge. Open the samples, switch themes, hover Close, and confirm every edge reports PASS.");
		CreateButton<Bug4255VisualFormStateTransitionDemo>("Bug 4255 Form max/min black frame", "Issue #4255: maximize, minimize, and restore from the caption or taskbar must not flash a black frame. Nested docking content should not be laid out at 0 px on minimize. Border-drag resize must stay live.");
		CreateButton<Bug4584KryptonFormShowDialogFlickerDemo>("Bug 4584 ShowDialog title-bar flicker", "Issue #4584: bordered KryptonForm ShowDialog must not flash the Windows 11 system title bar before Krypton chrome. Open Sizable and FixedDialog samples repeatedly; switch themes and confirm no system-caption glimpse.");
		CreateButton<Bug4147ButtonSpaceKeyDemo>("Bug 4147 Button Space Key", "Issue #4147: Space must activate a focused KryptonButton when the mouse is not over it. Tab to each button with the mouse away, press Space, then repeat with hover; click counts should increase.");
		CreateButton<Bug4326TreeViewMultiSelectDemo>("Bug 4326 TreeView MultiSelect", "Issue #4326: a freshly constructed KryptonTreeView must allow MultiSelect=false in the property grid, including when CheckBoxes is true.");
		CreateButton<Bug4547CollectionEditorTaskbarDemo>("Bug 4547 Collection editor taskbar", "Issue #4547: Krypton collection editors must not appear on the taskbar. Open the ButtonSpec collection editor and confirm there is no taskbar button. The status line must report ShowInTaskbar = False.");
		CreateButton<Bug638ImageMarginDemo>("Bug 638 ImageMargin gradients", "Issue #638: ToolMenuStatus ImageMargin Begin/Middle/End must paint the drop-down icon column on Office, Sparkle, Visual Studio, Microsoft 365, and Material themes — not only System and Professional. Apply a three-colour gradient, open File, then Reset.");
		CreateButton<Bug1870CustomPaletteBaseDemo>("Bug 1870 Custom palette base", "Issue #1870: KryptonCustomPaletteBase.BasePaletteMode must inherit that theme (Office 2010 Silver, etc.) including ColorTable. Property grid ColorTable, header, menu, and status strip should change with the combo; Override status strip then Reset override.");
		CreateButton<PaletteBinaryDemo>("2117 Palette .kthemex save/load", "Issue #2117: export/import custom palettes as .kthemex (KryptonPalette XML). Loading a legacy .xml file warns and offers to upgrade to .kthemex before applying (localisable via MiscellaneousThemeStrings). Populate from a Krypton.Themes extra palette, re-import, and apply via KryptonManager. Upgrade .xml to .kthemex uses KryptonCustomPaletteBase.UpgradeXmlToKthemex. Upgrade folder .xml to .kthemex uses UpgradeXmlToKthemexFromDirectory. Convert XML to .kthemex uses ConvertFile. Export .ktheme collection stores several named themes. Collection folder to .ktheme stores a directory tree. Edit .ktheme collection opens KryptonPaletteCollectionEditor (Utilities) to add .kthemex files and remove named themes. KryptonPaletteFileListBox / ComboBox / TreeView (Utilities) list those files from the last export folder. File dialogs default to *.kthemex; optional native *.ktheme is listed; *.xml remains available until V120 LTS. Issue #4719: the status line shows KryptonPaletteFile.ContainerVersion. Export a .ktheme, then Upgrade .ktheme container — a file already at that version is left unchanged. Collection folder to .ktheme writes a version 2 archive of the original palette files. Extract .ktheme to folder copies those files back. For a dedicated editor use Demos Krypton Palette Author (Krypton Explorer).");
		CreateButton<PaletteCollectionEditorDemo>("2117 Palette collection editor", "Issue #2117: KryptonPaletteCollectionEditor in Krypton.Toolkit.Utilities adds .kthemex files to a .ktheme collection and removes named themes (AddToCollection / RemoveFromCollection). Create a sample collection, Add Collection - Violet.kthemex, Remove it, and confirm the last theme cannot be removed.");
		CreateButton<ThemeCollectionEditorDemo>("Theme collection editor", "KryptonThemeCollectionEditor in Krypton.Toolkit.Utilities manages a .ktheme collection. Open sample archive creates a version 2 archive. Double-click the Office folder to open it, then double-click .. to go back. Add, remove, rename, extract, change the view, drop files in, drag rows to reorder, or drag a row out. Hold Shift while dragging out to also remove it. Add and drop inside a folder store the file there.");
		CreateButton<KryptonSpellCheckerDemo>("Spell checker (#4750)", "Issue #4750: KryptonSpellChecker in Krypton.Toolkit.Utilities. Continuous, on-demand, and validation can each be turned off. Pick an installed proofing language, zu-ZA when that pack is missing, or not-a-culture. Right-click a wavy word for suggestions. Personal and custom words apply only to the selected language. Grammar stays unavailable until an endpoint is set. The plain TextBox uses a custom adapter.");
		CreateButton<Bug3367KryptonTextBoxButtonSpecHoverDemo>("Bug 3367 TextBox ButtonSpec Hover", "Demo for issue #3367: ButtonSpec hover flicker on KryptonTextBox/KryptonMaskedTextBox, including ImageStates.ImageNormal without the Image property.");
		CreateButton<Bug4432ButtonSpecFillHeightDemo>("Bug 4432 ButtonSpec FillHeight", "Issue #4432: ButtonSpec.FillHeight stretches specs to full host height; ButtonSpecEdgeArrange.StackAlongEdge stacks same-edge specs vertically. Toggle FillHeight / StackAlongEdge and resize tall TextBox/ComboBox/DTP/MaskedTextBox.");
		CreateButton<Bug4837ButtonSpecRoundingTextDemo>("Bug 4837 ButtonSpec rounding text", "Issue #4837: a Custom1 ButtonSpec shows the full label FeedBack Import at rounding 0 and at rounding 15. Rounding must not ellipsize the text.");
		CreateButton<Bug4413DisabledCaptionGlyphDemo>("Bug 4413 Disabled caption glyph", "Issue #4413: disabled min/max/close glyphs on Office 2010, Office 2013, and Microsoft 365. Disabled Close text matches the swatch (205 gray, 2010 Black / 2013 Dark Gray 196, Microsoft 365 Black ghost white). Close fill stays empty.");
		CreateButton<Bug4591Test>("Bug 4591 PropertyGrid Events button", "Issue #4591: KryptonPropertyGrid toolbar shows the Events (lightning bolt) button when a control is selected. Clear selection to hide via auto-sync; toggle the checkbox to exercise SetEventsButtonVisible.");
		CreateButton<Bug5022DesignerDropdownDemo>("Bug 5022 Designer palette drop-downs", "Issue #5022: PaletteMode and colour drop-downs must open without freezing Visual Studio. Select KryptonManager, KryptonButton, KryptonColorButton, or KryptonCustomPaletteBase, then open GlobalPaletteMode, PaletteMode, BasePaletteMode, SelectedColor, and StateCommon colours. Extra themes must still appear. Enumerate palettes reports converter timing.");
		CreateButton<Bug3382CueHintLinesDemo>("Bug 3382 CueHint line artifacts", "Demo for issue #3382: KryptonTextBox CueHint with TextH Near and mixed cue/content fonts - verify no stray top/left lines; cue remains vertically centered.");
		CreateButton<Bug3383KryptonButtonStateTrackingRoundingDemo>("Bug 3383 KryptonButton hover rounding vs OverrideFocus", "Demo for issue #3383: large StateCommon rounding with different StateTracking rounding and OverrideFocus rounding - Tab to focus, then hover (left repro vs right matched control). Corner fill and stroke should align after the palette merge fix.");
		CreateButton<Bug3382CueHintLinesDemo>("Bug 3382 CueHint line artifacts", "Demo for issue #3382: KryptonTextBox CueHint with TextH Near and mixed cue/content fonts — verify no stray top/left lines; cue remains vertically centered.");
		CreateButton<Bug3383KryptonButtonStateTrackingRoundingDemo>("Bug 3383 KryptonButton hover rounding vs OverrideFocus", "Demo for issue #3383: large StateCommon rounding with different StateTracking rounding and OverrideFocus rounding — Tab to focus, then hover (left repro vs right matched control). Corner fill and stroke should align after the palette merge fix.");
		CreateButton<Issue797IndividualCornerRoundingDemo>("Issue 797 Individual corner rounding", "Demo for issue #797: per-corner border rounding via StateNormal.Border.RoundingTopLeft/TopRight/BottomLeft/BottomRight. Left: TL/TR/BL=5, BR=0; right: uniform rounding.");
		CreateButton<Bug3451KryptonHeaderGroupPanelDemo>("Bug 3451 HeaderGroup panel parenting", "Demo for issue #3451: add child controls to KryptonHeaderGroup, KryptonGroup, and KryptonGroupBox via the internal Panel at design time. Open in the WinForms Designer and drag controls into each content area; verify no ReadOnly controls collection error.");
		CreateButton<Bug3661KryptonContextMenuOverflowDemo>("Bug 3661 Context Menu Overflow", "Issue #3661: KryptonContextMenu with more items than fit on screen shows Scroll Up/Scroll Down rows, mouse-wheel scrolling, and keyboard navigation past visible items. Long list, mixed content, programmatic placement, and keyboard-open scenarios.");
		CreateButton<KryptonContextMenuSharedCommandDemo>("Issue 3891 Shared Context Menu Command", "Issue #3891: multiple KryptonContextMenu items share one KryptonCommand. Each item sets CommandParameter; the shared Execute handler inspects sender and KryptonCommandExecuteEventArgs.Parameter.");
		CreateButton<Bug3381KryptonButtonRoundedTextCenteringDemo>("Bug 3381 KryptonButton Rounded Text Centering", "Demo for issue #3381: vertical and horizontal text centering inside heavily rounded KryptonButton (wide pill, Cyrillic, font metrics). Includes side-by-side stress, tall narrow capsule, low-rounding baseline, and live rounding / TextV / font / height controls. Issue #4767: Hours and Work / Forms stay vertically centered at rounding 0, 10, and 15.");
		CreateButton<Bug3850TooltipHotSpotDemo>("Bug 3850 Tooltip HotSpot", "Issue #3850: tooltip placement respects cursor hotspot and full cursor bounds. Try Mouse, RelativePoint, Center, legacy cursor placement, and different cursors.");
		CreateButton<KryptonToolTipTest>("KryptonToolTip", "Component wrapper (#3380 / #4192): SuperTips, hosted controls, hyperlinks, HTML fragments, LinkClicked.");
		CreateButton<Bug3283ThemeComboBoxProgrammaticTest>("Bug 3283 ThemeComboBox programmatic", "Issue #3283: KryptonThemeComboBox must apply the global palette when SelectedIndex is set in code. Buttons cycle or jump the index; status lines show selection vs KryptonManager.CurrentGlobalPaletteMode. Optional: add a fresh combo with index set before its handle exists.");
		CreateButton<Bug2935MdiMultiMonitorDemo>("Bug 2935 MDI multi-monitor", "Demo for issue #2935: maximized MDI child form border drawn on the correct monitor. Move the MDI parent to a second monitor, open and maximize a child; the border should stay on the same monitor.");
		CreateButton<Bug3013TestForm>("Bug 3013 Test", "Tests the fix for 3013.");
		CreateButton<BugReportingDialogTest>("BugReportingTool", "Easily report bugs with this tool. Exception emails include type and message only (no stack traces or SMTP password).");
		CreateButton<CodeEditorTest>("Code Editor", "Native code editor with syntax highlighting, line numbering, code folding, and auto-completion.");
		CreateButton<CountdownButtonTest>("Countdown Button", "Comprehensive demonstration of KryptonCountdownButton features with customizable duration, format, and enable-at-zero options.");
		CreateButton<KryptonEnumButtonDemo>("Enum Button", "Issue #3838: KryptonEnumButton cycles through the values of an enum on click, showing DescriptionAttribute text or field names. Demonstrates wrap-around, reverse on right-click, programmatic cycling, and value-changed events.");
		CreateButton<KryptonEnumCommandLinkButtonDemo>("Enum Command Link Button", "Issue #3838: KryptonEnumCommandLinkButton cycles enum values as command links (heading + description). Demonstrates attribute-driven vs provider-driven text, per-value icons, wrap/clamp, humanize, sort order, excluded values, keyboard/wheel cycling, a cancelable veto, data binding, and a synced radio-button group.");
		CreateButton<CommandLinkButtons>("CommandLink Buttons", "Issue #4264: each KryptonCommandLinkButton should show the default arrow image (embedded fallback on Windows 7). Compare with the alternate native-style button.");
		CreateButton<KryptonCommandButtonSpecDemo>("KryptonCommand ButtonSpec", "Issue #1133: KryptonCommand.CommandType drives integrated toolbar and help ButtonSpecs with palette-aware images. Click toolbar and help buttons; change theme to verify refresh.");
		CreateButton<ControlStylesForm>("Control Styles", string.Empty);
		CreateButton<KryptonDateTimePickerMonthCalendarDemo>("DateTimePicker Month Calendar Background", "Comprehensive demo of KryptonDateTimePicker month calendar custom background (Issue #1827): CalendarBackColor, theme default, presets (dark/light), and pick-a-color to style the drop-down calendar.");
		CreateButton<DateTimeExample>("DateTime Example", string.Empty);
		CreateButton<DockingConfigSaveLoadTest>("Docking Config Save/Load Test", "Test SaveConfigToArray and LoadConfigFromArray");
		CreateButton<DockingRedockDemo>("Docking Redock Demo", "Demo for Issue #2933: undock (Float) then redock; no floating window left behind.");
		CreateButton<Bug3858DockingDragHeuristicsDemo>("Bug 3858 Docking Drag Heuristics", "Issue #3858: drag-target priority with nested workspace cells, auto-hide strips, Escape cancel, and Rounded/Square/Block feedback modes. Outer edge diamonds should win over nested cell targets when both compete.");
		CreateButton<FoldableDialogDemo>("Foldable Dialog", "Demo for Issue #3840: KryptonFoldableDialog, a message-box style dialog with a collapsible (foldable) details region modelled on the Visual Studio Just-In-Time debugger dialog. Configure caption, heading, message, details, icon, buttons, default button, and initial expanded state, or try the JIT-style preset.");
		CreateButton<MessageBoxExtendedFoldableDemo>("Message Box Extended - Foldable Footer", "Demo for the optional expandable (foldable) footer of KryptonMessageBoxExtended: a collapsible details region (Text, CheckBox, or RichTextBox) with a Show/Hide details toggle that matches the KryptonFoldableDialog expander. Configure message, caption, icon, buttons, footer content type, RichTextBox height, and initial expanded state, or try the JIT-style preset.");
		CreateButton<FontAwesomeTest>("Font Awesome Test", string.Empty);
		CreateButton<FloatingWindowTest>("Floating Window Test", "Comprehensive test for floating window bug fix (Issue #2721)");
		CreateButton<FloatingToolbarsDemo>("Floating Toolbars Demo", "Comprehensive demonstration of KryptonFloatingToolbars features including drag-and-drop floating/docking, programmatic control, animation, window styles, docking preview indicators, custom themes, state persistence, and multi-monitor support.");
		CreateButton<FlowLayoutPanelTest>("FlowLayoutPanel", "Test KryptonFlowLayoutPanel with dynamic control layout and flow directions.");
		CreateButton<FileSystemWatcherTest>("FileSystemWatcher", "Monitor file system changes with Krypton integration.");
		CreateButton<ErrorProviderTest>("ErrorProvider", string.Empty);
		CreateButton<FileCheckSumDemo>("File checksum (Compute && Verify)", "Compute or verify file hashes (MD5, SHA-1, SHA-256, SHA-384, SHA-512, RIPEMD-160) using the Krypton checksum dialogs.");
		CreateButton<FormBorderTest>("FormBorder Test", string.Empty);
		CreateButton<HeaderExamples>("Header Examples", string.Empty);
		CreateButton<HelpProviderTest>("HelpProvider", "Test KryptonHelpProvider functionality");
		CreateButton<MenuToolBarStatusStripTest>("Menu/Tool/Status Strips (#1110 / #1297)", "KryptonMenuStrip and KryptonToolStrip on the form, native MenuStrip/ToolStrip in the panel. Tools menu: change BaseFont size, family, and bold; both families should follow. Menu text stays Regular when BaseFont is bold. Right-click the panel for context menu check.");
		CreateButton<KryptonMenuBarDemo>("KryptonMenuBar (#4242)", "Native KryptonMenuBar (not ToolStrip) vs KryptonMenuStrip vs MenuStrip. Assigned to KryptonForm.MenuBar. Try Alt/F10, mnemonics, hover-switch, Ctrl+N, Insert Standard Items, and theme changes. Column and Row Styles opens the themed editor on this form's table; OK applies, Cancel restores.");
		CreateButton<KryptonMenuAndToolStripExampleForm>("Krypton MenuStrip + ToolStrip Container", "Standard File/Edit/Tools/Help KryptonMenuStrip with KryptonToolStrip inside KryptonToolStripContainer. Designer-style Insert Standard Items layout.");
		CreateButton<NotifyIconTest>("NotifyIcon", "Comprehensive demonstration of KryptonNotifyIcon with all events, balloon tips, and context menu support.");
		CreateButton<OAuth2Demo>("OAuth2 PKCE Demo", "Comprehensive OAuth2 with PKCE demo. Sign in with Azure AD, Google, or GitHub using embedded WebView2 or system browser. Configure client ID, redirect URI, and scopes.");
		CreateButton<QRCodeDemo>("QR Code (KryptonQRCode)", "Native QR code generation without external packages: live preview, ECC levels, module size, colors, quiet zone, Save PNG, clipboard, and static GenerateBitmap API.");
		CreateButton<CircularProgressBarTest>("Circular Progress Bar", "Comprehensive demo of KryptonCircularProgressBar: palette-driven outer/inner rings and progress arc, theme switching, tri-state thresholds, animation, marquee and disabled samples, and property-grid exploration.");
		CreateButton<ProgressBarTest>("ProgressBar", "Progress styles, text backdrop/shadow, and Issue #4684 SchemeBaseColors slots (ProgressBarValue / Low / Medium / High). Contrast and reset scheme colours; local StateCommon.Back.Color1 override still wins.");
		CreateButton<ScrollBarTest>("ScrollBar", "Comprehensive demonstration of KryptonHScrollBar and KryptonVScrollBar controls with basic usage, scrolling content, synchronization, theming, programmatic control, and event logging. Windows XP Extra themes paint these bars from the XP sprite sheets (#4982).");
		CreateButton<ScrollbarManagerTest>("Scrollbar Manager", "Comprehensive demonstration of KryptonScrollbarManager with container mode, native wrapper mode, dynamic content, and integration examples.");
		CreateButton<Bug4000ToolbarThemeImagesDemo>("Bug 4000 Toolbar Theme Images", "Issue #4000: KryptonManager.Images.ToolbarImages must refresh when the global theme changes. Switch themes and confirm the New/Open/Save/… icons update to the matching theme pack.");
		CreateButton<Bug3902ScrollbarGapDemo>("Bug 3902 Scrollbar Gap", "Issue #3902: Krypton scrollbars on TextBox, RichTextBox, and ListBox should sit flush against the themed border with no white 1–2px gutter. Swap themes and DPI to verify.");
		CreateButton<Bug4046DataGridViewScrollbarDemo>("Bug 4046 KryptonDataGridView Scrollbar", "Issue #4046: default KryptonDataGridView must not show a non-functional themed overlay scrollbar; rounded grids with overflow should show working themed scrollbars.");
		CreateButton<RibbonNavigatorWorkspaceTest>("Ribbon / Navigator / Workspace", string.Empty);
		CreateButton<RTLControlsTest>("RTL Compliance Tests", "Issue #2379: Toolkit RightToLeft + RightToLeftLayout. Toggle both flags; calendars, NUD/DomainUpDown spin chrome, lists, split, group/header, checkbox/radio. Caption stays readable.");
		CreateButton<ToolkitRtlGalleryDemo>("Toolkit RTL Gallery (#2379)", "Issue #2379: every visual Krypton.Toolkit control under Dual RTL (RightToLeft + RightToLeftLayout). Tabs for buttons, inputs, lists, PropertyGrid (native vs Krypton), chrome, calendar, strips, dialogs, and CommandLink. Uncheck Dual RTL to compare LTR.");
		CreateButton<Feature4180SplashScreenManagerDemo>("Feature 4180 Splash Screen Manager", "Issue #4180: non-blocking themed splash in Krypton.Toolkit.Utilities — fade, live status/progress, logging, exceptions, background image, opacity. The splash keeps painting while this form is blocked. Distinct from the modal Toolkit Splash Screen demo.");
		CreateButton<SplashScreenExample>("Splash Screen (Toolkit modal)", "Existing Krypton.Toolkit KryptonSplashScreen: modal ShowDialog splash with optional timeout progress, close/minimize, logo, and version/copyright.");
		CreateButton<TaskbarOverlayIconTest>("Taskbar Overlay Icon Test", "Comprehensive demonstration of taskbar overlay icons on KryptonForm with configurable icons, descriptions, and interactive examples.");
		CreateButton<TaskbarThumbnailButtonsDemo>("Taskbar Thumbnail Buttons", "Demo of taskbar thumbnail toolbar buttons (Play, Pause, Next, Stop) in the taskbar preview. Hover the taskbar button to see them.");
		CreateButton<TaskbarProgressBarDemo>("Taskbar Progress Bar Demo", "Comprehensive demo of KryptonProgressBar taskbar synchronisation (Issue #2890). Covers enable/disable toggle, simulated download, manual slider, all ProgressBarStyles, all KryptonTaskbarProgressState overrides (Normal/Error/Paused/Indeterminate/NoProgress), and Min/Max range.");
		CreateButton<MacOSThemeSmokeTest>("macOS Theme", "Smoke test for macOS Light/Dark palettes: traffic-light title-bar buttons, RenderMacOS rounded controls, navigator tabs, theme combo, context menu, sample XML import/export (Documents/Palettes).");
		CreateButton<ThemeControlExamples>("Theme Controls", string.Empty);
		CreateButton<TooltipTimeoutTest>("Tooltip Extended/Infinite Timeout", "Comprehensive demo of extended and infinite tooltip timeout (Issue #3075). Krypton tooltips support AutoPopDelay > 5000ms and 0 (infinite) on all Windows versions.");
		CreateButton<KryptonTextBoxValidatingTest>("TextBox Validating Test", "Tests fix for Validating event duplication bug #2801");
		CreateButton<TouchscreenHighDpiDemo>("Touchscreen + High DPI Demo", "Comprehensive demonstration of touchscreen support with per-monitor high DPI scaling (Issue #2844).");
		CreateButton<ToggleSwitchTest>("Toggle Switch (#3890)", "Issue #3890: KryptonToggleSwitch knob styles. Compare classic, flat, radial, ring, bevel, and rounded-square thumbs; toggle each sample and edit ToggleSwitchValues in the property grid.");
		CreateButton<KryptonFormTitleBarDemo>("Title Bar Menu", "Caption ButtonSpecs, Insert Standard Items, and optional KryptonMenuStrip bind (File/Edit in the title bar).");
		CreateButton<CaptionTextBoxDemo>("Caption Text Box (#4550)", "Issue #4550: KryptonCaptionForm.CaptionItems hosts several caption controls, each with its own left, centre, or right edge. Includes a search box, text box, button, and combo box with an Office 2024 ribbon.");
		CreateButton<RichTextBoxFormattingTest>("RichTextBox Formatting Test", "Tests fix for RichTextBox formatting preservation when palette changes (Issue #2832)");
		CreateButton<Feature4008RichTextBoxJustifyDemo>("Feature 4008 RichTextBox Justify", "Issue #4008: KryptonRichTextBox.SelectionParagraphAlignment with Left/Center/Right/Justify. Compare with native RichTextBox SelectionAlignment (no Justify). Resize the form to see justified word spacing.");
		CreateButton<Bug3343RichTextBoxEditLossDemo>("Bug 3343 RichTextBox mouse leave", "Issue #3343: type in KryptonRichTextBox, move the mouse out without changing focus; text and TextLength must not reset. Includes KryptonTextBox for comparison.");
		CreateButton<RTLFormBorderTest>("RTL Layout Test", "Issue #2103: KryptonForm RightToLeft / RightToLeftLayout. Caption must stay readable, control box on the left, icon on the right, and left/right resize must follow the grabbed edge. CaptionIconPadding controls extra space around the caption icon. Includes a native Form comparison.");
		CreateButton<ToastNotificationTestChoice>("Toast", "Basic / user-input / quick toasts. Try with and without close box at 100% and high DPI (150%+): no-close is borderless with scaled edge inset.");
		CreateButton<Feature3959WorkspacePageTagPersistDemo>("Feature 3959 Workspace Page.Tag", "Issue #3959: persist KryptonPage.Tag via TypeConverter (string/int) on workspace save/load; use PageSaving/PageLoading for non-convertible custom Tag objects.");
		CreateButton<WorkspaceRtlDemo>("Workspace RTL (#2383)", "Issue #2383: logical RTL for KryptonWorkspace. Toggle RightToLeft + RightToLeftLayout; horizontal cells pack from the right, nested vertical stacks stay top-to-bottom, cell header buttons move to the left, XML order is unchanged, and left/right page drops follow the physical edge.");
		CreateButton<WorkspaceTest>("WorkspaceTest", string.Empty);
		CreateButton<BlurExampleForm>("Blur Example", string.Empty);
		CreateButton<VisualControlsTest>("Visual Controls", string.Empty);
		CreateButton<BasicEmojiViewerForm>("EmojiViewer Basic", string.Empty);
		CreateButton<AdvancedEmojiViewerForm>("EmojiViewer Advanced", "Only hardcore devs can handle this one!");
		CreateButton<BreadCrumbTest>("BreadCrumb", "Follow the breadcrumbs and find the treasure...");
		CreateButton<CalendarTest>("Calendar", string.Empty);
		CreateButton<ComboBoxDateTimePickerConsistencyDemo>("ComboBox/DateTimePicker Consistency", "Comprehensive demonstration of KComboBox and KDateTimePicker consistency fix (Issue #1651). Shows drop-down buttons stretching to full height and centered text.");
		CreateButton<Feature4339ComboBoxSimpleStyleDemo>("4339 ComboBox Simple Style", "Issue #4339: KryptonComboBox DropDownStyle.Simple (always-visible list) next to a native ComboBox. Compare DropDown / DropDownList, type to select, resize height, switch themes, toggle Enabled. Also #4424: check DropDownList/disabled/Simple edit text looks sharp (GDI+ DrawString).");
		CreateButton<DropDownArrowsDemo>("Drop-Down Arrows Demo", "Comprehensive demonstration of drop-down arrows: smaller size and DPI awareness (Issue #2129). Shows KryptonButton, KryptonDropButton, KryptonComboBox, KryptonDateTimePicker, KryptonColorButton, and KryptonNumericUpDown. Move window between monitors to verify DPI scaling.");
		CreateButton<ControlsTest>("Controls Test", string.Empty);
		CreateButton<DataGridViewDemo>("KryptonDataGridView Demo", string.Empty);
		CreateButton<BindingNavigatorDemo>("KryptonBindingNavigator Demo", "Comprehensive example of KryptonBindingNavigator with data binding");
		CreateButton<KryptonDialogExamples>("Krypton Dialog tests", "Colour, font, print, and print-preview dialogs, plus a long input prompt and a resizable exception dialog (DPI clamp).");
		CreateButton<FadeFormTest>("KryptonForm FadeValues", "Native opt-in fade in/out on KryptonForm. This demo fades in on open; use Fade In / Fade Out / Fade Out and Close, open a faded child, or edit FadeValues in the property grid.");
		CreateButton<GroupBoxTest>("GroupBox", string.Empty);
		CreateButton<Bug3879KryptonComboBoxDisabledDemo>("3879 ComboBox Disabled", "Issue #3879: KryptonComboBox disabled at startup (DropDown and DropDownList) should use theme disabled colors. Toggle Enabled and switch themes to verify.");
		CreateButton<InputBoxTest>("InputBox", string.Empty);
		CreateButton<JumpListTest>("Jump List Test", "Comprehensive demonstration of jump lists on KryptonForm with user tasks, custom categories, known categories, and interactive examples.");
		CreateButton<KryptonLoggerDemo>("Krypton Logger (#3856)", "Issue #3856: exercise KryptonLogger, CommonHelper.LogOutput, optional file logging (set KRYPTON_LOG or KRYPTON_LOG_PATH before launch), custom IKryptonLogger, parallel stress writes, and theme-swap WM tracing.");
		CreateButton<Feature4223KryptonLogDemo>("Feature 4223 Native Logging", "Issue #4223: native KryptonLog in Krypton.Toolkit.Utilities — levels, categories, rolling file, memory viewer, InstallAsToolkitLogger, exception-dialog log attach, parallel stress, and callback sink. #4270 / #4269: Trace/file protect rendered lines; Log {Password} stores ***.");
		CreateButton<KryptonFileDialogProviderDemo>("File Dialog Provider Demo", "Issue #1231: compare the native and custom providers for Krypton open, save, and folder dialogs. Change the initial directory/filter, run both paths, and verify the custom provider stays responsive.");
		CreateButton<KryptonFolderBrowserDialogDemo>("Folder Browser Dialog", "Comprehensive demo of KryptonFolderBrowserDialog: configure Title, Icon, SelectedPath, RootFolder, and InitialDirectory, compare with the standard dialog, and try preset scenarios.");
		CreateButton<KryptonKnobDemo>("Krypton Knob", "Issue #3894: comprehensive demo of KryptonKnob rotary control with full palette State### integration: drag and keyboard input, scale marks, theme switching, custom State colours, and property-grid exploration. Includes a side-by-side enabled vs disabled comparison so the disabled palette colours (face, indicator, ticks, industrial backplate) are obvious.");
		CreateButton<KryptonVuMeterDemo>("VU Meter (#4655)", "Issue #4655: analog needle and segmented VU meter. Drag the level, play a short music loop, or play a stereo file on the Left and Right meters like a stereo amplifier. Turn on peak hold, capture the default recording device, change segment direction and theme, and compare the disabled meter. Colours follow the palette through StateCommon, StateNormal, and StateDisabled.");
		CreateButton<KryptonEqualizerDemo>("Equalizer (#4660)", "Issue #4660: multi-band spectrum equalizer with interactive gain thumbs. Simulate levels, play the shared generated music (FFT into bands), or capture the default recording device. Toggle peak hold and segments, change band count / orientation / theme, and compare the disabled face. Music and capture update spectrum only; gains stay under your control.");
		CreateButton<KryptonAnalogueGaugeDemo>("Analogue Gauges (#4656)", "Issue #4656: circular needle, linear bar, and rectangular (solid/segmented) gauges sharing ranges, palette colours, animation, and optional interactive input. Drag the trackbar or the interactive circular gauge; inspect Values / State### in the property grid.");
		CreateButton<KryptonRatingDemo>("Krypton Rating (#3928)", "Issue #3928: KryptonRating glyph strip. Exercise Full / Half / Exact precision, hover preview, ReadOnly, AllowClear, RTL, Orientation, Star/Heart/Circle/Image glyphs, colour overrides, theme switching, and enabled vs disabled.");
		CreateButton<KryptonCountryChooserDemo>("Country Chooser (#4726)", "Issue #4726: search and select a country, show flags and ISO details, limit the list with include/exclude, compare empty and disabled, and click the world map. Switch between Microsoft 365 Blue and Microsoft 365 Black (Dark Mode).");
		CreateButton<KryptonFontComboBoxDemo>("Font combo boxes (#4727)", "Issue #4727: pick a font family from KryptonFontComboBox and from a ribbon group item. Both share one catalog. Type to filter, pin recent and favourite names, change style and size, and watch the sample text update. Switch themes with the palette list.");
		CreateButton<RadialMenuDemo>("Radial Menu (#4172)", "Issue #4172: left surface = popup KryptonRadialMenu (right-click); right panel = hosted KryptonRadialMenuControl (hub, Allow move / float). Native items, editors, ImportFrom, PreferRadial.");
		CreateButton<EnhancedContextMenuDemo>("Enhanced Context Menu (#3862)", "Issue #3862: Office Mini Toolbar + KryptonContextMenu, designer/runtime configurable. Right-click for paired popup; select text for fade-in Mini Toolbar; use the Configuration panel to show/hide commands, position, opacity. Side-by-side KryptonRichTextBox vs native RichTextBox.");
		CreateButton<KryptonKnobAlternateDemo>("Krypton Knob (Enhanced)", "Issue #3894: comprehensive demo of KryptonKnobAlternate with numeric graduations, arc angles, subdivisions, two-click interaction, full palette State### integration, theme switching, and property-grid exploration. Includes a side-by-side enabled vs disabled comparison so the greyed-out disabled appearance is obvious.");
		CreateButton<MessageBoxTest>("MessageBox", string.Empty);
		CreateButton<MessageBoxCopyButtonDemo>("MessageBox Copy Button", "Issue #3836: comprehensive demo of the optional 'Copy' button on KryptonMessageBox. Configure buttons, icon, default button, RTL and the opt-in flags (Copy/Close/Ctrl+C/Help), then preview what the Copy button or Ctrl+C places on the clipboard. Includes quick presets (Error, Yes/No/Cancel + Help, RTL).");
		CreateButton<MessageBoxExtendedCopyButtonDemo>("MessageBox Extended Copy Button", "Issue #3836 parity: comprehensive demo of the optional 'Copy' button on KryptonMessageBoxExtended. Configure buttons, icon, default button, content type (Normal/RichTextBox/HyperLink), RTL and the opt-in flags (Copy/Close/Ctrl+C/Help), then preview the clipboard. Includes presets (Error, RichTextBox, HyperLink, struct-based path) and verifies Ctrl+C copies all content types.");
		CreateButton<MessageBoxExtendedLifetimeDemo>("4188 MessageBox Extended Fade / Timeout", "Issue #4188: fade in/out, caption countdown, optional countdown on an action button, auto-close, and optional 'Do not show again' on KryptonMessageBoxExtended. Presets cover fade-only, display-only timeout, auto-close with DialogResult, auto-close via button two, countdown on OK, fade+timeout together, RTL Show() path, the existing Show() timeout overload, and ShowAsync(data).");
		CreateButton<MessageBoxExtendedOverlayImageDemo>("4162 Dialog Overlay Image", "Issue #4162: optional macOS-style badge overlay on dialog icons. Extended MessageBox (stock/app/custom), core KryptonMessageBox, position + RTL, live ComposeOverlayImage preview. Also covers shared KryptonOverlayImage used by TaskDialog heading and AboutBox MainImageOverlay.");
		CreateButton<DialogButtonColorsDemo>("4165 Dialog Button Colours", "Issue #4165: optional semantic accept/cancel dialog button colours with Standard, Deuteranopia, Protanopia, HighContrast presets and per-role overrides. Exercise MessageBox, TaskDialog, MessageBoxExtended, FoldableDialog, and KryptonManager.DialogButtonColors.");
		CreateButton<AccessibilityThemesDemo>("4168 Accessibility Themes", "Issue #4168: High Contrast / Deuteranopia / Protanopia as Microsoft 365, Office 2007/2010/2013, Sparkle, and Material (+ Ripple) PaletteMode themes. Switch family+accent; optional MessageBox compares matching #4165 dialog button schemes.");
		CreateButton<Bug3842MessageBoxExtendedRtlRoutingDemo>("3842 MessageBox Extended RTL routing", "Issue #3842: verifies the bool- and CheckState-returning ShowCore paths display the RTL extended message box and return the optional checkbox state. Compare LTR vs RTL for both return types.");
		CreateButton<Main>("Old Style Main: Fullscreen", string.Empty);
		CreateButton<ProgressBarTriStateTest>("ProgressBar Tri-State", string.Empty);
		CreateButton<OverlayImageTest>("Overlay Image Test", "Overlay images on KryptonButton, KryptonLabel, KryptonColorButton, and ButtonSpec — positions, scaling, per-state overlays, and RTL-aware corners (#1205 / #4157).");
		CreateButton<PropertyGridTest>("PropertyGridTest", string.Empty);
		CreateButton<RibbonGroupStackDemo>("Ribbon group stack (#4560)", "Issue #4560: KryptonRibbonGroupStack holds more than three items. Compare a triple (three buttons) with a Columns stack (six buttons, a text box, and a cluster) and an Adaptive stack (large row that wraps when the window is narrowed).");
		CreateButton<Office2024RibbonDemo>("Office 2024 Ribbon (#4496)", "Issue #4496: Office 2024 Blue, Silver, White, Light Gray, Dark Gray, and Black, including dark and light modes. Selected tab is an underline, groups have no boxes, and File is text. File opens the Office 2024 backstage. Microsoft 365 Blue still uses the folder-tab ribbon.");
		CreateButton<RibbonTest>("Ribbon", "File opens the backstage. Issue #4552: double-click File closes the form. A single click only opens the backstage.");
		CreateButton<Office2024RibbonDemo>("Office 2024 Ribbon (#4496)", "Issue #4496: Office 2024 Blue, Silver, White, Light Gray, Dark Gray, and Black, including dark and light modes. Selected tab is an underline, groups have no boxes, and File is text. File opens the Office 2024 backstage. Compact ribbon (#4533) lays the same groups on one row for every ribbon shape. Office 2007, 2010, 2013, Microsoft 365, Sparkle, and Visual Studio 2010 keep their own tabs while group boxes hide. This demo shows the optional arrow; set ShowCompactButton to turn it on and CompactButtonLocation to place it under the groups, at the end of the groups, or on the tab row. The arrow, or the Compact ribbon checkbox, switches classic and compact, and the groups area eases between the two heights. Narrow the form until an ellipsis appears at the end of the row; click it for the commands that did not fit.");
		CreateButton<RibbonRtlDemo>("Ribbon RTL (#2382)", "Issue #2382: Office-style logical RTL for KryptonRibbon. Toggle RightToLeft + RightToLeftLayout; tabs, groups, QAT, clusters, File button, and key tips pack from the start edge.");
		CreateButton<RibbonShowTabHeadersDemo>("Ribbon ShowTabHeaders / Toolbar (#331)", "Issue #331: ShowTabHeaders property and KryptonRibbonToolbar. Compare a normal ribbon (toggle headers) with the toolbar subclass; groups stay visible when the tab strip is hidden.");
		CreateButton<RibbonNotificationBarDemo>("Ribbon Notification Bar", "Comprehensive demonstration of the Krypton Ribbon Notification Bar feature with all customization options.");
		CreateButton<Bug4557NotificationBarModifiedDemo>("4557 Notification Bar Modified", "Issue #4557 / #4559: a fresh ribbon NotificationBar and navigator Bar stay blank in the property grid. Change Title, and NotificationBar shows Modified. Reset clears it.");
		CreateButton<RibbonMergerDemo>("Ribbon Merger Demo", "Demonstrates UserControl hosting and ribbon merging for plugin architectures");
		CreateButton<RibbonDetachableTest>("Detachable Ribbons", "Demonstrates detachable ribbons feature - allows ribbon to be moved to a floating window (Issue #595)");
		CreateButton<TextBoxEventTest>("TextBox", string.Empty);
		CreateButton<TextSuggestionDemo>("TextSuggestion", string.Empty);
		CreateButton<TreeViewExample>("TreeView", string.Empty);
		CreateButton<MultiSelectTreeViewExample>("Multi-Select TreeView", "Ctrl/Shift click, rubber-band drag, check boxes, and SelectedNodes (#3837).");
		CreateButton<TouchscreenSupportTest>("Touchscreen Support Test", "Comprehensive demonstration of touchscreen support with real-time scale factor adjustment.");
		CreateButton<ControlboxTouchscreenDemo>("Controlbox && Context Menu Touchscreen", "Demonstration of touchscreen support for controlbox buttons (minimize, maximize, close) and KryptonContextMenu items (Issue #2925).");
		CreateButton<TimerTest>("Timer", "Test KryptonTimer with interval configuration and event tracking.");
		CreateButton<PanelForm>("Panel Form", string.Empty);
		CreateButton<PaletteViewerForm>("Palette Viewer", string.Empty);
		CreateButton<PoweredByButtonExample>("Powered By Button", string.Empty);
		CreateButton<KryptonTaskDialogDemoForm>("Krypton Task Dialog Demo", string.Empty);
		CreateButton<MdiWindow>("Krypton MDI Window", "KryptonForm MDI Container with both KForm and WForm children");
		CreateButton<TabbedMdiDemo>("Tabbed MDI Demo (Issue #1746)", "KryptonTabbedMdiManager: MDI child windows displayed as tab pages instead of overlapping windows.");
		CreateButton<NavigatorFormIntegrationDemo>("Navigator Form Integration (#925)", "Issue #925/#927: CaptionIntegrated (tabs in title bar) with browser-style tab groups, ClientChrome, CaptionAdjacent, tear-out, and new-tab '+'.");
		CreateButton<DocumentGroupsDemo>("Document Groups (Workspace)", "IDE-style document groups via KryptonWorkspace cells + KryptonDocumentGroupHelper, with multi-strip CaptionIntegrated chrome (one strip per cell).");
		CreateButton<RibbonMdiDemo>("Ribbon MDI Demo (Issue #2921)", "Comprehensive demo for Issue #2921: Ribbon + MDI. Verifies no double ribbon tabs when opening/closing maximized MDI children; close/minimize/maximize and QAT click areas aligned with visuals.");
		CreateButton<Bug3203QATLocationHiddenFormTest>("Ribbon QATLocation=Hidden does not hide QAT when FormBorderStyle=None (Issue #3203)", string.Empty);
		CreateButton<Bug4061RibbonCaptionIconThemeDemo>("Ribbon caption on theme change (#3859 / #4061)", "Issues #3859/#4061: Switch themes without resizing. Caption colours, context titles, QAT, File orb/tab, and form icon must update immediately. Office 2007 hides the form icon when the File app button is visible; Office 2010+/macOS/Aqua show it.");
		CreateButton<Bug3183SmallSquareRenderedNextToClose>("Small Square Rendered Next to Close Button (Issue #3183)", string.Empty);
		CreateButton<GlyphColors>("Glyph Colors", "Customization of glyph colors using kryptonCustomPalette");
	}

	private void OnFormClosing(object? sender, FormClosingEventArgs e)
	{
		SaveSettings();
	}

	private bool IsFormDockedTopRight()
	{
		return this.Top == 0 
			&& this.Left == Screen.FromControl(this).Bounds.Width - this.Size.Width;
	}

	private void SaveSettings()
	{
		_registryAccess.LastFilterString = tbFilter.Text;
		_registryAccess.DockTopRight = IsFormDockedTopRight();
		_registryAccess.FormSize = this.Size;
	}

	private void RestoreSettings()
	{
		RestoreFormSize();
		RestoreLastFilter();
		RestoreFormLocation();
	}

	private void RestoreFormLocation()
	{
		_dockTopRight = _registryAccess.DockTopRight;
		if (_dockTopRight)
		{
			OnBtnDockTopRightClick(null, EventArgs.Empty);
		}
	}

	private void RestoreLastFilter()
	{
		string lastFilter = _registryAccess.LastFilterString;
		if ( lastFilter.Length > 0 )
		{
			tbFilter.Text = lastFilter;
		}
		else
		{
			// if there is no last filter at startup the buttons will be hidden at first.
			ShowAllCommandButtons();
		}
	}

	private void ShowAllCommandButtons()
	{
		_buttons.ForEach( button => button.Visible = true );
	}

	private void RestoreFormSize()
	{
		Size size = _registryAccess.FormSize;
		if (size is { Width: > 0, Height: > 0 })
		{
			this.Size = _registryAccess.FormSize;
		}
	}

	private void CreateButton<TForm>( string heading, string description, Image? image = null ) where TForm : Form
	{
		KryptonCommandLinkButton button = new()
		{
			Visible = false
		};

		Type formType = typeof(TForm);

		button.SetDoubleBuffered( true );
		button.CommandLinkTextValues.Heading     =  heading;
		button.CommandLinkTextValues.Description =  description;
		button.AccessibleName                    =  heading;
		button.AccessibleDescription             =  description;
		button.AccessibleRole                    =  AccessibleRole.PushButton;
		button.AutoSize                          =  false;
		button.Dock                              =  DockStyle.Fill;
		button.MinimumSize                       =  new Size(0, 60);
		button.Size                              =  new Size(_panelWidth - 10, 60);
		button.Click                             += (_, _) => OnCommandLinkTestButtonClick(formType);

		if (image is not null)
		{
			button.CommandLinkTextValues.UseDefaultImage = false;
			button.CommandLinkTextValues.Image = new Bitmap(image, 48, 48);
		}

		_buttons.Add(button);
	}

	private void SetupExitButton()
	{
		FontFamily family = KryptonManager.CurrentGlobalPalette.GetContentShortTextFont(PaletteContentStyle.InputControlStandalone, PaletteState.Normal)!.FontFamily;
		kbtnExit.StateCommon.Content.ShortText.Font = new Font(family, 14F, FontStyle.Regular);
	}

	private void SetupFilterBox()
	{
		tbFilter.Clear();

		FontFamily family = KryptonManager.CurrentGlobalPalette.GetContentShortTextFont(PaletteContentStyle.InputControlStandalone, PaletteState.Normal)!.FontFamily;
		tbFilter.StateCommon.Content.Font = new Font(family, 14F, FontStyle.Regular);
		tbFilter.TextChanged += OnFilterChanged;
		btnClearFilter.Click += (_, _) => tbFilter.Clear();

		_filterTimer.Interval = 300;
		_filterTimer.Tick += OnFilterChangedPerformFilter;
	}

	private void OnBtnRestoreSizeClick(object? sender, EventArgs e)
	{
		this.Size = _sizeAtStartup;
	}

	private void OnBtnDockTopRightClick(object? sender, EventArgs e)
	{
		_dockTopRight = true;
		this.Location = new Point(Screen.FromControl(this).Bounds.Width - this.Width, 0);
	}

	private void OnCommandLinkTestButtonClick(Type formType)
	{
		if (Activator.CreateInstance(formType) is Form form)
		{
			form.Show();
		}
	}

	private void SortButtons()
	{
		_buttons.Sort(_headingComparer);
	}

	private void SetupTableLayoutPanel()
	{
		tlpMain.SetDoubleBuffered(true);
		tlpMain.RowCount    = 1;
		tlpMain.ColumnCount = 1;
		tlpMain.AutoSize    = false;
		tlpMain.BackColor   = Color.Transparent;
		tlpMain.Padding     = new Padding(0);
		tlpMain.Margin      = new Padding(0);
		tlpMain.AutoScroll  = true;

		// The first row will act as the filler that pushed the buttons up.
		// After that, each new row will be inserted before the filler position
		tlpMain.RowStyles.Clear();
		tlpMain.RowStyles.Add( new RowStyle( SizeType.AutoSize) );
		tlpMain.ColumnStyles.Clear();
		tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 90));
	}
	
	private void AddButtonsToTlpMain()
	{
		// The first row will act as the filler that pushed the buttons up.
		// After that, each new row will be inserted before the filler position
		_buttons.ForEach(button => {
			tlpMain.RowCount += 1;
			tlpMain.RowStyles.Insert(tlpMain.RowCount - 2, new RowStyle(SizeType.AutoSize));
			tlpMain.Controls.Add(button, 0, tlpMain.RowCount - 2);
		});
	}

	private void OnFilterChanged(object? sender, EventArgs e)
	{
		_filterTimer.Stop();
		_filterTimer.Start();
	}

	private void OnFilterChangedPerformFilter(object? sender, EventArgs e)
	{
		tlpMain.Visible = false;

		_filterTimer.Stop();

		if (tbFilter.Text.Length > 0)
		{
			string filter =
				string.Concat( tbFilter.Text
				.Trim()
				.Split( [' '], options: StringSplitOptions.RemoveEmptyEntries )
				.Select( word => $"(?=.*{Regex.Escape(word.Trim())})" ));

			_buttons.ForEach( button => {
				button.Visible = Regex.IsMatch(
				button.CommandLinkTextValues.Heading,
				$"^{filter}.*$",
				RegexOptions.IgnoreCase | RegexOptions.Singleline );
			} );
		}
		else
		{
			ShowAllCommandButtons();
		}

		if (tlpMain.Controls.Count > 0)
		{
			tlpMain.ScrollControlIntoView(tlpMain.Controls[0]);
		}

		tlpMain.Visible = true;
	}

	private void kbtnExit_Click(object? sender, EventArgs e)
	{
		this.Close();
	}

	private class ButtonHeadingComparer : IComparer<KryptonCommandLinkButton>
	{
		/// <summary>
		/// Compares the command link buttons case insensitive by their Heading string.
		/// </summary>
		/// <param name="x">A valid reference to the first button.</param>
		/// <param name="y">A valid reference to the second button.</param>
		/// <returns>
		/// 0 : Heading x and y are equal.<br/>
		/// 1 : Heading x is greater than y.<br/>
		/// -1: Heading y is greater than x.
		/// </returns>
		/// <exception cref="NullReferenceException">Is thrown when at least x or y is null.</exception>
		public int Compare(KryptonCommandLinkButton? x, KryptonCommandLinkButton? y)
		{
			if (x is not null && y is not null)
			{
				string headingX = x.CommandLinkTextValues.Heading.ToLower(CultureInfo.InvariantCulture);
				string headingY = y.CommandLinkTextValues.Heading.ToLower(CultureInfo.InvariantCulture);

				return string.Compare(headingX, headingY, StringComparison.Ordinal);
			}
			else
			{
				ThrowHelper.ThrowArgumentNullException($"ButtonHeadingComparer: make sure that parameter x and y both are valid references to a KryptonCommandLinkButton instance.");
				return 0;
			}
		}
	}
}
