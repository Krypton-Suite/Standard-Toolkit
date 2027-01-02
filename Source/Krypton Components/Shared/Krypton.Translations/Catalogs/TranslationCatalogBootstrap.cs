#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Translations;

/// <summary>Registers a library catalog and optionally discovers configuration files.</summary>
public static class TranslationCatalogBootstrap
{
    /// <summary>
    /// Creates, registers, and optionally auto-discovers an object-graph catalog.
    /// Safe to call more than once for the same identifier.
    /// </summary>
    public static ITranslationCatalog EnsureObjectGraphCatalog(
        string id,
        object root,
        string? legacyBaseName = null,
        Action? reset = null,
        bool autoDiscover = true)
    {
        ITranslationCatalog? existing = KryptonTranslationManager.GetCatalog(id);
        if (existing != null)
        {
            return existing;
        }

        var catalog = new ObjectGraphTranslationCatalog(id, root, reset: reset)
        {
            LegacyBaseName = legacyBaseName
        };
        KryptonTranslationManager.TryRegisterCatalog(catalog);

        if (autoDiscover && KryptonTranslationManager.AutoDiscover)
        {
            catalog.TrySetCulture(CultureInfo.CurrentUICulture, KryptonTranslationManager.RootDirectory);
        }

        return catalog;
    }

    /// <summary>
    /// Creates, registers, and optionally auto-discovers a dictionary catalog.
    /// Safe to call more than once for the same identifier.
    /// </summary>
    public static ITranslationCatalog EnsureDictionaryCatalog(
        string id,
        IDictionary<string, string> defaults,
        string? legacyBaseName = null,
        bool autoDiscover = true)
    {
        ITranslationCatalog? existing = KryptonTranslationManager.GetCatalog(id);
        if (existing != null)
        {
            return existing;
        }

        var catalog = new DictionaryTranslationCatalog(id, defaults)
        {
            LegacyBaseName = legacyBaseName
        };
        KryptonTranslationManager.TryRegisterCatalog(catalog);

        if (autoDiscover && KryptonTranslationManager.AutoDiscover)
        {
            catalog.TrySetCulture(CultureInfo.CurrentUICulture, KryptonTranslationManager.RootDirectory);
        }

        return catalog;
    }

    /// <summary>Copies public writable string properties from <paramref name="source"/> onto <paramref name="target"/>.</summary>
    public static void CopyStringProperties(object source, object target)
    {
        ThrowHelper.ThrowIfNull(source);
        ThrowHelper.ThrowIfNull(target);

        PropertyInfo[] properties = source.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
        Type targetType = target.GetType();
        for (int i = 0; i < properties.Length; i++)
        {
            PropertyInfo property = properties[i];
            if (property.PropertyType != typeof(string) || !property.CanRead || property.GetIndexParameters().Length != 0)
            {
                continue;
            }

            PropertyInfo? targetProperty = targetType.GetProperty(property.Name, BindingFlags.Instance | BindingFlags.Public);
            if (targetProperty == null || !targetProperty.CanWrite || targetProperty.PropertyType != typeof(string))
            {
                continue;
            }

            targetProperty.SetValue(target, property.GetValue(source, null), null);
        }
    }
}
