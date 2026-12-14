#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac & Ahmed Abdelhameed, tobitege et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Palette colours for the spelling wave and the grammar mark.
/// An empty colour inherits the base palette.
/// </summary>
public class PaletteSpellCheck : Storage
{
    private readonly PaletteBase _inherit;
    private Color _spelling;
    private Color _grammar;
    private Color _contextual;

    /// <summary>
    /// Initialize a new instance of the <see cref="PaletteSpellCheck"/> class.
    /// </summary>
    /// <param name="inherit">Palette that supplies the colour when this storage is empty.</param>
    /// <param name="needPaint">Delegate for notifying paint requests.</param>
    public PaletteSpellCheck(PaletteBase inherit, NeedPaintHandler? needPaint)
    {
        _inherit = inherit ?? ThrowHelper.ThrowArgumentNullException(inherit);
        NeedPaint = needPaint;
        _spelling = SharedStaticVariables.EMPTY_COLOR;
        _grammar = SharedStaticVariables.EMPTY_COLOR;
        _contextual = SharedStaticVariables.EMPTY_COLOR;
    }

    /// <summary>
    /// Gets a value indicating if all values are default.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override bool IsDefault =>
        _spelling == SharedStaticVariables.EMPTY_COLOR &&
        _grammar == SharedStaticVariables.EMPTY_COLOR &&
        _contextual == SharedStaticVariables.EMPTY_COLOR;

    /// <summary>
    /// Copies the base palette colours into this storage.
    /// </summary>
    public void PopulateFromBase()
    {
        Spelling = GetSpellCheckSpellingColor();
        Grammar = GetSpellCheckGrammarColor();
        Contextual = GetSpellCheckContextualColor();
    }

    /// <summary>
    /// Gets or sets the colour of the spelling wave. <see cref="Color.Empty"/> inherits the base palette.
    /// </summary>
    [KryptonPersist(false)]
    [Category(@"Visuals")]
    [Description(@"Colour of the spelling wave. Empty inherits the base palette.")]
    [KryptonDefaultColor]
    [RefreshProperties(RefreshProperties.All)]
    public Color Spelling
    {
        get => _spelling;
        set
        {
            if (_spelling != value)
            {
                _spelling = value;
                PerformNeedPaint(false);
            }
        }
    }

    /// <summary>Resets <see cref="Spelling"/> to inherit the base palette.</summary>
    public void ResetSpelling() => Spelling = SharedStaticVariables.EMPTY_COLOR;

    /// <summary>Gets the spelling-wave colour, using the base palette when <see cref="Spelling"/> is empty.</summary>
    /// <returns>The colour used to draw a spelling wave.</returns>
    public Color GetSpellCheckSpellingColor() => _spelling != SharedStaticVariables.EMPTY_COLOR
        ? _spelling
        : _inherit.GetSpellCheckSpellingColor();

    /// <summary>
    /// Gets or sets the colour of the grammar mark. <see cref="Color.Empty"/> inherits the base palette.
    /// </summary>
    [KryptonPersist(false)]
    [Category(@"Visuals")]
    [Description(@"Colour of the grammar mark. Empty inherits the base palette.")]
    [KryptonDefaultColor]
    [RefreshProperties(RefreshProperties.All)]
    public Color Grammar
    {
        get => _grammar;
        set
        {
            if (_grammar != value)
            {
                _grammar = value;
                PerformNeedPaint(false);
            }
        }
    }

    /// <summary>Resets <see cref="Grammar"/> to inherit the base palette.</summary>
    public void ResetGrammar() => Grammar = SharedStaticVariables.EMPTY_COLOR;

    /// <summary>Gets the grammar-mark colour, using the base palette when <see cref="Grammar"/> is empty.</summary>
    /// <returns>The colour used to draw a grammar mark.</returns>
    public Color GetSpellCheckGrammarColor() => _grammar != SharedStaticVariables.EMPTY_COLOR
        ? _grammar
        : _inherit.GetSpellCheckGrammarColor();

    /// <summary>
    /// Gets or sets the colour of the contextual spelling wave. <see cref="Color.Empty"/> inherits the base palette.
    /// </summary>
    [KryptonPersist(false)]
    [Category(@"Visuals")]
    [Description(@"Colour of the contextual spelling wave. Empty inherits the base palette.")]
    [KryptonDefaultColor]
    [RefreshProperties(RefreshProperties.All)]
    public Color Contextual
    {
        get => _contextual;
        set
        {
            if (_contextual != value)
            {
                _contextual = value;
                PerformNeedPaint(false);
            }
        }
    }

    /// <summary>Resets <see cref="Contextual"/> to inherit the base palette.</summary>
    public void ResetContextual() => Contextual = SharedStaticVariables.EMPTY_COLOR;

    /// <summary>Gets the contextual-wave colour, using the base palette when <see cref="Contextual"/> is empty.</summary>
    /// <returns>The colour used to draw a contextual spelling wave.</returns>
    public Color GetSpellCheckContextualColor() => _contextual != SharedStaticVariables.EMPTY_COLOR
        ? _contextual
        : _inherit.GetSpellCheckContextualColor();
}
