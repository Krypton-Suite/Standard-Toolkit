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
/// Krypton-themed designer editor for choosing a folder path.
/// </summary>
public class KryptonDesignerFolderNameEditor : UITypeEditor
{
    #region Identity
    /// <summary>
    /// Native editor type used when <see cref="KryptonManager.KryptonEditorStyle"/> is <see cref="DesignerEditorStyle.Win32"/>.
    /// </summary>
    protected virtual string NativeEditorTypeName => KryptonDesignerEditorCatalog.FolderName;

    /// <inheritdoc />
    public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext? context) =>
        KryptonDesignerEditorSelector.SelectEditStyle(this, NativeEditorTypeName, context, UITypeEditorEditStyle.Modal);

    /// <inheritdoc />
    public override object? EditValue(ITypeDescriptorContext? context, IServiceProvider provider, object? value)
    {
        if (KryptonDesignerEditorSelector.TryEditNative(this, NativeEditorTypeName, context, provider, value, out var nativeResult))
        {
            return nativeResult;
        }

        using var dialog = CreateFolderDialog(context, @"Select a directory");
        if (value is string path && !string.IsNullOrWhiteSpace(path))
        {
            dialog.SelectedPath = path;
        }

        return dialog.ShowDialog() == DialogResult.OK ? dialog.SelectedPath : value;
    }
    #endregion

    #region Protected
    /// <summary>
    /// Creates the folder browser dialog shown by the editor.
    /// </summary>
    /// <param name="context">Designer context.</param>
    /// <param name="description">Dialog description.</param>
    /// <returns>Folder browser dialog.</returns>
    protected virtual KryptonFolderBrowserDialog CreateFolderDialog(ITypeDescriptorContext? context, string description)
    {
        var dialog = new KryptonFolderBrowserDialog();
        if (!string.IsNullOrWhiteSpace(description))
        {
            dialog.Title = description;
        }

        return dialog;
    }
    #endregion
}

/// <summary>
/// Krypton-themed designer editor for choosing the initial folder path of a folder browser dialog.
/// </summary>
public sealed class KryptonDesignerSelectedPathEditor : KryptonDesignerFolderNameEditor
{
    #region Protected
    /// <inheritdoc />
    protected override string NativeEditorTypeName => KryptonDesignerEditorCatalog.SelectedPath;

    /// <inheritdoc />
    protected override KryptonFolderBrowserDialog CreateFolderDialog(ITypeDescriptorContext? context, string description) =>
        base.CreateFolderDialog(context, @"Select the directory that will initially be opened in the dialog.");
    #endregion
}
