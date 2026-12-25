#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Krypton.PDF.Engine
{
    /// <summary>Describes a stable, machine-readable PDF diagnostic.</summary>
    public sealed class PdfDiagnostic
    {
        /// <summary>Initializes a diagnostic.</summary>
        public PdfDiagnostic(string code, string message, PdfDiagnosticSeverity severity)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentException("A diagnostic code is required.", nameof(code));
            }

            if (string.IsNullOrWhiteSpace(message))
            {
                throw new ArgumentException("A diagnostic message is required.", nameof(message));
            }

            if (!Enum.IsDefined(typeof(PdfDiagnosticSeverity), severity))
            {
                throw new ArgumentOutOfRangeException(nameof(severity));
            }

            Code = code;
            Message = message;
            Severity = severity;
        }

        /// <summary>Gets the stable diagnostic code.</summary>
        public string Code { get; }

        /// <summary>Gets the human-readable diagnostic message.</summary>
        public string Message { get; }

        /// <summary>Gets the diagnostic severity.</summary>
        public PdfDiagnosticSeverity Severity { get; }
    }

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

    /// <summary>Represents a PDF feature that the current engine operation does not support.</summary>
    public sealed class PdfUnsupportedFeatureException : PdfException
    {
        /// <summary>Initializes an unsupported-feature exception.</summary>
        public PdfUnsupportedFeatureException(string featureName, string message)
            : base(message)
        {
            if (string.IsNullOrWhiteSpace(featureName))
            {
                throw new ArgumentException("A feature name is required.", nameof(featureName));
            }

            FeatureName = featureName;
        }

        /// <summary>Gets the name of the unsupported feature.</summary>
        public string FeatureName { get; }
    }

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
}
