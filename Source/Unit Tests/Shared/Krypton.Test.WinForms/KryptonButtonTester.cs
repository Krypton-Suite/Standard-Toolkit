#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Toolkit;
using NUnit.WinForms.Testers;

namespace Krypton.Test.WinForms;

/// <summary>
/// Drives a <see cref="KryptonButton"/> found by <see cref="Control.Name"/>.
/// </summary>
/// <remarks>
/// <see cref="ButtonTester"/> matches <see cref="Button"/> only. <see cref="KryptonButton"/> is not a <see cref="Button"/>.
/// </remarks>
public class KryptonButtonTester : KryptonControlTester<KryptonButton, KryptonButtonTester>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonButtonTester"/> class.
    /// </summary>
    public KryptonButtonTester()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonButtonTester"/> class.
    /// </summary>
    /// <param name="name">The <see cref="Control.Name"/> to find.</param>
    /// <param name="formName">The <see cref="Form.Name"/> that owns the button.</param>
    public KryptonButtonTester(string name, string formName)
        : base(name, formName)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonButtonTester"/> class.
    /// </summary>
    /// <param name="name">The <see cref="Control.Name"/> to find.</param>
    /// <param name="form">The form that owns the button.</param>
    public KryptonButtonTester(string name, Form form)
        : base(name, form)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonButtonTester"/> class.
    /// </summary>
    /// <param name="name">The <see cref="Control.Name"/> to find on any open form.</param>
    public KryptonButtonTester(string name)
        : base(name)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonButtonTester"/> class for one match.
    /// </summary>
    /// <param name="tester">The tester that found the matching buttons.</param>
    /// <param name="index">The zero-based match to select.</param>
    public KryptonButtonTester(KryptonButtonTester tester, int index)
        : base(tester, index)
    {
    }

    /// <summary>
    /// Raises <see cref="Control.Click"/> through <see cref="KryptonDropButton.PerformClick"/> when the button is visible and enabled.
    /// </summary>
    /// <remarks>
    /// <see cref="ControlTester{T, TThis}.Click"/> invokes the event delegate directly and skips <c>OnClick</c>.
    /// A hidden or disabled button still goes through that method so the usual visibility exception is thrown.
    /// This is not pointer input.
    /// </remarks>
    public override void Click()
    {
        if (!Properties.Visible || !Properties.Enabled)
        {
            base.Click();
            return;
        }

        Properties.PerformClick();
    }
}
