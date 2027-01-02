#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace TestForm;

/// <summary>
/// Repro for issue #5022: Visual Studio designer PaletteMode and colour drop-downs must stay responsive.
/// </summary>
public partial class Bug5022DesignerDropdownDemo : KryptonForm
{
    public Bug5022DesignerDropdownDemo()
    {
        InitializeComponent();
        kryptonPropertyGrid1.SelectedObject = kryptonManager1;
        EnumeratePaletteModes();
    }

    private void kbtnSelectManager_Click(object sender, EventArgs e) =>
        kryptonPropertyGrid1.SelectedObject = kryptonManager1;

    private void kbtnSelectButton_Click(object sender, EventArgs e) =>
        kryptonPropertyGrid1.SelectedObject = kryptonButton1;

    private void kbtnSelectColour_Click(object sender, EventArgs e) =>
        kryptonPropertyGrid1.SelectedObject = kryptonColorButton1;

    private void kbtnSelectPalette_Click(object sender, EventArgs e) =>
        kryptonPropertyGrid1.SelectedObject = kryptonPalette1;

    private void kbtnEnumerate_Click(object sender, EventArgs e) => EnumeratePaletteModes();

    private void EnumeratePaletteModes()
    {
        var converter = new PaletteModeConverter();
        var watch = Stopwatch.StartNew();
        var first = converter.GetStandardValues(null);
        watch.Stop();
        var firstMs = watch.ElapsedMilliseconds;
        var firstCount = first?.Count ?? 0;

        watch.Restart();
        var second = converter.GetStandardValues(null);
        watch.Stop();

        var extraPresent = false;
        if (first != null)
        {
            foreach (var value in first)
            {
                if (value is PaletteMode mode && mode == PaletteMode.VisualStudio2022Dark)
                {
                    extraPresent = true;
                    break;
                }
            }
        }

        klblStatus.Text =
            $"PaletteMode values: {firstCount} (repeat {second?.Count ?? 0}). " +
            $"First enumerate {firstMs} ms, repeat {watch.ElapsedMilliseconds} ms. " +
            $"Extra themes listed: {(extraPresent ? "yes" : "no")}. " +
            "Open this form in the Visual Studio designer and use GlobalPaletteMode, PaletteMode, BasePaletteMode, SelectedColor, and StateCommon.Back.Color1. The drop-downs should open immediately and keep extra themes.";
    }
}
