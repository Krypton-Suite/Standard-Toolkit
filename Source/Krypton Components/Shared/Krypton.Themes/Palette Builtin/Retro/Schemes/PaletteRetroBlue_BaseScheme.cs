#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), tobitege et al. 2026 - 2026. All rights reserved.
 */
#endregion

namespace Krypton.Themes;

/// <summary>
/// Norton Commander style blue DOS palette (bright blue workspace, cyan highlights).
/// </summary>
public sealed class PaletteRetroBlue_BaseScheme : PaletteRetroGreen_BaseScheme
{
    private static readonly Color DosBlue = Color.FromArgb(0, 0, 170);
    private static readonly Color DosBlueDark = Color.FromArgb(0, 0, 128);
    private static readonly Color DosCyan = Color.FromArgb(0, 170, 170);
    private static readonly Color DosYellow = Color.FromArgb(255, 255, 0);

    public PaletteRetroBlue_BaseScheme()
    {
        PanelClient = DosBlue;
        PanelAlternative = Color.FromArgb(192, 192, 192);
        ButtonNormalBack1 = DosCyan;
        ButtonNormalBack2 = DosCyan;
        ButtonNormalNavigatorBack1 = DosBlue;
        ButtonNormalNavigatorBack2 = DosBlue;
        ButtonNavigatorTrack1 = DosCyan;
        ButtonNavigatorTrack2 = DosCyan;
        ButtonNavigatorChecked1 = DosCyan;
        ButtonNavigatorChecked2 = DosCyan;
        NavigatorMiniBackColor = DosBlue;

        TextLabelControl = Color.White;
        TextListItem = Color.White;
        TextLabelPanel = Color.White;
        TextButtonNormal = Color.White;
        TextButtonChecked = DosYellow;
        TextButtonFormNormal = Color.White;
        TextButtonFormTracking = DosYellow;
        TextButtonFormPressed = DosYellow;
        ButtonNavigatorText = Color.White;

        StatusStripText = Color.White;
        MenuStripText = Color.White;
        ToolStripText = Color.White;
        FormBorderActive = DosBlue;
        FormBorderHeaderActive = DosBlue;
        FormHeaderShortActive = Color.White;
        FormHeaderLongActive = Color.White;

        GridListNormal1 = DosBlue;
        GridListNormal2 = DosBlueDark;
        GridListSelected = DosCyan;
        GridListPressed1 = DosCyan;
        GridListPressed2 = DosCyan;
        GridDataCellBorder = Color.Black;
        GridDataCellSelected = DosCyan;

        InputControlBackNormal = DosBlueDark;
        InputControlBackInactive = DosBlue;
        InputControlBackDisabled = DosBlueDark;
        InputControlTextNormal = Color.White;
        InputControlTextDisabled = Color.FromArgb(128, 128, 128);
        InputDropDownNormal1 = Color.White;
        InputDropDownDisabled1 = Color.FromArgb(128, 128, 128);

        ContextMenuHeadingBack = DosBlueDark;
        ContextMenuImageColumn = DosBlue;

        RibbonQATMini1 = DosBlue;
        RibbonQATMini2 = DosBlue;
        RibbonQATMini3 = Color.Black;
        RibbonQATMini4 = SharedStaticVariables.EMPTY_COLOR;
        RibbonQATMini5 = SharedStaticVariables.EMPTY_COLOR;
        RibbonQATMini1I = DosBlueDark;
        RibbonQATMini2I = DosBlueDark;
        RibbonQATMini3I = Color.Black;
        RibbonQATMini4I = SharedStaticVariables.EMPTY_COLOR;
        RibbonQATMini5I = SharedStaticVariables.EMPTY_COLOR;
        RibbonQATFullbar1 = DosBlue;
        RibbonQATFullbar2 = DosBlue;
        RibbonQATFullbar3 = Color.Black;
        RibbonQATButtonDark = Color.White;
        RibbonQATButtonLight = Color.FromArgb(192, 192, 192);
        RibbonQATOverflow1 = DosBlue;
        RibbonQATOverflow2 = DosBlue;

        ToolStripBack = DosBlueDark;
        ToolStripBegin = DosBlue;
        ToolStripMiddle = DosBlue;
        ToolStripEnd = DosBlueDark;
        HeaderPrimaryBack1 = DosBlueDark;
        HeaderPrimaryBack2 = DosBlue;
        HeaderText = Color.White;

        RibbonTabTextNormal = Color.White;
        RibbonTabTextChecked = Color.Black;
        RibbonGroupCollapsedText = Color.White;
        RibbonGroupTitleText = Color.White;
        ContextMenuHeadingText = Color.White;
        AppButtonMenuDocsText = Color.White;

        LinkNotVisitedOverridePanel = DosYellow;
        LinkVisitedOverridePanel = Color.FromArgb(255, 170, 255);
        LinkPressedOverridePanel = Color.FromArgb(255, 85, 85);
        LinkNotVisitedOverrideControl = DosYellow;

        TransferSpeedGraphPlot = DosBlue;
        TransferSpeedGraphSeries = DosCyan;
        TransferSpeedGraphGrid = DosCyan;
        TransferSpeedGraphBorder = DosCyan;
        TransferSpeedGraphLabel = Color.White;
        TransferSpeedGraphCrest = Color.White;
        TransferProgressGraphPlot = DosBlue;
        TransferProgressGraphSeries = DosYellow;
        TransferProgressGraphGrid = DosCyan;
        TransferProgressGraphBorder = DosCyan;
        TransferProgressGraphLabel = Color.White;
        TransferProgressGraphCrest = Color.White;
        TransferSpeedGraphPausedPlot = DosBlue;
        TransferSpeedGraphPausedSeries = Color.FromArgb(49, 126, 157);
        TransferSpeedGraphPausedGrid = DosCyan;
        TransferSpeedGraphPausedBorder = DosCyan;
        TransferSpeedGraphPausedLabel = Color.White;
        TransferSpeedGraphPausedCrest = Color.FromArgb(209, 209, 240);
        TransferSpeedGraphCancelledPlot = DosBlue;
        TransferSpeedGraphCancelledSeries = Color.FromArgb(150, 150, 150);
        TransferSpeedGraphCancelledGrid = DosCyan;
        TransferSpeedGraphCancelledBorder = DosCyan;
        TransferSpeedGraphCancelledLabel = Color.White;
        TransferSpeedGraphCancelledCrest = Color.FromArgb(255, 255, 255);
        TransferSpeedGraphErrorPlot = DosBlue;
        TransferSpeedGraphErrorSeries = Color.FromArgb(232, 88, 88);
        TransferSpeedGraphErrorGrid = DosCyan;
        TransferSpeedGraphErrorBorder = DosCyan;
        TransferSpeedGraphErrorLabel = Color.White;
        TransferSpeedGraphErrorCrest = Color.FromArgb(232, 88, 88);
        TransferProgressGraphPausedPlot = DosBlue;
        TransferProgressGraphPausedSeries = Color.FromArgb(203, 203, 118);
        TransferProgressGraphPausedGrid = DosCyan;
        TransferProgressGraphPausedBorder = DosCyan;
        TransferProgressGraphPausedLabel = Color.White;
        TransferProgressGraphPausedCrest = Color.FromArgb(209, 209, 240);
        TransferProgressGraphCancelledPlot = DosBlue;
        TransferProgressGraphCancelledSeries = Color.FromArgb(237, 237, 237);
        TransferProgressGraphCancelledGrid = DosCyan;
        TransferProgressGraphCancelledBorder = DosCyan;
        TransferProgressGraphCancelledLabel = Color.White;
        TransferProgressGraphCancelledCrest = Color.FromArgb(255, 255, 255);
        TransferProgressGraphErrorPlot = DosBlue;
        TransferProgressGraphErrorSeries = Color.FromArgb(232, 88, 88);
        TransferProgressGraphErrorGrid = DosCyan;
        TransferProgressGraphErrorBorder = DosCyan;
        TransferProgressGraphErrorLabel = Color.White;
        TransferProgressGraphErrorCrest = Color.FromArgb(232, 88, 88);
        EqualizerFace = DosBlue;
        EqualizerLabel = Color.White;
        EqualizerLow = Color.White;
        EqualizerMid = Color.White;
        EqualizerHigh = DosYellow;
        EqualizerOff = Color.FromArgb(192, 192, 192);
        EqualizerPeak = DosYellow;
        EqualizerThumb = DosCyan;
        ProgressBarValue = SharedStaticVariables.EMPTY_COLOR;
        ProgressBarLow = Color.Red;
        ProgressBarMedium = Color.Orange;
        ProgressBarHigh = SharedStaticVariables.EMPTY_COLOR;
    }
}
