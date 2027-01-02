#region BSD License
/*
 * New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 * Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 */
#endregion

namespace Krypton.Toolkit.Design.Client;

/// <summary>
/// Resolves <c>KryptonManager.GlobalKryptonEditorStyle</c> from the designer context without referencing Toolkit.
/// </summary>
internal static class KryptonDesignerClientEditorMode
{
    private const string ManagerTypeName = @"KryptonManager";
    private const string StylePropertyName = @"GlobalKryptonEditorStyle";
    private const string KryptonStyleName = @"Krypton";
    private static readonly string[] NativeDesignAssemblyNames =
    {
        @"System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a",
        @"System.Drawing.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a",
        @"System.Windows.Forms.Design",
        @"System.Design",
        @"System.Drawing.Design"
    };

    /// <summary>
    /// Returns <see langword="true"/> when Krypton editors should run.
    /// Defaults to <see langword="true"/> when no manager is present.
    /// </summary>
    internal static bool UseKryptonEditors(ITypeDescriptorContext? context)
    {
        if (TryReadStyle(context?.Instance, out var fromInstance))
        {
            return fromInstance;
        }

        if (TryReadFromContainer(context?.Container, out var fromContainer))
        {
            return fromContainer;
        }

        if (context?.GetService(typeof(IDesignerHost)) is IDesignerHost host
            && TryReadFromContainer(host.Container, out var fromHost))
        {
            return fromHost;
        }

        return true;
    }

    /// <summary>
    /// Tries to create a native designer editor from <c>System.Design</c> / <c>System.Drawing</c>.
    /// </summary>
    internal static UITypeEditor? TryCreateNativeEditor(string typeName)
    {
        try
        {
            var type = TryGetNativeEditorType(typeName);
            if (type is null || !typeof(UITypeEditor).IsAssignableFrom(type) || type.IsAbstract)
            {
                return null;
            }

            var created = Activator.CreateInstance(type) as UITypeEditor;
            if (created is null || created.GetType().Namespace?.StartsWith(@"Krypton.", StringComparison.Ordinal) == true)
            {
                return null;
            }

            return created;
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// <summary>
    /// Locates a Framework or modern designer editor type.
    /// <c>ImageEditor</c> lives in <c>System.Drawing.Design</c> on .NET Framework and needs the strong name.
    /// </summary>
    private static Type? TryGetNativeEditorType(string typeName)
    {
        var type = Type.GetType(typeName, throwOnError: false)
                   ?? Type.GetType(typeName + @", System.Design", throwOnError: false)
                   ?? Type.GetType(typeName + @", System.Drawing.Design", throwOnError: false)
                   ?? Type.GetType(typeName + @", System.Drawing", throwOnError: false)
                   ?? Type.GetType(typeName + @", System.Windows.Forms.Design", throwOnError: false)
                   ?? Type.GetType(typeName + @", System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", throwOnError: false)
                   ?? Type.GetType(typeName + @", System.Drawing.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", throwOnError: false);
        if (type is not null)
        {
            return type;
        }

        foreach (var assemblyName in NativeDesignAssemblyNames)
        {
            try
            {
                var assembly = Assembly.Load(assemblyName);
                type = assembly.GetType(typeName, throwOnError: false);
                if (type is not null)
                {
                    return type;
                }
            }
            catch (Exception)
            {
            }
        }

        return null;
    }

    private static bool TryReadFromContainer(IContainer? container, out bool value)
    {
        value = true;
        if (container is null)
        {
            return false;
        }

        foreach (IComponent component in container.Components)
        {
            if (TryReadStyle(component, out value))
            {
                return true;
            }
        }

        return false;
    }

    private static bool TryReadStyle(object? instance, out bool value)
    {
        value = true;
        if (instance is null || instance.GetType().Name != ManagerTypeName)
        {
            return false;
        }

        var property = TypeDescriptor.GetProperties(instance)[StylePropertyName];
        if (property is null)
        {
            return false;
        }

        var style = property.GetValue(instance);
        if (style is null)
        {
            return false;
        }

        // Client cannot reference Toolkit, so compare the enum by name or underlying value.
        value = string.Equals(style.ToString(), KryptonStyleName, StringComparison.Ordinal)
                || Convert.ToInt32(style) == 0;
        return true;
    }
}
