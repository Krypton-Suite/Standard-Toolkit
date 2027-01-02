#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Translations;

/// <summary>
/// Catalog that maps dotted keys onto public string properties of an object graph.
/// Used by Krypton libraries to wrap existing string stores without moving types.
/// </summary>
public sealed class ObjectGraphTranslationCatalog : TranslationCatalogBase
{
    private readonly Dictionary<string, PropertyBinding> _bindings;
    private readonly Action? _reset;

    /// <summary>Initializes a catalog over <paramref name="root"/>.</summary>
    public ObjectGraphTranslationCatalog(
        string id,
        object root,
        string? displayName = null,
        CultureInfo? defaultCulture = null,
        Action? reset = null,
        string? keyPrefix = null)
        : base(id, displayName ?? id, defaultCulture ?? CultureInfo.GetCultureInfo(@"en"), CollectDefaults(root, keyPrefix))
    {
        ThrowHelper.ThrowIfNull(root);
        _reset = reset;
        _bindings = CollectBindings(root, keyPrefix);
    }

    /// <inheritdoc />
    public override void Reset()
    {
        _reset?.Invoke();
        base.Reset();
    }

    /// <inheritdoc />
    protected override void ApplyLiveValue(string key, string value)
    {
        if (_bindings.TryGetValue(key, out PropertyBinding binding))
        {
            binding.Set(value);
        }
    }

    /// <inheritdoc />
    protected override string ReadLiveValue(string key) =>
        _bindings.TryGetValue(key, out PropertyBinding binding) ? binding.Get() : string.Empty;

    private static Dictionary<string, string> CollectDefaults(object root, string? keyPrefix)
    {
        Dictionary<string, PropertyBinding> bindings = CollectBindings(root, keyPrefix);
        var defaults = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (KeyValuePair<string, PropertyBinding> pair in bindings)
        {
            defaults[pair.Key] = pair.Value.Get();
        }

        return defaults;
    }

    private static Dictionary<string, PropertyBinding> CollectBindings(object root, string? keyPrefix)
    {
        ThrowHelper.ThrowIfNull(root);
        var bindings = new Dictionary<string, PropertyBinding>(StringComparer.Ordinal);
        Walk(root, keyPrefix ?? string.Empty, bindings, new HashSet<object>());
        return bindings;
    }

    private static void Walk(object target, string prefix, Dictionary<string, PropertyBinding> bindings, HashSet<object> visited)
    {
        if (!visited.Add(target))
        {
            return;
        }

        PropertyInfo[] properties = target.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
        for (int i = 0; i < properties.Length; i++)
        {
            PropertyInfo property = properties[i];
            if (property.GetIndexParameters().Length != 0 || !property.CanRead)
            {
                continue;
            }

            string key = string.IsNullOrEmpty(prefix) ? property.Name : prefix + @"." + property.Name;
            if (property.PropertyType == typeof(string) && property.CanWrite)
            {
                if (TranslationIdentifier.IsSafeToken(key, allowDot: true) && key.Length <= TranslationIdentifier.MaxKeyLength)
                {
                    bindings[key] = new PropertyBinding(target, property);
                }

                continue;
            }

            if (property.PropertyType.IsClass && property.PropertyType != typeof(string))
            {
                object? child = property.GetValue(target, null);
                if (child != null)
                {
                    Walk(child, key, bindings, visited);
                }
            }
        }
    }

    private readonly struct PropertyBinding
    {
        private readonly object _target;
        private readonly PropertyInfo _property;

        public PropertyBinding(object target, PropertyInfo property)
        {
            _target = target;
            _property = property;
        }

        public string Get() => _property.GetValue(_target, null) as string ?? string.Empty;

        public void Set(string value) => _property.SetValue(_target, value, null);
    }
}
