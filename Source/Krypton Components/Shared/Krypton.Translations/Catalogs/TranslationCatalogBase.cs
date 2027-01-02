#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege,  KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Translations;

/// <summary>Shared culture, fallback, and file-load behaviour for catalog implementations.</summary>
public abstract class TranslationCatalogBase : ITranslationCatalog
{
    private readonly object _sync = new object();
    private readonly Dictionary<string, string> _defaults;
    private readonly Dictionary<string, Dictionary<string, string>> _cultureValues;
    private CultureInfo _currentCulture;

    /// <summary>Initializes the catalog with built-in defaults.</summary>
    protected TranslationCatalogBase(string id, string displayName, CultureInfo defaultCulture, IDictionary<string, string> defaults)
    {
        TranslationIdentifier.ValidateCatalogId(id);
        ThrowHelper.ThrowIfNull(defaultCulture);
        ThrowHelper.ThrowIfNull(defaults);

        Id = id;
        DisplayName = string.IsNullOrWhiteSpace(displayName) ? id : displayName;
        DefaultCulture = defaultCulture;
        _currentCulture = defaultCulture;
        _defaults = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (KeyValuePair<string, string> pair in defaults)
        {
            TranslationIdentifier.ValidateKey(pair.Key);
            _defaults[pair.Key] = pair.Value ?? string.Empty;
        }

        _cultureValues = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
    }

    /// <inheritdoc />
    public string Id { get; }

    /// <inheritdoc />
    public string DisplayName { get; }

    /// <inheritdoc />
    public CultureInfo DefaultCulture { get; }

    /// <inheritdoc />
    public CultureInfo CurrentCulture
    {
        get
        {
            lock (_sync)
            {
                return _currentCulture;
            }
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<string> Keys
    {
        get
        {
            lock (_sync)
            {
                var keys = new string[_defaults.Count];
                _defaults.Keys.CopyTo(keys, 0);
                Array.Sort(keys, StringComparer.Ordinal);
                return keys;
            }
        }
    }

    /// <summary>Gets the optional file basename used by legacy discovery, for example <c>DockingTranslations</c>.</summary>
    public string? LegacyBaseName { get; set; }

    /// <inheritdoc />
    public IReadOnlyList<CultureInfo> GetAvailableCultures()
    {
        lock (_sync)
        {
            var list = new List<CultureInfo> { DefaultCulture };
            foreach (string name in _cultureValues.Keys)
            {
                try
                {
                    var culture = CultureInfo.GetCultureInfo(name);
                    if (!ContainsCulture(list, culture))
                    {
                        list.Add(culture);
                    }
                }
                catch (CultureNotFoundException)
                {
                    // Ignore invalid cached names; discovery already validated files.
                }
            }

            return list;
        }
    }

    /// <inheritdoc />
    public string GetString(string key)
    {
        if (TryGetString(key, out string? value) && value != null)
        {
            return value;
        }

        ThrowHelper.ThrowArgumentException(@"Unknown translation key.", nameof(key));
        return string.Empty;
    }

    /// <inheritdoc />
    public bool TryGetString(string key, out string? value)
    {
        value = null;
        if (string.IsNullOrWhiteSpace(key))
        {
            return false;
        }

        lock (_sync)
        {
            if (TryResolveLocked(key, _currentCulture, out value))
            {
                return true;
            }

            return _defaults.TryGetValue(key, out value);
        }
    }

    /// <inheritdoc />
    public void SetString(string key, string? value)
    {
        TranslationIdentifier.ValidateKey(key);
        lock (_sync)
        {
            Dictionary<string, string> map = GetOrCreateCultureMapLocked(_currentCulture.Name);
            map[key] = value ?? string.Empty;
            ApplyLiveValue(key, value ?? string.Empty);
        }
    }

    /// <inheritdoc />
    public virtual void Reset()
    {
        lock (_sync)
        {
            _cultureValues.Clear();
            _currentCulture = DefaultCulture;
            foreach (KeyValuePair<string, string> pair in _defaults)
            {
                ApplyLiveValue(pair.Key, pair.Value);
            }
        }
    }

    /// <inheritdoc />
    public bool TrySetCulture(CultureInfo culture, string? directory = null)
    {
        ThrowHelper.ThrowIfNull(culture);

        TranslationDocument? snapshot;
        lock (_sync)
        {
            snapshot = ExportDocumentLocked();
        }

        try
        {
            TranslationFileStore store = TranslationFileStore.CreateDefault(directory);
            TranslationDiscoveryResult discovery = TranslationDiscovery.FindBestMatch(store, Id, culture, LegacyBaseName);
            if (discovery.Path == null)
            {
                lock (_sync)
                {
                    ResetLiveToDefaultsLocked();
                    _currentCulture = culture;
                }

                KryptonTranslationManager.NotifyCultureChanged(this, culture, loaded: false);
                return false;
            }

            TranslationDocument document = TranslationSerializer.LoadFile(discovery.Path);
            if (!string.IsNullOrEmpty(document.CatalogId) &&
                !string.Equals(document.CatalogId, Id, StringComparison.OrdinalIgnoreCase))
            {
                ThrowHelper.ThrowInvalidOperationException(@"Translation file catalog identifier does not match this catalog.");
            }

            ImportDocument(document, resetFirst: true);
            lock (_sync)
            {
                _currentCulture = culture;
            }

            KryptonTranslationManager.NotifyCultureChanged(this, culture, loaded: true);
            return true;
        }
        catch (Exception ex)
        {
            lock (_sync)
            {
                ImportDocumentLocked(snapshot, resetFirst: true);
            }

            KryptonTranslationManager.NotifyFailure(this, culture, ex);
            return false;
        }
    }

    /// <inheritdoc />
    public TranslationDocument ExportDocument()
    {
        lock (_sync)
        {
            return ExportDocumentLocked();
        }
    }

    /// <inheritdoc />
    public void ImportDocument(TranslationDocument document, bool resetFirst)
    {
        ThrowHelper.ThrowIfNull(document);
        CultureInfo? importedCulture = null;
        if (!string.IsNullOrWhiteSpace(document.Culture))
        {
            importedCulture = TranslationIdentifier.ParseCulture(document.Culture);
        }

        lock (_sync)
        {
            ImportDocumentLocked(document, resetFirst);
            if (importedCulture != null)
            {
                _currentCulture = importedCulture;
            }
        }
    }

    /// <summary>Writes a live value back to the owning library object.</summary>
    protected abstract void ApplyLiveValue(string key, string value);

    /// <summary>Reads the current live value from the owning library object.</summary>
    protected abstract string ReadLiveValue(string key);

    /// <summary>Refreshes built-in defaults from the live object after construction.</summary>
    protected void CaptureDefault(string key, string value)
    {
        lock (_sync)
        {
            _defaults[key] = value ?? string.Empty;
        }
    }

    private bool TryResolveLocked(string key, CultureInfo culture, out string? value)
    {
        foreach (CultureInfo candidate in TranslationCultureResolver.EnumerateFallback(culture, DefaultCulture, KryptonTranslationManager.ApplicationFallbackCulture))
        {
            if (_cultureValues.TryGetValue(candidate.Name, out Dictionary<string, string>? map) &&
                map.TryGetValue(key, out string? found) &&
                found != null)
            {
                value = found;
                return true;
            }
        }

        value = null;
        return false;
    }

    private Dictionary<string, string> GetOrCreateCultureMapLocked(string cultureName)
    {
        if (!_cultureValues.TryGetValue(cultureName, out Dictionary<string, string>? map))
        {
            map = new Dictionary<string, string>(StringComparer.Ordinal);
            _cultureValues[cultureName] = map;
        }

        return map;
    }

    private TranslationDocument ExportDocumentLocked()
    {
        var document = new TranslationDocument
        {
            SchemaVersion = TranslationLimits.CurrentSchemaVersion,
            CatalogId = Id,
            Culture = _currentCulture.Name
        };

        foreach (string key in _defaults.Keys)
        {
            document.Translations[key] = ReadLiveValue(key);
        }

        return document;
    }

    private void ImportDocumentLocked(TranslationDocument document, bool resetFirst)
    {
        if (resetFirst)
        {
            ResetLiveToDefaultsLocked();
        }

        Dictionary<string, string> map = GetOrCreateCultureMapLocked(
            string.IsNullOrWhiteSpace(document.Culture) ? _currentCulture.Name : document.Culture);

        foreach (KeyValuePair<string, string> pair in document.Translations)
        {
            if (!_defaults.ContainsKey(pair.Key))
            {
                continue;
            }

            map[pair.Key] = pair.Value ?? string.Empty;
            ApplyLiveValue(pair.Key, pair.Value ?? string.Empty);
        }
    }

    private void ResetLiveToDefaultsLocked()
    {
        foreach (KeyValuePair<string, string> pair in _defaults)
        {
            ApplyLiveValue(pair.Key, pair.Value);
        }
    }

    private static bool ContainsCulture(List<CultureInfo> list, CultureInfo culture)
    {
        for (int i = 0; i < list.Count; i++)
        {
            if (string.Equals(list[i].Name, culture.Name, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
