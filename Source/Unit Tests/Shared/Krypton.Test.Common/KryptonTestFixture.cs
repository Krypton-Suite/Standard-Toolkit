#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Toolkit;

namespace Krypton.Test.Common;

/// <summary>
/// Restores <see cref="KryptonManager.CurrentGlobalPaletteMode"/> after each test so later tests do not depend on order.
/// </summary>
public abstract class KryptonTestFixture
{
    private PaletteMode _previousMode;

    [SetUp]
    public void CaptureGlobalPalette() => _previousMode = KryptonManager.CurrentGlobalPaletteMode;

    [TearDown]
    public void RestoreGlobalPalette()
    {
        if (KryptonManager.CurrentGlobalPaletteMode == _previousMode)
        {
            return;
        }

        using var manager = new KryptonManager();
        manager.GlobalPaletteMode = _previousMode;
    }
}
