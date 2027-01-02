#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Translations;

/// <summary>Severity of a translation validation finding.</summary>
public enum TranslationValidationSeverity
{
    /// <summary>Informational finding.</summary>
    Information = 0,

    /// <summary>Non-fatal issue such as a missing optional key.</summary>
    Warning = 1,

    /// <summary>Fatal issue such as malformed input or an unsupported schema.</summary>
    Error = 2
}

/// <summary>One validation finding.</summary>
public sealed class TranslationValidationIssue
{
    /// <summary>Initializes a finding.</summary>
    public TranslationValidationIssue(TranslationValidationSeverity severity, string code, string message, string? key = null)
    {
        Severity = severity;
        Code = code ?? string.Empty;
        Message = message ?? string.Empty;
        Key = key;
    }

    /// <summary>Gets the severity.</summary>
    public TranslationValidationSeverity Severity { get; }

    /// <summary>Gets the machine-readable code.</summary>
    public string Code { get; }

    /// <summary>Gets the human-readable message.</summary>
    public string Message { get; }

    /// <summary>Gets the related translation key, if any.</summary>
    public string? Key { get; }
}

/// <summary>Validation outcome for a catalog or file.</summary>
public sealed class TranslationValidationResult
{
    /// <summary>Initializes an empty result.</summary>
    public TranslationValidationResult()
    {
        Issues = new List<TranslationValidationIssue>();
    }

    /// <summary>Gets the findings.</summary>
    public List<TranslationValidationIssue> Issues { get; }

    /// <summary>Gets whether any error findings exist.</summary>
    public bool HasErrors
    {
        get
        {
            for (int i = 0; i < Issues.Count; i++)
            {
                if (Issues[i].Severity == TranslationValidationSeverity.Error)
                {
                    return true;
                }
            }

            return false;
        }
    }

    /// <summary>Adds a finding.</summary>
    public void Add(TranslationValidationSeverity severity, string code, string message, string? key = null) =>
        Issues.Add(new TranslationValidationIssue(severity, code, message, key));
}
