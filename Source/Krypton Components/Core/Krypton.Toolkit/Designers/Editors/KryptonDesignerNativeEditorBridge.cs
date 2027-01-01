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
/// Creates native WinForms designer editors from <c>System.Design</c> / <c>System.Windows.Forms.Design</c>.
/// </summary>
internal static class KryptonDesignerNativeEditorBridge
{
    #region Static Fields
    private static Assembly? _designAssembly;
    private static readonly Dictionary<string, UITypeEditor> _uiTypeEditors = new Dictionary<string, UITypeEditor>(StringComparer.Ordinal);
    private static readonly Dictionary<string, CollectionEditor> _collectionEditors = new Dictionary<string, CollectionEditor>(StringComparer.Ordinal);
    private static readonly object _sync = new object();
    #endregion

    #region Identity
    /// <summary>
    /// Creates a native <see cref="UITypeEditor"/> instance.
    /// </summary>
    /// <param name="typeName">Short or fully-qualified native editor type name.</param>
    /// <returns>Native editor instance.</returns>
    internal static UITypeEditor CreateUITypeEditor(string typeName) =>
        TryCreateUITypeEditor(typeName) ?? ThrowHelper.ThrowInvalidOperationException<UITypeEditor>($"Unable to create native editor '{typeName}'.");

    /// <summary>
    /// Creates a native <see cref="CollectionEditor"/> instance.
    /// </summary>
    /// <param name="typeName">Short or fully-qualified native editor type name.</param>
    /// <param name="collectionType">Collection item type.</param>
    /// <returns>Native editor instance.</returns>
    internal static CollectionEditor CreateCollectionEditor(string typeName, Type collectionType) =>
        TryCreateCollectionEditor(typeName, collectionType) ?? ThrowHelper.ThrowInvalidOperationException<CollectionEditor>($"Unable to create native collection editor '{typeName}'.");

    /// <summary>
    /// Tries to create a native <see cref="UITypeEditor"/>.
    /// </summary>
    /// <param name="typeName">Short or fully-qualified native editor type name.</param>
    /// <returns>Native editor, or <see langword="null"/> when the type cannot be created.</returns>
    /// <remarks>
    /// Successful instances are cached by type name. The editor-mode flag is not cached.
    /// </remarks>
    internal static UITypeEditor? TryCreateUITypeEditor(string typeName)
    {
        if (string.IsNullOrWhiteSpace(typeName))
        {
            return null;
        }

        lock (_sync)
        {
            if (_uiTypeEditors.TryGetValue(typeName, out var cached))
            {
                return cached;
            }

            var created = CreateUITypeEditorCore(typeName);
            if (created is not null)
            {
                _uiTypeEditors[typeName] = created;
            }

            return created;
        }
    }

    /// <summary>
    /// Tries to create a native <see cref="CollectionEditor"/>.
    /// </summary>
    /// <param name="typeName">Short or fully-qualified native editor type name.</param>
    /// <param name="collectionType">Collection item type.</param>
    /// <returns>Native collection editor, or <see langword="null"/> when the type cannot be created.</returns>
    internal static CollectionEditor? TryCreateCollectionEditor(string typeName, Type collectionType)
    {
        if (string.IsNullOrWhiteSpace(typeName) || collectionType is null)
        {
            return null;
        }

        var cacheKey = typeName + @"|" + collectionType.AssemblyQualifiedName;
        lock (_sync)
        {
            if (_collectionEditors.TryGetValue(cacheKey, out var cached))
            {
                return cached;
            }

            var created = CreateCollectionEditorCore(typeName, collectionType);
            if (created is not null)
            {
                _collectionEditors[cacheKey] = created;
            }

            return created;
        }
    }
    #endregion

    #region Implementation
    private static UITypeEditor? CreateUITypeEditorCore(string typeName)
    {
        var editorType = TryGetDesignType(typeName);
        if (editorType is null || !typeof(UITypeEditor).IsAssignableFrom(editorType) || editorType.IsAbstract)
        {
            return null;
        }

        try
        {
            return Activator.CreateInstance(
                editorType,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                binder: null,
                args: null,
                culture: null) as UITypeEditor;
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static CollectionEditor? CreateCollectionEditorCore(string typeName, Type collectionType)
    {
        var editorType = TryGetDesignType(typeName);
        if (editorType is null || !typeof(CollectionEditor).IsAssignableFrom(editorType) || editorType.IsAbstract)
        {
            return null;
        }

        // Specialized native collection editors usually expose a parameterless constructor.
        // The generic CollectionEditor requires the collection item type.
        var created = TryCreate(editorType, null) as CollectionEditor
                      ?? TryCreate(editorType, new object[] { collectionType }) as CollectionEditor;
        return created;
    }

    private static object? TryCreate(Type editorType, object[]? args)
    {
        try
        {
            return Activator.CreateInstance(
                editorType,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                binder: null,
                args: args,
                culture: null);
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static Type? TryGetDesignType(string typeName)
    {
        try
        {
            if (typeName.IndexOf(',') >= 0)
            {
                return Type.GetType(typeName, throwOnError: false);
            }

            if (typeName.IndexOf('.') >= 0)
            {
                var qualified = Type.GetType(typeName, throwOnError: false)
                                ?? Type.GetType(typeName + @", System.Design", throwOnError: false)
                                ?? Type.GetType(typeName + @", System.Drawing", throwOnError: false)
                                ?? Type.GetType(typeName + @", System.Windows.Forms.Design", throwOnError: false);
                if (qualified is not null)
                {
                    return qualified;
                }

                return TryGetFromDesignAssembly(typeName);
            }

            return TryGetFromDesignAssembly(@"System.Windows.Forms.Design." + typeName)
                   ?? TryGetFromDesignAssembly(@"System.ComponentModel.Design." + typeName)
                   ?? TryGetFromDesignAssembly(@"System.Drawing.Design." + typeName);
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static Type? TryGetFromDesignAssembly(string fullName)
    {
        var assembly = TryGetDesignAssembly();
        return assembly?.GetType(fullName, throwOnError: false);
    }

    private static Assembly? TryGetDesignAssembly()
    {
        if (_designAssembly is not null)
        {
            return _designAssembly;
        }

        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            var name = assembly.GetName().Name;
            if (name is "System.Windows.Forms.Design" or "System.Design")
            {
                _designAssembly = assembly;
                return _designAssembly;
            }
        }

        foreach (var assemblyName in new[] { "System.Windows.Forms.Design", "System.Design" })
        {
            try
            {
                _designAssembly = Assembly.Load(assemblyName);
                return _designAssembly;
            }
            catch (FileNotFoundException)
            {
            }
            catch (FileLoadException)
            {
            }
        }

        return null;
    }
    #endregion
}

/// <summary>
/// Forwards designer editing to a native WinForms <see cref="UITypeEditor"/>.
/// </summary>
public abstract class KryptonDesignerNativeUITypeEditor : UITypeEditor
{
    #region Instance Fields
    private UITypeEditor? _nativeEditor;
    #endregion

    #region Protected
    /// <summary>
    /// Gets the short native editor type name in <c>System.Windows.Forms.Design</c>.
    /// </summary>
    protected abstract string NativeEditorTypeName { get; }

    /// <summary>
    /// Gets the native editor instance.
    /// </summary>
    protected UITypeEditor NativeEditor =>
        _nativeEditor ??= KryptonDesignerNativeEditorBridge.CreateUITypeEditor(NativeEditorTypeName);

    /// <inheritdoc />
    public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext? context) =>
        NativeEditor.GetEditStyle(context);

    /// <inheritdoc />
    public override object? EditValue(ITypeDescriptorContext? context, IServiceProvider provider, object? value) =>
        NativeEditor.EditValue(context, provider, value);

    /// <inheritdoc />
    public override bool GetPaintValueSupported(ITypeDescriptorContext? context) =>
        NativeEditor.GetPaintValueSupported(context);

    /// <inheritdoc />
    public override void PaintValue(PaintValueEventArgs e) => NativeEditor.PaintValue(e);

    /// <inheritdoc />
    public override bool IsDropDownResizable => NativeEditor.IsDropDownResizable;
    #endregion
}

/// <summary>
/// Forwards designer editing to a native WinForms <see cref="CollectionEditor"/>.
/// </summary>
public abstract class KryptonDesignerNativeCollectionEditor : CollectionEditor
{
    #region Instance Fields
    private CollectionEditor? _nativeEditor;
    #endregion

    #region Identity
    /// <summary>
    /// Initialize a new instance of the <see cref="KryptonDesignerNativeCollectionEditor"/> class.
    /// </summary>
    /// <param name="nativeEditorTypeName">Short native editor type name.</param>
    /// <param name="collectionType">Collection item type.</param>
    protected KryptonDesignerNativeCollectionEditor(string nativeEditorTypeName, Type collectionType)
        : base(collectionType)
    {
        NativeEditorTypeName = nativeEditorTypeName;
    }
    #endregion

    #region Protected
    /// <summary>
    /// Gets the short native editor type name in <c>System.Windows.Forms.Design</c>.
    /// </summary>
    protected string NativeEditorTypeName { get; }

    /// <summary>
    /// Gets the native editor instance.
    /// </summary>
    protected CollectionEditor NativeEditor =>
        _nativeEditor ??= KryptonDesignerNativeEditorBridge.CreateCollectionEditor(NativeEditorTypeName, CollectionType);

    /// <inheritdoc />
    public override object? EditValue(ITypeDescriptorContext? context, IServiceProvider provider, object? value) =>
        NativeEditor.EditValue(context, provider, value);
    #endregion
}
