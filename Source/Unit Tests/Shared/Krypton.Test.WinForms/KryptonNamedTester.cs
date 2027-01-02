#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 */
#endregion

namespace Krypton.Test.WinForms;

/// <summary>
/// Finds a named Krypton or WinForms control so NUnit.WinForms controllers can target it.
/// </summary>
/// <typeparam name="TControl">The control type to locate by <see cref="Control.Name"/>.</typeparam>
public sealed class KryptonNamedTester<TControl> : KryptonControlTester<TControl, KryptonNamedTester<TControl>>
    where TControl : Control
{
    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonNamedTester{TControl}"/> class.
    /// </summary>
    public KryptonNamedTester()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonNamedTester{TControl}"/> class.
    /// </summary>
    /// <param name="name">The <see cref="Control.Name"/> to find.</param>
    /// <param name="form">The form that owns the control.</param>
    public KryptonNamedTester(string name, Form form)
        : base(name, form)
    {
    }
}
