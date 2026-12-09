#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac & Ahmed Abdelhameed, tobitege et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>What a spelling or grammar provider returned for one slice of text. Offsets are relative to that slice.</summary>
public sealed class SpellCheckProviderResult
{
    /// <summary>Creates a provider result.</summary>
    /// <param name="issues">Diagnostics. Null is treated as none.</param>
    /// <param name="succeeded">True when the provider finished the check.</param>
    /// <param name="unavailable">True when the provider cannot check this language.</param>
    public SpellCheckProviderResult(IReadOnlyList<SpellCheckIssue>? issues, bool succeeded, bool unavailable)
    {
        Issues = issues ?? Array.Empty<SpellCheckIssue>();
        Succeeded = succeeded;
        Unavailable = unavailable;
    }

    /// <summary>Gets the diagnostics for the slice.</summary>
    public IReadOnlyList<SpellCheckIssue> Issues { get; }

    /// <summary>Gets a value indicating that the provider finished.</summary>
    public bool Succeeded { get; }

    /// <summary>Gets a value indicating that the language or engine is not available.</summary>
    public bool Unavailable { get; }

    /// <summary>A finished check with no diagnostics.</summary>
    public static SpellCheckProviderResult Empty { get; } = new SpellCheckProviderResult(null, true, false);

    /// <summary>The provider cannot check this request.</summary>
    public static SpellCheckProviderResult NotAvailable { get; } = new SpellCheckProviderResult(null, false, true);
}

/// <summary>
/// A spelling engine. The component does not depend on a particular implementation.
/// <see cref="Check"/> may run on a thread-pool thread and may be called for more than one slice at a time only when the provider allows it.
/// The Windows provider serializes its own calls.
/// </summary>
public interface ISpellCheckProvider
{
    /// <summary>Gets a stable id used on diagnostics.</summary>
    string Id { get; }

    /// <summary>Gets a value indicating that the engine can be called.</summary>
    bool IsAvailable { get; }

    /// <summary>Gets languages this provider can check. Do not report a culture merely because it exists in .NET.</summary>
    /// <returns>The supported languages.</returns>
    IReadOnlyList<CultureInfo> GetSupportedLanguages();

    /// <summary>Returns true when <paramref name="culture"/> can be checked.</summary>
    /// <param name="culture">The language.</param>
    /// <returns>True when a check can run.</returns>
    bool SupportsLanguage(CultureInfo culture);

    /// <summary>Checks <paramref name="text"/>. Offsets in the result are relative to <paramref name="text"/>.</summary>
    /// <param name="text">The slice to check.</param>
    /// <param name="culture">The language. Do not substitute a different region.</param>
    /// <param name="suggestionLimit">Maximum suggestions per issue.</param>
    /// <param name="cancellationToken">Cancels before the next slice. A single engine call is not aborted mid-flight.</param>
    /// <returns>The provider result.</returns>
    SpellCheckProviderResult Check(string text, CultureInfo culture, int suggestionLimit, CancellationToken cancellationToken);
}

/// <summary>
/// An optional grammar engine. Spelling does not require an implementation.
/// Text is sent to the provider only when the application has configured one.
/// </summary>
public interface IGrammarCheckProvider
{
    /// <summary>Gets a stable id used on diagnostics.</summary>
    string Id { get; }

    /// <summary>Gets a value indicating that the application has configured the provider.</summary>
    bool IsConfigured { get; }

    /// <summary>Returns true when <paramref name="culture"/> can be checked.</summary>
    /// <param name="culture">The language.</param>
    /// <returns>True when a grammar check can run.</returns>
    bool SupportsLanguage(CultureInfo culture);

    /// <summary>Checks <paramref name="text"/>.</summary>
    /// <param name="text">The slice to check.</param>
    /// <param name="culture">The language.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The provider result. Offsets are relative to <paramref name="text"/>.</returns>
    Task<SpellCheckProviderResult> CheckAsync(string text, CultureInfo culture, CancellationToken cancellationToken);
}

/// <summary>
/// Reads and updates one editable control. A third-party control does not have to derive from a Krypton control.
/// </summary>
public interface ISpellCheckerControlAdapter
{
    /// <summary>Gets the control.</summary>
    Control Control { get; }

    /// <summary>Gets a value indicating that the control can be checked. Password, read-only, and disabled controls return false.</summary>
    bool CanCheck { get; }

    /// <summary>Gets the plain text. Rich text offsets refer to this string, not to the RTF.</summary>
    /// <returns>The plain text.</returns>
    string GetText();

    /// <summary>Gets the selection. A zero length is the caret.</summary>
    /// <param name="start">Selection start.</param>
    /// <param name="length">Selection length.</param>
    void GetSelection(out int start, out int length);

    /// <summary>
    /// Replaces one span and restores the caret when it was outside that span.
    /// The replacement is one undo unit where the control's editor provides undo.
    /// </summary>
    /// <param name="start">Start index in plain text.</param>
    /// <param name="length">Length in plain text.</param>
    /// <param name="replacement">The new text.</param>
    void Replace(int start, int length, string replacement);

    /// <summary>Maps a client point on the text surface to a character index.</summary>
    /// <param name="clientPoint">Client point.</param>
    /// <returns>The character index.</returns>
    int GetCharIndexFromClientPoint(Point clientPoint);

    /// <summary>Maps a character index to a client point on the text surface.</summary>
    /// <param name="index">Character index.</param>
    /// <returns>The client point.</returns>
    Point GetPositionFromCharIndex(int index);

    /// <summary>Occurs when the plain text changes.</summary>
    event EventHandler? TextChanged;

    /// <summary>Asks the control to repaint diagnostics. The adapter chooses how, and may only invalidate.</summary>
    /// <param name="issues">The current issues.</param>
    void ApplyDiagnostics(IReadOnlyList<SpellCheckIssue> issues);

    /// <summary>Clears diagnostic adornments.</summary>
    void ClearDiagnostics();
}
