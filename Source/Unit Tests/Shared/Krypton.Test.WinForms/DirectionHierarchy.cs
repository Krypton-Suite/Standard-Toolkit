#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

namespace Krypton.Test.WinForms;

/// <summary>
/// Builds parent and child controls with explicit directional settings.
/// </summary>
public static class DirectionHierarchy
{
    /// <summary>
    /// Creates a parent panel and one child. The caller disposes the parent.
    /// </summary>
    public static Panel Create(RightToLeft parentDirection, RightToLeft childDirection)
    {
        var parent = new Panel
        {
            RightToLeft = parentDirection,
            Size = new Size(240, 80)
        };
        var child = new Panel
        {
            Name = "Child",
            RightToLeft = childDirection,
            Size = new Size(40, 20),
            Location = new Point(10, 10)
        };
        parent.Controls.Add(child);
        return parent;
    }

    /// <summary>
    /// Returns the single named child created by <see cref="Create"/>.
    /// </summary>
    public static Control Child(Control parent)
    {
        if (parent == null)
        {
            throw new ArgumentNullException(nameof(parent));
        }

        return parent.Controls["Child"] ?? throw new InvalidOperationException("The hierarchy has no child named Child.");
    }
}
