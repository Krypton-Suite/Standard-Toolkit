#region BSD License
/*
 *
 * New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 * Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege et al. 2026 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Native Windows Forms designer editor type names used when
/// <see cref="KryptonManager.KryptonEditorStyle"/> is <see langword="false"/>.
/// </summary>
internal static class KryptonDesignerEditorCatalog
{
    /// <summary>Native image picker.</summary>
    internal const string Image = @"System.Drawing.Design.ImageEditor";

    /// <summary>Native multiline string editor.</summary>
    internal const string MultilineString = @"System.ComponentModel.Design.MultilineStringEditor";

    /// <summary>Native string-array editor used by <c>Lines</c> properties.</summary>
    internal const string StringArray = @"System.Windows.Forms.Design.StringArrayEditor";

    /// <summary>Native string-collection editor.</summary>
    internal const string StringCollection = @"System.Windows.Forms.Design.StringCollectionEditor";

    /// <summary>Native folder picker.</summary>
    internal const string FolderName = @"System.Windows.Forms.Design.FolderNameEditor";

    /// <summary>Native selected-path folder picker.</summary>
    internal const string SelectedPath = @"System.Windows.Forms.Design.SelectedPathEditor";

    /// <summary>Native image-index / image-key editor.</summary>
    internal const string ImageIndex = @"System.Windows.Forms.Design.ImageIndexEditor";

    /// <summary>Native format-string editor.</summary>
    internal const string FormatString = @"System.Windows.Forms.Design.FormatStringEditor";

    /// <summary>Native masked-text editor.</summary>
    internal const string MaskedTextBoxText = @"System.Windows.Forms.Design.MaskedTextBoxTextEditor";

    /// <summary>Native data-member field editor.</summary>
    internal const string DataMemberField = @"System.Windows.Forms.Design.DataMemberFieldEditor";

    /// <summary>Native data-source list editor.</summary>
    internal const string DataSourceList = @"System.Windows.Forms.Design.DataSourceListEditor";

    /// <summary>Native generic collection editor.</summary>
    internal const string Collection = @"System.ComponentModel.Design.CollectionEditor";

    /// <summary>Native ListView column-header collection editor.</summary>
    internal const string ColumnHeaderCollection = @"System.Windows.Forms.Design.ColumnHeaderCollectionEditor";

    /// <summary>Native ListView item collection editor.</summary>
    internal const string ListViewItemCollection = @"System.Windows.Forms.Design.ListViewItemCollectionEditor";

    /// <summary>Native ListView group collection editor.</summary>
    internal const string ListViewGroupCollection = @"System.Windows.Forms.Design.ListViewGroupCollectionEditor";

    /// <summary>Native TreeView node collection editor.</summary>
    internal const string TreeNodeCollection = @"System.Windows.Forms.Design.TreeNodeCollectionEditor";

    /// <summary>Native table-layout style collection editor.</summary>
    internal const string TableLayoutStyle = @"System.Windows.Forms.Design.StyleCollectionEditor";
}
