#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>
/// Interns <see cref="KryptonSpreadsheetStyle"/> instances for one workbook.
/// Index 0 is the default style.
/// </summary>
public sealed class KryptonSpreadsheetStyleTable
{
    private readonly List<KryptonSpreadsheetStyle> _styles = new List<KryptonSpreadsheetStyle>();

    /// <summary>Creates a table that already contains the default style.</summary>
    public KryptonSpreadsheetStyleTable()
    {
        _styles.Add(new KryptonSpreadsheetStyle());
    }

    /// <summary>Gets the number of distinct styles.</summary>
    public int Count => _styles.Count;

    /// <summary>Gets the style at <paramref name="index"/>.</summary>
    public KryptonSpreadsheetStyle this[int index]
    {
        get
        {
            if (index < 0 || index >= _styles.Count)
            {
                ThrowHelper.ThrowArgumentOutOfRangeException(nameof(index));
            }

            return _styles[index];
        }
    }

    /// <summary>Returns the index of an equal style, adding a copy when none exists.</summary>
    public int Intern(KryptonSpreadsheetStyle? style)
    {
        var source = style ?? new KryptonSpreadsheetStyle();
        for (var i = 0; i < _styles.Count; i++)
        {
            if (_styles[i].Equals(source))
            {
                return i;
            }
        }

        _styles.Add(source.Clone());
        return _styles.Count - 1;
    }
}