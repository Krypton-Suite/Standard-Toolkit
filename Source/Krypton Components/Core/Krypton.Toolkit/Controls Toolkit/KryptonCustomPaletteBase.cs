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

// These are "Only" used here, So will not put into global usings

using XmlTransformer = System.Xml.Xsl.XslCompiledTransform;

namespace Krypton.Toolkit;

/// <summary>
/// Define and modify a palette for styling Krypton controls.
/// </summary>
/// <seealso cref="Krypton.Toolkit.PaletteBase" />
[ToolboxItem(true)]
[ToolboxBitmap(typeof(KryptonCustomPaletteBase), "ToolboxBitmaps.KryptonPalette.bmp")]
[DefaultEvent(nameof(PalettePaint))]
[DefaultProperty(nameof(BasePaletteMode))]
[DesignerCategory(@"code")]
[Designer("Krypton.Toolkit.KryptonCustomPaletteBaseDesigner, " + KryptonWinFormsDesignerSdk.AssemblyName)]
[Description(@"A customisable palette component.")]
public class KryptonCustomPaletteBase : PaletteBase
{
    #region Type Definitions
    private class ImageDictionary : Dictionary<Bitmap, string>;
    private class ImageReverseDictionary : Dictionary<string, Bitmap>;
    #endregion

    #region Instance Fields

    /// <inheritdoc/>
    protected override Color[] SchemeColors => _basePalette?.GetSchemeColors() ?? Array.Empty<Color>();

    private int _suspendCount;
    private IRenderer? _baseRenderer;
    private RendererMode _baseRenderMode;
    private PaletteBase? _basePalette;
    private PaletteMode _basePaletteMode;
    private readonly PaletteRedirect _redirector;
    private readonly NeedPaintHandler _needPaintDelegate;

    #endregion

    #region Identity
    /// <summary>
    /// Initialize a new instance of the KryptonCustomPaletteBase class.
    /// </summary>
    public KryptonCustomPaletteBase()
    {
        // Setup the need paint delegate
        _needPaintDelegate = OnNeedPaint;

        // Set the default palette/palette mode
        _basePalette = KryptonManager.GetPaletteForMode(ThemeManager.DefaultGlobalPalette);
        _basePaletteMode = ThemeManager.DefaultGlobalPalette;

        // Set the default renderer
        _baseRenderer = null;
        _baseRenderMode = RendererMode.Inherit;

        // Create the redirector for passing requests onto the inherited palette
        _redirector = new PaletteRedirect(_basePalette);

        // Create the storage for the common states
        Common = new KryptonPaletteCommon(_redirector, _needPaintDelegate);

        // Create redirector so other storage inherits from common states
        var redirectCommon = new PaletteRedirectCommon(_redirector, Common.StateDisabled, Common.StateOthers);

        // Create the storage objects
        ButtonStyles = new KryptonPaletteCheckButtons(redirectCommon, _needPaintDelegate);
        ButtonSpecs = new KryptonPaletteButtonSpecs(_redirector);
        CalendarDay = new KryptonPaletteCalendarDay(_redirector, _needPaintDelegate);
        Cargo = new KryptonPaletteCargo(_needPaintDelegate);
        ControlStyles = new KryptonPaletteControls(redirectCommon, _needPaintDelegate);
        ContextMenu = new KryptonPaletteContextMenu(redirectCommon, _needPaintDelegate);
        DragDrop = new PaletteDragDrop(redirectCommon, _needPaintDelegate);
        SpellCheck = new PaletteSpellCheck(_redirector, _needPaintDelegate);
        FormStyles = new KryptonPaletteForms(redirectCommon, _needPaintDelegate);
        //Font = new KryptonPaletteFont(_redirectCommon, _needPaintDelegate);
        GridStyles = new KryptonPaletteGrids(redirectCommon, _needPaintDelegate);
        HeaderStyles = new KryptonPaletteHeaders(redirectCommon, _needPaintDelegate);
        HeaderGroup = new KryptonPaletteHeaderGroup(_redirector, _needPaintDelegate);
        Images = new KryptonPaletteImages(redirectCommon, _needPaintDelegate);
        InputControlStyles = new KryptonPaletteInputControls(redirectCommon, _needPaintDelegate);
        LabelStyles = new KryptonPaletteLabels(redirectCommon, _needPaintDelegate);
        Navigator = new KryptonPaletteNavigator(redirectCommon, _needPaintDelegate);
        PanelStyles = new KryptonPalettePanels(redirectCommon, _needPaintDelegate);
        Ribbon = new KryptonPaletteRibbon(redirectCommon, _needPaintDelegate);
        SeparatorStyles = new KryptonPaletteSeparators(redirectCommon, _needPaintDelegate);
        TabStyles = new KryptonPaletteTabButtons(redirectCommon, _needPaintDelegate);
        TrackBar = new KryptonPaletteTrackBar(redirectCommon, _needPaintDelegate);
        CueHintText = new PaletteCueHintText(_redirector, _needPaintDelegate);

        // Hook into the storage change events
        ButtonSpecs.ButtonSpecChanged += OnButtonSpecChanged;

        // Hook to palette events
        ToolMenuStatus = new KryptonPaletteTMS(this, _basePalette.ColorTable, OnMenuToolStatusPaint);
        _basePalette.PalettePaintInternal += OnPalettePaint;
        _basePalette.ButtonSpecChanged += OnButtonSpecChanged;
        _basePalette.BasePaletteChanged += OnBasePaletteChanged;
        _basePalette.BaseRendererChanged += OnBaseRendererChanged;
    }

    /// <summary>
    /// Initialize a new instance of the KryptonCustomPaletteBase class.
    /// </summary>
    /// <param name="container">Container that owns the component.</param>
    public KryptonCustomPaletteBase([DisallowNull] IContainer container)
        : this()
    {
        Debug.Assert(container != null);

        // Validate reference parameter
        if (container == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(container));
        }

        container.Add(this);
    }

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            // Must unhook from the palette paint event
            if (_basePalette is not null)
            {
                _basePalette.PalettePaintInternal -= OnPalettePaint;
                _basePalette.ButtonSpecChanged -= OnButtonSpecChanged;
                _basePalette.BasePaletteChanged -= OnBasePaletteChanged;
                _basePalette.BaseRendererChanged -= OnBaseRendererChanged;
            }
        }

        base.Dispose(disposing);
    }
    #endregion

    #region UseThemeFormChromeBorderWidth
    /// <summary>
    /// Gets or sets a value indicating if KryptonForm instances should UseThemeFormChromeBorderWidth.
    /// </summary>
    [KryptonPersist(false)]
    [Category(@"Visuals")]
    [Description(@"Should KryptonForm instances UseThemeFormChromeBorderWidth.")]
    [DefaultValue(InheritBool.Inherit)]
    public new InheritBool UseThemeFormChromeBorderWidth
    {
        get => _basePalette!.UseThemeFormChromeBorderWidth;

        set => _basePalette!.UseThemeFormChromeBorderWidth = value;
    }
    #endregion

    #region ButtonSpecs
    /// <summary>
    /// Gets access to the button specifications.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Overrides for defining button specifications.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonPaletteButtonSpecs ButtonSpecs
    {
        get;
        set;
    }

    private bool ShouldSerializeButtonSpecs() => !ButtonSpecs.IsDefault;

    #endregion

    #region ButtonStyles
    /// <summary>
    /// Gets access to the appearance for button styles.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Overrides for defining appearance of button styles.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonPaletteCheckButtons ButtonStyles
    {
        get;
        set;
    }

    private bool ShouldSerializeButtonStyles() => !ButtonStyles.IsDefault;

    #endregion

    #region CalendarDay
    /// <summary>
    /// Gets access to the appearance of the calendar day.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Overrides for defining appearance of the calendar day.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonPaletteCalendarDay CalendarDay { get; set; }

    private bool ShouldSerializeCalendarDay() => !CalendarDay.IsDefault;

    #endregion

    #region Cargo
    /// <summary>
    /// Gets access to the set of user supplied values.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Set of user supplied values.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonPaletteCargo Cargo { get; set; }

    private bool ShouldSerializeCargo() => !Cargo.IsDefault;

    #endregion

    #region Common
    /// <summary>
    /// Gets access to the common appearance values.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Overrides for defining common appearance values.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonPaletteCommon Common { get; set; }

    private bool ShouldSerializeCommon() => !Common.IsDefault;

    #endregion

    #region ControlStyles
    /// <summary>
    /// Gets access to the appearance for control styles.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Overrides for defining appearance of control styles.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonPaletteControls ControlStyles { get; set; }

    private bool ShouldSerializeControlStyles() => !ControlStyles.IsDefault;

    #endregion

    #region ContextMenu
    /// <summary>
    /// Gets access to the appearance for context menus.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Overrides for defining appearance of context menus.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonPaletteContextMenu ContextMenu { get; set; }

    private bool ShouldSerializeContextMenu() => !ContextMenu.IsDefault;

    #endregion

    #region Cue Hint

    /// <summary>Gets or sets the cue hint text.</summary>
    /// <value>The cue hint text.</value>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Cue hint values.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteCueHintText CueHintText { get; }

    private bool ShouldSerializeCueHintText() => !CueHintText.IsDefault;

    #endregion

    #region DragDrop
    /// <summary>
    /// Gets access to the appearance of drag and drop.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Overrides for defining appearance of drag and drop.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteDragDrop DragDrop { get; set; }

    private bool ShouldSerializeDragDrop() => !DragDrop.IsDefault;

    #endregion

    #region SpellCheck
    /// <summary>
    /// Gets access to the spelling-wave and grammar-mark colours.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Colours for the spelling wave, the contextual wave, and the grammar mark.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PaletteSpellCheck SpellCheck { get; }

    private bool ShouldSerializeSpellCheck() => !SpellCheck.IsDefault;

    /// <summary>
    /// Gets the colour of the spelling wave.
    /// </summary>
    /// <returns>Colour value.</returns>
    public override Color GetSpellCheckSpellingColor() => SpellCheck.GetSpellCheckSpellingColor();

    /// <summary>
    /// Gets the colour of the grammar mark.
    /// </summary>
    /// <returns>Colour value.</returns>
    public override Color GetSpellCheckGrammarColor() => SpellCheck.GetSpellCheckGrammarColor();

    /// <summary>
    /// Gets the colour of the contextual spelling wave.
    /// </summary>
    /// <returns>Colour value.</returns>
    public override Color GetSpellCheckContextualColor() => SpellCheck.GetSpellCheckContextualColor();

    #endregion

    #region FormStyles
    /// <summary>
    /// Gets access to the appearance for form styles.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Overrides for defining appearance of form styles.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonPaletteForms FormStyles { get; set; }

    private bool ShouldSerializeFormStyles() => !FormStyles.IsDefault;

    #endregion

    #region HeaderGroup
    /// <summary>
    /// Gets access to the HeaderGroup appearance entries.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Overrides for defining HeaderGroup appearance.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonPaletteHeaderGroup HeaderGroup { get; set; }

    private bool ShouldSerializeHeaderGroup() => !HeaderGroup.IsDefault;

    #endregion

    #region HeaderStyles
    /// <summary>
    /// Gets access to the appearance for header styles.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Overrides for defining appearance of header styles.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonPaletteHeaders HeaderStyles { get; set; }

    private bool ShouldSerializeHeaderStyles() => !HeaderStyles.IsDefault;

    #endregion

    #region GridStyles
    /// <summary>
    /// Gets access to the appearance for grid styles.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Overrides for defining appearance of grid styles.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonPaletteGrids GridStyles { get; set; }

    private bool ShouldSerializeGridStyles() => !GridStyles.IsDefault;

    #endregion

    #region Images
    /// <summary>
    /// Gets access to the images.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Overrides for defining images.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonPaletteImages Images { get; set; }

    private bool ShouldSerializeImages() => !Images.IsDefault;

    #endregion

    #region InputControls
    /// <summary>
    /// Gets access to the input controls styles.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Overrides for defining input controls.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonPaletteInputControls InputControlStyles { get; set; }

    private bool ShouldSerializeInputControlStyles() => !InputControlStyles.IsDefault;

    #endregion

    #region LabelStyles
    /// <summary>
    /// Gets access to the appearance for label styles.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Overrides for defining appearance of label styles.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonPaletteLabels LabelStyles { get; set; }

    private bool ShouldSerializeLabelStyles() => !LabelStyles.IsDefault;

    #endregion

    #region Navigator
    /// <summary>
    /// Gets access to the Navigator appearance entries.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Overrides for defining Navigator appearance.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonPaletteNavigator Navigator { get; set; }

    private bool ShouldSerializeNavigator() => !Navigator.IsDefault;

    #endregion

    #region PanelStyles
    /// <summary>
    /// Gets access to the appearance for panel styles.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Overrides for defining appearance of panel styles.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonPalettePanels PanelStyles { get; set; }

    private bool ShouldSerializePanelStyles() => !PanelStyles.IsDefault;

    #endregion

    #region Ribbon
    /// <summary>
    /// Gets access to the appearance settings for ribbon.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Overrides for defining appearance of ribbon.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonPaletteRibbon Ribbon { get; set; }

    private bool ShouldSerializeRibbon() => !Ribbon.IsDefault;

    #endregion

    #region SeparatorStyles
    /// <summary>
    /// Gets access to the appearance for separator styles.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Overrides for defining appearance of separator styles.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonPaletteSeparators SeparatorStyles { get; set; }

    private bool ShouldSerializeSeparatorStyles() => !SeparatorStyles.IsDefault;

    #endregion

    #region TabStyles
    /// <summary>
    /// Gets access to the appearance for tab styles.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Overrides for defining appearance of tab styles.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonPaletteTabButtons TabStyles { get; set; }

    private bool ShouldSerializeTabStyles() => !TabStyles.IsDefault;

    #endregion

    #region TrackBar
    /// <summary>
    /// Gets access to the appearance for the track bar.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Overrides for defining appearance for the track bar.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonPaletteTrackBar TrackBar { get; set; }

    private bool ShouldSerializeTrackBar() => !TrackBar.IsDefault;

    #endregion

    #region ToolMenuStatus
    /// <summary>
    /// Gets access to the set of color table settings.
    /// </summary>
    [KryptonPersist]
    [Category(@"Visuals")]
    [Description(@"Colors associated with tool, menu and status strips.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public KryptonPaletteTMS ToolMenuStatus { get; set; }

    private bool ShouldSerializeToolMenuStatus() => !ToolMenuStatus.IsDefault;

    #endregion

    #region Renderer
    /// <summary>
    /// Gets the renderer to use for this palette.
    /// </summary>
    /// <returns>Renderer to use for drawing palette settings.</returns>
    public override IRenderer GetRenderer()
        => _baseRenderMode switch
        {
            RendererMode.Inherit => _basePalette!.GetRenderer(),
            RendererMode.Custom => _baseRenderer!,
            _ => KryptonManager.GetRendererForMode(_baseRenderMode)
        };
    #endregion

    #region PaletteBase Back
    /// <summary>
    /// Gets a value indicating if background should be drawn.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>InheritBool value.</returns>
    public override InheritBool GetBackDraw(PaletteBackStyle style, PaletteState state) =>
        // Find the correct destination in the palette and pass on request
        GetPaletteBack(style, state)?.GetBackDraw(state) ?? InheritBool.Inherit;

    /// <summary>
    /// Gets the graphics drawing hint for the background.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>PaletteGraphicsHint value.</returns>
    public override PaletteGraphicsHint GetBackGraphicsHint(PaletteBackStyle style, PaletteState state) =>
        // Find the correct destination in the palette and pass on request
        GetPaletteBack(style, state)?.GetBackGraphicsHint(state) ?? PaletteGraphicsHint.Inherit;

    /// <summary>
    /// Gets the first background color.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetBackColor1(PaletteBackStyle style, PaletteState state) =>
        // Find the correct destination in the palette and pass on request
        GetPaletteBack(style, state)?.GetBackColor1(state) ?? SharedStaticVariables.EMPTY_COLOR;

    /// <summary>
    /// Gets the second back color.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetBackColor2(PaletteBackStyle style, PaletteState state) =>
        // Find the correct destination in the palette and pass on request
        GetPaletteBack(style, state)?.GetBackColor2(state) ?? SharedStaticVariables.EMPTY_COLOR;

    /// <summary>
    /// Gets the color background drawing style.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color drawing style.</returns>
    public override PaletteColorStyle GetBackColorStyle(PaletteBackStyle style, PaletteState state) =>
        // Find the correct destination in the palette and pass on request
        GetPaletteBack(style, state)?.GetBackColorStyle(state) ?? PaletteColorStyle.Inherit;

    /// <summary>
    /// Gets the color alignment.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color alignment style.</returns>
    public override PaletteRectangleAlign GetBackColorAlign(PaletteBackStyle style, PaletteState state)
        => GetPaletteBack(style, state)?.GetBackColorAlign(state) ?? PaletteRectangleAlign.Inherit;

    /// <summary>
    /// Gets the color background angle.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Angle used for color drawing.</returns>
    public override float GetBackColorAngle(PaletteBackStyle style, PaletteState state) =>
        // Find the correct destination in the palette and pass on request
        GetPaletteBack(style, state)?.GetBackColorAngle(state) ?? 0f;

    /// <summary>
    /// Gets a background image.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image instance.</returns>
    public override Image? GetBackImage(PaletteBackStyle style, PaletteState state)
        => GetPaletteBack(style, state)?.GetBackImage(state);

    /// <summary>
    /// Gets the background image style.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image style value.</returns>
    public override PaletteImageStyle GetBackImageStyle(PaletteBackStyle style, PaletteState state)
        => GetPaletteBack(style, state).GetBackImageStyle(state);

    /// <summary>
    /// Gets the image alignment.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image alignment style.</returns>
    public override PaletteRectangleAlign GetBackImageAlign(PaletteBackStyle style, PaletteState state)
        => GetPaletteBack(style, state).GetBackImageAlign(state);
    #endregion

    #region PaletteBase Border
    /// <summary>
    /// Gets a value indicating if border should be drawn.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <param name="style">Border style.</param>
    /// <returns>InheritBool value.</returns>
    public override InheritBool GetBorderDraw(PaletteBorderStyle style, PaletteState state)
        => GetPaletteBorder(style, state).GetBorderDraw(state);

    /// <summary>
    /// Gets a value indicating which borders to draw.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>PaletteDrawBorders value.</returns>
    public override PaletteDrawBorders GetBorderDrawBorders(PaletteBorderStyle style, PaletteState state)
        => GetPaletteBorder(style, state).GetBorderDrawBorders(state);

    /// <summary>
    /// Gets the graphics drawing hint for the border.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>PaletteGraphicsHint value.</returns>
    public override PaletteGraphicsHint GetBorderGraphicsHint(PaletteBorderStyle style, PaletteState state)
        => GetPaletteBorder(style, state).GetBorderGraphicsHint(state);

    /// <summary>
    /// Gets the first border color.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetBorderColor1(PaletteBorderStyle style, PaletteState state)
        => GetPaletteBorder(style, state).GetBorderColor1(state);

    /// <summary>
    /// Gets the second border color.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetBorderColor2(PaletteBorderStyle style, PaletteState state)
        => GetPaletteBorder(style, state).GetBorderColor2(state);

    /// <summary>
    /// Gets the color border drawing style.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color drawing style.</returns>
    public override PaletteColorStyle GetBorderColorStyle(PaletteBorderStyle style, PaletteState state)
        => GetPaletteBorder(style, state).GetBorderColorStyle(state);

    /// <summary>
    /// Gets the color border alignment.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color alignment style.</returns>
    public override PaletteRectangleAlign GetBorderColorAlign(PaletteBorderStyle style, PaletteState state)
        => GetPaletteBorder(style, state).GetBorderColorAlign(state);

    /// <summary>
    /// Gets the color border angle.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Angle used for color drawing.</returns>
    public override float GetBorderColorAngle(PaletteBorderStyle style, PaletteState state)
        => GetPaletteBorder(style, state).GetBorderColorAngle(state);

    /// <summary>
    /// Gets the border width.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Integer width.</returns>
    public override int GetBorderWidth(PaletteBorderStyle style, PaletteState state)
        => GetPaletteBorder(style, state).GetBorderWidth(state);

    /// <summary>
    /// Gets the border corner rounding.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Float rounding.</returns>
    public override float GetBorderRounding(PaletteBorderStyle style, PaletteState state)
        => GetPaletteBorder(style, state).GetBorderRounding(state);

    /// <inheritdoc />
    public override PaletteCornerRounding GetBorderCornerRounding(PaletteBorderStyle style, PaletteState state)
        => GetPaletteBorder(style, state).GetBorderCornerRounding(state);

    /// <summary>
    /// Gets a border image.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image instance.</returns>
    public override Image? GetBorderImage(PaletteBorderStyle style, PaletteState state)
        => GetPaletteBorder(style, state).GetBorderImage(state);

    /// <summary>
    /// Gets the border image style.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image style value.</returns>
    public override PaletteImageStyle GetBorderImageStyle(PaletteBorderStyle style, PaletteState state)
        => GetPaletteBorder(style, state).GetBorderImageStyle(state);

    /// <summary>
    /// Gets the image border alignment.
    /// </summary>
    /// <param name="style">Border style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image alignment style.</returns>
    public override PaletteRectangleAlign GetBorderImageAlign(PaletteBorderStyle style, PaletteState state)
        => GetPaletteBorder(style, state).GetBorderImageAlign(state);
    #endregion

    #region PaletteBase Content
    /// <summary>
    /// Gets a value indicating if content should be drawn.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>InheritBool value.</returns>
    public override InheritBool GetContentDraw(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentDraw(state);

    /// <summary>
    /// Gets a value indicating if content should be drawn with focus indication.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>InheritBool value.</returns>
    public override InheritBool GetContentDrawFocus(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentDrawFocus(state);

    /// <summary>
    /// Gets the horizontal relative alignment of the image.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>RelativeAlignment value.</returns>
    public override PaletteRelativeAlign GetContentImageH(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentImageH(state);

    /// <summary>
    /// Gets the vertical relative alignment of the image.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>RelativeAlignment value.</returns>
    public override PaletteRelativeAlign GetContentImageV(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentImageV(state);

    /// <summary>
    /// Gets the effect applied to drawing of the image.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>PaletteImageEffect value.</returns>
    public override PaletteImageEffect GetContentImageEffect(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentImageEffect(state);

    /// <summary>
    /// Gets the image color to remap into another color.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetContentImageColorMap(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentImageColorMap(state);

    /// <summary>
    /// Gets the color to use in place of the image map color.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetContentImageColorTo(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentImageColorTo(state);

    /// <inheritdoc />
    public override Color GetContentImageColorTransparent(PaletteContentStyle style, PaletteState state) => ThrowHelper.ThrowNotImplementedException<Color>();

    /// <summary>
    /// Gets the font for the short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Font value.</returns>
    public override Font? GetContentShortTextFont(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentShortTextFont(state);

    /// <summary>
    /// Gets the font for the short text by generating a new font instance.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Font value.</returns>
    public override Font? GetContentShortTextNewFont(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentShortTextFont(state);

    /// <summary>
    /// Gets the rendering hint for the short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>PaletteTextHint value.</returns>
    public override PaletteTextHint GetContentShortTextHint(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentShortTextHint(state);

    /// <summary>
    /// Gets the flag indicating if multiline text is allowed for short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>InheritBool value.</returns>
    public override InheritBool GetContentShortTextMultiLine(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentShortTextMultiLine(state);

    /// <summary>
    /// Gets the text trimming to use for short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>PaletteTextTrim value.</returns>
    public override PaletteTextTrim GetContentShortTextTrim(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentShortTextTrim(state);

    /// <summary>
    /// Gets the prefix drawing setting for short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>PaletteTextPrefix value.</returns>
    public override PaletteTextHotkeyPrefix GetContentShortTextPrefix(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentShortTextPrefix(state);

    /// <summary>
    /// Gets the horizontal relative alignment of the short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>RelativeAlignment value.</returns>
    public override PaletteRelativeAlign GetContentShortTextH(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentShortTextH(state);

    /// <summary>
    /// Gets the vertical relative alignment of the short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>RelativeAlignment value.</returns>
    public override PaletteRelativeAlign GetContentShortTextV(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentShortTextV(state);

    /// <summary>
    /// Gets the horizontal relative alignment of multiline short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>RelativeAlignment value.</returns>
    public override PaletteRelativeAlign GetContentShortTextMultiLineH(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentShortTextMultiLineH(state);

    /// <summary>
    /// Gets the first back color for the short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetContentShortTextColor1(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentShortTextColor1(state);

    /// <summary>
    /// Gets the second back color for the short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetContentShortTextColor2(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentShortTextColor2(state);

    /// <summary>
    /// Gets the color drawing style for the short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color drawing style.</returns>
    public override PaletteColorStyle GetContentShortTextColorStyle(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentShortTextColorStyle(state);

    /// <summary>
    /// Gets the color alignment for the short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color alignment style.</returns>
    public override PaletteRectangleAlign GetContentShortTextColorAlign(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentShortTextColorAlign(state);

    /// <summary>
    /// Gets the color background angle for the short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Angle used for color drawing.</returns>
    public override float GetContentShortTextColorAngle(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentShortTextColorAngle(state);

    /// <summary>
    /// Gets a background image for the short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image instance.</returns>
    public override Image? GetContentShortTextImage(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentShortTextImage(state);

    /// <summary>
    /// Gets the background image style.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image style value.</returns>
    public override PaletteImageStyle GetContentShortTextImageStyle(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentShortTextImageStyle(state);

    /// <summary>
    /// Gets the image alignment for the short text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image alignment style.</returns>
    public override PaletteRectangleAlign GetContentShortTextImageAlign(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentShortTextImageAlign(state);

    /// <summary>
    /// Gets the font for the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Font value.</returns>
    public override Font? GetContentLongTextFont(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentLongTextFont(state);

    /// <summary>
    /// Gets the font for the long text by generating a new font instance.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Font value.</returns>
    public override Font? GetContentLongTextNewFont(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentLongTextFont(state);

    /// <summary>
    /// Gets the rendering hint for the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>TextRenderingHint value.</returns>
    public override PaletteTextHint GetContentLongTextHint(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentLongTextHint(state);

    /// <summary>
    /// Gets the prefix drawing setting for long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>PaletteTextPrefix value.</returns>
    public override PaletteTextHotkeyPrefix GetContentLongTextPrefix(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentLongTextPrefix(state);

    /// <summary>
    /// Gets the flag indicating if multiline text is allowed for long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>InheritBool value.</returns>
    public override InheritBool GetContentLongTextMultiLine(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentLongTextMultiLine(state);

    /// <summary>
    /// Gets the text trimming to use for long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>PaletteTextTrim value.</returns>
    public override PaletteTextTrim GetContentLongTextTrim(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentLongTextTrim(state);

    /// <summary>
    /// Gets the horizontal relative alignment of the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>RelativeAlignment value.</returns>
    public override PaletteRelativeAlign GetContentLongTextH(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentLongTextH(state);

    /// <summary>
    /// Gets the vertical relative alignment of the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>RelativeAlignment value.</returns>
    public override PaletteRelativeAlign GetContentLongTextV(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentLongTextV(state);

    /// <summary>
    /// Gets the horizontal relative alignment of multiline long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>RelativeAlignment value.</returns>
    public override PaletteRelativeAlign GetContentLongTextMultiLineH(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentLongTextMultiLineH(state);

    /// <summary>
    /// Gets the first back color for the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetContentLongTextColor1(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentLongTextColor1(state);

    /// <summary>
    /// Gets the second back color for the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetContentLongTextColor2(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentLongTextColor2(state);

    /// <summary>
    /// Gets the color drawing style for the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color drawing style.</returns>
    public override PaletteColorStyle GetContentLongTextColorStyle(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentLongTextColorStyle(state);

    /// <summary>
    /// Gets the color alignment for the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color alignment style.</returns>
    public override PaletteRectangleAlign GetContentLongTextColorAlign(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentLongTextColorAlign(state);

    /// <summary>
    /// Gets the color background angle for the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Angle used for color drawing.</returns>
    public override float GetContentLongTextColorAngle(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentLongTextColorAngle(state);

    /// <summary>
    /// Gets a background image for the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image instance.</returns>
    public override Image? GetContentLongTextImage(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentLongTextImage(state);

    /// <summary>
    /// Gets the background image style for the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image style value.</returns>
    public override PaletteImageStyle GetContentLongTextImageStyle(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentLongTextImageStyle(state);

    /// <summary>
    /// Gets the image alignment for the long text.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Image alignment style.</returns>
    public override PaletteRectangleAlign GetContentLongTextImageAlign(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentLongTextImageAlign(state);

    /// <summary>
    /// Gets the padding between the border and content drawing.
    /// </summary>
    /// <param name="owningForm"></param>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Padding value.</returns>
    public override Padding GetBorderContentPadding(KryptonForm? owningForm, PaletteContentStyle style,
        PaletteState state)
        => GetPaletteContent(style, state).GetBorderContentPadding(owningForm, state);

    /// <summary>
    /// Gets the padding between adjacent content items.
    /// </summary>
    /// <param name="style">Content style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Integer value.</returns>
    public override int GetContentAdjacentGap(PaletteContentStyle style, PaletteState state)
        => GetPaletteContent(style, state).GetContentAdjacentGap(state);
    #endregion

    #region PaletteBase Metric

    /// <summary>
    /// Gets an integer metric value.
    /// </summary>
    /// <param name="owningForm"></param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <param name="metric">Requested metric.</param>
    /// <returns>Integer value.</returns>
    /// <inheritdoc />
    public override int GetMetricInt(KryptonForm? owningForm, PaletteState state, PaletteMetricInt metric) => metric switch
    {
        PaletteMetricInt.BarButtonEdgeInside or PaletteMetricInt.BarButtonEdgeOutside or PaletteMetricInt.CheckButtonGap or PaletteMetricInt.RibbonTabGap or PaletteMetricInt.DropDownArrowBaseSize => Navigator.StateCommon.Bar.GetMetricInt(owningForm, state, metric),
        PaletteMetricInt.HeaderButtonEdgeInsetPrimary => HeaderStyles.HeaderPrimary.StateCommon.GetMetricInt(owningForm, state, metric),
        PaletteMetricInt.HeaderButtonEdgeInsetSecondary => HeaderStyles.HeaderSecondary.StateCommon.GetMetricInt(owningForm, state, metric),
        PaletteMetricInt.HeaderButtonEdgeInsetDockInactive => HeaderStyles.HeaderDockInactive.StateCommon.GetMetricInt(owningForm, state, metric),
        PaletteMetricInt.HeaderButtonEdgeInsetDockActive => HeaderStyles.HeaderDockActive.StateCommon.GetMetricInt(owningForm, state, metric),
        PaletteMetricInt.HeaderButtonEdgeInsetForm => HeaderStyles.HeaderForm.StateCommon.GetMetricInt(owningForm, state, metric),
        PaletteMetricInt.HeaderButtonEdgeInsetFormRight => HeaderStyles.HeaderForm.StateCommon.GetMetricInt(owningForm, state, metric),
        PaletteMetricInt.HeaderButtonEdgeInsetCustom1 => HeaderStyles.HeaderCustom1.StateCommon.GetMetricInt(owningForm, state, metric),
        PaletteMetricInt.HeaderButtonEdgeInsetCustom2 => HeaderStyles.HeaderCustom2.StateCommon.GetMetricInt(owningForm, state, metric),
        PaletteMetricInt.HeaderButtonEdgeInsetCustom3 => HeaderStyles.HeaderCustom3.StateCommon.GetMetricInt(owningForm, state, metric),
        // Otherwise use base instance for the value instead
        _ => _redirector.GetMetricInt(owningForm, state, metric)
    };

    /// <summary>
    /// Gets a boolean metric value.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <param name="metric">Requested metric.</param>
    /// <returns>InheritBool value.</returns>
    public override InheritBool GetMetricBool(PaletteState state, PaletteMetricBool metric)
    {
        if (metric == PaletteMetricBool.HeaderGroupOverlay)
        {
            return HeaderGroup.StateCommon.GetMetricBool(state, metric);
        }

        // Otherwise use base instance for the value instead
        return _redirector.GetMetricBool(state, metric);
    }

    /// <summary>
    /// Gets a padding metric value.
    /// </summary>
    /// <param name="owningForm"></param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <param name="metric">Requested metric.</param>
    /// <returns>Padding value.</returns>
    public override Padding GetMetricPadding(KryptonForm? owningForm, PaletteState state,
        PaletteMetricPadding metric)
    {
        switch (metric)
        {
            case PaletteMetricPadding.BarPaddingTabs:
            case PaletteMetricPadding.BarPaddingInside:
            case PaletteMetricPadding.BarPaddingOutside:
            case PaletteMetricPadding.BarPaddingOnly:
            case PaletteMetricPadding.BarButtonPadding:
                return Navigator.StateCommon.Bar.GetMetricPadding(owningForm, state, metric);
            case PaletteMetricPadding.HeaderGroupPaddingPrimary:
            case PaletteMetricPadding.HeaderGroupPaddingSecondary:
            case PaletteMetricPadding.HeaderGroupPaddingDockInactive:
            case PaletteMetricPadding.HeaderGroupPaddingDockActive:
                return HeaderGroup.StateCommon.GetMetricPadding(owningForm, state, metric);
            case PaletteMetricPadding.HeaderButtonPaddingPrimary:
                return HeaderStyles.HeaderPrimary.StateCommon.GetMetricPadding(owningForm, state, metric);
            case PaletteMetricPadding.HeaderButtonPaddingSecondary:
                return HeaderStyles.HeaderSecondary.StateCommon.GetMetricPadding(owningForm, state, metric);
            case PaletteMetricPadding.HeaderButtonPaddingDockInactive:
                return HeaderStyles.HeaderDockInactive.StateCommon.GetMetricPadding(owningForm, state, metric);
            case PaletteMetricPadding.HeaderButtonPaddingDockActive:
                return HeaderStyles.HeaderDockActive.StateCommon.GetMetricPadding(owningForm, state, metric);
            case PaletteMetricPadding.HeaderButtonPaddingForm:
                return HeaderStyles.HeaderForm.StateCommon.GetMetricPadding(owningForm, state, metric);
            case PaletteMetricPadding.HeaderButtonPaddingCustom1:
                return HeaderStyles.HeaderCustom1.StateCommon.GetMetricPadding(owningForm, state, metric);
            case PaletteMetricPadding.HeaderButtonPaddingCustom2:
                return HeaderStyles.HeaderCustom2.StateCommon.GetMetricPadding(owningForm, state, metric);
            case PaletteMetricPadding.HeaderButtonPaddingCustom3:
                return HeaderStyles.HeaderCustom3.StateCommon.GetMetricPadding(owningForm, state, metric);
            case PaletteMetricPadding.SeparatorPaddingLowProfile:
                switch (state)
                {
                    case PaletteState.Disabled:
                        return SeparatorStyles.SeparatorLowProfile.StateDisabled.GetMetricPadding(owningForm, state, metric);
                    case PaletteState.Normal:
                        return SeparatorStyles.SeparatorLowProfile.StateNormal.GetMetricPadding(owningForm, state, metric);
                    case PaletteState.Tracking:
                        return SeparatorStyles.SeparatorLowProfile.StateTracking.GetMetricPadding(owningForm, state, metric);
                    case PaletteState.Pressed:
                        return SeparatorStyles.SeparatorLowProfile.StatePressed.GetMetricPadding(owningForm, state, metric);
                }
                break;
            case PaletteMetricPadding.SeparatorPaddingHighProfile:
            case PaletteMetricPadding.SeparatorPaddingHighInternalProfile:
                switch (state)
                {
                    case PaletteState.Disabled:
                        return SeparatorStyles.SeparatorHighProfile.StateDisabled.GetMetricPadding(owningForm, state, metric);
                    case PaletteState.Normal:
                        return SeparatorStyles.SeparatorHighProfile.StateNormal.GetMetricPadding(owningForm, state, metric);
                    case PaletteState.Tracking:
                        return SeparatorStyles.SeparatorHighProfile.StateTracking.GetMetricPadding(owningForm, state, metric);
                    case PaletteState.Pressed:
                        return SeparatorStyles.SeparatorHighProfile.StatePressed.GetMetricPadding(owningForm, state, metric);
                }
                break;
            case PaletteMetricPadding.SeparatorPaddingCustom1:
                switch (state)
                {
                    case PaletteState.Disabled:
                        return SeparatorStyles.SeparatorCustom1.StateDisabled.GetMetricPadding(owningForm, state, metric);
                    case PaletteState.Normal:
                        return SeparatorStyles.SeparatorCustom1.StateNormal.GetMetricPadding(owningForm, state, metric);
                    case PaletteState.Tracking:
                        return SeparatorStyles.SeparatorCustom1.StateTracking.GetMetricPadding(owningForm, state, metric);
                    case PaletteState.Pressed:
                        return SeparatorStyles.SeparatorCustom1.StatePressed.GetMetricPadding(owningForm, state, metric);
                }
                break;
            case PaletteMetricPadding.SeparatorPaddingCustom2:
                switch (state)
                {
                    case PaletteState.Disabled:
                        return SeparatorStyles.SeparatorCustom2.StateDisabled.GetMetricPadding(owningForm, state, metric);
                    case PaletteState.Normal:
                        return SeparatorStyles.SeparatorCustom2.StateNormal.GetMetricPadding(owningForm, state, metric);
                    case PaletteState.Tracking:
                        return SeparatorStyles.SeparatorCustom2.StateTracking.GetMetricPadding(owningForm, state, metric);
                    case PaletteState.Pressed:
                        return SeparatorStyles.SeparatorCustom2.StatePressed.GetMetricPadding(owningForm, state, metric);
                }
                break;
            case PaletteMetricPadding.SeparatorPaddingCustom3:
                switch (state)
                {
                    case PaletteState.Disabled:
                        return SeparatorStyles.SeparatorCustom3.StateDisabled.GetMetricPadding(owningForm, state, metric);
                    case PaletteState.Normal:
                        return SeparatorStyles.SeparatorCustom3.StateNormal.GetMetricPadding(owningForm, state, metric);
                    case PaletteState.Tracking:
                        return SeparatorStyles.SeparatorCustom3.StateTracking.GetMetricPadding(owningForm, state, metric);
                    case PaletteState.Pressed:
                        return SeparatorStyles.SeparatorCustom3.StatePressed.GetMetricPadding(owningForm, state, metric);
                }
                break;
        }

        // Otherwise use base instance for the value instead
        return _redirector.GetMetricPadding(owningForm, state, metric);
    }

    #endregion

    #region PaletteBase Images
    /// <summary>
    /// Gets a tree view image appropriate for the provided state.
    /// </summary>
    /// <param name="expanded">Is the node expanded</param>
    /// <returns>Appropriate image for drawing; otherwise null.</returns>
    public override Image? GetTreeViewImage(bool expanded) =>
        // Not found, then inherit from target
        (expanded ? Images.TreeView.Minus : Images.TreeView.Plus) ?? _redirector.GetTreeViewImage(expanded);

    /// <summary>
    /// Gets a property grid toolbar image.
    /// </summary>
    /// <param name="image">Which toolbar image is required.</param>
    /// <returns>Appropriate image for drawing; otherwise null.</returns>
    public override Image? GetPropertyGridImage(PropertyGridToolImage image)
    {
        Image? local = null;
        switch (image)
        {
            case PropertyGridToolImage.Alphabetical:
                local = Images.PropertyGrid.Alphabetical;
                break;
            case PropertyGridToolImage.Categorized:
                local = Images.PropertyGrid.Categorized;
                break;
            case PropertyGridToolImage.PropertyPages:
                local = Images.PropertyGrid.PropertyPages;
                break;
            case PropertyGridToolImage.Events:
                local = Images.PropertyGrid.Events;
                break;
        }

        return local ?? _redirector.GetPropertyGridImage(image);
    }

    /// <summary>
    /// Gets a sizing grip image appropriate for the provided orientation.
    /// </summary>
    /// <param name="isRtl">If Yes, request an RTL-oriented image; otherwise LTR.</param>
    /// <returns>Appropriate image for drawing; otherwise null.</returns>
    public override Image? GetSizeGripImage(RightToLeft isRtl)
    {
        // Currently no per-theme images exposed via Images; defer to base palette
        return _redirector.GetSizeGripImage(isRtl);
    }

    /// <summary>
    /// Gets a check box image appropriate for the provided state.
    /// </summary>
    /// <param name="enabled">Is the check box enabled.</param>
    /// <param name="checkState">Is the check box checked/unchecked/indeterminate.</param>
    /// <param name="tracking">Is the check box being hot tracked.</param>
    /// <param name="pressed">Is the check box being pressed.</param>
    /// <returns>Appropriate image for drawing; otherwise null.</returns>
    public override Image? GetCheckBoxImage(bool enabled, CheckState checkState, bool tracking, bool pressed)
    {
        Image? retImage = null;

        // Get the state specific image
        switch (checkState)
        {
            case CheckState.Unchecked:
                if (!enabled)
                {
                    retImage = Images.CheckBox.UncheckedDisabled;
                }
                else if (pressed)
                {
                    retImage = Images.CheckBox.UncheckedPressed;
                }
                else if (tracking)
                {
                    retImage = Images.CheckBox.UncheckedTracking;
                }
                else
                {
                    retImage = Images.CheckBox.UncheckedNormal;
                }

                break;
            case CheckState.Checked:
                if (!enabled)
                {
                    retImage = Images.CheckBox.CheckedDisabled;
                }
                else if (pressed)
                {
                    retImage = Images.CheckBox.CheckedPressed;
                }
                else if (tracking)
                {
                    retImage = Images.CheckBox.CheckedTracking;
                }
                else
                {
                    retImage = Images.CheckBox.CheckedNormal;
                }

                break;
            case CheckState.Indeterminate:
                if (!enabled)
                {
                    retImage = Images.CheckBox.IndeterminateDisabled;
                }
                else if (pressed)
                {
                    retImage = Images.CheckBox.IndeterminatePressed;
                }
                else if (tracking)
                {
                    retImage = Images.CheckBox.IndeterminateTracking;
                }
                else
                {
                    retImage = Images.CheckBox.IndeterminateNormal;
                }

                break;
        }

        // Use common image as the last resort
        retImage ??= Images.CheckBox.Common;

        // If nothing found then use the base palette
        return retImage ?? _redirector.GetCheckBoxImage(enabled, checkState, tracking, pressed);
    }

    /// <summary>
    /// Gets a check box image appropriate for the provided state.
    /// </summary>
    /// <param name="enabled">Is the radio button enabled.</param>
    /// <param name="checkState">Is the radio button checked.</param>
    /// <param name="tracking">Is the radio button being hot tracked.</param>
    /// <param name="pressed">Is the radio button being pressed.</param>
    /// <returns>Appropriate image for drawing; otherwise null.</returns>
    public override Image? GetRadioButtonImage(bool enabled, bool checkState, bool tracking, bool pressed)
    {
        Image? retImage;

        // Get the state specific image
        if (!checkState)
        {
            if (!enabled)
            {
                retImage = Images.RadioButton.UncheckedDisabled;
            }
            else if (pressed)
            {
                retImage = Images.RadioButton.UncheckedPressed;
            }
            else if (tracking)
            {
                retImage = Images.RadioButton.UncheckedTracking;
            }
            else
            {
                retImage = Images.RadioButton.UncheckedNormal;
            }
        }
        else
        {
            if (!enabled)
            {
                retImage = Images.RadioButton.CheckedDisabled;
            }
            else if (pressed)
            {
                retImage = Images.RadioButton.CheckedPressed;
            }
            else if (tracking)
            {
                retImage = Images.RadioButton.CheckedTracking;
            }
            else
            {
                retImage = Images.RadioButton.CheckedNormal;
            }
        }

        // Use common image as the last resort
        retImage ??= Images.RadioButton.Common;

        // If nothing found then use the base palette
        return retImage ?? _redirector.GetRadioButtonImage(enabled, checkState, tracking, pressed);
    }

    /// <summary>
    /// Gets a checked image appropriate for a context menu item.
    /// </summary>
    /// <returns>Appropriate image for drawing; otherwise null.</returns>
    public override Image? GetContextMenuCheckedImage()
    {
        var retImage = Images.ContextMenu.Checked;

        // If nothing found then use the base palette
        return retImage ?? _redirector.GetContextMenuCheckedImage();
    }

    /// <summary>
    /// Gets a indeterminate image appropriate for a context menu item.
    /// </summary>
    /// <returns>Appropriate image for drawing; otherwise null.</returns>
    public override Image? GetContextMenuIndeterminateImage()
    {
        var retImage = Images.ContextMenu.Indeterminate;

        // If nothing found then use the base palette
        return retImage ?? _redirector.GetContextMenuIndeterminateImage();
    }

    /// <summary>
    /// Gets an image indicating a sub-menu on a context menu item.
    /// </summary>
    /// <returns>Appropriate image for drawing; otherwise null.</returns>
    public override Image? GetContextMenuSubMenuImage()
    {
        var retImage = Images.ContextMenu.SubMenu;

        // If nothing found then use the base palette
        return retImage ?? _redirector.GetContextMenuSubMenuImage();
    }

    /// <summary>
    /// Gets a check box image appropriate for the provided state.
    /// </summary>
    /// <param name="button">Enum of the button to fetch.</param>
    /// <param name="state">State of the button to fetch.</param>
    /// <returns>Appropriate image for drawing; otherwise null.</returns>
    public override Image? GetGalleryButtonImage(PaletteRibbonGalleryButton button, PaletteState state)
    {
        Image? retImage = null;
        var images = button switch
        {
            PaletteRibbonGalleryButton.Up => Images.GalleryButtons.Up,
            PaletteRibbonGalleryButton.Down => Images.GalleryButtons.Down,
            _ => Images.GalleryButtons.DropDown //case PaletteRibbonGalleryButton.DropDown:
        };

        // Grab the state image from the compound object
        retImage = state switch
        {
            PaletteState.Disabled => images.Disabled,
            PaletteState.Normal => images.Normal,
            PaletteState.Tracking => images.Tracking,
            PaletteState.Pressed => images.Pressed,
            _ => retImage
        };

        // Use common image if the state specific image is not available
        retImage ??= images.Common;

        // If nothing found then use the base palette
        return retImage ?? _redirector.GetGalleryButtonImage(button, state);
    }
    #endregion

    #region PaletteBase ButtonSpec
    /// <summary>
    /// Gets the icon to display for the button.
    /// </summary>
    /// <param name="style">Style of button spec.</param>
    /// <returns>Icon value.</returns>
    public override Icon? GetButtonSpecIcon(PaletteButtonSpecStyle style)
        => GetPaletteButtonSpec(style).GetButtonSpecIcon(style);

    /// <summary>
    /// Gets the image to display for the button.
    /// </summary>
    /// <param name="style">Style of button spec.</param>
    /// <param name="state">State for which image is required.</param>
    /// <returns>Image value.</returns>
    public override Image? GetButtonSpecImage(PaletteButtonSpecStyle style, PaletteState state)
        => GetPaletteButtonSpec(style).GetButtonSpecImage(style, state);

    /// <summary>
    /// Gets the image transparent color.
    /// </summary>
    /// <param name="style">Style of button spec.</param>
    /// <returns>Color value.</returns>
    public override Color GetButtonSpecImageTransparentColor(PaletteButtonSpecStyle style)
        => GetPaletteButtonSpec(style).GetButtonSpecImageTransparentColor(style);

    /// <summary>
    /// Gets the short text to display for the button.
    /// </summary>
    /// <param name="style">Style of button spec.</param>
    /// <returns>String value.</returns>
    public override string GetButtonSpecShortText(PaletteButtonSpecStyle style)
        => GetPaletteButtonSpec(style).GetButtonSpecShortText(style);

    /// <summary>
    /// Gets the long text to display for the button.
    /// </summary>
    /// <param name="style">Style of button spec.</param>
    /// <returns>String value.</returns>
    public override string GetButtonSpecLongText(PaletteButtonSpecStyle style)
        => GetPaletteButtonSpec(style).GetButtonSpecLongText(style);

    /// <summary>
    /// Gets the tooltip title text to display for the button.
    /// </summary>
    /// <param name="style">Style of button spec.</param>
    /// <returns>String value.</returns>
    public override string GetButtonSpecToolTipTitle(PaletteButtonSpecStyle style)
        => GetPaletteButtonSpec(style).GetButtonSpecToolTipTitle(style);

    /// <summary>
    /// Gets the color to remap from the image to the container foreground.
    /// </summary>
    /// <param name="style">Style of button spec.</param>
    /// <returns>Color value.</returns>
    public override Color GetButtonSpecColorMap(PaletteButtonSpecStyle style)
        => GetPaletteButtonSpec(style).GetButtonSpecColorMap(style);

    /// <inheritdoc />
    public override Color GetButtonSpecColorTransparent(PaletteButtonSpecStyle style) => ThrowHelper.ThrowNotImplementedException<Color>();

    /// <summary>
    /// Gets the button style used for drawing the button.
    /// </summary>
    /// <param name="style">Style of button spec.</param>
    /// <returns>PaletteButtonStyle value.</returns>
    public override PaletteButtonStyle GetButtonSpecStyle(PaletteButtonSpecStyle style)
        => GetPaletteButtonSpec(style).GetButtonSpecStyle(style);

    /// <summary>
    /// Get the location for the button.
    /// </summary>
    /// <param name="style">Style of button spec.</param>
    /// <returns>HeaderLocation value.</returns>
    public override HeaderLocation GetButtonSpecLocation(PaletteButtonSpecStyle style)
        => GetPaletteButtonSpec(style).GetButtonSpecLocation(style);

    /// <summary>
    /// Gets the edge to position the button against.
    /// </summary>
    /// <param name="style">Style of button spec.</param>
    /// <returns>PaletteRelativeEdgeAlign value.</returns>
    public override PaletteRelativeEdgeAlign GetButtonSpecEdge(PaletteButtonSpecStyle style)
        => GetPaletteButtonSpec(style).GetButtonSpecEdge(style);

    /// <summary>
    /// Gets the button orientation.
    /// </summary>
    /// <param name="style">Style of button spec.</param>
    /// <returns>PaletteButtonOrientation value.</returns>
    public override PaletteButtonOrientation GetButtonSpecOrientation(PaletteButtonSpecStyle style)
        => GetPaletteButtonSpec(style).GetButtonSpecOrientation(style);
    #endregion

    #region PaletteBase RibbonGeneral
    /// <summary>
    /// Gets the ribbon shape that should be used.
    /// </summary>
    /// <returns>Ribbon shape value.</returns>
    public override PaletteRibbonShape GetRibbonShape()
        => GetPaletteRibbonGeneral().GetRibbonShape();

    /// <summary>
    /// Gets the text alignment for the ribbon context text.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Font value.</returns>
    public override PaletteRelativeAlign GetRibbonContextTextAlign(PaletteState state) => GetPaletteRibbonGeneral().GetRibbonContextTextAlign(state);

    /// <summary>
    /// Gets the font for the ribbon context text.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Font value.</returns>
    public override Font GetRibbonContextTextFont(PaletteState state)
        => GetPaletteRibbonGeneral().GetRibbonContextTextFont(state);

    /// <summary>
    /// Gets the color for the ribbon context text.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Font value.</returns>
    public override Color GetRibbonContextTextColor(PaletteState state)
        => GetPaletteRibbonGeneral().GetRibbonContextTextColor(state);

    /// <summary>
    /// Gets the dark disabled color used for ribbon glyphs.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetRibbonDisabledDark(PaletteState state)
        => GetPaletteRibbonGeneral(state).GetRibbonDisabledDark(state);

    /// <summary>
    /// Gets the light disabled color used for ribbon glyphs.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetRibbonDisabledLight(PaletteState state)
        => GetPaletteRibbonGeneral(state).GetRibbonDisabledLight(state);

    /// <summary>
    /// Gets the color for the drop arrow light.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetRibbonDropArrowLight(PaletteState state)
        => GetPaletteRibbonGeneral(state).GetRibbonDropArrowLight(state);

    /// <summary>
    /// Gets the color for the drop arrow dark.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetRibbonDropArrowDark(PaletteState state)
        => GetPaletteRibbonGeneral(state).GetRibbonDropArrowDark(state);

    /// <summary>
    /// Gets the color for the dialog launcher dark.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetRibbonGroupDialogDark(PaletteState state)
        => GetPaletteRibbonGeneral(state).GetRibbonGroupDialogDark(state);

    /// <summary>
    /// Gets the color for the dialog launcher light.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetRibbonGroupDialogLight(PaletteState state)
        => GetPaletteRibbonGeneral(state).GetRibbonGroupDialogLight(state);

    /// <summary>
    /// Gets the color for the group separator dark.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetRibbonGroupSeparatorDark(PaletteState state)
        => GetPaletteRibbonGeneral(state).GetRibbonGroupSeparatorDark(state);

    /// <summary>
    /// Gets the color for the group separator light.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetRibbonGroupSeparatorLight(PaletteState state)
        => GetPaletteRibbonGeneral(state).GetRibbonGroupSeparatorLight(state);

    /// <summary>
    /// Gets the color for the minimize bar dark.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetRibbonMinimizeBarDark(PaletteState state)
        => GetPaletteRibbonGeneral(state).GetRibbonMinimizeBarDark(state);

    /// <summary>
    /// Gets the color for the minimize bar light.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetRibbonMinimizeBarLight(PaletteState state)
        => GetPaletteRibbonGeneral(state).GetRibbonMinimizeBarLight(state);

    /// <summary>
    /// Gets the dark rafting color for the tab background.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetRibbonTabRowBackgroundGradientRaftingDark(PaletteState state) => GetPaletteRibbonGeneral(state).GetRibbonTabRowBackgroundGradientRaftingDark(state);

    /// <summary>
    /// Gets the light rafting color for the tab background.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetRibbonTabRowBackgroundGradientRaftingLight(PaletteState state) => GetPaletteRibbonGeneral(state).GetRibbonTabRowBackgroundGradientRaftingLight(state);

    /// <summary>
    /// Gets the solid color for the tab background.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetRibbonTabRowBackgroundSolidColor(PaletteState state) => GetPaletteRibbonGeneral(state).GetRibbonTabRowBackgroundSolidColor(state);

    /// <inheritdoc />
    public override Color GetRibbonTabRowGradientColor1(PaletteState state) =>
        GetPaletteRibbonGeneral(state).GetRibbonTabRowGradientColor1(state);

    /// <inheritdoc />
    public override Color GetRibbonFileAppTabBottomColor(PaletteState state) =>
        GetPaletteRibbonFileAppTab(state).GetRibbonFileAppTabBottomColor(state);

    /// <inheritdoc />
    public override Color GetRibbonFileAppTabTopColor(PaletteState state) =>
        GetPaletteRibbonFileAppTab(state).GetRibbonFileAppTabTopColor(state);

    /// <inheritdoc />
    public override Color GetRibbonFileAppTabTextColor(PaletteState state) =>
        GetPaletteRibbonFileAppTab(state).GetRibbonFileAppTabTextColor(state);

    /// <summary>
    /// Gets the font for the ribbon text.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Font value.</returns>
    public override Font GetRibbonTextFont(PaletteState state)
        => GetPaletteRibbonGeneral(state).GetRibbonTextFont(state);

    /// <inheritdoc />
    public override float GetRibbonTabRowGradientRaftingAngle(PaletteState state) =>
        GetPaletteRibbonGeneral(state).GetRibbonTabRowGradientRaftingAngle(state);

    /// <summary>
    /// Gets the rendering hint for the ribbon font.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>PaletteTextHint value.</returns>
    public override PaletteTextHint GetRibbonTextHint(PaletteState state)
        => GetPaletteRibbonGeneral(state).GetRibbonTextHint(state);

    /// <summary>
    /// Gets the color for the tab separator.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetRibbonTabSeparatorColor(PaletteState state)
        => GetPaletteRibbonGeneral(state).GetRibbonTabSeparatorColor(state);

    /// <summary>
    /// Gets the color for the tab context separators.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetRibbonTabSeparatorContextColor(PaletteState state) => GetPaletteRibbonGeneral(state).GetRibbonTabSeparatorContextColor(state);

    /// <summary>
    /// Gets the color for the extra QAT button dark content color.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetRibbonQATButtonDark(PaletteState state)
        => GetPaletteRibbonGeneral(state).GetRibbonQATButtonDark(state);

    /// <summary>
    /// Gets the color for the extra QAT button light content color.
    /// </summary>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetRibbonQATButtonLight(PaletteState state)
        => GetPaletteRibbonGeneral(state).GetRibbonQATButtonLight(state);
    #endregion

    #region PaletteBase RibbonBack
    /// <summary>
    /// Gets the method used to draw the background of a ribbon item.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>PaletteRibbonBackStyle value.</returns>
    public override PaletteRibbonColorStyle GetRibbonBackColorStyle(PaletteRibbonBackStyle style, PaletteState state)
        => GetPaletteRibbonBack(style, state).GetRibbonBackColorStyle(state);

    /// <summary>
    /// Gets the first background color for the ribbon item.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetRibbonBackColor1(PaletteRibbonBackStyle style, PaletteState state)
        => GetPaletteRibbonBack(style, state).GetRibbonBackColor1(state);

    /// <summary>
    /// Gets the second background color for the ribbon item.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetRibbonBackColor2(PaletteRibbonBackStyle style, PaletteState state)
        => GetPaletteRibbonBack(style, state).GetRibbonBackColor2(state);

    /// <summary>
    /// Gets the third background color for the ribbon item.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetRibbonBackColor3(PaletteRibbonBackStyle style, PaletteState state)
        => GetPaletteRibbonBack(style, state).GetRibbonBackColor3(state);

    /// <summary>
    /// Gets the fourth background color for the ribbon item.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetRibbonBackColor4(PaletteRibbonBackStyle style, PaletteState state)
        => GetPaletteRibbonBack(style, state).GetRibbonBackColor4(state);

    /// <summary>
    /// Gets the fifth background color for the ribbon item.
    /// </summary>
    /// <param name="style">Background style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetRibbonBackColor5(PaletteRibbonBackStyle style, PaletteState state)
        => GetPaletteRibbonBack(style, state).GetRibbonBackColor5(state);
    #endregion

    #region PaletteBase RibbonText
    /// <summary>
    /// Gets the tab color for the item text.
    /// </summary>
    /// <param name="style">Text style.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetRibbonTextColor(PaletteRibbonTextStyle style, PaletteState state)
        => GetPaletteRibbonText(style, state).GetRibbonTextColor(state);
    #endregion

    #region PaletteBase ElementColor
    /// <summary>
    /// Gets the first element color.
    /// </summary>
    /// <param name="element">Element for which color is required.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetElementColor1(PaletteElement element, PaletteState state) =>
        element switch
        {
            PaletteElement.TransferSpeedGraph => GetTransferSpeedGraphElementColor(1, state),
            PaletteElement.TransferProgressGraph => GetTransferProgressGraphElementColor(1, state),
            PaletteElement.TransferSpeedGraphCrest => GetTransferSpeedGraphCrestElementColor(state),
            PaletteElement.TransferProgressGraphCrest => GetTransferProgressGraphCrestElementColor(state),
            _ => GetTrackBar(element, state).GetElementColor1(state)
        };

    /// <summary>
    /// Gets the second element color.
    /// </summary>
    /// <param name="element">Element for which color is required.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetElementColor2(PaletteElement element, PaletteState state) =>
        element switch
        {
            PaletteElement.TransferSpeedGraph => GetTransferSpeedGraphElementColor(2, state),
            PaletteElement.TransferProgressGraph => GetTransferProgressGraphElementColor(2, state),
            PaletteElement.TransferSpeedGraphCrest => GetTransferSpeedGraphCrestElementColor(state),
            PaletteElement.TransferProgressGraphCrest => GetTransferProgressGraphCrestElementColor(state),
            _ => GetTrackBar(element, state).GetElementColor2(state)
        };

    /// <summary>
    /// Gets the third element color.
    /// </summary>
    /// <param name="element">Element for which color is required.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetElementColor3(PaletteElement element, PaletteState state) =>
        element switch
        {
            PaletteElement.TransferSpeedGraph => GetTransferSpeedGraphElementColor(3, state),
            PaletteElement.TransferProgressGraph => GetTransferProgressGraphElementColor(3, state),
            PaletteElement.TransferSpeedGraphCrest => GetTransferSpeedGraphCrestElementColor(state),
            PaletteElement.TransferProgressGraphCrest => GetTransferProgressGraphCrestElementColor(state),
            _ => GetTrackBar(element, state).GetElementColor3(state)
        };

    /// <summary>
    /// Gets the fourth element color.
    /// </summary>
    /// <param name="element">Element for which color is required.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetElementColor4(PaletteElement element, PaletteState state) =>
        element switch
        {
            PaletteElement.TransferSpeedGraph => GetTransferSpeedGraphElementColor(4, state),
            PaletteElement.TransferProgressGraph => GetTransferProgressGraphElementColor(4, state),
            PaletteElement.TransferSpeedGraphCrest => GetTransferSpeedGraphCrestElementColor(state),
            PaletteElement.TransferProgressGraphCrest => GetTransferProgressGraphCrestElementColor(state),
            _ => GetTrackBar(element, state).GetElementColor4(state)
        };

    /// <summary>
    /// Gets the fifth element color.
    /// </summary>
    /// <param name="element">Element for which color is required.</param>
    /// <param name="state">Palette value should be applicable to this state.</param>
    /// <returns>Color value.</returns>
    public override Color GetElementColor5(PaletteElement element, PaletteState state) =>
        element switch
        {
            PaletteElement.TransferSpeedGraph => GetTransferSpeedGraphElementColor(5, state),
            PaletteElement.TransferProgressGraph => GetTransferProgressGraphElementColor(5, state),
            PaletteElement.TransferSpeedGraphCrest => GetTransferSpeedGraphCrestElementColor(state),
            PaletteElement.TransferProgressGraphCrest => GetTransferProgressGraphCrestElementColor(state),
            _ => GetTrackBar(element, state).GetElementColor5(state)
        };

    #endregion

    #region Public Methods
    /// <summary>
    /// Suspend the notification of drawing updates when palette values are changed.
    /// </summary>
    /// <returns>New suspended count.</returns>
    public int SuspendUpdates()
        => ++_suspendCount;

    /// <summary>
    /// Resume the notification of drawing updates when palette values are changed.
    /// </summary>
    /// <returns>New suspended count; Updates only occur when the count reaches zero.</returns>
    public int ResumeUpdates()
        => ResumeUpdates(true);

    /// <summary>
    /// Resume the notification of drawing updates when palette values are changed.
    /// </summary>
    /// <param name="updateNow">Should an immediate drawing update occur.</param>
    /// <returns>New suspended count; Updates only occur when the count reaches zero.</returns>
    public int ResumeUpdates(bool updateNow)
    {
        // Never allow a negative count
        if (_suspendCount > 0)
        {
            _suspendCount--;

            // If an immediate drawing update is required and updates have just been enabled
            if (updateNow && _suspendCount == 0)
            {
                OnPalettePaint(this, new PaletteLayoutEventArgs(true, true));
                OnButtonSpecChanged(this, EventArgs.Empty);
                OnNeedPaint(this, new NeedLayoutEventArgs(true));
            }
        }

        return _suspendCount;
    }

    /// <summary>
    /// Reset all palettes values back to defaults.
    /// </summary>
    /// <param name="silent">Silent mode provides no user interface feedback.</param>
    public void ResetToDefaults(bool silent)
    {
        try
        {
            // Prevent lots of redraw events until all reset changes are completed
            SuspendUpdates();

            if (silent)
            {
                ResetOperation(null);
            }
            else if (this.InDesignMode())
            {
                // In design mode (e.g. VS designer), run synchronously to avoid PerformOperation
                // deadlock/freeze with ModalWaitDialog and worker thread (see issue #2927)
                ResetOperation(null);

                KryptonMessageBox.Show("Reset of palette is completed.",
                    "Palette Reset",
                    KryptonMessageBoxButtons.OK);
            }
            else
            {
                // Perform the reset operation on a separate worker thread
                CommonHelper.PerformOperation(ResetOperation!, null);

                KryptonMessageBox.Show("Reset of palette is completed.",
                    "Palette Reset",
                    KryptonMessageBoxButtons.OK);
            }
        }
        catch (Exception ex)
        {
            if (!silent)
            {
                KryptonMessageBox.Show($"Reset failed.\n\n Error:{ex.Message}",
                    "Palette Reset",
                    KryptonMessageBoxButtons.OK,
                    KryptonMessageBoxIcon.Error);
            }
        }
        finally
        {
            // Must match the SuspendUpdates even if exception occurs
            ResumeUpdates();
        }
    }

    /// <summary>
    /// Populate values from the base palette.
    /// </summary>
    /// <param name="silent">Silent mode provides no user interface feedback.</param>
    public void PopulateFromBase(bool silent)
    {
        try
        {
            // Prevent lots of redraw events until all reset changes are completed
            SuspendUpdates();

            if (silent)
            {
                PopulateFromBaseOperation(null);
            }
            else if (this.InDesignMode())
            {
                // In design mode (e.g. VS designer), run synchronously to avoid PerformOperation
                // deadlock/freeze with ModalWaitDialog and worker thread (see issue #2927)
                PopulateFromBaseOperation(null);

                KryptonMessageBox.Show("Relevant values have been populated.",
                    "Populate Values",
                    KryptonMessageBoxButtons.OK);
            }
            else
            {
                // Perform the reset operation on a separate worker thread
                CommonHelper.PerformOperation(PopulateFromBaseOperation!, null);

                KryptonMessageBox.Show("Relevant values have been populated.",
                    "Populate Values",
                    KryptonMessageBoxButtons.OK);
            }
        }
        catch (Exception ex)
        {
            if (!silent)
            {
                KryptonMessageBox.Show($"Reset failed.\n\n Error:{ex.Message}",
                    "Populate Values",
                    KryptonMessageBoxButtons.OK,
                    KryptonMessageBoxIcon.Error);
            }
        }
        finally
        {
            // Must match the SuspendUpdates even if exception occurs
            ResumeUpdates();
        }
    }

    /// <summary>
    /// Import palette settings from a palette file (<c>.kthemex</c> XML, <c>.xml</c>, or a KPLT container).
    /// </summary>
    /// <returns>Full path of imported filename; otherwise empty string.</returns>
    // ToDo V120 LTS: Drop .xml from Import remarks and dialogs. Keep sniffing XML content for .kthemex.
    public string Import(bool silent = false)
    {
        KryptonPaletteFile.EnsureShellAssociations();
        var paletteFileName = string.Empty;
        if (KryptonManager._globalUseKryptonFileDialogs)
        {
            using var kofd = new KryptonOpenFileDialog();
            kofd.CheckFileExists = true;
            kofd.CheckPathExists = true;
            kofd.DefaultExt = KryptonPaletteFile.Extension;
            kofd.Filter = KryptonPaletteFile.DialogFilter;
            kofd.Title = @"Load Custom Palette";

            if (kofd.ShowDialog() == DialogResult.OK)
            {
                paletteFileName = kofd.FileName;

                // Set the theme name to the file name
                //PaletteName = Path.GetFileNameWithoutExtension(paletteFileName);
            }
        }
        else
        {
            using var dialog = new OpenFileDialog();
            dialog.CheckFileExists = true;
            dialog.CheckPathExists = true;
            dialog.DefaultExt = KryptonPaletteFile.Extension;
            dialog.Filter = KryptonPaletteFile.DialogFilter;
            dialog.Title = @"Load Palette";

            // Get the actual file selected by the user
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                paletteFileName = dialog.FileName;

                // Set the theme name to the file name
                //PaletteName = Path.GetFileNameWithoutExtension(paletteFileName);
            }
        }
        if (!string.IsNullOrWhiteSpace(paletteFileName))
        {
            // Use the existing import overload that takes the target name
            paletteFileName = Import(paletteFileName, silent);
        }
        return paletteFileName;
    }

    /// <summary>Import palette settings from a palette file. For use with action list.</summary>
    /// <returns>Full path of imported filename; otherwise empty string.</returns>
    internal string ActionListImport(bool silent = false)
    {
        KryptonPaletteFile.EnsureShellAssociations();
        var paletteFileName = string.Empty;

        using var dialog = new OpenFileDialog();
        dialog.CheckFileExists = true;
        dialog.CheckPathExists = true;
        dialog.DefaultExt = KryptonPaletteFile.Extension;
        dialog.Filter = KryptonPaletteFile.DialogFilter;
        dialog.Title = @"Load Palette";

        // Get the actual file selected by the user
        if (dialog.ShowDialog() == DialogResult.OK)
        {
            paletteFileName = dialog.FileName;

            // Set the theme name to the file name
            //PaletteName = Path.GetFileNameWithoutExtension(paletteFileName);
        }

        if (!string.IsNullOrWhiteSpace(paletteFileName))
        {
            // Use the existing import overload that takes the target name
            paletteFileName = Import(paletteFileName, silent);
        }

        return paletteFileName;
    }

    /// <summary>
    /// Silent Import of palette settings from the specified file (<c>.kthemex</c> XML, <c>.xml</c>, or a KPLT container).
    /// </summary>
    /// <param name="filename">Filename to load.</param>
    /// <returns>Full path of imported filename; otherwise empty string.</returns>
    public string Import(string filename) => Import(filename, true);

    /// <summary>
    /// Import palette settings from the specified file (<c>.kthemex</c> XML, <c>.xml</c>, or a KPLT container)
    /// or from a folder that contains one palette file.
    /// </summary>
    /// <param name="filename">Filename or palette folder to load.</param>
    /// <param name="silent">True, silent mode provides user interface feedback from the palette import process. No messages when false.</param>
    /// <returns>Full path of imported filename; otherwise empty string.</returns>
    /// <exception>Thrown if failure to import</exception>
    public string Import(string filename, bool silent)
    {
        if (!string.IsNullOrWhiteSpace(filename) && Directory.Exists(filename))
        {
            return ImportFromDirectory(filename, themeName: null, silent);
        }

        if (!string.IsNullOrWhiteSpace(filename) && KryptonPaletteFile.IsDirectoryArchive(filename))
        {
            return ImportFromDirectoryArchive(filename, themeName: null, silent);
        }

        var resolved = KryptonPaletteFile.PromptLegacyXmlUpgrade(filename, silent);
        if (resolved == null)
        {
            return string.Empty;
        }

        filename = resolved;

        string? ret;

        try
        {
            // Prevent lots of redraw events until all loading completes
            SuspendUpdates();

            if (silent)
            {
                ret = ImportFromFile(filename) as string;
            }
            else
            {
                // Perform the import operation on a separate worker thread
                ret = CommonHelper.PerformOperation(ImportFromFile!, filename) as string;

                KryptonMessageBox.Show($"Import from file '{filename}' completed.",
                    @"Palette Import",
                    KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            if (!silent)
            {
                KryptonMessageBox.Show($"Import from file '{filename}' failed.\n\n Error:{ex.Message}",
                    @"Palette Import",
                    KryptonMessageBoxButtons.OK,
                    KryptonMessageBoxIcon.Error);
            }

            // Rethrow the exception
            throw;
        }
        finally
        {
            // Must match the SuspendUpdates even if exception occurs
            ResumeUpdates();
        }

        ret ??= string.Empty;

        // Set the file path
        //SetCustomisedKryptonPaletteFilePath(Path.GetFullPath(ret));

        // Use bundled name from file if present, otherwise fall back to filename
        //if (string.IsNullOrWhiteSpace(GetPaletteName()))
        //{
        //    // Set the theme name to the file name
        //    SetPaletteName(Path.GetFileName(ret));
        //}

        return ret;
    }

    /// <summary>
    /// Import one named theme from a <c>.ktheme</c> pack (or a single-theme file whose name matches).
    /// </summary>
    /// <param name="filename">Filename to load.</param>
    /// <param name="themeName">Theme name in the collection. Comparison is case-insensitive.</param>
    /// <returns>Full path of imported filename; otherwise empty string.</returns>
    public string Import(string filename, string themeName) => Import(filename, themeName, true);

    /// <summary>
    /// Import one named theme from a <c>.ktheme</c> pack, a palette folder, or a single-theme file whose name matches.
    /// A folder theme name is the relative path used by <see cref="KryptonPaletteFile.GetThemeNames"/>, with <c>/</c> separators.
    /// </summary>
    /// <param name="filename">Filename or palette folder to load.</param>
    /// <param name="themeName">Theme name in the collection or folder. Comparison is case-insensitive.</param>
    /// <param name="silent">True, silent mode provides user interface feedback from the palette import process. No messages when false.</param>
    /// <returns>Full path of imported filename; otherwise empty string.</returns>
    public string Import(string filename, string themeName, bool silent)
    {
        if (!string.IsNullOrWhiteSpace(filename) && Directory.Exists(filename))
        {
            return ImportFromDirectory(filename, themeName, silent);
        }

        if (!string.IsNullOrWhiteSpace(filename) && KryptonPaletteFile.IsDirectoryArchive(filename))
        {
            return ImportFromDirectoryArchive(filename, themeName, silent);
        }

        if (string.IsNullOrWhiteSpace(themeName))
        {
            return Import(filename, silent);
        }

        var resolved = KryptonPaletteFile.PromptLegacyXmlUpgrade(filename, silent);
        if (resolved == null)
        {
            return string.Empty;
        }

        filename = resolved;

        string? ret;

        try
        {
            SuspendUpdates();

            if (silent)
            {
                ret = ImportFromFile(new object[] { filename, themeName }) as string;
            }
            else
            {
                ret = CommonHelper.PerformOperation(ImportFromFile!,
                    new object[] { filename, themeName }) as string;

                KryptonMessageBox.Show($"Import from file '{filename}' ({themeName}) completed.",
                    @"Palette Import",
                    KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            if (!silent)
            {
                KryptonMessageBox.Show($"Import from file '{filename}' failed.\n\n Error:{ex.Message}",
                    @"Palette Import",
                    KryptonMessageBoxButtons.OK,
                    KryptonMessageBoxIcon.Error);
            }

            throw;
        }
        finally
        {
            ResumeUpdates();
        }

        return ret ?? string.Empty;
    }

    /// <summary>
    /// Import palette settings from the specified stream.
    /// </summary>
    /// <param name="stream">Stream that contains XML or a KPLT container.</param>
    public void Import(Stream stream) =>
        // By default, the import is silent
        Import(stream, true);

    /// <summary>
    /// Import one named theme from a KPLT pack stream.
    /// </summary>
    /// <param name="stream">Stream that contains XML or a KPLT container.</param>
    /// <param name="themeName">Theme name in the collection. Comparison is case-insensitive.</param>
    public void Import(Stream stream, string themeName) => Import(stream, themeName, true);

    /// <summary>
    /// Import one named theme from a KPLT pack stream.
    /// </summary>
    /// <param name="stream">Stream that contains XML or a KPLT container.</param>
    /// <param name="themeName">Theme name in the collection. Comparison is case-insensitive.</param>
    /// <param name="silent">Silent mode provides no user interface feedback.</param>
    public void Import(Stream stream, string themeName, bool silent)
    {
        if (string.IsNullOrWhiteSpace(themeName))
        {
            Import(stream, silent);
            return;
        }

        try
        {
            SuspendUpdates();

            KryptonPaletteBinaryPersistence.Import(this, stream, themeName);

            if (!silent)
            {
                KryptonMessageBox.Show(@"Import from stream completed.",
                    @"Palette Import",
                    KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            if (!silent)
            {
                KryptonMessageBox.Show($"Import from stream failed.\n\n Error:{ex.Message}",
                    @"Palette Import",
                    KryptonMessageBoxButtons.OK,
                    KryptonMessageBoxIcon.Error);
            }

            throw;
        }
        finally
        {
            ResumeUpdates();
        }
    }

    /// <summary>
    /// Import a palette - with auto upgrade - from the specified stream.
    /// Older XML (and compressed-XML <c>.ktheme</c>) is raised to
    /// <see cref="SharedStaticConstants.CURRENT_SUPPORTED_PALETTE_VERSION"/> before import.
    /// A KPLT container older than <see cref="KryptonPaletteFile.ContainerVersion"/> is imported
    /// in memory through that version's reader. The source is not rewritten;
    /// use <see cref="KryptonPaletteFile.UpgradeContainer(string)"/> to re-save the file.
    /// Native <c>.ktheme</c> must already be the current schema.
    /// </summary>
    /// <param name="stream">Stream that contains XML or a KPLT container. Needs to have settable <c>Position</c>.</param>
    /// <exception>Will be thrown if the palette cannot be transformed, or is incorrect</exception>
    public void ImportWithUpgrade(Stream stream)
    {
        try
        {
            // Prevent lots of redraw events until all loading completes
            SuspendUpdates();

            // A directory archive is a folder of the original files, not one palette payload.
            if (KryptonPaletteBinaryPersistence.TryGetContainerVersion(stream, out var archiveVersion)
                && archiveVersion == KryptonPaletteFile.DirectoryArchiveVersion)
            {
                var files = KryptonPaletteBinaryPersistence.ReadDirectoryArchive(stream, out _);
                KryptonPaletteFile.ImportArchivePayload(this, files, themeName: null);
                return;
            }

            // Raise older XML (and compressed-XML .ktheme) to the current schema before import.
            // Do not wait for ImportFromXmlDocument to throw: that path used to show the
            // version-mismatch dialog and swallow the exception, so Convert wrote an empty palette.
            if (KryptonPaletteBinaryPersistence.TryGetSchemaVersion(stream, out var schemaVersion)
                && schemaVersion < SharedStaticConstants.CURRENT_SUPPORTED_PALETTE_VERSION)
            {
                ImportUpgradedXml(stream, schemaVersion);
                return;
            }

            // Older container, current schema: the version's reader imports it. The file is not rewritten.
            // Idle while ContainerVersion is 1 (version 0 is rejected; version 1 is current).
            if (KryptonPaletteBinaryPersistence.TryGetContainerVersion(stream, out var containerVersion)
                && containerVersion >= 1
                && containerVersion < KryptonPaletteFile.ContainerVersion)
            {
                ImportFromStream(stream);
                return;
            }

            try
            {
                ImportFromStream(stream);
            }
            catch (ArgumentException aex) when (IsPaletteSchemaVersionException(aex))
            {
                CommonHelper.LogOutput(aex.Message);
                ImportUpgradedXml(stream, schemaVersion: 0);
            }
        }
        finally
        {
            // Must match the SuspendUpdates even if exception occurs
            ResumeUpdates();
        }
    }

    /// <summary>Upgrades the specified palette and upgrades it if needed.</summary>
    /// <param name="themeFilePath">The theme file path.</param>
    public void ImportWithUpgrade(string themeFilePath)
    {
        var resolved = KryptonPaletteFile.PromptLegacyXmlUpgrade(themeFilePath, silent: false);
        if (resolved == null)
        {
            return;
        }

        FileStream? stream = null;

        try
        {
            stream = new FileStream(path: resolved, mode: FileMode.Open);

            ImportWithUpgrade(stream);
        }
        catch (Exception e)
        {
            KryptonExceptionHandler.CaptureException(e);
        }
        finally
        {

            stream?.Close();

            stream?.Dispose();
        }
    }

    private void ImportUpgradedXml(Stream stream, int schemaVersion)
    {
        if (stream.CanSeek)
        {
            stream.Position = 0;
        }

        if (!KryptonPaletteBinaryPersistence.TryCopyXmlForUpgrade(stream, out var xmlStream))
        {
            var versionText = schemaVersion > 0 ? schemaVersion.ToString() : @"unknown";
            ThrowHelper.ThrowArgumentException(
                $"Version '{versionText}' number is incompatible, only version {SharedStaticConstants.CURRENT_SUPPORTED_PALETTE_VERSION} or above can be imported.\nUse the PaletteUpgradeTool from the Application tab of the KryptonExplorer to upgrade.");
        }

        using (xmlStream)
        {
            PerformUpgrade(xmlStream);
        }
    }

    private static bool IsPaletteSchemaVersionException(Exception ex) =>
        ex.Message.IndexOf(@"number is incompatible", StringComparison.Ordinal) >= 0;

    private void PerformUpgrade(Stream stream)
    {
        var doc = new XmlDocument();
        doc.Load(stream);

        var root = doc.SelectSingleNode(@"KryptonPalette") as XmlElement;
        if (root == null)
        {
            ThrowHelper.ThrowArgumentException(@"Root element must be called 'KryptonPalette'.");
        }

        var paletteName = root.HasAttribute(@"Name") ? root.GetAttribute(@"Name") : string.Empty;
        var version = 0;
        if (root.HasAttribute(nameof(Version)))
        {
            int.TryParse(root.GetAttribute(nameof(Version)), NumberStyles.Integer, CultureInfo.InvariantCulture,
                out version);
        }

        // CurrentSupportedPaletteSchema is the historical 19→20 map (PaletteMode aliases, Prefix type).
        // Schema 20 and 21 only need the Version attribute raised to the current persist version.
        if (version < 20)
        {
            var transformed = TransformWithCurrentPaletteSchema(doc.OuterXml);
            doc = new XmlDocument();
            using (var reader = new StringReader(transformed))
            {
                doc.Load(reader);
            }
            root = doc.SelectSingleNode(@"KryptonPalette") as XmlElement;
            if (root == null)
            {
                ThrowHelper.ThrowArgumentException(@"Root element must be called 'KryptonPalette'.");
            }

            if (!string.IsNullOrEmpty(paletteName) && !root.HasAttribute(@"Name"))
            {
                root.SetAttribute(@"Name", paletteName);
            }
        }

        root.SetAttribute(nameof(Version),
            SharedStaticConstants.CURRENT_SUPPORTED_PALETTE_VERSION.ToString());

        using var upgraded = new MemoryStream();
        doc.Save(upgraded);
        upgraded.Position = 0;
        ImportFromStream(upgraded);
    }

    private string TransformWithCurrentPaletteSchema(string xml)
    {
        using (var currentSupportedPaletteSchemaReader =
               new StreamReader(PaletteSchemaResources.CurrentSupportedPaletteSchema))
        {
            using (var xslTextReader = XmlReader.Create(currentSupportedPaletteSchemaReader))
            {
                var xslToXmlTransformer = new XmlTransformer();
                xslToXmlTransformer.Load(xslTextReader);
                return TransformXml(xslToXmlTransformer, xml);
            }
        }
    }

    /// <summary>
    /// Transforms the XML.
    /// </summary>
    /// <param name="transform">The transform.</param>
    /// <param name="xml">The XML.</param>
    /// <returns></returns>
    private string TransformXml(XmlTransformer transform, string xml)
    {
        using var reader = new StringReader(xml);
        using var writer = new StringWriter();
        using var xmlTextReader = new XmlTextReader(reader);
        using var xmlTextWriter = new XmlTextWriter(writer);
        xmlTextWriter.Formatting = Formatting.Indented;
        xmlTextWriter.Indentation = 4;

        transform.Transform(xmlTextReader, xmlTextWriter);

        return writer.ToString();
    }

    /// <summary>
    /// Import palette settings from the specified stream.
    /// </summary>
    /// <param name="stream">Stream that contains XML or a KPLT container.</param>
    /// <param name="silent">Silent mode provides no user interface feedback.</param>
    public void Import(Stream stream, bool silent)
    {
        try
        {
            // Prevent lots of redraw events until all loading completes
            SuspendUpdates();

            if (silent)
            {
                ImportFromStream(stream);
            }
            else
            {
                // Perform the import operation on a separate worker thread
                CommonHelper.PerformOperation(ImportFromStream!, stream);

                KryptonMessageBox.Show(@"Import completed with success.",
                    @"Palette Import",
                    KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            if (!silent)
            {
                KryptonMessageBox.Show($@"Import has failed.\n\n Error:{ex.Message}",
                    @"Palette Import",
                    KryptonMessageBoxButtons.OK,
                    KryptonMessageBoxIcon.Error);
            }

            // Rethrow the exception
            throw;
        }
        finally
        {
            // Must match the SuspendUpdates even if exception occurs
            ResumeUpdates();
        }
    }

    /// <summary>
    /// Import palette settings from the specified array of bytes.
    /// </summary>
    /// <param name="byteArray">ByteArray that was returning from exporting palette.</param>
    public void Import(byte[] byteArray) =>
        // By default, the import is silent
        Import(byteArray, true);

    /// <summary>
    /// Import palette settings from the specified array of bytes.
    /// </summary>
    /// <param name="byteArray">ByteArray that was returning from exporting palette.</param>
    /// <param name="silent">Silent mode provides no user interface feedback.</param>
    public void Import(byte[] byteArray, bool silent)
    {
        try
        {
            // Prevent lots of redraw events until all loading completes
            SuspendUpdates();

            if (silent)
            {
                ImportFromByteArray(byteArray);
            }
            else
            {
                // Perform the import operation on a separate worker thread
                CommonHelper.PerformOperation(ImportFromByteArray!, byteArray);

                KryptonMessageBox.Show(@"Import completed with success.",
                    @"Palette Import",
                    KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            if (!silent)
            {
                KryptonMessageBox.Show($@"Import has failed.\n\n Error:{ex.Message}",
                    @"Palette Import",
                    KryptonMessageBoxButtons.OK,
                    KryptonMessageBoxIcon.Error);
            }

            // Rethrow the exception
            throw;
        }
        finally
        {
            // Must match the SuspendUpdates even if exception occurs
            ResumeUpdates();
        }
    }

    /// <summary>
    /// Export palette settings to a user specified palette file.
    /// </summary>
    /// <returns>Full path of exported filename; otherwise empty string.</returns>
    public string? Export()
    {
        KryptonPaletteFile.EnsureShellAssociations();
        if (KryptonManager._globalUseKryptonFileDialogs)
        {
            using var ksfd = new KryptonSaveFileDialog();
            ksfd.OverwritePrompt = true;
            ksfd.DefaultExt = KryptonPaletteFile.Extension;
            ksfd.Filter = KryptonPaletteFile.DialogFilter;
            ksfd.Title = @"Save Palette As";

            if (ksfd.ShowDialog() == DialogResult.OK)
            {
                SetCustomisedKryptonPaletteFilePath(Path.GetFullPath(ksfd.FileName));

                // Set the theme name to the file name
                PaletteName = Path.GetFileNameWithoutExtension(ksfd.FileName);

                return Export(ksfd.FileName, true, false);
            }
        }
        else
        {
            using var dialog = new SaveFileDialog();
            dialog.OverwritePrompt = true;
            dialog.DefaultExt = KryptonPaletteFile.Extension;
            dialog.Filter = KryptonPaletteFile.DialogFilter;
            dialog.Title = @"Save Palette As";

            // Get the actual file selected by the user
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                SetCustomisedKryptonPaletteFilePath(Path.GetFullPath(dialog.FileName));

                // Set the theme name to the file name
                PaletteName = Path.GetFileNameWithoutExtension(dialog.FileName);

                // Use the existing export overload that takes the target name
                return Export(dialog.FileName, true, false);
            }
        }

        return string.Empty;
    }

    /// <summary>Export palette settings to a user specified palette file. For use with action list.</summary>
    /// <returns>Full path of exported filename; otherwise empty string.</returns>
    internal string? ActionListExport()
    {
        KryptonPaletteFile.EnsureShellAssociations();
        using var dialog = new SaveFileDialog();
        dialog.OverwritePrompt = true;
        dialog.DefaultExt = KryptonPaletteFile.Extension;
        dialog.Filter = KryptonPaletteFile.DialogFilter;
        dialog.Title = @"Save Palette As";

        // Get the actual file selected by the user
        if (dialog.ShowDialog() == DialogResult.OK)
        {
            SetCustomisedKryptonPaletteFilePath(Path.GetFullPath(dialog.FileName));

            // Set the theme name to the file name
            PaletteName = Path.GetFileNameWithoutExtension(dialog.FileName);

            // Use the existing export overload that takes the target name
            return Export(dialog.FileName, true, false);
        }

        return string.Empty;
    }

    /// <summary>
    /// Designer verb: convert an on-disk palette (legacy XML, <c>.kthemex</c>, or KPLT <c>.ktheme</c>)
    /// to a new file, then import the result into this instance.
    /// </summary>
    internal string ActionListConvert() => ConvertFile(silent: false);

    /// <summary>
    /// Rewrites a legacy <c>.xml</c> palette as <c>.kthemex</c> in the same folder and imports the result.
    /// The source file is left in place.
    /// </summary>
    /// <param name="sourcePath">Existing <c>.xml</c> palette file.</param>
    /// <param name="silent"><see langword="true"/> to omit the completion message box.</param>
    /// <returns>The full path of the written <c>.kthemex</c> file.</returns>
    /// <seealso cref="KryptonPaletteFile.UpgradeXmlToKthemex(string)"/>
    public string UpgradeXmlToKthemex(string sourcePath, bool silent = true)
    {
        var destination = KryptonPaletteFile.UpgradeXmlToKthemex(sourcePath);
        Import(destination, silent);
        return destination;
    }

    /// <summary>
    /// Rewrites a legacy <c>.xml</c> palette as <c>.kthemex</c> and imports the result.
    /// The source file is left in place.
    /// </summary>
    /// <param name="sourcePath">Existing <c>.xml</c> palette file.</param>
    /// <param name="destinationPath">File to create or overwrite. Must be <c>.kthemex</c>.</param>
    /// <param name="silent"><see langword="true"/> to omit the completion message box.</param>
    /// <returns>The full path of the written <c>.kthemex</c> file.</returns>
    /// <seealso cref="KryptonPaletteFile.UpgradeXmlToKthemex(string, string)"/>
    public string UpgradeXmlToKthemex(string sourcePath, string destinationPath, bool silent = true)
    {
        var destination = KryptonPaletteFile.UpgradeXmlToKthemex(sourcePath, destinationPath);
        Import(destination, silent);
        return destination;
    }

    /// <summary>
    /// Designer/runtime dialog: pick a legacy <c>.xml</c> palette, rewrite it as <c>.kthemex</c>
    /// beside the source, and import the result into this instance.
    /// </summary>
    /// <param name="silent"><see langword="true"/> to omit the completion message box.</param>
    /// <returns>The full path of the written <c>.kthemex</c> file; otherwise an empty string.</returns>
    // ToDo V120 LTS: Remove this .xml picker once XmlExtension is retired.
    public string UpgradeXmlToKthemex(bool silent = false)
    {
        KryptonPaletteFile.EnsureShellAssociations();

        using var open = new OpenFileDialog();
        open.CheckFileExists = true;
        open.CheckPathExists = true;
        open.DefaultExt = KryptonPaletteFile.XmlExtension;
        open.Filter = @"XML palette files (*.xml)|*.xml|All files (*.*)|*.*";
        open.Title = @"Upgrade XML Palette To .kthemex";

        if (open.ShowDialog() != DialogResult.OK)
        {
            return string.Empty;
        }

        var destination = UpgradeXmlToKthemex(open.FileName, silent: true);
        if (!silent)
        {
            KryptonMessageBox.Show($"Upgraded to file '{destination}'. The source .xml was left in place.",
                @"Palette Upgrade",
                KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Information);
        }

        return destination;
    }

    /// <summary>
    /// Designer verb: pick a legacy <c>.xml</c> palette, rewrite it as <c>.kthemex</c>, and import it.
    /// </summary>
    internal string ActionListUpgradeXml() => UpgradeXmlToKthemex(silent: false);

    /// <summary>
    /// Rewrites every Krypton palette <c>.xml</c> under <paramref name="directory"/> as <c>.kthemex</c>
    /// beside the source. Does not import into this instance.
    /// </summary>
    /// <param name="directory">Folder to scan.</param>
    /// <param name="searchSubdirectories">When <see langword="true"/>, include nested folders.</param>
    /// <param name="silent"><see langword="true"/> to omit the completion message box.</param>
    /// <returns>Converted paths, skipped non-palette XML, and per-file errors.</returns>
    /// <seealso cref="KryptonPaletteFile.UpgradeXmlToKthemexFromDirectory(string, bool)"/>
    // ToDo V120 LTS: Remove with XmlExtension.
    public KryptonPaletteDirectoryUpgradeResult UpgradeXmlToKthemexFromDirectory(string directory,
        bool searchSubdirectories = true,
        bool silent = true)
    {
        var result = KryptonPaletteFile.UpgradeXmlToKthemexFromDirectory(directory, searchSubdirectories);
        if (!silent)
        {
            ShowDirectoryUpgradeSummary(result);
        }

        return result;
    }

    /// <summary>
    /// Designer/runtime dialog: pick a folder of legacy <c>.xml</c> palettes and rewrite each as
    /// <c>.kthemex</c> beside the source (nested folders included). Does not import into this instance.
    /// </summary>
    /// <param name="silent"><see langword="true"/> to omit the completion message box.</param>
    /// <returns>The batch result, or <see cref="KryptonPaletteDirectoryUpgradeResult.Empty"/> when cancelled.</returns>
    // ToDo V120 LTS: Remove with XmlExtension.
    public KryptonPaletteDirectoryUpgradeResult UpgradeXmlToKthemexFromDirectory(bool silent = false)
    {
        using var folder = new KryptonFolderBrowserDialog();
        folder.Title = @"Upgrade folder .xml to .kthemex";

        if (folder.ShowDialog() != DialogResult.OK || string.IsNullOrWhiteSpace(folder.SelectedPath))
        {
            return KryptonPaletteDirectoryUpgradeResult.Empty;
        }

        return UpgradeXmlToKthemexFromDirectory(folder.SelectedPath, searchSubdirectories: true, silent);
    }

    /// <summary>
    /// Designer verb: pick a folder of legacy <c>.xml</c> palettes and rewrite each as <c>.kthemex</c>.
    /// </summary>
    internal KryptonPaletteDirectoryUpgradeResult ActionListUpgradeXmlDirectory() =>
        UpgradeXmlToKthemexFromDirectory(silent: false);

    private static void ShowDirectoryUpgradeSummary(KryptonPaletteDirectoryUpgradeResult result)
    {
        var icon = result.ErrorCount > 0 ? KryptonMessageBoxIcon.Warning : KryptonMessageBoxIcon.Information;
        KryptonMessageBox.Show(result.ToSummaryString(), @"Upgrade folder .xml to .kthemex",
            KryptonMessageBoxButtons.OK, icon);
    }

    /// <summary>
    /// Loads a palette file, applies the XML schema upgrade when needed, writes
    /// <paramref name="destinationPath"/>, and imports the result into this instance.
    /// Legacy <c>.xml</c> sources destined for <c>.kthemex</c> use
    /// <see cref="KryptonPaletteFile.UpgradeXmlToKthemex(string, string)"/>.
    /// </summary>
    /// <param name="sourcePath">Existing <c>.xml</c>, <c>.kthemex</c>, or KPLT <c>.ktheme</c> file.</param>
    /// <param name="destinationPath">File to create or overwrite.</param>
    /// <param name="silent"><see langword="true"/> to omit the import completion message box.</param>
    /// <returns>The full destination path.</returns>
    public string ConvertFile(string sourcePath, string destinationPath, bool silent = true)
    {
        var destIsKthemex = string.Equals(Path.GetExtension(destinationPath),
            @"." + KryptonPaletteFile.Extension,
            StringComparison.OrdinalIgnoreCase);
        var destination = KryptonPaletteFile.IsLegacyXmlExtension(sourcePath) && destIsKthemex
            ? KryptonPaletteFile.UpgradeXmlToKthemex(sourcePath, destinationPath)
            : KryptonPaletteFile.Convert(sourcePath, destinationPath);

        Import(destination, silent);
        return destination;
    }

    /// <summary>
    /// Designer/runtime dialog: convert an on-disk palette to a new file, then import the result.
    /// </summary>
    /// <param name="silent"><see langword="true"/> to omit the completion message box.</param>
    /// <returns>The full destination path; otherwise an empty string.</returns>
    public string ConvertFile(bool silent = false)
    {
        KryptonPaletteFile.EnsureShellAssociations();

        using var open = new OpenFileDialog();
        open.CheckFileExists = true;
        open.CheckPathExists = true;
        // ToDo V120 LTS: Default this open dialog to Extension (.kthemex) once .xml is retired.
        open.DefaultExt = KryptonPaletteFile.XmlExtension;
        open.Filter = KryptonPaletteFile.DialogFilter;
        open.Title = @"Convert Palette From";

        if (open.ShowDialog() != DialogResult.OK)
        {
            return string.Empty;
        }

        using var save = new SaveFileDialog();
        save.OverwritePrompt = true;
        save.DefaultExt = KryptonPaletteFile.Extension;
        save.Filter = KryptonPaletteFile.DialogFilter;
        save.Title = @"Convert Palette To";
        save.FileName = Path.GetFileNameWithoutExtension(open.FileName) + @"." + KryptonPaletteFile.Extension;

        if (save.ShowDialog() != DialogResult.OK)
        {
            return string.Empty;
        }

        var destination = ConvertFile(open.FileName, save.FileName, silent: true);
        if (!silent)
        {
            KryptonMessageBox.Show($"Converted to file '{destination}'.",
                @"Palette Convert",
                KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Information);
        }

        return destination;
    }

    /// <summary>
    /// Export palette settings to the specified file. <c>.kthemex</c> and <c>.xml</c> write XML;
    /// <c>.ktheme</c> writes the optional native persist stream.
    /// </summary>
    /// <param name="filename">Filename to create or overwrite.</param>
    /// <param name="ignoreDefaults">Should default values be exported.</param>
    /// <returns>Full path of exported filename; otherwise empty string.</returns>
    // ToDo V120 LTS: Stop writing .xml from path Export; FormatFromPath should not map .xml. Prefer .kthemex.
    public string? Export(string filename, bool ignoreDefaults)
        => Export(filename, ignoreDefaults, true);

    /// <summary>
    /// Export palette settings to the specified file. <c>.kthemex</c> and <c>.xml</c> write XML;
    /// <c>.ktheme</c> writes the optional native persist stream.
    /// </summary>
    /// <param name="filename">Filename to create or overwrite.</param>
    /// <param name="ignoreDefaults">Should default values be exported.</param>
    /// <param name="silent">Silent mode provides no user interface feedback.</param>
    /// <returns>Full path of exported filename; otherwise empty string.</returns>
    public string? Export(string filename, bool ignoreDefaults, bool silent)
        => Export(filename, ignoreDefaults, silent, KryptonPaletteFile.FormatFromPath(filename));

    /// <summary>
    /// Export palette settings to the specified file using an explicit persist format.
    /// </summary>
    /// <param name="filename">Filename to create or overwrite.</param>
    /// <param name="ignoreDefaults">Should default values be exported.</param>
    /// <param name="silent">Silent mode provides no user interface feedback.</param>
    /// <param name="format">XML, compressed-XML container, or native binary container.</param>
    /// <returns>Full path of exported filename; otherwise empty string.</returns>
    public string? Export(string filename, bool ignoreDefaults, bool silent, KryptonPaletteFileFormat format)
    {
        string? ret;

        try
        {
            // Prevent lots of redraw events until all saving completes
            SuspendUpdates();

            if (silent)
            {
                ret = ExportToFile(new object[] { filename, ignoreDefaults, format }) as string;
            }
            else
            {
                // Perform the import operation on a separate worker thread
                ret = CommonHelper.PerformOperation(ExportToFile!,
                    new object[] { filename, ignoreDefaults, format }) as string;

                KryptonMessageBox.Show($"Export to file '{filename}' completed.",
                    @"Palette Export",
                    KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            if (!silent)
            {
                KryptonMessageBox.Show($"Export to file '{filename}' failed.\n\n Error:{ex.Message}",
                    @"Palette Export",
                    KryptonMessageBoxButtons.OK,
                    KryptonMessageBoxIcon.Error);
            }

            // Rethrow the exception
            throw;
        }
        finally
        {
            // Must match the SuspendUpdates even if exception occurs
            ResumeUpdates();
        }

        return ret;
    }

    /// <summary>
    /// Export palette settings into a stream object as XML.
    /// </summary>
    /// <param name="stream">Destination stream for exporting.</param>
    /// <param name="ignoreDefaults">Should default values be exported.</param>
    /// <remarks>
    /// This overload always writes XML so existing callers keep their current bytes.
    /// Use <see cref="ExportPalette(Stream, KryptonPaletteFileFormat, bool)"/> for an optional KPLT container.
    /// </remarks>
    public void Export(Stream stream, bool ignoreDefaults) =>
        // By default, the export is silent
        Export(stream, ignoreDefaults, true);

    /// <summary>
    /// Export palette settings into a stream object.
    /// </summary>
    /// <param name="stream">Destination stream for exporting.</param>
    /// <param name="ignoreDefaults">Should default values be exported.</param>
    /// <param name="silent">Silent mode provides no user interface feedback.</param>
    public void Export(Stream stream, bool ignoreDefaults, bool silent)
    {
        try
        {
            // Prevent lots of redraw events until all saving completes
            SuspendUpdates();

            if (silent)
            {
                ExportToStream(new object[] { stream, ignoreDefaults });
            }
            else
            {
                // Perform the import operation on a separate worker thread
                CommonHelper.PerformOperation(ExportToStream!,
                    new object[] { stream, ignoreDefaults });

                KryptonMessageBox.Show(@"Export completed with success.",
                    @"Palette Export",
                    KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            if (!silent)
            {
                KryptonMessageBox.Show($@"Export has failed.\n\n Error:{ex.Message}",
                    @"Palette Export",
                    KryptonMessageBoxButtons.OK,
                    KryptonMessageBoxIcon.Error);
            }

            // Rethrow the exception
            throw;
        }
        finally
        {
            // Must match the SuspendUpdates even if exception occurs
            ResumeUpdates();
        }
    }

    /// <summary>
    /// Export palette settings into a stream using an explicit persist format.
    /// </summary>
    /// <param name="stream">Destination stream for exporting.</param>
    /// <param name="format">XML, compressed-XML container, or native binary container.</param>
    /// <param name="ignoreDefaults">Should default values be exported.</param>
    public void ExportPalette(Stream stream, KryptonPaletteFileFormat format, bool ignoreDefaults)
    {
        ThrowHelper.ThrowIfNull(stream);
        try
        {
            SuspendUpdates();
            KryptonPaletteBinaryPersistence.Export(this, stream, format, ignoreDefaults);
        }
        finally
        {
            ResumeUpdates();
        }
    }

    /// <summary>
    /// Import palette settings from a stream, sniffing XML versus a KPLT container.
    /// </summary>
    /// <param name="stream">Source stream. Prefer a seekable stream.</param>
    public void ImportPalette(Stream stream) => Import(stream, true);

    /// <summary>
    /// Export palette settings into an array of bytes.
    /// </summary>
    /// <param name="ignoreDefaults">Should default values be exported.</param>
    public byte[]? Export(bool ignoreDefaults)
        => Export(ignoreDefaults, true);

    /// <summary>
    /// Export palette settings into an array of bytes.
    /// </summary>
    /// <param name="ignoreDefaults">Should default values be exported.</param>
    /// <param name="silent">Silent mode provides no user interface feedback.</param>
    public byte[]? Export(bool ignoreDefaults, bool silent)
    {
        byte[]? ret;

        try
        {
            // Prevent lots of redraw events until all saving completes
            SuspendUpdates();

            if (silent)
            {
                ret = ExportToByteArray(new object[] { ignoreDefaults }) as byte[];
            }
            else
            {
                // Perform the import operation on a separate worker thread
                ret = CommonHelper.PerformOperation(ExportToByteArray!,
                    new object[] { ignoreDefaults }) as byte[];

                KryptonMessageBox.Show(@"Export completed with success.",
                    @"Palette Export",
                    KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            if (!silent)
            {
                KryptonMessageBox.Show($@"Export has failed.\n\n Error:{ex.Message}",
                    @"Palette Export",
                    KryptonMessageBoxButtons.OK,
                    KryptonMessageBoxIcon.Error);
            }

            // Rethrow the exception
            throw;
        }
        finally
        {
            // Must match the SuspendUpdates even if exception occurs
            ResumeUpdates();
        }

        return ret;
    }
    #endregion

    #region Public Properties

    /// <summary>
    /// Should any of these global values be serialised
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsDefault => !(ShouldSerializeCustomisedKryptonPaletteFilePath()
                               || ShouldSerializePaletteName()
                               || ShouldSerializeBasePaletteMode()
                               || ShouldSerializeBasePalette()
                               || ShouldSerializeBaseRendererMode()
                               || ShouldSerializeBaseRenderer()
        );

    /// <summary>
    /// Reset global values to default.
    /// </summary>
    public void Reset()
    {
        ResetCustomisedKryptonPaletteFilePath();
        ResetPaletteName();
        ResetBasePaletteMode();
        ResetBasePalette();
        ResetBaseRendererMode();
        ResetBaseRenderer();
    }


    /// <summary>Gets the customised Krypton palette file path.</summary>
    [KryptonPersist(false, false)]
    [Category(@"Miscellaneous")]
    [Description(@"Gets the customised Krypton palette file path.")]
    [DefaultValue("")]
    [Browsable(false)]
    public string CustomisedKryptonPaletteFilePath { get; private set; }

    private bool ShouldSerializeCustomisedKryptonPaletteFilePath() => !string.IsNullOrWhiteSpace(CustomisedKryptonPaletteFilePath);
    private void ResetCustomisedKryptonPaletteFilePath() => CustomisedKryptonPaletteFilePath = string.Empty;

    /// <summary>Gets the palette name.</summary>
    [KryptonPersist(false, false),
     Category(@"Miscellaneous"),
     Description(@"Gets the palette name."),
     DefaultValue("")]
    public string? PaletteName { get; private set; }

    private bool ShouldSerializePaletteName() => !string.IsNullOrWhiteSpace(PaletteName);
    private void ResetPaletteName() => PaletteName = string.Empty;

    /// <summary>
    /// Gets or sets an optional preview image for this palette (recommended
    /// <see cref="KryptonPaletteFile.RecommendedThumbnailSize"/> square PNG).
    /// </summary>
    /// <remarks>
    /// Persists in <c>.kthemex</c> / XML as a base64 PNG in the image cache, and in native <c>.ktheme</c>.
    /// Older toolkits skip the property. Collection files also store a trailing thumbnail catalog for fast
    /// listing without a full import. Selectors, <see cref="KryptonThemeListView"/>, the collection editor, and file-system icons
    /// show the preview with the Stable Kr tile as a corner overlay; files without a preview use the Kr tile alone.
    /// </remarks>
    [KryptonPersist(false, false)]
    [Category(@"Visuals")]
    [Description(@"Optional preview image shown by palette file selectors.")]
    [DefaultValue(null)]
    public Image? Thumbnail { get; set; }

    private bool ShouldSerializeThumbnail() => Thumbnail != null;

    private void ResetThumbnail() => Thumbnail = null;

    /// <summary>
    /// Gets or sets the builtin palette used to inherit unset colours and styles from.
    /// </summary>
    /// <remarks>
    /// Changing this value updates <see cref="BasePalette"/> and the inherited
    /// <see cref="ColorTable"/>. To inherit from another <see cref="KryptonCustomPaletteBase"/>,
    /// assign that instance to <see cref="BasePalette"/> instead.
    /// </remarks>
    [KryptonPersist(false, false)]
    [Category(@"Visuals")]
    [Description(@"Base palette used to inherit from.")]
    [DefaultValue(ToolkitStaticConstants.GLOBAL_DEFAULT_PALETTE_MODE)]
    [RefreshProperties(RefreshProperties.All)]
    public PaletteMode BasePaletteMode
    {
        get => _basePaletteMode;

        set
        {
            if (_basePaletteMode != value)
            {
                // Action depends on new value
                if (value == PaletteMode.Custom)
                {
                    // Do nothing, you must assign a palette to the
                    // 'BasePalette' property in order to get the custom mode
                    return;
                }

                // Cache the original values
                PaletteMode tempMode = _basePaletteMode;
                PaletteBase? tempPalette = _basePalette;

                // Use the new value
                _basePaletteMode = value;
                _basePalette = KryptonManager.GetPaletteForMode(_basePaletteMode);

                // If the new value creates a circular reference
                if (HasCircularReference())
                {
                    // Restore the original values
                    _basePaletteMode = tempMode;
                    _basePalette = tempPalette;

                    ThrowHelper.ThrowArgumentOutOfRangeException(nameof(value), @"Cannot use palette that would create a circular reference");
                }

                // Restore the original base palette as 'SetPalette' will not
                // work correctly unless it still has the old value in place
                _basePalette = tempPalette;

                // Get a reference to the standard palette from its name
                SetPalette(KryptonManager.GetPaletteForMode(_basePaletteMode));

                // Fire events to indicate a change in palette values
                OnBasePaletteChanged(this, EventArgs.Empty);
                OnBaseRendererChanged(this, EventArgs.Empty);
                OnButtonSpecChanged(this, EventArgs.Empty);
                OnPalettePaint(this, new PaletteLayoutEventArgs(true, true));
            }
        }
    }

    private bool ShouldSerializeBasePaletteMode() => BasePaletteMode != ThemeManager.DefaultGlobalPalette;

    private void ResetBasePaletteMode() => BasePaletteMode = ThemeManager.DefaultGlobalPalette;

    /// <summary>
    /// Gets and sets the KryptonPalette used to inherit from.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"KryptonPalette used to inherit from.")]
    [DefaultValue(null)]
    [RefreshProperties(RefreshProperties.All)]
    public PaletteBase? BasePalette
    {
        get => _basePalette;

        set
        {
            // Only interested in changes of value
            if (_basePalette != value)
            {
                // Store the original values
                PaletteMode tempMode = _basePaletteMode;
                PaletteBase? tempPalette = _basePalette;

                // Builtin instances keep their catalog mode so the designer persists BasePaletteMode
                // instead of Custom. Another KryptonCustomPaletteBase still maps to Custom.
                _basePaletteMode = value == null
                    ? ThemeManager.DefaultGlobalPalette
                    : KryptonManager.GetModeForPalette(value);
                _basePalette = value;

                if (HasCircularReference())
                {
                    // Put back the original palette details
                    _basePaletteMode = tempMode;
                    _basePalette = tempPalette;

                    ThrowHelper.ThrowArgumentOutOfRangeException(nameof(value), @"Cannot use palette that would create a circular reference");
                }
                else
                {
                    // Restore the original base palette as 'SetPalette' will not
                    // work correctly unless it still has the old value in place
                    _basePalette = tempPalette;
                }

                // If no custom palette is required
                if (value == null)
                {
                    // Get the appropriate palette for the global mode
                    SetPalette(KryptonManager.GetPaletteForMode(_basePaletteMode));
                }
                else
                {
                    // Use the provided palette value
                    SetPalette(value);
                }

                // Indicate the palette values have changed
                OnBasePaletteChanged(this, EventArgs.Empty);
                OnBaseRendererChanged(this, EventArgs.Empty);
                OnUseThemeFormChromeBorderWidthChanged(this, EventArgs.Empty);
                OnButtonSpecChanged(this, EventArgs.Empty);
                OnPalettePaint(this, new PaletteLayoutEventArgs(true, true));
            }
        }
    }

    private bool ShouldSerializeBasePalette() => BasePaletteMode == PaletteMode.Custom && BasePalette != null;
    private void ResetBasePalette() => BasePalette = null;

    /// <summary>
    /// Gets or sets the renderer used for drawing the palette.
    /// </summary>
    [KryptonPersist(false, false)]
    [Category(@"Visuals")]
    [Description(@"Renderer used to inherit from.")]
    [DefaultValue(RendererMode.Inherit)]
    public RendererMode BaseRenderMode
    {
        get => _baseRenderMode;

        set
        {
            if (_baseRenderMode != value)
            {
                // Action depends on new value
                switch (value)
                {
                    case RendererMode.Custom:
                        // Do nothing, you must assign a palette to the
                        // 'Palette' property in order to get the custom mode
                        break;
                    default:
                        // Use the new value
                        _baseRenderMode = value;

                        // If inheriting then we do not need a base renderer
                        _baseRenderer = value == RendererMode.Inherit
                            ? null
                            : KryptonManager.GetRendererForMode(_baseRenderMode);

                        // Fire events to indicate a change in palette values
                        // (because renderer has changed the palette need redrawing)
                        OnBaseRendererChanged(this, EventArgs.Empty);
                        OnButtonSpecChanged(this, EventArgs.Empty);
                        OnPalettePaint(this, new PaletteLayoutEventArgs(true, true));
                        break;
                }
            }
        }
    }

    private bool ShouldSerializeBaseRendererMode() => BaseRenderMode != RendererMode.Inherit;
    private void ResetBaseRendererMode() => BaseRenderMode = RendererMode.Inherit;

    /// <summary>
    /// Gets and sets the custom renderer to be used with this palette.
    /// </summary>
    [Category(@"Visuals")]
    [Description(@"Custom renderer to be used with this palette.")]
    [DefaultValue(null)]
    public IRenderer? BaseRenderer
    {
        get => _baseRenderer;

        set
        {
            // Only interested in changes of value
            if (_baseRenderer != value)
            {
                // Find the new renderer mode based on the incoming value
                _baseRenderMode = value == null ? RendererMode.Inherit : RendererMode.Custom;
                _baseRenderer = value;

                // Fire events to indicate a change in palette values
                // (because renderer has changed the palette need redrawing)
                OnBaseRendererChanged(this, EventArgs.Empty);
                OnButtonSpecChanged(this, EventArgs.Empty);
                OnPalettePaint(this, new PaletteLayoutEventArgs(true, true));
            }
        }
    }
    private bool ShouldSerializeBaseRenderer() => BaseRenderer != null;
    private void ResetBaseRenderer() => BaseRenderer = null;

    /// <summary>
    /// Gets access to the color table instance.
    /// </summary>
    /// <remarks>
    /// Resolved colours inherit from the current <see cref="BasePalette"/>. Override
    /// individual entries through <see cref="ToolMenuStatus"/>; this property is not serialized.
    /// </remarks>
    [Category(@"Visuals")]
    [Description(@"Inherited tool, menu and status strip colours from the base palette. Override individual colours via ToolMenuStatus.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [EditorBrowsable(EditorBrowsableState.Advanced)]
    public override KryptonColorTable ColorTable => ToolMenuStatus.InternalKCT;

    /// <inheritdoc />
    [Browsable(false)]
    [DisallowNull]
    public new Font BaseFont
    {
        get => _basePalette!.BaseFont;
        set => _basePalette!.BaseFont = value;
    }

    private new void ResetBaseFont() => _basePalette!.ResetBaseFont();
    private new bool ShouldSerializeBaseFont() => _basePalette!.ShouldSerializeBaseFont();

    /// <inheritdoc />
    [Browsable(false)]
    [DisallowNull]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new string ThemeName
    {
        get => _basePalette!.ThemeName;
        set => _basePalette!.ThemeName = value;
    }

    /// <inheritdoc />
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new BasePaletteType BasePaletteType
    {
        get => _basePalette!.BasePaletteType;
        set => _basePalette!.BasePaletteType = value;
    }
    #endregion

    #region Protected
    /// <summary>
    /// Gets access to the need paint delegate.
    /// </summary>
    protected NeedPaintHandler NeedPaintDelegate => _needPaintDelegate;

    /// <summary>
    /// Raises the PalettePaint event.
    /// </summary>
    /// <param name="sender">Source of the event.</param>
    /// <param name="e">An PaintLayoutEventArgs containing event data.</param>
    protected override void OnPalettePaint(object? sender, PaletteLayoutEventArgs e)
    {
        // Can only generate change events if not suspended
        if (_suspendCount == 0)
        {
            base.OnPalettePaint(this, e);
        }
    }

    /// <summary>
    /// Raises the UseThemeFormChromeBorderWidthChanged event.
    /// </summary>
    /// <param name="sender">Source of the event.</param>
    /// <param name="e">An EventArgs containing event data.</param>
    protected override void OnUseThemeFormChromeBorderWidthChanged(object sender, EventArgs e)
    {
        // Can only generate change events if not suspended
        if (_suspendCount == 0)
        {
            base.OnUseThemeFormChromeBorderWidthChanged(this, e);
        }
    }

    /// <summary>
    /// Raises the BasePaletteChanged event.
    /// </summary>
    /// <param name="sender">Source of the event.</param>
    /// <param name="e">An EventArgs containing event data.</param>
    protected override void OnBasePaletteChanged(object? sender, EventArgs e)
    {
        // Can only generate change events if not suspended
        if (_suspendCount == 0)
        {
            base.OnBasePaletteChanged(this, e);
        }
    }

    /// <summary>
    /// Raises the BaseRendererChanged event.
    /// </summary>
    /// <param name="sender">Source of the event.</param>
    /// <param name="e">An EventArgs containing event data.</param>
    protected override void OnBaseRendererChanged(object? sender, EventArgs e)
    {
        // Can only generate change events if not suspended
        if (_suspendCount == 0)
        {
            base.OnBaseRendererChanged(this, e);
        }
    }

    /// <summary>
    /// Raises the ButtonSpecChanged event.
    /// </summary>
    /// <param name="sender">Source of the event.</param>
    /// <param name="e">An EventArgs containing event data.</param>
    protected override void OnButtonSpecChanged(object? sender, EventArgs e)
    {
        // Can only generate change events if not suspended
        if (_suspendCount == 0)
        {
            base.OnButtonSpecChanged(this, e);
        }
    }
    #endregion

        #region Internal
        internal bool HasCircularReference()
        {
            // Use a dictionary as a set to check for existence
            var paletteSet = new Dictionary<PaletteBase, bool>();

            // Start processing from ourself upwards
            PaletteBase? palette = this;

            // Keep searching until no more palettes found
            while (palette != null)
            {
                // If the palette has already been encountered then it is a circular reference
                if (paletteSet.ContainsKey(palette))
                {
                    return true;
                }
                else
                {
                    // Otherwise, add to the set
                    paletteSet.Add(palette, true);
                    // Cast to correct type

                    // If this is a KryptonPalette instance
                    if (palette is KryptonCustomPaletteBase owner)
                    {
                        // Get the next palette up in hierarchy
                        palette = owner.BasePaletteMode switch
                        {
                            PaletteMode.Custom => owner.BasePalette,
                            PaletteMode.Global => KryptonManager.CurrentGlobalPalette,
                            _ => null
                        };
                    }
                    else
                    {
                        palette = null;
                    }
                }
            }

            // No circular reference encountered
            return false;
        }
        #endregion

    #region Implementation Persistence, Used by threading
    private object? ResetOperation(object? parameter)
    {
        // Use reflection to reset the palette hierarchy
        ResetObjectToDefault(this, false);
        return null;
    }

    private object? PopulateFromBaseOperation(object? parameter)
    {
        // Always reset all the values first
        ResetObjectToDefault(this, true);

        // Ask each part of the palette to populate itself
        ButtonStyles.PopulateFromBase(Common);
        CalendarDay.PopulateFromBase();
        ButtonSpecs.PopulateFromBase();
        ControlStyles.PopulateFromBase(Common);
        ContextMenu.PopulateFromBase(Common);
        DragDrop.PopulateFromBase();
        SpellCheck.PopulateFromBase();
        FormStyles.PopulateFromBase(Common);
        GridStyles.PopulateFromBase(Common);
        HeaderStyles.PopulateFromBase(Common);
        HeaderGroup.PopulateFromBase();
        Images.PopulateFromBase();
        InputControlStyles.PopulateFromBase(Common);
        LabelStyles.PopulateFromBase(Common);
        Navigator.PopulateFromBase();
        PanelStyles.PopulateFromBase(Common);
        Ribbon.PopulateFromBase();
        SeparatorStyles.PopulateFromBase(Common);
        TabStyles.PopulateFromBase(Common);
        TrackBar.PopulateFromBase();
        ToolMenuStatus.PopulateFromBase();
        CueHintText.PopulateFromBase(PaletteState.Normal);

        return null;
    }

    private string ImportFromDirectoryArchive(string archivePath, string? themeName, bool silent)
    {
        var temp = KryptonPaletteFile.MaterializeDirectoryArchive(archivePath);
        try
        {
            ImportFromDirectory(temp, themeName, silent: true);
            if (!silent)
            {
                var label = string.IsNullOrWhiteSpace(themeName)
                    ? archivePath
                    : archivePath + @" (" + themeName + @")";
                KryptonMessageBox.Show($"Import from file '{label}' completed.",
                    @"Palette Import",
                    KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Information);
            }

            return Path.GetFullPath(archivePath);
        }
        catch (Exception ex)
        {
            if (!silent)
            {
                KryptonMessageBox.Show($"Import from file '{archivePath}' failed.\n\n Error:{ex.Message}",
                    @"Palette Import",
                    KryptonMessageBoxButtons.OK,
                    KryptonMessageBoxIcon.Error);
            }

            throw;
        }
        finally
        {
            KryptonPaletteFile.DeleteMaterializedDirectory(temp);
        }
    }

    private string ImportFromDirectory(string directory, string? themeName, bool silent)
    {
        string ret;
        try
        {
            SuspendUpdates();
            ret = KryptonPaletteFile.ImportDirectoryPackage(this, directory, themeName);
            if (!silent)
            {
                var label = string.IsNullOrWhiteSpace(themeName)
                    ? directory
                    : directory + @" (" + themeName + @")";
                KryptonMessageBox.Show($"Import from file '{label}' completed.",
                    @"Palette Import",
                    KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            if (!silent)
            {
                KryptonMessageBox.Show($"Import from file '{directory}' failed.\n\n Error:{ex.Message}",
                    @"Palette Import",
                    KryptonMessageBoxButtons.OK,
                    KryptonMessageBoxIcon.Error);
            }

            throw;
        }
        finally
        {
            ResumeUpdates();
        }

        return ret;
    }

    private object? ImportFromFile([DisallowNull] object? parameter)
    {
        string? filename = null;
        string? themeName = null;

        switch (parameter)
        {
            case string path:
                filename = path;
                break;
            case object[] { Length: > 0 } args:
                filename = args[0] as string;
                if (args.Length > 1)
                {
                    themeName = args[1] as string;
                }

                break;
        }

        if (string.IsNullOrWhiteSpace(filename))
        {
            return null;
        }

        if (!File.Exists(filename))
        {
            ThrowHelper.ThrowArgumentException(@"Provided file does not exist.", nameof(parameter));
        }

        using var stream = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.Read);
        KryptonPaletteBinaryPersistence.Import(this, stream, themeName);

        return filename;
    }

    private object? ImportFromStream([DisallowNull] object? parameter)
    {
        // Cast to correct type
        if (parameter is not Stream stream)
        {
            return null;
        }

        KryptonPaletteBinaryPersistence.Import(this, stream);

        return stream;
    }

    private object? ImportFromByteArray([DisallowNull] object? parameter)
    {
        // Cast to an array of parameters
        if (parameter is not byte[] byteArray)
        {
            return null;
        }

        // Create a memory based stream
        using var ms = new MemoryStream(byteArray);

        // Perform import from the memory stream
        ImportFromStream(ms);

        // Must close steam before retrieving bytes
        ms.Close();

        return null;
    }

    internal void ImportFromXmlDocument([DisallowNull] XmlDocument doc)
    {
        // Remember the current culture setting
        var culture = Thread.CurrentThread.CurrentCulture;

        try
        {
            // Use the invariant culture for persistence
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

            // We insist on a root element
            if (!doc.HasChildNodes)
            {
                ThrowHelper.ThrowArgumentException("Xml document does not have a root element.");
            }

            // Try and grab the root element
            var root = doc.SelectSingleNode("KryptonPalette") as XmlElement;

            // We insist the root is always present
            if (root == null)
            {
                ThrowHelper.ThrowArgumentException("Root element must be called 'KryptonPalette'.");
            }

            // We insist the version number is always present
            if (!root.HasAttribute(nameof(Version)))
            {
                ThrowHelper.ThrowArgumentException("Root element must have an attribute called 'Version'.");
            }

            // Grab the version number of the format being loaded
            var version = int.Parse(root.GetAttribute(nameof(Version)));

            if (version < SharedStaticConstants.CURRENT_SUPPORTED_PALETTE_VERSION)
            {
                ThrowHelper.ThrowArgumentException($"Version '{version}' number is incompatible, only version {SharedStaticConstants.CURRENT_SUPPORTED_PALETTE_VERSION} or above can be imported.\nUse the PaletteUpgradeTool from the Application tab of the KryptonExplorer to upgrade.");
            }

            // Restore bundled palette name so external themes display correctly (e.g. in KryptonManager)
            if (root.HasAttribute("Name"))
            {
                SetPaletteName(root.GetAttribute("Name"));
            }

            // Import order: establish a full baseline from BasePalette, then apply the XML theme on top.
            //
            // PopulateFromBaseOperation resets the palette hierarchy and copies values from the current
            // BasePalette (via each storage type's PopulateFromBase). That ensures every property that the
            // theme file does NOT serialize still reflects inheritance from the base theme instead of
            // leftover C# defaults or stale state from a previous load—avoiding gaps in metrics, button
            // specs, header chrome, etc. (e.g. stray rendering next to caption buttons).
            //
            // The steps below (ImportImagesFromElement / ImportObjectFromElement) then overwrite only what
            // the XML actually defines. Theme wins for anything present in the file; anything omitted keeps
            // the values we just populated from BasePalette. Doing populate after import would fight the
            // file and could reset explicit theme settings, so populate must run first.
            //PopulateFromBaseOperation(null);

            // Grab the properties and images elements
            var props = root.SelectSingleNode(nameof(Properties)) as XmlElement;
            var images = root.SelectSingleNode(nameof(Images)) as XmlElement;

            // There must be both properties and images elements present
            if (props == null)
            {
                ThrowHelper.ThrowArgumentException("Element 'Properties' missing from the 'KryptonPalette'.");
            }

            if (images == null)
            {
                ThrowHelper.ThrowArgumentException("Element 'Images' missing from the 'KryptonPalette'.");
            }

            // Cache the images from the images element
            var imageCache = new ImageReverseDictionary();

            // Use reflection to import the palette hierarchy
            ImportImagesFromElement(images, imageCache);
            ImportObjectFromElement(props, imageCache, this);
        }
        catch (Exception e)
        {
            // Version mismatches are recovered by ImportWithUpgrade / Convert; do not show
            // the exception dialog or swallow the error (that left Convert with an empty palette).
            if (IsPaletteSchemaVersionException(e))
            {
                throw;
            }

            KryptonExceptionHandler.CaptureException(e, showStackTrace: SharedStaticConstants.DEFAULT_USE_STACK_TRACE);
        }
        finally
        {
            // Put back the old culture before existing routine
            Thread.CurrentThread.CurrentCulture = culture;
        }
    }

    private object? ExportToFile([DisallowNull] object? parameter)
    {
        // Cast to an array of parameters
        if (parameter is not object[] parameters)
        {
            return null;
        }

        // Extract the provided parameters
        var filename = (string)parameters[0];
        var ignoreDefaults = (bool)parameters[1];
        var format = parameters.Length > 2
            ? (KryptonPaletteFileFormat)parameters[2]
            : KryptonPaletteFile.FormatFromPath(filename);

        var info = new FileInfo(filename);

        // Check the target directory actually exists
        if (info.Directory is { Exists: false })
        {
            ThrowHelper.ThrowArgumentException("Provided directory does not exist.");
        }

        using var stream = new FileStream(filename, FileMode.Create, FileAccess.Write, FileShare.None);
        KryptonPaletteBinaryPersistence.Export(this, stream, format, ignoreDefaults);

        return filename;
    }

    private object? ExportToStream([DisallowNull] object? parameter)
    {
        // Cast to an array of parameters
        if (parameter is not object[] parameters)
        {
            return null;
        }

        // Extract the two provided parameters
        if (parameters[0] is not Stream stream)
        {
            return null;
        }

        var ignoreDefaults = (bool)parameters[1];

        // Create an XmlDocument containing palette settings
        var doc = ExportToXmlDocument(ignoreDefaults);

        // Save to the parameter provided stream object
        doc.Save(stream);

        return stream;
    }

    private object? ExportToByteArray([DisallowNull] object? parameter)
    {
        // Cast to an array of parameters
        if (parameter is not object[] parameters)
        {
            return null;
        }

        // Extract the two provided parameters
        var ignoreDefaults = (bool)parameters[0];

        // Create a memory based stream
        using var ms = new MemoryStream();

        // Perform export into the memory stream
        ExportToStream(new object[] { ms, ignoreDefaults });

        // Must close steam before retrieving bytes
        ms.Close();

        // Return the array of raw bytes
        return ms.GetBuffer();
    }

    internal XmlDocument ExportToXmlDocument(bool ignoreDefaults)
    {
        // Remember the current culture setting
        var culture = Thread.CurrentThread.CurrentCulture;

        // Let export failures propagate. Public Export uses silent to decide whether to show UI.
        // Catching here used to show a modal exception dialog and return an empty document.
        try
        {
            // Use the invariant culture for persistence
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

            // Create a new xml document for storing the palette settings
            var doc = new XmlDocument();

            // Add the standard xml version number
            doc.AppendChild(doc.CreateProcessingInstruction("xml", @"version=""1.0"""));

            // Add a comment about the source of the document
            doc.AppendChild(
                doc.CreateComment("Created by exporting the settings of a KryptonCustomPaletteBase instance."));
            doc.AppendChild(doc.CreateComment(
                "For more information about Krypton visit https://github.com/Krypton-Suite/Standard-Toolkit"));
            doc.AppendChild(doc.CreateComment(
                "New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)"));
            doc.AppendChild(doc.CreateComment(
                $"Modifications by Peter Wagner (aka Wagnerp) & Simon Coghlan (aka Smurf-IV), Giduac, tobitege, Lesandro, KamaniAR, et al. 2017 - {DateTime.Now.Year}. All rights reserved."));
            doc.AppendChild(doc.CreateComment("WARNING: Modifying this file may render it invalid for importing."));
            doc.AppendChild(doc.CreateComment($@"Date created: {DateTime.Now.ToLongDateString()}"));

            // Create a root node with version and the date information, by
            // having a version number the loading of older version is easier
            var root = doc.CreateElement("KryptonPalette");
            root.SetAttribute(nameof(Version), SharedStaticConstants.CURRENT_SUPPORTED_PALETTE_VERSION.ToString());
            root.SetAttribute("Generated",
                $"{DateTime.Now.ToLongDateString()}, @{DateTime.Now.ToShortTimeString()}");

            // Bundle the palette display name so it can be shown correctly when loaded (e.g. in KryptonManager)
            if (!string.IsNullOrWhiteSpace(PaletteName))
            {
                root.SetAttribute("Name", PaletteName);
            }

            doc.AppendChild(root);

            // Add two children, one for storing actual palette values the other for cached images
            var props = doc.CreateElement(nameof(Properties));
            var images = doc.CreateElement(nameof(Images));
            root.AppendChild(props);
            root.AppendChild(images);

            // Cache any images that are found during object export
            var imageCache = new ImageDictionary();

            // Use reflection to export the palette hierarchy
            ExportObjectToElement(doc, props, imageCache, this, ignoreDefaults);
            ExportImagesToElement(doc, images, imageCache);

            return doc;
        }
        finally
        {
            // Put back the old culture before existing routine
            Thread.CurrentThread.CurrentCulture = culture;
        }
    }

    private void ImportObjectFromElement(XmlElement? element,
        ImageReverseDictionary imageCache,
        object? obj)
    {
        // Cannot import to nothing
        if (obj != null)
        {
            // Grab the type information for the object instance
            var t = obj.GetType();

            // We are only interested in looking at the properties
            foreach (var prop in t.GetProperties())
            {
                // Search each of the attributes applied to the property
                foreach (var attrib in prop.GetCustomAttributes(false))
                {
                    //The addition was suppressed, which caused CS0272
                    if (prop.Name != "PaletteName" && prop.Name != "CustomisedKryptonPaletteFilePath")
                    {
                        // Is it marked with the special krypton persist marker?
                        if (attrib is KryptonPersistAttribute persistAttribute)
                        {
                            // Cast attribute to the correct type

                            // Check if there is an element matching the property

                            // Can only import if a matching XML element is found
                            if (element?.SelectSingleNode(prop.Name) is XmlElement childElement)
                            {
                                // Should we navigate down inside the property?
                                if (persistAttribute.Navigate)
                                {
                                    // If we can read the property value
                                    if (prop.CanRead)
                                    {
                                        // Grab the property object and recurse into it
                                        var childObj = prop.GetValue(obj, null);
                                        ImportObjectFromElement(childElement, imageCache, childObj);
                                    }
                                }
                                else
                                {
                                    // The xml element must have a type and value in order to recreate it
                                    if (childElement.HasAttribute(nameof(Type)) &&
                                        childElement.HasAttribute(@"Value"))
                                    {
                                        // Get the type/value attributes
                                        var valueType = childElement.GetAttribute(nameof(Type));
                                        var valueValue = childElement.GetAttribute(@"Value");

                                        // We special case the loading of images
                                        if (prop.PropertyType == typeof(Image))
                                        {
                                            if (valueValue.Length == 0)
                                            {
                                                // An empty string represents a null image value
                                                prop.SetValue(obj, null, null);
                                            }
                                            else
                                            {
                                                /*// Have we already encountered the image?
                                                        if (imageCache.ContainsKey(valueValue))
                                                        {
                                                            // Push the image from the cache into the property
                                                            prop.SetValue(obj, valueValue, null);
                                                        }
                                                        else
                                                        {
                                                            // Cannot find image to set to empty
                                                            prop.SetValue(obj, null, null);
                                                        }*/

                                                // If image exists in dictionary, push the image from the cache into the property, else null.
                                                prop.SetValue(obj, imageCache.TryGetValue(valueValue, out var imageValue) ? imageValue : null, null);
                                            }
                                        }
                                        else
                                        {
                                            object? setValue = null;

                                            // Resolve the CLR type from the serialized Type attribute
                                            Type resolvedType = StringToType(valueType);

                                            // -----------------------------------------------------------------
                                            // We intentionally skip conversion when importing a Font with
                                            // Value="(none)".
                                            //
                                            // Reason:
                                            // - "(none)" represents an explicitly unset Font (Font == null)
                                            // - Converting "(none)" using FontConverter would return
                                            //   a default Font instance instead of null
                                            //
                                            // By skipping the conversion, the property is correctly restored
                                            // as null.
                                            // -----------------------------------------------------------------
                                            if (resolvedType != typeof(Font) || valueValue != "(none)")
                                            {
                                                var converter = TypeDescriptor.GetConverter(resolvedType);
                                                setValue = converter.ConvertFromInvariantString(valueValue);
                                            }

                                            // Assign the restored value (null for "(none)" Font cases)
                                            prop.SetValue(obj, setValue, null);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }
    
    private void ImportImagesFromElement(XmlElement element, ImageReverseDictionary imageCache)
    {
        // Get all nodes storing images
        var images = element.SelectNodes(nameof(Image));

        // Load each image node entry in turn
        if (images != null)
        {
            foreach (XmlNode image in images)
            {
                // Cast to the expected type
                var imageElement = (XmlElement)image;

                // Check the element is the expected type and has the required data
                if (imageElement is not null &&
                    imageElement.HasAttribute(@"Name") &&
                    imageElement.ChildNodes.Count == 1 &&
                    imageElement.ChildNodes[0]!.NodeType == XmlNodeType.CDATA)
                {
                    try
                    {
                        // Extract the image name
                        string name = imageElement.GetAttribute(@"Name");

                        // Grab the CDATA section that contains the base64 value
                        XmlCDataSection cdata = (imageElement.ChildNodes[0] as XmlCDataSection)!;

                        // Convert to back from a string to bytes
                        byte[] bytes = Convert.FromBase64String(cdata.Value!);

                        // Convert the bytes back into an Image
                        using var memory = new MemoryStream(bytes);
                        Bitmap resurrect;
                        try
                        {
                            resurrect = new Bitmap(memory);
                        }
                        catch
                        {
                            // ToDo: Remove BinaryFormatter, as it's now considered obsolete and a security risk in >= .NET 9
                            // Do the old way
                            // SYSLIB0011: BinaryFormatter serialization is obsolete
#pragma warning disable SYSLIB0011
                            var formatter = new BinaryFormatter();
                            var old = formatter.Deserialize(memory) as Image;
#pragma warning restore SYSLIB0011
                            resurrect = old as Bitmap ?? new Bitmap(old!);
                        }

                        // Add into the lookup dictionary
                        imageCache.Add(name, resurrect);
                    }
                    catch (SerializationException)
                    {
                        // Just ignore this image and carry on
                    }
                }
            }
        }
    }

    private void ExportObjectToElement(XmlDocument doc,
        XmlElement element,
        ImageDictionary? imageCache,
        object? obj,
        bool ignoreDefaults)
    {
        // Cannot export from nothing
        if (obj == null)
        {
            return;
        }

        // Grab the type information for the object instance
        var t = obj.GetType();

        // We are only interested in looking at the properties
        foreach (var prop in t.GetProperties())
        {
            // Search each of the attributes applied to the property
            foreach (var attrib in prop.GetCustomAttributes(false))
            {
                // Is it marked with the special krypton persist marker?
                if (attrib is KryptonPersistAttribute persist)
                {
                    // Should we navigate down inside the property?
                    if (persist.Navigate)
                    {
                        // If we can read the property value
                        if (prop.CanRead)
                        {
                            // Grab the property object
                            var childObj = prop.GetValue(obj, null);

                            // Test if the object contains only default values?
                            if (ignoreDefaults)
                            {
                                PropertyDescriptor propertyIsDefault = TypeDescriptor.GetProperties(childObj!)[nameof(IsDefault)]!;

                                // All compound objects are expected to have an 'IsDefault' returning a boolean
                                if (propertyIsDefault != null && propertyIsDefault.PropertyType == typeof(bool))
                                {
                                    // If the object 'IsDefault' then no need to persist it
                                    if ((bool)propertyIsDefault.GetValue(childObj)!)
                                    {
                                        childObj = null;
                                    }
                                }
                            }

                            // If we have an object to process
                            if (childObj != null)
                            {
                                // Create and add a new xml element
                                var childElement = doc.CreateElement(prop.Name);
                                element.AppendChild(childElement);

                                // Recurse into the object instance
                                ExportObjectToElement(doc, childElement, imageCache, childObj, ignoreDefaults);
                            }
                        }
                    }
                    else
                    {
                        var ignore = false;

                        // Grab the actual property value
                        var childObj = prop.GetValue(obj, null);

                        // Should we test if the property value is the default?
                        if (ignoreDefaults)
                        {
                            // First prefer the component-model pattern used across the palette hierarchy.
                            // If a ShouldSerialize<PropertyName>() method exists and returns false, treat
                            // the property as default and do not export it.
                            var shouldSerializeMethod = t.GetMethod($"ShouldSerialize{prop.Name}",
                                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                                binder: null,
                                types: Type.EmptyTypes,
                                modifiers: null);

                            if (shouldSerializeMethod != null &&
                                shouldSerializeMethod.ReturnType == typeof(bool))
                            {
                                if (!(bool)shouldSerializeMethod.Invoke(obj, null)!)
                                {
                                    ignore = true;
                                }
                            }

                            var defaultAttribs = prop.GetCustomAttributes(typeof(DefaultValueAttribute), false);

                            // Does this property have a default value attribute?
                            // Use the first one found (KryptonDefaultColor is a DefaultValueAttribute subclass)
                            if (!ignore && defaultAttribs.Length >= 1)
                            {
                                // Cast to correct type
                                var defaultAttrib = defaultAttribs[0] as DefaultValueAttribute;

                                // Decide if the property value matches the default described by the attribute
                                if (defaultAttrib!.Value == null)
                                {
                                    ignore = childObj == null;
                                }
                                else
                                {
                                    ignore = defaultAttrib.Value.Equals(childObj);
                                }
                            }
                        }

                        // If we need to output the property value
                        if (!ignore)
                        {
                            // Create and add a new xml element
                            var childElement = doc.CreateElement(prop.Name);
                            element.AppendChild(childElement);

                            // Save the type of the property
                            childElement.SetAttribute(nameof(Type), TypeToString(prop.PropertyType));

                            // We special case the saving of images
                            if (prop.PropertyType == typeof(Image))
                            {
                                if (childObj == null)
                                {
                                    // An empty string represents a null image value
                                    childElement.SetAttribute(@"Value", string.Empty);
                                }
                                else
                                {
                                    // Cast to correct type
                                    if (childObj is not Bitmap image)
                                    {
                                        image = new Bitmap((Image)childObj);
                                    }

                                    // Have we already encountered the image?
                                    if (imageCache != null)
                                    {
                                        if (imageCache.TryGetValue(image, out var value))
                                        {
                                            // Save reference to the existing cached image
                                            childElement.SetAttribute(@"Value", value);
                                        }
                                        else
                                        {
                                            // Generate a placeholder string
                                            var imageName = $@"ImageCache{(imageCache.Count + 1)}";

                                            // Add the actual image instance into the cache
                                            imageCache.Add(image, imageName);

                                            // Save the placeholder name instead of the actual image
                                            childElement.SetAttribute(@"Value", imageName);
                                        }
                                    }
                                }
                            }
                            else
                            {
                              // -----------------------------------------------------------------------------
                              // Special handling for Font properties
                              // -----------------------------------------------------------------------------
                              if (prop.PropertyType == typeof(Font))
                              {
                                // -------------------------------------------------------------------------
                                // A Font property may legitimately be NULL when the user has not explicitly
                                // assigned a font value.
                                //
                                // In this case, NULL does NOT indicate an error. It simply means:
                                //   - No explicit Font value was provided by the user
                                //
                                // However, NULL cannot be represented directly in XML. If no value is
                                // written, the persisted state becomes ambiguous.
                                //
                                // To make this state explicit and deterministic, we serialize a sentinel
                                // value.
                                //
                                // Convention:
                                //   "(none)" => no Font explicitly assigned (Font == null)
                                // -------------------------------------------------------------------------
                                if (childObj == null)
                                {
                                  childElement.SetAttribute("Value", "(none)");
                                }
                                else
                                {
                                  // ---------------------------------------------------------------------
                                  // When a Font value is present, we preserve the existing serialization
                                  // behavior and use the standard TypeConverter.
                                  //
                                  // This is intentional:
                                  // - It preserves backward compatibility with previously exported XML
                                  // - It avoids changing the established serialization format
                                  //
                                  // Note:
                                  // While a CultureInfo is provided, this does not guarantee complete
                                  // invariance for all internal conversions performed by the converter.
                                  // The behavior is kept as-is for compatibility reasons.
                                  // ---------------------------------------------------------------------
                                  var cultureInfo = new CultureInfo("en-US");

                                  var converter = TypeDescriptor.GetConverter(prop.PropertyType);

                                  var converted = converter.ConvertTo(context: null, culture: cultureInfo, value: childObj, destinationType: typeof(string));

                                  childElement.SetAttribute("Value", converted?.ToString() ?? string.Empty);
                                }
                              }
                              else
                              {
                                // -------------------------------------------------------------------------
                                // Default serialization path for all non-Font property types.
                                //
                                // The existing TypeConverter-based logic is preserved without changes
                                // to avoid unintended behavioral differences.
                                // -------------------------------------------------------------------------
                                var cultureInfo = new CultureInfo("en-US");

                                var converter = TypeDescriptor.GetConverter(prop.PropertyType);

                                var converted = converter.ConvertTo(context: null, culture: cultureInfo, value: childObj!, destinationType: typeof(string));

                                childElement.SetAttribute("Value", converted?.ToString() ?? string.Empty);
                              }
                            }
                        }
                    }
                }
            }
        }
    }

    private void ExportImagesToElement(XmlDocument doc, XmlElement element, ImageDictionary imageCache)
    {
        // Process each image cache entry in turn
        foreach (var entry in imageCache)
        {
            try
            {
                // Convert the Image into base64, so it can be used in xml
                using var memory = new MemoryStream();
                entry.Key.Save(memory, ImageFormat.Png);
                memory.Position = 0;
                var base64 = Convert.ToBase64String(memory.ToArray());

                // Create and add a new xml element
                var imageElement = doc.CreateElement(nameof(Image));
                imageElement.SetAttribute(@"Name", entry.Value);
                element.AppendChild(imageElement);

                // Set the image data into a CDATA section
                var cdata = doc.CreateCDataSection(base64);
                imageElement.AppendChild(cdata);
            }
            catch (SerializationException)
            {
                // Just ignore this image and carry on
            }
        }
    }

    private void ResetObjectToDefault(object? obj, bool populate)
    {
        // Cannot reset nothing
        if (obj != null)
        {
            // Grab the type information for the object instance
            var t = obj.GetType();

            // We are only interested in looking at the properties
            foreach (var prop in t.GetProperties())
            {
                // Search each of the attributes applied to the property
                foreach (var attrib in prop.GetCustomAttributes(false))
                {
                    // Is it marked with the special krypton persist marker?
                    if (attrib is KryptonPersistAttribute persist)
                    {
                        // Should we navigate down inside the property?
                        if (persist.Navigate)
                        {
                            // If we can read the property value
                            if (prop.CanRead)
                            {
                                // Grab the property object
                                object? childObj = prop.GetValue(obj, null);

                                var propertyIsDefault = TypeDescriptor.GetProperties(childObj!)[nameof(IsDefault)];

                                // All compound objects are expected to have an 'IsDefault' returning a boolean
                                if (propertyIsDefault != null && propertyIsDefault.PropertyType == typeof(bool))
                                {
                                    // If the object 'IsDefault' then no need to reset it
                                    if ((bool)propertyIsDefault.GetValue(childObj)!)
                                    {
                                        childObj = null;
                                    }
                                }

                                // If we have an object to process
                                if (childObj != null)
                                {
                                    // Recurse into the object instance
                                    ResetObjectToDefault(childObj, populate);
                                }
                            }
                        }
                        else
                        {
                            // Only default value if not part of a populate operation, or we are part of a populate
                            // operation and the persist property indicates it can be reset in a populate scenario
                            if (!populate || persist.Populate)
                            {
                                var defaultAttribs = prop.GetCustomAttributes(typeof(DefaultValueAttribute), false);

                                // Does this property have at least one default value attribute?
                                if (defaultAttribs.Length >= 1)
                                {
                                    // Cast to correct type
                                    var defaultAttrib = (DefaultValueAttribute)defaultAttribs[0];

                                    // Grab the actual property value
                                    var childObj = prop.GetValue(obj, null);

                                    // If the default is for a 'null' value
                                    if (defaultAttrib.Value == null)
                                    {
                                        // If the actual value is not 'null'
                                        if (childObj != null)
                                        {
                                            // Set the property to be 'null'
                                            prop.SetValue(obj, null, null);
                                        }
                                    }
                                    else
                                    {
                                        // If the current value does not match the default
                                        if (!defaultAttrib.Value.Equals(childObj))
                                        {
                                            // Set the property to be default
                                            prop.SetValue(obj, defaultAttrib.Value, null);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    private static readonly Dictionary<Type, string> _typeTests = new Dictionary<Type, string>
    {
        [typeof(int)] = @"Int", //nameof(Int32),
        [typeof(string)] = nameof(String),
        [typeof(float)] = nameof(Single),
        [typeof(bool)] = @"Bool",
        [typeof(Color)] = nameof(Color),
        [typeof(Image)] = nameof(Image),
        [typeof(Font)] = nameof(Font),
        [typeof(Padding)] = nameof(Padding),
        [typeof(InheritBool)] = nameof(InheritBool),
        [typeof(PaletteRectangleAlign)] = nameof(PaletteRectangleAlign),
        [typeof(PaletteRelativeAlign)] = nameof(PaletteRelativeAlign),
        [typeof(PaletteImageEffect)] = nameof(PaletteImageEffect),
        [typeof(PaletteImageStyle)] = nameof(PaletteImageStyle),
        [typeof(PaletteTextHint)] = nameof(PaletteTextHint),
        [typeof(PaletteTextHotkeyPrefix)] = nameof(PaletteTextHotkeyPrefix),
        [typeof(PaletteTextTrim)] = nameof(PaletteTextTrim),
        [typeof(PaletteColorStyle)] = nameof(PaletteColorStyle),
        [typeof(PaletteGraphicsHint)] = nameof(PaletteGraphicsHint),
        [typeof(PaletteButtonStyle)] = nameof(PaletteButtonStyle),
        [typeof(PaletteButtonOrientation)] = nameof(PaletteButtonOrientation),
        [typeof(PaletteRelativeEdgeAlign)] = nameof(PaletteRelativeEdgeAlign),
        [typeof(PaletteMode)] = nameof(PaletteMode),
        [typeof(RendererMode)] = nameof(RendererMode),
        [typeof(PaletteDrawBorders)] = nameof(PaletteDrawBorders),
        [typeof(PaletteContentText)] = nameof(PaletteContentText),
        [typeof(PaletteContentImage)] = nameof(PaletteContentImage),
        [typeof(PaletteDragFeedback)] = nameof(PaletteDragFeedback),
        [typeof(PaletteRibbonShape)] = nameof(PaletteRibbonShape),
        [typeof(PaletteRibbonTabMarker)] = nameof(PaletteRibbonTabMarker),
        [typeof(PaletteCornerRounding)] = nameof(PaletteCornerRounding)
    };
    internal static string TypeToString(Type t)
    {
        if (_typeTests.TryGetValue(t, out var str))
        {
            return str;
        }

        throw new ApplicationException($@"Unrecognised type '{t}' for export.");
    }

    private static readonly Dictionary<string, Type> _stringTests = _typeTests.ToDictionary((i) => i.Value, (i) => i.Key);

    internal static Type StringToType(string s)
    {
        if (_stringTests.TryGetValue(s, out var t))
        {
            return t;
        }
        throw new ApplicationException($@"Unrecognised type '{s}' for import.");
    }
    #endregion

    #region Implementation GetPalette
    private PaletteElementColor GetTrackBar(PaletteElement element, PaletteState state)
    {
        switch (element)
        {
            case PaletteElement.TrackBarTick:
                switch (state)
                {
                    case PaletteState.Normal:
                        return TrackBar.StateNormal.Tick;
                    case PaletteState.Disabled:
                        return TrackBar.StateDisabled.Tick;
                    case PaletteState.FocusOverride:
                        return TrackBar.OverrideFocus.Tick;
                    default:
                        // Should never happen!
                        Debug.Assert(false);
                        throw Shared.DebugTools.NotImplemented(state.ToString());
                }

            case PaletteElement.TrackBarTrack:
                switch (state)
                {
                    case PaletteState.Normal:
                        return TrackBar.StateNormal.Track;
                    case PaletteState.Disabled:
                        return TrackBar.StateDisabled.Track;
                    case PaletteState.FocusOverride:
                        return TrackBar.OverrideFocus.Track;
                    default:
                        // Should never happen!
                        Debug.Assert(false);
                        throw Shared.DebugTools.NotImplemented(state.ToString());
                }

            case PaletteElement.TrackBarPosition:
                switch (state)
                {
                    case PaletteState.Normal:
                        return TrackBar.StateNormal.Position;
                    case PaletteState.Disabled:
                        return TrackBar.StateDisabled.Position;
                    case PaletteState.Tracking:
                        return TrackBar.StateTracking.Position;
                    case PaletteState.Pressed:
                        return TrackBar.StatePressed.Position;
                    case PaletteState.FocusOverride:
                        return TrackBar.OverrideFocus.Position;
                    default:
                        // Should never happen!
                        Debug.Assert(false);
                        throw Shared.DebugTools.NotImplemented(state.ToString());
                }

            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(element.ToString());
        }
    }

    private IPaletteRibbonGeneral GetPaletteRibbonGeneral() => Ribbon.RibbonGeneral;

    private IPaletteRibbonGeneral GetPaletteRibbonGeneral(PaletteState _ /*state*/) => Ribbon.RibbonGeneral;

    private IPaletteRibbonFileAppTab GetPaletteRibbonFileAppTab(PaletteState _ /*state*/) => Ribbon.RibbonFileAppTab;

    private IPaletteRibbonBack GetPaletteRibbonBack(PaletteRibbonBackStyle style, PaletteState state)
    {
        switch (style)
        {
            case PaletteRibbonBackStyle.RibbonAppButton:
                return GetPaletteRibbonBack(Ribbon.RibbonAppButton, state);
            case PaletteRibbonBackStyle.RibbonAppMenuDocs:
                return Ribbon.RibbonAppMenuDocs;
            case PaletteRibbonBackStyle.RibbonAppMenuInner:
                return Ribbon.RibbonAppMenuInner;
            case PaletteRibbonBackStyle.RibbonAppMenuOuter:
                return Ribbon.RibbonAppMenuOuter;
            case PaletteRibbonBackStyle.RibbonGroupArea:
                return GetPaletteRibbonBack(Ribbon.RibbonGroupArea, state);
            case PaletteRibbonBackStyle.RibbonGroupNormalBorder:
                return GetPaletteRibbonBack(Ribbon.RibbonGroupNormalBorder, state);
            case PaletteRibbonBackStyle.RibbonGroupNormalTitle:
                return GetPaletteRibbonBack(Ribbon.RibbonGroupNormalTitle, state);
            case PaletteRibbonBackStyle.RibbonGroupCollapsedBorder:
                return GetPaletteRibbonBack(Ribbon.RibbonGroupCollapsedBorder, state);
            case PaletteRibbonBackStyle.RibbonGroupCollapsedBack:
                return GetPaletteRibbonBack(Ribbon.RibbonGroupCollapsedBack, state);
            case PaletteRibbonBackStyle.RibbonGroupCollapsedFrameBorder:
                return GetPaletteRibbonBack(Ribbon.RibbonGroupCollapsedFrameBorder, state);
            case PaletteRibbonBackStyle.RibbonGroupCollapsedFrameBack:
                return GetPaletteRibbonBack(Ribbon.RibbonGroupCollapsedFrameBack, state);
            case PaletteRibbonBackStyle.RibbonTab:
                return GetPaletteRibbonBack(Ribbon.RibbonTab, state);
            case PaletteRibbonBackStyle.RibbonQATFullbar:
                return Ribbon.RibbonQATFullbar;
            case PaletteRibbonBackStyle.RibbonQATMinibar:
                return GetPaletteRibbonBack(Ribbon.RibbonQATMinibar, state);
            case PaletteRibbonBackStyle.RibbonQATOverflow:
                return Ribbon.RibbonQATOverflow;
            case PaletteRibbonBackStyle.RibbonGalleryBack:
                return Ribbon.RibbonGalleryBack;
            case PaletteRibbonBackStyle.RibbonGalleryBorder:
                return Ribbon.RibbonGalleryBorder;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(style.ToString());
        }
    }

    private IPaletteRibbonBack GetPaletteRibbonBack(KryptonPaletteRibbonTab ribbonTab,
        PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
            case PaletteState.Normal:
                return ribbonTab.StateNormal;
            case PaletteState.Tracking:
            case PaletteState.Pressed:
                return ribbonTab.StateTracking;
            case PaletteState.CheckedNormal:
                return ribbonTab.StateCheckedNormal;
            case PaletteState.CheckedTracking:
            case PaletteState.CheckedPressed:
                return ribbonTab.StateCheckedTracking;
            case PaletteState.ContextTracking:
                return ribbonTab.StateContextTracking;
            case PaletteState.ContextCheckedNormal:
                return ribbonTab.StateContextCheckedNormal;
            case PaletteState.ContextCheckedTracking:
                return ribbonTab.StateContextCheckedTracking;
            case PaletteState.FocusOverride:
                return ribbonTab.OverrideFocus;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private IPaletteRibbonBack GetPaletteRibbonBack(KryptonPaletteRibbonAppButton ribbonAppButton,
        PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Normal:
                return ribbonAppButton.StateNormal;
            case PaletteState.Tracking:
                return ribbonAppButton.StateTracking;
            case PaletteState.Pressed:
                return ribbonAppButton.StatePressed;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private IPaletteRibbonBack GetPaletteRibbonBack(KryptonPaletteRibbonGroupArea ribbonGroupArea,
        PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Normal:
            case PaletteState.CheckedNormal:
                return ribbonGroupArea.StateCheckedNormal;
            case PaletteState.ContextCheckedNormal:
                return ribbonGroupArea.StateContextCheckedNormal;
            case PaletteState.Tracking:
                return ribbonGroupArea.StateTracking;
            case PaletteState.ContextNormal:
                return ribbonGroupArea.StateCheckedNormal;
            case PaletteState.ContextPressed:
                return ribbonGroupArea.StateContextPressed;
            case PaletteState.ContextTracking:
                return ribbonGroupArea.StateContextTracking;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private IPaletteRibbonBack GetPaletteRibbonBack(KryptonPaletteRibbonGroupNormalBorder ribbonGroupNormalBorder,
        PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Normal:
                return ribbonGroupNormalBorder.StateNormal;
            case PaletteState.Tracking:
                return ribbonGroupNormalBorder.StateTracking;
            case PaletteState.ContextNormal:
                return ribbonGroupNormalBorder.StateContextNormal;
            case PaletteState.ContextTracking:
                return ribbonGroupNormalBorder.StateContextTracking;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private IPaletteRibbonBack GetPaletteRibbonBack(KryptonPaletteRibbonGroupNormalTitle ribbonGroupNormalTitle,
        PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Normal:
                return ribbonGroupNormalTitle.StateNormal;
            case PaletteState.Tracking:
                return ribbonGroupNormalTitle.StateTracking;
            case PaletteState.ContextNormal:
                return ribbonGroupNormalTitle.StateContextNormal;
            case PaletteState.ContextTracking:
                return ribbonGroupNormalTitle.StateContextTracking;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private IPaletteRibbonBack GetPaletteRibbonBack(KryptonPaletteRibbonGroupCollapsedBorder ribbonGroupCollapsedBorder,
        PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Normal:
                return ribbonGroupCollapsedBorder.StateNormal;
            case PaletteState.Tracking:
            case PaletteState.Pressed:
                return ribbonGroupCollapsedBorder.StateTracking;
            case PaletteState.ContextNormal:
                return ribbonGroupCollapsedBorder.StateContextNormal;
            case PaletteState.ContextTracking:
            case PaletteState.ContextPressed:
                return ribbonGroupCollapsedBorder.StateContextTracking;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private IPaletteRibbonBack GetPaletteRibbonBack(KryptonPaletteRibbonGroupCollapsedBack ribbonGroupCollapsedBack,
        PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Normal:
                return ribbonGroupCollapsedBack.StateNormal;
            case PaletteState.Tracking:
            case PaletteState.Pressed:
                return ribbonGroupCollapsedBack.StateTracking;
            case PaletteState.ContextNormal:
                return ribbonGroupCollapsedBack.StateContextNormal;
            case PaletteState.ContextTracking:
            case PaletteState.ContextPressed:
                return ribbonGroupCollapsedBack.StateContextTracking;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private IPaletteRibbonBack GetPaletteRibbonBack(KryptonPaletteRibbonGroupCollapsedFrameBorder ribbonGroupCollapsedFrameBorder,
        PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Normal:
                return ribbonGroupCollapsedFrameBorder.StateNormal;
            case PaletteState.Tracking:
            case PaletteState.Pressed:
                return ribbonGroupCollapsedFrameBorder.StateTracking;
            case PaletteState.ContextNormal:
                return ribbonGroupCollapsedFrameBorder.StateContextNormal;
            case PaletteState.ContextTracking:
            case PaletteState.ContextPressed:
                return ribbonGroupCollapsedFrameBorder.StateContextTracking;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private IPaletteRibbonBack GetPaletteRibbonBack(KryptonPaletteRibbonGroupCollapsedFrameBack ribbonGroupCollapsedFrameBack,
        PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Normal:
                return ribbonGroupCollapsedFrameBack.StateNormal;
            case PaletteState.Tracking:
            case PaletteState.Pressed:
                return ribbonGroupCollapsedFrameBack.StateTracking;
            case PaletteState.ContextNormal:
                return ribbonGroupCollapsedFrameBack.StateContextNormal;
            case PaletteState.ContextTracking:
            case PaletteState.ContextPressed:
                return ribbonGroupCollapsedFrameBack.StateContextTracking;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private IPaletteRibbonBack GetPaletteRibbonBack(KryptonPaletteRibbonQATMinibar ribbonQATMinibar,
        PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Normal:
            case PaletteState.CheckedNormal:
                return ribbonQATMinibar.StateActive;
            case PaletteState.Disabled:
                return ribbonQATMinibar.StateInactive;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private IPaletteRibbonText GetPaletteRibbonText(PaletteRibbonTextStyle style,
        PaletteState state)
    {
        switch (style)
        {
            case PaletteRibbonTextStyle.RibbonAppMenuDocsEntry:
                return Ribbon.RibbonAppMenuDocsEntry;
            case PaletteRibbonTextStyle.RibbonAppMenuDocsTitle:
                return Ribbon.RibbonAppMenuDocsTitle;
            case PaletteRibbonTextStyle.RibbonGroupCheckBoxText:
                return GetPaletteRibbonText(Ribbon.RibbonGroupCheckBoxText, state);
            case PaletteRibbonTextStyle.RibbonGroupRadioButtonText:
                return GetPaletteRibbonText(Ribbon.RibbonGroupRadioButtonText, state);
            case PaletteRibbonTextStyle.RibbonGroupButtonText:
                return GetPaletteRibbonText(Ribbon.RibbonGroupButtonText, state);
            case PaletteRibbonTextStyle.RibbonGroupLabelText:
                return GetPaletteRibbonText(Ribbon.RibbonGroupLabelText, state);
            case PaletteRibbonTextStyle.RibbonGroupNormalTitle:
                return GetPaletteRibbonText(Ribbon.RibbonGroupNormalTitle, state);
            case PaletteRibbonTextStyle.RibbonGroupCollapsedText:
                return GetPaletteRibbonText(Ribbon.RibbonGroupCollapsedText, state);
            case PaletteRibbonTextStyle.RibbonTab:
                return GetPaletteRibbonText(Ribbon.RibbonTab, state);
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private IPaletteRibbonText GetPaletteRibbonText(KryptonPaletteRibbonTab ribbonTab,
        PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
            case PaletteState.Normal:
                return ribbonTab.StateNormal;
            case PaletteState.Tracking:
            case PaletteState.Pressed:
            case PaletteState.ContextTracking:
                return ribbonTab.StateTracking;
            case PaletteState.CheckedNormal:
            case PaletteState.ContextCheckedNormal:
                return ribbonTab.StateCheckedNormal;
            case PaletteState.CheckedTracking:
            case PaletteState.CheckedPressed:
            case PaletteState.ContextCheckedTracking:
                return ribbonTab.StateCheckedTracking;
            case PaletteState.FocusOverride:
                return ribbonTab.OverrideFocus;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private IPaletteRibbonText GetPaletteRibbonText(KryptonPaletteRibbonGroupNormalTitle ribbonGroupNormalTitle,
        PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Normal:
                return ribbonGroupNormalTitle.StateNormal;
            case PaletteState.Tracking:
                return ribbonGroupNormalTitle.StateTracking;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private IPaletteRibbonText GetPaletteRibbonText(KryptonPaletteRibbonGroupCollapsedText ribbonGroupCollapsedText,
        PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Normal:
                return ribbonGroupCollapsedText.StateNormal;
            case PaletteState.Tracking:
                return ribbonGroupCollapsedText.StateTracking;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private IPaletteRibbonText GetPaletteRibbonText(KryptonPaletteRibbonGroupBaseText ribbonGroupButtonText,
        PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Normal:
                return ribbonGroupButtonText.StateNormal;
            case PaletteState.Disabled:
                return ribbonGroupButtonText.StateDisabled;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private IPaletteButtonSpec GetPaletteButtonSpec(PaletteButtonSpecStyle style)
    {
        switch (style)
        {
            case PaletteButtonSpecStyle.Generic:
                return ButtonSpecs.Generic;
            case PaletteButtonSpecStyle.Close:
                return ButtonSpecs.Close;
            case PaletteButtonSpecStyle.Context:
                return ButtonSpecs.Context;
            case PaletteButtonSpecStyle.Next:
                return ButtonSpecs.Next;
            case PaletteButtonSpecStyle.Previous:
                return ButtonSpecs.Previous;
            case PaletteButtonSpecStyle.ArrowLeft:
                return ButtonSpecs.ArrowLeft;
            case PaletteButtonSpecStyle.ArrowRight:
                return ButtonSpecs.ArrowRight;
            case PaletteButtonSpecStyle.ArrowUp:
                return ButtonSpecs.ArrowUp;
            case PaletteButtonSpecStyle.ArrowDown:
                return ButtonSpecs.ArrowDown;
            case PaletteButtonSpecStyle.DropDown:
                return ButtonSpecs.DropDown;
            case PaletteButtonSpecStyle.PinVertical:
                return ButtonSpecs.PinVertical;
            case PaletteButtonSpecStyle.PinHorizontal:
                return ButtonSpecs.PinHorizontal;
            case PaletteButtonSpecStyle.FormClose:
                return ButtonSpecs.FormClose;
            case PaletteButtonSpecStyle.FormMin:
                return ButtonSpecs.FormMin;
            case PaletteButtonSpecStyle.FormMax:
                return ButtonSpecs.FormMax;
            case PaletteButtonSpecStyle.FormRestore:
                return ButtonSpecs.FormRestore;
            case PaletteButtonSpecStyle.FormHelp:
                return ButtonSpecs.FormHelp;
            case PaletteButtonSpecStyle.PendantClose:
                return ButtonSpecs.PendantClose;
            case PaletteButtonSpecStyle.PendantMin:
                return ButtonSpecs.PendantMin;
            case PaletteButtonSpecStyle.PendantRestore:
                return ButtonSpecs.PendantRestore;
            case PaletteButtonSpecStyle.WorkspaceMaximize:
                return ButtonSpecs.WorkspaceMaximize;
            case PaletteButtonSpecStyle.WorkspaceRestore:
                return ButtonSpecs.WorkspaceRestore;
            case PaletteButtonSpecStyle.RibbonMinimize:
                return ButtonSpecs.RibbonMinimize;
            case PaletteButtonSpecStyle.RibbonExpand:
                return ButtonSpecs.RibbonExpand;
            case PaletteButtonSpecStyle.Undo:
                return ButtonSpecs.Previous;
            case PaletteButtonSpecStyle.New:
            case PaletteButtonSpecStyle.Open:
            case PaletteButtonSpecStyle.Save:
            case PaletteButtonSpecStyle.SaveAs:
            case PaletteButtonSpecStyle.SaveAll:
            case PaletteButtonSpecStyle.Cut:
            case PaletteButtonSpecStyle.Copy:
            case PaletteButtonSpecStyle.Paste:
            case PaletteButtonSpecStyle.Redo:
            case PaletteButtonSpecStyle.PageSetup:
            case PaletteButtonSpecStyle.PrintPreview:
            case PaletteButtonSpecStyle.Print:
            case PaletteButtonSpecStyle.QuickPrint:
            case PaletteButtonSpecStyle.SelectAll:
            case PaletteButtonSpecStyle.SelectNone:
            case PaletteButtonSpecStyle.Search:
                return ButtonSpecs.Generic;
            default:
                // Unknown or out-of-range values (e.g. newer enum, bad serialization) — avoid crashing the UI.
                Debug.Assert(false, $"Unhandled {nameof(PaletteButtonSpecStyle)}: {(int)style}");
                if (Debugger.IsAttached)
                {
                    throw Shared.DebugTools.NotImplemented(style.ToString());
                }
                return ButtonSpecs.Generic;
        }
    }

    private IPaletteBack GetPaletteBack(PaletteBackStyle style, PaletteState state)
    {
        // Update the redirectors
        Common.StateCommon.BackStyle = style;

        switch (style)
        {
            case PaletteBackStyle.ButtonStandalone:
                return GetPaletteBackButton(ButtonStyles.ButtonStandalone, state);
            case PaletteBackStyle.ButtonAlternate:
                return GetPaletteBackButton(ButtonStyles.ButtonAlternate, state);
            case PaletteBackStyle.ButtonLowProfile:
                return GetPaletteBackButton(ButtonStyles.ButtonLowProfile, state);
            case PaletteBackStyle.ButtonButtonSpec:
                return GetPaletteBackButton(ButtonStyles.ButtonButtonSpec, state);
            case PaletteBackStyle.ButtonBreadCrumb:
                return GetPaletteBackButton(ButtonStyles.ButtonBreadCrumb, state);
            case PaletteBackStyle.ButtonCalendarDay:
                return GetPaletteBackCalendarDay(CalendarDay, state);
            case PaletteBackStyle.ButtonCluster:
                return GetPaletteBackButton(ButtonStyles.ButtonCluster, state);
            case PaletteBackStyle.ButtonGallery:
                return GetPaletteBackButton(ButtonStyles.ButtonGallery, state);
            case PaletteBackStyle.ButtonNavigatorStack:
                return GetPaletteBackButton(ButtonStyles.ButtonNavigatorStack, state);
            case PaletteBackStyle.ButtonNavigatorOverflow:
                return GetPaletteBackButton(ButtonStyles.ButtonNavigatorOverflow, state);
            case PaletteBackStyle.ButtonNavigatorMini:
                return GetPaletteBackButton(ButtonStyles.ButtonNavigatorMini, state);
            case PaletteBackStyle.ButtonInputControl:
                return GetPaletteBackButton(ButtonStyles.ButtonInputControl, state);
            case PaletteBackStyle.ButtonListItem:
                return GetPaletteBackButton(ButtonStyles.ButtonListItem, state);
            case PaletteBackStyle.ButtonForm:
                return GetPaletteBackButton(ButtonStyles.ButtonForm, state);
            case PaletteBackStyle.ButtonFormClose:
                return GetPaletteBackButton(ButtonStyles.ButtonFormClose, state);
            case PaletteBackStyle.ButtonCommand:
                return GetPaletteBackButton(ButtonStyles.ButtonCommand, state);
            case PaletteBackStyle.ButtonCustom1:
                return GetPaletteBackButton(ButtonStyles.ButtonCustom1, state);
            case PaletteBackStyle.ButtonCustom2:
                return GetPaletteBackButton(ButtonStyles.ButtonCustom2, state);
            case PaletteBackStyle.ButtonCustom3:
                return GetPaletteBackButton(ButtonStyles.ButtonCustom3, state);
            case PaletteBackStyle.ControlClient:
                return GetPaletteBackControl(ControlStyles.ControlClient, state);
            case PaletteBackStyle.ControlAlternate:
                return GetPaletteBackControl(ControlStyles.ControlAlternate, state);
            case PaletteBackStyle.ControlGroupBox:
                return GetPaletteBackControl(ControlStyles.ControlGroupBox, state);
            case PaletteBackStyle.ControlToolTip:
                return GetPaletteBackControl(ControlStyles.ControlToolTip, state);
            case PaletteBackStyle.ControlRibbon:
                return GetPaletteBackControl(ControlStyles.ControlRibbon, state);
            case PaletteBackStyle.ControlRibbonAppMenu:
                return GetPaletteBackControl(ControlStyles.ControlRibbonAppMenu, state);
            case PaletteBackStyle.ControlCustom1:
                return GetPaletteBackControl(ControlStyles.ControlCustom1, state);
            case PaletteBackStyle.ControlCustom2:
                return GetPaletteBackControl(ControlStyles.ControlCustom2, state);
            case PaletteBackStyle.ControlCustom3:
                return GetPaletteBackControl(ControlStyles.ControlCustom3, state);
            case PaletteBackStyle.InputControlStandalone:
                return GetPaletteInputControl(InputControlStyles.InputControlStandalone, state).Back;
            case PaletteBackStyle.InputControlRibbon:
                return GetPaletteInputControl(InputControlStyles.InputControlRibbon, state).Back;
            case PaletteBackStyle.InputControlCustom1:
                return GetPaletteInputControl(InputControlStyles.InputControlCustom1, state).Back;
            case PaletteBackStyle.InputControlCustom2:
                return GetPaletteInputControl(InputControlStyles.InputControlCustom2, state).Back;
            case PaletteBackStyle.InputControlCustom3:
                return GetPaletteInputControl(InputControlStyles.InputControlCustom3, state).Back;
            case PaletteBackStyle.FormMain:
                return GetPaletteBackForm(FormStyles.FormMain, state);
            case PaletteBackStyle.FormCustom1:
                return GetPaletteBackForm(FormStyles.FormCustom1, state);
            case PaletteBackStyle.FormCustom2:
                return GetPaletteBackForm(FormStyles.FormCustom2, state);
            case PaletteBackStyle.FormCustom3:
                return GetPaletteBackForm(FormStyles.FormCustom3, state);
            case PaletteBackStyle.GridBackgroundList:
                return GetPaletteBackGridBackground(GridStyles.GridList, state);
            case PaletteBackStyle.GridBackgroundSheet:
                return GetPaletteBackGridBackground(GridStyles.GridSheet, state);
            case PaletteBackStyle.GridBackgroundCustom1:
                return GetPaletteBackGridBackground(GridStyles.GridCustom1, state);
            case PaletteBackStyle.GridBackgroundCustom2:
                return GetPaletteBackGridBackground(GridStyles.GridCustom2, state);
            case PaletteBackStyle.GridBackgroundCustom3:
                return GetPaletteBackGridBackground(GridStyles.GridCustom3, state);
            case PaletteBackStyle.GridHeaderColumnList:
                return GetPaletteBackGridHeaderColumn(GridStyles.GridList, state);
            case PaletteBackStyle.GridHeaderColumnSheet:
                return GetPaletteBackGridHeaderColumn(GridStyles.GridSheet, state);
            case PaletteBackStyle.GridHeaderColumnCustom1:
                return GetPaletteBackGridHeaderColumn(GridStyles.GridCustom1, state);
            case PaletteBackStyle.GridHeaderColumnCustom2:
                return GetPaletteBackGridHeaderColumn(GridStyles.GridCustom2, state);
            case PaletteBackStyle.GridHeaderColumnCustom3:
                return GetPaletteBackGridHeaderColumn(GridStyles.GridCustom3, state);
            case PaletteBackStyle.GridHeaderRowList:
                return GetPaletteBackGridHeaderRow(GridStyles.GridList, state);
            case PaletteBackStyle.GridHeaderRowSheet:
                return GetPaletteBackGridHeaderRow(GridStyles.GridSheet, state);
            case PaletteBackStyle.GridHeaderRowCustom1:
                return GetPaletteBackGridHeaderRow(GridStyles.GridCustom1, state);
            case PaletteBackStyle.GridHeaderRowCustom2:
                return GetPaletteBackGridHeaderRow(GridStyles.GridCustom2, state);
            case PaletteBackStyle.GridHeaderRowCustom3:
                return GetPaletteBackGridHeaderRow(GridStyles.GridCustom3, state);
            case PaletteBackStyle.GridDataCellList:
                return GetPaletteBackGridDataCell(GridStyles.GridList, state);
            case PaletteBackStyle.GridDataCellSheet:
                return GetPaletteBackGridDataCell(GridStyles.GridSheet, state);
            case PaletteBackStyle.GridDataCellCustom1:
                return GetPaletteBackGridDataCell(GridStyles.GridCustom1, state);
            case PaletteBackStyle.GridDataCellCustom2:
                return GetPaletteBackGridDataCell(GridStyles.GridCustom2, state);
            case PaletteBackStyle.GridDataCellCustom3:
                return GetPaletteBackGridDataCell(GridStyles.GridCustom3, state);
            case PaletteBackStyle.HeaderPrimary:
                return GetPaletteBackHeader(HeaderStyles.HeaderPrimary, state);
            case PaletteBackStyle.HeaderSecondary:
                return GetPaletteBackHeader(HeaderStyles.HeaderSecondary, state);
            case PaletteBackStyle.HeaderDockInactive:
                return GetPaletteBackHeader(HeaderStyles.HeaderDockInactive, state);
            case PaletteBackStyle.HeaderDockActive:
                return GetPaletteBackHeader(HeaderStyles.HeaderDockActive, state);
            case PaletteBackStyle.HeaderCalendar:
                return GetPaletteBackHeader(HeaderStyles.HeaderCalendar, state);
            case PaletteBackStyle.HeaderForm:
                return GetPaletteBackHeader(HeaderStyles.HeaderForm, state);
            case PaletteBackStyle.HeaderCustom1:
                return GetPaletteBackHeader(HeaderStyles.HeaderCustom1, state);
            case PaletteBackStyle.HeaderCustom2:
                return GetPaletteBackHeader(HeaderStyles.HeaderCustom2, state);
            case PaletteBackStyle.HeaderCustom3:
                return GetPaletteBackHeader(HeaderStyles.HeaderCustom3, state);
            case PaletteBackStyle.PanelClient:
                return GetPalettePanel(PanelStyles.PanelClient, state);
            case PaletteBackStyle.PanelAlternate:
                return GetPalettePanel(PanelStyles.PanelAlternate, state);
            case PaletteBackStyle.PanelRibbonInactive:
                return GetPalettePanel(PanelStyles.PanelRibbonInactive, state);
            case PaletteBackStyle.PanelCustom1:
                return GetPalettePanel(PanelStyles.PanelCustom1, state);
            case PaletteBackStyle.PanelCustom2:
                return GetPalettePanel(PanelStyles.PanelCustom2, state);
            case PaletteBackStyle.PanelCustom3:
                return GetPalettePanel(PanelStyles.PanelCustom3, state);
            case PaletteBackStyle.SeparatorLowProfile:
                return GetPaletteBackSeparator(SeparatorStyles.SeparatorLowProfile, state);
            case PaletteBackStyle.SeparatorHighProfile:
                return GetPaletteBackSeparator(SeparatorStyles.SeparatorHighProfile, state);
            case PaletteBackStyle.SeparatorHighInternalProfile:
                return GetPaletteBackSeparator(SeparatorStyles.SeparatorHighInternalProfile, state);
            case PaletteBackStyle.SeparatorCustom1:
                return GetPaletteBackSeparator(SeparatorStyles.SeparatorCustom1, state);
            case PaletteBackStyle.SeparatorCustom2:
                return GetPaletteBackSeparator(SeparatorStyles.SeparatorCustom2, state);
            case PaletteBackStyle.SeparatorCustom3:
                return GetPaletteBackSeparator(SeparatorStyles.SeparatorCustom3, state);
            case PaletteBackStyle.TabHighProfile:
                return GetPaletteBackTab(TabStyles.TabHighProfile, state);
            case PaletteBackStyle.TabStandardProfile:
                return GetPaletteBackTab(TabStyles.TabStandardProfile, state);
            case PaletteBackStyle.TabLowProfile:
                return GetPaletteBackTab(TabStyles.TabLowProfile, state);
            case PaletteBackStyle.TabDock:
                return GetPaletteBackTab(TabStyles.TabDock, state);
            case PaletteBackStyle.TabDockAutoHidden:
                return GetPaletteBackTab(TabStyles.TabDockAutoHidden, state);
            case PaletteBackStyle.TabOneNote:
                return GetPaletteBackTab(TabStyles.TabOneNote, state);
            case PaletteBackStyle.TabCustom1:
                return GetPaletteBackTab(TabStyles.TabCustom1, state);
            case PaletteBackStyle.TabCustom2:
                return GetPaletteBackTab(TabStyles.TabCustom2, state);
            case PaletteBackStyle.TabCustom3:
                return GetPaletteBackTab(TabStyles.TabCustom3, state);
            case PaletteBackStyle.ContextMenuOuter:
                return ContextMenu.StateCommon.ControlOuter.Back;
            case PaletteBackStyle.ContextMenuInner:
                return ContextMenu.StateCommon.ControlInner.Back;
            case PaletteBackStyle.ContextMenuHeading:
                return ContextMenu.StateCommon.Heading.Back;
            case PaletteBackStyle.ContextMenuItemHighlight:
                return GetPaletteBackContextMenuItemHighlight(state);
            case PaletteBackStyle.ContextMenuItemImage:
                return GetPaletteBackContextMenuItemImage(state);
            case PaletteBackStyle.ContextMenuItemSplit:
                return GetPaletteBackContextMenuItemSplit(state);
            case PaletteBackStyle.ContextMenuItemImageColumn:
                return ContextMenu.StateCommon.ItemImageColumn.Back;
            case PaletteBackStyle.ContextMenuSeparator:
                return ContextMenu.StateCommon.Separator.Back;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(style.ToString());
        }
    }

    private PaletteBorder GetPaletteBorder(PaletteBorderStyle style, PaletteState state)
    {
        // Must update the redirector values used if the palette source is used
        Common.StateCommon.BorderStyle = style;

        return style switch
        {
            PaletteBorderStyle.ButtonStandalone => GetPaletteBorderButton(ButtonStyles.ButtonStandalone, state),
            PaletteBorderStyle.ButtonAlternate => GetPaletteBorderButton(ButtonStyles.ButtonAlternate, state),
            PaletteBorderStyle.ButtonLowProfile => GetPaletteBorderButton(ButtonStyles.ButtonLowProfile, state),
            PaletteBorderStyle.ButtonButtonSpec => GetPaletteBorderButton(ButtonStyles.ButtonButtonSpec, state),
            PaletteBorderStyle.ButtonBreadCrumb => GetPaletteBorderButton(ButtonStyles.ButtonBreadCrumb, state),
            PaletteBorderStyle.ButtonCalendarDay => GetPaletteBorderCalendarDay(CalendarDay, state),
            PaletteBorderStyle.ButtonCluster => GetPaletteBorderButton(ButtonStyles.ButtonCluster, state),
            PaletteBorderStyle.ButtonGallery => GetPaletteBorderButton(ButtonStyles.ButtonGallery, state),
            PaletteBorderStyle.ButtonNavigatorStack => GetPaletteBorderButton(ButtonStyles.ButtonNavigatorStack, state),
            PaletteBorderStyle.ButtonNavigatorOverflow => GetPaletteBorderButton(ButtonStyles.ButtonNavigatorOverflow,
                state),
            PaletteBorderStyle.ButtonNavigatorMini => GetPaletteBorderButton(ButtonStyles.ButtonNavigatorMini, state),
            PaletteBorderStyle.ButtonInputControl => GetPaletteBorderButton(ButtonStyles.ButtonInputControl, state),
            PaletteBorderStyle.ButtonListItem => GetPaletteBorderButton(ButtonStyles.ButtonListItem, state),
            PaletteBorderStyle.ButtonForm => GetPaletteBorderButton(ButtonStyles.ButtonForm, state),
            PaletteBorderStyle.ButtonFormClose => GetPaletteBorderButton(ButtonStyles.ButtonFormClose, state),
            PaletteBorderStyle.ButtonCommand => GetPaletteBorderButton(ButtonStyles.ButtonCommand, state),
            PaletteBorderStyle.ButtonCustom1 => GetPaletteBorderButton(ButtonStyles.ButtonCustom1, state),
            PaletteBorderStyle.ButtonCustom2 => GetPaletteBorderButton(ButtonStyles.ButtonCustom2, state),
            PaletteBorderStyle.ButtonCustom3 => GetPaletteBorderButton(ButtonStyles.ButtonCustom3, state),
            PaletteBorderStyle.ControlClient => GetPaletteBorderControl(ControlStyles.ControlClient, state),
            PaletteBorderStyle.ControlAlternate => GetPaletteBorderControl(ControlStyles.ControlAlternate, state),
            PaletteBorderStyle.ControlGroupBox => GetPaletteBorderControl(ControlStyles.ControlGroupBox, state),
            PaletteBorderStyle.ControlToolTip => GetPaletteBorderControl(ControlStyles.ControlToolTip, state),
            PaletteBorderStyle.ControlRibbon => GetPaletteBorderControl(ControlStyles.ControlRibbon, state),
            PaletteBorderStyle.ControlRibbonAppMenu => GetPaletteBorderControl(ControlStyles.ControlRibbonAppMenu,
                state),
            PaletteBorderStyle.ControlCustom1 => GetPaletteBorderControl(ControlStyles.ControlCustom1, state),
            PaletteBorderStyle.ControlCustom2 => GetPaletteBorderControl(ControlStyles.ControlCustom2, state),
            PaletteBorderStyle.ControlCustom3 => GetPaletteBorderControl(ControlStyles.ControlCustom3, state),
            PaletteBorderStyle.InputControlStandalone => GetPaletteInputControl(
                    InputControlStyles.InputControlStandalone, state)
                .Border,
            PaletteBorderStyle.InputControlRibbon => GetPaletteInputControl(InputControlStyles.InputControlRibbon,
                    state)
                .Border,
            PaletteBorderStyle.InputControlCustom1 => GetPaletteInputControl(InputControlStyles.InputControlCustom1,
                    state)
                .Border,
            PaletteBorderStyle.InputControlCustom2 => GetPaletteInputControl(InputControlStyles.InputControlCustom2,
                    state)
                .Border,
            PaletteBorderStyle.InputControlCustom3 => GetPaletteInputControl(InputControlStyles.InputControlCustom3,
                    state)
                .Border,
            PaletteBorderStyle.FormMain => GetPaletteBorderForm(FormStyles.FormMain, state),
            PaletteBorderStyle.FormCustom1 => GetPaletteBorderForm(FormStyles.FormCustom1, state),
            PaletteBorderStyle.FormCustom2 => GetPaletteBorderForm(FormStyles.FormCustom2, state),
            PaletteBorderStyle.FormCustom3 => GetPaletteBorderForm(FormStyles.FormCustom3, state),
            PaletteBorderStyle.GridHeaderColumnList => GetPaletteBorderGridHeaderColumn(GridStyles.GridList, state),
            PaletteBorderStyle.GridHeaderColumnSheet => GetPaletteBorderGridHeaderColumn(GridStyles.GridSheet, state),
            PaletteBorderStyle.GridHeaderColumnCustom1 => GetPaletteBorderGridHeaderColumn(GridStyles.GridCustom1,
                state),
            PaletteBorderStyle.GridHeaderColumnCustom2 => GetPaletteBorderGridHeaderColumn(GridStyles.GridCustom2,
                state),
            PaletteBorderStyle.GridHeaderColumnCustom3 => GetPaletteBorderGridHeaderColumn(GridStyles.GridCustom3,
                state),
            PaletteBorderStyle.GridHeaderRowList => GetPaletteBorderGridHeaderRow(GridStyles.GridList, state),
            PaletteBorderStyle.GridHeaderRowSheet => GetPaletteBorderGridHeaderRow(GridStyles.GridSheet, state),
            PaletteBorderStyle.GridHeaderRowCustom1 => GetPaletteBorderGridHeaderRow(GridStyles.GridCustom1, state),
            PaletteBorderStyle.GridHeaderRowCustom2 => GetPaletteBorderGridHeaderRow(GridStyles.GridCustom2, state),
            PaletteBorderStyle.GridHeaderRowCustom3 => GetPaletteBorderGridHeaderRow(GridStyles.GridCustom3, state),
            PaletteBorderStyle.GridDataCellList => GetPaletteBorderGridDataCell(GridStyles.GridList, state),
            PaletteBorderStyle.GridDataCellSheet => GetPaletteBorderGridDataCell(GridStyles.GridSheet, state),
            PaletteBorderStyle.GridDataCellCustom1 => GetPaletteBorderGridDataCell(GridStyles.GridCustom1, state),
            PaletteBorderStyle.GridDataCellCustom2 => GetPaletteBorderGridDataCell(GridStyles.GridCustom2, state),
            PaletteBorderStyle.GridDataCellCustom3 => GetPaletteBorderGridDataCell(GridStyles.GridCustom3, state),
            PaletteBorderStyle.HeaderPrimary => GetPaletteBorderHeader(HeaderStyles.HeaderPrimary, state),
            PaletteBorderStyle.HeaderSecondary => GetPaletteBorderHeader(HeaderStyles.HeaderSecondary, state),
            PaletteBorderStyle.HeaderDockInactive => GetPaletteBorderHeader(HeaderStyles.HeaderDockInactive, state),
            PaletteBorderStyle.HeaderDockActive => GetPaletteBorderHeader(HeaderStyles.HeaderDockActive, state),
            PaletteBorderStyle.HeaderCalendar => GetPaletteBorderHeader(HeaderStyles.HeaderCalendar, state),
            PaletteBorderStyle.HeaderForm => GetPaletteBorderHeader(HeaderStyles.HeaderForm, state),
            PaletteBorderStyle.HeaderCustom1 => GetPaletteBorderHeader(HeaderStyles.HeaderCustom1, state),
            PaletteBorderStyle.HeaderCustom2 => GetPaletteBorderHeader(HeaderStyles.HeaderCustom2, state),
            PaletteBorderStyle.HeaderCustom3 => GetPaletteBorderHeader(HeaderStyles.HeaderCustom3, state),
            PaletteBorderStyle.SeparatorLowProfile => GetPaletteBorderSeparator(SeparatorStyles.SeparatorLowProfile,
                state),
            PaletteBorderStyle.SeparatorHighProfile => GetPaletteBorderSeparator(SeparatorStyles.SeparatorHighProfile,
                state),
            PaletteBorderStyle.SeparatorHighInternalProfile => GetPaletteBorderSeparator(
                SeparatorStyles.SeparatorHighInternalProfile, state),
            PaletteBorderStyle.SeparatorCustom1 => GetPaletteBorderSeparator(SeparatorStyles.SeparatorCustom1, state),
            PaletteBorderStyle.SeparatorCustom2 => GetPaletteBorderSeparator(SeparatorStyles.SeparatorCustom2, state),
            PaletteBorderStyle.SeparatorCustom3 => GetPaletteBorderSeparator(SeparatorStyles.SeparatorCustom3, state),
            PaletteBorderStyle.TabHighProfile => GetPaletteBorderTab(TabStyles.TabHighProfile, state),
            PaletteBorderStyle.TabStandardProfile => GetPaletteBorderTab(TabStyles.TabStandardProfile, state),
            PaletteBorderStyle.TabLowProfile => GetPaletteBorderTab(TabStyles.TabLowProfile, state),
            PaletteBorderStyle.TabDock => GetPaletteBorderTab(TabStyles.TabDock, state),
            PaletteBorderStyle.TabDockAutoHidden => GetPaletteBorderTab(TabStyles.TabDockAutoHidden, state),
            PaletteBorderStyle.TabOneNote => GetPaletteBorderTab(TabStyles.TabOneNote, state),
            PaletteBorderStyle.TabCustom1 => GetPaletteBorderTab(TabStyles.TabCustom1, state),
            PaletteBorderStyle.TabCustom2 => GetPaletteBorderTab(TabStyles.TabCustom2, state),
            PaletteBorderStyle.TabCustom3 => GetPaletteBorderTab(TabStyles.TabCustom3, state),
            PaletteBorderStyle.ContextMenuOuter => ContextMenu.StateCommon.ControlOuter.Border,
            PaletteBorderStyle.ContextMenuInner => ContextMenu.StateCommon.ControlInner.Border,
            PaletteBorderStyle.ContextMenuHeading => ContextMenu.StateCommon.Heading.Border,
            PaletteBorderStyle.ContextMenuItemHighlight => GetPaletteBorderContextMenuItemHighlight(state),
            PaletteBorderStyle.ContextMenuItemImage => GetPaletteBorderContextMenuItemImage(state),
            PaletteBorderStyle.ContextMenuItemSplit => GetPaletteBorderContextMenuItemSplit(state),
            PaletteBorderStyle.ContextMenuItemImageColumn => ContextMenu.StateCommon.ItemImageColumn.Border,
            PaletteBorderStyle.ContextMenuSeparator => ContextMenu.StateCommon.Separator.Border,
            _ => throw Shared.DebugTools.NotImplemented(style.ToString())
        };
    }

    private IPaletteContent GetPaletteContent(PaletteContentStyle style, PaletteState state)
    {
        // Must update the redirector values used if the palette source is used
        Common.StateCommon.ContentStyle = style;

        switch (style)
        {
            case PaletteContentStyle.ButtonStandalone:
                return GetPaletteContentButton(ButtonStyles.ButtonStandalone, state);
            case PaletteContentStyle.ButtonAlternate:
                return GetPaletteContentButton(ButtonStyles.ButtonAlternate, state);
            case PaletteContentStyle.ButtonLowProfile:
                return GetPaletteContentButton(ButtonStyles.ButtonLowProfile, state);
            case PaletteContentStyle.ButtonButtonSpec:
                return GetPaletteContentButton(ButtonStyles.ButtonButtonSpec, state);
            case PaletteContentStyle.ButtonBreadCrumb:
                return GetPaletteContentButton(ButtonStyles.ButtonBreadCrumb, state);
            case PaletteContentStyle.ButtonCalendarDay:
                return GetPaletteContentCalendarDay(CalendarDay, state);
            case PaletteContentStyle.ButtonCluster:
                return GetPaletteContentButton(ButtonStyles.ButtonCluster, state);
            case PaletteContentStyle.ButtonGallery:
                return GetPaletteContentButton(ButtonStyles.ButtonGallery, state);
            case PaletteContentStyle.ButtonNavigatorStack:
                return GetPaletteContentButton(ButtonStyles.ButtonNavigatorStack, state);
            case PaletteContentStyle.ButtonNavigatorOverflow:
                return GetPaletteContentButton(ButtonStyles.ButtonNavigatorOverflow, state);
            case PaletteContentStyle.ButtonNavigatorMini:
                return GetPaletteContentButton(ButtonStyles.ButtonNavigatorMini, state);
            case PaletteContentStyle.ButtonInputControl:
                return GetPaletteContentButton(ButtonStyles.ButtonInputControl, state);
            case PaletteContentStyle.ButtonListItem:
                return GetPaletteContentButton(ButtonStyles.ButtonListItem, state);
            case PaletteContentStyle.ButtonForm:
                return GetPaletteContentButton(ButtonStyles.ButtonForm, state);
            case PaletteContentStyle.ButtonFormClose:
                return GetPaletteContentButton(ButtonStyles.ButtonFormClose, state);
            case PaletteContentStyle.ButtonCommand:
                return GetPaletteContentButton(ButtonStyles.ButtonCommand, state);
            case PaletteContentStyle.ButtonCustom1:
                return GetPaletteContentButton(ButtonStyles.ButtonCustom1, state);
            case PaletteContentStyle.ButtonCustom2:
                return GetPaletteContentButton(ButtonStyles.ButtonCustom2, state);
            case PaletteContentStyle.ButtonCustom3:
                return GetPaletteContentButton(ButtonStyles.ButtonCustom3, state);
            case PaletteContentStyle.GridHeaderColumnList:
                return GetPaletteContentGridHeaderColumn(GridStyles.GridList, state);
            case PaletteContentStyle.GridHeaderColumnSheet:
                return GetPaletteContentGridHeaderColumn(GridStyles.GridSheet, state);
            case PaletteContentStyle.GridHeaderColumnCustom1:
                return GetPaletteContentGridHeaderColumn(GridStyles.GridCustom1, state);
            case PaletteContentStyle.GridHeaderColumnCustom2:
                return GetPaletteContentGridHeaderColumn(GridStyles.GridCustom2, state);
            case PaletteContentStyle.GridHeaderColumnCustom3:
                return GetPaletteContentGridHeaderColumn(GridStyles.GridCustom3, state);
            case PaletteContentStyle.GridHeaderRowList:
                return GetPaletteContentGridHeaderRow(GridStyles.GridList, state);
            case PaletteContentStyle.GridHeaderRowSheet:
                return GetPaletteContentGridHeaderRow(GridStyles.GridSheet, state);
            case PaletteContentStyle.GridHeaderRowCustom1:
                return GetPaletteContentGridHeaderRow(GridStyles.GridCustom1, state);
            case PaletteContentStyle.GridHeaderRowCustom2:
                return GetPaletteContentGridHeaderRow(GridStyles.GridCustom2, state);
            case PaletteContentStyle.GridHeaderRowCustom3:
                return GetPaletteContentGridHeaderRow(GridStyles.GridCustom3, state);
            case PaletteContentStyle.GridDataCellList:
                return GetPaletteContentGridDataCell(GridStyles.GridList, state);
            case PaletteContentStyle.GridDataCellSheet:
                return GetPaletteContentGridDataCell(GridStyles.GridSheet, state);
            case PaletteContentStyle.GridDataCellCustom1:
                return GetPaletteContentGridDataCell(GridStyles.GridCustom1, state);
            case PaletteContentStyle.GridDataCellCustom2:
                return GetPaletteContentGridDataCell(GridStyles.GridCustom2, state);
            case PaletteContentStyle.GridDataCellCustom3:
                return GetPaletteContentGridDataCell(GridStyles.GridCustom3, state);
            case PaletteContentStyle.HeaderPrimary:
                return GetPaletteContentHeader(HeaderStyles.HeaderPrimary, state);
            case PaletteContentStyle.HeaderSecondary:
                return GetPaletteContentHeader(HeaderStyles.HeaderSecondary, state);
            case PaletteContentStyle.HeaderDockInactive:
                return GetPaletteContentHeader(HeaderStyles.HeaderDockInactive, state);
            case PaletteContentStyle.HeaderDockActive:
                return GetPaletteContentHeader(HeaderStyles.HeaderDockActive, state);
            case PaletteContentStyle.HeaderCalendar:
                return GetPaletteContentHeader(HeaderStyles.HeaderCalendar, state);
            case PaletteContentStyle.HeaderForm:
                return GetPaletteContentHeader(HeaderStyles.HeaderForm, state);
            case PaletteContentStyle.HeaderCustom1:
                return GetPaletteContentHeader(HeaderStyles.HeaderCustom1, state);
            case PaletteContentStyle.HeaderCustom2:
                return GetPaletteContentHeader(HeaderStyles.HeaderCustom2, state);
            case PaletteContentStyle.HeaderCustom3:
                return GetPaletteContentHeader(HeaderStyles.HeaderCustom3, state);
            case PaletteContentStyle.LabelNormalControl:
                return GetPaletteLabel(LabelStyles.LabelNormalControl, state);
            case PaletteContentStyle.LabelBoldControl:
                return GetPaletteLabel(LabelStyles.LabelBoldControl, state);
            case PaletteContentStyle.LabelItalicControl:
                return GetPaletteLabel(LabelStyles.LabelItalicControl, state);
            case PaletteContentStyle.LabelTitleControl:
                return GetPaletteLabel(LabelStyles.LabelTitleControl, state);
            case PaletteContentStyle.LabelNormalPanel:
                return GetPaletteLabel(LabelStyles.LabelNormalPanel, state);
            case PaletteContentStyle.LabelBoldPanel:
                return GetPaletteLabel(LabelStyles.LabelBoldPanel, state);
            case PaletteContentStyle.LabelItalicPanel:
                return GetPaletteLabel(LabelStyles.LabelItalicPanel, state);
            case PaletteContentStyle.LabelTitlePanel:
                return GetPaletteLabel(LabelStyles.LabelTitlePanel, state);
            case PaletteContentStyle.LabelGroupBoxCaption:
                return GetPaletteLabel(LabelStyles.LabelCaptionPanel, state);
            case PaletteContentStyle.LabelToolTip:
                return GetPaletteLabel(LabelStyles.LabelToolTip, state);
            case PaletteContentStyle.LabelSuperTip:
                return GetPaletteLabel(LabelStyles.LabelSuperTip, state);
            case PaletteContentStyle.LabelKeyTip:
                return GetPaletteLabel(LabelStyles.LabelKeyTip, state);
            case PaletteContentStyle.LabelCustom1:
                return GetPaletteLabel(LabelStyles.LabelCustom1, state);
            case PaletteContentStyle.LabelCustom2:
                return GetPaletteLabel(LabelStyles.LabelCustom2, state);
            case PaletteContentStyle.LabelCustom3:
                return GetPaletteLabel(LabelStyles.LabelCustom3, state);
            case PaletteContentStyle.InputControlStandalone:
                return GetPaletteInputControl(InputControlStyles.InputControlStandalone, state).Content;
            case PaletteContentStyle.InputControlRibbon:
                return GetPaletteInputControl(InputControlStyles.InputControlRibbon, state).Content;
            case PaletteContentStyle.InputControlCustom1:
                return GetPaletteInputControl(InputControlStyles.InputControlCustom1, state).Content;
            case PaletteContentStyle.InputControlCustom2:
                return GetPaletteInputControl(InputControlStyles.InputControlCustom2, state).Content;
            case PaletteContentStyle.InputControlCustom3:
                return GetPaletteInputControl(InputControlStyles.InputControlCustom3, state).Content;
            case PaletteContentStyle.TabHighProfile:
                return GetPaletteContentTab(TabStyles.TabHighProfile, state);
            case PaletteContentStyle.TabStandardProfile:
                return GetPaletteContentTab(TabStyles.TabStandardProfile, state);
            case PaletteContentStyle.TabLowProfile:
                return GetPaletteContentTab(TabStyles.TabLowProfile, state);
            case PaletteContentStyle.TabDock:
                return GetPaletteContentTab(TabStyles.TabDock, state);
            case PaletteContentStyle.TabDockAutoHidden:
                return GetPaletteContentTab(TabStyles.TabDockAutoHidden, state);
            case PaletteContentStyle.TabOneNote:
                return GetPaletteContentTab(TabStyles.TabOneNote, state);
            case PaletteContentStyle.TabCustom1:
                return GetPaletteContentTab(TabStyles.TabCustom1, state);
            case PaletteContentStyle.TabCustom2:
                return GetPaletteContentTab(TabStyles.TabCustom2, state);
            case PaletteContentStyle.TabCustom3:
                return GetPaletteContentTab(TabStyles.TabCustom3, state);
            case PaletteContentStyle.ContextMenuHeading:
                return ContextMenu.StateCommon.Heading.Content;
            case PaletteContentStyle.ContextMenuItemImage:
                return GetPaletteContentContextMenuItemImage(state);
            case PaletteContentStyle.ContextMenuItemShortcutText:
                return GetPaletteContentContextMenuItemShortcutText(state);
            case PaletteContentStyle.ContextMenuItemTextAlternate:
                return GetPaletteContentContextMenuTextAlternate(state);
            case PaletteContentStyle.ContextMenuItemTextStandard:
                return GetPaletteContentContextMenuItemTextStandard(state);
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(style.ToString());
        }
    }

    private IPaletteBack GetPaletteBackButton(KryptonPaletteCheckButton button, PaletteState state)
    {
        // Have to special case states that do not derive from PaletteTriple
        switch (state)
        {
            case PaletteState.NormalDefaultOverride:
                return button.OverrideDefault.Back;
            case PaletteState.FocusOverride:
                return button.OverrideFocus.Back;
            case PaletteState.BoldedOverride:
                return CalendarDay.OverrideBolded.Back;
            case PaletteState.TodayOverride:
                return CalendarDay.OverrideToday.Back;
            default:
            {
                var buttonState = GetPaletteButton(button, state);
                if (buttonState != null)
                {
                    return buttonState.Back;
                }
                else
                {
                    // Should never happen!
                    Debug.Assert(false);
                    throw Shared.DebugTools.NotImplemented(state.ToString());
                }
            }
        }
    }

    private PaletteBorder GetPaletteBorderButton(KryptonPaletteCheckButton button, PaletteState state)
    {
        // Have to special case states that do not derive from PaletteTriple
        switch (state)
        {
            case PaletteState.NormalDefaultOverride:
                return button.OverrideDefault.Border;
            case PaletteState.FocusOverride:
                return button.OverrideFocus.Border;
            case PaletteState.BoldedOverride:
                return CalendarDay.OverrideBolded.Border;
            case PaletteState.TodayOverride:
                return CalendarDay.OverrideToday.Border;
            default:
            {
                var buttonState = GetPaletteButton(button, state);
                if (buttonState != null)
                {
                    return buttonState.Border;
                }
                else
                {
                    // Should never happen!
                    Debug.Assert(false);
                    throw Shared.DebugTools.NotImplemented(state.ToString());
                }
            }
        }
    }

    private PaletteContent GetPaletteContentButton(KryptonPaletteCheckButton button, PaletteState state)
    {
        // Have to special case states that do not derive from PaletteTriple
        switch (state)
        {
            case PaletteState.NormalDefaultOverride:
                return button.OverrideDefault.Content;
            case PaletteState.FocusOverride:
                return button.OverrideFocus.Content;
            case PaletteState.BoldedOverride:
                return CalendarDay.OverrideBolded.Content;
            case PaletteState.TodayOverride:
                return CalendarDay.OverrideToday.Content;
            default:
            {
                var buttonState = GetPaletteButton(button, state);
                if (buttonState != null)
                {
                    return buttonState.Content;
                }
                else
                {
                    // Should never happen!
                    Debug.Assert(false);
                    throw Shared.DebugTools.NotImplemented(state.ToString());
                }
            }
        }
    }

    private PaletteTriple GetPaletteButton(KryptonPaletteCheckButton button, PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return button.StateDisabled;
            case PaletteState.Normal:
                return button.StateNormal;
            case PaletteState.Tracking:
                return button.StateTracking;
            case PaletteState.Pressed:
                return button.StatePressed;
            case PaletteState.CheckedNormal:
                return button.StateCheckedNormal;
            case PaletteState.CheckedTracking:
                return button.StateCheckedTracking;
            case PaletteState.CheckedPressed:
                return button.StateCheckedPressed;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private IPaletteBack GetPaletteBackCalendarDay(KryptonPaletteCalendarDay button, PaletteState state)
    {
        // Have to special case states that do not derive from PaletteTriple
        switch (state)
        {
            case PaletteState.FocusOverride:
                return button.OverrideFocus.Back;
            case PaletteState.BoldedOverride:
                return button.OverrideBolded.Back;
            case PaletteState.TodayOverride:
                return button.OverrideToday.Back;
            default:
            {
                var buttonState = GetPaletteCalendarDay(button, state);
                if (buttonState != null)
                {
                    return buttonState.Back;
                }
                else
                {
                    // Should never happen!
                    Debug.Assert(false);
                    throw Shared.DebugTools.NotImplemented(state.ToString());
                }
            }
        }
    }

    private PaletteBorder GetPaletteBorderCalendarDay(KryptonPaletteCalendarDay button, PaletteState state)
    {
        // Have to special case states that do not derive from PaletteTriple
        switch (state)
        {
            case PaletteState.FocusOverride:
                return button.OverrideFocus.Border;
            case PaletteState.BoldedOverride:
                return button.OverrideBolded.Border;
            case PaletteState.TodayOverride:
                return button.OverrideToday.Border;
            default:
            {
                var buttonState = GetPaletteCalendarDay(button, state);
                if (buttonState != null)
                {
                    return buttonState.Border;
                }
                else
                {
                    // Should never happen!
                    Debug.Assert(false);
                    throw Shared.DebugTools.NotImplemented(state.ToString());
                }
            }
        }
    }

    private PaletteContent GetPaletteContentCalendarDay(KryptonPaletteCalendarDay button, PaletteState state)
    {
        // Have to special case states that do not derive from PaletteTriple
        switch (state)
        {
            case PaletteState.FocusOverride:
                return button.OverrideFocus.Content;
            case PaletteState.BoldedOverride:
                return button.OverrideBolded.Content;
            case PaletteState.TodayOverride:
                return button.OverrideToday.Content;
            default:
            {
                var buttonState = GetPaletteCalendarDay(button, state);
                if (buttonState != null)
                {
                    return buttonState.Content;
                }
                else
                {
                    // Should never happen!
                    Debug.Assert(false);
                    throw Shared.DebugTools.NotImplemented(state.ToString());
                }
            }
        }
    }

    private PaletteTriple GetPaletteCalendarDay(KryptonPaletteCalendarDay button, PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return button.StateDisabled;
            case PaletteState.Normal:
            case PaletteState.NormalDefaultOverride:
                return button.StateNormal;
            case PaletteState.Tracking:
                return button.StateTracking;
            case PaletteState.Pressed:
                return button.StatePressed;
            case PaletteState.CheckedNormal:
                return button.StateCheckedNormal;
            case PaletteState.CheckedTracking:
                return button.StateCheckedTracking;
            case PaletteState.CheckedPressed:
                return button.StateCheckedPressed;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private PaletteTriple GetPaletteInputControl(KryptonPaletteInputControl inputControl, PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return inputControl.StateDisabled;
            case PaletteState.Normal:
                return inputControl.StateNormal;
            case PaletteState.Tracking:
                return inputControl.StateActive;
            case PaletteState.ContextNormal:
                return inputControl.StateContextNormal;
            case PaletteState.ContextTracking:
                return inputControl.StateContextTracking;
            case PaletteState.ContextPressed:
                return inputControl.StateContextPressed;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private IPaletteBack GetPaletteBackTab(KryptonPaletteTabButton button, PaletteState state)
    {
        // Have to special case states that do not derive from PaletteTriple
        switch (state)
        {
            case PaletteState.FocusOverride:
                return button.OverrideFocus.Back;
            default:
            {
                var buttonState = GetPaletteTab(button, state);
                if (buttonState != null)
                {
                    return buttonState.Back;
                }
                else
                {
                    // Should never happen!
                    Debug.Assert(false);
                    throw Shared.DebugTools.NotImplemented(state.ToString());
                }
            }
        }
    }

    private PaletteBorder GetPaletteBorderTab(KryptonPaletteTabButton button, PaletteState state)
    {
        // Have to special case states that do not derive from PaletteTriple
        switch (state)
        {
            case PaletteState.FocusOverride:
                return button.OverrideFocus.Border;
            default:
            {
                var buttonState = GetPaletteTab(button, state);
                if (buttonState != null)
                {
                    return buttonState.Border;
                }
                else
                {
                    // Should never happen!
                    Debug.Assert(false);
                    throw Shared.DebugTools.NotImplemented(state.ToString());
                }
            }
        }
    }

    private PaletteContent GetPaletteContentTab(KryptonPaletteTabButton button, PaletteState state)
    {
        // Have to special case states that do not derive from PaletteTriple
        switch (state)
        {
            case PaletteState.FocusOverride:
                return button.OverrideFocus.Content;
            default:
            {
                var buttonState = GetPaletteTab(button, state);
                if (buttonState != null)
                {
                    return buttonState.Content;
                }
                else
                {
                    // Should never happen!
                    Debug.Assert(false);
                    throw Shared.DebugTools.NotImplemented(state.ToString());
                }
            }
        }
    }

    private PaletteTabTriple GetPaletteTab(KryptonPaletteTabButton button, PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return button.StateDisabled;
            case PaletteState.Normal:
                return button.StateNormal;
            case PaletteState.Tracking:
                return button.StateTracking;
            case PaletteState.Pressed:
                return button.StatePressed;
            case PaletteState.CheckedNormal:
            case PaletteState.CheckedTracking:
            case PaletteState.CheckedPressed:
                return button.StateSelected;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private PaletteBack GetPaletteBackSeparator(KryptonPaletteSeparator separator, PaletteState state)
    {
        var separatorState = GetPaletteSeparator(separator, state);

        if (separatorState != null)
        {
            return separatorState.Back;
        }
        else
        {
            // Should never happen!
            Debug.Assert(false);
            throw Shared.DebugTools.NotImplemented("separatorState == null");
        }
    }

    private PaletteBorder GetPaletteBorderSeparator(KryptonPaletteSeparator separator, PaletteState state)
    {
        var separatorState = GetPaletteSeparator(separator, state);

        if (separatorState != null)
        {
            return separatorState.Border;
        }
        else
        {
            // Should never happen!
            Debug.Assert(false);
            throw Shared.DebugTools.NotImplemented("separatorState == null");
        }
    }

    private PaletteSeparatorPadding GetPaletteSeparator(KryptonPaletteSeparator separator, PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return separator.StateDisabled;
            case PaletteState.Normal:
                return separator.StateNormal;
            case PaletteState.Tracking:
                return separator.StateTracking;
            case PaletteState.Pressed:
                return separator.StatePressed;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private PaletteBack GetPaletteBackControl(KryptonPaletteControl control, PaletteState state)
    {
        var controlState = GetPaletteControl(control, state);

        return controlState.Back;
    }

    private PaletteBorder GetPaletteBorderControl(KryptonPaletteControl control, PaletteState state)
    {
        var controlState = GetPaletteControl(control, state);

        return controlState.Border;
    }

    private PaletteDouble GetPaletteControl(KryptonPaletteControl control, PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return control.StateDisabled;
            case PaletteState.Normal:
                return control.StateNormal;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private PaletteBack GetPaletteBackForm(KryptonPaletteForm form, PaletteState state)
    {
        var controlState = GetPaletteForm(form, state);

        return controlState.Back;
    }

    private PaletteBack GetPaletteBackGridBackground(KryptonPaletteGrid grid, PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return grid.StateDisabled.Background;
            case PaletteState.Normal:
            case PaletteState.ContextNormal:    // Occurs from the TreeGrid
            case PaletteState.Tracking:         // Grid background has no tracking state
                return grid.StateNormal.Background;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private PaletteBack GetPaletteBackGridHeaderColumn(KryptonPaletteGrid grid, PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return grid.StateDisabled.HeaderColumn.Back;
            case PaletteState.Normal:
                return grid.StateNormal.HeaderColumn.Back;
            case PaletteState.Tracking:
                return grid.StateTracking.HeaderColumn.Back;
            case PaletteState.Pressed:
                return grid.StatePressed.HeaderColumn.Back;
            case PaletteState.CheckedNormal:
                return grid.StateSelected.HeaderColumn.Back;
            case PaletteState.BoldedOverride:
                return grid.StateSelected.HeaderColumn.Back;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private PaletteBack GetPaletteBackGridHeaderRow(KryptonPaletteGrid grid, PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return grid.StateDisabled.HeaderRow.Back;
            case PaletteState.Normal:
                return grid.StateNormal.HeaderRow.Back;
            case PaletteState.Tracking:
                return grid.StateTracking.HeaderRow.Back;
            case PaletteState.Pressed:
                return grid.StatePressed.HeaderRow.Back;
            case PaletteState.CheckedNormal:
                return grid.StateSelected.HeaderRow.Back;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private PaletteBack GetPaletteBackGridDataCell(KryptonPaletteGrid grid, PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return grid.StateDisabled.DataCell.Back;
            case PaletteState.Normal:
            case PaletteState.ContextNormal:
            case PaletteState.FocusOverride:
                return grid.StateNormal.DataCell.Back;
            case PaletteState.CheckedNormal:
                return grid.StateSelected.DataCell.Back;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private PaletteBorder GetPaletteBorderGridHeaderColumn(KryptonPaletteGrid grid, PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return grid.StateDisabled.HeaderColumn.Border;
            case PaletteState.Normal:
                return grid.StateNormal.HeaderColumn.Border;
            case PaletteState.Tracking:
                return grid.StateTracking.HeaderColumn.Border;
            case PaletteState.Pressed:
                return grid.StatePressed.HeaderColumn.Border;
            case PaletteState.CheckedNormal:
                return grid.StateSelected.HeaderColumn.Border;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private PaletteBorder GetPaletteBorderGridHeaderRow(KryptonPaletteGrid grid, PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return grid.StateDisabled.HeaderRow.Border;
            case PaletteState.Normal:
                return grid.StateNormal.HeaderRow.Border;
            case PaletteState.Tracking:
                return grid.StateTracking.HeaderRow.Border;
            case PaletteState.Pressed:
                return grid.StatePressed.HeaderRow.Border;
            case PaletteState.CheckedNormal:
                return grid.StateSelected.HeaderRow.Border;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private PaletteBorder GetPaletteBorderGridDataCell(KryptonPaletteGrid grid, PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return grid.StateDisabled.DataCell.Border;
            case PaletteState.Normal:
            case PaletteState.ContextNormal:
            case PaletteState.FocusOverride:
                return grid.StateNormal.DataCell.Border;
            case PaletteState.CheckedNormal:
                return grid.StateSelected.DataCell.Border;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }


    private IPaletteContent GetPaletteContentGridHeaderColumn(KryptonPaletteGrid grid, PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return grid.StateDisabled.HeaderColumn.Content;
            case PaletteState.Normal:
                return grid.StateNormal.HeaderColumn.Content;
            case PaletteState.Tracking:
                return grid.StateTracking.HeaderColumn.Content;
            case PaletteState.Pressed:
                return grid.StatePressed.HeaderColumn.Content;
            case PaletteState.CheckedNormal:
                return grid.StateSelected.HeaderColumn.Content;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private IPaletteContent GetPaletteContentGridHeaderRow(KryptonPaletteGrid grid, PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return grid.StateDisabled.HeaderRow.Content;
            case PaletteState.Normal:
                return grid.StateNormal.HeaderRow.Content;
            case PaletteState.Tracking:
                return grid.StateTracking.HeaderRow.Content;
            case PaletteState.Pressed:
                return grid.StatePressed.HeaderRow.Content;
            case PaletteState.CheckedNormal:
                return grid.StateSelected.HeaderRow.Content;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private IPaletteContent GetPaletteContentGridDataCell(KryptonPaletteGrid grid, PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return grid.StateDisabled.DataCell.Content;
            case PaletteState.Normal:
            case PaletteState.ContextNormal:
            case PaletteState.FocusOverride:
                return grid.StateNormal.DataCell.Content;
            case PaletteState.CheckedNormal:
                return grid.StateSelected.DataCell.Content;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private PaletteBorder GetPaletteBorderForm(KryptonPaletteForm form, PaletteState state)
    {
        var controlState = GetPaletteForm(form, state);

        return controlState.Border;
    }

    private PaletteDouble GetPaletteForm(KryptonPaletteForm form, PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return form.StateInactive;
            case PaletteState.Normal:
                return form.StateActive;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private PaletteBack GetPaletteBackHeader(KryptonPaletteHeader header, PaletteState state)
    {
        var headerState = GetPaletteHeader(header, state);

        return headerState.Back;
    }

    private PaletteBorder GetPaletteBorderHeader(KryptonPaletteHeader header, PaletteState state)
    {
        var headerState = GetPaletteHeader(header, state);

        return headerState.Border;
    }

    private PaletteContent GetPaletteContentHeader(KryptonPaletteHeader header, PaletteState state)
    {
        var headerState = GetPaletteHeader(header, state);

        return headerState.Content;
    }

    private PaletteTriple GetPaletteHeader(KryptonPaletteHeader header, PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return header.StateDisabled;
            case PaletteState.Tracking: // #1729 KHeader does not implement the tracking state, default to normal
            case PaletteState.Normal:
                return header.StateNormal;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private PaletteBack GetPalettePanel(KryptonPalettePanel panel, PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return panel.StateDisabled;

            case PaletteState.Tracking: // #1552 KPanel does not implement the tracking state, default to normal
            case PaletteState.Normal:
                return panel.StateNormal;

            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private PaletteContent GetPaletteLabel(KryptonPaletteLabel label, PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return label.StateDisabled;
            case PaletteState.Normal:
            case PaletteState.ContextNormal:    // Occurs from the TreeGrid
            case PaletteState.Tracking:
            case PaletteState.Pressed:
                return label.StateNormal;
            case PaletteState.FocusOverride:
                return label.OverrideFocus;
            case PaletteState.LinkVisitedOverride:
                return label.OverrideVisited;
            case PaletteState.LinkNotVisitedOverride:
                return label.OverrideNotVisited;
            case PaletteState.LinkPressedOverride:
                return label.OverridePressed;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private PaletteBack GetPaletteBackContextMenuItemSplit(PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return ContextMenu.StateDisabled.ItemSplit.Back;
            case PaletteState.Normal:
                return ContextMenu.StateNormal.ItemSplit.Back;
            case PaletteState.Tracking:
                return ContextMenu.StateHighlight.ItemSplit.Back;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private PaletteBack GetPaletteBackContextMenuItemHighlight(PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return ContextMenu.StateDisabled.ItemHighlight.Back;
            case PaletteState.Normal:
                return ContextMenu.StateNormal.ItemHighlight.Back;
            case PaletteState.Tracking:
                return ContextMenu.StateHighlight.ItemHighlight.Back;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private PaletteBack GetPaletteBackContextMenuItemImage(PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return ContextMenu.StateDisabled.ItemImage.Back;
            case PaletteState.Normal:
                return ContextMenu.StateNormal.ItemImage.Back;
            case PaletteState.CheckedNormal:
                return ContextMenu.StateChecked.ItemImage.Back;
            case PaletteState.CheckedTracking:
                return ContextMenu.StateHighlight.ItemHighlight.Back;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private PaletteBorder GetPaletteBorderContextMenuItemHighlight(PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return ContextMenu.StateDisabled.ItemHighlight.Border;
            case PaletteState.Normal:
                return ContextMenu.StateNormal.ItemHighlight.Border;
            case PaletteState.Tracking:
                return ContextMenu.StateHighlight.ItemHighlight.Border;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private PaletteBorder GetPaletteBorderContextMenuItemSplit(PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return ContextMenu.StateDisabled.ItemSplit.Border;
            case PaletteState.Normal:
                return ContextMenu.StateNormal.ItemSplit.Border;
            case PaletteState.Tracking:
                return ContextMenu.StateHighlight.ItemSplit.Border;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private PaletteBorder GetPaletteBorderContextMenuItemImage(PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return ContextMenu.StateDisabled.ItemImage.Border;
            case PaletteState.Normal:
                return ContextMenu.StateNormal.ItemImage.Border;
            case PaletteState.CheckedNormal:
                return ContextMenu.StateChecked.ItemImage.Border;
            case PaletteState.CheckedTracking:
                return ContextMenu.StateHighlight.ItemHighlight.Border;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private PaletteContent GetPaletteContentContextMenuItemImage(PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return ContextMenu.StateDisabled.ItemImage.Content;
            case PaletteState.Normal:
                return ContextMenu.StateNormal.ItemImage.Content;
            case PaletteState.CheckedNormal:
                return ContextMenu.StateChecked.ItemImage.Content;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private PaletteContent GetPaletteContentContextMenuItemShortcutText(PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return ContextMenu.StateDisabled.ItemShortcutText;
            case PaletteState.Normal:
                return ContextMenu.StateNormal.ItemShortcutText;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private IPaletteContent GetPaletteContentContextMenuTextAlternate(PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return ContextMenu.StateDisabled.ItemTextAlternate;
            case PaletteState.Normal:
                return ContextMenu.StateNormal.ItemTextAlternate;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }

    private IPaletteContent GetPaletteContentContextMenuItemTextStandard(PaletteState state)
    {
        switch (state)
        {
            case PaletteState.Disabled:
                return ContextMenu.StateDisabled.ItemTextStandard;
            case PaletteState.Normal:
                return ContextMenu.StateNormal.ItemTextStandard;
            default:
                // Should never happen!
                Debug.Assert(false);
                throw Shared.DebugTools.NotImplemented(state.ToString());
        }
    }
    #endregion

    #region Implementation
    private void OnMenuToolStatusPaint(object? sender, NeedLayoutEventArgs e)
    {
        // Only raise the need to paint if painting has not been suspended
        if (_suspendCount == 0)
        {
            // Changes to the colors of the menu/tool/status areas always
            // need a new palette updating into the toolstrip manager.
            OnPalettePaint(this, new PaletteLayoutEventArgs(e.NeedLayout, true));
        }
    }

    private void OnNeedPaint(object? sender, NeedLayoutEventArgs e)
    {
        // Only raise the need to paint if updates have not been suspended
        if (_suspendCount == 0)
        {
            // Changing the krypton control colors does not affect the menu/tool/status areas
            OnPalettePaint(this, new PaletteLayoutEventArgs(e.NeedLayout, false));
        }
    }

    private void SetPalette(PaletteBase basePalette)
    {
        if (basePalette != _basePalette)
        {
            Debug.Assert(_basePalette is not null);

            // Unhook from current palette events
            if (_basePalette is not null)
            {
                _basePalette.PalettePaintInternal -= OnPalettePaint;
                _basePalette.ButtonSpecChanged -= OnButtonSpecChanged;
                _basePalette.BasePaletteChanged -= OnBasePaletteChanged;
                _basePalette.BaseRendererChanged -= OnBaseRendererChanged;
            }

            // Remember the new palette
            _basePalette = basePalette;

            // Make sure the redirector passes requests onto the base palette
            _redirector.Target = _basePalette;

            // Update the color table we inherit from
            ToolMenuStatus.BaseKCT = _basePalette.ColorTable;

            // Hook to new palette events
            if (_basePalette != null)
            {
                _basePalette.PalettePaintInternal += OnPalettePaint;
                _basePalette.ButtonSpecChanged += OnButtonSpecChanged;
                _basePalette.BasePaletteChanged += OnBasePaletteChanged;
                _basePalette.BaseRendererChanged += OnBaseRendererChanged;
            }

            // Re-read ColorTable / BasePalette in the designer property grid
            TypeDescriptor.Refresh(this);
        }
    }

    #endregion

    #region Setters and Getters
    /// <summary>Sets the CustomisedKryptonPaletteFilePath to the value of customisedKryptonPaletteFilePathValue.</summary>
    /// <param name="customisedKryptonPaletteFilePathValue">The value of customisedKryptonPaletteFilePathValue.</param>
    public void SetCustomisedKryptonPaletteFilePath(string customisedKryptonPaletteFilePathValue) => CustomisedKryptonPaletteFilePath = customisedKryptonPaletteFilePathValue;

    /// <summary>Gets the CustomisedKryptonPaletteFilePath value.</summary>
    /// <returns>The value of customisedKryptonPaletteFilePathValue.</returns>
    public string GetCustomisedKryptonPaletteFilePath() => CustomisedKryptonPaletteFilePath;

    /// <summary>Sets the PaletteName to the value of value.</summary>
    /// <param name="value">The desired value of PaletteName.</param>
    public void SetPaletteName(string? value) => PaletteName = value;

    /// <summary>Returns the value of the PaletteName.</summary>
    /// <returns>The value of the PaletteName.</returns>
    public string? GetPaletteName() => PaletteName;
    #endregion

    #region Palette Helpers

    /// <summary>
    /// Replaces the internal colour array used by the underlying base palette with the
    /// supplied <paramref name="colors"/> array. After the update the internal colour-table
    /// cache is cleared so the next paint cycle renders with the new scheme.
    /// </summary>
    /// <param name="colors">Array of colours that follow the <see cref="SchemeBaseColors"/> order.</param>
    /// <returns><see langword="true"/> if the update was applied successfully.</returns>
    public bool ApplyBaseColors(Color[] colors)
    {
        if (colors == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(colors));
        }

        if (_basePalette == null)
        {
            return false;
        }

        CopySchemeColors(colors);
        return true;
    }

    #endregion
}
