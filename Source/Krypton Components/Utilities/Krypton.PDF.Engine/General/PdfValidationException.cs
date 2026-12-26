#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.PDF.Engine;

/// <summary>Represents an invalid document or operation state.</summary>
public sealed class PdfValidationException : PdfException
{
    /// <summary>Initializes a validation exception.</summary>
    public PdfValidationException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a validation exception with diagnostics.</summary>
    public PdfValidationException(string message, IEnumerable<PdfDiagnostic> diagnostics)
        : base(message, diagnostics)
    {
    }
}
