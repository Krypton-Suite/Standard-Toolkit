#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac & Ahmed Abdelhameed, tobitege et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>
/// Localisable text for <see cref="KryptonSpellChecker"/> menus.
/// These strings follow the application UI language. They do not follow the language of the document being checked.
/// </summary>
[TypeConverter(typeof(ExpandableObjectConverter))]
public class KryptonSpellCheckerStrings : GlobalId
{
    private const string DEFAULT_NO_SUGGESTIONS = @"No suggestions";
    private const string DEFAULT_IGNORE = @"Ignore";
    private const string DEFAULT_IGNORE_ALL = @"Ignore all";
    private const string DEFAULT_ADD_PERSONAL = @"Add to personal dictionary";
    private const string DEFAULT_ADD_CUSTOM = @"Add to custom dictionary";
    private const string DEFAULT_RECHECK = @"Recheck";
    private const string DEFAULT_SPELLING = @"Spelling";
    private const string DEFAULT_GRAMMAR = @"Grammar";
    private const string DEFAULT_CONTEXTUAL = @"Contextual spelling";

    /// <summary>Initializes strings to their defaults.</summary>
    public KryptonSpellCheckerStrings() => Reset();

    /// <inheritdoc />
    public override string ToString() => IsDefault ? string.Empty : @"Modified";

    /// <summary>Gets a value indicating that every string is still the factory value.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsDefault =>
        NoSuggestions == DEFAULT_NO_SUGGESTIONS &&
        Ignore == DEFAULT_IGNORE &&
        IgnoreAll == DEFAULT_IGNORE_ALL &&
        AddToPersonalDictionary == DEFAULT_ADD_PERSONAL &&
        AddToCustomDictionary == DEFAULT_ADD_CUSTOM &&
        Recheck == DEFAULT_RECHECK &&
        Spelling == DEFAULT_SPELLING &&
        Grammar == DEFAULT_GRAMMAR &&
        Contextual == DEFAULT_CONTEXTUAL;

    /// <summary>Shown when a misspelled word has no suggestions.</summary>
    [Category(@"Appearance")]
    [Description(@"Shown when a misspelled word has no suggestions.")]
    [DefaultValue(DEFAULT_NO_SUGGESTIONS)]
    public string NoSuggestions { get; set; } = DEFAULT_NO_SUGGESTIONS;

    /// <summary>Ignores the current occurrence.</summary>
    [Category(@"Appearance")]
    [Description(@"Ignores the current occurrence.")]
    [DefaultValue(DEFAULT_IGNORE)]
    public string Ignore { get; set; } = DEFAULT_IGNORE;

    /// <summary>Ignores the word for this control.</summary>
    [Category(@"Appearance")]
    [Description(@"Ignores the word for this control.")]
    [DefaultValue(DEFAULT_IGNORE_ALL)]
    public string IgnoreAll { get; set; } = DEFAULT_IGNORE_ALL;

    /// <summary>Adds the word to the personal dictionary for the issue language.</summary>
    [Category(@"Appearance")]
    [Description(@"Adds the word to the personal dictionary for the issue language.")]
    [DefaultValue(DEFAULT_ADD_PERSONAL)]
    public string AddToPersonalDictionary { get; set; } = DEFAULT_ADD_PERSONAL;

    /// <summary>Adds the word to the custom dictionary for the issue language.</summary>
    [Category(@"Appearance")]
    [Description(@"Adds the word to the custom dictionary for the issue language.")]
    [DefaultValue(DEFAULT_ADD_CUSTOM)]
    public string AddToCustomDictionary { get; set; } = DEFAULT_ADD_CUSTOM;

    /// <summary>Checks the control again.</summary>
    [Category(@"Appearance")]
    [Description(@"Checks the control again.")]
    [DefaultValue(DEFAULT_RECHECK)]
    public string Recheck { get; set; } = DEFAULT_RECHECK;

    /// <summary>Heading for spelling suggestions.</summary>
    [Category(@"Appearance")]
    [Description(@"Heading for spelling suggestions.")]
    [DefaultValue(DEFAULT_SPELLING)]
    public string Spelling { get; set; } = DEFAULT_SPELLING;

    /// <summary>Heading for grammar suggestions.</summary>
    [Category(@"Appearance")]
    [Description(@"Heading for grammar suggestions.")]
    [DefaultValue(DEFAULT_GRAMMAR)]
    public string Grammar { get; set; } = DEFAULT_GRAMMAR;

    /// <summary>Heading for a contextual spelling suggestion.</summary>
    [Category(@"Appearance")]
    [Description(@"Heading for a contextual spelling suggestion.")]
    [DefaultValue(DEFAULT_CONTEXTUAL)]
    public string Contextual { get; set; } = DEFAULT_CONTEXTUAL;

    /// <summary>Restores the factory strings.</summary>
    public void Reset()
    {
        NoSuggestions = DEFAULT_NO_SUGGESTIONS;
        Ignore = DEFAULT_IGNORE;
        IgnoreAll = DEFAULT_IGNORE_ALL;
        AddToPersonalDictionary = DEFAULT_ADD_PERSONAL;
        AddToCustomDictionary = DEFAULT_ADD_CUSTOM;
        Recheck = DEFAULT_RECHECK;
        Spelling = DEFAULT_SPELLING;
        Grammar = DEFAULT_GRAMMAR;
        Contextual = DEFAULT_CONTEXTUAL;
    }
}
