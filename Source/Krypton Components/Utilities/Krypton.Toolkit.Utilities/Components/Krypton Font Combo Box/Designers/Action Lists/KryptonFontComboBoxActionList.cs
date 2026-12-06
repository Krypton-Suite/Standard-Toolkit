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
/// Smart-tag action list for <see cref="KryptonFontComboBox"/>.
/// </summary>
internal class KryptonFontComboBoxActionList : DesignerActionList
{
    private readonly KryptonFontComboBox _control;
    private readonly IComponentChangeService? _service;

    /// <summary>
    /// Initializes a new instance of the <see cref="KryptonFontComboBoxActionList"/> class.
    /// </summary>
    /// <param name="owner">Designer that owns this action list.</param>
    public KryptonFontComboBoxActionList(KryptonFontComboBoxDesigner owner)
        : base(owner.Component)
    {
        _control = (KryptonFontComboBox)owner.Component!;
        _service = GetService(typeof(IComponentChangeService)) as IComponentChangeService;
    }

    /// <summary>Gets or sets whether family names are drawn in their own face.</summary>
    public bool ShowFontPreview
    {
        get => _control.ShowFontPreview;
        set => Set(() => _control.ShowFontPreview, value, show => _control.ShowFontPreview = show);
    }

    /// <summary>Gets or sets whether typing filters the list.</summary>
    public bool FilterEnabled
    {
        get => _control.FilterEnabled;
        set => Set(() => _control.FilterEnabled, value, enabled => _control.FilterEnabled = enabled);
    }

    /// <summary>Gets or sets whether recent families are listed first.</summary>
    public bool ShowRecentFonts
    {
        get => _control.ShowRecentFonts;
        set => Set(() => _control.ShowRecentFonts, value, show => _control.ShowRecentFonts = show);
    }

    /// <summary>Gets or sets whether favourite families are listed first.</summary>
    public bool ShowFavouriteFonts
    {
        get => _control.ShowFavouriteFonts;
        set => Set(() => _control.ShowFavouriteFonts, value, show => _control.ShowFavouriteFonts = show);
    }

    /// <inheritdoc />
    public override DesignerActionItemCollection GetSortedActionItems()
    {
        var actions = new DesignerActionItemCollection();
        actions.Add(new DesignerActionHeaderItem(@"Appearance"));
        actions.Add(new DesignerActionPropertyItem(nameof(ShowFontPreview), @"Font preview", @"Appearance", @"Draw each family name in that face."));
        actions.Add(new DesignerActionPropertyItem(nameof(FilterEnabled), @"Filter", @"Appearance", @"Filter the list as the user types."));
        actions.Add(new DesignerActionPropertyItem(nameof(ShowRecentFonts), @"Recent fonts", @"Appearance", @"Pin recently chosen families above the list."));
        actions.Add(new DesignerActionPropertyItem(nameof(ShowFavouriteFonts), @"Favourites", @"Appearance", @"Pin favourite families above the list."));
        return actions;
    }

    private void Set<T>(Func<T> get, T value, Action<T> apply)
    {
        T current = get();
        if (EqualityComparer<T>.Default.Equals(current, value))
        {
            return;
        }

        _service?.OnComponentChanged(_control, null, current, value);
        apply(value);
    }
}
