#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Translations;

/// <summary>Validates catalog identifiers, culture names, and translation keys.</summary>
public static class TranslationIdentifier
{
    /// <summary>Maximum catalog identifier length.</summary>
    public const int MaxCatalogIdLength = 128;

    /// <summary>Maximum translation key length.</summary>
    public const int MaxKeyLength = 256;

    /// <summary>Maximum culture name length.</summary>
    public const int MaxCultureNameLength = 32;

    /// <summary>Validates a stable catalog identifier.</summary>
    public static void ValidateCatalogId(string? id)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(id);
        if (id!.Length > MaxCatalogIdLength)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(id), @"Catalog identifier exceeds the maximum length.");
        }

        if (!IsSafeToken(id, allowDot: true))
        {
            ThrowHelper.ThrowArgumentException(@"Catalog identifier contains invalid characters.", nameof(id));
        }
    }

    /// <summary>Validates a translation key.</summary>
    public static void ValidateKey(string? key)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(key);
        if (key!.Length > MaxKeyLength)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(key), @"Translation key exceeds the maximum length.");
        }

        if (!IsSafeToken(key, allowDot: true))
        {
            ThrowHelper.ThrowArgumentException(@"Translation key contains invalid characters.", nameof(key));
        }
    }

    /// <summary>Parses a culture name or throws when it is invalid.</summary>
    public static CultureInfo ParseCulture(string? cultureName)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(cultureName);
        if (cultureName!.Length > MaxCultureNameLength)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(cultureName), @"Culture identifier exceeds the maximum length.");
        }

        try
        {
            return CultureInfo.GetCultureInfo(cultureName);
        }
        catch (CultureNotFoundException ex)
        {
            throw new ArgumentException(@"Culture identifier is not recognised.", nameof(cultureName), ex);
        }
    }

    /// <summary>Returns <see langword="true"/> when <paramref name="value"/> is a safe identifier token.</summary>
    public static bool IsSafeToken(string value, bool allowDot)
    {
        if (string.IsNullOrEmpty(value))
        {
            return false;
        }

        if (!char.IsLetter(value[0]))
        {
            return false;
        }

        for (int i = 0; i < value.Length; i++)
        {
            char c = value[i];
            if (char.IsLetterOrDigit(c) || c == '_' || c == '-')
            {
                continue;
            }

            if (allowDot && c == '.')
            {
                continue;
            }

            return false;
        }

        return value.IndexOf(@"..", StringComparison.Ordinal) < 0;
    }
}
