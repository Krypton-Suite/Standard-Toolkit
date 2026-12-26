#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.PDF.Engine;

/// <summary>Represents an operation that exceeded a configured resource or complexity limit.</summary>
public sealed class PdfLimitExceededException : PdfException
{
    /// <summary>Initializes a limit-exceeded exception.</summary>
    public PdfLimitExceededException(string limitName, long limitValue, string message)
        : base(message)
    {
        if (string.IsNullOrWhiteSpace(limitName))
        {
            throw new ArgumentException("A limit name is required.", nameof(limitName));
        }

        if (limitValue < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(limitValue));
        }

        LimitName = limitName;
        LimitValue = limitValue;
    }

    /// <summary>Gets the name of the exceeded limit.</summary>
    public string LimitName { get; }

    /// <summary>Gets the configured limit value.</summary>
    public long LimitValue { get; }
}
