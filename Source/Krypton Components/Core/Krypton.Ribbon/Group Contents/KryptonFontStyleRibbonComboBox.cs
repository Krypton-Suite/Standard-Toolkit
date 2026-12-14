#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Ribbon;

/// <summary>
/// Ribbon group combo box that selects a font style. It does not change the selected family.
/// </summary>
[ToolboxItem(false)]
[ToolboxBitmap(typeof(KryptonRibbonGroupComboBox), "ToolboxBitmaps.KryptonRibbonGroupComboBox.bmp")]
[Designer("Krypton.Ribbon.KryptonRibbonGroupComboBoxDesigner, " + KryptonWinFormsDesignerSdk.AssemblyName)]
[DesignerCategory(@"code")]
[DesignTimeVisible(false)]
[DefaultEvent(nameof(SelectedFontStyleChanged))]
[DefaultProperty(nameof(SelectedFontStyle))]
public class KryptonFontStyleRibbonComboBox : KryptonRibbonGroupComboBox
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
    /// Initializes a new instance of the <see cref="KryptonFontStyleRibbonComboBox"/> class.
    /// </summary>
    public KryptonFontStyleRibbonComboBox()
    {
        MinimumSize = new Size(120, 0);
        MaximumSize = new Size(120, 0);
        DropDownStyle = ComboBoxStyle.DropDownList;
        ComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        SelectedIndexChanged += OnIndexChanged;
        Rebuild(false);
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            SelectedIndexChanged -= OnIndexChanged;
        }

        base.Dispose(disposing);
    }

    /// <summary>Gets or sets the hosted combo width.</summary>
    [Category(@"Layout")]
    [DefaultValue(typeof(Size), "120, 0")]
    public new Size MinimumSize
    {
        get => base.MinimumSize;
        set => base.MinimumSize = value;
    }

    /// <summary>Gets or sets the hosted combo width. The default matches <see cref="MinimumSize"/>.</summary>
    [Category(@"Layout")]
    [DefaultValue(typeof(Size), "120, 0")]
    public new Size MaximumSize
    {
        get => base.MaximumSize;
        set => base.MaximumSize = value;
    }

    /// <summary>The style list is filled by this control.</summary>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new ComboBox.ObjectCollection Items => base.Items;

    /// <summary>Gets or sets the selected style. A style that is not in the choice list becomes Regular.</summary>
    [Category(@"Appearance")]
    [Description(@"Style chosen from the list.")]
    [DefaultValue(FontStyle.Regular)]
    public FontStyle SelectedFontStyle
    {
        get => _style;
        set
        {
            FontStyle next = KryptonFontStyleChoices.IndexOf(value) < 0 ? FontStyle.Regular : value;
            if (_style == next && ComboBox.SelectedIndex >= 0)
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

    /// <summary>Gets or sets the catalog used for <see cref="FontFamilyName"/>. This item does not dispose it.</summary>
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

    private void Rebuild(bool raise)
    {
        FontStyle previous = _style;
        _updating = true;
        try
        {
            ComboBox.BeginUpdate();
            ComboBox.Items.Clear();
            int select = 0;
            for (int i = 0; i < KryptonFontStyleChoices.Count; i++)
            {
                FontStyle style = KryptonFontStyleChoices.StyleAt(i);
                if (!IsOffered(style))
                {
                    continue;
                }

                int added = ComboBox.Items.Add(KryptonFontStyleChoices.TextAt(i));
                if (style == _style)
                {
                    select = added;
                }
            }

            if (ComboBox.Items.Count == 0)
            {
                ComboBox.Items.Add(KryptonFontStyleChoices.TextAt(0));
                _style = FontStyle.Regular;
                select = 0;
            }
            else if (!IsOffered(_style))
            {
                _style = StyleOfText(ComboBox.Items[0]?.ToString());
                select = 0;
            }

            ComboBox.SelectedIndex = select;
            Text = KryptonFontStyleChoices.TextAt(KryptonFontStyleChoices.IndexOf(_style) < 0 ? 0 : KryptonFontStyleChoices.IndexOf(_style));
        }
        finally
        {
            ComboBox.EndUpdate();
            _updating = false;
        }

        if (raise && _style != previous)
        {
            SelectedFontStyleChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private bool IsOffered(FontStyle style)
    {
        if (_family.Length == 0 || _source == null)
        {
            return _family.Length == 0 || style == FontStyle.Regular || ProbeInstalled(style);
        }

        return _source.IsStyleAvailable(_family, style);
    }

    private bool ProbeInstalled(FontStyle style)
    {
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

    private void OnIndexChanged(object? sender, EventArgs e)
    {
        if (_updating || ComboBox.SelectedIndex < 0 || ComboBox.SelectedIndex >= ComboBox.Items.Count)
        {
            return;
        }

        FontStyle next = StyleOfText(ComboBox.Items[ComboBox.SelectedIndex]?.ToString());
        if (_style == next)
        {
            return;
        }

        _style = next;
        Text = KryptonFontStyleChoices.TextAt(KryptonFontStyleChoices.IndexOf(_style));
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
