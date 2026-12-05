#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac & Ahmed Abdelhameed, tobitege et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

#region Enum SpellCheckEntry

/// <summary>Which checking entry point is running. Modes decide when a check runs; they do not select an engine.</summary>
public enum SpellCheckEntry
{
    /// <summary>Text changed and the debounce interval elapsed.</summary>
    Continuous = 0,

    /// <summary>The application called <see cref="KryptonSpellChecker.CheckAsync(Control, CancellationToken)"/>.</summary>
    OnDemand = 1,

    /// <summary>The application called <see cref="KryptonSpellChecker.ValidateAsync(Control, CancellationToken)"/>.</summary>
    Validation = 2
}

#endregion

#region Enum SpellCheckTriState

/// <summary>Per-control override for a checking mode.</summary>
public enum SpellCheckTriState
{
    /// <summary>Use the component setting.</summary>
    Inherit = 0,

    /// <summary>The mode is on for this control.</summary>
    Enabled = 1,

    /// <summary>The mode is off for this control.</summary>
    Disabled = 2
}

#endregion

#region Enum SpellCheckKind

/// <summary>Kind of diagnostic. A provider does not have to produce every kind.</summary>
public enum SpellCheckKind
{
    /// <summary>A word was not accepted by the spelling provider.</summary>
    Spelling = 0,

    /// <summary>A grammar diagnostic.</summary>
    Grammar = 1,

    /// <summary>Punctuation.</summary>
    Punctuation = 2,

    /// <summary>Capitalisation.</summary>
    Capitalisation = 3,

    /// <summary>Style, when the grammar provider reports it.</summary>
    Style = 4,

    /// <summary>A diagnostic the component does not classify further.</summary>
    Other = 5,

    /// <summary>A correctly spelled word used in the wrong context.</summary>
    Contextual = 6
}

#endregion

#region Enum SpellCheckStatus

/// <summary>How a check finished.</summary>
public enum SpellCheckStatus
{
    /// <summary>The requested analysis finished.</summary>
    Completed = 0,

    /// <summary>The entry point is turned off for this control.</summary>
    Disabled = 1,

    /// <summary>The caller cancelled the check, or a newer edit replaced it.</summary>
    Cancelled = 2,

    /// <summary>The provider failed. Document text is not included in the failure.</summary>
    Failed = 3,

    /// <summary>A requested language or provider is not available.</summary>
    Unavailable = 4,

    /// <summary>Part of the requested analysis finished and part did not.</summary>
    Partial = 5
}

#endregion

#region Enum SpellCheckWarning

/// <summary>Why a check could not do everything that was asked. The text of the document is never stored here.</summary>
public enum SpellCheckWarning
{
    /// <summary>Spelling was requested and no provider can check the language.</summary>
    SpellingUnavailable = 0,

    /// <summary>Grammar was requested and no grammar provider is configured for the language.</summary>
    GrammarUnavailable = 1,

    /// <summary>No language was selected, or the selected language is not a known culture.</summary>
    LanguageUnavailable = 2,

    /// <summary>Automatic detection is on and no explicit language was set. Version 120 does not detect language.</summary>
    LanguageDetectionNotAvailable = 3,

    /// <summary>A provider threw or returned a failure. The document text is not part of the warning.</summary>
    ProviderFailed = 4
}

#endregion
