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
/// Creates native WinForms designer editors from <c>System.Design</c>, <c>System.Windows.Forms.Design</c>, and <c>System.Drawing.Design</c>.
/// </summary>
internal static class KryptonDesignerNativeEditorBridge
{
    #region Static Fields
    private static readonly string[] DesignAssemblyNames =
    {
        @"System.Windows.Forms.Design",
        @"System.Design",
        @"System.Drawing.Design",
        @"System.Drawing",
        @"System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a",
        @"System.Drawing.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a",
        @"System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    };
    private static readonly Type[] UITypeEditorConstructorFallbacks =
    {
        typeof(string[]),
        typeof(string),
        typeof(StringCollection)
    };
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
    /// <param name="constructorArgument">Optional <see cref="Type"/> passed to editors such as <c>StringArrayEditor</c> that have no parameterless constructor.</param>
    /// <returns>Native editor, or <see langword="null"/> when the type cannot be created.</returns>
    /// <remarks>
    /// Successful instances are cached by type name. The editor-mode flag is not cached.
    /// </remarks>
    internal static UITypeEditor? TryCreateUITypeEditor(string typeName, Type? constructorArgument = null)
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

            var created = CreateUITypeEditorCore(typeName, constructorArgument);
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
    private static UITypeEditor? CreateUITypeEditorCore(string typeName, Type? constructorArgument)
    {
        var editorType = TryGetDesignType(typeName);
        if (editorType is null || !typeof(UITypeEditor).IsAssignableFrom(editorType) || editorType.IsAbstract)
        {
            return null;
        }

        // Most native editors are parameterless. StringArrayEditor and StringCollectionEditor require a Type argument.
        var created = TryCreate(editorType, null) as UITypeEditor;
        if (created is not null)
        {
            return created;
        }

        if (constructorArgument is not null)
        {
            created = TryCreate(editorType, new object[] { constructorArgument }) as UITypeEditor;
            if (created is not null)
            {
                return created;
            }
        }

        foreach (var fallback in UITypeEditorConstructorFallbacks)
        {
            if (fallback == constructorArgument)
            {
                continue;
            }

            created = TryCreate(editorType, new object[] { fallback }) as UITypeEditor;
            if (created is not null)
            {
                return created;
            }
        }

        return null;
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
                                ?? Type.GetType(typeName + @", System.Drawing.Design", throwOnError: false)
                                ?? Type.GetType(typeName + @", System.Drawing", throwOnError: false)
                                ?? Type.GetType(typeName + @", System.Windows.Forms.Design", throwOnError: false)
                                ?? Type.GetType(typeName + @", System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", throwOnError: false)
                                ?? Type.GetType(typeName + @", System.Drawing.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", throwOnError: false);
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
        foreach (var assembly in GetDesignAssemblies())
        {
            var type = assembly.GetType(fullName, throwOnError: false);
            if (type is not null)
            {
                return type;
            }
        }

        return null;
    }

    private static Assembly[] GetDesignAssemblies()
    {
        // Re-scan on each lookup. A cached list can miss System.Drawing.Design if it loads later,
        // and Assembly.Load("System.Drawing.Design") fails on .NET Framework without the strong name.
        var found = new List<Assembly>();
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            var name = assembly.GetName().Name;
            if (name is @"System.Windows.Forms.Design" or @"System.Design" or @"System.Drawing.Design" or @"System.Drawing"
                && !found.Contains(assembly))
            {
                found.Add(assembly);
            }
        }

        foreach (var assemblyName in DesignAssemblyNames)
        {
            var simpleName = assemblyName.Split(',')[0];
            var alreadyLoaded = false;
            foreach (var assembly in found)
            {
                if (assembly.GetName().Name == simpleName)
                {
                    alreadyLoaded = true;
                    break;
                }
            }

            if (alreadyLoaded)
            {
                continue;
            }

            try
            {
                found.Add(Assembly.Load(assemblyName));
            }
            catch (FileNotFoundException)
            {
            }
            catch (FileLoadException)
            {
            }
        }

        return found.ToArray();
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
