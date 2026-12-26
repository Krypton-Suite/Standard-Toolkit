#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.PDF.Engine;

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
