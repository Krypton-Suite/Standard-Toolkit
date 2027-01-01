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
/// Chooses the Krypton or native designer editor at invocation time.
/// </summary>
/// <remarks>
/// The mode is read from <see cref="KryptonManager.UseKryptonEditors"/> on every call and is never cached.
/// Native instances are created only through <see cref="KryptonDesignerNativeEditorBridge"/> so a registered
/// Krypton type cannot recurse into itself. When the selected side cannot be created, the remaining valid
/// implementation is used so a property is never left without an editor.
/// </remarks>
internal static class KryptonDesignerEditorSelector
{
    #region Identity
    /// <summary>
    /// Returns the native editor when native mode is active and the type can be created.
    /// </summary>
    /// <param name="kryptonEditor">Registered Krypton editor. Used only as a recursion guard.</param>
    /// <param name="nativeTypeName">Catalog type name of the native equivalent.</param>
    /// <param name="context">Optional designer context used to supply a <see cref="Type"/> constructor argument.</param>
    /// <returns>Native editor, or <see langword="null"/> to keep the Krypton implementation.</returns>
    internal static UITypeEditor? TryGetNativeUITypeEditor(
        UITypeEditor kryptonEditor,
        string nativeTypeName,
        ITypeDescriptorContext? context = null)
    {
        if (KryptonManager.UseKryptonEditors)
        {
            return null;
        }

        var native = KryptonDesignerNativeEditorBridge.TryCreateUITypeEditor(
            nativeTypeName,
            context?.PropertyDescriptor?.PropertyType);
        return IsSafeNativeEditor(kryptonEditor, native) ? native : null;
    }

    /// <summary>
    /// Returns the native collection editor when native mode is active and the type can be created.
    /// </summary>
    /// <param name="kryptonEditor">Registered Krypton collection editor.</param>
    /// <param name="nativeTypeName">Catalog type name of the native equivalent.</param>
    /// <param name="collectionType">Collection item type passed to a native <see cref="CollectionEditor"/> constructor.</param>
    /// <returns>Native collection editor, or <see langword="null"/> to keep the Krypton implementation.</returns>
    internal static CollectionEditor? TryGetNativeCollectionEditor(
        CollectionEditor kryptonEditor,
        string? nativeTypeName,
        Type collectionType)
    {
        if (KryptonManager.UseKryptonEditors || string.IsNullOrEmpty(nativeTypeName))
        {
            return null;
        }

        var native = KryptonDesignerNativeEditorBridge.TryCreateCollectionEditor(nativeTypeName!, collectionType);
        return IsSafeNativeEditor(kryptonEditor, native) ? native : null;
    }

    /// <summary>
    /// Queries <see cref="UITypeEditor.GetEditStyle(ITypeDescriptorContext)"/> on the active implementation.
    /// </summary>
    internal static UITypeEditorEditStyle SelectEditStyle(
        UITypeEditor kryptonEditor,
        string nativeTypeName,
        ITypeDescriptorContext? context,
        UITypeEditorEditStyle kryptonStyle)
    {
        var native = TryGetNativeUITypeEditor(kryptonEditor, nativeTypeName, context);
        return native is not null ? native.GetEditStyle(context) : kryptonStyle;
    }

    /// <summary>
    /// Invokes the native editor when native mode is active.
    /// </summary>
    /// <returns><see langword="true"/> when the native editor handled the call.</returns>
    internal static bool TryEditNative(
        UITypeEditor kryptonEditor,
        string nativeTypeName,
        ITypeDescriptorContext? context,
        IServiceProvider? provider,
        object? value,
        out object? result)
    {
        var native = TryGetNativeUITypeEditor(kryptonEditor, nativeTypeName, context);
        if (native is null)
        {
            result = null;
            return false;
        }

        result = native.EditValue(context, provider!, value);
        return true;
    }

    /// <summary>
    /// Queries paint support on the active implementation.
    /// </summary>
    internal static bool SelectPaintValueSupported(
        UITypeEditor kryptonEditor,
        string nativeTypeName,
        ITypeDescriptorContext? context,
        bool kryptonSupported)
    {
        var native = TryGetNativeUITypeEditor(kryptonEditor, nativeTypeName, context);
        return native is not null ? native.GetPaintValueSupported(context) : kryptonSupported;
    }

    /// <summary>
    /// Paints with the native editor when native mode is active.
    /// </summary>
    /// <returns><see langword="true"/> when the native editor handled the call.</returns>
    internal static bool TryPaintNative(UITypeEditor kryptonEditor, string nativeTypeName, PaintValueEventArgs e)
    {
        var native = TryGetNativeUITypeEditor(kryptonEditor, nativeTypeName, e.Context);
        if (native is null)
        {
            return false;
        }

        native.PaintValue(e);
        return true;
    }

    /// <summary>
    /// Queries drop-down resize support on the active implementation.
    /// </summary>
    internal static bool SelectDropDownResizable(
        UITypeEditor kryptonEditor,
        string nativeTypeName,
        bool kryptonResizable)
    {
        var native = TryGetNativeUITypeEditor(kryptonEditor, nativeTypeName);
        return native is not null ? native.IsDropDownResizable : kryptonResizable;
    }
    #endregion

    #region Implementation
    private static bool IsSafeNativeEditor(object kryptonEditor, object? native) =>
        native is not null
        && native.GetType() != kryptonEditor.GetType()
        && native.GetType().Namespace is not null
        && !native.GetType().Namespace!.StartsWith(@"Krypton.", StringComparison.Ordinal);
    #endregion
}
