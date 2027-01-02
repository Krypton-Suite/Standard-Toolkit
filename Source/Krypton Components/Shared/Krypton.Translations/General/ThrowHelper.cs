#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Translations;

/// <summary>
/// Local throw helpers for this assembly. Sibling Krypton libraries use
/// <c>Krypton.Shared.ThrowHelper</c>; this project cannot reference that Windows assembly.
/// </summary>
internal static class ThrowHelper
{
    public static void ThrowIfNull(object? argument, string? paramName = null)
    {
        if (argument is null)
        {
            ThrowArgumentNullException(paramName);
        }
    }

    public static void ThrowIfNullOrWhiteSpace(string? argument, string? paramName = null)
    {
        if (argument is null)
        {
            ThrowArgumentNullException(paramName);
        }

        if (string.IsNullOrWhiteSpace(argument))
        {
            ThrowArgumentException(@"The value cannot be an empty string or composed entirely of whitespace.", paramName);
        }
    }

    public static T ThrowArgumentNullException<T>(object? value, string? paramName = null) =>
        throw new ArgumentNullException(paramName);

    public static void ThrowArgumentNullException(string? paramName) =>
        throw new ArgumentNullException(paramName);

    public static void ThrowArgumentException(string message, string? paramName = null) =>
        throw new ArgumentException(message, paramName);

    public static void ThrowArgumentOutOfRangeException(string? paramName, string message) =>
        throw new ArgumentOutOfRangeException(paramName, message);

    public static void ThrowInvalidOperationException(string message) =>
        throw new InvalidOperationException(message);
}
