#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using NUnit.WinForms.Testers;

namespace Krypton.Test.WinForms;

/// <summary>
/// Finds a Krypton <typeparamref name="TControl"/> by name for an NUnit.WinForms test.
/// </summary>
/// <typeparam name="TControl">The Krypton control type. Stock testers such as <c>ButtonTester</c> only match BCL controls.</typeparam>
/// <typeparam name="TThis">The concrete tester type.</typeparam>
/// <remarks>
/// NUnit.WinForms locates the control by <see cref="Control.Name"/>. Pass the form when more than one form is open.
/// </remarks>
public class KryptonControlTester<TControl, TThis> : ControlTester<TControl, TThis>
    where TControl : Control
    where TThis : KryptonControlTester<TControl, TThis>, new()
{
    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonControlTester{TControl, TThis}"/> class.
    /// </summary>
    public KryptonControlTester()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonControlTester{TControl, TThis}"/> class.
    /// </summary>
    /// <param name="name">The <see cref="Control.Name"/> to find.</param>
    /// <param name="formName">The <see cref="Form.Name"/> that owns the control.</param>
    public KryptonControlTester(string name, string formName)
        : base(name, formName)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonControlTester{TControl, TThis}"/> class.
    /// </summary>
    /// <param name="name">The <see cref="Control.Name"/> to find.</param>
    /// <param name="form">The form that owns the control.</param>
    public KryptonControlTester(string name, Form form)
        : base(name, form)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonControlTester{TControl, TThis}"/> class.
    /// </summary>
    /// <param name="name">The <see cref="Control.Name"/> to find on any open form.</param>
    public KryptonControlTester(string name)
        : base(name)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonControlTester{TControl, TThis}"/> class for one match.
    /// </summary>
    /// <param name="tester">The tester that found the matching controls.</param>
    /// <param name="index">The zero-based match to select.</param>
    public KryptonControlTester(KryptonControlTester<TControl, TThis> tester, int index)
        : base(tester, index)
    {
    }
}
