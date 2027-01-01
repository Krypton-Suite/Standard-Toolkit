#region BSD License
/*
 * New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 * Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2027. All rights reserved.
 */
#endregion

namespace Krypton.Toolkit.Design.Client;

/// <summary>
/// Resolves <c>KryptonManager.GlobalUseKryptonEditors</c> from the designer context without referencing Toolkit.
/// </summary>
internal static class KryptonDesignerClientEditorMode
{
    private const string ManagerTypeName = @"KryptonManager";
    private const string FlagPropertyName = @"GlobalUseKryptonEditors";

    /// <summary>
    /// Returns <see langword="true"/> when Krypton editors should run.
    /// Defaults to <see langword="true"/> when no manager is present.
    /// </summary>
    internal static bool UseKryptonEditors(ITypeDescriptorContext? context)
    {
        if (TryReadFlag(context?.Instance, out var fromInstance))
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
            var type = Type.GetType(typeName + @", System.Design", throwOnError: false)
                       ?? Type.GetType(typeName + @", System.Drawing", throwOnError: false)
                       ?? Type.GetType(typeName + @", System.Windows.Forms.Design", throwOnError: false);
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

    private static bool TryReadFromContainer(IContainer? container, out bool value)
    {
        value = true;
        if (container is null)
        {
            return false;
        }

        foreach (IComponent component in container.Components)
        {
            if (TryReadFlag(component, out value))
            {
                return true;
            }
        }

        return false;
    }

    private static bool TryReadFlag(object? instance, out bool value)
    {
        value = true;
        if (instance is null || instance.GetType().Name != ManagerTypeName)
        {
            return false;
        }

        var property = TypeDescriptor.GetProperties(instance)[FlagPropertyName];
        if (property?.PropertyType != typeof(bool))
        {
            return false;
        }

        value = (bool)property.GetValue(instance)!;
        return true;
    }
}
