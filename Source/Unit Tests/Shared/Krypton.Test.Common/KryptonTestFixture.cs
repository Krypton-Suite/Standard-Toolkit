#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2027. All rights reserved.
 */
#endregion

using Krypton.Toolkit;

namespace Krypton.Test.Common;

/// <summary>
/// Restores <see cref="KryptonManager.CurrentGlobalPaletteMode"/> and
/// <see cref="KryptonManager.UseKryptonEditors"/> after each test so later tests do not depend on order.
/// </summary>
public abstract class KryptonTestFixture
{
    private PaletteMode _previousMode;
    private DesignerEditorStyle _previousUseKryptonEditorStyle;

    [SetUp]
    public void CaptureGlobalPalette()
    {
        _previousMode = KryptonManager.CurrentGlobalPaletteMode;
        _previousUseKryptonEditorStyle = KryptonManager.KryptonEditorStyle;
    }

    [TearDown]
    public void RestoreGlobalPalette()
    {
        KryptonManager.KryptonEditorStyle = _previousUseKryptonEditorStyle;

        if (KryptonManager.CurrentGlobalPaletteMode == _previousMode)
        {
            return;
        }

        using var manager = new KryptonManager();
        manager.GlobalPaletteMode = _previousMode;
    }
}
