#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

using System.IO;
using Krypton.Ribbon;

namespace TestForm;

/// <summary>
/// Exercises <see cref="KryptonFontComboBox"/> and <see cref="KryptonFontRibbonComboBox"/> on one shared catalog (issue #4727).
/// </summary>
public partial class KryptonFontComboBoxDemo : KryptonForm
{
    private readonly KryptonFontSelectionSource _shared = new KryptonFontSelectionSource();
    private Font? _sampleFont;
    private bool _syncing;

    public KryptonFontComboBoxDemo()
    {
        InitializeComponent();
    }

    private void CreateRibbon()
    {
        _ribbonFonts = new KryptonFontRibbonComboBox();
        _ribbonStyle = new KryptonFontStyleRibbonComboBox();
        var triple = new KryptonRibbonGroupTriple();
        triple.Items!.Add(_ribbonFonts);
        triple.Items.Add(_ribbonStyle);
        var group = new KryptonRibbonGroup { TextLine1 = @"Font" };
        group.Items.Add(triple);
        var tab = new KryptonRibbonTab { Text = @"Home" };
        tab.Groups.Add(group);
        kribbon.RibbonTabs.Add(tab);
        kribbon.SelectedTab = tab;
    }

    private void KryptonFontComboBoxDemo_Load(object? sender, EventArgs e)
    {
        kfontCombo.FontSource = _shared;
        _ribbonFonts.FontSource = _shared;
        kcmbStyle.FontSource = _shared;
        _ribbonStyle.FontSource = _shared;
        string listsDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Krypton", @"StandardToolkit");
        Directory.CreateDirectory(listsDirectory);
        kfontCombo.ListsPath = Path.Combine(listsDirectory, @"font-lists.txt");
        _shared.AddFavourite(@"Segoe UI");
        _shared.AddFavourite(@"Georgia");
        _shared.AddFavourite(@"Consolas");

        kchkPreview.Checked = kfontCombo.ShowFontPreview;
        kchkFilter.Checked = kfontCombo.FilterEnabled;
        kchkRecent.Checked = kfontCombo.ShowRecentFonts;
        kchkFavourites.Checked = false;
        knudSize.Value = 18;

        string family = _shared.TryResolveFamilyName(@"Segoe UI", out string canonical)
            ? canonical
            : _shared.FontNames.Count > 0 ? _shared.FontNames[0] : string.Empty;
        if (family.Length > 0)
        {
            kfontCombo.SelectedFontFamilyName = family;
            kfontCombo.SelectedFontSize = 18f;
            CopySelection(kfontCombo, _ribbonFonts);
            SyncStylePickers(kfontCombo.SelectedFontFamilyName, kfontCombo.SelectedFontStyle);
        }

        kfontCombo.SelectedFontFamilyChanged += OnComboFamilyChanged;
        _ribbonFonts.SelectedFontFamilyChanged += OnRibbonFamilyChanged;
        kchkPreview.CheckedChanged += OnPreviewChanged;
        kchkFilter.CheckedChanged += OnFilterChanged;
        kchkRecent.CheckedChanged += OnRecentChanged;
        kchkFavourites.CheckedChanged += OnFavouritesChanged;
        kcmbStyle.SelectedFontStyleChanged += OnStylePicked;
        _ribbonStyle.SelectedFontStyleChanged += OnRibbonStylePicked;
        knudSize.ValueChanged += OnSizeChanged;
        kbtnFavourite.Click += OnAddFavourite;
        kbtnLoadFont.Click += OnLoadFontFile;
        ApplySample(kfontCombo.CreateSelectedFont(), kfontCombo.SelectedFontFamilyName);
    }

    private void OnComboFamilyChanged(object? sender, KryptonFontFamilyEventArgs e)
    {
        if (_syncing)
        {
            return;
        }

        _syncing = true;
        try
        {
            CopySelection(kfontCombo, _ribbonFonts);
            SyncStylePickers(kfontCombo.SelectedFontFamilyName, kfontCombo.SelectedFontStyle);
            ApplySample(kfontCombo.CreateSelectedFont(), e.FamilyName);
        }
        finally
        {
            _syncing = false;
        }
    }

    private void OnRibbonFamilyChanged(object? sender, KryptonFontFamilyEventArgs e)
    {
        if (_syncing)
        {
            return;
        }

        _syncing = true;
        try
        {
            CopySelection(_ribbonFonts, kfontCombo);
            SyncStylePickers(_ribbonFonts.SelectedFontFamilyName, _ribbonFonts.SelectedFontStyle);
            ApplySample(_ribbonFonts.CreateSelectedFont(), e.FamilyName);
        }
        finally
        {
            _syncing = false;
        }
    }

    private static void CopySelection(KryptonFontComboBox from, KryptonFontRibbonComboBox to)
    {
        if (!string.Equals(to.SelectedFontFamilyName, from.SelectedFontFamilyName, StringComparison.Ordinal))
        {
            to.SelectedFontFamilyName = from.SelectedFontFamilyName;
        }

        to.SelectedFontStyle = from.SelectedFontStyle;
        to.SelectedFontSize = from.SelectedFontSize;
    }

    private static void CopySelection(KryptonFontRibbonComboBox from, KryptonFontComboBox to)
    {
        if (!string.Equals(to.SelectedFontFamilyName, from.SelectedFontFamilyName, StringComparison.Ordinal))
        {
            to.SelectedFontFamilyName = from.SelectedFontFamilyName;
        }

        to.SelectedFontStyle = from.SelectedFontStyle;
        to.SelectedFontSize = from.SelectedFontSize;
    }

    private void OnPreviewChanged(object? sender, EventArgs e)
    {
        kfontCombo.ShowFontPreview = kchkPreview.Checked;
        _ribbonFonts.ShowFontPreview = kchkPreview.Checked;
    }

    private void OnFilterChanged(object? sender, EventArgs e)
    {
        kfontCombo.FilterEnabled = kchkFilter.Checked;
        _ribbonFonts.FilterEnabled = kchkFilter.Checked;
    }

    private void OnRecentChanged(object? sender, EventArgs e)
    {
        kfontCombo.ShowRecentFonts = kchkRecent.Checked;
        _ribbonFonts.ShowRecentFonts = kchkRecent.Checked;
    }

    private void OnFavouritesChanged(object? sender, EventArgs e)
    {
        kfontCombo.ShowFavouriteFonts = kchkFavourites.Checked;
        _ribbonFonts.ShowFavouriteFonts = kchkFavourites.Checked;
    }

    private void OnStylePicked(object? sender, EventArgs e)
    {
        if (_syncing)
        {
            return;
        }

        kfontCombo.SelectedFontStyle = kcmbStyle.SelectedFontStyle;
    }

    private void OnRibbonStylePicked(object? sender, EventArgs e)
    {
        if (_syncing)
        {
            return;
        }

        _ribbonFonts.SelectedFontStyle = _ribbonStyle.SelectedFontStyle;
    }

    private void SyncStylePickers(string familyName, FontStyle style)
    {
        kcmbStyle.FontFamilyName = familyName;
        _ribbonStyle.FontFamilyName = familyName;
        kcmbStyle.SelectedFontStyle = style;
        _ribbonStyle.SelectedFontStyle = style;
        if (kfontCombo.SelectedFontStyle != kcmbStyle.SelectedFontStyle)
        {
            kfontCombo.SelectedFontStyle = kcmbStyle.SelectedFontStyle;
        }

        if (_ribbonFonts.SelectedFontStyle != _ribbonStyle.SelectedFontStyle)
        {
            _ribbonFonts.SelectedFontStyle = _ribbonStyle.SelectedFontStyle;
        }
    }

    private void OnLoadFontFile(object? sender, EventArgs e)
    {
        using (var dialog = new OpenFileDialog())
        {
            dialog.Filter = @"Font files (*.ttf;*.otf)|*.ttf;*.otf|All files (*.*)|*.*";
            dialog.Title = @"Load a font file";
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            int added = _shared.IncludeFontFile(dialog.FileName);
            klblStatus.Text = added > 0
                ? @"Loaded " + added.ToString(CultureInfo.CurrentCulture) + @" families from the file."
                : @"That file did not add a font.";
        }
    }

    private void OnSizeChanged(object? sender, EventArgs e)
    {
        if (_syncing)
        {
            return;
        }

        kfontCombo.SelectedFontSize = (float)knudSize.Value;
    }

    private void OnAddFavourite(object? sender, EventArgs e)
    {
        if (kfontCombo.AddFavourite(kfontCombo.SelectedFontFamilyName))
        {
            kchkFavourites.Checked = true;
        }

        klblStatus.Text = @"Favourite: " + kfontCombo.SelectedFontFamilyName;
    }

    private void ApplySample(Font? created, string familyName)
    {
        if (created == null)
        {
            klblStatus.Text = familyName.Length == 0
                ? @"No family selected."
                : familyName + @" cannot be created at this size and style.";
            return;
        }

        Font? previous = _sampleFont;
        _sampleFont = created;
        krtbSample.SelectAll();
        krtbSample.SelectionFont = created;
        krtbSample.Select(0, 0);
        previous?.Dispose();
        klblStatus.Text = created.Name + @" " + created.SizeInPoints.ToString("0") + @" pt " + created.Style;
    }
}
