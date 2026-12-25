#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.PDF.Engine
{
    /// <summary>Indicates the severity of a PDF diagnostic.</summary>
    public enum PdfDiagnosticSeverity
    {
        /// <summary>Informational diagnostic.</summary>
        Information,

        /// <summary>Non-fatal issue or unsupported content.</summary>
        Warning,

        /// <summary>Operation or document error.</summary>
        Error
    }


    /// <summary>Specifies a page rotation in clockwise quarter turns.</summary>
    public enum PdfPageRotation
    {
        /// <summary>No rotation.</summary>
        Rotate0 = 0,

        /// <summary>Rotate clockwise by 90 degrees.</summary>
        Rotate90 = 90,

        /// <summary>Rotate clockwise by 180 degrees.</summary>
        Rotate180 = 180,

        /// <summary>Rotate clockwise by 270 degrees.</summary>
        Rotate270 = 270
    }
}
