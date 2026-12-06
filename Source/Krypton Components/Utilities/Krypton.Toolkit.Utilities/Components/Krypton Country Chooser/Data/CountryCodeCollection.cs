#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>
/// A set of ISO 3166-1 alpha-2 codes. Codes are stored uppercase. Duplicates are ignored.
/// An entry that is not two letters throws <see cref="ArgumentException"/>.
/// </summary>
public sealed class CountryCodeCollection : Collection<string>
{
    /// <summary>
    /// Occurs when a code is added or removed.
    /// </summary>
    public event EventHandler? Changed;

    /// <summary>
    /// Returns whether <paramref name="alpha2Code"/> is in the collection. The comparison is case-insensitive.
    /// </summary>
    /// <param name="alpha2Code">Alpha-2 code. Null and blank values are not members.</param>
    public bool ContainsCode(string? alpha2Code)
    {
        string code = (alpha2Code ?? string.Empty).Trim();
        if (code.Length == 0)
        {
            return false;
        }
        for (int i = 0; i < Count; i++)
        {
            if (string.Equals(this[i], code, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    /// <inheritdoc />
    protected override void InsertItem(int index, string item)
    {
        string code = Normalize(item);
        if (ContainsCode(code))
        {
            return;
        }

        base.InsertItem(index, code);
        Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc />
    protected override void SetItem(int index, string item)
    {
        string code = Normalize(item);
        if (string.Equals(this[index], code, StringComparison.Ordinal))
        {
            return;
        }

        if (ContainsCode(code))
        {
            ThrowHelper.ThrowArgumentException(@"The alpha-2 code is already in the collection.", nameof(item));
        }

        base.SetItem(index, code);
        Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc />
    protected override void RemoveItem(int index)
    {
        base.RemoveItem(index);
        Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc />
    protected override void ClearItems()
    {
        if (Count == 0)
        {
            return;
        }

        base.ClearItems();
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private static string Normalize(string item)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(item);
        string code = item.Trim().ToUpperInvariant();
        if (code.Length != 2)
        {
            ThrowHelper.ThrowArgumentException(@"An included or excluded country must be an ISO alpha-2 code.", nameof(item));
        }

        foreach (var c in code)
        {
            if (c is < 'A' or > 'Z')
            {
                ThrowHelper.ThrowArgumentException(@"An included or excluded country must be an ISO alpha-2 code.", nameof(item));
            }
        }

        return code;
    }
}
