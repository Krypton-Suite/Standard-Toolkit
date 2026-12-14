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
/// Manual repro for issue #4837: ButtonSpec text is ellipsized when Custom1 corner rounding is positive.
/// </summary>
public class Bug4837ButtonSpecRoundingTextDemo : KryptonForm
{
    public Bug4837ButtonSpecRoundingTextDemo()
    {
        Text = @"Bug #4837 — ButtonSpec text and corner rounding";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(560, 280);
        MinimumSize = new Size(480, 240);

        var instructions = new KryptonWrapLabel
        {
            Dock = DockStyle.Top,
            AutoSize = false,
            Height = 72,
            Text =
                @"Issue #4837: a ButtonSpec using palette button style Custom1." + Environment.NewLine +
                @"Both rows must show the full label ""FeedBack Import""." + Environment.NewLine +
                @"Rounding 15 must not shorten it to an ellipsis. Rounding 0 is the square baseline."
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            ColumnCount = 1,
            RowCount = 4
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

        layout.Controls.Add(Caption(@"Rounding = 0"), 0, 0);
        layout.Controls.Add(CreateHost(0f), 0, 1);
        layout.Controls.Add(Caption(@"Rounding = 15"), 0, 2);
        layout.Controls.Add(CreateHost(15f), 0, 3);

        Controls.Add(layout);
        Controls.Add(instructions);
    }

    private static KryptonLabel Caption(string text) =>
        new KryptonLabel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            Values = { Text = text }
        };

    private static KryptonTextBox CreateHost(float rounding)
    {
        var palette = new KryptonCustomPaletteBase
        {
            BasePaletteMode = KryptonManager.CurrentGlobalPaletteMode
        };
        PaletteBorder border = palette.ButtonStyles.ButtonCustom1.StateCommon.Border;
        border.Draw = InheritBool.True;
        border.Width = 1;
        border.Rounding = rounding;

        var textBox = new KryptonTextBox
        {
            Dock = DockStyle.Fill,
            Text = @"FeedBack Import",
            PaletteMode = PaletteMode.Custom,
            LocalCustomPalette = palette
        };
        textBox.ButtonSpecs.Add(new ButtonSpecAny
        {
            Text = @"FeedBack Import",
            Style = PaletteButtonStyle.Custom1,
            Edge = PaletteRelativeEdgeAlign.Far
        });
        return textBox;
    }
}
