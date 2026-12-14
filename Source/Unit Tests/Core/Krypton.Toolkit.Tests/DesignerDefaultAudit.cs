#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using System.ComponentModel;
using System.Reflection;

namespace Krypton.Toolkit.Tests;

/// <summary>
/// NUnit port of the walk in Scripts/UnitTests/UnitTest-DesignerSerializationDefaults.ps1.
/// A nested Storage object with IsDefault false is the property-grid "Modified" signal.
/// </summary>
public static class DesignerDefaultAudit
{
    private static readonly HashSet<string> SkipLeaf = new HashSet<string>(StringComparer.Ordinal)
    {
        "Name", "Location", "Size", "Bounds", "ClientSize", "MaximumSize", "MinimumSize",
        "TabIndex", "TabStop", "WindowTarget", "DataBindings", "Controls", "Site", "Container",
        "Handle", "Region", "AccessibilityObject", "CompanyName", "ProductName", "ProductVersion",
        "Tag", "Cursor", "ImeMode", "Parent", "TopLevelControl", "BindingContext", "ContextMenuStrip",
        "Anchor", "Dock", "Margin", "Padding", "AutoScrollMargin", "AutoScrollMinSize",
        "Owner", "Capacity", "UniqueName", "DefaultDataSourceUpdateMode", "CurrentPath"
    };

    /// <summary>
    /// Walks designer-visible properties and returns paths that would look modified.
    /// </summary>
    public static List<string> Walk(object instance, string path)
    {
        var hits = new List<string>();
        WalkCore(instance, path, 0, new HashSet<int>(), hits);
        return hits;
    }

    /// <summary>
    /// Returns whether the designer would serialize <paramref name="propertyName"/>.
    /// </summary>
    public static bool ShouldSerialize(object instance, string propertyName)
    {
        if (instance == null)
        {
            throw new ArgumentNullException(nameof(instance));
        }

        var descriptor = TypeDescriptor.GetProperties(instance)[propertyName];
        if (descriptor == null)
        {
            throw new InvalidOperationException("Missing property " + propertyName + " on " + instance.GetType().FullName);
        }

        return descriptor.ShouldSerializeValue(instance);
    }

    private static void WalkCore(object? instance, string path, int depth, HashSet<int> visited, List<string> hits)
    {
        if (instance == null || depth > 12)
        {
            return;
        }

        var id = System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(instance);
        if (!visited.Add(id))
        {
            return;
        }

        var properties = TypeDescriptor.GetProperties(instance);
        for (var i = 0; i < properties.Count; i++)
        {
            var descriptor = properties[i];
            if (descriptor.DesignTimeOnly)
            {
                continue;
            }

            var visibility = descriptor.SerializationVisibility;
            if (visibility == DesignerSerializationVisibility.Hidden)
            {
                continue;
            }

            if (!descriptor.IsBrowsable && visibility != DesignerSerializationVisibility.Content)
            {
                continue;
            }

            var childPath = string.IsNullOrEmpty(path) ? descriptor.Name : path + "." + descriptor.Name;
            if (childPath.IndexOf("DataBindings", StringComparison.Ordinal) >= 0
                || childPath.IndexOf("ToolkitStrings", StringComparison.Ordinal) >= 0)
            {
                continue;
            }

            object? value;
            try
            {
                value = descriptor.GetValue(instance);
            }
            catch
            {
                continue;
            }

            if (visibility == DesignerSerializationVisibility.Content)
            {
                var isDefault = TryIsDefault(value);
                if (isDefault == false)
                {
                    string shown;
                    try
                    {
                        shown = value?.ToString() ?? string.Empty;
                    }
                    catch
                    {
                        shown = string.Empty;
                    }

                    if (string.IsNullOrEmpty(shown))
                    {
                        shown = "IsDefault=false";
                    }

                    hits.Add(childPath + " => " + shown);
                }

                if (value != null && value is not string && !value.GetType().IsPrimitive)
                {
                    WalkCore(value, childPath, depth + 1, visited, hits);
                }

                continue;
            }

            if (SkipLeaf.Contains(descriptor.Name))
            {
                continue;
            }

            bool should;
            try
            {
                should = descriptor.ShouldSerializeValue(instance);
            }
            catch
            {
                continue;
            }

            if (should)
            {
                string display;
                try
                {
                    display = value?.ToString() ?? string.Empty;
                }
                catch
                {
                    display = string.Empty;
                }

                hits.Add(childPath + " ShouldSerialize=true value=" + display);
            }
        }
    }

    private static bool? TryIsDefault(object? value)
    {
        if (value == null)
        {
            return true;
        }

        var property = value.GetType().GetProperty("IsDefault", BindingFlags.Public | BindingFlags.Instance | BindingFlags.FlattenHierarchy);
        if (property == null || property.PropertyType != typeof(bool))
        {
            return null;
        }

        try
        {
            return (bool?)property.GetValue(value, null);
        }
        catch
        {
            return null;
        }
    }
}
