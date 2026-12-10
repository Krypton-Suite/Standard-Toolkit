#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>
/// Drop-down of the font styles a family can draw. It does not change the selected family.
/// </summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(KryptonComboBox), "ToolboxBitmaps.KryptonComboBox.bmp")]
[DefaultEvent(nameof(SelectedFontStyleChanged))]
[DefaultProperty(nameof(SelectedFontStyle))]
[Designer("Krypton.Toolkit.KryptonComboBoxDesigner, " + KryptonWinFormsDesignerSdk.AssemblyName)]
[DesignerCategory(@"code")]
[Description(@"Selects a font style. Styles the current family cannot draw are omitted.")]
public class KryptonFontStyleComboBox : KryptonComboBox
{
    private FontStyle _style = FontStyle.Regular;
    private string _family = string.Empty;
    private KryptonFontSelectionSource? _source;
    private bool _updating;

    /// <summary>Occurs when <see cref="SelectedFontStyle"/> changes.</summary>
    [Category(@"Property Changed")]
    [Description(@"Occurs when the selected font style changes.")]
    public event EventHandler? SelectedFontStyleChanged;

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonFontStyleComboBox"/> class.
    /// </summary>
    public KryptonFontStyleComboBox()
    {
        DropDownStyle = ComboBoxStyle.DropDownList;
        SelectedIndexChanged += OnSelectedIndexChanged;
        Rebuild(false);
    }

    /// <summary>Gets or sets the selected style. A style that is not in the choice list becomes Regular.</summary>
    [Category(@"Appearance")]
    [Description(@"Style chosen from the list. A style the family cannot draw is not offered.")]
    [DefaultValue(FontStyle.Regular)]
    public FontStyle SelectedFontStyle
    {
        get => _style;
        set
        {
            FontStyle next = KryptonFontStyleChoices.IndexOf(value) < 0 ? FontStyle.Regular : value;
            if (_style == next && SelectedIndex >= 0)
            {
                return;
            }

            _style = next;
            Rebuild(false);
            SelectedFontStyleChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>Gets or sets the family used to hide styles that face cannot draw. Empty lists every choice.</summary>
    [Category(@"Appearance")]
    [Description(@"Family used to decide which styles are offered. Empty lists every choice.")]
    [DefaultValue("")]
    public string FontFamilyName
    {
        get => _family;
        set
        {
            value ??= string.Empty;
            if (string.Equals(_family, value, StringComparison.Ordinal))
            {
                return;
            }

            _family = value;
            Rebuild(true);
        }
    }

    /// <summary>
    /// Gets or sets the catalog used for <see cref="FontFamilyName"/>.
    /// Null tests the installed family directly. This control does not dispose the source.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public KryptonFontSelectionSource? FontSource
    {
        get => _source;
        set
        {
            if (ReferenceEquals(_source, value))
            {
                return;
            }

            _source = value;
            Rebuild(true);
        }
    }

    /// <summary>The style list is filled by this control.</summary>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new ComboBox.ObjectCollection Items => base.Items;

    private void Rebuild(bool raise)
    {
        FontStyle previous = _style;
        _updating = true;
        try
        {
            BeginUpdate();
            Items.Clear();
            int select = 0;
            for (int i = 0; i < KryptonFontStyleChoices.Count; i++)
            {
                FontStyle style = KryptonFontStyleChoices.StyleAt(i);
                if (!IsOffered(style))
                {
                    continue;
                }

                int added = Items.Add(KryptonFontStyleChoices.TextAt(i));
                if (style == _style)
                {
                    select = added;
                }
            }

            if (Items.Count == 0)
            {
                Items.Add(KryptonFontStyleChoices.TextAt(0));
                _style = FontStyle.Regular;
                select = 0;
            }
            else if (KryptonFontStyleChoices.IndexOf(_style) < 0 || !IsOffered(_style))
            {
                _style = StyleOfText(Items[0]?.ToString());
                select = 0;
            }

            SelectedIndex = select;
        }
        finally
        {
            EndUpdate();
            _updating = false;
        }

        if (raise && _style != previous)
        {
            SelectedFontStyleChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private bool IsOffered(FontStyle style)
    {
        if (_family.Length == 0)
        {
            return true;
        }

        if (_source != null)
        {
            return _source.IsStyleAvailable(_family, style);
        }

        try
        {
            using (var family = new FontFamily(_family))
            {
                return family.IsStyleAvailable(style);
            }
        }
        catch (Exception ex) when (ex is ArgumentException || ex is ExternalException)
        {
            return style == FontStyle.Regular;
        }
    }

    private void OnSelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_updating || SelectedIndex < 0 || SelectedIndex >= Items.Count)
        {
            return;
        }

        FontStyle next = StyleOfText(Items[SelectedIndex]?.ToString());
        if (_style == next)
        {
            return;
        }

        _style = next;
        SelectedFontStyleChanged?.Invoke(this, EventArgs.Empty);
    }

    private static FontStyle StyleOfText(string? text)
    {
        for (int i = 0; i < KryptonFontStyleChoices.Count; i++)
        {
            if (string.Equals(KryptonFontStyleChoices.TextAt(i), text, StringComparison.Ordinal))
            {
                return KryptonFontStyleChoices.StyleAt(i);
            }
        }

        return FontStyle.Regular;
    }
}
