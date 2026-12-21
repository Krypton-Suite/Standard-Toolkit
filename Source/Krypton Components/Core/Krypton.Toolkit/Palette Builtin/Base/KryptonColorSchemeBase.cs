#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac & Ahmed Abdelhameed, tobitege et al. 2025 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit;

public abstract class KryptonColorSchemeBase
{
    #region Variables

    public abstract Color TextLabelControl                 { get; set; }
    public abstract Color TextListItem                     { get; set; }
    public abstract Color TextButtonNormal                 { get; set; }
    public abstract Color TextButtonChecked                { get; set; }
    public abstract Color ButtonTextTracking               { get; set; }
    public abstract Color ButtonNormalBorder               { get; set; }
    public abstract Color ButtonNormalDefaultBorder        { get; set; }
    public abstract Color ButtonNormalBack1                { get; set; }
    public abstract Color ButtonNormalBack2                { get; set; }
    public abstract Color ButtonNormalDefaultBack1         { get; set; }
    public abstract Color ButtonNormalDefaultBack2         { get; set; }
    public abstract Color ButtonNormalNavigatorBack1       { get; set; }
    public abstract Color ButtonNormalNavigatorBack2       { get; set; }
    public abstract Color PanelClient                      { get; set; }
    public abstract Color PanelAlternative                 { get; set; }
    public abstract Color ControlBorder                    { get; set; }
    public abstract Color SeparatorHighBorder1             { get; set; }
    public abstract Color SeparatorHighBorder2             { get; set; }
    public abstract Color HeaderPrimaryBack1               { get; set; }
    public abstract Color HeaderPrimaryBack2               { get; set; }
    public abstract Color HeaderSecondaryBack1             { get; set; }
    public abstract Color HeaderSecondaryBack2             { get; set; }
    public abstract Color HeaderText                       { get; set; }
    public abstract Color StatusStripText                  { get; set; }
    public abstract Color ButtonBorder                     { get; set; }
    public abstract Color SeparatorLight                   { get; set; }
    public abstract Color SeparatorDark                    { get; set; }
    public abstract Color GripLight                        { get; set; }
    public abstract Color GripDark                         { get; set; }
    public abstract Color ToolStripBack                    { get; set; }
    public abstract Color StatusStripLight                 { get; set; }
    public abstract Color StatusStripDark                  { get; set; }
    public abstract Color ImageMargin                      { get; set; }
    public abstract Color ToolStripBegin                   { get; set; }
    public abstract Color ToolStripMiddle                  { get; set; }
    public abstract Color ToolStripEnd                     { get; set; }
    public abstract Color OverflowBegin                    { get; set; }
    public abstract Color OverflowMiddle                   { get; set; }
    public abstract Color OverflowEnd                      { get; set; }
    public abstract Color ToolStripBorder                  { get; set; }
    public abstract Color FormBorderActive                 { get; set; }
    public abstract Color FormBorderInactive               { get; set; }
    public abstract Color FormBorderActiveLight            { get; set; }
    public abstract Color FormBorderActiveDark             { get; set; }
    public abstract Color FormBorderInactiveLight          { get; set; }
    public abstract Color FormBorderInactiveDark           { get; set; }
    public abstract Color FormBorderHeaderActive           { get; set; }
    public abstract Color FormBorderHeaderInactive         { get; set; }
    public abstract Color FormBorderHeaderActive1          { get; set; }
    public abstract Color FormBorderHeaderActive2          { get; set; }
    public abstract Color FormBorderHeaderInactive1        { get; set; }
    public abstract Color FormBorderHeaderInactive2        { get; set; }
    public abstract Color FormHeaderShortActive            { get; set; }
    public abstract Color FormHeaderShortInactive          { get; set; }
    public abstract Color FormHeaderLongActive             { get; set; }
    public abstract Color FormHeaderLongInactive           { get; set; }
    public abstract Color FormButtonBorderTrack            { get; set; }
    public abstract Color FormButtonBack1Track             { get; set; }
    public abstract Color FormButtonBack2Track             { get; set; }
    public abstract Color FormButtonBorderPressed          { get; set; }
    public abstract Color FormButtonBack1Pressed           { get; set; }
    public abstract Color FormButtonBack2Pressed           { get; set; }
    public abstract Color TextButtonFormNormal             { get; set; }
    public abstract Color TextButtonFormTracking           { get; set; }
    public abstract Color TextButtonFormPressed            { get; set; }
    public abstract Color LinkNotVisitedOverrideControl    { get; set; }
    public abstract Color LinkVisitedOverrideControl       { get; set; }
    public abstract Color LinkPressedOverrideControl       { get; set; }
    public abstract Color LinkNotVisitedOverridePanel      { get; set; }
    public abstract Color LinkVisitedOverridePanel         { get; set; }
    public abstract Color LinkPressedOverridePanel         { get; set; }
    public abstract Color TextLabelPanel                   { get; set; }
    public abstract Color RibbonTabTextNormal              { get; set; }
    public abstract Color RibbonTabTextChecked             { get; set; }
    public abstract Color RibbonTabSelected1               { get; set; }
    public abstract Color RibbonTabSelected2               { get; set; }
    public abstract Color RibbonTabSelected3               { get; set; }
    public abstract Color RibbonTabSelected4               { get; set; }
    public abstract Color RibbonTabSelected5               { get; set; }
    public abstract Color RibbonTabTracking1               { get; set; }
    public abstract Color RibbonTabTracking2               { get; set; }
    public abstract Color RibbonTabHighlight1              { get; set; }
    public abstract Color RibbonTabHighlight2              { get; set; }
    public abstract Color RibbonTabHighlight3              { get; set; }
    public abstract Color RibbonTabHighlight4              { get; set; }
    public abstract Color RibbonTabHighlight5              { get; set; }
    public abstract Color RibbonTabSeparatorColor          { get; set; }
    public abstract Color RibbonGroupsArea1                { get; set; }
    public abstract Color RibbonGroupsArea2                { get; set; }
    public abstract Color RibbonGroupsArea3                { get; set; }
    public abstract Color RibbonGroupsArea4                { get; set; }
    public abstract Color RibbonGroupsArea5                { get; set; }
    public abstract Color RibbonGroupBorder1               { get; set; }
    public abstract Color RibbonGroupBorder2               { get; set; }
    public abstract Color RibbonGroupTitle1                { get; set; }
    public abstract Color RibbonGroupTitle2                { get; set; }
    public abstract Color RibbonGroupBorderContext1        { get; set; }
    public abstract Color RibbonGroupBorderContext2        { get; set; }
    public abstract Color RibbonGroupTitleContext1         { get; set; }
    public abstract Color RibbonGroupTitleContext2         { get; set; }
    public abstract Color RibbonGroupDialogDark            { get; set; }
    public abstract Color RibbonGroupDialogLight           { get; set; }
    public abstract Color RibbonGroupTitleTracking1        { get; set; }
    public abstract Color RibbonGroupTitleTracking2        { get; set; }
    public abstract Color RibbonMinimizeBarDark            { get; set; }
    public abstract Color RibbonMinimizeBarLight           { get; set; }
    public abstract Color RibbonGroupCollapsedBorder1      { get; set; }
    public abstract Color RibbonGroupCollapsedBorder2      { get; set; }
    public abstract Color RibbonGroupCollapsedBorder3      { get; set; }
    public abstract Color RibbonGroupCollapsedBorder4      { get; set; }
    public abstract Color RibbonGroupCollapsedBack1        { get; set; }
    public abstract Color RibbonGroupCollapsedBack2        { get; set; }
    public abstract Color RibbonGroupCollapsedBack3        { get; set; }
    public abstract Color RibbonGroupCollapsedBack4        { get; set; }
    public abstract Color RibbonGroupCollapsedBorderT1     { get; set; }
    public abstract Color RibbonGroupCollapsedBorderT2     { get; set; }
    public abstract Color RibbonGroupCollapsedBorderT3     { get; set; }
    public abstract Color RibbonGroupCollapsedBorderT4     { get; set; }
    public abstract Color RibbonGroupCollapsedBackT1       { get; set; }
    public abstract Color RibbonGroupCollapsedBackT2       { get; set; }
    public abstract Color RibbonGroupCollapsedBackT3       { get; set; }
    public abstract Color RibbonGroupCollapsedBackT4       { get; set; }
    public abstract Color RibbonGroupFrameBorder1          { get; set; }
    public abstract Color RibbonGroupFrameBorder2          { get; set; }
    public abstract Color RibbonGroupFrameInside1          { get; set; }
    public abstract Color RibbonGroupFrameInside2          { get; set; }
    public abstract Color RibbonGroupFrameInside3          { get; set; }
    public abstract Color RibbonGroupFrameInside4          { get; set; }
    public abstract Color RibbonGroupCollapsedText         { get; set; }
    public abstract Color RibbonGroupTextTracking          { get; set; }
    public abstract Color RibbonGroupButtonText            { get; set; }
    public abstract Color AlternatePressedBack1            { get; set; }
    public abstract Color AlternatePressedBack2            { get; set; }
    public abstract Color AlternatePressedBorder1          { get; set; }
    public abstract Color AlternatePressedBorder2          { get; set; }
    public abstract Color FormButtonBack1Checked           { get; set; }
    public abstract Color FormButtonBack2Checked           { get; set; }
    public abstract Color FormButtonBorderCheck            { get; set; }
    public abstract Color FormButtonBack1CheckTrack        { get; set; }
    public abstract Color FormButtonBack2CheckTrack        { get; set; }
    public abstract Color RibbonQATMini1                   { get; set; }
    public abstract Color RibbonQATMini2                   { get; set; }
    public abstract Color RibbonQATMini3                   { get; set; }
    public abstract Color RibbonQATMini4                   { get; set; }
    public abstract Color RibbonQATMini5                   { get; set; }
    public abstract Color RibbonQATMini1I                  { get; set; }
    public abstract Color RibbonQATMini2I                  { get; set; }
    public abstract Color RibbonQATMini3I                  { get; set; }
    public abstract Color RibbonQATMini4I                  { get; set; }
    public abstract Color RibbonQATMini5I                  { get; set; }
    public abstract Color RibbonQATFullbar1                { get; set; }
    public abstract Color RibbonQATFullbar2                { get; set; }
    public abstract Color RibbonQATFullbar3                { get; set; }
    public abstract Color RibbonQATButtonDark              { get; set; }
    public abstract Color RibbonQATButtonLight             { get; set; }
    public abstract Color RibbonQATOverflow1               { get; set; }
    public abstract Color RibbonQATOverflow2               { get; set; }
    public abstract Color RibbonGroupSeparatorDark         { get; set; }
    public abstract Color RibbonGroupSeparatorLight        { get; set; }
    public abstract Color ButtonClusterButtonBack1         { get; set; }
    public abstract Color ButtonClusterButtonBack2         { get; set; }
    public abstract Color ButtonClusterButtonBorder1       { get; set; }
    public abstract Color ButtonClusterButtonBorder2       { get; set; }
    public abstract Color NavigatorMiniBackColor           { get; set; }
    public abstract Color GridListNormal1                  { get; set; }
    public abstract Color GridListNormal2                  { get; set; }
    public abstract Color GridListPressed1                 { get; set; }
    public abstract Color GridListPressed2                 { get; set; }
    public abstract Color GridListSelected                 { get; set; }
    public abstract Color GridSheetColNormal1              { get; set; }
    public abstract Color GridSheetColNormal2              { get; set; }
    public abstract Color GridSheetColPressed1             { get; set; }
    public abstract Color GridSheetColPressed2             { get; set; }
    public abstract Color GridSheetColSelected1            { get; set; }
    public abstract Color GridSheetColSelected2            { get; set; }
    public abstract Color GridSheetRowNormal               { get; set; }
    public abstract Color GridSheetRowPressed              { get; set; }
    public abstract Color GridSheetRowSelected             { get; set; }
    public abstract Color GridDataCellBorder               { get; set; }
    public abstract Color GridDataCellSelected             { get; set; }
    public abstract Color InputControlTextNormal           { get; set; }
    public abstract Color InputControlTextDisabled         { get; set; }
    public abstract Color InputControlBorderNormal         { get; set; }
    public abstract Color InputControlBorderDisabled       { get; set; }
    public abstract Color InputControlBackNormal           { get; set; }
    public abstract Color InputControlBackDisabled         { get; set; }
    public abstract Color InputControlBackInactive         { get; set; }
    public abstract Color InputDropDownNormal1             { get; set; }
    public abstract Color InputDropDownNormal2             { get; set; }
    public abstract Color InputDropDownDisabled1           { get; set; }
    public abstract Color InputDropDownDisabled2           { get; set; }
    public abstract Color ContextMenuHeadingBack           { get; set; }
    public abstract Color ContextMenuHeadingText           { get; set; }
    public abstract Color ContextMenuImageColumn           { get; set; }
    public abstract Color AppButtonBack1                   { get; set; }
    public abstract Color AppButtonBack2                   { get; set; }
    public abstract Color AppButtonBorder                  { get; set; }
    public abstract Color AppButtonOuter1                  { get; set; }
    public abstract Color AppButtonOuter2                  { get; set; }
    public abstract Color AppButtonOuter3                  { get; set; }
    public abstract Color AppButtonInner1                  { get; set; }
    public abstract Color AppButtonInner2                  { get; set; }
    public abstract Color AppButtonMenuDocsBack            { get; set; }
    public abstract Color AppButtonMenuDocsText            { get; set; }
    public abstract Color SeparatorHighInternalBorder1     { get; set; }
    public abstract Color SeparatorHighInternalBorder2     { get; set; }
    public abstract Color RibbonGalleryBorder              { get; set; }
    public abstract Color RibbonGalleryBackNormal          { get; set; }
    public abstract Color RibbonGalleryBackTracking        { get; set; }
    public abstract Color RibbonGalleryBack1               { get; set; }
    public abstract Color RibbonGalleryBack2               { get; set; }
    public abstract Color RibbonTabTracking3               { get; set; }
    public abstract Color RibbonTabTracking4               { get; set; }
    public abstract Color RibbonGroupBorder3               { get; set; }
    public abstract Color RibbonGroupBorder4               { get; set; }
    public abstract Color RibbonGroupBorder5               { get; set; }
    public abstract Color RibbonGroupTitleText             { get; set; }
    public abstract Color RibbonDropArrowLight             { get; set; }
    public abstract Color RibbonDropArrowDark              { get; set; }
    public abstract Color HeaderDockInactiveBack1          { get; set; }
    public abstract Color HeaderDockInactiveBack2          { get; set; }
    public abstract Color ButtonNavigatorBorder            { get; set; }
    public abstract Color ButtonNavigatorText              { get; set; }
    public abstract Color ButtonNavigatorTrack1            { get; set; }
    public abstract Color ButtonNavigatorTrack2            { get; set; }
    public abstract Color ButtonNavigatorPressed1          { get; set; }
    public abstract Color ButtonNavigatorPressed2          { get; set; }
    public abstract Color ButtonNavigatorChecked1          { get; set; }
    public abstract Color ButtonNavigatorChecked2          { get; set; }
    public abstract Color ToolTipBottom                    { get; set; }
    public abstract Color MenuItemText                     { get; set; }
    public abstract Color MenuMarginGradientStart          { get; set; }
    public abstract Color MenuMarginGradientMiddle         { get; set; }
    public abstract Color MenuMarginGradientEnd            { get; set; }
    public abstract Color DisabledMenuItemText             { get; set; }
    public abstract Color MenuStripText                    { get; set; }
    public abstract Color ToolStripText                    { get; set; }
    public abstract Color TrackBarTickMarks                { get; set; }
    public abstract Color TrackBarTopTrack                 { get; set; }
    public abstract Color TrackBarBottomTrack              { get; set; }
    public abstract Color TrackBarFillTrack                { get; set; }
    public abstract Color TrackBarOutsidePosition          { get; set; }
    public abstract Color TrackBarBorderPosition           { get; set; }
    public abstract Color TransferSpeedGraphPlot           { get; set; }
    public abstract Color TransferSpeedGraphSeries         { get; set; }
    public abstract Color TransferSpeedGraphGrid           { get; set; }
    public abstract Color TransferSpeedGraphBorder         { get; set; }
    public abstract Color TransferSpeedGraphLabel          { get; set; }
    public abstract Color EqualizerFace                    { get; set; }
    public abstract Color EqualizerLabel                   { get; set; }
    public abstract Color EqualizerLow                     { get; set; }
    public abstract Color EqualizerMid                     { get; set; }
    public abstract Color EqualizerHigh                    { get; set; }
    public abstract Color EqualizerOff                     { get; set; }
    public abstract Color EqualizerPeak                    { get; set; }
    public abstract Color EqualizerThumb                   { get; set; }
    public abstract Color ProgressBarValue                 { get; set; }
    public abstract Color ProgressBarLow                   { get; set; }
    public abstract Color ProgressBarMedium                { get; set; }
    public abstract Color ProgressBarHigh                  { get; set; }
    public abstract Color TransferProgressGraphPlot        { get; set; }
    public abstract Color TransferProgressGraphSeries      { get; set; }
    public abstract Color TransferProgressGraphGrid        { get; set; }
    public abstract Color TransferProgressGraphBorder      { get; set; }
    public abstract Color TransferProgressGraphLabel       { get; set; }

    /// <summary>
    /// Series crest stroke for the transfer-speed graph.
    /// </summary>
    /// <remarks>
    /// Virtual so existing <see cref="KryptonColorSchemeBase"/> subclasses keep compiling.
    /// <see cref="Color.Empty"/> lets the graph derive a crest from the series fill.
    /// </remarks>
    public virtual Color TransferSpeedGraphCrest { get; set; } = Color.Empty;

    /// <summary>
    /// Series crest stroke for the transfer-progress graph.
    /// </summary>
    /// <remarks>
    /// Virtual so existing <see cref="KryptonColorSchemeBase"/> subclasses keep compiling.
    /// <see cref="Color.Empty"/> lets the graph derive a crest from the series fill.
    /// </remarks>
    public virtual Color TransferProgressGraphCrest { get; set; } = Color.Empty;

    /// <summary>Plot background for the paused transfer-speed graph. Empty falls back to the normal plot.</summary>
    public virtual Color TransferSpeedGraphPausedPlot { get; set; } = Color.Empty;

    /// <summary>Series fill for the paused transfer-speed graph. Empty falls back to the normal series.</summary>
    public virtual Color TransferSpeedGraphPausedSeries { get; set; } = Color.Empty;

    /// <summary>Grid lines for the paused transfer-speed graph. Empty falls back to the normal grid.</summary>
    public virtual Color TransferSpeedGraphPausedGrid { get; set; } = Color.Empty;

    /// <summary>Chart frame border for the paused transfer-speed graph. Empty falls back to the normal border.</summary>
    public virtual Color TransferSpeedGraphPausedBorder { get; set; } = Color.Empty;

    /// <summary>Speed-label text for the paused transfer-speed graph. Empty falls back to the normal label.</summary>
    public virtual Color TransferSpeedGraphPausedLabel { get; set; } = Color.Empty;

    /// <summary>Series crest stroke for the paused transfer-speed graph. Empty falls back to the normal crest.</summary>
    public virtual Color TransferSpeedGraphPausedCrest { get; set; } = Color.Empty;

    /// <summary>Plot background for the cancelled transfer-speed graph. Empty falls back to the normal plot.</summary>
    public virtual Color TransferSpeedGraphCancelledPlot { get; set; } = Color.Empty;

    /// <summary>Series fill for the cancelled transfer-speed graph. Empty falls back to the normal series.</summary>
    public virtual Color TransferSpeedGraphCancelledSeries { get; set; } = Color.Empty;

    /// <summary>Grid lines for the cancelled transfer-speed graph. Empty falls back to the normal grid.</summary>
    public virtual Color TransferSpeedGraphCancelledGrid { get; set; } = Color.Empty;

    /// <summary>Chart frame border for the cancelled transfer-speed graph. Empty falls back to the normal border.</summary>
    public virtual Color TransferSpeedGraphCancelledBorder { get; set; } = Color.Empty;

    /// <summary>Speed-label text for the cancelled transfer-speed graph. Empty falls back to the normal label.</summary>
    public virtual Color TransferSpeedGraphCancelledLabel { get; set; } = Color.Empty;

    /// <summary>Series crest stroke for the cancelled transfer-speed graph. Empty falls back to the normal crest.</summary>
    public virtual Color TransferSpeedGraphCancelledCrest { get; set; } = Color.Empty;

    /// <summary>Plot background for the error transfer-speed graph. Empty falls back to the normal plot.</summary>
    public virtual Color TransferSpeedGraphErrorPlot { get; set; } = Color.Empty;

    /// <summary>Series fill for the error transfer-speed graph. Empty falls back to the normal series.</summary>
    public virtual Color TransferSpeedGraphErrorSeries { get; set; } = Color.Empty;

    /// <summary>Grid lines for the error transfer-speed graph. Empty falls back to the normal grid.</summary>
    public virtual Color TransferSpeedGraphErrorGrid { get; set; } = Color.Empty;

    /// <summary>Chart frame border for the error transfer-speed graph. Empty falls back to the normal border.</summary>
    public virtual Color TransferSpeedGraphErrorBorder { get; set; } = Color.Empty;

    /// <summary>Speed-label text for the error transfer-speed graph. Empty falls back to the normal label.</summary>
    public virtual Color TransferSpeedGraphErrorLabel { get; set; } = Color.Empty;

    /// <summary>Series crest stroke for the error transfer-speed graph. Empty falls back to the normal crest.</summary>
    public virtual Color TransferSpeedGraphErrorCrest { get; set; } = Color.Empty;

    /// <summary>Plot background for the paused transfer-progress graph. Empty falls back to the normal plot.</summary>
    public virtual Color TransferProgressGraphPausedPlot { get; set; } = Color.Empty;

    /// <summary>Series fill for the paused transfer-progress graph. Empty falls back to the normal series.</summary>
    public virtual Color TransferProgressGraphPausedSeries { get; set; } = Color.Empty;

    /// <summary>Grid lines for the paused transfer-progress graph. Empty falls back to the normal grid.</summary>
    public virtual Color TransferProgressGraphPausedGrid { get; set; } = Color.Empty;

    /// <summary>Chart frame border for the paused transfer-progress graph. Empty falls back to the normal border.</summary>
    public virtual Color TransferProgressGraphPausedBorder { get; set; } = Color.Empty;

    /// <summary>Progress-label text for the paused transfer-progress graph. Empty falls back to the normal label.</summary>
    public virtual Color TransferProgressGraphPausedLabel { get; set; } = Color.Empty;

    /// <summary>Series crest stroke for the paused transfer-progress graph. Empty falls back to the normal crest.</summary>
    public virtual Color TransferProgressGraphPausedCrest { get; set; } = Color.Empty;

    /// <summary>Plot background for the cancelled transfer-progress graph. Empty falls back to the normal plot.</summary>
    public virtual Color TransferProgressGraphCancelledPlot { get; set; } = Color.Empty;

    /// <summary>Series fill for the cancelled transfer-progress graph. Empty falls back to the normal series.</summary>
    public virtual Color TransferProgressGraphCancelledSeries { get; set; } = Color.Empty;

    /// <summary>Grid lines for the cancelled transfer-progress graph. Empty falls back to the normal grid.</summary>
    public virtual Color TransferProgressGraphCancelledGrid { get; set; } = Color.Empty;

    /// <summary>Chart frame border for the cancelled transfer-progress graph. Empty falls back to the normal border.</summary>
    public virtual Color TransferProgressGraphCancelledBorder { get; set; } = Color.Empty;

    /// <summary>Progress-label text for the cancelled transfer-progress graph. Empty falls back to the normal label.</summary>
    public virtual Color TransferProgressGraphCancelledLabel { get; set; } = Color.Empty;

    /// <summary>Series crest stroke for the cancelled transfer-progress graph. Empty falls back to the normal crest.</summary>
    public virtual Color TransferProgressGraphCancelledCrest { get; set; } = Color.Empty;

    /// <summary>Plot background for the error transfer-progress graph. Empty falls back to the normal plot.</summary>
    public virtual Color TransferProgressGraphErrorPlot { get; set; } = Color.Empty;

    /// <summary>Series fill for the error transfer-progress graph. Empty falls back to the normal series.</summary>
    public virtual Color TransferProgressGraphErrorSeries { get; set; } = Color.Empty;

    /// <summary>Grid lines for the error transfer-progress graph. Empty falls back to the normal grid.</summary>
    public virtual Color TransferProgressGraphErrorGrid { get; set; } = Color.Empty;

    /// <summary>Chart frame border for the error transfer-progress graph. Empty falls back to the normal border.</summary>
    public virtual Color TransferProgressGraphErrorBorder { get; set; } = Color.Empty;

    /// <summary>Progress-label text for the error transfer-progress graph. Empty falls back to the normal label.</summary>
    public virtual Color TransferProgressGraphErrorLabel { get; set; } = Color.Empty;

    /// <summary>Series crest stroke for the error transfer-progress graph. Empty falls back to the normal crest.</summary>
    public virtual Color TransferProgressGraphErrorCrest { get; set; } = Color.Empty;

    /// <summary>
    /// Authors paused, cancelled, and error graph slots from the current Normal plot, series, grid, border, label, and crest.
    /// </summary>
    /// <remarks>
    /// Helpers that overwrite Normal graph colours at runtime call this so state looks stay contrast-safe.
    /// Paused series are muted, cancelled series are gray, and error series are red-tinted.
    /// </remarks>
    public void ApplyTransferGraphStateDefaults()
    {
        ApplyTransferGraphFamilyStateDefaults(false);
        ApplyTransferGraphFamilyStateDefaults(true);
    }

    private void ApplyTransferGraphFamilyStateDefaults(bool progress)
    {
        Color plot = progress ? TransferProgressGraphPlot : TransferSpeedGraphPlot;
        Color series = progress ? TransferProgressGraphSeries : TransferSpeedGraphSeries;
        Color grid = progress ? TransferProgressGraphGrid : TransferSpeedGraphGrid;
        Color border = progress ? TransferProgressGraphBorder : TransferSpeedGraphBorder;
        Color label = progress ? TransferProgressGraphLabel : TransferSpeedGraphLabel;
        Color crest = progress ? TransferProgressGraphCrest : TransferSpeedGraphCrest;

        Color pausedSeries = MuteGraphSeries(series, plot);
        Color cancelledSeries = CancelGraphSeries(series, plot);
        Color errorSeries = ErrorGraphSeries(plot);
        Color pausedCrest = MuteGraphSeries(crest.IsEmpty ? series : crest, plot);
        Color cancelledCrest = CancelGraphSeries(crest.IsEmpty ? series : crest, plot);
        Color errorCrest = ErrorGraphSeries(plot);

        if (progress)
        {
            TransferProgressGraphPausedPlot = plot;
            TransferProgressGraphPausedSeries = pausedSeries;
            TransferProgressGraphPausedGrid = grid;
            TransferProgressGraphPausedBorder = border;
            TransferProgressGraphPausedLabel = label;
            TransferProgressGraphPausedCrest = pausedCrest;
            TransferProgressGraphCancelledPlot = plot;
            TransferProgressGraphCancelledSeries = cancelledSeries;
            TransferProgressGraphCancelledGrid = grid;
            TransferProgressGraphCancelledBorder = border;
            TransferProgressGraphCancelledLabel = label;
            TransferProgressGraphCancelledCrest = cancelledCrest;
            TransferProgressGraphErrorPlot = plot;
            TransferProgressGraphErrorSeries = errorSeries;
            TransferProgressGraphErrorGrid = grid;
            TransferProgressGraphErrorBorder = border;
            TransferProgressGraphErrorLabel = label;
            TransferProgressGraphErrorCrest = errorCrest;
        }
        else
        {
            TransferSpeedGraphPausedPlot = plot;
            TransferSpeedGraphPausedSeries = pausedSeries;
            TransferSpeedGraphPausedGrid = grid;
            TransferSpeedGraphPausedBorder = border;
            TransferSpeedGraphPausedLabel = label;
            TransferSpeedGraphPausedCrest = pausedCrest;
            TransferSpeedGraphCancelledPlot = plot;
            TransferSpeedGraphCancelledSeries = cancelledSeries;
            TransferSpeedGraphCancelledGrid = grid;
            TransferSpeedGraphCancelledBorder = border;
            TransferSpeedGraphCancelledLabel = label;
            TransferSpeedGraphCancelledCrest = cancelledCrest;
            TransferSpeedGraphErrorPlot = plot;
            TransferSpeedGraphErrorSeries = errorSeries;
            TransferSpeedGraphErrorGrid = grid;
            TransferSpeedGraphErrorBorder = border;
            TransferSpeedGraphErrorLabel = label;
            TransferSpeedGraphErrorCrest = errorCrest;
        }
    }

    private static Color MuteGraphSeries(Color series, Color plot)
    {
        int gray = (int)Math.Round((0.2126 * series.R) + (0.7152 * series.G) + (0.0722 * series.B));
        Color muted = BlendGraphColor(series, Color.FromArgb(gray, gray, gray), 0.45);
        muted = BlendGraphColor(muted, plot, 0.18);
        return EnsureGraphContrast(muted, plot);
    }

    private static Color CancelGraphSeries(Color series, Color plot)
    {
        int gray = (int)Math.Round((0.2126 * series.R) + (0.7152 * series.G) + (0.0722 * series.B));
        gray = GraphLuma(plot) < 128 ? Math.Max(gray, 150) : Math.Min(gray, 110);
        return EnsureGraphContrast(Color.FromArgb(gray, gray, gray), plot);
    }

    private static Color ErrorGraphSeries(Color plot)
    {
        Color red = GraphLuma(plot) < 128
            ? Color.FromArgb(232, 88, 88)
            : Color.FromArgb(176, 32, 32);
        return EnsureGraphContrast(red, plot);
    }

    private static Color EnsureGraphContrast(Color foreground, Color background)
    {
        Color result = foreground;
        for (int i = 0; i < 24 && !CommonHelper.HasReadableContrast(result, background, 3.0); i++)
        {
            result = GraphLuma(background) < 128
                ? BlendGraphColor(result, Color.White, 0.12)
                : BlendGraphColor(result, Color.Black, 0.12);
        }

        return result;
    }

    private static Color BlendGraphColor(Color from, Color to, double amount) =>
        Color.FromArgb(
            (int)Math.Round(from.R * (1 - amount) + to.R * amount),
            (int)Math.Round(from.G * (1 - amount) + to.G * amount),
            (int)Math.Round(from.B * (1 - amount) + to.B * amount));

    private static double GraphLuma(Color color) =>
        (0.2126 * color.R) + (0.7152 * color.G) + (0.0722 * color.B);

    #endregion
}
