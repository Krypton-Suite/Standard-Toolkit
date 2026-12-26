#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.PDF.Engine;

/// <summary>Base class for errors reported by the PDF engine.</summary>
public abstract class PdfException : Exception
{
    /// <summary>Initializes an exception with a message.</summary>
    protected PdfException(string message)
        : base(message)
    {
        Diagnostics = new ReadOnlyCollection<PdfDiagnostic>(new List<PdfDiagnostic>());
    }

    /// <summary>Initializes an exception with a message and diagnostics.</summary>
    protected PdfException(string message, IEnumerable<PdfDiagnostic> diagnostics, Exception innerException = null)
        : base(message, innerException)
    {
        var items = diagnostics == null
            ? new List<PdfDiagnostic>()
            : new List<PdfDiagnostic>(diagnostics);

        if (items.Contains(null))
        {
            throw new ArgumentException("Diagnostics cannot contain null entries.", nameof(diagnostics));
        }

        Diagnostics = new ReadOnlyCollection<PdfDiagnostic>(items);
    }

    /// <summary>Gets the diagnostics associated with this exception.</summary>
    public ReadOnlyCollection<PdfDiagnostic> Diagnostics { get; }
}
